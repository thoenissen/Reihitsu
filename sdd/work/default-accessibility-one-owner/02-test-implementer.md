Role: test implementer
Commit: 5192708
Verdict: tests written

No bug to reproduce (refactor without output change, `00-lead.md` decision 1). The prompt carried no intended fix or hoped-for verdict. The matrix pins today's behavior for every cell `01-skeptic.md` lists as "none found"; every other cell is pinned by the existing test the skeptic names (checked by `rg`, coverage-first). All new tests are characterizations of current behavior and pass on the unchanged tree.

## Tests

All in `tests/Reihitsu.Analyzer.Test/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Documentation/RH8001NonPrivateClassesMustBeDocumentedAnalyzerTests.VerifyDiagnosticForClassWithoutModifierAtFileLevel` | RH8001-001, SHARED-DOC-002 (FC-015, FC-016: parent `CompilationUnitSyntax`) | `Verify(source, expected)` | pass |
| `Documentation/RH8001NonPrivateClassesMustBeDocumentedAnalyzerTests.VerifyDiagnosticForClassWithoutModifierInBlockNamespace` | RH8001-001, SHARED-DOC-002 (parent `NamespaceDeclarationSyntax`) | `Verify(source, expected)` | pass |
| `Documentation/RH8021PrivateMethodsMustBeDocumentedAnalyzerTests.VerifyDiagnosticForImplicitlyPrivateMethodOfClassNestedInInterface` | RH8021-001, SHARED-DOC-002 (nesting axis; interface member next to it not reported) | `Verify(source, expected)` | pass |
| `Design/RH2004AccessModifierMustBeDeclaredAnalyzerTests.VerifyFixAddsInternalToTypesInFileScopedNamespace` | RH2004-006 (parent `FileScopedNamespaceDeclarationSyntax`: class, struct, interface, enum, record, record struct, delegate get `internal`; a member of the class gets `private`) | `Verify(source, fixedSource, expected)` | pass |
| `Documentation/RH8201InheritdocShouldBeUsedInterfaceImplementationTests.VerifyDiagnosticForExplicitPropertyImplementationWhenInterfaceListIsConditional` | RH8201-003 (FC-024, explicit-specifier kind: property) | `Verify(source, fixedSource, expected)` | pass |
| `…RH8201InheritdocShouldBeUsedInterfaceImplementationTests.VerifyDiagnosticForExplicitIndexerImplementationWhenInterfaceListIsConditional` | RH8201-003 (indexer) | same | pass |
| `…RH8201InheritdocShouldBeUsedInterfaceImplementationTests.VerifyDiagnosticForExplicitEventImplementationWhenInterfaceListIsConditional` | RH8201-003 (event with accessors) | same | pass |
| `…RH8201InheritdocShouldBeUsedInterfaceImplementationTests.VerifyDiagnosticForExplicitOperatorImplementationWhenInterfaceListIsConditional` | RH8201-003 (operator) | same | pass |
| `…RH8201InheritdocShouldBeUsedInterfaceImplementationTests.VerifyDiagnosticForExplicitConversionOperatorImplementationWhenInterfaceListIsConditional` | RH8201-003 (conversion operator) | same | pass |
| `Naming/RH4106PrivateFieldCasingAnalyzerTests.FieldWithoutAccessibilityModifierBelongsToThePrivateGroupInRecordStruct` | SHARED-CASING-004, RH4106-001 | `Verify(source)` (markup) | pass |
| `Naming/RH4106PrivateFieldCasingAnalyzerTests.FieldsWithoutAccessibilityModifierBelongToThePrivateGroupInTypesNestedInInterfaces` | SHARED-CASING-004, RH4106-001 (class and struct nested in an interface, class two levels deep; interface static field not reported) | `Verify(source)` | pass |
| `Naming/RH4111PrivatePropertyCasingAnalyzerTests.PropertyWithoutAccessibilityModifierBelongsToThePrivateGroupInRecordStruct` | SHARED-CASING-004, RH4111-001 | `Verify(source)` | pass |
| `Naming/RH4111PrivatePropertyCasingAnalyzerTests.PropertiesWithoutAccessibilityModifierBelongToThePrivateGroupInClassesNestedInInterfaces` | SHARED-CASING-004, RH4111-001 (nested one and two levels; interface property not reported) | `Verify(source)` | pass |
| `Naming/RH4111PrivatePropertyCasingAnalyzerTests.PropertyWithoutAccessibilityModifierInUnionIsReportedAsPrivate` | untagged characterization (SHARED-CASING-004 does not name unions); FC-016 | `Verify(source)` | pass |
| `Naming/RH4111PrivatePropertyCasingAnalyzerTests.PropertyWithoutAccessibilityModifierInExtensionBlockIsReportedAsPrivate` | untagged characterization (SHARED-CASING-004 does not name extension blocks); FC-016 | `Verify(source)` | pass |

Tagging note: the record-struct and nested-in-interface naming tests carry SHARED-CASING-004 because its "class, struct, or record" names those containers (a record struct is a struct/record; the nested container is a class or struct, and the requirement says the containing type does not change the group). Union and extension block are not named there, so those two tests carry no tag.

## Scenarios (bug fix)

Not applicable: no reported bug.

## Not covered, and why

- Every cell of `01-skeptic.md` tables A and B other than the "none found" ones: pinned by the existing test the skeptic names there (documentation static constructor and nested partial type, RH2004 operators/conversions, RH2004 analyzer explicit arms, naming explicit property, `protected internal`/`private protected` mapping, ordering SHARED-ORDACC-002..006). The run must keep them unchanged, so no new test.
- LF/CRLF variants: no layout decision is reached; the two shared decisions are syntax-kind checks. The RH2004 fix's modifier insertion under CRLF is already pinned by its existing operator tests with `DataRow` LF/CRLF.
- Fix All: not involved (skeptic *Surfaces*); the batch bases' own Fix All scenarios still pass.
- Formatter, trivia/directive-in-gap cells, idempotency: formatter not involved; no token gap is touched.
- FC-031 (stale XML summaries): a review concern of the implementer's diff, not testable.
- `HasSyntaxLevelInheritance`, RH4102, RH4103: left as written by decision (skeptic internal choices 3 and 4); their existing tests stay.
- RH8201 explicit-member fix in documentation mode `None` or with enum members: no consumer reaches the explicit check there.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8001NonPrivateClassesMustBeDocumentedAnalyzerTests|FullyQualifiedName~RH8021PrivateMethodsMustBeDocumentedAnalyzerTests|FullyQualifiedName~RH2004AccessModifierMustBeDeclaredAnalyzerTests|FullyQualifiedName~RH8201InheritdocShouldBeUsedInterfaceImplementationTests|FullyQualifiedName~RH4106PrivateFieldCasingAnalyzerTests|FullyQualifiedName~RH4111PrivatePropertyCasingAnalyzerTests"
```

Result on the unchanged tree: 296 passed, 0 failed (the 15 new tests included).

## Follow-up candidates

- SHARED-CASING-004 does not name union or extension block for the private default (already in `00-lead.md` from the skeptic); the two untagged RH4111 tests would take a tag once it does.
