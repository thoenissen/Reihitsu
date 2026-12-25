# The opening brace of a block is placed by the block's own visit and by its owner

| | |
|---|---|
| Kind | cleanup |
| Component | formatter line-break phase: `LineBreakBlockRewriter.VisitBlock`, `LineBreakContainedBlockRewriter`, `LineBreakBlockRewriter.NormalizeBodyBraces`, `BracePlacer.NormalizeContainedBlock` |

## Input

- `LineBreakBlockRewriter.VisitBlock` places a block's `{` from the token in front of the block. It reaches that token only when nothing inside the block changed during the visit.
- `LineBreakContainedBlockRewriter`, `NormalizeBodyBraces`, and `VisitSwitchSection` place the same brace again from the node that owns the block.
- The block that is a switch section's first statement is the exception: its `{` is left to the section.

## Output today

The two owners agree wherever a block has an owner that places it. A block behind an empty statement has none, so its brace depends on its content; [block-behind-empty-statement-on-its-line.md](block-behind-empty-statement-on-its-line.md) holds the outputs. `VisitSwitchSection` always rebuilds its section through `NormalizeContainedBlock`, and the tests of a block behind `;` in `SwitchSectionBlockBehindCommentTests` fail when it no longer does. Checked with `scripts/format.sh` on small fixtures against `main`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | section-block-comment | #2491 |
