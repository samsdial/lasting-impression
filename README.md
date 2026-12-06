# Guardians of the Wetland

2D platformer about the wetlands of the Sabana de Bogotá, made in Unity by team **Lasting Impression** for the course *Programming for Video Games* (213027A), Universidad Nacional Abierta y a Distancia (UNAD).

The player is a guardian who crosses a polluted wetland, collects trash and native seeds, avoids polluted water and thorny gorse, and restores the wetland at the finish, where the level turns from gray to green and a native species (the Bogotá rail) returns.

**E-portfolio:** https://samsdial.github.io/lasting-impression/ (published with GitHub Pages from `docs/`).

## How to play

| Action | Keyboard | Gamepad |
|---|---|---|
| Move | A / D or arrow keys | Left stick |
| Jump | Space, W or up arrow | A button |
| Music volume | 1 / 2 | — |
| Effects volume | 3 / 4 | — |

Goal: collect all 8 pieces of trash and reach the finish to restore the wetland. You have water drops as health; polluted water and gorse cost one drop each.

## Mechanics

- **Collectibles:** trash (required to restore) and native seeds.
- **Hazards:** polluted water (back to the start) and gorse (push back).
- **Machine mechanic (Stage 4):** a moving wooden platform that crosses the last polluted water gap on its own.
- **Restoration:** the level, background and music change from polluted to restored.

## Accessibility (WCAG 2.2 / UDL)

- Every important event has visual and audio feedback, and every important sound has a subtitle.
- HUD text sits on a dark panel with contrast above 4.5:1.
- Collectibles and hazards differ by shape, not only by color.
- Keyboard (WASD and arrows) and gamepad are supported, and music and effects volumes are independent.

## Run the project

1. Install Unity 2022.3 LTS or Unity 6.
2. Clone the repository and open the `guardianesDelHumedal/` folder in Unity Hub.
3. Open any scene and press Play. The whole level is built from code by `GameBootstrap`, so no scene setup is needed.

## Repository structure

```
lasting-impression/
├── guardianesDelHumedal/          Unity project
│   └── Assets/
│       ├── Resources/Sprites/     art loaded by name (see docs/ASSET-GUIDE.md)
│       ├── Resources/Audio/       music and sound effects
│       └── Scripts/               Core, Level, Player, Gameplay, UI, Audio, Editor
├── docs/
│   ├── ASSET-GUIDE.md             file names and formats for art and audio
│   ├── AI-USAGE.md                generative AI declaration (tools, prompts, changes)
│   ├── REVIEW_CHECKLIST.md        checklist to review pull requests
│   ├── contributions/             individual contribution reports per stage
│   ├── evidence/                  screenshots used as evidence
│   ├── stage-1/                   Stage 1 deliverables (archived)
│   └── stage-2/                   Stage 2 art concepts (archived)
├── CONTRIBUTING.md                branch, commit and pull request rules
└── LICENSE
```

## Team

| Member | GitHub | Role |
|---|---|---|
| Sergio Martínez E | samsdial | Lead programmer, engine systems and repository |
| Mariana Ramírez | marianaramirez2413-dotcom | Technical designer (level design) |
| Esteban Camargo | estebancsar | Gameplay programming and character art |
| Yisel Sofía Moreno Muñoz | — | Graphics and rendering |
| David Arana | DARANA9 | Sound design |

## Stages

| Stage | Content |
|---|---|
| 1 | Team formation and version control setup (`docs/stage-1/`) |
| 2 | Game design and art concepts (`docs/stage-2/`) |
| 3 | Art and audio implementation, accessibility |
| 4 | Machine mechanic: moving platform |
| 5 | End-of-game logic, publication and player testing |

## Generative AI

AI tools were used for parts of the code, art and audio. Every use is declared in [`docs/AI-USAGE.md`](docs/AI-USAGE.md).

## License

[MIT](LICENSE)
