# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project overview

Unity project (editor version 6000.6.9f1, per `ProjectSettings/ProjectVersion.txt`) using the Universal Render Pipeline and the new Input System. It is a 3D stealth game built from the "3D Stealth Game" Unity tutorial, with the user's own additions (e.g. `Assets/Scripts/mono.cs`, the `Assets/Scenes/` folder, and "DEMO ADDITION" blocks in the tutorial scripts).

## Commands

There is no CLI build, lint, or test setup in the repo. Work happens through the Unity Editor:

- Open the project by launching Unity 6000.6.9f1 and selecting this folder. Unity regenerates `Assembly-CSharp.csproj` and `Assembly-CSharp-Editor.csproj`; do not hand-edit them.
- Play mode: open a scene (e.g. `Assets/Scenes/MainMenu.unity`) and press Play.
- Builds: File > Build Profiles. Scene order comes from the Build Profile scene list, not from `EditorBuildSettings.asset` alone.
- Tests: no test assemblies (`.asmdef`) or test scripts exist, so there is no test command to run yet.
- Lint: no linter or analyzer config is present.

## Architecture

**Code lives in two places.** `Assets/Scripts/` holds the user's own scripts (currently only `mono.cs`, an empty MonoBehaviour template). Almost all gameplay code is in `Assets/_3DStealthGame/Tutorial_Demo/Demo_Scripts/`, under the `StealthGame` namespace. Editor-only tutorial tooling is in `Assets/_3DStealthGame/Tutorial_Info/` (`Readme.cs` is a ScriptableObject plus a custom editor).

**Gameplay loop (stealth core):**
- `PlayerMovement` reads the `MoveAction` from `Assets/InputSystem_Actions.inputactions` (Input System, not the legacy Input Manager), moves a Rigidbody, drives an Animator bool (`IsWalking`) and footstep audio. It also owns the key inventory (`AddKey` / `OwnKey`).
- `WaypointPatrol` moves guards along a `Transform[]` of waypoints via Rigidbody `MovePosition`/`MoveRotation` in `FixedUpdate`.
- `Observer` is a trigger volume around a guard. While the player is inside it, it raycasts from the guard toward the player; a clear hit calls `GameEnding.CaughtPlayer()`.
- `GameEnding` is the central state machine. It tracks whether the player reached the exit trigger or was caught, fades to end/caught screens, and plays exit/caught audio. Its screens and the demo timer label are looked up by name from a UI Toolkit `UIDocument` (`Q<VisualElement>("EndScreen")`, etc.), so renaming those elements in the UXML breaks it silently.
- `Key` and `Door` are linked by a string `KeyName` (default `"key1"`): touching the key adds it to the player's inventory, and a door destroys itself when the player collides while holding the matching key.
- `LightFlicker` drives a light's intensity and the matching material's `_EmissionColor` together, either randomly or from an `AnimationCurve`.

**Scene flow:** `MainMenu.cs` (on a UIDocument) wires the Start and Exit buttons. Start calls `SceneManager.LoadScene(1)`, which depends on the game scene being at index 1 in the Build Profile scene list. Scenes live in `Assets/Scenes/` (`MainMenu`, `DemoScene`, `MyLevel`) and in `Assets/_3DStealthGame/Tutorial_Demo/Demo_Scenes/`.

**Assets:** art, audio, prefabs, UI, and settings are grouped under `Assets/_3DStealthGame/` (Art, Audio, Prefabs, Settings, UI, Tutorial_Demo). Materials for floors and VFX are plain `.mat` files shared across scenes.

**Input handling:** is done via the new input system, i.e. `UnityEngine.InputSystem` namespace and inputMapping assets.
- Prefer using events over polling when working with 
  Unit's input system.


## Notes

- `Assets/Documentation/claude.md` is an almost empty stub. This file supersedes it; it can be removed or merged in.
- Unity-generated files (`Library/`, `Temp/`, `Logs/`, `UserSettings/`) are not source. Scene and asset edits show up as YAML diffs in `.unity`, `.mat`, and `.meta` files, so do not reformat those by hand.

@CODE_STYLE.md

