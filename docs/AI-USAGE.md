# Generative AI usage declaration

This file records every use of generative AI in the project, as required by the course. For each use it states the **tool and version**, the **prompt** (in English), the **result** and the **manual changes** made by the team member. AI output is never used without review: every row must describe real post-processing.

Rows marked **Pending (member)** were not documented by that member at the time of this update. Sergio's rows summarize the prompts used, because the exact text of every conversation was not kept.

## Code

| Files | Member | Tool and version | Prompt (summary or exact) | Result | Manual changes |
|---|---|---|---|---|---|
| Unity base project, `GameBootstrap`, `LevelBuilder`, `PlayerController`, `PlayerInput`, `CameraFollow`, `SpriteFactory`, `GameConfig` (Stage 3, PR #5) | Sergio Martínez | Claude Code (Anthropic), workflow `/backlog` → `/story` → `/pair` | Summary: "Build a Unity 2D platformer level entirely from code from a text map, with a player that moves with WASD, arrows or gamepad, a camera that follows it and colored placeholders while the art is missing. Identifiers and comments in English." One user story per branch. | Scripts that build the level, player and camera from code | Wrote and prioritized the user stories, reviewed every script, tuned jump and speed values in Unity, ran the game to accept each story |
| `Collectible`, `Hazard`, `PlayerHealth`, `FinishPoint`, `RestorationController`, `HudController`, `SubtitleManager`, `AudioManager` (Stage 3, PR #10) | Sergio Martínez | Claude Code (Anthropic), workflow `/story` → `/pair` | Summary: "Add trash and seed collectibles, polluted water and gorse hazards, water-drop health, an accessible HUD with contrast above 4.5:1, subtitles for every important sound and the restoration of the wetland from gray to green." | Collectibles, hazards, health, HUD, audio, subtitles and restoration | Defined the accessibility criteria, connected the team's sprites and audio, checked contrast with WebAIM, play-tested in Unity |
| `PlayerAnimator.cs` (Stage 3) | Esteban Camargo | Pending (Esteban) | Pending (Esteban) | Sprite selection by player state | Pending (Esteban) |
| First `MovingPlatform.cs` and `LevelBuilder` integration (Stage 4, PR #11) | Esteban Camargo | ChatGPT (OpenAI), version pending (Esteban) | Pending (Esteban) | Vertical moving platform created from the `M` symbol | Pending (Esteban). Replaced later by PR #16 |
| `MovingPlatform.cs`, `LevelBuilder.cs`, `HudController.cs`, `SoundNames.cs`, `SubtitleManager.cs`, `GameConfig.cs` (Stage 4, PR #16) | Sergio Martínez | Claude (Anthropic) | Summary: "Add a machine mechanic for Stage 4: a moving platform that crosses the last polluted water gap on its own and carries the player, with a sound, a subtitle and a HUD indicator so its state is never carried by audio alone." Then: "Compare my scripts with the open PRs and integrate them into main." | Full moving platform with rider support, HUD indicator, sound and caption | Chose the platform position with Mariana's map, reviewed the integration against Esteban's version, play-tested in Unity and committed the generated `.meta` files |
| Placement of `M` and its comments in `LevelData.cs` (Stage 4, PR #15) | Mariana Ramírez | Claude (Anthropic) | Pending (Mariana) | Platform placed at row 9, column 47, before the last water gap | Reviewed and integrated in the repository (see `contributions/mariana-stages3-4.md`) |

## Art

| Files | Member | Tool and version | Prompt (in English) | Result | Manual changes |
|---|---|---|---|---|---|
| 16 sprites and 2 backgrounds in `Resources/Sprites/` (Stage 3) | Esteban Camargo | Pending (Esteban) | Pending (Esteban) | Character, tiles, collectibles, hazards and backgrounds | Cropping, transparency adjustment and nearest neighbor scaling |
| Stage 2 art concepts (`docs/stage-2/art-concepts/`) | Esteban Camargo | Pending (Esteban) | Pending (Esteban) | Concept sheets | Pending (Esteban) |

## Audio

Full prompts are listed in [`contributions/david-stage4.md`](contributions/david-stage4.md#5-ai-use-declaration).

| Files | Member | Tool and version | Prompt | Result | Manual changes |
|---|---|---|---|---|---|
| `music_tension`, `music_calm` | David Arana | Suno, version pending (David) | See David's report | Instrumental loops | Hard limiter at -6 dB in Adobe Audition, exported as WAV |
| `sfx_trash`, `sfx_seed`, `sfx_damage`, `sfx_water`, `sfx_restore`, `sfx_species`, `sfx_platform` | David Arana | ElevenLabs, model pending (David) | See David's report | Short sound effects | Pending (David) |

## Documentation

| Files | Member | Tool and version | Use | Manual changes |
|---|---|---|---|---|
| Repository cleanup, `README.md`, `docs/ASSET-GUIDE.md`, `CONTRIBUTING.md`, this file and translations of contribution reports | Sergio Martínez | Claude (Anthropic) | Prompt: "Review the teacher's Stage 3 comments that were not applied, focusing on the repository and code, and propose how to solve them." Then: "Open a cleanup PR with the proposal." | Reviewed every change, decided to keep a short team table with roles, and verified the Unity project still runs |
| E-portfolio site (`docs/index.html`, `docs/site/`) | Sergio Martínez | Claude (Anthropic) | Prompt (translated): "For the e-portfolio structure, replicate the site we made for another university project (guardianes-del-agua), reusing its order and features, and rebuild all the information with our teammates' data." Claude wrote the HTML, CSS and JavaScript from the Stage 5 reports and the game sprites. | Chose GitHub Pages from `docs/` on `main`; reviewed the preview; teammates add their reflections and the pending links |
| WebGL build in `docs/play/` and itch.io package | Sergio Martínez | Claude (Anthropic) | Prompt (translated): "Check that the WebGL build zip is complete for itch.io and integrate it into the e-portfolio." Claude found the build was Brotli-compressed without decompression fallback, decompressed the `.br` files, pointed `index.html` to the uncompressed files and set the canvas to 960×600. | Built the game in Unity 6, chose to keep that build instead of rebuilding, uploaded it to itch.io and added the itch.io link |
