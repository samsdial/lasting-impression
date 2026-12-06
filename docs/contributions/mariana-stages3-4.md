# Mariana Ramírez — Level design (level as a text map)

> **File edited:** `guardianesDelHumedal/Assets/Scripts/Level/LevelData.cs`
> **Goal:** design the level as a text map that follows the gameplay metrics.

---

## Stage 3 contribution

### What I did

I designed the level map in `LevelData.cs` as a **text map** where every character is one tile. The level is built from code by `LevelBuilder`, so **the scene does not need to be built by hand** in Unity: changing the text grid is enough, and the game turns it into platforms, ground, collectibles and the finish.

### Legend used in the map

| Symbol | Meaning |
|---|---|
| `.` | Empty |
| `#` | Ground or platform (solid) |
| `P` | Player spawn (only one) |
| `T` | Collectible trash (8 in total) |
| `S` | Native seed (5 in total) |
| `F` | Finish / restoration point (only one) |

*(Polluted water `~` and gorse `R` were left ready for block 2; the map could already include them because the builder ignored them until they were implemented.)*

### Map (Stage 3 version)

```
............................................................
.....................................................T.SF...
.................................................T..########
.........................................ST...####..########
...................................T....####..####..........
...........................S.....####...####................
......................T...####...####.......................
...........S........####..####..............................
.......S..###.......####....................................
...P.T###T###....T..........................................
############....##############....##############....########
```

### Metrics table (design decision)

These values come from the player physics in `PlayerController.cs` and define the level design.

| Metric | Required value | Implemented value |
|---|---|---|
| Level rows | 10 to 12 rows | **11 rows** |
| Row length | All the same | **60 columns** (all identical) |
| Maximum jump height | ~3 tiles | `jumpHeight = 3.2` → platforms rise **at most 3 tiles** |
| Jump length | ~4–5 tiles | Maximum horizontal gap of **4 tiles** |
| Trash (`T`) | 8 | **8** |
| Seeds (`S`) | 5 | **5** |
| Spawn (`P`) | 1 | **1** |
| Finish (`F`) | 1 | **1** |
| Increasing difficulty | From left to right | **Yes**: low, wide platforms near the spawn; higher and shorter ones toward the finish |

### How each rule was met

- **Platforms at most 3 tiles higher:** every platform on the path rises 1–3 tiles above the previous one, within the jump reach (`jumpHeight = 3.2`).
- **Gaps of at most 4 tiles:** the gaps between ground sections are up to 4 tiles, right at the jump length limit (4–5).
- **Same row length, 10–12 rows:** 11 rows × 60 columns, with no uneven rows (avoids broken edges in `LevelBuilder`).
- **Increasing difficulty:** the first section is wide ground with low platforms; toward the end platforms become higher and shorter and need more precise jumps, up to the finish on the upper right plateau.
- **Collectibles along the path:** 8 pieces of trash and 5 seeds spread along the way, so they are collected while moving toward the finish.

### Verification

- The map was **checked against the rules** (exact counts, equal row length, a single `P` and `F`, jump reach and gaps ≤ 4).
- The **finish is reachable** from the spawn following platforms within jump range.
- Every collectible sits **on a reachable surface** of the path.
- **Pending manual test in Unity:** press Play and fine-tune the jumps.

---

## Stage 4 contribution — Integration of the moving-platform level update

**Branch / file:** `guardianesDelHumedal/Assets/Scripts/Level/LevelData.cs`
**Assignment goal:** incorporate the Stage 4 "machine mechanic" (moving platform) into the level map, on top of the design delivered in Stage 3.

### What I actually did

I reviewed the level-map update proposed for the Stage 4 machine mechanic — a new map
symbol (`M`) representing a moving platform that travels across one of the polluted-water
gaps — and integrated it into the project's `LevelData.cs`, together with the updated
legend and design-decision comments that document where the platform sits and why.

I am stating plainly, for accuracy, that **the placement of the platform (row 9, column 47)
and the written rationale for it were produced with AI assistance** (Claude), as part of a
set of Stage 4 scripts requested by a teammate on behalf of the whole group. My own
contribution at this point is the review and integration of that change into the
repository's `LevelData.cs`, not the original design of the placement itself. This is
recorded for transparency in [`docs/AI-USAGE.md`](../AI-USAGE.md).

### What the updated map changes

- Adds the symbol `M` to the legend, for a moving platform that is not controlled by the
  player.
- Places `M` in row 9 (the row with the ground and hazards), column 47, right before the
  third and last polluted-water gap (columns 48-51).
- Keeps every other row of the Stage 3 map unchanged: still 11 rows of 60 characters each,
  the same counts of trash (8), seeds (5), spawn (1) and finish (1).
- The water gap it crosses is still 4 tiles wide, so it remains jumpable on its own — the
  platform is an additional way across the same obstacle, not the only way.

### What is still pending (not yet done by me)

- **Play-testing in the Unity Editor.** I have not yet opened Play mode to confirm that the
  platform appears, that the player can stand on it, or that it actually carries the player
  across the gap. This has to happen before the mechanic can be marked as verified.
- **Confirming the design reasoning against the jump metrics.** The Stage 3 table above
  (jump height 3.2 tiles, gaps ≤ 4 tiles) already covers the rest of the level; I still need
  to confirm, by testing, that the platform's speed and travel distance (set in the proposed
  `MovingPlatform.cs`) feel right in practice and not just on paper.
- **Any further adjustment** to the platform's position, speed or travel distance, if testing
  shows it needs one, will be documented here once done.

I am leaving this section separate from the Stage 3 "Verification" above, because that one
describes rules that were actually checked for the Stage 3 map, and I do not want to imply
the same level of verification applies to this new element yet.
