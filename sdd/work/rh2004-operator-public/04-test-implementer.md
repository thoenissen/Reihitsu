Role: test implementer
Commit: 581bf01 (the head the tests were run on; production code unchanged)
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected values come from RH2004-007's examples and the maintainer's answers 1A to 4A in `00-lead.md`, not from a patched copy of the code.

All tests are in `tests/Reihitsu.Analyzer.Test/Design/RH2004AccessModifierMustBeDeclaredAnalyzerTests.cs`. Each one goes through the new private helper `VerifyOperatorFix`. It calls `Verify(source, fixedSource, …)` and sets `CompilerDiagnostics = None`, because a reported operator never compiles. Each test is a full `CSharpCodeFixVerifierTest` run: the diagnostics from markup, one-pass convergence, and Fix All (document, project, and solution) when a source holds several diagnostics.

On 581bf01 (production code unchanged), the new tests fail 22 cases and the 60 others pass. Every diff line of every failure is the accessibility keyword alone. The actual output has `private`, or `internal` in a namespace and at file level, where the expected output has `public`. No markup, span, or layout mismatch shows up. `scripts/test.sh --project architecture` now passes 282/282: RH2004-007 is covered.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixAddsPublicToOperatorAndConversionOperators` (LF, CRLF). Replaces the characterization test `VerifyFixAddsPrivateToOperator`, which pinned the old `private` | RH2004-007 (example 1) | `Verify` via `VerifyOperatorFix` | fails (writes `private`) |
| `VerifyFixAddsPublicToCheckedAndInstanceOperators` (LF, CRLF) | RH2004-007 (example 2) | same | fails |
| `VerifyFixAddsPublicToExtensionBlockOperatorBehindDocumentationAndAttributes` (LF, CRLF) | RH2004-007 (example 3) | same | fails |
| `VerifyFixAddsPublicToExtensionOperatorWhoseReceiverIsLessAccessible` | RH2004-007 (example 4) | same | fails |
| `VerifyFixAddsPublicToExtensionOperatorWhoseReceiverIsAsAccessibleAsItsClass` (`internal static class` boundary sentence, FC-003) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorsWhoseSignaturesNameLessAccessibleTypes` (skeptic rows: `private` nested parameter, `internal` parameter, `internal` conversion return type, `List<P>` type argument) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorInNamespace` | RH2004-007 (example 5) | same | fails (writes `internal`) |
| `VerifyFixAddsPublicToOperatorInFileScopedNamespace` | RH2004-007 | same | fails (writes `internal`) |
| `VerifyFixAddsPublicToOperatorAtFileLevel` | RH2004-007 | same | fails (writes `internal`) |
| `VerifyFixAddsPublicToOperatorsInRecordAndRecordStruct` | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorsInUnion` (skeptic 5) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorOfClassNestedInInterface` (skeptic 4; a method of the same class keeps `private`) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorInStaticClass` (skeptic 11) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToInstanceOperatorInExtensionBlockWithRefReceiver` (skeptic 6) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicInFrontOfReadonlyOnInstanceIncrementOperator` (skeptic 8) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorsWithoutAnyModifier` (LF, CRLF; skeptic 7: the first token is the return type or `implicit`) | RH2004-007 | same | fails |
| `VerifyFixAddsPublicToOperatorsAndPrivateToMethodsBesideThem` (LF, CRLF). Both sides of the syntax-kind condition (FC-003): an operator and a conversion operator get `public`; a method named `op_Subtraction` and an ordinary method get `private`. Covers Fix All over a mixed document (skeptic 15, FC-008) | RH2004-006, RH2004-007 | same | fails (operators only; the method lines already match) |

Existing tests that assert a changed output: `rg "(private|internal) (static )?(implicit |explicit )?\S* ?operator" tests` finds only `VerifyFixAddsPrivateToOperator` in the RH2004 file. It is replaced as listed above. It also finds `RH7110MembersMustBeOrderedByAccessibilityAnalyzerTests.cs:358,361`, which belongs to another rule (member ordering) and does not involve the RH2004 fix, so I left it. `RH2004` occurs in no other test project.

## Scenarios (bug fix)
_N/A_ (behavior change).

## Not covered, and why
- **Placement and documentation-comment ownership matrix (skeptic 9, 10; FC-004, FC-021, FC-040).** The arms reach one call site. `rg -n "AddAccessibilityModifier\(" src` shows that the RH2004 fix calls `DeclarationModifierUtilities.AddAccessibilityModifier(memberDeclaration, defaultModifier)` once, in `CreateUpdatedDeclaration`. The change only chooses the keyword argument. Placement is pinned for methods by `VerifyDocumentedMemberWithoutModifiersKeepsDocumentationAttached`, `VerifyDocumentedMemberWithExistingModifierKeepsDocumentationAttached`, `VerifyFixKeepsCommentAndDirectiveLinesInFrontOfTheDeclaration` (+CRLF), `VerifyFixKeepsCommentLineInFrontOfTheMember`, `VerifyFixKeepsDirectiveLineInFrontOfTheMember`, and `VerifyFixPutsModifier…`. For operators, the `///` comment plus attribute list (example 3), another first modifier (`static`, `readonly`), and no modifier at all are each covered once. The `unsafe`/`extern` first modifier (skeptic 9) takes the same path as `readonly`/`static`. If the implementer adds a separate placement path for operators, this proof no longer holds and the matrix comes back.
- **Partial operator (skeptic 13).** The `partial` guard in `RegisterCodeFixesCoreAsync` runs before the keyword choice, and the change does not reach it. No existing test pins it for operators. Left out as surrounding behavior. It is the lead's call if it wants a pin.
- **Not reported, unchanged (skeptic 14).** Already pinned by `VerifyExplicitInterfaceOperatorAndConversionImplementationsAreNotReported`, `VerifyExplicitInterfaceUnaryAndCheckedOperatorImplementationsAreNotReported`, and `VerifyExplicitInterfaceImplicitConversionImplementationIsNotReported`. The interface's `static abstract` operators are in the first of these.
- **Reporting spans of operators.** Pinned by `VerifyOperatorsWithoutAccessibilityModifierAreReportedOnTheirToken`. The analyzer does not change.
- **Code-fix title (answer 4A).** It does not change. `CodeFixResourcesTests` pins the resource.
- **Compile results of the outputs** (CS0056/CS0057 in example 4; CS0116/CS0562 in example 5; examples 1 to 3 compile). These are facts about the language, not outputs of the fix. The tests assert the exact text and do not check compiler diagnostics. The spec author compiled every example (`01`, `03`).
- **Failure classes that do not apply:** FC-007 is covered by the iterative and Fix All runs of `Verify`. The formatter classes (FC-010 to FC-014, FC-028) do not apply: the RH2004 fix does not call the formatter. Neither do the trivia/gap classes FC-019 and FC-020 (no gap is joined or collapsed; the inserted token's placement is the shared helper above), the unsupported-shape classes FC-038 to FC-043 (no shape declared), the naming and rename classes FC-018 and FC-036, or FC-022/023/025/026/029/045 (no literal, identifier, expression body, token re-resolution, key/value layout, or type reading is involved). FC-046 also does not apply: no new walk; the decision is a kind check per diagnostic.
- **Matrices:** *Parents of the handled node* is covered by class, struct, record, record struct, union, a class nested in an interface, a static class, an extension block (static and instance, `ref` receiver), a block-scoped namespace, a file-scoped namespace, and file level. *Both sides of a removed token*, *Trivia in a gap*, *Tokens that touch once elastic trivia is removed*, *Picking the last element*, *Converted type and declared type*, *Cost*, *Anchor token*, and *Ordering directive* do not apply: no token is removed and no position is picked, and the inserted modifier comes from the unchanged shared helper.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2004AccessModifierMustBeDeclaredAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
