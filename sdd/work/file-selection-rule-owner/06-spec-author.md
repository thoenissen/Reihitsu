Role: spec author
Commit: dc6f439
Verdict: spec written

This pass carries out the lead's decision 4. The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond that recorded decision.

## Changes

- `sdd/specs/cli/reihitsu-format.md`: the code-owner cell names `FileSelection` instead of `GeneratedFileUtilities`. The implementer renamed the type to `FileSelection` in 4b611d7.
- `sdd/specs/README.md`: the index row of `cli/reihitsu-format.md` got the same edit, so it stays in sync.
- No other spec, rule page, or `scripts/README.md` passage names `GeneratedFileUtilities` or `FileSelection` (checked with `rg`). No spec covers `Reihitsu.Tooling` or the trivia-free measurement, so no spec needs a new `Uses` row for the new caller.

## Change doc check

I compared `sdd/changes/2026-12/file-selection-rule-owner.md` (Accepted) with what was built at dc6f439. It still matches, and I left it unchanged:

- *What*: there is one definition in `Reihitsu.Cli` (`FileSelection`). The handler's private `IsInBuildOutputDirectory` and `TriviaFreeCommand`'s copies (its suffix array, its build-output method, and its own comparer) are deleted, and both callers now call `FileSelection`.
- *The owner lives in `Reihitsu.Cli`*: the implementer added `InternalsVisibleTo("Reihitsu.Tooling")` and a Tooling→Cli project reference. `FileSelection.IsInBuildOutputDirectory` uses `PathComparison.Comparer`.
- *The architecture tests keep their own helper*: their helper and suffix list are unchanged. The only edit in that project is a comment that now names the renamed type.
- *Visible output changes: None*: the CLI-006 and CLI-007 tests pass unchanged, according to `05-implementer.md`.

The change doc names no owner type, so the rename does not make any of it stale.

## Changed requirements

_None._ Only the code-owner metadata changed. CLI-006 and CLI-007 are unchanged.

## Examples for the tests

_None_ new. The tests for CLI-006 and CLI-007 stay as they are.

## Examples checked

No example was added or changed. `scripts/test.sh --project architecture` passed 331 of 331 after the edit. Before the edit, `SpecConsistencyTests.EveryCodeOwnerNamesAnExistingType` was failing.

## Output questions

_None._

## Internal choices

1. I put `FileSelection` in the same position in the owner list that `GeneratedFileUtilities` held, not in a new sorted position. The list is not sorted, and this keeps the diff to one token. The alternative was to reorder the list.

## Follow-up candidates

_None_ beyond C1 and C2 in `00-lead.md`.
