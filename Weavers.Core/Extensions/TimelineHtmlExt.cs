using AngleSharp.Css.Dom;
using AngleSharp.Dom;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Hosting;
using Rudzoft.ChessLib.Extensions;
using Rudzoft.ChessLib.Protocol.UCI;
using Rudzoft.ChessLib.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Weavers.Core.Entities;
using Weavers.Core.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Collections.Specialized.BitVector32;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Weavers.Core.Extensions {
  public static class TimelineHtmlExt {

    public static string RenderTimelineHtml() {
      var sb = """        
<!DOCTYPE html>        
<html>
<head>
<meta charset="utf-8">
<title>Archive Timeline</title>
<style>
  :root { --bg:#1b1b1d; --fg:#ddd; --muted:#888; --tile:#2a2a2e; --bar:#111; }
  * { box-sizing:border-box; }
  html, body { margin:0; height:100%; background:var(--bg); color:var(--fg); font:13px "Segoe UI", sans-serif; overflow:hidden; }
  #bar { position:fixed; top:0; left:0; right:0; height:40px; display:flex; gap:10px; align-items:center;
         padding:0 12px; background:var(--bar); border-bottom:1px solid #333; z-index:10; }
  #title { font-weight:600; }
  #stats { color:var(--muted); }
  .spacer { flex:1; }
  select { background:#222; color:var(--fg); border:1px solid #444; border-radius:4px; padding:3px 6px; font:inherit; }
  #scroller { position:absolute; top:40px; left:0; right:0; bottom:0; overflow-y:auto; outline:none; }
  #canvas { position:relative; }
  .hdr { position:absolute; left:0; right:0; padding:14px 12px 0; font-size:15px; font-weight:600; }
  .hdr span { color:var(--muted); font-weight:400; font-size:12px; margin-left:8px; }
  .tile { position:absolute; background:var(--tile); border-radius:3px; overflow:hidden; cursor:default; }
  .tile img { width:100%; height:100%; object-fit:cover; display:block; }
  .badge { position:absolute; bottom:4px; right:4px; background:rgba(0,0,0,.65); padding:1px 5px; border-radius:3px; font-size:11px; }
  .warn  { position:absolute; top:4px; left:4px; background:#9a4a22; padding:1px 5px; border-radius:3px; font-size:10px; }
  .err   { position:absolute; inset:0; display:flex; flex-direction:column; align-items:center; justify-content:center;
           text-align:center; padding:6px; font-size:11px; color:var(--muted); word-break:break-all; }
  .err b { font-size:14px; color:var(--fg); margin-bottom:4px; }
</style>
</head>
<body>
<div id="bar">
  <span id="title">Loading…</span>
  <span id="stats"></span>
  <span class="spacer"></span>
  <select id="year" title="Jump to year"></select>
  <select id="jump" title="Jump to month"></select>
  <select id="size" title="Tile size">
    <option value="120">Small</option>
    <option value="200" selected>Medium</option>
    <option value="320">Large</option>
  </select>
  <select id="order" title="Order">
    <option value="desc" selected>Newest first</option>
    <option value="asc">Oldest first</option>
  </select>
</div>
<div id="scroller" tabindex="0"><div id="canvas"></div></div>

<script>
/*
  Host protocol (WebView2 postMessage, JSON):
    page -> host  {type:'ready'}
    host -> page  {type:'index', archiveId, archiveName, total, undated, buckets:[{key:'YYYY-MM', count}]}  (ascending)
    page -> host  {type:'getMonth', archiveId, key}          key = 'YYYY-MM' | 'undated'
    host -> page  {type:'month', archiveId, key, items:[{id, p, t, k, ds, d}]}  (ascending by date)
                    id = ArchiveAsset.Id, p = RelPath, t = ISO local date or null,
                    k = 'image'|'video'|'audio'|'other', ds = date source name, d = duration ms or null
    page -> host  {type:'open', id}
    images:       https://thumb.local/{id}?s={px}
  The host can push a new 'index' at any time (tree selection changed).
  Opened in a plain browser, it runs against generated mock data.
*/
const HDRh = 46, GAP = 4, PAD = 12, OVERSCAN = 800, IMG_IDLE_MS = 120;
const MONTHS = ['January','February','March','April','May','June','July','August','September','October','November','December'];
const $ = id => document.getElementById(id);
const scroller = $('scroller'), canvas = $('canvas'), jumpSel = $('jump'), yearSel = $('year');

const S = {
  archiveId: 0, archiveName: '', total: 0, buckets: [], undated: 0,
  newestFirst: true, size: 200, tile: 200, cols: 1,
  sections: [], months: new Map(), pending: new Set(), nodes: new Map()
};

// ---------- host bridge ----------
const host = window.chrome && window.chrome.webview;
function send(msg) { host ? host.postMessage(msg) : mockHost(msg); }
if (host) host.addEventListener('message', e => onHost(e.data));

function onHost(m) {
  if (m.type === 'index') {
    Object.assign(S, { archiveId: m.archiveId, archiveName: m.archiveName, total: m.total,
                       buckets: m.buckets || [], undated: m.undated || 0 });
    S.months.clear(); S.pending.clear();
    $('title').textContent = S.archiveName;
    $('stats').textContent = `${S.total.toLocaleString()} items · ${S.buckets.length} months` +
                             (S.undated ? ` · ${S.undated.toLocaleString()} undated` : '');
    buildJump();
    scroller.scrollTop = 0;
    layout(null);
  } else if (m.type === 'month') {
    if (m.archiveId !== S.archiveId) return;          // stale reply from a previous archive
    S.months.set(m.key, m.items || []);
    S.pending.delete(m.key);
    render();
  }
}

// ---------- layout ----------
function layout(anchor) {
  const w = scroller.clientWidth - PAD * 2;
  S.cols = Math.max(1, Math.floor((w + GAP) / (S.size + GAP)));
  S.tile = Math.floor((w - GAP * (S.cols - 1)) / S.cols);   // stretch to fill the width

  const list = S.newestFirst ? [...S.buckets].reverse() : [...S.buckets];
  if (S.undated) list.push({ key: 'undated', count: S.undated });   // always last

  let y = 0;
  S.sections = list.map(b => {
    const rows = Math.ceil(b.count / S.cols);
    const s = { key: b.key, count: b.count, top: y, height: HDRh + rows * (S.tile + GAP) + GAP };
    y += s.height;
    return s;
  });
  canvas.style.height = y + 'px';

  for (const el of S.nodes.values()) el.remove();
  S.nodes.clear();

  if (anchor) {
    const s = S.sections.find(x => x.key === anchor.key);
    if (s) scroller.scrollTop = s.top + anchor.frac * s.height;
  }
  render();
}

function indexAt(y) {           // last section whose top <= y
  let lo = 0, hi = S.sections.length - 1, ans = 0;
  while (lo <= hi) {
    const mid = (lo + hi) >> 1;
    if (S.sections[mid].top <= y) { ans = mid; lo = mid + 1; } else hi = mid - 1;
  }
  return ans;
}
function anchor() {
  if (!S.sections.length) return null;
  const s = S.sections[indexAt(scroller.scrollTop)];
  return { key: s.key, frac: (scroller.scrollTop - s.top) / s.height };
}

// ---------- render (virtualized) ----------
let imgTimer = 0;
function render() {
  if (!S.sections.length) return;
  const top = scroller.scrollTop - OVERSCAN;
  const bottom = scroller.scrollTop + scroller.clientHeight + OVERSCAN;
  const rowH = S.tile + GAP;
  const want = new Set();

  for (let i = indexAt(Math.max(0, top)); i < S.sections.length && S.sections[i].top < bottom; i++) {
    const s = S.sections[i];
    ensureHeader(s, want);

    const items = S.months.get(s.key);
    if (!items && !S.pending.has(s.key)) {
      S.pending.add(s.key);
      send({ type: 'getMonth', archiveId: S.archiveId, key: s.key });
    }

    const gridTop = s.top + HDRh;
    const lastRow = Math.ceil(s.count / S.cols) - 1;
    const r0 = Math.max(0, Math.floor((top - gridTop) / rowH));
    const r1 = Math.min(lastRow, Math.floor((bottom - gridTop) / rowH));
    for (let r = r0; r <= r1; r++) {
      for (let c = 0; c < S.cols; c++) {
        const idx = r * S.cols + c;
        if (idx >= s.count) break;
        const k = s.key + ':' + idx;
        want.add(k);
        ensureTile(s, idx, k, items, gridTop + r * rowH, PAD + c * (S.tile + GAP));
      }
    }
  }

  for (const [k, el] of S.nodes) if (!want.has(k)) { el.remove(); S.nodes.delete(k); }
  syncJump();

  // Assign image sources only once scrolling pauses, so a fast fling
  // doesn't queue thousands of thumbnail requests on the host.
  clearTimeout(imgTimer);
  imgTimer = setTimeout(loadImages, IMG_IDLE_MS);
}

function ensureHeader(s, want) {
  const k = 'h:' + s.key;
  want.add(k);
  if (S.nodes.has(k)) return;
  const el = document.createElement('div');
  el.className = 'hdr';
  el.style.top = s.top + 'px';
  el.style.height = HDRh + 'px';
  el.innerHTML = `${esc(label(s.key))}<span>${s.count.toLocaleString()}</span>`;
  canvas.appendChild(el);
  S.nodes.set(k, el);
}

function ensureTile(s, idx, k, items, y, x) {
  let el = S.nodes.get(k);
  if (!el) {
    el = document.createElement('div');
    el.className = 'tile';
    el.style.cssText = `top:${y}px;left:${x}px;width:${S.tile}px;height:${S.tile}px`;
    canvas.appendChild(el);
    S.nodes.set(k, el);
  }
  if (el.dataset.filled || !items) return;

  const it = items[S.newestFirst && s.key !== 'undated' ? s.count - 1 - idx : idx];
  if (!it) return;                       // count/items mismatch; leave the placeholder
  el.dataset.filled = '1';
  el.title = `${it.p}\n${it.t ? it.t.replace('T', ' ') : 'no date'}${it.ds ? '  (' + it.ds + ')' : ''}`;
  el.ondblclick = () => send({ type: 'open', id: it.id });

  if (it.k === 'image') {
    const img = document.createElement('img');
    img.decoding = 'async';
    img.dataset.src = thumbUrl(it);
    img.onerror = () => { img.remove(); fallback(el, it); };
    el.appendChild(img);
  } else {
    fallback(el, it);
  }
  if (it.k === 'video') badge(el, 'badge', it.d ? fmtDur(it.d) : '▶');
  if (it.k === 'audio') badge(el, 'badge', '♪');
  if (it.ds && !/^(exif|quicktime)$/i.test(it.ds)) badge(el, 'warn', it.ds);
}

function loadImages() {
  for (const el of S.nodes.values()) {
    const img = el.querySelector('img[data-src]');
    if (img) { img.src = img.dataset.src; img.removeAttribute('data-src'); }
  }
}

function fallback(el, it) {
  const name = it.p.split(/[\\/]/).pop();
  const ext = (name.includes('.') ? name.split('.').pop() : '?').toUpperCase();
  el.insertAdjacentHTML('afterbegin', `<div class="err"><b>${esc(ext)}</b>${esc(name)}</div>`);
}
function badge(el, cls, text) {
  const b = document.createElement('div');
  b.className = cls; b.textContent = text; el.appendChild(b);
}
function thumbUrl(it) {
  const px = Math.round(S.tile * (window.devicePixelRatio || 1));
  return host ? `https://thumb.local/${it.id}?s=${px}` : mockThumb(it);
}

// ---------- jump menus ----------
function buildJump() {
  const years = new Map();
  for (const b of S.buckets) {
    const y = b.key.slice(0, 4);
    if (!years.has(y)) years.set(y, []);
    years.get(y).push(b);
  }
  const ys = [...years.keys()];
  if (S.newestFirst) ys.reverse();

  let mh = '', yh = '';
  for (const y of ys) {
    const ms = S.newestFirst ? [...years.get(y)].reverse() : years.get(y);
    const total = ms.reduce((a, b) => a + b.count, 0);
    yh += `<option value="${y}">${y} (${total.toLocaleString()})</option>`;
    mh += `<optgroup label="${y}">` +
          ms.map(b => `<option value="${b.key}">${label(b.key)} (${b.count.toLocaleString()})</option>`).join('') +
          `</optgroup>`;
  }
  if (S.undated) {
    yh += `<option value="undated">Undated (${S.undated.toLocaleString()})</option>`;
    mh += `<option value="undated">Undated (${S.undated.toLocaleString()})</option>`;
  }
  yearSel.innerHTML = yh;
  jumpSel.innerHTML = mh;
}

function scrollToKey(pred) {
  const s = S.sections.find(pred);
  if (s) { scroller.scrollTop = s.top; scroller.focus(); }
}
yearSel.onchange = () => {
  const y = yearSel.value;
  scrollToKey(s => y === 'undated' ? s.key === 'undated' : s.key.startsWith(y + '-'));
};
jumpSel.onchange = () => scrollToKey(s => s.key === jumpSel.value);

function syncJump() {
  const s = S.sections[indexAt(scroller.scrollTop + 1)];
  if (!s) return;
  if (jumpSel.value !== s.key) jumpSel.value = s.key;
  const y = s.key === 'undated' ? 'undated' : s.key.slice(0, 4);
  if (yearSel.value !== y) yearSel.value = y;
}

// ---------- events ----------
let rafPending = false;
scroller.addEventListener('scroll', () => {
  if (rafPending) return;
  rafPending = true;
  requestAnimationFrame(() => { rafPending = false; render(); });
});

let resizeTimer = 0;
new ResizeObserver(() => {
  clearTimeout(resizeTimer);
  resizeTimer = setTimeout(() => layout(anchor()), 100);
}).observe(scroller);

$('size').onchange = e => { S.size = +e.target.value; layout(anchor()); };
$('order').onchange = e => {
  S.newestFirst = e.target.value === 'desc';
  buildJump();
  scroller.scrollTop = 0;
  layout(null);
};

// ---------- helpers ----------
function label(k) {
  if (k === 'undated') return 'Undated';
  const [y, m] = k.split('-');
  return `${MONTHS[+m - 1]} ${y}`;
}
function fmtDur(ms) {
  const t = Math.round(ms / 1000), h = Math.floor(t / 3600), m = Math.floor(t / 60) % 60, s = t % 60;
  return (h ? h + ':' + String(m).padStart(2, '0') : m) + ':' + String(s).padStart(2, '0');
}
function esc(s) {
  return String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

// ---------- mock host (plain browser only) ----------
function mockHost(m) {
  setTimeout(() => {
    if (m.type === 'ready') {
      const buckets = [];
      for (let y = 2008; y <= 2026; y++)
        for (let mo = 1; mo <= 12; mo++) {
          if (y === 2026 && mo > 11) break;
          const c = Math.floor(Math.random() * 900);
          if (c) buckets.push({ key: `${y}-${String(mo).padStart(2, '0')}`, count: c });
        }
      const undated = 137;
      onHost({ type: 'index', archiveId: 1, archiveName: 'Mock archive', undated, buckets,
               total: buckets.reduce((a, b) => a + b.count, 0) + undated });
    } else if (m.type === 'getMonth') {
      const s = S.sections.find(x => x.key === m.key);
      const items = [];
      for (let i = 0; i < s.count; i++) {
        const r = Math.random();
        const k = r < 0.08 ? 'video' : r < 0.1 ? 'audio' : 'image';
        const ext = k === 'video' ? 'MOV' : k === 'audio' ? 'mp3' : (Math.random() < 0.5 ? 'HEIC' : 'JPG');
        const dated = m.key !== 'undated';
        items.push({
          id: `${m.key}-${i}`,
          p: `${dated ? m.key.replace('-', '/') : 'misc'}/IMG_${1000 + i}.${ext}`,
          t: dated ? `${m.key}-${String(1 + (i % 28)).padStart(2, '0')}T12:00:00` : null,
          k, ds: !dated ? 'None' : Math.random() < 0.05 ? 'FileMtime' : 'Exif',
          d: k === 'video' ? Math.floor(Math.random() * 90000) : null
        });
      }
      onHost({ type: 'month', archiveId: m.archiveId, key: m.key, items });
    }
  }, 40);
}
function mockThumb(it) {
  let h = 0;
  for (const c of String(it.id)) h = (h * 31 + c.charCodeAt(0)) | 0;
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="10" height="10"><rect width="10" height="10" fill="hsl(${Math.abs(h) % 360},35%,38%)"/></svg>`;
  return 'data:image/svg+xml,' + encodeURIComponent(svg);
}

send({ type: 'ready' });
</script>
</body>
""";
      return sb;
    }
  }
}
