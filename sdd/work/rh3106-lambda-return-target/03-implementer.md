Role: implementer
Commit: 0322792ebd6e4e33b2d59b9f2c247fd03086b1f3
Verdict: tests pass

My prompt carried no intended fix. The issue text suggests one: reuse the code fix's outcome-based check. I based the change on RH3106-003 and on decision 1 in `00-lead.md`: decide on the binding outcome, by the cause, not with a guard for each kind of enclosing expression. The result is close to the issue's suggestion.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` | `TakesNaturalType` now first rebinds the code around the anonymous method without its parameter list, using `RewriteBindingUtilities.BindsAsBefore` with `node.WithParameterList(null)`. If the code binds as before and the anonymous method still converts to the same type, the method returns `false` (it does not take its natural type) before the probe runs. Reason: an anonymous method without a list has no type of its own, so that type came from the code around it. The probe made a sibling-typed conditional or switch follow it, and that probe binding is no longer consulted for these inputs. The implicitly typed array special case and the probe are unchanged and still decide every input whose removal does not bind as before. The XML summary was rewritten to describe the new order. | RH3106-003 (and RH3106-001) |

## Policy owners
- `rg -n "BindsAsBefore|ProbeParameterName|WithParameterList\(null\)" src` found three places. `RewriteBindingUtilities.BindsAsBefore` in `src/Reihitsu.Core/RewriteBindingUtilities.cs` owns the outcome, and the change reuses it. The RH3106 code fix's `KeepsMeaningAsync` asks the same question: binds as before without the list, with the same converted type. It uses the trivia-preserving `BuildNodeWithoutList` of the code-fix base. The analyzer's existing array special case also uses `node.WithParameterList(null)`.
- Both RH3106 components now state the predicate "binds as before without the list, same converted type" in two lines each. The analyzer cannot reference the code-fix base, and trivia does not affect binding. So I reused the Core owner and did not add a shared helper. Whether to add one is the lead's call; see *Disputed tests or scope*.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 18 insertions(+), 6 deletions(-). Of these, 7 lines are code and the rest is the XML summary. No new type and no new member.

## Deleted special cases
_N/A._ No shape is declared unsupported. `TakesNaturalTypeInImplicitlyTypedArray` stays, because the new check can only say "reported". It cannot say "takes its natural type", and that verdict is the one the array case returns.

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106"` gave `Failed: 38, Passed: 194, Total: 232`, as the test implementer reported.
- After: the same filter gave `Passed! - Failed: 0, Passed: 232, Skipped: 0, Total: 232`.
- `scripts/test.sh --configuration Debug --project analyzer` gave `Passed! - Failed: 0, Passed: 13557, Skipped: 0, Total: 13557`.
- `scripts/format.sh` on the changed file reported `Formatted 0 of 1 file(s)`.

## Disputed tests or scope
- Possible small consolidation, which I did not make: both RH3106 components now state the two-line predicate (`BindsAsBefore` without the list plus a converted-type comparison). It could become one public static on the analyzer that the code fix calls with its own `BuildNodeWithoutList` node. The cost is a new public member, so it is the lead's decision.

## Architecture findings
_None new._ This change applies decision 1 for the class in this issue. The probe still decides every input whose removal does not bind as before: candidate choices under RH3106-002, natural-type positions, and the implicitly typed array. In that path the probe's stand-in can still change the type of an enclosing sibling-typed expression. I found no failing input there; the existing 232 RH3106 tests and the skeptic's matrix pass. The auditor may want to probe a conditional or switch whose other operand has a delegate type and whose removal is rejected by a competing overload, for example `Run(b ? () => delegate () { } : fs)` with overloads `Run(object)` and `Run(Func<Action<int>>)`.

## Follow-up candidates
_None._
