# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

---

## 1. Project Overview & Long-Term Vision (DO NOT BUILD YET)

**GrooveCrusaders** is a 2.5D top-down rhythm-action RPG in Unity (music/guitar theme), inspired by *Crypt of the NecroDancer*, *Hi-Fi Rush*, and *Warframe*'s mission/mod progression loop. It is a rework of `https://github.com/urasurasuras/GrooveCrusaders_old` (Remote: `git@github.com:urasurasuras/GrooveCrusaders.git`, branch `master`).

* **Long-Term Concept:** A band performs on stage against monsters. Each band member represents an RPG class based on their instrument (Lead Guitarist = Electric DPS, Bassist = Tank/CC, Drummer = Support/Buffer, Synth = Healer/Debuffer).
* **Long-Term Audio Vision:** Players will eventually import custom MP3/WAV tracks using real-time FFT/frequency analysis to dynamically spawn enemy waves and shift elemental affinities.
* **Long-Term Progression:** *Warframe*-style mission-based loop (`Backstage Hub -> Select Concert/Mission Node -> Loot Pedals/Mods & Resources -> Upgrade Gear -> Repeat`).

---

## 2. Current Phase: STRICT MVP SCOPE

**CRITICAL RULE FOR AI ASSISTANT:** Keep the long-term architecture modular and data-driven (ScriptableObjects / JSON configs) so systems can scale later, **but strictly refuse or defer any feature outside the MVP scope below.** Do NOT implement FFT audio analysis, multi-character AI/swapping, or mid-run roguelike card drafting.

### Core MVP Loop
`Backstage Hub (Basic UI) -> Launch Concert Mission (Tier 1-3) -> Survive & Clear Waves -> Extract with Loot (Mods/Resources) -> Equip/Upgrade Guitar Pedals -> Repeat`

### MVP Plan
The step-by-step plan, deliverables, status and design notes live in **`docs/MVP_ROADMAP.md`**. It is the single source of truth for what to build next; do not duplicate it here. Update the roadmap when a step changes status.

### Architectural & Design Guardrails
* **Data-Driven Design:** Define weapons, guitar pedals/mods, enemy stats, and mission tiers via ScriptableObjects or JSON configs so final-game content can be added without refactoring core combat scripts.
* **No Genre Drift:** Do not introduce temporary roguelike mid-run card drafting. All progression happens via persistent loot and Backstage loadouts.
* **Build Priority:** Always prioritize getting roadmap Phases 0–3 (Unity 6 upgrade -> DSP beat tracker -> 2.5D soft-lock/movement -> electric attack feel) playable first, before the Mission/Loot/Hub loop (Phases 4–6).

---

## 3. Environment, Build & Unity Rules

* **Unity Version:** **Unity 6 (6000.3.15f1)** (upgraded from 2019.4.4f1; the value in `ProjectSettings/ProjectVersion.txt` is authoritative).
* **Roadmap:** see `docs/MVP_ROADMAP.md` for planned features, design notes (attack, slow-mo, BPM, placeholder audio, movement ability) and rules for what is in scope.
* **Keep this file current:** treat CLAUDE.md like a README. When the Unity version, a package, a feature, a key binding, or a folder changes, update the matching section here in the same change.
* **Render Pipeline:** **URP 17.3.0 with 2D Renderer**, configured via `Assets/Universal Render Pipeline Asset.asset` and `..._Renderer.asset`, assigned in Graphics settings. Meshes must use a 2D-compatible shader (e.g. `Assets/Stage2DMaterial.mat`); the Standard shader renders pink.
* **Key Packages:** New Input System (`com.unity.inputsystem` 1.8+), Universal RP (`com.unity.render-pipelines.universal`), 2D Tilemap / Pixel Perfect / PSD Importer / 2D Animation, Test Framework.
* **Existing Scene:** `Assets/Scenes/SampleScene.unity`.
* **Build / Run:** The editor is installed on the host at `/home/uras/Unity/Hub/Editor/6000.3.15f1/Editor/Unity`. It can run headless (`-batchmode -nographics -quit`, optionally `-runTests`) to compile-check, but not while the project is open in the editor (project lock). The cloud container has no editor; there, check code by reading.
* **C# Language Level:** Unity 6 supports **C# 9.0 / .NET Standard 2.1**. Modern C# 9.0 syntax (pattern matching, switch expressions, `using` declarations, target-typed `new()`) is fully supported.
* **Unity 6 API Conventions:** Prefer modern Unity 6 APIs where applicable (e.g., `Object.FindFirstObjectByType<T>()` / `FindObjectsByType<T>()` instead of deprecated `FindObjectOfType<T>()`, and `Rigidbody2D.linearVelocity` instead of deprecated `Rigidbody2D.velocity`).
* **Assemblies:** There are no `.asmdef` files. Everything compiles into `Assembly-CSharp` (and `Assembly-CSharp-Editor` for `Assets/Editor/`).
* **`.meta` Files:** Every asset has a `.meta` file holding its GUID; scenes and prefabs reference scripts and assets by that GUID. When creating, moving, or renaming a file under `Assets/`, move/rename its `.meta` with it. Never delete or regenerate a `.meta`, or references in `SampleScene.unity` and prefabs will break.
* **Script Naming:** A `MonoBehaviour` or `ScriptableObject` class name must match its `.cs` file name, or Unity cannot attach/serialize it.
* **Input System:** `Assets/Scripts/Architecture/Master Input.cs` is **generated** from `Master Input.inputactions` by the Input System importer. Regenerate it in Unity 6 Editor via the `.inputactions` asset inspector (do not hand-edit the generated `.cs`).
* **Gitignored:** `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build(s)/`, `mono_crash.*`, `.vscode/`, `*.sln`, `*.slnx`, `*.csproj`.

