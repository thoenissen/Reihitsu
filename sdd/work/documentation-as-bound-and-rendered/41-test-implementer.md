Role: test implementer
Commit: 7c7b8ee
Verdict: tests written

Repair round 2, finding #4 of `40-auditor.md`, both parts. No production code changed. The prompt said that the outputs are right today and the new tests are green on this head; that is what the runs show, and each test was made to fail in a clone (*Mutations*).

## Tests
All in `MarkedPartDocumentationTests`, all through `VerifyRule` (exact diagnostics, LF and CRLF).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyExtensionMergedWithSummaryWithoutTextInMarkedPartIsNotReported`: the last example of entry 7 of the change doc, with a `char` block whose marked partner has no summary, which is reported | SHARED-DIAG-001, SHARED-DOC-013, RH8031-001 | `VerifyRule` | pass |
| `VerifyNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart`: nested types with `[Serializable]` and their members, in a marked and in a hand-written part; 7 rules | SHARED-DIAG-001 | `VerifyRule` | pass |
| `VerifyPartOfNestedTypeWithOtherAttributeIsReportedOnlyInHandWrittenPart`: a nested partial type, and a partial type two levels deep, with another attribute on the type, the type around it, or both; 7 rules | SHARED-DIAG-001, SHARED-DOC-026 | `VerifyRule` | pass |
| `VerifyMarkNextToOtherAttributeCountsOnlyForItsPart` (sibling): another attribute in front of or behind the mark, in one list or in two, and one on the hand-written part; 10 rules | SHARED-DIAG-001 | `VerifyRule` | pass |
| `VerifyMarkIsRecognizedByItsTypeAndNotByItsName` (sibling): the mark through a `using` alias, and another attribute type named `GeneratedCodeAttribute`; 10 rules | SHARED-DIAG-001 | `VerifyRule` | pass |
| `VerifyPartAtPlaceOfMarkedPartInOtherFileIsReported` (sibling): a hand-written part with another attribute at the same span as the marked part of another file, both file orders; 2 rules | SHARED-DIAG-001 | `VerifyRule` | pass |

The 7 rules are RH8030, RH8101, RH8104, RH8106, RH8108, RH8111, and RH8306; the 10 add RH8031, RH8032, and RH8033. The members of the shared input include a method with an attribute of its own.

## Mutations
Each was made alone in a temporary clone (removed). The run held `MarkedPartDocumentationTests`, `PartialTypeDocumentationTests`, `PartialMemberDocumentationTests`, `GeneratedCodeTests`, and the RH8031 tests: 437 passed without a mutation. **No test that existed before failed under any of them.** The numbers 1 to 6 name the tests above in their order.

| Mutation | Failing rows | By test |
|---|---|---|
| (a) `GetIncludesOfSummaryWithoutText` returns nothing in a marked part | 1 | 1 |
| `ExtensionDocumentation` ignores a written summary in a marked part | 1 | 1 |
| (b) `IsInMarkedPart` asks only whether the innermost attributed type holds the mark | 18 | 2: 7, 3: 7, 6: 4 |
| Any attribute marks the part | 38 | 2: 7, 3: 7, 4: 10, 5: 10, 6: 4 |
| The mark on any part marks every part | 21 | 3: 7, 4: 10, 6: 4 |
| The mark is also recognized by the written name | 10 | 5 |
| The mark is not recognized through the alias | 10 | 5 |
| Only the first attribute of a part with several is looked at | 10 | 4 |
| The place of the part is compared without the file | 4 | 6 |
| The place of the attribute is compared without the file | 4 | 6 |
| The innermost member with attributes decides, not the innermost type | 18 | 2: 4, 3: 4, 4: 4, 5: 4, 6: 2 |

In the row of (b), test 6 fails because the mutation compares the span of the mark without its file.

## Not covered, and why
- An attribute on the extension declaration itself: the compiler rejects it (CS7014, run in the clone).
- An extension declaration in a nested type with another attribute: an extension block stands only in a top-level static class. Its own class with another attribute is in tests 4 and 5.
- Structs, interfaces, and records with another attribute: `IsInMarkedPart` reads every kind through one `OfType<TypeDeclarationSyntax>()`, and `GetMarkedParts` through the symbol, without a branch on the kind.
- Test 6 for the other eight rules: every rule asks the one method `PartialTypeDocumentation.IsInMarkedPart` (`rg IsInMarkedPart src`), and both comparisons with the file stand behind it. The two rules cover its two kinds of callers, `DocumentationText` and the rule itself.
- No existing expected value changes.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~MarkedPartDocumentationTests"`: 210 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `dotnet build tests/Reihitsu.Analyzer.Test/Reihitsu.Analyzer.Test.csproj -c Release --no-incremental`: 0 warnings, 0 errors.
- `scripts/format.sh` on the changed file, then with `--check`: nothing to format.

## Follow-up candidates
_None._
