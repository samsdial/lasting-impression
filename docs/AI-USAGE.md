# Generative AI usage declaration

This file records every use of generative AI in the project, as required by the course. For each use it states the **tool and version**, the **prompt** (in English), the **result** and the **manual changes** made by the team member. AI output is never used without review: every row must describe real post-processing.

Rows marked _To complete_ must be filled in by the member responsible before the final delivery.

## Code

| Files | Member | Tool and version | Prompt (summary or exact) | Result | Manual changes |
|---|---|---|---|---|---|
| Unity base project, `GameBootstrap`, `LevelBuilder`, `PlayerController`, `PlayerInput`, `CameraFollow`, `SpriteFactory`, `GameConfig` (Stage 3, PR #5) | Sergio Martínez | Claude Code (Anthropic) | _To complete_ | Scripts that build the level, player and camera from code | _To complete_ |
| `Collectible`, `Hazard`, `PlayerHealth`, `FinishPoint`, `RestorationController`, `HudController`, `SubtitleManager`, `AudioManager` (Stage 3, PR #10) | Sergio Martínez | Claude Code (Anthropic) | _To complete_ | Collectibles, hazards, health, HUD, audio, subtitles and restoration | _To complete_ |
| `PlayerAnimator.cs` (Stage 3) | Esteban Camargo | _To complete_ | _To complete_ | Sprite selection by player state | _To complete_ |
| First `MovingPlatform.cs` and `LevelBuilder` integration (Stage 4, PR #11) | Esteban Camargo | ChatGPT (OpenAI), _version to complete_ | _To complete_ | Vertical moving platform created from the `M` symbol | _To complete_ |
| `MovingPlatform.cs`, `LevelBuilder.cs`, `HudController.cs`, `SoundNames.cs`, `SubtitleManager.cs`, `GameConfig.cs` (Stage 4, PR #16) | Sergio Martínez | Claude (Anthropic) | _To complete_ | Full moving platform with rider support, HUD indicator, sound and caption | Tested in Unity; _describe adjustments_ |
| Placement of `M` and its comments in `LevelData.cs` (Stage 4, PR #15) | Mariana Ramírez | Claude (Anthropic) | _To complete_ | Platform placed at row 9, column 47, before the last water gap | Reviewed and integrated in the repository (see `contributions/mariana-stages3-4.md`) |

## Art

| Files | Member | Tool and version | Prompt (in English) | Result | Manual changes |
|---|---|---|---|---|---|
| 16 sprites and 2 backgrounds in `Resources/Sprites/` (Stage 3) | Esteban Camargo | _To complete_ | _To complete_ | Character, tiles, collectibles, hazards and backgrounds | Cropping, transparency adjustment and nearest neighbor scaling |
| Stage 2 art concepts (`docs/stage-2/art-concepts/`) | Esteban Camargo | _To complete, or "no AI"_ | _To complete_ | Concept sheets | _To complete_ |

## Audio

Full prompts are listed in [`contributions/david-stage4.md`](contributions/david-stage4.md#5-ai-use-declaration).

| Files | Member | Tool and version | Prompt | Result | Manual changes |
|---|---|---|---|---|---|
| `music_tension`, `music_calm` | David Arana | Suno, _version to complete_ | See David's report | Instrumental loops | Hard limiter at -6 dB in Adobe Audition, exported as WAV |
| `sfx_trash`, `sfx_seed`, `sfx_damage`, `sfx_water`, `sfx_restore`, `sfx_species`, `sfx_platform` | David Arana | ElevenLabs, _model to complete_ | See David's report | Short sound effects | _To complete_ |

## Documentation

| Files | Member | Tool and version | Use | Manual changes |
|---|---|---|---|---|
| Repository cleanup, `README.md`, `docs/ASSET-GUIDE.md`, `CONTRIBUTING.md`, this file and translations of contribution reports | Sergio Martínez | Claude (Anthropic) | Restructured the repository and translated documents to English after the Stage 3 feedback | Reviewed by the team before merging |
