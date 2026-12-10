# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

---

## 1. Project Overview & Long-Term Vision (DO NOT BUILD YET)

**GrooveCrusaders** is a 2.5D top-down rhythm-action RPG in Unity (music/guitar theme), inspired by *Crypt of the NecroDancer*, *Hi-Fi Rush*, and *Warframe*'s mission/mod progression loop. It is a rework of `https://github.com/urasurasuras/GrooveCrusaders_old` (Remote: `git@github.com:urasurasuras/GrooveCrusaders.git`, branch `master`).

* **Long-Term Concept:** A band performs on stage against monsters. Each band member represents an RPG class based on their instrument (Lead Guitarist = Electric DPS, Bassist = Tank/CC, Drummer = Support/Buffer, Synth = Healer/Debuffer).
* **Long-Term Audio Vision:** Players will eventually import custom MP3/WAV tracks using real-time FFT/frequency analysis to dynamically spawn enemy waves and shift elemental affinities.
* **Long-Term Camera:** with multiple players the camera follows the group (centre on combined bounds, zoom to fit). Single-player follow is the `follow` toggle on `CameraRig` (off = fixed stage camera); keep the follow target a list.
* **Long-Term Progression:** *Warframe*-style mission-based loop (`Backstage Hub -> Select Concert/Mission Node -> Loot Pedals/Mods & Resources -> Upgrade Gear -> Repeat`).

---

## 2. Current Phase: Milestone 2 (Overall game), STRICT SCOPE

**CRITICAL RULE FOR AI ASSISTANT:** Keep the long-term architecture modular and data-driven (ScriptableObjects / JSON configs) so systems can scale later, **but strictly refuse or defer any feature outside the two milestones below.** Do NOT implement FFT audio analysis, multi-character AI/swapping, or mid-run roguelike card drafting.

### Milestones
1. **MVP (complete):** setup and core gameplay: beat tracking, 2.5D movement and soft-lock, attack feel.
2. **Overall game (current focus):** enemies, missions, progression, arena, hub, launch/menu, settings, saving.

Anything not in a milestone is unassigned: do not build it.

### Overall game loop (Milestone 2)
`Main Menu -> Backstage Hub (Basic UI) -> Launch Concert Mission (Tier 1-3) -> Survive & Clear Waves -> Extract with Loot (Mods/Resources) -> Equip/Upgrade Guitar Pedals -> Repeat`

### Plan
The step-by-step plan, deliverables, status and design notes live in **`docs/MVP_ROADMAP.md`**. It is the single source of truth for what to build next; do not duplicate it here. Update the roadmap when a step changes status.

### Architectural & Design Guardrails
* **Design Philosophy:** check new features against **`docs/DESIGN_PHILOSOPHY.md`** (audio feedback is for the player; enemies communicate visually).
* **Data-Driven Design:** Define weapons, guitar pedals/mods, enemy stats, and mission tiers via ScriptableObjects or JSON configs so final-game content can be added without refactoring core combat scripts.
* **No Genre Drift:** Do not introduce temporary roguelike mid-run card drafting. All progression happens via persistent loot and Backstage loadouts.
* **Build Priority:** Always finish Milestone 1 (roadmap Phases 0–3: Unity 6 upgrade -> DSP beat tracker -> 2.5D soft-lock/movement -> electric attack feel) before Milestone 2 (Phases 4–7).

---

## 3. Environment, Build & Unity Rules

