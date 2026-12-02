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

### MVP Deliverables Checklist
1. **Engine Migration (Unity 2019.4 -> Unity 6)**
   - [ ] Upgrade project to **Unity 6 (6000.3.15f1)** and verify package compatibility (`com.unity.inputsystem`, `com.unity.render-pipelines.universal`, 2D feature set).
   - [ ] Convert materials/shaders to **URP 2D** if migrating from Built-in RP (enables 2D Lights and beat-pulsing stage lighting).
   - [ ] Fix legacy 2019.4 compilation/deprecation warnings (Input System API updates, `FindFirstObjectByType` vs `FindObjectOfType`, etc.).
2. **Core Rhythm & Audio System**
   - [ ] Frame-rate independent BPM Beat Tracker synced to `AudioSettings.dspTime` (never `Time.deltaTime`).
   - [ ] 1 looping prototype track at a fixed BPM (e.g., 120 BPM rock/synthwave).
   - [ ] Hit Window controller distinguishing **On-Beat** vs. **Off-Beat** player inputs.
3. **Character, Movement & 2.5D Targeting**
   - [ ] Single playable character: **Lead Guitarist** with an electric guitar (extending existing `Player` / `Crosshair` / `Weapon`).
   - [ ] 8-directional movement in the 2.5D angled top-down arena + Dash with brief invulnerability frames (i-frames).
   - [ ] Diegetic BPM pulse ring integrated directly around the `Crosshair` (no separate bottom note highway).
   - [ ] Hybrid 2.5D Raycast + Soft-Lock targeting: Hovering near an enemy highlights them and snaps target lock within a forgiving tolerance radius.
4. **Combat & Electric Attack Mechanics**
   - [ ] **Off-Beat Attack:** Low-damage, weak electric spark (non-punishing feedback).
   - [ ] **On-Beat Attack:** High-damage thick lightning beam that chains/ricochets if modded.
   - [ ] Game Feel / Juice: Screen shake, enemy hit-flash material/color swap, and synced guitar riff SFX on On-Beat hits.
5. **Mission & Enemy System (Warframe-Style)**
   - [ ] **Rusher Enemy:** Melee enemy that steps/hops toward the player on the beat.
   - [ ] **Hazard / Ranged Enemy:** Places a telegraph circle on the floor that fills up with the beat and detonates.
   - [ ] Mission Manager: Objective-based wave spawner (Exterminate X enemies) with 3 difficulty tiers (Tier 1–3) and Win/Loss extraction states.
6. **Persistent RPG Progression (Loot & Mods)**
   - [ ] Drop table for **Guitar Pedals (Mods)** and **Upgrade Currency** upon enemy kills/mission completion.
   - [ ] 3 active Pedal Slots on the guitar (e.g., `+Chain Bounce`, `+Lightning Damage`, `+Wider Hit Window`) with simple rank upgrades.
7. **Arena & Hub UI**
   - [ ] 1 greybox/basic 2.5D concert stage arena (`SampleScene.unity` or dedicated mission scene) with angled camera, beat-pulsing stage lights, and 2–3 cover props (amps/speakers).
   - [ ] Minimal HUD (HP, Combo counter, Mission progress) and a simple Backstage Hub UI with JSON Save/Load.

### Architectural & Design Guardrails
* **Data-Driven Design:** Define weapons, guitar pedals/mods, enemy stats, and mission tiers via ScriptableObjects or JSON configs so final-game content can be added without refactoring core combat scripts.
* **No Genre Drift:** Do not introduce temporary roguelike mid-run card drafting. All progression happens via persistent loot and Backstage loadouts.
* **Build Priority:** Always prioritize getting **Item 1 (Unity 6 Upgrade) -> Item 2 (DSP Beat Tracker) -> Item 3 (2.5D Crosshair Soft-Lock) -> Item 4 (Electric Attack Feel)** playable first before building the Mission/Loot/Hub loop.

---

## 3. Environment, Build & Unity Rules

