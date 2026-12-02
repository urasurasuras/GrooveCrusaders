# GrooveCrusaders MVP Roadmap

Working plan for Claude and the user. Edit freely. Each step is one bounded task.
Status: `[ ]` todo, `[~]` code written but not verified in the Unity editor, `[x]` verified in editor.
Only one step is "Current" at a time.

This file is the single source of truth for the MVP plan and status. `CLAUDE.md` holds only the scope rules and guardrails (section 2) and links here; if they disagree on scope rules, CLAUDE.md wins.

---

## Current step

**Phase 0, steps 0.2–0.4** — finish Foundation (0.2 awaiting editor check; 0.3 and 0.4 next). In parallel the user verifies 2.1 and 2.5 in the editor with a test enemy (`Targetable` + `Health`).

---

## Phase 0: Foundation (Unity 6)

- [x] **0.1 Unity 6 opens clean.** Pinned to Unity 6000.3.15f1 (confirmed in `ProjectSettings/ProjectVersion.txt` on branch `unity6-upgrade-desktop`, from commit `79b95ee`).
  - Done when: project opens with zero compile errors and zero console errors on the host editor.
  - Files: `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`.
- [~] **0.2 Package check and URP 2D.** Input System 1.19.0 and the 2D packages are fine. URP 17.3.0 added to the manifest; URP Asset, 2D Renderer and global settings created and assigned; `Stage2DMaterial` replaces the Standard-shader `Default-Material` on `Plane` and `Cube` (would render pink).
  - Done when: Package Manager lists them with no errors and `SampleScene` renders correctly (no pink) in the editor.
  - Optional cleanup: delete unused `Assets/New Material.mat` (Standard shader).
- [ ] **0.3 Legacy warnings.** Replace `FindObjectOfType` with `FindFirstObjectByType` and `velocity` with `linearVelocity`.
  - Files: grep `Assets/` for those names.
  - Done when: zero deprecation warnings in the console.
- [ ] **0.4 Build guard.** Wrap `DebugManager` calls in `Crosshair` and `Debooger` so standalone builds compile.
  - Done when: a Development Build compiles on the host.

## Phase 1: Rhythm core (beat tracker)

- [ ] **1.1 Prototype track.** Placeholder. The licensed "No Pants Dance" file is not in the container, so the user will pick another placeholder track. BPM is unknown and will be set by the user.
  - BPM is an editable Inspector field on `BeatTracker` (see 1.2), not hard-coded.
  - Never commit a licensed audio file to the repo. Replace with a release-licensed track before the final product.
- [ ] **1.2 Beat tracker.** New `BeatTracker` script. Use `AudioSettings.dspTime` only, never `Time.deltaTime`.
  - `[SerializeField] float bpm` is editable in the Inspector. Default 120 until the user sets the real value.
  - Also a serialized field for the track's start offset, so beat 1 can be aligned to the audio.
  - Exposes: `BeatIndex`, `BeatProgress` (0 to 1), `OnBeat` event.
  - Done when: beat events fire at 120 BPM over a 60 s run with no drift.
- [ ] **1.3 Hit window.** New `HitWindow` script. Classifies player input as `OnBeat` or `OffBeat` against `BeatTracker`.
  - Done when: a logged input near a beat is `OnBeat`, one far from a beat is `OffBeat`.
- [ ] **1.4 Beat ring.** Diegetic pulse ring around the `Crosshair`, driven by `BeatProgress`.
  - Done when: ring visibly pulses in sync with the audio.

### Design: BeatTracker (step 1.2, planning only)

- Fields: `bpm` (float, default 120), `startOffset` (seconds), `AudioSource` reference.
- Clock: `songTime = AudioSettings.dspTime - dspStart - startOffset`. Beat index = `floor(songTime * bpm / 60)`.
- Events: `OnBeat(int beatIndex)`, fired once per beat from `Update` when the index changes.
- Queries: `BeatProgress` (0 to 1 within the current beat), `TimeToNextBeat`, `IsOnBeat(time, window)`.
- Why not `Time.deltaTime`: it drifts from the audio over time.

## Phase 2: Aiming and movement (2.5D)

- [~] **2.1 Soft-lock targeting.** Code exists: `Targeting/SoftLockSelector`, `TargetRegistry`, `Targetable`, `Crosshair`. Not verified.
  - Done when: hovering an enemy within 0.75 units highlights it; leaving clears it.
- [ ] **2.2 Depth consistency.** Fix mouse `mouseDepth = -0.1` vs gamepad z = 0 (see notes in chat).
  - Done when: soft-lock picks the same target with mouse and gamepad at the same spot.
- [ ] **2.3 8-direction movement.** Confirm `Player.Move` normalizes diagonal input.
  - Done when: diagonal speed equals straight speed.
