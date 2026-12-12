Role: implementer
Commit: bc4cde8 (base; the production change and this handover are in the commit that adds this file)
Verdict: tests pass

Repair round 1. My prompt named the issue, slug, lane, branch, head, the handovers to read, and the one finding: the validator's failure of `ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters`. It carried no intended fix, suspected cause, or hoped-for verdict. I derived the cause myself.

## Cause

The test is right, and the production code is wrong. The measured cost of one fix grows faster than linearly, and the validator's 20.56 is not noise on a linear path:

- In isolation on head bc4cde8, the test passed with ratios between 13.3 and 18.5. The RH5109 cost test runs the same formatter entry point and produces the same output list, and it gave ratios of 5.8 to 9.0.
- A direct timing harness kept outside the repository (`/tmp/prof5107`) timed one RH5107 fix per list length. The time per parameter at 800, 1600, and 3200 parameters was 466, 576, and 890 µs. The RH5109 input of the same lengths gave 435, 382, and 356 µs.
- A `dotnet-trace` profile of the 3200-parameter fix put 54 % of the time in `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, which the line-break phase calls from `LineBreakListRewriter.VisitParameterList`. That helper ran one `ReplaceTokens` over the whole list for every comma that starts a line. That is O(n) rebuilds of an O(n) list, so the cost was quadratic in the number of leading commas. The RH5107 input has a leading comma at every parameter. The RH5109 input has none, so only RH5107 paid the cost. The old hand-written RH5107 edit never reached this helper.
- After I rewrote the loop to build every edit first and call `ReplaceTokens` once, the helper still took 44 % of the time. The profile placed that time in Roslyn's `SyntaxReplacer.CalculateVisitationCriteria` / `HashSetExtensions.Any`. That code tests every visited node against the span of every replaced token, so it is O(n·k) as well. The summary of `TokenRewriter` already names this cost and offers that rewriter as the replacement.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs` | `CollapseSeparatorsToPreviousElementLine` now computes every comma's edit from the original tokens and rewrites the list once, through `TokenRewriter.RewriteTokens` with a dictionary lookup. Before, it called `ReplaceTokens` once per moved comma. The output is the same: each edit touches only the comma and the last token of the element in front of it. It reads only the trivia of those two tokens and the leading trivia of the token behind the comma, and no edit writes that trivia. `HasLineBreakBetween`, `CreateJoinedTrailingTrivia`, and `EndLineInFrontOf` are trivia-only (`TokenGapAnalysis.Between`, `SyntaxTriviaUtilities.AreSeparatedByEndOfLine`). The summary and the `getElements` parameter doc now describe the new code (FC-031). | FC-046, *Cost on the analyzer path*; no output change (FMT-BREAK-011/012/038 unchanged) |

No change to the RH5107 provider. No new type and no new member.

After the change, the harness gives the same time per parameter for the RH5107 input as for the RH5109 input: 353 µs against 371 µs at 3200 parameters, and 438 µs against 448 µs at 6400. The cost test now reports ratios of 6.8 to 10.1 for one fix and 7.5 to 12.9 for Fix All, over three runs.

## Policy owners
- `rg -n "CollapseSeparatorsToPreviousElementLine" src --type cs`: one owner, `LineBreakTriviaUtilities`. It has 9 call sites in `LineBreakListRewriter` and `LineBreakInitializerRewriter`, and they all get the linear cost.
- One-walk token rewrite: `TokenRewriter.RewriteTokens` (`src/Reihitsu.Formatter/Pipeline/Core/Rewriter/TokenRewriter.cs`) is reused. I did not write a private copy.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src` before this round: `1 file changed, 54 insertions(+), 122 deletions(-)`.
- The delta of this round: `1 file changed, 20 insertions(+), 11 deletions(-)`, in `src/Reihitsu.Formatter`. That is a second production component, the formatter. The lane-check should see it.
- No new type.

## Deleted special cases
_N/A._

## Tests run
`scripts/format.sh` on the changed file formatted 0 of 1 files. I ran a Release build with `scripts/build.sh`, which gave 0 warnings and 0 errors. Then:
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests"`, three times: 2 passed each time.
- `scripts/test.sh --no-build --project formatter`: 9219 passed, 0 failed.
- `scripts/test.sh --no-build --project analyzer`: 15616 passed, 0 failed.
- `scripts/test.sh --no-build --project architecture`: 282 passed.
- `scripts/test.sh --no-build --project core`: 1013 passed.
- `scripts/test.sh --no-build --project cli`: 482 passed, 1 skipped.

## Disputed tests or scope
- No test is disputed. The cost test's bound is right: the cause was a quadratic formatter helper.
- **Scope.** The repair is in `Reihitsu.Formatter`, which the earlier handovers do not name. It is a shared helper with nine call sites in the line-break phase, and none of their outputs changes. The quadratic path also existed on `main` for whole-document formatting, the CLI, and every formatter-delegating fix of a list with many commas that start their lines. This run's RH5107 fix is what exposed it on the analyzer path.
- **Regression test.** `AGENTS.md` asks for a regression test before a formatter fix. The only test that guards this path is the RH5107 cost test in `Reihitsu.Analyzer.Test`. No formatter-level cost test covers a long list whose commas start their lines, for example a whole document through `ReihitsuFormatter`, or an argument list or initializer. The lead may route that test to the test implementer.

## Architecture findings
_None._

## Follow-up candidates
- Other batch `ReplaceTokens` calls in the line-break phase use Roslyn's replacer with a replacement set that can grow with a list or chain: `LineBreakTriviaUtilities.JoinGaps` (line 289), `LineBreakListRewriter` (line 570), `BinaryOperatorLineBreakRewriter` (line 234), and `GenericConstraintLineBreakRewriter` (line 252). They may be O(n·k) for the same reason. I have not checked this or measured it.
