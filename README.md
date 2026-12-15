![TheLoom](https://mmeents.github.io/files/WeaversGuild.png)
# WeaversGuild

**A local-first .NET multi-agent orchestrator, stdio MCP server (`TheLoomMcp`), and SQL Server knowledge graph for coordinating autonomous AI workflows across LM Studio, Claude Code, Cursor, and ComfyUI.**

WeaversGuild models autonomous agent work as a persistent virtual organization stored in Microsoft SQL Server. Instead of fragile, stateless chat chains, tasks move through structured **Desks**, **DeskRoles**, and **Todos**—rendered dynamically via **Scriban** templates, executed by a Windows Forms orchestrator (`TheLoomApp`), and accessed by AI harnesses over local **JSON-RPC pipe streams**.

---

## Key Capabilities & Stack

* **Native .NET & Windows Architecture:** Built in C# with `TheLoomApp`, a Windows Forms control surface ("Factory Floor") that orchestrates inference pipelines, renders prompts, and manages human-in-the-loop line execution.
* **Local Pipe-Stream MCP Server (`TheLoomMcp`):** Powered by **MCPSharpMM** (a custom-patched fork of [MCPSharp](https://github.com/afrise/MCPSharp)), exposing the shared SQL Server knowledge base over local `stdio` JSON-RPC pipe streams. Compatible with Claude Desktop, Claude Code, Cursor, and Visual Studio / CLI Copilot.
* **Dynamic Scriban Prompt Engine:** Every execution pairs a **Desk** (System Prompt) with a **Todo** (User Prompt). Both are rendered at runtime using **Scriban** templates, with **DeskRoles** injecting tool commands and `getSummaryById` resolving graph entities directly into context.
* **Deterministic Graph Routing:** Agents report task outcomes (`Success` or `Pushback`) back to the knowledge base via MCP tools. Desks route completed Todos to configured **Pass**, **Fail/Pushback**, or **Error** desks—or point to themselves to run continuously until the queue empties or a human hits Stop.
* **Multi-Line Inference Orchestration:**
  * **Mainline (Text & Code):** Dispatches based on who is assigned to the active Desk—calling local **LM Studio** APIs or invoking **Claude Code** via CLI, both wired into `TheLoomMcp` to read/write the shared graph.
  * **Comfy Line (Media):** Submits generation payloads directly to **ComfyUI** and parses the JSON response to extract and store generated asset links in the knowledge base.
  * **Asset Line:** Local line to move files around via AssetArchives and policies that make Plans and Commands.
* **Multi-Instance Sync via SignalR:** `TheLoomApp` hosts a self-hosted SignalR hub strictly for app-to-app coordination across local or networked instances—preventing queue collisions by disabling start buttons on peer instances when a line is active.
* **Unified SQL Server Knowledge Graph:** Stores all Desks, DeskRoles, Todos, Prompts, and generated assets as typed items in MS SQL Server via Entity Framework Core, enabling cross-referencing by ID (`getSummaryById`) and full execution auditability.

---

## Architecture Overview

```text
+-----------------------------------------------------------------------+

|                    TheLoomApp (Windows Forms Host)                    |
|  [ Factory Floor Lines ]  --->  [ Scriban Template Renderer ]         |
|           |                                                           |
|  [ Self-Hosted SignalR ] <---> [ Peer TheLoomApp Instances (Locks) ]  |
+-----------|-----------------------------------------------------------+
            |
            +-----------------------+-----------------------+

            | (API / CLI)           | (HTTP API)            | (EF Core)
            v                       v                       v
+-----------------------+   +---------------+   +-----------------------+

|  Mainline Agents      |   |  Comfy Line   |   |    MS SQL Server      |
| (LM Studio / Claude   |   |   (ComfyUI)   |   |   (Unified Item &     |
|  Code / Cursor / VS)  |   |               |   |   Relation Graph KB)  |
+-----------|-----------+   +-------+-------+   +-----------^-----------+

            |                       |                       |
            | (JSON-RPC stdio)      | (JSON Asset Links)    |
            v                       +-----------------------+
+-----------------------+                                   |

|     TheLoomMcp        | ----------------------------------+
|    (MCPSharpMM)       |         (Read / Write KB)
+-----------------------+
```

### How a Line Executes
1. **Start Line:** A human operator starts a line on the **Factory Floor** (SignalR broadcasts the active state to lock start controls on peer `TheLoomApp` instances).
2. **Render:** `TheLoomApp` pulls the next `Ready` **Todo**, checks who is seated at the target **Desk**, and runs **Scriban** transformations across the Desk (System Prompt + DeskRole commands) and Todo (User Prompt).
3. **Execute & Mutate KB:** The assigned harness (LM Studio, Claude Code, Comfy, Assets) runs the prompt, main line AI uses `TheLoomMcp` pipe tools (`getSummaryById`, status updates) to inspect context and mark the Todo `Success` or `Pushback` via CompleteTodo or PushbackTodo calls. Asset line moves the file, Comfy line makes ComfyMediaAssets or more files.
4. **Route:** The scheduler reads the outcome and forwards a Todo to the Desk's configured **Pass** or **Fail** destination, looping until the queue is empty or stopped manually.

---

## Prerequisites

* **OS:** Windows 10 / 11
* **Runtime:** .NET SDK (C#)
* **Database:** Microsoft SQL Server (LocalDB, Express, or Developer Edition)
* **Inference & MCP Clients:**
  * [LM Studio](https://lmstudio.ai) (local API endpoint)
  * [ComfyUI](https://comfy.org) (optional, for Comfy media lines)
  * [Claude Code](https://anthropic.com), Claude Desktop, 
  * [Grok Build](https://grok.com/product/build), Cursor, 
  * or other MCP clients (theLoomMCP works with any STDIO compliant harness tech.  They operate without a desk.)
  
---
## More info
* see [About The Gateways](AboutTheGateways.md) for more details on supported gateways. 
* see [About Tools](Documents/AboutTheTools.md) index of the tool helps.
* see [About Comfy](AboutComfy.md) for the writeup on ComfyUI integration.
* see [About Surveys](Documents/AboutSurveys.md) the writeup on Survey integration.
* see [Desk Models](Documents/Desks/DeskModel.md) for details around the desks.
* see [Storytime Described](Documents/Storytime/StorytimeDescribed.md) for working 9 desk production chain writeup. 
* see [Claude.md](CLAUDE.md) for their technical interpretation.

## Build & Run

**Solution file:** `Weavers.Core/Weavers.Core.sln` — open this in Visual Studio or use from CLI.

```powershell
# Build entire solution
dotnet build Weavers.Core/Weavers.Core.sln

```

**Database migrations** (run in Visual Studio Package Manager Console, with Default Project set to `Weavers.Core`):
```
Update-Database -context FabricDbContext
```
This should create the database.

The database is named `FabricCoreV{version}` (currently `FabricCoreV160`). When the major DB version changes, update it here and in the connection strings in the three `appsettings.json` files (TheLoomApp, WeaversMCP and Weavers.Api). Point releases such as 160.1 and 160.2 keep the same database name and only add migrations. Check the [ChangeLog](ChangeLog.md) for any SQL to run first.

**Run TheLoomApp**: Set it as the startup project in Visual Studio and press F5. It is a WinForms app (`net9.0-windows`). On first run you might need to Reload the tree, because items keep arriving after startup and the tree doesn't refresh on its own.

**Publish TheLoomMCP**: Publish the `TheLoomMcp` project, then configure `mcp.json` for LM Studio / Claude with a `--provider` arg (e.g. `"args": ["--provider", "LmStudio"]`). Each provider has its own mcp config, so change the name to match. it becomes part of the session for logging the mediator calls.
```json
{
  "mcpServers": {
    "theLoomMcp": {
      "command": "path/to/published/TheLoomMcp.exe",
      "args": ["--provider", "LmStudio"]
    }
  }
}
```
Note: once installed, TheLoomMCP runs inside its host (Claude Desktop, Claude Code or LM Studio). To update it, shut the host down before you publish.

**First run, import the org**: Set the default root to the WeaversGuild repo as the Organization folder location. Then, on the settings tab, use **Import Org Docs** to load the existing organization from `Team/`, `DeskRoles/` and `WorkGroups/` (`TheOrgExport.md` marks the org root). Going the other way, the **Write** button with the organization selected writes it to disk in the same layout so that Import can read it back. (Databases from versions 153 and 154 have no upgrade path.)

## Swarm (multiple instances across the LAN)

TheLoomApp instances can join a **swarm**: a mesh where every instance on the LAN connects to every other one. Today the swarm keeps each machine's lines (Main schedule, Comfy schedule) in sync, so start buttons are only enabled when the machine is free. It is the building block for starting lines remotely later.

- **Accept the firewall prompt.** The first time you join, Windows Firewall asks to allow TheLoomApp network access. You must allow it, at least on private networks, or peers can't connect to you. If you decline, leave the swarm off. Each instance listens on a random port, so allowing the app is easier than adding a port rule.
- **Use a shared database.** Instances find each other through the `AppPeers` table, so every machine must use the same SQL Server. Point the connection strings at that server instead of `localhost`.
- **One line per machine.** Most GPU inference apps can't run two inferences at once, so the `LineLeases` table lets each machine hold only one running line at a time across all its instances.
- **Joining is opt-in.** Tick **Join swarm**, or tick **Auto join swarm on startup** to rejoin automatically.

## Desks Todo Prompt Preview    
![previewtodoattempt](https://mmeents.github.io/files/DeskWithClaudeOn.gif)    
![previewtodoattempt](https://mmeents.github.io/files/PreviewTodoAttempt.png)    

## Update History
see [ChangeLog.md](ChangeLog.md) 

## My multi machine config
![TheLoomLooksLike](https://mmeents.github.io/files/TheLoomLooksLike.png)
![TheLoomLooksLike](https://mmeents.github.io/files/TheLoomAppMedia.png)

## In 160.9: Asset Archive gets a viewer. 
Within, Double click on asset to open it in os configured shell app,

![TheLoomLooksLike](https://mmeents.github.io/files/AssetArchiveGetsViewer.png)

## Latest in 160.12.4: Mediator Log gets a viewer.
So far only for the app... You know to keep track of what the agents are looking for in near real time.
![TheLoomAppMediatorLogViewer](https://mmeents.github.io/files/TheLoomAppMediatorLogViewer.png)
