# Asset guide: how to contribute art and audio

The game is built **entirely from code**. Nobody needs to build scenes in Unity: contributors only deliver **files** (images, audio, text) with the **exact name** listed below, and the game loads them by name. While a file is missing, the game shows a colored placeholder.

## 1. Workflow

1. Ask the repository owner to add you as a collaborator and accept the invitation.
2. Create your branch from `main` with the format `type/short-description`, for example `art/player-sprites`, `audio/platform-sfx` or `docs/david-stage4`.
3. Upload your files to the folder below. From the web: open the folder, **Add file → Upload files**, choose **your branch**, write a commit message in English, **Commit changes**.
4. Open a **Pull Request** to `main` and fill in the template (checklist, AI declaration, subtitles).
5. A reviewer follows `docs/REVIEW_CHECKLIST.md` and merges.

**Rules**
- Never push directly to `main`.
- Do not change `.unity` scenes, `ProjectSettings/` or other people's scripts.
- Commit with **your own GitHub account**: the rubric checks each member's commits.
- Commit messages and PR descriptions are written **in English** (see `CONTRIBUTING.md`).

## 2. Art → `guardianesDelHumedal/Assets/Resources/Sprites/`

Format: **PNG with a transparent background**. One tile = **64 × 64 px**. Import settings (64 pixels per unit, point filter) are applied automatically.

Prefer one **spritesheet** per character or tile set and slice it with Unity's Sprite Editor, instead of many separate files.

| File | What it is | Size |
|---|---|---|
| `player_idle.png` | Guardian standing still | 64×64 |
| `player_walk_1.png`, `player_walk_2.png` | Guardian walking (2 frames) | 64×64 |
| `player_jump.png` | Guardian jumping | 64×64 |
| `player_hurt.png` | Guardian taking damage | 64×64 |
| `ground_top.png` / `ground_fill.png` | Grass edge and soil, **gray (polluted)** version | 64×64 |
| `ground_top_restored.png` / `ground_fill_restored.png` | Same tiles, **green (restored)** version | 64×64 |
| `water_polluted.png` | Polluted water with visible waste | 64×64 |
| `gorse.png` | Thorny gorse ("retamo") | 64×64 |
| `trash.png` | Collectible trash | 64×64 |
| `seed.png` | Native seed (**different shape** from trash, not only color) | 64×64 |
| `finish.png` | Finish / restoration point | 64×64 |
| `platform.png` | Wooden moving platform tile (Stage 4) | 64×64 |
| `species.png` | Rescued species defined in the GDD | 64×64 |
| `background_polluted.png` / `background_restored.png` | Gray and green backgrounds | 1280×360 |

**Accessibility:** hazards (water, gorse) and collectibles (trash, seed) must be distinguishable **by shape**, even in black and white.

## 3. Audio → `guardianesDelHumedal/Assets/Resources/Audio/`

Format: **WAV or OGG**. Sound effects last less than 2 seconds and must not clip. Subtitles are shown in Spanish, the language of the players.

| File | When it plays | Subtitle |
|---|---|---|
| `music_tension` | Polluted level music (loop) | — |
| `music_calm` | Music after the wetland is restored | — |
| `sfx_trash.wav` | Picking up trash | [Basura recogida] |
| `sfx_seed.wav` | Picking up a seed | [Semilla recogida] |
| `sfx_damage.wav` | Touching the gorse | [Espinas del retamo: pierdes una gota] |
| `sfx_water.wav` | Falling into polluted water | [Agua contaminada: pierdes una gota] |
| `sfx_restore.wav` | The wetland turns from gray to green | [El humedal se restaura] |
| `sfx_species.wav` | Call of the rescued species | [Canto de la tingua bogotana] |
| `sfx_platform.wav` | Stepping onto the moving platform | [Plataforma en movimiento] |

If the audio is not yours and not AI-generated, state its **source and license** in the PR (for example CC0 from freesound.org).

## 4. Generative AI (mandatory declaration)

For every file generated or assisted by AI, add a row to [`docs/AI-USAGE.md`](AI-USAGE.md) and to your PR:

| File | Tool and version | Prompt (**in English**) | Result | Manual changes |
|---|---|---|---|---|
| `trash.png` | Leonardo.ai (Phoenix 1.0) | "pixel art plastic bottle, 32x32, transparent background, muted colors" | Bottle sprite | Cropped to 64×64, lowered saturation, cleaned the outline |

AI output must be **post-processed**: do not upload it exactly as generated. Keep a screenshot of the original output for the technical report.

## 5. Documentation → `docs/`

Each member writes their contribution report per stage in `docs/contributions/<name>-stage<N>.md`: what they did, decisions, AI use and what is pending.
