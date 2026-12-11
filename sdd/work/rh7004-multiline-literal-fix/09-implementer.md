Role: implementer
Commit: 9cb6c6c
Verdict: tests pass

Repair round for lead decisions 12 and 13 (`00-lead.md`). I worked from `00-lead.md`, `06-implementer.md`, `07-spec-author.md` with the RH3004 spec diff (210af28), and `08-test-implementer.md`. My prompt named the change asked, which is the RH3004-008 refusal of decision 13. That is the lead's recorded decision and the spec author's stated clause, so I implemented it as specified. The prompt carried no suspected cause or hoped-for verdict to ignore.

Baseline at ec5bc11, `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests`: `Failed: 8, Passed: 124, Total: 132`. The 8 failures are the four brace-line withholding tests, LF and CRLF, as `08-test-implementer.md` states. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | New private `OpensRawStringLiteralSpanningLinesOnOpeningBraceLine`. It walks only the nodes that intersect the rest of the opening brace's line. It returns `true` for a raw string literal (plain, UTF-8, or interpolated by raw quotes, also nested in a hole) that starts behind the brace on that line and ends on a later line. `WithholdsFixForLines` calls it on the block-body path only, after the parameter-list check. The summary of `WithholdsFixForLines` names the new refusal (FC-031). | RH3004-008 condition 2, RH3004-006, RH3004-007 |
| `src/Reihitsu.Core/RawStringLiteralUtilities.cs` | Takes over the predicate "raw string literal whose lines can span lines" as public `IsRawStringLiteralThatCanSpanLines`. It was private `IsRawStringLiteral` in `SyntaxIndentationUtilities`. The body is unchanged. | SHARED-FIX-007 (one owner, FC-015) |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | `MovesWithWrappedCode` calls the moved predicate. The private copy is deleted. | — |

## Policy owners
- `rg -n "IsRawStringLiteral\b|IsRawStringLiteralThatCanSpanLines|IsRawString\(" src --glob '*.cs'`:
  - `RawStringLiteralUtilities.IsRawStringLiteralThatCanSpanLines` is the one owner. Its consumers are `SyntaxIndentationUtilities.MovesWithWrappedCode` and the RH3004 brace-line check.
  - `KeptPartLayout.IsRawString` is the formatter's own interpolated-only check. It was left as it is; see `06-implementer.md`, scope item 5, and follow-up candidate 4 in `00-lead.md`.
- `rg -n "WithholdsFixForLines" src`: RH3004 only.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 11 files changed, 466 insertions(+), 180 deletions(-).
- Delta of this round: 3 files, 55 insertions(+), 15 deletions(-). Most of it is XML documentation.
- No new type. One new public member, `RawStringLiteralUtilities.IsRawStringLiteralThatCanSpanLines`, which is a private predicate moved to Core so it has one owner.

## Deleted special cases
_N/A._ No shape is declared unsupported. Escalation 10 is still open for the pre-auditor batch.

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7004|FullyQualifiedName~RH3004|FullyQualifiedName~RH5102|FullyQualifiedName~RH710|FullyQualifiedName~CodeFixCostTests"` → `Passed: 1694, Total: 1694`.
- `--project analyzer` → `Passed: 15043`.
- `--project core` → `Passed: 1006`.
- `--project formatter` → `Passed: 9152`.
- `--project architecture` → `Passed: 282`.
- `scripts/build.sh --configuration Debug` → `Build succeeded`. The RH2009 warning on `SyntaxIndentationUtilities.TryAppendShiftedLine` is still there and goes to the cleaner.
- `scripts/format.sh` over the three changed files: 0 of 3 reformatted.

## Disputed tests or scope
- **Scope, small:** the predicate moved from a private member of `SyntaxIndentationUtilities` to a public member of `RawStringLiteralUtilities`. Without the move, the RH3004 check would have needed a second private copy of it (FC-015).

## Architecture findings
_None._

## Follow-up candidates
_None._
