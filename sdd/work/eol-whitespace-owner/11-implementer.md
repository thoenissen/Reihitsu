Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/eol-whitespace-owner/11-implementer.md`)
Verdict: tests pass

Repair round 1, decisions 10 and 12. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The auditor's suggested changes were treated as suggestions; the change below is derived from FMT-CLEAN-010 and the failing tests.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/BlockWrapTriviaUtilities.cs` | `GetCarriedTrailingTrivia`, `endsLine: true` branch: keeps the trailing trivia as written up to its first end-of-line trivia (`TakeWhile`) and then adds the caller's line break, instead of cutting it behind the last comment. The whitespace in front of the written line break now stays for `CleanupPhase`. The `endsLine: false` branch (used by `ControlFlowBraceTransform` and by the terminal `break` whose line the next label ends) is unchanged. XML summary updated (FC-031). | FMT-CLEAN-010 (decision 10) |
| `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs` | Comment-only: the two inline comments at the last-label and last-statement call sites now say the line ends behind the trailing trivia as written, not "behind its comments" (FC-031). | FMT-CLEAN-010 |
| `src/Reihitsu.Formatter/Utilities/EndOfLineWhitespace.cs` | Comment-only `<remarks>`: drops "the only phase"; states that every earlier phase leaves the whitespace to the cleanup phase except the using-directive phase and the structural requirements that remove it with a token they remove, as FMT-CLEAN-010 states. | FMT-CLEAN-010 (decision 12, auditor #2) |

## Policy owners
`rg -n "RemoveTrailingWhitespace|StripBeforeFollowingLineBreak|CleanWhitespaceBeforeEndOfLine|StripTrailing|TrimEnd\(" src/Reihitsu.Formatter --type cs`, plus `rg -n GetCarriedTrailingTrivia src`:
- Owner in the pipeline: `CleanupPhase.CleanWhitespaceBeforeEndOfLine` / `StripTrailingWhitespaceAtEndOfLine` -> `EndOfLineWhitespace.StripBeforeFollowingLineBreak` (only caller: `CleanupPhase`).
- Named exceptions (FMT-CLEAN-010): `UsingTrailingTriviaBuilder.StripTrailingLayoutTrivia`; `TargetWriteBackUtilities` 133/183/233 (outside the pipeline); `DeclarationClosingBraceSemicolonRemovalTransform` (FMT-STRUCT-031 carve-out).
- Out of class, unchanged from auditor 08's list: joins (`LineBreakTriviaUtilities`:227, `TernaryLineBreakRewriter`, `EmptyTypeDeclarationSemicolonTransform`), whitespace starting a line (`ChainLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `ExpressionBodyToBlockConverter`:140), comment text (`DocCommentElementNormalizer`).
- `BlockWrapTriviaUtilities.GetCarriedTrailingTrivia` no longer removes the whitespace in either branch.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: 4 files changed, 16 insertions(+), 57 deletions(-).
- Round delta: 3 files changed, 14 insertions(+), 20 deletions(-) (one behavior line, the rest comments and a deleted loop). No new type or member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~EndOfLineWhitespaceOwnerTests"`: Passed 43/43 (the 9 failing switch-case tests of 10 now pass).
- `scripts/test.sh --configuration Debug --project formatter`: Passed 8628/8628.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13870/13870.
- `scripts/test.sh --configuration Debug --project cli`: Passed 482, Skipped 1.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282/282.
- `scripts/format.sh` over the three files: 0 of 3 changed.
No test assertion, input, or expected value was changed. `scripts/verify-text-only.sh` was not run separately for the `EndOfLineWhitespace` remark because it shares this commit with a behavior change; the diff of that file is a `<remarks>` edit only.

## Disputed tests or scope
_None._

## Architecture findings
_None._ (The switch-case phase was the unnamed owner auditor 08 found; it now leaves the decision to `CleanupPhase`.)

## Follow-up candidates
_None._
