Role: implementer
Commit: e8703c1
Verdict: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

36 of the 37 handed-over tests pass. One test, `StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed`, asserts a fix that SHARED-ORDER-004 forbids. The class form of the same shape gives the same result (see *Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Organization/RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer.cs` | Registers `SyntaxKind.ExtensionBlockDeclaration` as well. `OnTypeDeclaration` already takes a `TypeDeclarationSyntax`, and `ExtensionBlockDeclarationSyntax` derives from it, so the existing group logic runs over the block's `Members` | RH7103-010, RH7103-001 |
| `src/Reihitsu.Analyzer/Rules/Organization/RH7110MembersMustBeOrderedByAccessibilityAnalyzer.cs` | Same registration | RH7110-006, RH7110-001 |

No other production change was needed. What already holds on `main` and now applies to blocks:
- `OrderingDeclarationUtilities.GetOrderingAccessibilityGroup` returns `Private` for a member without a modifier whose parent is not an interface. That covers a block member (SHARED-ORDACC-002).
- `RegionDirectiveUtilities.GetTopLevelRegions(block)` keeps only directives whose `GetOwningTypeDeclaration` is the block. The innermost `BaseTypeDeclarationSyntax` is the block, so a region inside a block belongs to it and a region of `E` around the block does not split its members (SHARED-ORDER-004).
- `OrderingDeclarationUtilities.TryGetContainingTypeAndMember` takes the parent `TypeDeclarationSyntax`, which is the block. The RH7103 code fix (`TypeMemberOrderingCodeFixProviderBase`) therefore moves within `block.Members`. `IsMoveSafe` resolves `GetDeclaredSymbol(block)` to an `INamedTypeSymbol` (the tests show the fix is offered).

The method bodies are unchanged. `Initialize` carries `<inheritdoc/>`, and the summary of `OnTypeDeclaration` ("Analyze the type declaration") still fits, because a block is a `TypeDeclarationSyntax` (FC-031).

## Policy owners
- The member set an ordering rule walks is decided by its own registration list. `rg -n "SyntaxKind.UnionDeclaration\)" src/Reihitsu.Analyzer/Rules/Organization` finds RH7102, RH7104, RH7109, RH7308, RH7309, and RH7311, each with its own list. Decision 1 of `00-lead.md` leaves RH7102/RH7104/RH7109 out of scope, and the region rules are not in this run.
- Default accessibility: `rg -n "InterfaceDeclarationSyntax" src/Reihitsu.Core/OrderingDeclarationUtilities.cs` finds one owner, `GetOrderingAccessibilityGroup`. Reused, not changed.
- Region scope: `rg -n "GetTopLevelRegions" src/Reihitsu.Analyzer/Rules/Organization src/Reihitsu.Analyzer.CodeFixes` finds `RegionDirectiveUtilities.GetTopLevelRegions` as the one owner. Reused, not changed.
- Move safety: `OrderingMoveSafety` and `OrderingDeclarationUtilities.MoveRangeContainsDirectives`/`ChangesMemberOrder` are the one owner. Reused through `TypeMemberOrderingCodeFixProviderBase`, not changed.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 4 insertions(+), 2 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~ExtensionBlockTests"
# Failed!  - Failed: 1, Passed: 36, Total: 37  (StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed)
scripts/test.sh --configuration Debug --project analyzer
# Failed!  - Failed: 1, Passed: 13207, Total: 13208  (the same test only)
scripts/test.sh --configuration Debug --project architecture
# Passed!  - Failed: 0, Passed: 282, Total: 282
```
`scripts/format.sh` over both changed files: formatted 0 of 2.

## Disputed tests or scope
**`RH7103StaticElementsMustAppearBeforeInstanceElementsExtensionBlockTests.StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed`** (SHARED-ORDER-004, RH7103-004, RH7103-010)

- **What it asserts:** for
  ```csharp
  extension(int value)
  {
      #region Members

      public int Twice() => value * 2;

      public static int {|RH7103:Zero|}() => 0;

      #endregion
  }
  ```
  the test expects the diagnostic and also a fix that moves `Zero` in front of `Twice`, inside the region.
- **What the spec says:** SHARED-ORDER-004: "A fix MUST NOT offer a move when the moved span or the crossed span (SHARED-ORDER-003) contains a `#region` or `#endregion` whose partner lies outside that span." SHARED-ORDER-003 defines the crossed span as running "from the target's first trivia to the moved declaration's first trivia". `#region Members` is leading trivia of `Twice`, the target, so it lies in the crossed span, and its `#endregion` lies outside that span. The spec therefore requires that no fix be offered. RH7103-010 says the fix moves block members "as it moves the member of a type declaration".
- **Why they disagree:** the class form gives the same result. I ran it in a throwaway probe test, since deleted and never committed:
  ```csharp
  public class E { #region Members / public int Twice() => 2; / public static int Zero() => 0; / #endregion }
  ```
  The diagnostic is reported and no fix is applied, because `MoveRangeContainsDirectives` refuses the move. The class suite pins only the diagnostic for this shape (`StaticMembersAreReportedWhenTheyAppearAfterInstanceMembersInSameRegion`, `Verify(testCode, diagnostic)`). The test's expected output contradicts SHARED-ORDER-004/003 as written.
- **Two ways to resolve it:**
  - Change the test to the diagnostic-only or `VerifyNoCodeFixIsOffered` form. This matches the spec and the class behavior.
  - If the intent was "same region → fixed", the test implementer could put a member in front of `Twice` inside the region, so that `#region` is not in the crossed span.

  Allowing the move across a region opener that lies in the target's leading trivia would change the class behavior as well. That is a SHARED-ORDER-004 change, outside this run.

No scope growth.

## Architecture findings
_None._

## Follow-up candidates
_None new._ The two in `00-lead.md` stand.