* **Unity Version:** **Unity 6 (6000.3.15f1)** (upgraded from 2019.4.4f1; the value in `ProjectSettings/ProjectVersion.txt` is authoritative).
* **Roadmap:** see `docs/MVP_ROADMAP.md` for planned features, design notes (attack, slow-mo, BPM, placeholder audio, movement ability) and rules for what is in scope.
* **Keep this file current:** treat CLAUDE.md like a README. When the Unity version, a package, a feature, a key binding, or a folder changes, update the matching section here in the same change.
* **Render Pipeline:** **URP 17.3.0 with 2D Renderer**, configured via `Assets/Universal Render Pipeline Asset.asset` and `..._Renderer.asset`, assigned in Graphics settings. 2.5D depth: characters and world tilemaps use `Assets/Materials/SpriteDepth_*.mat` (shader `GrooveCrusaders/SpriteLitDepth`, ZWrite On + alpha clip) so entities depth-sort by world Z/Y instead of sorting order. `CameraRig.pitch` (one field) drives the camera angle; `Billboard` tilts sprite holders and the back wall to match. The renderer's transparency sort is Custom Axis (0,1,0) as a tiebreaker only. Ground = tilemap + 3D BoxCollider on layer `Ground` (mouse ray) + EdgeCollider2D (player bounds).
* **Key Packages:** New Input System (`com.unity.inputsystem` 1.8+), Universal RP (`com.unity.render-pipelines.universal`), 2D Tilemap / Pixel Perfect / PSD Importer / 2D Animation, Test Framework.
* **Existing Scene:** `Assets/Scenes/SampleScene.unity`.
* **Build / Run:** The editor is installed on the host at `/home/uras/Unity/Hub/Editor/6000.3.15f1/Editor/Unity`. It can run headless (`-batchmode -nographics -quit`, optionally `-runTests`) to compile-check, but not while the project is open in the editor (project lock). The cloud container has no editor; there, check code by reading.
* **C# Language Level:** Unity 6 supports **C# 9.0 / .NET Standard 2.1**. Modern C# 9.0 syntax (pattern matching, switch expressions, `using` declarations, target-typed `new()`) is fully supported.
* **Unity 6 API Conventions:** Prefer modern Unity 6 APIs where applicable (e.g., `Object.FindFirstObjectByType<T>()` / `FindObjectsByType<T>()` instead of deprecated `FindObjectOfType<T>()`, and `Rigidbody2D.linearVelocity` instead of deprecated `Rigidbody2D.velocity`).
* **Assemblies:** There are no `.asmdef` files. Everything compiles into `Assembly-CSharp`.
* **`.meta` Files:** Every asset has a `.meta` file holding its GUID; scenes and prefabs reference scripts and assets by that GUID. When creating, moving, or renaming a file under `Assets/`, move/rename its `.meta` with it. Never delete or regenerate a `.meta`, or references in `SampleScene.unity` and prefabs will break.
* **Never size things with `Transform.localScale` (convention):** keep every transform at scale (1,1,1). Non-uniform or inherited scale skews rotated/billboarded children, distorts colliders and `Rigidbody2D`, and breaks child offsets. Set size in the data instead: sprite Pixels Per Unit on import, collider `size`/`radius`, tilemap cell size, light/particle size fields. If a size must be tunable, expose a serialized field and apply it to those, not the transform. Allowed exceptions: UI `RectTransform`, and an intentional mirrored flip (-1) with no rotation involved.
* **Script layout & namespaces:** scripts live in `Assets/Scripts/<Folder>/` with namespace `GrooveCrusaders.<Folder>`: `Architecture` (GameManager, Config, SlowMotion, generated input), `Characters` (Player, Actor, Ability, Dash), `Combat` (Weapon, WeaponData, Health, LightningEffect, PlaceholderSfx), `Enemies` (Enemy, EnemyData, Rusher, Hazard, TelegraphCircle), `Missions` (MissionManager, MissionData), `Rendering` (CameraRig, Billboard, CameraShake), `Rhythm` (BeatTracker, HitWindow, BeatRing), `Targeting` (Crosshair, Targetable, TargetRegistry, SoftLockSelector). `Master Input.cs` stays in the global namespace (generated). Files are UTF-8 without BOM, LF endings (`.gitattributes`).
* **Script Naming:** A `MonoBehaviour` or `ScriptableObject` class name must match its `.cs` file name, or Unity cannot attach/serialize it.
* **Input System:** `Assets/Scripts/Architecture/Master Input.cs` is **generated** from `Master Input.inputactions` by the Input System importer. Regenerate it in Unity 6 Editor via the `.inputactions` asset inspector (do not hand-edit the generated `.cs`).
* **Gitignored:** `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build(s)/`, `mono_crash.*`, `.vscode/`, `*.sln`, `*.slnx`, `*.csproj`.

