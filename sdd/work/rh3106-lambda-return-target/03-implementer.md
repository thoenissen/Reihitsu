Role: implementer
Commit: 0a62917b4e86f7655b60ad1981199700684f9ded
Verdict: tests pass

My prompt carried no intended fix. The issue text suggests one: reuse the code fix's outcome-based check. I based the change on RH3106-003 and on decision 1 in `00-lead.md`: decide on the binding outcome, by the cause, not with a guard for each kind of enclosing expression. The result is close to the issue's suggestion.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` | `TakesNaturalType` now first rebinds the code around the anonymous method without its parameter list, using `RewriteBindingUtilities.BindsAsBefore` with `node.WithParameterList(null)`. If the code binds as before and the anonymous method still converts to the same type, the method returns `false` (it does not take its natural type) before the probe runs. Reason: an anonymous method without a list has no type of its own, so that type came from the code around it. The probe made a sibling-typed conditional or switch follow it, and that probe binding is no longer consulted for these inputs. The implicitly typed array special case and the probe are unchanged and still decide every input whose removal does not bind as before. The XML summary was rewritten to describe the new order. | RH3106-003 (and RH3106-001) |
| `src/Reihitsu.Core/RewriteBindingUtilities.cs` | Lead decision 3: new public `BindsAsBeforeWithSameConvertedType(semanticModel, expression, replacement, cancellationToken)`. It is the single owner of the check "the code binds as before with the replacement, and the replacement converts to the type the expression converts to". | RH3106-002, RH3106-003 (behavior unchanged) |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs`, `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider.cs` | Lead decision 3: the analyzer's first check and the code fix's `KeepsMeaningAsync` both call the new Core method and no longer state the check themselves. The analyzer passes `node.WithParameterList(null)`; the code fix passes its trivia-preserving `BuildNodeWithoutList(node)`. | — |

## Policy owners
- `rg -n "BindsAsBefore|ProbeParameterName|WithParameterList\(null\)" src`. Owner of the binding outcome: `RewriteBindingUtilities.BindsAsBefore` in `src/Reihitsu.Core/RewriteBindingUtilities.cs`. Owner of "binds as before with the same converted type": `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType` in the same file, added under lead decision 3. Its two callers are the RH3106 analyzer (`TakesNaturalType`) and the RH3106 code fix (`KeepsMeaningAsync`). No other copy of the check remains. The analyzer's probe and its implicitly typed array special case still call `BindsAsBefore` and speculative binding directly, for their own different questions.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 31 insertions(+), 6 deletions(-). No new type. One new public member, `RewriteBindingUtilities.BindsAsBeforeWithSameConvertedType` (lead decision 3).
- This round (decision 3, commit 0a62917): 3 files changed, 19 insertions(+), 6 deletions(-).

## Deleted special cases
_N/A._ No shape is declared unsupported. `TakesNaturalTypeInImplicitlyTypedArray` stays, because the new check can only say "reported". It cannot say "takes its natural type", and that verdict is the one the array case returns.

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106"` gave `Failed: 38, Passed: 194, Total: 232`, as the test implementer reported.
- After: the same filter gave `Passed! - Failed: 0, Passed: 232, Skipped: 0, Total: 232`.
- `scripts/test.sh --configuration Debug --project analyzer` gave `Passed! - Failed: 0, Passed: 13557, Skipped: 0, Total: 13557`.
- `scripts/format.sh` on the changed file reported `Formatted 0 of 1 file(s)`.
- After decision 3: `scripts/format.sh` on the three changed files reported `Formatted 0 of 3 file(s)`. `scripts/build.sh --configuration Debug` gave 0 errors and 0 warnings. The RH3106 filter gave `Passed! - Failed: 0, Passed: 232, Skipped: 0, Total: 232`. `scripts/test.sh --configuration Debug --project core` gave `Passed! - Failed: 0, Passed: 1001, Skipped: 0, Total: 1001`.

## Disputed tests or scope
_None._ Lead decision 3 settled the consolidation I proposed in the first round; this round implements it.

## Architecture findings
_None new._ This change applies decision 1 for the class in this issue. The probe still decides every input whose removal does not bind as before: candidate choices under RH3106-002, natural-type positions, and the implicitly typed array. In that path the probe's stand-in can still change the type of an enclosing sibling-typed expression. I found no failing input there; the existing 232 RH3106 tests and the skeptic's matrix pass. The auditor may want to probe a conditional or switch whose other operand has a delegate type and whose removal is rejected by a competing overload, for example `Run(b ? () => delegate () { } : fs)` with overloads `Run(object)` and `Run(Func<Action<int>>)`.

## Follow-up candidates
_None._