---

## 4. Existing Codebase Architecture & Migration Notes

* **Singletons:** `GameManager` (`Assets/Scripts/Architecture/`) and `DebugManager` (`Assets/`) use the same `Awake` singleton pattern with `DontDestroyOnLoad`. `GameManager` keeps `playerList`. Each `Player` calls `GameManager.Instance.RegisterPlayerControl(this)` in `Start`, which copies the manager's `Config` (`ch_deadzone`, `ch_fade`) onto the player's own `Config` component.
* **Input:** `Player` implements `MasterInput.IPlayerActions` and subscribes to `Movement` / `Aim` / `Attack` manually in `Awake`; it does not use `SetCallbacks` or a `PlayerInput` component. Two control schemes: `Keyboard` (WASD, mouse position, LMB) and `Controller` (left stick, right stick, right shoulder).
  * *Migration Note:* Upgrading `com.unity.inputsystem` from 1.0.0 to 1.8+ will prompt Unity to regenerate `Master Input.cs`. Verify `MasterInput.IPlayerActions` method signatures after regeneration.
* **Player Prefab Hierarchy (`Assets/Prefabs/Player.prefab`):** Scripts look up siblings by **child index**, so **do not reorder children**:
  - Root: `Player` (`Rigidbody2D` movement in `FixedUpdate` via `MovePosition`), `Config`.
  - Child 0: crosshair (`Crosshair`). `Weapon` finds it with `owner.transform.GetChild(0)`.
  - Child with `Weapon` + `Actor`: rotates toward the crosshair and on `Attack()` damages the crosshair's soft-locked target (`attackDamage`, `attackRange` fields; no projectile).
  - `self` (body sprite with `Actor`).
* **Aiming (2.5D Hybrid):** `Player.OnAim` records whether the aim came from the gamepad (`shortDisplayName == "RS"`), and `Crosshair.UpdateAim` (called each frame by `Player.Update`) then branches on it. With a gamepad it offsets the crosshair locally by `aim * range`. With a mouse it raycasts from `Camera.main` with **3D** `Physics.Raycast` against the scene's 3D colliders (`Plane` / `Ground`), even though gameplay movement uses `Rigidbody2D`. `Player.CheckAndFlip` swaps front/back sprites through `Actor.Flip` and flips the weapon's sorting order based on the crosshair's local x. *(Preserve this 2.5D 3D-raycast + 2D-gameplay hybrid when implementing enemy highlight/soft-lock).*
* **Legacy — Projectile:** `Projectile.cs` and `Prefabs/Projectile.prefab` are no longer used by `Weapon`. Remove them once step 2.5 is verified in the editor.
* **Health & Targeting:** `Health` (`Assets/Scripts/Health.cs`) holds HP. `Targetable` (soft-lock highlight) + `Health` on an object make it an attackable enemy.
* **Known Issue — DebugManager Build Guard:** Gameplay code calls `DebugManager.Instance.Deboog(key, value)` (directly or via `Debooger.Debooger`). `DebugManager` is wrapped in `#if UNITY_EDITOR`, but `Crosshair` and `Debooger` reference it without that guard, which breaks standalone builds. Guard those calls or make `DebugManager` build-safe when touching those files.
* **Assets & PPU:** Sprites live in `Assets/Sprites/` (characters and guitar front/back sprites in `Char/`, tile palette in `Palette/Cybernetic`, Aseprite sources in `src/`). Sprites were rescaled to a uniform PPU—keep any new sprites at that same PPU.
