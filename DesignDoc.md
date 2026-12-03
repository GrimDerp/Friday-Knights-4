# Friday Knights 4 Design Document

## 🌌 Core Vision
Friday Knights 4 is a C#-powered Godot simulation built on the foundation of the **Heliotrope**—a logical liminal space where every movement and tool interaction creates a full sensation of existence. Inspired by the **SNES era**, the game blends 16-bit charm with a modern, high-fidelity "Ion" physics system.

## 🎨 Aesthetic & Atmosphere
- **Style**: SNES-era (16-bit) pixel art.
- **Color Palette**: Vibrant, with a focus on "Hot Pink" and "Silver-White."
- **The Intro**: A satisfying "Cartridge-Smack" into the console, with sunglasses reflecting the first sparks of energy.

## ⚓ Key Systems
### 1. The Boot Flow & Navigation
- **SceneTransition**: A global singleton manager (`SceneTransition.cs`) handling smooth transitions between stages.
- **StartScreen**: The entry point where the user "wakes up" the simulation.
- **ShipDeck**: The primary 3D environment and navigation hub.

### 2. The State Machine
- **Unified States**: A core system (`StateMachine.cs`) managing the flow between **Explore**, **Dialogue**, and **Battle**.
- **Dialogue System**: A dedicated `DialogueBox` using the `EventBus` to communicate and a typewriter effect for text delivery.

### 3. The Ion System
- **Hot Pink & Silver-White Ions**: The fundamental particles of energy that represent movement, status, and tool interaction.

### 4. The Ship (Heliotrope)
- The overarching logical structure where all agents, entities, and scenes reside.

## 🛠️ Technical Foundations
- **Engine**: Godot 4.7 (C#)
- **Resolution**: 640x480 (Classic aspect ratio)
- **Architecture**: Shared components (via `autoloads`) and a centralized `SceneTransition` manager.
- **Communication**: `EventBus` (The "Nervous System") for global, decoupled communication.
- **Data Management**: `GameManager` (Global Instance) handles the `PartyRoster` and `TotalCredits`.
- **Interaction**: `Interactable` objects with "Use" auras, allowing the player to trigger dialogues and actions in the 3D environment.
- **Coding Standards**:
    - **No Duplicates**: Always reuse `GameManager.Instance`, `EventBus.Instance`, and `AgentData`—never recreate them in the local scripts folder.
    - **Signal Communication**: Use `EventBus.Instance.EmitSignal(...)` with precise lambda parameter counts.
    - **C# Style**: Use `//` for comments only; strictly avoid Python-style `#` to prevent `CS1024` errors.
    - **UI Visibility**: Set `ProcessMode` to `Always` on `PartyMenu` and `DialogueBox` so they remain interactive when the game is paused.
    - **Consistency**: Build the project after every major feature to ensure a smooth "Green" development flow.

## 🚀 Implementation Plan
- [x] **Foundation**: Project setup and folder scaffolding.
- [x] **Boot Flow**: StartScreen and initial scene navigation (`StartScreen.tscn` + `SceneTransition`).
- [x] **The Player**: `PlayerController.cs` with 4-way movement and 3D depth.
- [x] **State Machine**: Unified system for handling `Explore`, `Dialogue`, and `Battle`.
- [x] **Dialogue System**: `DialogueBox` with `EventBus` integration and typewriter effect.
- [x] **Battle System**: Initial turn-based logic and `BattleScene.tscn` integration.
- [x] **Management**: `GameManager` and `PartyMenu` for core status tracking.
- [x] **Interaction**: `Interactable` system for exploring the `ShipDeck`.
- [ ] **The Intro**: Cartridge-smack animation and Ion-reflections.
- [ ] **Ship Deck**: Detailed 3D layout and environmental storytelling.
- [ ] **Entity System**: Introduction of the first characters and their unique "Ion" profiles.
- [ ] **Ghost Encounters**: Introduction of the "Head Full of Ghosts" plotpoint and the spectral Ghost Agents.
- [ ] **Pac-Man Integration**: Seamless weaving of Pac-Man-inspired mechanics and aesthetics throughout the game world.
- [ ] **Combat Depth**: Expanding the `BattleScene` with an ATB gauge and Command Menu (Attack / Compute / Guard / Item / Run).

## 📄 Key Code References
- **SceneTransition**: `autoloads/SceneTransition.cs` (Handles `ChangeStage`)
- **PlayerController**: `scripts/PlayerController.cs` (Handles 4-way 3D movement)
- **State Machine**: `scripts/StateMachine.cs` (The State Manager)
- **EventBus**: `autoloads/EventBus.cs` (The global communication hub)
- **DialogueBox**: `ui/DialogueBox.tscn` (The voice of the world)
- **AgentData**: `scripts/AgentData.cs` (The core blueprint for every entity)
- **GameManager**: `autoloads/GameManager.cs` (The global status and crew hub)
- **Interactable**: `scripts/Interactable.cs` (The core interaction logic)
