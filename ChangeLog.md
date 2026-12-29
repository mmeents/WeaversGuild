## Update History 
- Version 160.12.9 - 12/28/2026 
  - Clears a memory leak found in the properties tab. 

- Version 160.12.8 - 12/21/2026
  - Rebuild and Re Publish App and Mcp server, no migrations since 12.7;
  - Reworks Large Service Objects into 30 some Mediator handlers;
  - They now show in the Log Viewer tab. 
  - Found issues with delete unable to delete if exported; (Build and BuildFiles dependencies)  
  
- Version 160.12.7 - 12/18/2026
  - **Requires Mirgations run.**
    - Note: Database Needs Updated. After bringing latest local you need you run the `Update-Database -context FabricDbContext` call in the Visual Studio Package Manager Console or via node if you do it that way.
  - changes prop added in 12.6 from options to filter.
  - Adds additional properties to the TestSuite and TestRun objects.
  - Adds AddTestSuite and Run Test Suite menu items to the tree view in TheLoomApp, verified runnable.  
- Version 160.12.6 - uncommited migration.
  - Adds Migration to add TestSuite and TestRun types and operations to support unit tests.
  - Adds Base WeaverGuild.Tests project to hold the tests and run as a test suite.  
  - Work in progress, need to figure out how best to work tesing into a code and review process.
    - Plan to add support for running tests via the MCP tool via the CPU line... Next commit maybe. 
  
- Version 160.12.5 12/17/2026  
    - Rebuild and republish the Mcp Server to allow agents to get the new commands and handlers.  
  - Attempts content size restrictions in the main Summary handler result model.  
    - Found Cursor has a limit around 25k chars or so, when exceeded content gets stripped.    
    - Put a target size in the Cx constants to configure via code.
    - Updates Tools responses to use relaxed json formatting options.
    - Updates Tools responses to trim content to adhear to the budget.  utilizing getContentLines and moreNodes to get pages of more content or child node entries.
    - Adds MoreNodes Mcp Tool.  (is reason for the migration) 
    - Optimizes results by limiting redundent repetitive info. (drops parentId, NodesUp for kids)
    - Adds a new property to the result model, Also, to provide additional info on the result.  (like content and child content omitted, showing kids 1-10 of 100, use moreNodes(itemId: 1234, start: 11) for more.)
    
- Version 160.12.4 12/15/2026
  - No db update since 160.12, all app updates. 
  - Adds Mediator Log Viewer Tab.
  - Performance improvements on the logging.
  - Adds missing log attribute to pattern handlers, Reject Accept GetNext AddPat tools.
  
- Version 160.12.3 12/15/2026
  - UI Cleanup, removed all empty returns on the adds, so you see an error reason if it fails instead of empty returns.
  - fixed a couple of drag drop parent issues.
  - testing finds with new refresh in place.
  
- Db 160.12.2 12/14/2026
  - Redesign the main Treeview load from a clear and reload to a two phase sync, removing those that should not be and then adding or updating those that should.
  - Should allow for updates without the tree collapsing.
  - All code in TheLoomApp so no migrations from 12.1, just a rebuild of the app.  
  
- Db 160.12 12/13/2026 

  - Adds 3 New tools to support editing large files. 
    - [GetContentLines](Documents/CommandHelps/GetContentLines.md) gets a set of lines numbered
    - [ReplaceContent](Documents/CommandHelps/ReplaceContent.md) is a find and replace method for content lines.
    - [DeleteItemContentLines](Documents/CommandHelps/DeleteItemContentLines.md) allows an agent to remove a set of lines from the middle.
  
- Db 160.11 12/10/2026 - Adds Grok Gateway to run via Grok CLI          
  - If migrating from 160.x you will need to run the sync to see the Grok option, Remove and re-add the Claude Gateway to cause the sync to run which should add it.  New installs should populate fine.
  
