# Project Overview: Haunted House

Unity project (editor 6000.6.9f1) using the Universal Render Pipeline and the new Input System. It is a 3D stealth game built on the "3D Stealth Game" tutorial, with the user's own scripts under `Assets/Scripts/erezg/`.

Source of this overview: Unity project data from the unity-mcp `GetProjectData` call (576 of 657 assets shown, depth 5), plus the scripts in `Assets/Scripts/erezg/`. The listing was truncated, so some folders below are summarized rather than listed in full.

## Top-Level Layout

| Folder | Contents |
|---|---|
| `Assets/Scenes/` | `MainMenu.unity`, `MyLevel.unity` (the project's own scenes) |
| `Assets/Scripts/erezg/hauntedHouse/` | The user's gameplay code (see Scripts below) |
| `Assets/Prefabs/` | `Enemy`, `Beholder`, `Gargoyle`, `Gohst` prefabs |
| `Assets/_3DStealthGame/` | Tutorial content: Art, Audio, Prefabs, Settings, Tutorial_Demo, Tutorial_Info, UI |
| `Assets/Settings/` | URP assets (PC and Mobile), renderer data, volume profiles, global settings |
| `Assets/Player.asset` | Behavior authoring graph for the player |
| `Assets/InputSystem_Actions.inputactions` | Input actions asset (`Player/Move`) |

## Scenes

- **MainMenu.unity** (`Assets/Scenes/`): start menu.
- **MyLevel.unity** (`Assets/Scenes/`): the level the user is building.
- **DemoScene.unity** and **MainMenu.unity** under `_3DStealthGame/Tutorial_Demo/Demo_Scenes/`: tutorial originals, with baked lightmap data.

## Level Prefabs

`Assets/_3DStealthGame/Prefabs/Levels/`: `Level A.prefab`, `Level B.prefab`, `Level C.prefab`.

Room prefabs in `Environment/Rooms/`: Bathroom, Bedroom, Corridor, Dinning, Kitchen, Start, Finish, plus a `Room Blanks` folder. Wall, post, and corner pieces are in `Environment/Walls/`, and decorations are grouped by room under `Environment/Decorations/`.

## Characters and Enemies

- **Player:** `Demo_Player.prefab` and `Demo_Player.controller` (tutorial) and `Player.asset` (behavior graph in `Assets/`).
- **Enemies:** `Enemy.prefab`, `Beholder.prefab`, `Gargoyle.prefab`, `Gohst.prefab` in `Assets/Prefabs/`. Tutorial ghost and gargoyle prefabs live under `Tutorial_Demo/Demo_Prefabs/` with matching animator controllers.
- **Animations:** character idle and walk clips, gargoyle idle, and ghost walk and shower clips under `Art/Animation/Animations/`.

## Scripts

**Project code** (`Assets/Scripts/erezg/hauntedHouse/`, root namespace `erezg.hauntedHouse`):

| Script | Role |
|---|---|
| `GameEvents.cs` | Static event hub: `PlayerCaught`, `PlayerEscaped`, `FadeInComplete`, `FadeScreenReset` |
| `Player/PlayerController.cs` | Stops control on catch, returns the player to spawn after fade |
| `Player/BehaviorInputReader.cs` | Reads `Player/Move` from the Input System |
| `Player/Actions/WalkAction.cs` | Behavior graph node for player turning and walking |
| `Player/Actions/EWalk.cs`, `WaitForMoveInputAction.cs`, `LogMovementAction.cs` | Other behavior graph nodes and enums |
| `Enemies/DetectPlayer.cs` | Field-of-view trigger with line-of-sight check; raises `PlayerCaught` |
| `Enemies/YHover.cs` | Up-and-down hover motion with obstacle check |
| `Enemies/YRoator.cs` | Side-to-side swing motion |
| `UI/Main.cs` | Fades the `CaughtScreen` / `EndScreen` UI Toolkit overlays |

**Tutorial code** (`Assets/_3DStealthGame/Tutorial_Demo/Demo_Scripts/`, namespace `StealthGame`):

`PlayerMovement.cs`, `WaypointPatrol.cs`, `Observer.cs`, `GameEnding.cs`, `LightFlicker.cs`, and in `Bonus Features/`: `Key.cs`, `Door.cs`, `MainMenu.cs`.

**Editor tooling:** `Assets/_3DStealthGame/Tutorial_Info/Scripts/` (`Readme.cs`, `Editor/ReadmeEditor.cs`).

**Generated:** `InputSystem_Actions.cs` (from the input actions asset).

## Art and Audio

- **Models:** Bathroom, Bedroom, Corridor, Diningroom, Kitchen, VFX and Walls FBX sets under `Art/Models/`, plus `Key.FBX`.
- **Materials:** one folder per room, plus Characters, Floors, Walls, and VFX. Materials are shared across scenes.
- **Shaders:** `ToonShader.shadergraph` (with its subgraphs), `GhostShader`, `FogPlane`, and `Shader_FloorTriplanar`.
- **Post-processing:** `Scary Volume Profile.asset`.
- **Fonts:** Emily's Candy, Irish Grover, and Underdog.
- **Audio** (`Assets/_3DStealthGame/Audio/`): ambience, footsteps, ghost movement, candle and light buzz, win and lose stingers.

## UI

- `Assets/_3DStealthGame/UI/MainUI.uxml` and `PanelSettings.asset`.
- Tutorial UI under `Tutorial_Demo/Demo_UI/`: `Demo_MainMenu.uxml`, `Demo_MainUI.uxml`, `MainMenuUSS.uss`.
- Textures for the caught and won screens and the UI button are under `Art/Textures/UI/`.

## Render and Settings

- URP assets: `PC_RPAsset`, `Mobile_RPAsset`, with matching `PC_Renderer` and `Mobile_Renderer`.
- Global settings: `UniversalRenderPipelineGlobalSettings.asset`.
- Lighting: `LevelA Lighting Settings.lighting`.
- Volume profiles: `DefaultVolumeProfile.asset`, `SampleSceneProfile.asset`.

## Notes

- Gameplay in the `erezg` code is event-driven. Systems talk through `GameEvents`, not direct references.
- Exit trigger (raises `PlayerEscaped`) and the endgame trigger from the last commit are not yet present in the scripts.
- The `project_settings.md` design doc is also in `Assets/`.


## Code Styles and Quality

- All of the code for this project is nested under `namespace erezg.hauntedHouse`. This is the root namespace.
(e.g. `Assets/Scripts/erezg.hauntedHouse/Player/Actions/` → `erezg.hauntedHouse.Player.Actions`).

- Unless specified otherwise, assume every component is an empty class. Do not add methods, properties or fields.
- Ignore any code inside the `_3DStealthGame` folder for any guidance on code formatting, quality and practices.

- namespace declaration will have opening curly brace an the fallowing line. Classes, methods, ifs,
  else, loops, and any other scoped snippet that require opening brace will place it at the declaration line.  closing braces for the last class in a namespace will fallow the closing brace for  the namespace itself. other closing braces are placed in a new line (e.g.  

`namespace xx.yy `
`{`
`class Enemy : superclass {`
`   int method(){`
`   /// body`
`     if(condition){`
`       //do something`
`     }`
`     else{`
`       while(n!done){`
`         //loop body`
`       } while`
`     } else`
`   }//method `
`}}// class Enemy, namespace xx.yy`

)
- Prefer guard clauses over nested conditionals. Prefer placing 
  return without braces on the same line as the guarding if.
- Prefer foreach over for whenever possible.
- Prefer to define properties as public with private 
  setters.
- Prefer to use events over polling whenever working 
  with Unity's input system.
- Prefer to define properties as public with private setters.

- Prefer to use Hash ID's when working with animator parameters. Store those ID's in a read-only private field.
- Prefer calling GetComponent inside Awake and OnSetup methods. Fallow the GetComponent call with a non null assertion and
  log a LogError message if the assertion fails.

- Prefer `UnityAction` over `Action`, including for event types; always use the `event` keyword.
- Every event gets a static `Raise<EventName>()` invoker method; handlers are named `On<EventName>`.