* **Unity Version:** **Unity 6 (6000.3.15f1)** (upgraded from 2019.4.4f1; the value in `ProjectSettings/ProjectVersion.txt` is authoritative).
* **Prototype track:** placeholder only, not yet chosen. Never commit a licensed track. Replace with a release-licensed track before release.
* **Attack design (planned):** no projectiles for the MVP. Soft-lock highlights the target in range, and a click attacks it instantly. An on-beat hit triggers a split-second global slow-motion of all entities, while music and the beat clock stay at normal speed.
* **BPM:** the beat tracker's BPM and start offset are editable Inspector fields (`BeatTracker`, planned), not hard-coded.
* **Audio placeholders:** no SFX files exist yet. Placeholder sounds are generated in code (`AudioClip.Create`), named with a `PLACEHOLDER_` prefix, and must be replaced with real files later.
* **Roadmap:** the live plan is `docs/MVP_ROADMAP.md`. Update it when a step changes status.
* **Keep this file current:** treat CLAUDE.md like a README. When the Unity version, a package, a feature, a key binding, or a folder changes, update the matching section here in the same change.
* **Movement ability:** Spacebar triggers the generic movement ability slot. The Lead Guitarist's dash is the first ability in it (planned, roadmap step 2.4).
* **Render Pipeline:** **Universal Render Pipeline (URP) with 2D Renderer** (recommended for 2.5D stage lighting, post-processing bloom on electric beams, and hit-flash shaders).
* **Key Packages:** New Input System (`com.unity.inputsystem` 1.8+), Universal RP (`com.unity.render-pipelines.universal`), 2D Tilemap / Pixel Perfect / PSD Importer / 2D Animation, Test Framework.
* **Existing Scene:** `Assets/Scenes/SampleScene.unity`.
* **Build / Run:** The Unity editor is not installed in this dev container, so code cannot be compiled or played here. Building and play-testing happen in the Unity editor on the host.
* **C# Language Level:** Unity 6 supports **C# 9.0 / .NET Standard 2.1**. Modern C# 9.0 syntax (pattern matching, switch expressions, `using` declarations, target-typed `new()`) is fully supported.
* **Unity 6 API Conventions:** Prefer modern Unity 6 APIs where applicable (e.g., `Object.FindFirstObjectByType<T>()` / `FindObjectsByType<T>()` instead of deprecated `FindObjectOfType<T>()`, and `Rigidbody2D.linearVelocity` instead of deprecated `Rigidbody2D.velocity`).
* **Assemblies:** There are no `.asmdef` files. Everything compiles into `Assembly-CSharp` (and `Assembly-CSharp-Editor` for `Assets/Editor/`).
* **`.meta` Files:** Every asset has a `.meta` file holding its GUID; scenes and prefabs reference scripts and assets by that GUID. When creating, moving, or renaming a file under `Assets/`, move/rename its `.meta` with it. Never delete or regenerate a `.meta`, or references in `SampleScene.unity` and prefabs will break.
* **Script Naming:** A `MonoBehaviour` or `ScriptableObject` class name must match its `.cs` file name, or Unity cannot attach/serialize it.
* **Input System:** `Assets/Scripts/Architecture/Master Input.cs` is **generated** from `Master Input.inputactions` by the Input System importer. Regenerate it in Unity 6 Editor via the `.inputactions` asset inspector (do not hand-edit the generated `.cs`).
* **Gitignored:** `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `Build(s)/`.

---

## 4. Existing Codebase Architecture & Migration Notes

* **Singletons:** `GameManager` (`Assets/Scripts/Architecture/`) and `DebugManager` (`Assets/`) use the same `Awake` singleton pattern with `DontDestroyOnLoad`. `GameManager` keeps `playerList`. Each `Player` calls `GameManager.Instance.RegisterPlayerControl(this)` in `Start`, which copies the manager's `Config` (`ch_deadzone`, `ch_fade`) onto the player's own `Config` component.
* **Input:** `Player` implements `MasterInput.IPlayerActions` and subscribes to `Movement` / `Aim` / `Attack` manually in `Awake`; it does not use `SetCallbacks` or a `PlayerInput` component. Two control schemes: `Keyboard` (WASD, mouse position, LMB) and `Controller` (left stick, right stick, right shoulder).
  * *Migration Note:* Upgrading `com.unity.inputsystem` from 1.0.0 to 1.8+ will prompt Unity to regenerate `Master Input.cs`. Verify `MasterInput.IPlayerActions` method signatures after regeneration.
* **Player Prefab Hierarchy (`Assets/Prefabs/Player.prefab`):** Scripts look up siblings by **child index**, so **do not reorder children**:
  - Root: `Player` (`Rigidbody2D` movement in `FixedUpdate` via `MovePosition`), `Config`.
  - Child 0: crosshair (`Crosshair`). `Weapon` finds it with `owner.transform.GetChild(0)`.
  - Child with `Weapon` + `Actor`: rotates toward the crosshair and spawns `projectilePrefab` on `Attack()`.
  - `self` (body sprite with `Actor`).
* **Aiming (2.5D Hybrid):** `Crosshair.Aim` branches on `ctx.control.shortDisplayName == "RS"`. With a gamepad it offsets the crosshair locally by `aim * range`. With a mouse it raycasts from `Camera.main` with **3D** `Physics.Raycast` against the scene's 3D colliders (`Plane` / `Ground`), even though gameplay movement uses `Rigidbody2D`. `Player.CheckAndFlip` swaps front/back sprites through `Actor.Flip` and flips the weapon's sorting order based on the crosshair's local x. *(Preserve this 2.5D 3D-raycast + 2D-gameplay hybrid when implementing enemy highlight/soft-lock).*
* **Known Issue — Projectile Physics Mismatch:** `Projectile` currently sets `Rigidbody2D` velocity (`linearVelocity` in Unity 6) along `transform.right` but uses 3D `OnTriggerEnter(Collider)`, which never fires for 2D physics (`Collider2D`). Fix or replace this when implementing the electric guitar attack/hit detection.
* **Known Issue — DebugManager Build Guard:** Gameplay code calls `DebugManager.Instance.Deboog(key, value)` (directly or via `Debooger.Debooger`). `DebugManager` is wrapped in `#if UNITY_EDITOR`, but `Crosshair` and `Debooger` reference it without that guard, which breaks standalone builds. Guard those calls or make `DebugManager` build-safe when touching those files.
* **Assets & PPU:** Sprites live in `Assets/Sprites/` (characters and guitar front/back sprites in `Char/`, tile palette in `Palette/Cybernetic`, Aseprite sources in `src/`). Sprites were rescaled to a uniform PPU—keep any new sprites at that same PPU.
