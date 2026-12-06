# Stage 3 contribution — Esteban Camargo

## Role in the project
Character art and animation.

## Work done
- Prepared five character sprites: idle, two walk frames, jump and hurt.
- Prepared trash, seed, polluted and restored ground, water, gorse and the finish sign.
- Adapted two backgrounds that show the polluted and the restored wetland.
- Adjusted sizes, transparency and names of the 16 PNG files.
- Wrote `PlayerAnimator.cs` to choose the sprite according to the player state.
- Delivered the assets through the `arte-esteban` branch and a Pull Request.

## Tools and AI use
AI was used to generate and adapt graphic assets and to assist with the code. The output was then cropped, its transparency adjusted and scaled with nearest neighbor filtering. Details are in [`docs/AI-USAGE.md`](../AI-USAGE.md).

## Validation and pending work
Sprite sizes and transparency were checked. The animator passed isolated logic tests. Pending: validate its integration in Unity, connect the hurt animation and review the difference between the requested size and the importer settings.