- Db 160.10 12/06/2026 - Adds Survey Objects and Tools.
  - After 4 migrations the upgrade path settled.      
  - Adds [Survey Object Types](Documents/AboutSurveys.md)
  - New tree types:
    - SurveyModel
    - QuestionModel
    - OptionModel
    - SubmissionModel
    - ResponseModel
  - Adds Survey Tools 
    - AddSurvey
    - AddQuestion
    - AddOption
    - OpenSurvey
    - CloseSurvey
    - SurveyResults
  - Adds Survey Submission tools  
    - AddSubmission - serves question
    - AddAnswer - this and next recored the response and advance the next question or finished, serves question or state back.
    - SkipAnswer
  - Tree View On select uses the SurveyResults method to build the survey Html visual.
    - Draft state shows Q and A.
    - Open and Closed states show QA and Scores and texts.
  - Not advised but if you want to take a survey it's available via Api where I was stepping through it.        
    
    
- Db 160.9 11/30/2026 - Builds out SyncArchive line in the loom app.  This line is for syncing large ICloud folders down to local storage.  
  - User may run Sync multiple times to bring the files down in batches. (set at 4k file or 40GB for cloud offload) 
    - Tune it to your needs in the Cx constants. 
  - The UI a human can build a plan off the policies.(Right click Archive Item in tree and shoud be able to add a policy.)    
    - The UI will also build a plan on command to replicate the files to another archive by the policy.  
    - The Offload policy's plan for the oldest files first down to the bit budget.  
    - Plans need approved before they can run. 
    - Start runs all approved items in a plan.  The plan can be stopped and resumed.  
    - The plan can be deleted from the results page.
  - AssetArchive items get a new visual html Timeline to view the file within an archive.
    - Uses Magick.NET to read the image and generate a thumbnail for the timeline.  The timeline is a scrollable view of all the files in the archive. 
  - Minor Package updates to address security issues.  

- Db 160.8 11/28/2026 - Found in the tests that fipping attribute on placeholder files brings file local, also reading the bytes also brings it.
  - Adds support for large ICloud folders in that the sync needs to run multiple times to bring the files local.
  - Built out and ran Replication Policies, built out but have not yet tested the Offload.  Offload includes plans to delete the oldest ones first down to the budget.
  - Adds gates and limits to the Sync Archive in that it only brings down N items per batch (I have it set to 4k), adds a timeout to 10min, max bits. (See Cx constants for in code updating)  
  - Attempts a BuildOffloadPlanCommandHandler  
  - Adds delete parts to the execute next 
  - Cleans up the delete method.
  - AssetArchives are folders with pictures in them.  I needed a way to merge hundreds of gigs of pictures and videos.  
    - So I was able to make a Primary Collection and set the storage as byDate to receive.    
    - then for each folder add a archive for it, sync it, and add a replica policy and build plan to copy files to new folders.
    - run the plan to merge the files.  Delete the plan from the results page if you want to delete the archives.
    - ICloud folders pull data from cloud on the Sync, and since most are larger than 200GB that pull can be long so we did it in batches.  it's set right now at 4k files per sync.
      - again use the offload policy with caution since I have not used it yet. As is it's allowed me to merge all my pictures and made it easy to copy those piles off to detachable backups.    
  
- Db 160.7 11/20/2026 - App Bug fixes no migrations (database updates.)
  - Fixes tree view context menu location on first popup problem.
  - Adds more drag n drop freedoms. allows for workgroups to move to org or project folders, Patterns the same.
  - Security Review of the signalR connections corrections.
  - Adds .mp3 type to those for the Archive Ops.
  - Attempts to bug Create New item fails to populate util after refresh issues.
  - Added PresModelClaudeModel to the duplication list since on that gateway the maintanence is manual and easiest way to create a presence for Fable then delete by duplicating an existing and changing the model.  
   
- Db 160.6 11/15/2026 
  - Adds AssetArchiveModel with two child Policy types OffloadPolicyModel and ReplicaPolicyModel(have yet to write the OffloadPolicyModel Resync).
    - Adds a AssetKind lookup with AkICloudSync, AkArchive, AkReplica, akRemovable as the different kinds of AssetArchiveModels.
    - OffloadPolicyModel has a target property that points to a target archive and moves files off the parent AssetArchive to the target on sync by age and to the bit budget.
    - ReplicaPolicyModel has a target property that points to a target archive and replicates all the files in the parent into the destination AssetArchiveModel typed item.
    - Adds 4 new Migrations to existing 160.6 database
    - Identify a folder and Resync will log them all in the AssetArchive table.  The ReplicaPolicyModel when BuildPlan is run against it will produce a plan for the Archive Ops line. 
    - Adds Archive Ops line where plans can be reviewed played and result reviewed. 
  
