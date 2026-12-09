Role: implementer
Commit: (this commit; parent 218483d)
Verdict: test disputed

Worked from 00-lead.md, 04-test-implementer.md, the change doc `sdd/changes/2026-12/rh7103-instance-operators.md`, and `sdd/specs/analyzer/RH7103.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Before the change, the handed-over tests failed as 04-test-implementer.md states (the analyzer class failed for "expected N actual 0", the four non-static Core rows failed).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/OrderingDeclarationUtilities.cs` | `IsStatic` no longer returns `true` for every `OperatorDeclarationSyntax` and `ConversionOperatorDeclarationSyntax`; the `static` modifier alone decides, for every member kind. XML summary updated to say so (FC-031). | RH7103-002 (and through it -006, -008, -010) |

No other production file changed: the analyzer and the code fix both read `OrderingDeclarationUtilities.IsStatic`, so the analyzer report, the fix's target pick (RH7103-006), Fix All (RH7103-008), and extension blocks (RH7103-010) follow from the one owner. Their inline comments do not mention operators and stay true.

## Policy owners
Policy: "is a member static for ordering".
`rg -n "IsStatic" src -g '*.cs'` — owner `OrderingDeclarationUtilities.IsStatic` (`src/Reihitsu.Core/OrderingDeclarationUtilities.cs`); consumers: RH7103 analyzer (line 72), RH7103 code fix (lines 40, 58), and inside the owner `ChangesOrder(... HasInitializer && IsStatic ...)` and `IsLayoutField`. The remaining hits (`NestedTypeAnalyzerHelper.IsStaticType`, `EqualityComparerArgumentUtilities` `IsStatic: true`, RH3005 `IFieldSymbol { IsStatic: true ...}`, RH7109's tuple field `IsStaticField`) are symbol properties or unrelated names, not copies of this policy.
`rg -n "OperatorDeclarationSyntax|ConversionOperatorDeclarationSyntax" src/Reihitsu.Core/OrderingDeclarationUtilities.cs` — the remaining hits are kind (`GetMemberKind`), diagnostic location, and explicit-interface checks; none decides static.
For operators, `HasInitializer` and `IsLayoutField` return false whatever `IsStatic` gives (no initializer, not a field/event field/property), so the move guard is unchanged, as the change doc states.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (with this commit): 1 file changed, 3 insertions(+), 7 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._ (no shape declared unsupported; the removed operator branch is the behavior the change doc replaces.)

## Tests run
```shell
scripts/build.sh --configuration Debug                      # 0 Error(s)
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7103"
#   Failed!  - Failed: 2, Passed: 248, Total: 250
scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.OrderingDeclarationUtilitiesTests"
#   Passed!  - Failed: 0, Passed: 25, Total: 25
scripts/test.sh --configuration Debug --project analyzer
#   Failed!  - Failed: 2, Passed: 14389, Total: 14391 (the same two tests)
scripts/test.sh --configuration Debug --project core
#   Passed!  - Failed: 0, Passed: 1009, Total: 1009
scripts/test.sh --configuration Debug --project architecture
#   Passed!  - Failed: 0, Passed: 282, Total: 282
```
`scripts/format.sh src/Reihitsu.Core/OrderingDeclarationUtilities.cs`: formatted 0 of 1 file(s). No other test project references `OrderingDeclarationUtilities`.

## Disputed tests or scope
Two tests in `tests/Reihitsu.Analyzer.Test/Ordering/RH7103StaticElementsMustAppearBeforeInstanceElementsOperatorTests.cs` are missing an expected diagnostic in their own input; I did not change them.

1. `StaticExplicitOperatorImplementationAfterAnInstanceOneIsReported` — the input declares
   ```csharp
   public interface I<T>
       where T : I<T>
   {
       void operator +=(int x);

       static abstract T operator +(T a, int x);
   }
   ```
   without markup on `+`, and asserts one diagnostic (on `C`'s explicit `+`). Actual: two — also `(6,32)-(6,33)`, the interface's `+`. RH7103-002 contains this exact interface as an example and marks `static abstract T operator {|RH7103:+|}` as reported (instance `+=` and static abstract `+` are both operators, both implicitly public interface members). The test asserts the opposite of the spec for that interface.
2. `StaticExplicitDecrementImplementationAfterAnInstanceExplicitIncrementImplementationIsReported` — same cause: the interface declares `void operator ++();` then `static abstract T operator --(T a);` without markup; actual adds `(6,32)-(6,34)` on the interface's `--`. By RH7103-002 (static `abstract` counts as static, every operator one kind, interface members public) it is reported.

In both cases the class part asserts exactly what the code produces; only the interface's marker is missing. The fix would be adding `{|RH7103:...|}` on line 6 of each input — a test-implementer change. No visible output is in question beyond what RH7103-002's interface example already specifies.

## Architecture findings
_None._

## Follow-up candidates
_None._
