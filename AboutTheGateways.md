# About the Gateways

A **gateway** is a way work gets into or out of TheLoomApp. There are four:

| Gateway | Kind | Talks via | Line Schedules | Who does the work |
|---|---|---|---|---|
| **LM Studio** | LLM gateway | MCP tools + chat completion | Main Schedule | Local models (GPU PC, DGX Spark) |
| **Claude Code** | LLM gateway | MCP tools (`claude -p` subprocess) | Main Schedule | Claude models on subscription |
| **Grok Build** | LLM gateway | MCP tools (`grok -p` subprocess) | Main Schedule | Grok models on subscription |
| **Comfy** | Generation gateway | ComfyUI HTTP API (`/prompt`, `/history`, `/view`) | Comfy Schedule | ComfyUI workflows (image, audio, …) |
| **Human / App** | Human gateway | TheLoomApp UI | — (reviews and approves, starts both schedules) | You |

The first three are *machine* gateways and are enabled per harness and installing the components and tools. The fourth is implicit: the app itself is how a person creates todos, marks them Ready, reviews results, and edits the graph.

## Two kinds of machine gateway

**LLM gateways (LM Studio, Claude Code)** run an *operator* against a *desk*. The desk supplies the system prompt, the todo supplies the user prompt, and the model acts on the graph through MCP tools. These two gateways are interchangeable from the schedule's point of view — which one runs a todo is a provider choice (by operator on the desk), not a structural one.

**The Comfy gateway** is different in kind. ComfyUI models don't use MCP and don't take a system/user prompt pair. A Comfy job is a *workflow*: a JSON graph of nodes with inputs (prompt text, seed, lyrics, duration…). The gateway's job is to clone a workflow template, overwrite specific node inputs with values from the todo, submit it, wait, and collect the output file. Because of that difference Comfy has its own todo type and its own schedule. See [AboutComfy](AboutComfy.md).

## Where gateways live in the tree

```
Org
└── HarnessAppModel         ← Gets set up per machine that runs the loom.
    ├── Sessions
    └── Gateways            ← HasLmStudio / HasClaudeCode / HasComfy checkboxes
        ├── TheLoomApp       (Presence Gateway for humans, the app it's self.)    
        ├── LM Studio        (Presence Gateway)
        ├── Claude Code      (Presence Gateway)
        └── Comfy            (Presence Gateway)
            ├── Configured Workflows
            └── Operations
```

### Enabling a gateway

1. Select the harness's **Gateways** folder.
2. Tick **HasLmStudio**, **HasClaudeCode**, **HasGrok**, and/or **HasComfy**.
3. Click **Save**.

Saving creates the matching child **Presence Gateway** items. A presence gateway is the harness saying "this machine can serve this kind of work."

## Configure the Gateways

LM Studio needs the url and api keys set.
Comfy needs the url, input and output folders set. (note: include trailing seperator on UrlBase properties...  example: http://localhost:8188/ same goes for  input/output folders.)

## Three Line schedules

| | Main Schedule | Comfy Schedule | Asset Archive Schedule |
|---|---|---|---|
| Serves | LM Studio, Claude Code, Grok | Comfy | App Automation |
| Todo type | Desk todo | Comfy (operation) todo | Asset Archive plan |
| Work grouping | **WorkGroup** typed folders | **Operations** typed folders | **Asset Archive** so far derive plans from policies. |
| Where in the app | **Main Schedule** tab, Three inner tabs: **Ready Review**, **Schedule**, **Results** | One root tab containing three inner tabs: **Comfy Todo Ready Review**, **Todo Schedule**, **Operation Results** | One root tab containing three inner tabs: **Asset Archive Todo Ready Review**, **Todo Schedule**, **Operation Results** |

The shape is the same on the lines — *review what's ready → run it → inspect results* — it's just that the main line is backed by agents with options, while the Comfy line and Asset Archive line is custom db archetecture presented through three filtered views in a nested tab.

Schedules use the same todo lifecycle: a todo is created, marked **Ready**, picked up by the schedule, and carries a **Status** through to its result. Todos on either line can be chained and run in batches. Plans are like scrips that can run.

## Open questions / to document later

- Can one harness serve both LLM gateways at once, and how is the provider picked per todo?
  - A: only one schedule should run at a time. only todo's local to the app harness can run. 
- Multi-machine: what happens when two harnesses both have `HasComfy` (or LM Studio) against the same GPU? (See the "lock per foothold" idea.)
  - A: user would need to go to the machine and play the schedule to run todo's.  We do not yet support remote schecule starts.
- Should the Human gateway become an explicit presence item so its actions are attributed like the others?
  - A: Yes, at the momement per machine, picks up user and creates a reference for them like an account. Assigns the sync stopping desk to the human and saves to settings to use for attribution for the human.
  - A: Additionally a Team member is created as the human in the default sync desk which I use for line completions and errors. Allows for entries where in storytime end user can override credits.
