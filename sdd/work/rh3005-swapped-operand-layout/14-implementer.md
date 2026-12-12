Role: implementer
Commit: 3ea20cb
Verdict: tests pass

The prompt carried the lead's ask (make 13's failing tests pass, and remove code the withholding makes unreachable). That restates decision 14. It carried no separate suspected cause or hoped-for verdict. This handover works from `00-lead.md` (decision 14), `08-implementer.md`, `12-spec-author.md`, `13-test-implementer.md`, and `sdd/specs/analyzer/RH3005.md` (RH3005-009, RH3005-010, RH3005-011).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs` | `RegisterCodeFixesCoreAsync` adds a guard: the fix is offered only when at least one operand is on one line. The check is `SyntaxNodeUtilities.IsSingleLine` on each operand. It measures `node.Span`, from the first token's start to the last token's end, without trivia. So a line break inside a token counts as spanning lines, and a line break in front of the first token or behind the last token does not. This is decided on the code as written. | RH3005-011 |
| same | `TryMoveOperands`: when the right operand spans lines, the left operand is on one line (RH3005-011), so it is returned as written and gets no shift. Otherwise the right operand is on one line, so the left operand's first-token column is `comparisonColumn + Right.Span.Length + operator + 2`. | RH3005-009, RH3005-011 |
| same | XML summaries of `TryMoveOperands` and `ApplyCodeFixAsync`, and the guard comment, now describe the new withholding (FC-031). | — |

**Removed as unreachable:** in `TryMoveOperands`, the code that found the right operand's end column from the last line break of the moved right operand's text (`rightOperandText`, `lastLineBreak`, and the `lastLineBreak >= 0` branch of `rightEndColumn`). The left operand only moves behind a right operand on one line now. Behind a right operand that spans lines, the left operand is on one line, and `TryMoveOperand` ignores the shift for a one-line operand. So that branch only fed a value nobody used.

**Still reachable, kept:** the RH3005-010 check on the left operand. It is reached by the re-seeded test `FixIsWithheldWhenALaterLineOfTheLeftOperandBehindARightOperandOnOneLineWouldStartOneColumnLeftOfTheStatement`. The two `false` paths that `08-implementer.md` names as unreachable but needed by the `Try…` shape are unchanged.

## Policy owners
- "Spans lines": `rg -n "SpansLines|SpansMultipleLines|IsMultiLine|IsSingleLine|SpansMoreThanOneLine" src --type cs` finds `SyntaxNodeUtilities.IsSingleLine` / `IsSingleLineSpan` in Core, which I reused. Other hits are local wrappers of it (`SwitchCaseBraceRewriter.SpansMultipleLines`) or narrower checks (`RawStringLiteralUtilities.IsMultiLineRawStringLiteral`, `BlankLineCodeFixUtilities.IsMultiLineCommentGapToSiblingMember`). I wrote no new copy.
- Moving-line classification: unchanged from 08 (`SyntaxIndentationUtilities`).

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 190 insertions(+), 14 deletions(-).
- This round: 1 file, 18 insertions(+), 9 deletions(-).
- No new type and no new public member.

## Deleted special cases
_N/A._ The run declares no shape unsupported. The unreachable end-column branch is listed under *Changes*.

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"`: `Failed!  - Failed: 20, Passed: 179, Total: 199`. These are the 10 tests × 2 line endings that 13 names.
- After the change, the same filter: `Passed!  - Failed: 0, Passed: 199, Skipped: 0, Total: 199`
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed!  - Failed: 0, Passed: 15895, Skipped: 0, Total: 15895`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed!  - Failed: 0, Passed: 295, Skipped: 0, Total: 295`
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`

## Disputed tests or scope
_None._

## Architecture findings
_None new._ Decision 7's finding stands as recorded.

## Follow-up candidates
_None beyond those in `00-lead.md`._
