Role: spec author
Commit: 18d171b (merge of `origin/main` 2ad336e into 5a7128e)
Verdict: spec written (merge conflict resolved; nothing on either side became stale)

`05-spec-author.md` stays valid. This handover holds only the merge.

## Blocker for the implementer

`scripts/test.sh --project architecture` (Release, its default) does not build:

```text
src/Reihitsu.Core/SyntaxIndentationUtilities.cs(16,21): error RH2111: This type has 517 lines of code, which exceeds the limit of 500.
```

The merge did not cause it: `Reihitsu.Core` of 5a7128e fails the same way in Release and warns in Debug, and `main` does not change the file. It comes with b6ccda0; `07-implementer.md` says the Release build was not run. Every Release build and test run is blocked until it is fixed. It is production code, so it is untouched here.

## Changed requirements

None. The one conflict was the `Uses` row of `sdd/specs/formatter/pipeline.md`: this run adds SHARED-COMMENT-006, main adds FMT-STRUCT-006, neither removes an ID. The row holds both.

## Checked after the merge

- No requirement ID stands twice in `requirement-ids.txt` or as a heading. This run adds none; main adds RH8106-003, RH8203-003, RH8309-008, and RH8309-009.
- `formatter-architecture.md`: main changes the row `CleanupPhase`, this run the row `LineBreakPhase`.
- `line-breaks-lists-expressions.md`: main changes the `Why:` of FMT-BREAK-016, this run FMT-BREAK-015, -046, and -063.
- `unsupported-syntax.md`: main changes the `Why:` of FMT-UNSUP-020, this run FMT-UNSUP-011.
- No text of this run relies on what main replaced: the assignments RH5111 left out, the final line break of a directive, or the place of a comment behind an expression body's `;`.

## Examples checked

`origin/main` against the merged tree, both from their own scripts:

- Every example of RH5108 and RH5111, with `apply-fix.sh`, LF and CRLF: identical results.
- Every example of `structural-transforms.md`, `cleanup.md`, `pipeline.md`, and `expression-body-conversion.md`, with `format.sh`: identical, except this run's own example of FMT-PIPE-024, which changes as it states.
- Change doc, sections 5 and 6: `format.sh` turns every input into its *after* block on the merged tree. That includes the array initializer `new object[]⏎{ Get(⏎a) }` in one pass, which `04-spec-author.md` and `05-spec-author.md` could not confirm. The RH5111 fix gives its *after* block too. The fixes of RH5206, RH5302, RH5308, and RH5401 were not run again.
- `scripts/test.sh --project architecture --configuration Debug`: 367 passed, 0 failed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