- Db 160.5 10/25/2026
  - No Db updates, 
  - Adds RelocateMedia handler and right click on a comfy media to let the asset move to it's parents location after a drag and renamed to the name of the item. To move the keepers out of the comfy output folder.
  - Updates Locate Parent's path to recurse up till it finds it instead of looking at just the parent. 
  
- Db 160.4 10/23/2026 
  - Adds CtOverrideBool type as a ComfyTargetOverrideTypes option to support boolean typed values.
  - Adds code to check if input file is outside the input folder and to copy and rename override on it's way in if it's different so now workflows can support files as input better.
  
- Db 160.3 10/20/2026
  - Reorganizes the tabs to group the 3 main ones under a Main Line tab with 3 inner tabs, review run and results. 
  - Reorganizes the Settings Tab, adds ListView with active peers and lines.
  - Adds a Reload button that hides until it detects db change and the reveals its self to show db needs refreshed.
  - Corrects possible bug added that rejects due to bad logic when starting mainline. 
  
- Db 160.2 10/18/2026
  - Adds interprocess communication across the instances via each carrying a SignalR SwarmHub.
  - Makes a Mesh with each instance connecting to each other.  Currently used to drive synchronization of the enabled lines.
  - Adds AppPeers and LineLeases tables to track the instances and LineLeases maintains a set of active leases for the lines by machine.

- Db 160.1 10/11/2026
  - Warning, Removes 2 properties (Cx.ItCoverImgUrl from Realm and Story types.), so users need to delete them before migrating their databases or else referencial links will fail the migration. so far looks like possibly the following 2 id so delete looks like:
    - Would recommend running the migration first and if it fails then attempt the delete and try again. As it only matters if you have pre existing Realms and Stories in your databases with those properties. 
```
  delete FROM [dbo].[ItemProperties] where ItemPropertyDefaultId in (941576447, 2140676322)
  -- or below from ssms should work as well
  delete FROM [dbo].[ItemProperties] where name ='CoverImgUrl'
```
  
  - Adds MusicAlbum and AlbumTrack types to support music albums and tracks.  
  - Adds LinkedOn item, this along with Album exist on a realm which is a unit of publishing supported by the Write operations. Basially build the Realm as list of publishable types and the write will write it.  I also included the folder to write recursive children so one could write a folder of realms etc. 
  - Stack ComfyMediaObjects on them. images, first a cover image, then a set of images for the album and then a set of images for each track.  The Write will write them all out to the folder as part of the publish. Songs on the Tracks, again takes first found.
  - Adds ItExportedOnWrite property to the ComfyMediaObject, story and album to control when they are ready and can be published layer.
  - Note: New properties should appear if you duplicate an item and delete the old.
  - Fix bug in url prop editor so now it runs shell on the command which opens a browser.
  - Lifted requirement on the ComfyOpFolder so they can reside anywhere instead of just on the gateway. 
  - Added AddComfyOpFolder to the theLoomApp is still candidate for the tools.
  - Added comfy props when duplicating a comfy todos.
  - Adds RealmPublishing Ext with templates for the exported realm website. click Write button on a folder holding realms to publish it to the file system at the folder location.

-- - 

- Db 160 9/27/2026 
  - Adds Comfy Gateway.  See [AboutComfy](AboutComfy.md) 
