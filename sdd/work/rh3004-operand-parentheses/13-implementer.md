Role: implementer
Commit: 793bf15 (base); production change in 4ca7342 and e8e84cd, this handover in the commit that adds this file
Verdict: tests pass

Repair round 1, for `00-lead.md` decisions 9 and 10 (auditor findings #1, #2, #3), against RH3004-012 as `11-spec-author.md` (e296c5a) amended it. The prompt named the auditor's suggested changes as suggestions only. I re-derived each change from RH3004-012 and SHARED-FIX-010. The prompt carried no suspected cause or hoped-for verdict.

Before the change, on 793bf15 (Debug), `RH3004UseLambdaSyntaxOperandTests`: 38 total, 2 failed, as `12-test-implementer.md` says. The failures were `SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix` and `OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | `IsOperandOfUserDefinedOperatorAsync` (finding #1): it no longer checks only the direct parent. It first steps up through parentheses and the null-forgiving `!`, in any order and number, using the shared `ValueTransparencyUtilities.GetOutermostTransparentWrapper`. It then asks whether the parent of the node it reached is a binary expression. A cast stops the walk, because it is not a transparent wrapper. | RH3004-012, second paragraph |
| same | XML summary of `IsOperandOfUserDefinedOperatorAsync` (finding #2). It now names the walk and the cast stop. It names the bound operator, and the candidate operators where none was bound. It names the `null` semantic model, which counts as user-defined and withholds. The `<returns>` names the `null` case too. | FC-031 |
| same | The lambda and the pair are now built separately (finding #3). `CreateLambdaExpression(anonymousMethodExpression, lambdaAnnotation)` builds the lambda exactly as the formatter receives it: with the anonymous method's trivia outside a pair position, and with no trivia in a pair position. `CreateReplacementExpression(anonymousMethodExpression, lambdaExpression)` only wraps it in the pair, and the anonymous method's trivia goes on the pair. Registration now asks `ReihitsuFormatter.FindUnsupportedSyntax(CreateLambdaExpression(anonymousMethodExpression, null))`, the node `FormatNodeInDocumentAsync` receives. `ApplyCodeFixAsync` composes the two. Both summaries were rewritten. | SHARED-FIX-010, FC-043; RH3004-012 output unchanged |

## Policy owners
- Walk through parentheses and `!`. `rg -n "SuppressNullableWarningExpression" src` found `ValueTransparencyUtilities` (SHARED-DIAG-005: parentheses and `!` change neither the value nor its type). It is the same set and the same reason RH3004-012 gives ("pass their operand on as it is"), so I reused it instead of a private loop. My first commit, 4ca7342, had the private loop; e8e84cd replaced it. The class is `internal` in `Reihitsu.Analyzer`, which already grants `InternalsVisibleTo("Reihitsu.Analyzer.CodeFixes")`, and other code fixes use it already. The other hits (`FluentChain`, `AttachedPartGapUtilities`, `FluentChainAnalyzerBase`) are layout policies, not this one.
- `rg -n "UserDefinedOperator" src`: only `IsOperandOfUserDefinedOperatorAsync`.
- Which parent gets a pair: unchanged, `IsWrittenInParentheses` only (see `07-implementer.md`).

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 105 insertions(+), 19 deletions(-).
- Delta of this round, `git diff --shortstat 793bf15 HEAD -- src`: 1 file changed, 49 insertions(+), 22 deletions(-).
- No new type and no new public member. One new private method, `CreateLambdaExpression`, split out of `CreateReplacementExpression`.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh` over the changed file: formatted 0 of 1.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: Passed! Failed: 0, Passed: 262, Total: 262.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 14399, Total: 14399.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 282, Total: 282.

## Disputed tests or scope
- Finding #3 has no test. As the auditor states, every current FMT-UNSUP shape gives the same answer for the pair with trivia and for the bare lambda, so no input can tell the two apart today. The change is pinned only by the code. Every RH3004 test still passes on the new question.
- The shared walk comes from SHARED-DIAG-005's owner, which `sdd/specs/shared/diagnostics.md` specifies for diagnostics that judge a value. RH3004-012 states its own walk with the same set, so nothing in the spec changes. If the lead wants the reuse named, `ValueTransparencyUtilities` could be listed as a user in RH3004's `Uses`. I did not change the spec, because that is the spec author's.

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
