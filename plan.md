# Implementation Plan: Friday-Knights-4 Build Fix & Menus

## Goal Description
Resolve the Godot 4.7 C# autoload instantiation errors (`EventBus`, `GameManager`, `SceneTransition` failing to load as `Node`) and build the next milestone: SNES-style **Pause / Party Menu** (`ui/PartyMenu.tscn`) displaying `GameManager.Instance.Party` (`AgentData`) stats and `Credits`.

## Root Cause of Autoload Errors
In Godot 4 C#, `Failed to instantiate an autoload, script 'res://autoloads/*.cs' does not inherit from 'Node'` occurs when the C# project (`FridayKnights4.csproj`) has not been built or has a compile error in any `.cs` file, preventing Godot from loading the compiled `.NET` assembly.

## Proposed Changes

### 1. Build & Autoload Verification
- Run `dotnet build` on `Friday-Knights-4` to surface and fix any C# compile errors across `scripts/`, `autoloads/`, and `resources/`.
- Verify `main_WorldRoot.tscn` -> `StartScreen.tscn` -> `ShipDeck.tscn` boots with all 3 autoloads (`EventBus`, `GameManager`, `SceneTransition`) instantiated.

### 2. SNES Party / Pause Menu (`ui/PartyMenu.tscn` + `scripts/PartyMenu.cs`)
- **UI**: `CanvasLayer` + `PanelContainer` (SNES-style bordered window) with:
  - Party list (`AgentName`, `ModelTag`, `HP / MaxHp`, `Compute / MaxCompute`).
  - `Credits` display from `GameManager.Instance.Credits`.
  - **Resume** and **Quit to Title** buttons.
- **Input**: Toggle with `ui_cancel` (`Esc`) when in `ExploreState`, pausing movement via `StateMachine` / `EventBus`.

---

## Verification Plan
1. `dotnet build` exits with `0 Error(s)`.
2. Press **F5** in Godot 4.7: zero autoload errors in Output, `StartScreen` -> `ShipDeck` works, and pressing `Esc` opens/closes `PartyMenu`.

---

## Next Steps (Milestone 2: Core JRPG Loop)
1. **ATB / Command Menu (`scripts/BattleScene.cs`)**: Add Attack / Compute / Guard / Run buttons, ATB turn gauge, and floating damage numbers.
2. **Crewmate Recruitment (`scripts/Interactable.cs`)**: Allow interacting with stranded AI agents on `ShipDeck.tscn` to add them to `GameManager.Instance.Party` and emit `EventBus.SignalName.PartyUpdated`.
3. **SNES Typewriter + Synth Blip (`scripts/DialogueBox.cs`)**: Letter-by-letter reveal with retro audio blip per character and `ui_accept` to skip/advance.