- ver 1.154.4 (9/14/2026)
  - Adds Rank to ItemProperty and uses it for sorting in mcp calls and PropertiesTab. 
  - Adds PatternModel, PatternDimension, PatternOption, PatternDraw Model Types.  Use app or agent to build them out.   
    - AddPattern, AddPatDimension, AddPatDimOption, GetNextDraw, RejectDraw, AcceptDraw new agent tools.
    - Usage like Setup: Create a Pattern and set of Dimensions and Options per, then GetNextDraw makes a new PatternDraw object and picks an option randomly from least used set. 
      - if it doesn't work out they can use RejectDraw to issue a new one and mark the draw as rejected. 
      - They can mark it accepted with AcceptDraw tool and include their work for reference. 
    - What this solves: Instead of asking agents to write a unique item by reading all the other items, we can ask the to getNextDraw to grab a set of dimensions for them to write about. 
    - Loop desks, set desks accept-desk to itself, for steady stream of topics.
    - Example brainstorm roadmap workflow looked something like:
```
Process:
1. Use getSummaryById with fileId to see current state of roadmap. 
2. Use getNextDraw with patternId to get a set of constraints as draw to target the roadmap towards. 
3. If draw is not feasible, use rejectDraw to mark it as so and generate a new one. 
4. Write a full roadmap using the template below.
5. Persist with addMdFile. One file per roadmap. Filename: roadmap<short-slug>.md
6. After submission, mark the draw complete via acceptDraw. 
7. After call completeTodo with newly created file as reference item to mark todo complete.
```

-- -
- ver 1.154.3 9/7/2026
  - Reworks Start Chess Game and Make Move to pass the details of the game into the todo so players do not need to use getChessGame to get the game but can respond in 1 call make move.
  - Minor cleanup in the constants. 
  
- Db 154 9/2/2026  - Entertainment divisions forming in the guild!!!
  - rework ItemProperty defaults to use hash instead of autoincrement to smothen out future versions and being able to continue a db without starting over.
  - Adds Game Room as a folder and ChessGame objects so we can have them play chess.
  - Adds Chess Tab with the game board and manual play override to the Loom App.
  - Adds addGameRoom addChessGame chessStartGame chessMakeMove and getChessGame which is enough to create and start and play a game.
    - note: one still needs to set up a chess desks with valid team members to play. 
  - Rework Drag Drop and Duplicate methods to make node build out faster.
  - Session creation bug on 2nd machine failed to find human user.  
  - Chess is for fun and exploration purposes. 

-- -    

- Db 153 8/25/2026
  - rework storytime and completeTodo handlers to reduce trips to sql server with new getItemsByIds to grab multiple items at one time. 
  - Adds to Write button for on Realm to write a Index.json and all the children StoryRollup type items.  if on a StoryRollup it makes the Story.json file at location of last folder before the realm.
  - Adds a cleanup desk for use on the sync desk. human is attributed to first todo on that desk. so if on another machine and attempt to empty the sync desk it fails because the setting isn't in settings table for it.  
    - there is only one sync desk per org so they are machine independent. Attribution is gathered from the todoId passing it in on the creates.  When humans do it with app they pass in value of todo created and attributed to them on the sync desk.
  - Adds the new ItemProject static class with static expressions to standardize the transformation.
  
- Db Version 153 8/18/2026 
  - Adds Empty Desk method to clean up the sync desk. added Deleted Todo's for Desks to clean up done work all via delete.
  
- Db Version 153 8/13/2026
  - Adds StoryRollup type off the story items. 
  - addStoryRollup mcp call where agent is to customize the realm on the call.
  - Adds Credits and Observation rollups to serve as base for deployments to built from.
  - Adds Attribution to the default types so credits auto rolled up.
  - On startup, added the app as a gateway and the user as a presence.  
    - then adds theLoomApp user to the default sync desk and adds a todo. 
      - this enables additions done by the app to register in the attribution.  
      - The credits are all new the AddedBy properites.
  - Adds new ResolveAttributionQueryHandler. 

-- -

- Db Version 149 - 152, 8/13/2026
  - Adds Storytime types and tools to the guild.
  - Adds MoveUp menu command to sort the tree.
  - Adds Storytime Desks to Org library for import
  - Adds Documentation of a working chain to produce stories.
  - [Storytime Described](Documents/Storytime/StorytimeDescribed.md)
  
