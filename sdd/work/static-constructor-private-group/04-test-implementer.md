Role: test implementer
Commit: 1344996
Verdict: tests written

Two classes under `tests/Reihitsu.Analyzer.Test/Documentation/`: `RH8017NonPrivateConstructorsMustBeDocumentedAnalyzerTests` (RH8017) and `RH8018PrivateConstructorsMustBeDocumentedAnalyzerTests` (RH8018). "Fails" and "passes" are results on the unchanged code.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8017 `VerifyNoDiagnosticForStaticConstructorOfInterface` | RH8017-001, SHARED-DOC-002 | `Verify(source)` | fails: expected 0 diagnostics, actual 1 |
| RH8017 `VerifyNoDiagnosticForStaticConstructorsWithAccessModifier` | RH8017-001, SHARED-DOC-002 | `Verify(source)` | fails: expected 3 (the CS0515 errors), actual 6 |
| RH8017 `VerifyDiagnosticForInstanceConstructorOfInterface` | RH8017-001, SHARED-DOC-002; FC-003 | `Verify(source, expected)` | passes |
| RH8018 `VerifyDiagnosticForStaticConstructorOfInterface` | RH8018-001, RH8018-002, SHARED-DOC-002 | `Verify(source, expected)` | fails: expected 1, actual 0 |
| RH8018 `VerifyDiagnosticForStaticConstructorOfNestedPrivateInterface` | RH8018-001, SHARED-DOC-002; FC-027 | `Verify(source, expected)` | fails: expected 1, actual 0 |
| RH8018 `VerifyDiagnosticForStaticConstructorsWithAccessModifier` | RH8018-001, SHARED-DOC-002 | `Verify(source, expected)` | fails: expected 6 (3 of them CS0515), actual 3 |
| RH8018 `VerifyDiagnosticForStaticConstructorOfUnion` | RH8018-001, SHARED-DOC-002; FC-016 | `Verify(source, expected)` | passes |
| RH8018 `VerifyDiagnosticForStaticConstructorOfClassNestedInInterface` | RH8018-001, SHARED-DOC-002; FC-027 | `Verify(source, expected)` | passes |
| RH8018 `VerifyNoDiagnosticForInstanceConstructorOfInterface` | RH8018-001, SHARED-DOC-002; FC-003 | `Verify(source)` | passes |

The access-modifier fixtures hold `public static` in a class, `private protected static` in a class, and `public static` in an interface.

No existing test was changed. `rg` for static constructors in the test projects finds none in an interface or with an access modifier outside the new tests, so no existing expected value flips.

## Not covered, and why

Rows refer to `02-skeptic.md`.

- Row 2 (class, struct, record, record struct): pinned by RH8018 `VerifyDiagnosticForStaticConstructorsOfClassStructRecordAndRecordStruct` and RH8017 `VerifyNoDiagnosticForPrivateAndStaticConstructors`.
- Row 9 (static method without an access modifier in an interface; the RH8020 half of the SHARED-DOC-002 example): the group is pinned by RH8020 `VerifyDiagnosticForInterfaceMethodsWithoutAccessModifier`, whose `static abstract TSelf Create()` has `static`, no access modifier, and an interface as parent.
- Nested interface, union, and nested class for RH8017: `DocumentationAnalysisUtilities.MatchesAccessibilityGroup` returns `IsPurePrivateDeclaration(declaration) == false` for the non-private group and `IsPurePrivateDeclaration(declaration)` for the private one, so the RH8018 test decides both.
- Row 6 (other forms in an interface): the group is read from the declaration's modifiers and parent, which are the same as in row 1.
- Rows 7 and 8 (only `<remarks>`; documented): the documentation check does not depend on the group and is pinned by RH8018 `VerifyDiagnosticForConstructorWithoutModifierWithoutSummary` and `VerifyNoDiagnosticForDocumentedPrivateConstructor`.
- Rows 12 and 14 to 17: do not compile and follow from the `static` modifier, which the access-modifier tests cover; the skeptic asks for no test.
- FC-002 is covered by the instance constructor and row 9. FC-015: no second owner of the group decision is tested; the ordering rules keep their own (SHARED-ORDACC-003), with existing tests for RH7103 and RH7110. FC-024 (`partial`): each part goes through the same group decision. FC-031 concerns comments and is not testable.
- Code-fix, formatter, trivia, unsupported-shape, and cost classes: no code fix, layout, walk, or formatter phase is involved. Line endings: no layout is involved, and the skeptic observed the same result under LF and CRLF.
- Rule pages: no test; `RuleDocumentation` tests read them, run by the spec author.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8017NonPrivate|FullyQualifiedName~RH8018Private|FullyQualifiedName~RH8020NonPrivate|FullyQualifiedName~PartialMember"` — 375 passed, 5 failed (the five above)
- `scripts/test.sh --project architecture` — 367 passed, 0 failed

## Follow-up candidates

_None._
