Role: spec author
Commit: d2ae17b51b38236f015164f7c05d04f2e29ca66f
Verdict: spec written

Merge of `origin/main` into the branch, conflicts in `sdd/formatter-architecture.md` and `sdd/specs/shared/code-fixes.md` resolved and the merge concluded as d2ae17b (the prepared message, `[skip ci]`). No other file was touched.

## Resolutions

- `sdd/formatter-architecture.md`, `LineBreakPhase` row: main's row kept ("one member per line in member declaration lists and in enum member lists", enum-members-per-line.md), with this run's removal applied — the clause ", which a comment, a directive, or disabled text keeps apart instead of refusing the input" behind the declaration-head joins is dropped, as unsupported-declaration-head-trivia.md (*Special cases*, the joins lose their refusal) states. The merge base held the clause; this run removed it, main kept it while adding the enum clause.
- `sdd/specs/shared/code-fixes.md`, `Uses` row: union of both sides — this run's `FMT-UNSUP-017` and main's `SHARED-STMT-007` (moved-statement-column.md). Main's non-conflicting SHARED-FIX-007 text change merged on its own.

`scripts/test.sh --project architecture` on the merged tree: Passed 295, Failed 0.

## Contradictions with main

None found. Main's spec changes (RH3004, RH3005, RH3208, RH5011, RH5103, RH5404, line-breaks-declarations, line-breaks-lists-expressions FMT-BREAK-038/065, line-breaks, pipeline FMT-PIPE text on RH5111 enum targets, statement-blank-lines, blank-line-after-brace-fixes, SHARED-FIX-007) change none of the requirements this run touches (FMT-UNSUP-014/017/024, FMT-BREAK-011/024/045/056/057/058, FMT-INDENT-015/034, RH5419-003/004, RH5110-006, SHARED-FIX-010). Every comment in a code line main added to the specs stands behind a lambda, a statement, a brace, or an enum member; none stands in a declaration head place this run declares unsupported, so no main example is now refused.

## Changed requirements
_None in this step._

## Examples for the tests
_Unchanged from 11-spec-author.md._

## Examples checked
_None in this step; no example changed._

## Output questions
_None._

## Internal choices
- Kept main's wording of the `LineBreakPhase` row and removed only this run's clause, instead of taking this run's row and re-adding the enum clause; both give the same text.

## Follow-up candidates
_None._