- Db Version 145, 146, 147, 148 (7/(22,27)/2026)  The Loom can Clone and Checkout Github Repositories.  
  - Adds LibGit2Sharp component to add Repositories to the mix.
  - Adds CredentialStore folder with GithubToken items for username Pat style access models. (utilizing site crypto to save away in cipher, redacted for mcp layer.)
  - Adds GithubRepoModel, GithubRepoBranchModel typed nodes.  Support Clone, RefreshStatus, Checkout to start. 
  - Adds db ver 148 brings TheLoomMCP 4 new commands, CmdAddGithubRepo CmdDoGitClone CmdDoGitRefreshStatus CmdDoGitCheckout
  - Adds GitFolderModel and GitFileModel, Adds Sync to bring models into graph from within RefreshStatus call which is in both clone and checkout.
  
- Db Version 143, 144 (7/19/2026)
  - Adds SetTodoReady and updates CompleteTodo, PushbackTodo, ReviewPass, ReviewFail to return forward todo id in result.
  - Adds GuildNote property to Rss items for agents to keep notes as they process items.
  - Adds Methods AppendGuildNote and UpdateGuildNote to allow for easy writing to the notes. (seperator bug but it's working)
  - Adds Archive and Unarchive Mcp calls. (mcp side limited to RssItem, RssLinkedHtml, DeskTodo.)  
  
- Db Version 142 (7/13/2026)
  - Adds ValueHash property to the ItemProperty table to support an indexed search on values.
  - Adds RssLinkHtml item type to support link discovery and content extraction.  
  - Adds RssResolveLink, RssExtractLinks commands to the MCP tool for Rss operations on items having RssLinkedHtml and RssItems types.
  - RssResyncChannel only emits one layer of items now.
  - Drops the ItKey property. reset to use the ItHasUrl property for either the RssLinkedHtml or RssItems types.
  - Adds export/import of the new types, with folder and file names to support in future.

- Db Version 140 - 141 (7/12/2026)
  - Adds RssFolders, RssChannels, RssItems RssLinkHtml item types.
  - Adds CodeHollow.FeedReader to grab and parse the feeds.  
  - Adds SmartReader for general link content extraction and link discovery.  
  - Adds Commands in App and MCP tools for Rss operations 
    - AddRssFolder, nestable.
    - AddRssChannel, RssResyncChannel on channels 
    - RssResolveLink, RssExtractLinks on linkedHtml items.
  - Lacks export/import of the new types, but added folder and file names to support in future.  
  
- Db Version 139 (6/27/2026)
  - ✅ v139 remodel (Capabilities/Sessions split, single harness, WorkGroup nesting, Team rename, per-model SkipPerms)
  - ✅ Chain linkage reworked for the new harness structure 
  - ✅ Import/export folder-string fix (proven by importing the Documenter desks)
  - ✅ Claude/Code gateway runs a todo (Sonnet, item 137)
  - ✅ LM Studio gateway runs a review todo (Qwen, 138→140 pass)
  - ✅ Multi-desk handoff across two different gateways, correct TodoId lineage
  - ✅ appendItemContent: atomic concat, op-owned separator, CASE guard, TypeName fix, help command
  - ✅ Both gateways verified — the remodel is genuinely done
  - Verified fail celing is intact an stopped on schedule.
  
- Db Version 138 
  - Minor cleanup after 137 (6/25/2026)

- Db Version 137 (6/24/2026)
  - Adds Claude Code Gateway
    - Adds 2 new types a ClaudeGateway and PreClaudeModel types.
    - Adds new HasClaudeCode property to the app harness and updated the on update to pass it's value and create if checked.
    - Model discovery is just hard coded 2 models opus and sonnet atm.
    - Updated the queue query to include the claude types of gateway and presence in the todo queue results.
    - Update the call to switch depending on the gateway.
  - Adds ContextLength default for LmStudio calls to PresenceLmStudoModel set length per model vs Cx constant.
  - Tunes the Help command and method descriptions.
  - Adds AppendItemContent for Md files MCP tool. 
  - Testing found Claude code .mcp.json file first time in startup folder gets written, is pointed at nothing by default.  One needs to add the path to theLoomMcp.exe publish location.
  
- Db Version 136 (6/15/2026)
  - Adds Missing Mcp Cmd for AddOrgDeskRole
  - Removes Role from DeskRole.
  - Adds Import for DeskRoles.  They Read and Write with the Organization like the desk and operators.
  - Multi machine testing. 
  
- Db Version 135 (6/14/2024
  - Makes DeskRole and OrgDeskRole as first class graph items
  - Adds CmdPickerEditor to show a list and to select a set of them.
  ![OrgDeskRole](https://mmeents.github.io/files/OrgDeskRoleEditor.png)
  
- Db Version 134 x3 (6/13/2026)
  - Adds Results Tab like Ready and Schedule 
    - shows completed todo's with archive and delete operations. 
    - adds delete operation to Review Ready tab. 
  - Adds ScheduledItem entity, ScheduledItems table. 
    - Handlers to get, add and update status of ScheduledItem 
      - then reverted it all.
  - Adds blue fire icon.
  - Adds Ready Review and Schedule Tabs
    - listbox to show todos that are ready and a tab to host a play button and a queue of the ones review marked ready. 
    - Confirmd playable and automation en mass begins with documentation desk and build out of the CommandHelps org folder and documentation. (6/12/2026)
    
- Db Version 134 
  - Adds Write button for Org Doc, mdFiles, html and json files. dialog open location.
  - Adds Foreach Todo dialog to add sets of todo's, found issue where desk was not being marked as completed when agent marks complete.
  - Initial documentation desk is working, need to test and verify review desk. need to get a automaion play button going soon.
  - Adds Default ticket header to all desk to desk transfers.
  - Adds TodoDepth property to todo to track todo chain depth.
  - Tunes RunTodoAttemptCommandHandler to integrate well with 5 todo handlers. (CompleteTodo, RejectTodo, ReviewFail, ReviewPass, and FailTodo) 
  
- Db Version 133 June 7
  - chops out DeskRoles as the ones chosen are too broad.  focues the existing for use with initial testing.
    - RoleOrgDocWriter
    - RoleReviewOrgDocWriter
    - RoleOrgResearcher
    - RoleReviewOrgResearcher
  - Adds 2 more mcp commands for org setup.
    - CmdAddOrgDesk 
    - CmdAddDeskTodo

- Db Version 132 
  - Adds CurrentTodo to desk. 
  - 4 MCP Commands CmdCompleteTodo, CmdRejectTodo,( CmdReviewPass, CmdReviewFail still need to do impls)
  - Adds internal CmdFailTodo and wired into the Run and CmdCompleteTodo and CmdRejectTodo.
  - Adds WeItemType.RanWithoutClose to run statuses for the desk network
  - Worked out the import of Operators and Desks along with OrgDocs when importing orgainzation.

- Db Version 131 
  - Adds props in todo for FromTodo, CloseReason.  
  - Export now includes Digital Operators and Desks. Went json for the desk and operators.  
    - Still need to update the import side to import them.  

- db Version 130 - cleans up lenth of many long property names. 
  - Adds Dialog to Preview Todo. 

- db Version 129 
  - Mainly Desks Todos items new editors. 
  - Adds Preview Editors for prompts, 
  - Adds Reference Editor that allows for picking the type then pick the items from the existing by previous type pick. 
  - Removes sysPrompt and userPrompt as is duplicate now with preview editors. 
  
- Db Version 121 May 19 
  - Dialog and rework tools to pass all needed info in the add call so can configure first attempt. 
  - Adds Organization to the left.

- Db Version 117 May 13
  - Hooked the Mediatr event chain to log to MediatorLogs table. Build writes everything to disk and calls dot net build. records result. 
  
- Db Version 115 around May 5th  
  - Types set up for the creates for most c# library items completed.  
 
- Db Version 1 around April 4th, 2026
  - Started with Item Relation model from storytime and merged in the Models properties from DaemonsMCP database.
  - worked out initial set of defaults for the types.  
  - Worked out initial TheLoomApp, TheLoomMcp and Weavers.Api and Weavers.Core libraries and apps.  
  