- [ ] **2.4 Generic movement ability, Spacebar.** Build a reusable movement-ability slot, bound to Space. The Lead Guitarist's dash is the first ability in it.
  - Design: an `Ability` base (cooldown, duration, i-frames) with a `Dash` subclass. `Player` holds one movement-ability slot, so other classes can swap in their own later.
  - Input: add a `Movement Ability` action bound to Space in `Master Input.inputactions`, then regenerate `Master Input.cs` in the editor (do not hand-edit).
  - Done when: Space dashes a fixed distance, damage is ignored during i-frames, and cooldown blocks a second dash.
- [~] **2.5 Instant lock-on attack (replaces projectiles).** No travel time. The soft-lock target (within range) is highlighted. Clicking attacks that target directly.
  - Attack resolves the same frame as the click, against `CurrentTarget`. No projectile is spawned.
  - Replaces `Projectile` for the MVP. Leave `Projectile.cs` in place until this is verified, then remove it.
  - Code written: `Health.cs` (new), `Weapon.Attack` damages `Crosshair.CurrentTarget` within `attackRange`. `projectilePrefab` field removed.
  - Done when: hovering an enemy in range highlights it, clicking damages it on the same frame, and a test enemy loses HP.
  - Test setup: add a sprite object with `Targetable` and `Health` to the scene.

## Phase 3: Combat feel

- [ ] **3.1 Off-beat attack.** Instant hit on the locked target. Weak electric spark, low damage, no penalty.
- [ ] **3.2 On-beat attack.** Instant hit on the locked target. High damage as a thick lightning beam. Chain/ricochet hook for pedal mods (no chain yet).
- [ ] **3.3 On-beat slow-mo.** On an on-beat hit, a split-second global slow-motion: every entity (player, enemies, projectiles, effects) slows, then returns to normal. Inspired by the beat-em-up rhythm games.
  - Use a global time-scale controller, not `Time.timeScale` alone. Music and beat tracking stay on `dspTime`, so the rhythm does not slow down.
  - Duration and strength are Inspector fields (e.g., about 0.15 s at 0.2x).
  - Done when: an on-beat hit slows all entities for the set duration, the music and beat ring keep normal speed, and normal speed returns.
- [ ] **3.4 Juice.** Screen shake, enemy hit-flash (color swap via `Targetable` pattern), synced riff SFX on on-beat hits.
  - SFX: no files exist yet. Use placeholders, clearly marked. Unity ships no sound clips, so generate short tones in code with `AudioClip.Create` (sine blips). Name every one with a `PLACEHOLDER_` prefix and tag it in the Inspector so it's obvious. Replace later with real files.

## Phase 4: Enemies and missions

- [ ] **4.1 Rusher.** Melee, hops toward player on the beat.
- [ ] **4.2 Hazard.** Ranged. Telegraph circle fills with the beat, then detonates.
- [ ] **4.3 Mission manager.** Exterminate-X waves, Tier 1–3 difficulty, Win/Loss states.
  - Data: ScriptableObjects per enemy and per tier (CLAUDE.md guardrail).

## Phase 5: Progression

- [ ] **5.1 Data model.** ScriptableObjects for pedals (mods) and upgrade currency.
- [ ] **5.2 Drop table.** Drops on kill and on mission complete.
- [ ] **5.3 Pedal slots.** 3 slots, simple rank upgrades. Start with `+Chain Bounce`, `+Lightning Damage`, `+Wider Hit Window`.

## Phase 6: Arena and hub

- [ ] **6.1 Greybox arena.** Angled camera, beat-pulsing stage lights (URP 2D Lights), 2–3 prop covers.
- [ ] **6.2 HUD.** HP, combo, mission progress.
- [ ] **6.3 Hub UI and save.** Backstage hub screen, JSON save and load.

---

## Open questions for the user

1. ~~Unity version~~ **Resolved:** 6000.3.15f1. CLAUDE.md updated.
2. Prototype track: **Resolved.** "No Pants Dance" is not in the project, so a different placeholder will be used. BPM is unknown and will be set in the Inspector later (step 1.2).
3. ~~Dash input~~ **Resolved:** Spacebar, as a generic movement ability (step 2.4). Guitarist dash is the first one.
4. ~~SFX files~~ **Resolved:** none exist. Use clearly marked `PLACEHOLDER_` tones generated in code (step 3.3).

## Working rules

- The editor is installed on the host (`/home/uras/Unity/Hub/Editor/6000.3.15f1/Editor/Unity`) and can compile headless when the project is not open. The cloud container has no editor, so code there is checked by reading. Each step stays `[~]` until the user verifies it in the editor.
- Do not start Phase N+1 until Phase N is `[x]` or the user says to skip.
- Commits go to branch `unity6-upgrade-desktop` only when the user asks.
