Role: spec author
Commit: 13250704e52ed6ee23ffa788636b7d2ab38d2eba (HEAD), merging origin/main 9e8e84586580f6a1ace4d6c725a1df057da6a543
Verdict: spec written

Task: resolve the merge conflicts of `git merge origin/main` in `sdd/formatter-architecture.md` and `sdd/specs/formatter/unsupported-syntax.md`, keeping both sides (`squad/lead.md`, section 6). Both files are resolved and staged. The merge is neither committed nor aborted.

## Resolution

- `sdd/formatter-architecture.md`, the `PrecheckPhase` row: main's text plus this run's eleventh-shape additions ("behind the keyword of a type declaration, a namespace, or a using declaration, in front of the designation of a recursive or list pattern", FMT-BREAK-066/067), with main's new eighteenth shape (FMT-UNSUP-025, the accessor-list gap). A script checked that the result equals this run's text with main's eighteenth clause appended, so neither side lost a word.
- `sdd/specs/formatter/unsupported-syntax.md`, the `Uses` row: the union of both sides, sorted. It has this run's FMT-BREAK-066 and FMT-BREAK-067 and main's FMT-BREAK-024 and FMT-BREAK-025. The body merged on its own: main's FMT-UNSUP-025 section and this run's FMT-UNSUP-017 rows and boundary sentences sit side by side. They do not overlap, because the accessor-list `{` gap is not one of FMT-UNSUP-017's head gaps.

## Changed requirements
None beyond the resolution. The requirement-ID ledger merged on its own and is consistent: this run adds FMT-BREAK-066 and FMT-BREAK-067, main adds FMT-UNSUP-025, and no ID collides.

## Examples for the tests
_None._ (No requirement text changed.)

## Examples checked
- `Uses` row checked by hand: every ID is in `sdd/specs/requirement-ids.txt` and is referenced in the spec body, and every foreign ID the body references is in `Uses`.
- `scripts/test.sh --project architecture` was not run to completion: the build fails on the unresolved conflict markers in the analyzer test files (RH5110, RH5111, RH5412, RH7101). Run it again once the test implementer has resolved those files.

## Output questions
_None._

## Internal choices
_None._

## Follow-up candidates
_None._
