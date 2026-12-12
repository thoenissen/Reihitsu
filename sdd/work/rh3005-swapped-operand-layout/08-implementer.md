Role: implementer
Commit: 45ba98e
Verdict: tests pass

The prompt included the lead's ask: make the failing tests that 07 names pass, and delete the fallback per decision 9. That restates decisions 9 and 11. It did not carry a separate suspected cause or a hoped-for verdict. This handover works from `00-lead.md` (decisions 7–13), `04-implementer.md`, `06-spec-author.md`, `07-test-implementer.md`, and `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-010).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs` | `TryMoveOperand` takes the indentation of the line the comparison starts on, which is the width of the leading whitespace and so the column of the first token or comment. It refuses when a later line moves with the operand (`SyntaxIndentationUtilities.MovesWithWrappedCode == true`, the classifier the pre-shift already uses) and its whitespace plus the shift would land left of that indentation. Empty lines and blank code lines (whitespace starting in trivia) do not count. A whitespace-only raw content line, which starts inside a token, counts by its whitespace. A line that lands exactly on the indentation is offered. The new `TryMoveOperands` holds both operands' shift computation, moved from `ApplyCodeFixAsync`. `RegisterCodeFixesCoreAsync` calls it as a guard, so the fix is withheld. `ApplyCodeFixAsync` uses it too, and always passes both operands as parts through `GetParts`. | RH3005-010, RH3005-009 |

**Deleted fallback (decision 9):** the `keepsRight` / `keepsLeft` flags and the code that left out an operand that could not keep its lines from the parts list (`List<TextSpan> parts`). The formatter's other mode (FMT-PIPE-035, *A part that cannot keep its lines*) is no longer reachable from RH3005, so decision 10 holds. The XML summaries of `TryMoveOperand` and `ApplyCodeFixAsync` now describe the withholding instead of the fallback (FC-031).

Two `false` paths stay, because the `Try…` out-parameter shape needs them. Neither is reachable today:
- The refusal of `TryShiftWrappedLines` would need disabled text in the operand, which RH3005-006 already withholds, or a text line short of whitespace, which the new check already refuses since the indentation is at least 0.
- The `TryMoveOperands == false` return in `ApplyCodeFixAsync` cannot happen, because registration already ran the same check.

## Policy owners
- Moving-line classification: `rg -n "MovesWithWrappedCode|TryShiftWrappedLines" src --type cs` finds the owner `SyntaxIndentationUtilities` (Core). RH3005 reuses `MovesWithWrappedCode` for the check and adds no classifier of its own.
- Leading whitespace: `rg -n "GetLeadingWhitespace" src --type cs` finds `FormattingTextAnalysisUtilities.GetLeadingWhitespace` (reused) and `RawStringLiteralUtilities.GetLeadingWhitespaceLength`. No new copy.
- The blank-line test (`root.FindToken(line.Start).Span.Contains(line.Start) == false`) repeats the condition that the private `TryAppendShiftedLine` in Core uses to write a blank line empty. It is one expression. Sharing it would need a new public Core member, so I did not.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 181 insertions(+), 14 deletions(-). This round alone: 1 file, 83 insertions(+), 34 deletions(-). No new type and no new public member.

## Deleted special cases
- The fallback for an operand that cannot keep its lines was deleted as decision 9 asked (see *Changes*).
- No change doc lists special cases, since the run declares no shape unsupported.

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"`: `Failed!  - Failed: 22, Passed: 145, Total: 167`. This matches 07.
- After the change, same filter: `Passed!  - Failed: 0, Passed: 167, Skipped: 0, Total: 167`
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed!  - Failed: 0, Passed: 15863, Skipped: 0, Total: 15863`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed!  - Failed: 0, Passed: 295, Skipped: 0, Total: 295`
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`

## Disputed tests or scope
_None._

## Architecture findings
_None new._ Decision 7's finding (two classifiers of moving lines) still stands. The withholding uses only the Core classifier, so the disagreement of decision 9 class (b) is no longer reached.

## Follow-up candidates
_None beyond those in `00-lead.md`._
