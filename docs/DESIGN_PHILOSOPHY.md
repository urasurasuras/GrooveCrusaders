# GrooveCrusaders Design Philosophy

Principles to check new features against. What to build and when lives in `MVP_ROADMAP.md`.

## Audio belongs to the player

- Player elements are indicated through the music and changes in its sound.
- Enemies are the opposite: they should make as few sound effects as possible, and communicate mainly through visuals.

### Player health is heard in the music

- The lower the player's health, the more muffled the music gets. Not built yet.
- Reference, from `urasurasuras/GrooveCrusaders_old` (FMOD project `healthscale`, parameter `Player Health`, 0-100):
  - Driven by the lowest HP among all players (`GameManager.minPlayerHP`).
  - A three-band EQ muffled the music only at low health: highs fade from 30 and are cut at 10; mids fade from 20 and are cut at 10; lows are boosted by 10 dB from 30 down to 10.
  - A separate volume curve also rose as health fell, apparently a TV static layer.

## Forgiving, calibratable timing

- Coyote time (a hit window around each beat) is essential, because this is a rhythm game.
- Sound that answers an on-beat action lands on the beat, even if the press was slightly off.
- Players will be able to calibrate timing: adjustable video delay, audio delay and synchronization, similar to Clone Hero. Only a fixed `latencyOffset` on `HitWindow` exists so far; there is no calibration screen.

## Diegetic feedback over screen clutter

- Regular enemies have no health bars, to avoid cluttering the screen.
- Visual effects should give a more natural feeling of how much health there is.