---

## 4. Existing Codebase Architecture & Migration Notes

* **Singletons:** `GameManager` (`Assets/Scripts/Architecture/`) uses an `Awake` singleton pattern with `DontDestroyOnLoad`. `GameManager` keeps `playerList`. Each `Player` calls `GameManager.Instance.RegisterPlayerControl(this)` in `Start`, which copies the manager's `Config` (`ch_deadzone`, `ch_fade`) onto the player's own `Config` component.
* **Input:** `Player` implements `MasterInput.IPlayerActions` and subscribes to `Movement` / `Aim` / `Attack` / `Movement Ability` manually in `Awake`; it does not use `SetCallbacks` or a `PlayerInput` component. Two control schemes: `Keyboard` (WASD, mouse position, LMB, Space to dash) and `Controller` (left stick, right stick, right shoulder).
  * *Migration Note:* Upgrading `com.unity.inputsystem` from 1.0.0 to 1.8+ will prompt Unity to regenerate `Master Input.cs`. Verify `MasterInput.IPlayerActions` method signatures after regeneration.
* **Player Prefab Hierarchy (`Assets/Prefabs/Player.prefab`):** `Weapon` looks up the crosshair by **child index**, so **do not reorder children**:
  - Root: `Player` (`Rigidbody2D` movement in `FixedUpdate` via `MovePosition`), `Config`.
  - `Sprite Holder` (billboard parent; children in order): child 0 `Crosshair`, then `Char` (body sprite with `Actor`), then `Weapon`. `Weapon` finds the crosshair with `transform.parent.GetChild(0)`; its tilt comes from the holder's rotation.
  - `Weapon` (+ `Actor`) rotates toward the crosshair and on `Attack()` damages the soft-locked target (damage, range, look, slow-mo, shake and SFX per on/off-beat attack come from a `WeaponData` asset in `Assets/Data/`; no projectile). `Actor.SetBehind(bool)` layers it behind the body when the player faces left, via local Z.
* **Aiming (2.5D Hybrid):** `Player.OnAim` records whether the aim came from the gamepad (`shortDisplayName == "RS"`), and `Crosshair.UpdateAim` (called each frame by `Player.Update`) then branches on it. With a gamepad it offsets the crosshair from the player in world XY by `aim * range`. With a mouse it raycasts from `Camera.main` with **3D** `Physics.Raycast` against the `Ground` layer's 3D `BoxCollider` (`groundMask`), even though gameplay movement uses `Rigidbody2D`. `Player.CheckAndFlip` swaps front/back sprites through `Actor.Flip` and layers the weapon behind/in front of the body by depth (`Actor.SetBehind`) based on the crosshair's world x. *(Preserve this 2.5D 3D-raycast + 2D-gameplay hybrid when implementing enemy highlight/soft-lock).*
* **Health & Targeting:** `Health` (`Assets/Scripts/Combat/Health.cs`) holds HP (the player refills instead of being destroyed). Enemies are built at runtime from `EnemyData` assets in `Assets/Data/Enemies/` (no prefabs). `MissionManager` spawns them in waves from the tier assets in `Assets/Data/Missions/` and restarts the scene on win or loss. `Targetable` (soft-lock highlight) + `Health` on an object make it an attackable enemy.
* **Assets & PPU:** Sprites live in `Assets/Sprites/` (characters and guitar front/back sprites in `Char/`, tile palette in `Palette/Cybernetic`, Aseprite sources in `src/`). Sprites were rescaled to a uniform PPU—keep any new sprites at that same PPU.

---

## 5. Conventions

### Branches
* `feature/<name>`: one branch per distinct feature.
* `milestone/<name>`: collects a milestone's features. The user combines `feature/*` branches into it with PRs.
