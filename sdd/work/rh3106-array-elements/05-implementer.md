Role: implementer
Commit: aef3929
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The design below comes from RH3106-003 as amended at db5b277 and from the tests at 8c2b0ce.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer.cs` | `TakesNaturalType` first asks the new `TakesNaturalTypeInImplicitlyTypedArray`. It returns `true` (not reported) when the anonymous method's position is an element of an implicitly typed array creation, and the binder gives that array creation no delegate element type once it is bound alone (`GetSpeculativeTypeInfo`, `BindAsExpression`) without the anonymous method's parameter list. Otherwise the existing `BindsAsBefore` probe decides, as before. The new `GetImplicitlyTypedArrayCreation` finds the array. Parentheses, a conditional branch, a switch arm, and the expression an anonymous function returns (expression body or `return` of the innermost anonymous function, not a local function or member) pass the position on. Every other node ends it, so an argument inside an element (`new[] { Run(delegate () { }) }`) still goes to the existing probe. Nested array initializers of a higher rank lead up to their creation. The summary of `TakesNaturalType` is updated (FC-031). | RH3106-003 |

The binder computes the array's element type (FC-044). No element kind is modeled. The only syntax walk is the list of positions that RH3106-003 itself names as passing the position on: parentheses, conditional, switch, function return, and array element.

## Policy owners
- `rg -n "ImplicitArrayCreation" src --type cs`: no owner of an array element-type decision. The hits are formatter layout (`KeywordSpacingRule`, `JoinedGapUtilities`, `ArrayInitializerBraceLineBreakRewriter`, `MethodChainAlignmentContributor`, `ObjectInitializerContributor`) and RH6022 spacing.
- Rebinding after a replacement: `RewriteBindingUtilities.BindsAsBefore` (`src/Reihitsu.Core/RewriteBindingUtilities.cs`). It is still the owner for every other position and is unchanged. The array check runs before it and only adds a "not reported" outcome.
- Removing the parameter list: the code fix uses `node.WithParameterList(null)` (`RH3106…CodeFixProvider.cs:48`). The analyzer's array check uses the same rewrite for binding only. The code fix is unchanged.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 110 insertions(+), 1 deletion(-). No new type and no new public member. There are two new private methods.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3106UnnecessaryDelegateParenthesesShouldBeRemoved"`: `Failed: 38, Passed: 102, Total: 140`, as handed over.
- After the change, the same filter: `Passed! - Failed: 0, Passed: 140, Total: 140`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 12924, Total: 12924`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 281, Total: 281`.
- `scripts/format.sh` on the changed file: formatted (braces added to the switch sections).
- Untested probes with `scripts/apply-fix.sh RH3106` (scratchpad, deleted afterwards), LF and CRLF:
  - `var x = new[] { Run(delegate () { }) };` with `static int Run(Action a)`: fixed (still reported).
  - `Action a = new[] { Action () => delegate () { } }[0]();`: fixed (still reported).
  - `Action a = new[] { delegate () { }, s }[0];` with `Action s`: fixed.
  - `new[] { b ? delegate () { } : null }[0]();`: no-diagnostic. This is consistent with RH3106-003 ("a conditional … passes the position on"; `b ? delegate { } : null` has no type). No test pins this conditional-inside-element cell.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._

Verdict: tests pass
