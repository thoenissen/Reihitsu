# `FluentChain.AttachedParts` is built but never read by production code

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Core` `FluentChain` |

## Input

- `src/Reihitsu.Core/FluentChain.cs`: the `AttachedParts` property and the list `Collect` builds for it.
- `src/Reihitsu.Core/FluentChainAttachedPart.cs` and the `FluentChainAttachedPartKind` enum.
- `tests/Reihitsu.Core.Test/FluentChainTests.cs`: the only reader of `AttachedParts`.
- `sdd/specs/shared/fluent-chain-layout.md` (SHARED-CHAIN-001) and `sdd/specs/README.md` name `FluentChainAttachedPart` as a code owner, so the removal also touches those specs.

## Output today

No copies disagree: the model is dead weight. A whole-word search over `src/` finds `AttachedParts` read nowhere outside `FluentChain.cs`; only `FluentChainTests` reads it. `AttachedPartGapUtilities.StartsAttachedPart` is a separate, live helper and is not part of this cleanup.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | core-dead-public-members | #2393 |
