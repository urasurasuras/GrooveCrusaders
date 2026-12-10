# GrooveCrusaders Roadmap

Working plan for Claude and the user. Edit freely. Each step is one bounded task.
Status: `[ ]` todo, `[~]` code written but not verified in the Unity editor, `[x]` verified in editor.
Only one step is "Current" at a time.

This file is the single source of truth for the milestone plan and status. `CLAUDE.md` holds only the scope rules and guardrails (section 2) and links here; if they disagree on scope rules, CLAUDE.md wins.

---

## Milestones

| Milestone | Focus | Phases |
|---|---|---|
| 1. MVP | Setup and core gameplay | 0–3 |
| 2. Overall game | Enemies, missions, progression, arena, hub, menus, settings, saving | 4–7 |

Everything else is under [Unassigned](#unassigned-do-not-build-yet).

## Current step

**Milestone 2 (Overall game)** — next to build is 5.1. Milestone 1 is complete (2026-12-09); gamepad support and the music track moved to Unassigned.

Already done in Milestone 2: Phase 4 (4.1–4.3; Tiers 2 and 3 not yet played).

---

## Milestone 1: MVP (core gameplay)

## Phase 0: Foundation (Unity 6)

- [x] **0.1 Unity 6 opens clean.** Pinned to Unity 6000.3.15f1 (confirmed in `ProjectSettings/ProjectVersion.txt` on branch `unity6-upgrade-desktop`, from commit `79b95ee`).
  - Done when: project opens with zero compile errors and zero console errors on the host editor.
  - Files: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`.
- [x] **0.2 Package check and URP 2D.** Input System 1.19.0 and the 2D packages are fine. URP 17.3.0 added to the manifest; URP Asset, 2D Renderer and global settings created and assigned; The old Plane/Cube and `Stage2DMaterial` are gone (scene rebuilt in 0.6).
  - Done when: Package Manager lists them with no errors and `SampleScene` renders correctly (no pink) in the editor.
- [x] **0.3 Legacy warnings.** Replace `FindObjectOfType` with `FindFirstObjectByType` and `velocity` with `linearVelocity`.
  - No `FindObjectOfType` or `.velocity` left. Removed the deprecated `com.unity.ide.vscode` package, and regenerated `Master Input.cs` with Input System 1.19 (the old header caused a console exception on a fresh import).
  - Done when: zero deprecation warnings in the console.
- [x] **0.4 Build guard.** Removed the legacy `DebugManager`, `Debooger` and `ExampleEditorWindow` (and the scene component), which were the only build blockers.
  - `SampleScene` is now listed in Build Settings (the list was empty).
  - Done when: a Development Build compiles on the host.

- [x] **0.5 Cleanup.** Scripts moved into `Scripts/<Folder>` with `GrooveCrusaders.<Folder>` namespaces; dead code, BOMs, `SpriteController`, `New Material.mat`, `Projectile` removed; `deRegisterPlayerControl` renamed `DeregisterPlayerControl`.
  - Done when: project compiles in the editor and the scene/prefab references (Player, Weapon, Actor, GameManager, Config) are intact.

- [x] **0.6 2.5D scene setup.** Flat floor, camera-matched billboards, depth-based ordering (`SpriteLitDepth`, `CameraRig`, `Billboard`), Ground collider/layer, player prefab child order fixed. Floor is a 16x8 tilemap, wall 16x2 on the floor's back edge, camera at (0,-3.5,-9) pitch 20 (edit `CameraRig.pitch`). All transforms are scale 1 (size via sprite PPU and collider sizes; see CLAUDE.md). The guitar layers behind the body when the player faces left via `Actor.SetBehind` (local Z), not sorting order.
  - Done when: player always draws in front of floor and wall, walking behind a test enemy flips overlap by Y with no sorting orders, and changing `CameraRig.pitch` re-aims everything.

## Phase 1: Rhythm core (beat tracker)

- [x] **1.2 Beat tracker.** New `BeatTracker` script. Use `AudioSettings.dspTime` only, never `Time.deltaTime`.
  - `[SerializeField] float bpm` is editable in the Inspector. Default 120 until the user sets the real value.
  - Also a serialized field for the track's start offset, so beat 1 can be aligned to the audio.
  - Exposes: `BeatIndex`, `BeatProgress` (0 to 1), `OnBeat` event.
  - Done when: beat events fire at 120 BPM over a 60 s run with no drift.
  - With no clip on the `AudioSource`, a `PLACEHOLDER_ClickTrack` is generated. Test run: 122 beats in 61 s, none skipped or out of order, 0.0 ms offset between audio position and beat clock.
- [x] **1.3 Hit window.** New `HitWindow` script. Classifies player input as `OnBeat` or `OffBeat` against `BeatTracker`.
  - Done when: a logged input near a beat is `OnBeat`, one far from a beat is `OffBeat`.
  - On the `Rhythm` scene object. `window` (±0.1 s) and `latencyOffset` are Inspector fields. Attacks only log the result until Phase 3.
- [x] **1.4 Beat ring.** Diegetic pulse ring around the `Crosshair`, driven by `BeatProgress`.
  - Done when: ring visibly pulses in sync with the audio.
  - `Rhythm/BeatRing` on the `Crosshair`; the ring closes in on each beat.

### Design: BeatTracker (step 1.2, planning only)

- Fields: `bpm` (float, default 120), `startOffset` (seconds), `AudioSource` reference.
- Clock: `songTime = AudioSettings.dspTime - dspStart - startOffset`. Beat index = `floor(songTime * bpm / 60)`.
- Events: `OnBeat(int beatIndex)`, fired once per beat from `Update` when the index changes.
- Queries: `BeatProgress` (0 to 1 within the current beat), `TimeToNextBeat`, `IsOnBeat(time, window)`.
- Why not `Time.deltaTime`: it drifts from the audio over time.

## Phase 2: Aiming and movement (2.5D)

- [x] **2.1 Soft-lock targeting.** `Targeting/SoftLockSelector`, `TargetRegistry`, `Targetable`, `Crosshair`. Radius is the `softLockRadius` slider on the Player prefab's `Crosshair` (0.75 for now; may be too big).
  - Done when: hovering an enemy within 0.75 units highlights it; leaving clears it.
- [x] **2.3 8-direction movement.** `Player.Move` now clamps input to magnitude 1 and uses a `moveSpeed` Inspector field (default 1, same as before).
  - Done when: diagonal speed equals straight speed.
- [x] **2.4 Generic movement ability, Spacebar.** Build a reusable movement-ability slot, bound to Space. The Lead Guitarist's dash is the first ability in it.
  - Design: an `Ability` base (cooldown, duration, i-frames) with a `Dash` subclass. `Player` holds one movement-ability slot, so other classes can swap in their own later.
  - Input: add a `Movement Ability` action bound to Space in `Master Input.inputactions`, then regenerate `Master Input.cs` in the editor (do not hand-edit).
  - Done when: Space dashes a fixed distance, damage is ignored during i-frames, and cooldown blocks a second dash.
  - Code: `Characters/Ability` and `Dash` (2 units in 0.15 s, 0.8 s cooldown, 0.2 s i-frames), on the Player prefab with `Health`. Dashes along movement input, or toward the crosshair when standing. Stops at the stage edge. No gamepad binding yet. Dev-build test with simulated input passed.
- [x] **2.5 Instant lock-on attack (replaces projectiles).** No travel time. The soft-lock target (within range) is highlighted. Clicking attacks that target directly.
  - Attack resolves the same frame as the click, against `CurrentTarget`. No projectile is spawned.
  - `Projectile.cs`, its prefab and `lite.png` are deleted.
  - Code written: `Health.cs` (new), `Weapon.Attack` damages `Crosshair.CurrentTarget` within `attackRange`. `projectilePrefab` field removed.
  - Done when: hovering an enemy in range highlights it, clicking damages it on the same frame, and a test enemy loses HP.
  - Test setup: `TestEnemy` in `SampleScene` (10 HP; destroyed at 0).
  - Dev-build test with simulated input (2026-12-03) passed 2.1, 2.2, 2.3 and 2.5.

- [x] **2.6 Camera follow (option).** `CameraRig` gets a follow mode (toggle): off = fixed stage camera (current), on = follows the player with smoothing and optional stage-bounds clamp. Offset and pitch stay editable fields; billboards keep reading `CameraRig.Pitch`.
  - Done when: toggling follow in the Inspector makes the camera track the player without affecting depth sorting or mouse aiming.
  - On `CameraRig`: `follow` (off by default), `followTargets` list (empty = all registered players), `targetOffset` (camera-relative, so Z is the distance to the target), `smoothTime`, `clampToBounds`, `focusBounds`. With `follow` ticked it also previews in edit mode; unticking restores the stage view. Dev-build and editor tests passed.
  - Long-term (not MVP): multi-player. Follow target becomes a list; camera centres on the group's bounds and zooms/dollies to keep all players in frame. Build the follow target as a list from the start so this is an extension, not a rewrite.

## Phase 3: Combat feel

- [x] **3.1 Off-beat attack.** Instant hit on the locked target. Weak electric spark, low damage, no penalty.
- [x] **3.2 On-beat attack.** Instant hit on the locked target. High damage as a thick lightning beam. Chain/ricochet hook for pedal mods (no chain yet).
- [x] **3.3 On-beat slow-mo.** On an on-beat hit, a split-second global slow-motion: every entity (player, enemies, projectiles, effects) slows, then returns to normal. Inspired by the beat-em-up rhythm games.
  - Use a global time-scale controller, not `Time.timeScale` alone. Music and beat tracking stay on `dspTime`, so the rhythm does not slow down.
  - Duration and strength are Inspector fields (e.g., about 0.15 s at 0.2x).
  - Done when: an on-beat hit slows all entities for the set duration, the music and beat ring keep normal speed, and normal speed returns.
  - Code: `Architecture/SlowMotion` on `GameManager`; strength and length are in the weapon data, `durationMultiplier` on the component.
- [x] **3.4 Juice.** Screen shake, enemy hit-flash (color swap via `Targetable` pattern), synced riff SFX on on-beat hits.
  - SFX: no files exist yet. Use placeholders, clearly marked. Unity ships no sound clips, so generate short tones in code with `AudioClip.Create` (sine blips). Name every one with a `PLACEHOLDER_` prefix and tag it in the Inspector so it's obvious. Replace later with real files.
  - Code: `Rendering/CameraShake` on `Main Camera`, `Targetable.Flash`, `Combat/PlaceholderSfx` (`PLACEHOLDER_Zap`, `PLACEHOLDER_Riff`).
  - 3.1–3.4 passed a Play mode test with scripted attacks (2026-12-03); user confirmed the feel in the editor (2026-12-09). Numbers are in `Assets/Data/ElectricGuitar.asset`. Chain hook: `Weapon.OnHit`.

## Milestone 2: Overall game

## Phase 4: Enemies and missions

- [x] **4.1 Rusher.** Melee, hops toward player on the beat.
  - `Enemies/Rusher`, data in `Assets/Data/Enemies/Rusher.asset`. Placeholder look: tinted guitarist sprite.
- [x] **4.2 Hazard.** Ranged. Telegraph circle fills with the beat, then detonates.
  - The audio mixer: `Enemies/Hazard` + `TelegraphCircle`, data in `Assets/Data/Enemies/Mixer.asset`, sprite `Sprites/Enemies/EQ.png` (restored from the old `dev` branch, resized to 192 px wide).
  - The player refills HP at 0; 4.3 turns that into a mission loss. No player HP display yet (6.2); watch the Console.
  - 4.1 and 4.2 passed a headless Play mode test (2026-12-04); user playtest passed.
- [x] **4.3 Mission manager.** Exterminate-X waves, Tier 1–3 difficulty, Win/Loss states.
  - Data: ScriptableObjects per enemy and per tier (CLAUDE.md guardrail).
  - Code: `Missions/MissionManager` + `MissionData` on the `Mission Manager` scene object (replaces `EnemySpawner`). Tiers in `Assets/Data/Missions/`; pick one in the `mission` field. Win = last wave cleared, Loss = player downed; the scene restarts after 4 s. Status text is a placeholder until 6.2. `TestEnemy` is deactivated.
  - Done when: each tier can be played to a win and to a loss, and the restart works.
  - Verified in the editor: win, loss and restart (user, 2026-12-09). Tiers 2 and 3 not yet played.

### Design: enemy health (decided 2026-12-04)

- Regular enemies (adds) get no health bars. Give them memorable HP totals; a diegetic health indication is to be designed later.
- Reasons: see `DESIGN_PHILOSOPHY.md`.
- Bosses may get a large health bar later.

## Phase 5: Progression

- [ ] **5.1 Data model.** ScriptableObjects for pedals (mods) and upgrade currency.
- [ ] **5.2 Drop table.** Drops on kill and on mission complete.
- [ ] **5.3 Pedal slots.** 3 slots, simple rank upgrades. Start with `+Chain Bounce`, `+Lightning Damage`, `+Wider Hit Window`.

## Phase 6: Arena and hub

- [ ] **6.1 Greybox arena.** Angled camera, beat-pulsing stage lights (URP 2D Lights), 2–3 prop covers.
- [ ] **6.2 HUD.** HP, combo, mission progress.
- [ ] **6.3 Hub UI and save.** Backstage hub screen, JSON save and load of progress.

## Phase 7: Game shell

- [ ] **7.1 Launch and main menu.** The game starts in a menu: play (to the hub) and quit.
- [ ] **7.2 Settings.** Change settings from the menu and keep them between launches. The list of settings is to be decided.

---

## Unassigned (do not build yet)

Not part of either milestone. Also unassigned:
- Long-term vision (CLAUDE.md section 1): full band classes, imported tracks with FFT analysis, group camera, Warframe-style progression.
- From `DESIGN_PHILOSOPHY.md`: music muffling at low health, timing calibration screen.
- Always-on-top crosshair graphic.
- The open draw-order bug below.

### Moved out of Milestone 1 (2026-12-09)

- [ ] **1.1 Prototype track.** Placeholder. The licensed "No Pants Dance" file is not in the container, so the user will pick another placeholder track. BPM is unknown and will be set by the user.
  - BPM is an editable Inspector field on `BeatTracker` (see 1.2), not hard-coded.
  - Never commit a licensed audio file to the repo. Replace with a release-licensed track before the final product.
- [ ] **2.2 Gamepad aim check.** Gamepad crosshair now placed in world XY at `mouseDepth` (code done; mouse and stick now share `mouseDepth`). Open: the stick reaches only `Player.range` (2) + lock radius (0.75), while the weapon reaches 6.
  - Done when: soft-lock picks the same target with mouse and gamepad at the same spot.

### Audio middleware: FMOD (requested 2026-12-04)

- We will be using FMOD for the game's audio: beat sync, on-beat hit sounds, health muffling and boss EQ.
- Not essential for the MVP. But if it makes work easier, even in the foreseeable future, prefer implementing it then.
- Before building a new audio feature, check whether it is the point to switch.
- What a switch touches: `BeatTracker`, `HitWindow` and `Weapon` rely on Unity audio and `AudioSettings.dspTime`; `PlaceholderSfx` and the click track are generated in code.
- Existing code to start from:
  - `origin/fmod`: `Assets/Scripts/MusicManager.cs` (beat, bar and marker callbacks; plugin 2.02.11) and the FMOD project `GrooveCrusaders2`.
  - `GrooveCrusaders_old`: `Assets/Beat Canvas/noteShooter.cs` (drives `Player Health`, `Boss Health`, `CEQ_*` parameters) and the FMOD project `healthscale` with the matching automation.

### Boss: The Equalizer (requested 2026-12-04)

- May have a huge health bar.
- A boss that EQs parts of the soundtrack as a debuff. Players work out which knob to shoot to remove it.
- Prior version: the old repo drove `CEQ_Low`, `CEQ_Mid` and `CEQ_High` music parameters from its second boss (`Assets/Beat Canvas/noteShooter.cs`).
- Uses `EQ.png`. The full-size original (3378x1369) is in git history: `d87d1d9:Assets/Sprites/EQ.png`.
- Notes for design time:
  - EQ can be done with audio filters on the music source; it needs no FFT analysis. The beat clock stays on `dspTime`.
  - Needs a real music track (1.1); the effect will be hard to hear on the placeholder click.
  - Each knob or slider needs to be its own target, so the art has to be split into parts. The image has one dial, one round button and six sliders.
  - The `Mixer` hazard (4.2) currently uses the same image; decide whether it gets different art.

---

## Known bugs: draw order and floor clipping

Note them here; fix when asked.

- [ ] **More bugs like the beat ring one** (reported by the user, 2026-12-03). Details still needed: what disappears or clips, and where on the stage.
- Fixed: the beat ring vanished when the crosshair was above the stage midline (`y > 0`). Its `LineRenderer` was on the `Default` sorting layer, so the floor painted over it.

Suspects from reading the setup (not seen as visible bugs in test renders):

- Sorting layers are mixed: `Weapon` is on `Player`, `Char`, `TestEnemy` and the tilemaps are on `Default`, the crosshair is on `UI`.
- A renderer created in code starts on `Default` order 0, like the floor. Phase 3 effects (spark, lightning beam) could vanish the same way.
- Billboards are tilted, so anything reaching below its pivot height can dip under the floor (`z > 0`).

---

## Open questions for the user

1. ~~Unity version~~ **Resolved:** 6000.3.15f1. CLAUDE.md updated.
2. Prototype track: **Resolved.** "No Pants Dance" is not in the project, so a different placeholder will be used. BPM is unknown and will be set in the Inspector later (step 1.2).
3. ~~Dash input~~ **Resolved:** Spacebar, as a generic movement ability (step 2.4). Guitarist dash is the first one.
4. ~~SFX files~~ **Resolved:** none exist. Use clearly marked `PLACEHOLDER_` tones generated in code (step 3.3).

## Working rules

- The editor is installed on the host (`/home/uras/Unity/Hub/Editor/6000.3.15f1/Editor/Unity`) and can compile headless when the project is not open. The cloud container has no editor, so code there is checked by reading. Each step stays `[~]` until the user verifies it in the editor.
- Do not start Phase N+1 until Phase N is `[x]` or the user says to skip. Milestone 1 comes before Milestone 2.
- Commit only when the user asks. Branch names follow the Conventions section of `CLAUDE.md`.
