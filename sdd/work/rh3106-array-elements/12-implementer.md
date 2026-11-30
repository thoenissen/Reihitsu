Role: implementer
Commit: b8e3947
Verdict: tests pass

This is repair round 2, for finding #1 of `10-auditor.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The auditor's suggested change was a suggestion. I re-derived the design from RH3106-003, which this repair does not change, and from the tests of `11-test-implementer.md`.

The suggestion said to bind the element alone as a speculative expression. As written, that does not work for lambdas. `GetSpeculativeTypeInfo` on a lambda bound alone gives neither a `Type` nor a `ConvertedType`, so 6 of the 13 tests still failed. The design below binds the element in a way that gives the lambda's natural type.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` | `GetImplicitlyTypedArrayCreation` now also returns the array element that the anonymous method's position reaches, through a new `out ExpressionSyntax element`. `TakesNaturalTypeInImplicitlyTypedArray` first binds that element on its own, without the anonymous method's parameter list. It does this by binding it as the only element of a synthesized `new[] { element }`, at the array's position. If that one-element array has a delegate element type, the element has a delegate type of its own: from a conditional's other branch, a switch's other arm, or a lambda's declared or other returned type. The method then returns `false`, and the existing `BindsAsBefore` probe decides, as on `main`. Otherwise it checks the whole array's element type as before. A new private helper, `GetSpeculativeElementType`, holds the one binder query that both checks use. The summaries of `TakesNaturalType`, `TakesNaturalTypeInImplicitlyTypedArray`, and `GetImplicitlyTypedArrayCreation` now describe the new code (FC-031). | RH3106-003 |

The binder decides every case (FC-044). The position walk is unchanged. The auditor offered an alternative: delete the conditional and switch cases of the walk. I did not take it. With the element check in place, those cases change no output, and the element check is needed for the lambda family anyway.

## Policy owners
- The element type of an implicitly typed array without the list: `rg -n "ImplicitArrayCreationExpressionSyntax|GetSpeculativeTypeInfo" src --type cs` outside the formatter finds only this analyzer. There is one owner: the new `GetSpeculativeElementType`, which both checks use. RH6022 and the formatter use the node kind only for layout.
- Rebinding after a replacement: `RewriteBindingUtilities.BindsAsBefore` (`src/Reihitsu.Core/RewriteBindingUtilities.cs`). It is unchanged and still decides every element that has a delegate type of its own.
- Removing the parameter list: `node.WithParameterList(null)`. The code fix does the same at `RH3106…CodeFixProvider.cs:48`. The analyzer only binds with it, and the fix is unchanged.

## Production diff size
- `git diff --shortstat origin/main -- src`: 1 file changed, 142 insertions(+), 1 deletion(-).
- This round, `b8e3947` alone: 1 file, 50 insertions(+), 17 deletions(-).
- No new type and no new public member. There is one new private method, `GetSpeculativeElementType`, and one new `out` parameter on a private method.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3106UnnecessaryDelegateParenthesesShouldBeRemoved"` gave `Failed: 13, Passed: 147, Total: 160`. These are exactly the 13 tests of `11-test-implementer.md`.
- With a plain speculative bind of the element, the same filter gave `Failed: 6`: the lambda families. That is the reason for the one-element-array bind.
- After the change, the same filter gives `Passed! - Failed: 0, Passed: 160, Total: 160`.
- `scripts/test.sh --configuration Debug --project analyzer` gives `Passed! - Failed: 0, Passed: 12944, Total: 12944`.
- `scripts/test.sh --configuration Debug --project architecture` gives `Passed! - Failed: 0, Passed: 281, Total: 281`.
- `scripts/format.sh` on the changed file reported 0 of 1 files formatted.
- I also probed shapes that no test covers, with `scripts/apply-fix.sh RH3106` on fixtures in the scratchpad (since deleted). Each fixture compiles, and LF and CRLF agree:
  - static field initializer `new[] { B ? delegate () { } : S, new object() }`: fixed;
  - static field initializer `new[] { Action () => delegate () { }, new object() }`: fixed;
  - nested `new[] { new[] { B ? delegate () { } : S, new object() } }`: fixed;
  - the same inside a query `select`: fixed;
  - `new[,] { { B ? delegate () { } : S, new object() } }`: fixed;
  - `new[] { Func<Action> () => () => delegate () { }, new object() }`: fixed;
  - `new[] { () => delegate () { }, new object() }`: no-diagnostic, as RH3106-003 says.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Verdict: tests pass
