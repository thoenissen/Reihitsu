Role: test implementer
Commit: ba22cd90
Verdict: tests written

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing of that kind to ignore. Expected values come from SHARED-ATTR-008, -012, -021 and the RH55xx fix and withholding requirements, and from the lead's decision 2 (cell 6). None come from a patched copy of the code.

## Tests

Every analyzer test below except the cost test runs under LF and CRLF as `DataRow`s. All of them are in `tests/Reihitsu.Analyzer.Test/`.

New helpers in `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`:

- **`VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing<TScope>(source, selector)`** checks:
  - the parse shape: one attribute list; the selected brace of the nearest enclosing `TScope` is missing; and that brace is the only missing brace among the list's ancestors;
  - exactly one analyzer diagnostic, on the list;
  - no action registered.
- **`VerifyCodeFixWhileABraceOfTheOwnDeclarationIsMissing(source, fixedSource)`** checks:
  - the parse shape: a brace of `attributeList.Parent` is missing, and no brace of an enclosing node is missing;
  - one diagnostic, on the list;
  - the exact fixed text, line endings included;
  - no diagnostic on the result.

A fixture that the parser reads into another shape fails in the shape assertions, so it cannot pass on a brace the test did not mean.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5505…FixIsOfferedWhenTheClassOwningTheListIsMissingItsClosingBrace` | RH5505-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** (fix withheld today) |
| `RH5505…FixIsOfferedWhenTheClassOwningTheListIsMissingItsOpeningBrace` | RH5505-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5505…FixIsOfferedWhenTheRecordOwningTheListIsMissingItsClosingBrace` | RH5505-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5507…FixIsOfferedWhenTheStructOwningTheListIsMissingItsClosingBrace` | RH5507-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5521…FixIsOfferedWhenTheInterfaceOwningTheListIsMissingItsClosingBrace` | RH5521-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5509…FixIsOfferedWhenTheEnumOwningTheListIsMissingItsClosingBrace` | RH5509-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5509…FixIsOfferedWhenTheEnumOwningTheListIsMissingItsOpeningBrace` | RH5509-003, SHARED-ATTR-008, SHARED-ATTR-012 (cell 6) | own-declaration helper | **fails** |
| `RH5505…NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace` | RH5505-004, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5505…NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsOpeningBrace` | RH5505-004, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingBlockIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingSwitchStatementIsMissingItsOpeningBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingSwitchStatementIsMissingItsClosingBrace` (top-level statements) | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingObjectInitializerIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingCollectionInitializerIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingArrayInitializerIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingWithInitializerIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5513…NoFixIsOfferedWhenTheEnclosingAnonymousObjectIsMissingItsClosingBrace` | RH5513-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5517…NoFixIsOfferedWhenTheEnclosingEnumIsMissingItsClosingBrace` | RH5517-004, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5530…NoFixIsOfferedWhenTheEnclosingAccessorListIsMissingItsClosingBrace` | RH5530-005, SHARED-ATTR-012 (cell 5) | enclosing-brace helper | passes |
| `RH5505…NoFixIsOfferedForASemicolonRecordWhenTheEnclosingBraceIsOffItsDepthColumn` | RH5505-004, SHARED-ATTR-021 (cell 3) | `VerifyNoCodeFixIsOffered` | passes |
| `RH5513…FixIndentsAMethodOfAnExtensionBlockAtTheBlocksDepth` | RH5513-004, SHARED-ATTR-008 (cell 7, dispatch type) | `Verify` | passes |
| `Base/TargetAttributePlacementCodeFixProviderBaseCostTests.RegisteringTheFixGrowsLinearlyWithTheNestingDepth` | FC-046, cost matrix (no tag) | own: registers the RH5513 fix for a local function in 200 and 1600 nested blocks; checks the exact fixed text at both depths; then compares per-registration time (min of alternating samples, CPU and wall-clock), bound 16 | passes (ratio about 6) |

**Cost test sensitivity.** I checked this in a throwaway worktree that was never committed and has been deleted. There I made the guard quadratic by calling `ComputeBaseIndentLevel(ancestor)` for every brace-scope ancestor. The ratio rose to 57 against the bound of 16, and the test failed. On the unchanged code the ratio is 5.8 to 6.3.

**The failing tests fail for the right reason.** The 14 cell-6 runs (7 tests × LF/CRLF) pass every shape assertion and the "one diagnostic, on the list" assertion. They then fail at `Assert.IsNotNull(actual)`: the fix is withheld. That confirms the skeptic's reading that today's guard withholds the fix on the list's own declaration. Under decision 2, the implementer makes them pass.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Cell 6: the list's own class, record, struct, interface, or enum misses its closing brace, or its class or enum misses its opening brace; nothing encloses the list | LF, CRLF | code-fix path (analyzer reports, then registration) | reproduced | observed: diagnostic reported, no action registered. Expected: the fix is offered, and the declaration moves to column 0 on its own line (SHARED-ATTR-012 withholds only for enclosing braces; RH55xx-003) |
| Every cell 5 kind with a missing brace the parser can produce | LF, CRLF | code-fix path | holds | withheld as SHARED-ATTR-012 states |
| Cell 3: a semicolon-declared record in a class whose brace is off its column | LF, CRLF | code-fix path | holds | withheld (SHARED-ATTR-021) |

The formatter counterpart is not involved: the placement edit does not pass through the formatter, and the formatter returns sources with syntax errors unchanged.

## Not covered, and why

- **Cell 1** (semicolon-declared types at top level after other code), **cell 2** (semicolon type nested in a braced scope), **cell 4** (enclosing type with a missing closing brace), **cell 8** (initializer and anonymous-object alignment), and **cell 9** (off-column braces): already pinned by the tests the skeptic names in `01-skeptic.md`. No new test, per `coverage-first.md`. The interface-in-class member of cell 2 is pinned through the same `TypeDeclarationSyntax` arm by `RH5507…UnionAttributeListOnDeclarationLineIsReportedAndMoved`.
- **Cell 7, switch section and file-scoped namespace:** pinned by `RH5513…VerifyCodeFixIndentsInsideSwitchSection` and `RH5505…VerifyCodeFixDoesNotIndentInsideFileScopedNamespace`.
- **Cell 5, missing opening brace on an enclosing type, enum, accessor list, initializer, anonymous object, or block:** the parser does not produce these shapes around an attribute list. I parsed fixtures for each with Roslyn 5.12 (`/tmp` scratch tool, not committed):
  - an enclosing type or enum without `{` does not take the following members as children;
  - a property without `{` loses its accessors;
  - `new Config` / `new Action[]` / `new` without `{` attaches the lambda elsewhere and turns the local function into a method;
  - a `try` block without `{` attaches the attribute list to the block itself, which no placement rule reports.

  The missing-opening-brace side is therefore covered where it can occur: block-scoped namespace and switch statement.
- **Cell 5, complex-element initializer alone missing its closing brace:** I found no fixture where only the complex element's brace is missing. Every shape I tried also left the outer collection initializer, or the enclosing class, unclosed. Static proof that the four tested initializer kinds stand for it: every initializer kind, complex element included, is the single type `InitializerExpressionSyntax`. That type is one arm in both switches (`rg "InitializerExpressionSyntax initializer" src` → `TargetAttributePlacementCodeFixProviderBase.GetScopeBraces` and `SyntaxIndentationUtilities.IsIndentingAncestor`).
- **Cell 6 for union:** a union is declared in this repository's fixtures with a semicolon. It is a `TypeDeclarationSyntax`, the same arm as the class, record, struct, and interface cell-6 tests.
- **Fix All:** it runs through the same registration guard (skeptic's *Surfaces*). Each class's `FixAllCorrectsEveryDiagnostic` already pins it. No co-occurring instances change.
- **Failure classes walked:**
  - FC-002, FC-003, FC-015, FC-016 (one owner of the decision; both sides of brace state and position), FC-027 (nested semicolon type), and FC-046 (cost) are covered above.
  - FC-031 (stale summaries) is a review item for the cleaner and auditor, not testable.
  - Gap, trivia, comment, and directive classes, and the *Trivia in a gap*, *Both sides of a removed token*, *Documentation-comment ownership*, and *Picking the last element* matrices, cannot be reached: the change edits no gap or token and picks no element (skeptic's *Breaking inputs*).
  - Naming and Renamer classes do not apply.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~MissingItsClosingBrace|FullyQualifiedName~MissingItsOpeningBrace|FullyQualifiedName~ASemicolonRecordWhenTheEnclosingBraceIsOffItsDepthColumn|FullyQualifiedName~FixIndentsAMethodOfAnExtensionBlockAtTheBlocksDepth|FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5505ClassAttributesMustFollow|FullyQualifiedName~RH5507StructAttributesMustFollow|FullyQualifiedName~RH5509EnumAttributesMustFollow|FullyQualifiedName~RH5511ConstructorAttributesMustFollow|FullyQualifiedName~RH5513MethodAttributesMustFollow|FullyQualifiedName~RH5517FieldAttributesMustFollow|FullyQualifiedName~RH5521InterfaceAttributesMustFollow|FullyQualifiedName~RH5530AccessorAttributesMustFollow|FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"
```

On this head, the second command gives 175 tests, 14 failed (exactly the cell-6 runs), and 161 passed. The architecture tests pass (282).

## Follow-up candidates

_None._
