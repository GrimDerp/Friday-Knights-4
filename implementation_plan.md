# Implementation Plan: Friday-Knights-4 (SNES-Era Starship AI RPG)

## 🛠️ Godot MCP Tool Call Pattern
To ensure consistent and error-free updates to the Godot scene tree while the editor is open, follow this 3-step pattern:

1. **Inspect first**: Call `get_scene_tree` (or `list_nodes`) to understand the current scene structure.
2. **Mutate atomically**: Use `add_node`, `set_property`, or `attach_script` instead of direct `.tscn` text editing.
3. **Save & verify**: Call `save_scene`, trigger a build/run, and check `get_logs` (or editor output) for immediate feedback.
Bootstrap `Friday-Knights-4` (`F:\AiStuff\Projects\workbench2\Friday-Knights-4`) as a SNES-era base RPG about AI agents trapped on starships in the surprisingly near future. Port reusable singletons (`EventBus`, `GameManager`, `SceneTransition`) from `Heliotrope-3-Friday-Knight`, establish standard industry patterns (State Machine, Party/Inventory Resources, Turn/ATB Combat), and configure `godot-ai` MCP for live editor tooling.

## User Review Required
> [!IMPORTANT]
> **Naming**: Standard industry patterns (`StateMachine`, `CharacterStats` Resource, `DialogueManager`, `EncounterSystem`) will be used with placeholder names—you and Friday can rename any system/character/starship faction before or after scaffolding.

## Proposed Changes

### 1. Reusable Autoloads (Ported & Adapted)
- `autoloads/EventBus.cs`: Global `[Signal]` bus (`StageChanged`, `DialogueStarted`, `DialogueEnded`, `EncounterTriggered`, `PartyUpdated`).
- `autoloads/GameManager.cs`: Persistent party state, credits, ship flags, and save/load hooks.
- `autoloads/SceneTransition.cs`: Async stage/scene switcher (`StartScreen` → `ShipDeck` / `Overworld`).
- Register all three in `project.godot` under `[autoload]`.

### 2. Core RPG Architecture (Standard Patterns)
- `scripts/StateMachine.cs` & `scripts/State.cs`: Generic node-based FSM for player/NPC/combat states.
- `resources/AgentData.cs`: `[GlobalClass] Resource` for AI agent party members (HP, Compute/MP, ATK, DEF, Model/Personality tags).
- `scenes/ShipDeck.tscn`: Minimal SNES-era top-down/2.5D starship deck testbed with a player `CharacterBody2D`/`3D` and camera.

### 3. `godot-ai` MCP Integration
- Verify `addons/godot_ai` is enabled in `project.godot` and reachable on its configured MCP port.

---

## Verification Plan
1. Run `dotnet build` on `Friday-Knights-4` (verify `0 Error(s)`).
2. Launch `StartScreen.cs` → `ShipDeck.tscn` in Godot 4.7 and verify `EventBus` + `SceneTransition` work without errors.
