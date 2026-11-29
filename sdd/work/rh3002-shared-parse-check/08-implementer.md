Role: implementer
Commit: ae7a638117aeacbd85ff1237672ac74fc12adc1a
Verdict: tests pass (repair round 1: auditor 06 findings 1 and 3)

My prompt carried no intended fix or suspected cause beyond naming the worklist. The worklist and the remedy come from decisions 13 and 14 in `00-lead.md`. Finding 2 was the test implementer's (07), and I did not touch tests.

## thoenissen/Reihitsu#1603

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `ParsesAsWrittenWithoutParentheses` | Finding 1, decision 13: building the rewritten root (`root.ReplaceNodes`) and the re-parse (`RewriteParseUtilities.ParsesAsWritten`) run inside `try`. `catch (InsufficientExecutionStackException)` returns `true`, so the guards' decision stands for that pair and the tree callback never throws. The summary and `<returns>` now say so (FC-031) | RH3002-001 |
| same file, `GetTokensWithoutParentheses`, `<param name="decisions">` | Finding 3: the decisions are now described as the guards' decisions, which the parse check can still overrule; a pair it overrules is neither reported nor removed | none (comment only) |

### Policy owners
- `rg -n "InsufficientExecutionStackException" src --include=*.cs`: no `catch` anywhere in `src` before this change. The other hits are doc comments of methods that call `RuntimeHelpers.EnsureSufficientExecutionStack` (`LayoutComputer.ComputeBlockIndentation`, `ControlFlowBraceTransform.GetTokenBehindIfStatement`, `Reihitsu.Core.FluentChain`) and leave the exception to their callers. So the refusal has one owner: the RH3002 veto.
- Rewrite parses as written: still only `RewriteParseUtilities.ParsesAsWritten` (unchanged).

### Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 137 insertions(+), 51 deletions(-).
- This round: 1 file changed, 17 insertions(+), 6 deletions(-). No new type and no new member.

### Deleted special cases
_N/A._

### Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: Passed 284, Failed 0. This includes the three tests from 07 that were failing (`ParenthesesAtDeepEndOfBinaryChainAreReported`, `…LongerBinaryChain…`, `ParenthesesInLastBranchOfDeepElseIfChainAreReported`).
- `scripts/test.sh --project analyzer` (Release): Passed 12784, Failed 0.
- `scripts/test.sh --project architecture`: Passed 281, Failed 0.
- `scripts/format.sh` on the changed file: it reported the file as formatted, and the diff holds only my edit.

### Disputed tests or scope
_None._ The catch is the refusal that decision 13 chose. It is a cheap check on the outcome, not a model of the parser.

### Architecture findings
_None._

### Follow-up candidates
_None._ The pre-existing `ReplaceNode` stack-guard throw in the RH3001/RH3005/RH3101/RH3105 and RH3002 code fixes (auditor hint) is already dropped by decision 15.

## thoenissen/Reihitsu#877

Item 2's tree callback was where one throw dropped every RH3002 diagnostic of the file. The fix under #1603 closes that too, because the callback no longer throws. I made no separate change.

## Whole run

No lane change: production code only, in a file the run already changes.
