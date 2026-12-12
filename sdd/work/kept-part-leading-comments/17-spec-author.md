Role: spec author
Commit: merge of 851157a (origin/main) into the branch, in progress in the working tree (merge base dc12bb4)
Verdict: spec written

Merge resolution of the spec files this role owns, per `00-lead.md` *Decisions taken* row 19. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH5404-003 — The fix lays out the declaration — merged: `main`'s wording (enum members each on their own line, FMT-BREAK-065, replacing "the members of an enum ... keep their layout among themselves") plus this run's sentence "The comment, documentation-comment, and directive lines above a member stay with it ... (SHARED-FIX-013, FMT-PIPE-037)", unchanged.
- RH5404 header `Uses` — union of both sides: `main` added FMT-BREAK-065, this run added FMT-DOC-008 and FMT-PIPE-037; sorted.
- `shared/code-fixes.md` header `Uses` — union of both sides: `main` added SHARED-STMT-007, this run added FMT-PIPE-037 and RH5304-004; sorted.

No requirement was added, renumbered, or reworded by the resolution beyond the union above.

## Consistency checks

- `sdd/specs/requirement-ids.txt` auto-merged: sorted, no duplicates; FMT-PIPE-037 (this run) and FMT-BREAK-065, RH3005-009..011, SHARED-STMT-007 (`main`) all present. No duplicate `###` heading ID across `sdd/specs`.
- Every ID in the two resolved `Uses` rows exists in `requirement-ids.txt`.
- `main`'s FMT-BREAK-065 changes enum examples in RH5404 (`One, Two` -> one per line). This run's own examples (RH5404 doc-comment example, FMT-PIPE-037, SHARED-FIX-013, the change doc `kept-part-leading-comments.md`) hold no enum example, so none became stale.
- `sdd/specs/README.md` auto-merged without conflict; this run's code-owner row for `formatter/pipeline.md` is intact.

## Examples for the tests

_None new._ The enum-per-line examples are `main`'s and come with its tests.

## Examples checked

No example was added or changed by the resolution. `scripts/test.sh --project architecture` was not run: `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` and `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` still hold conflict markers, so the solution does not build. The lead should have it run once those are resolved (the `Uses` rows changed).

## Output questions

_None._

## Internal choices

- Placed this run's "lines above a member stay with it" sentence directly after the FMT-PIPE-035 sentence in `main`'s paragraph, the same position it had on the branch. Alternative: a separate paragraph; rejected as needless churn.

## Follow-up candidates

_None._
