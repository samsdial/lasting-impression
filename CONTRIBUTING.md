# Contributing to Guardians of the Wetland

How every team member contributes to the repository. Art and audio file names and formats are in [`docs/ASSET-GUIDE.md`](docs/ASSET-GUIDE.md).

## Setup

1. Ask the repository owner (samsdial) to add you as a collaborator.
2. Clone the repository and open `guardianesDelHumedal/` in Unity Hub (Unity 2022.3 LTS or Unity 6).

```bash
git clone https://github.com/samsdial/lasting-impression.git
```

## Workflow

1. **Sync `main`** before you start: `git checkout main && git pull origin main`.
2. **Create a branch** named `type/short-description`, in English and lowercase:
   `feat/end-game-screen`, `fix/platform-collision`, `art/player-spritesheet`, `audio/victory-sfx`, `docs/stage5-report`.
3. **Commit** small, descriptive changes from your own GitHub account.
4. **Push** your branch and open a **Pull Request** to `main`, filling in the template.
5. Another member reviews it with [`docs/REVIEW_CHECKLIST.md`](docs/REVIEW_CHECKLIST.md) and merges it. Do not merge your own PR without a review.

## Commit messages

Always in **English**, in the imperative, and saying **what** changed and **why** when it is not obvious. Use a prefix:

| Prefix | Use |
|---|---|
| `feat:` | New gameplay, art or audio |
| `fix:` | Bug fix |
| `docs:` | Documentation |
| `refactor:` | Code change without new behavior |
| `chore:` | Maintenance (`.meta` files, settings, cleanup) |
| `test:` | Automated tests |

Good: `feat: add victory screen with subtitle and sound`
Bad: `Add files via upload`, `Update LevelData.cs`, `cambios`

When uploading from the GitHub website, replace the default message ("Add files via upload") with a descriptive one.

## Code rules

- Identifiers and comments in English; comments explain functions, conditions and loops.
- The scene is built from code: never require manual scene or Inspector setup.
- All colors in `GameConfig`; new map symbols are handled in `LevelBuilder`.
- After Unity imports new files, commit the generated `.meta` files.

## Generative AI

Every use of AI (code, art, audio or text) is declared in your PR **and** in [`docs/AI-USAGE.md`](docs/AI-USAGE.md): tool and version, prompt in English, result and manual changes.

## What does not go in the repository

Personal files (photos, favorite dishes), duplicated assets, editor caches (`Library/`, `Temp/`, `.vs/`) and tool caches. Keep the root clean: game files go in `guardianesDelHumedal/`, documents in `docs/`.

## Releases

At the end of each stage the repository owner creates an annotated tag on `main`, for example:

```bash
git tag -a v2.0 -m "Stage 5: final playable version"
git push origin v2.0
```
