Role: test implementer
Commit: 00db214
Verdict: tests written

Repair round 1, row 19 of *Decisions taken* and the two additions from `28-spec-author.md`: RH8031 on the keyword, and the examples of entry 7. No production code changed. The lead's prompts gave the specified output and the reading of the code in `28-spec-author.md`; the expected values here come from SHARED-DIAG-001 and SHARED-DOC-026.

## Tests
In `PartialTypeDocumentationTests`, on `VerifyRule` with LF and CRLF. 53 new rows: 51 red, 2 green. Every surplus report stands in a marked part. No existing test asserts such a report: with the check added in a temporary clone, all tests under `Documentation` and `GeneratedCodeTests` pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyMembersInsidePartWithGeneratedCodeAttributeAreNotReported`, 8 rows: RH8101 and RH8108 with a summary only, with `<PARAM>` or `<TYPEPARAM>`, and with those included; RH8306 with `Gets value` and `Ge<!-- c -->ts value`. The same members, nested types, and a nested type in two parts stand in the marked part of one type and in the hand-written part of another | SHARED-DIAG-001, RH8101-001, RH8108-001, RH8306-001 | `VerifyRule` | red: twice the expected number (24 for 12, 16 for 8, 8 for 4) |
| `VerifyParametersOnPartWithGeneratedCodeAttributeAreNotReported`, 4 rows: the part itself, first and second, next to a part without a comment and next to a malformed one, and a hand-written part with the primary constructor next to a marked one | SHARED-DIAG-001, SHARED-DOC-026, RH8101-001 | the same | RH8101, 2 rows, red: 8 for 2. RH8108, 2 rows, green |
| `VerifyPartOfNestedTypeIsReportedOnlyInHandWrittenPart`, the 8 rows: a part of a nested type in a marked outer part, and a marked nested part in a hand-written outer part, with their members | SHARED-DIAG-001, SHARED-DOC-026, RH8101-001, RH8108-001, RH8306-001 | the same | red: 6 for 2, 6 for 4, 4 for 2 |
| `VerifyPartOfPartialMemberIsReportedOnlyInHandWrittenPart`, the 8 rows: a partial method, property, and indexer whose defining or implementing part stands in the marked part | SHARED-DIAG-001, RH8101-001, RH8108-001, RH8306-001 | the same | red: twice the expected number |
| `VerifyExtensionInsidePartWithGeneratedCodeAttributeIsNotReported`, the 8 rows on the members, and 3 each for RH8032 and RH8033 on the declaration, in the marked part, the hand-written part, and both (merged) | SHARED-DIAG-001, RH8032-001, RH8033-001, RH8101-001, RH8108-001, RH8306-001 | the same | red: 4 for 2 |
| `VerifyExtensionWithoutSummaryInsidePartWithGeneratedCodeAttributeIsNotReported`, RH8031 on the keyword, 4 rows: no documentation, `<remarks>` only, malformed, and an `<Include>` that brings in a summary without text; the same three positions | SHARED-DIAG-001, RH8031-001, RH8031-003 | the same | red: 4 for 2 |
| `VerifyParametersAndExtensionsInPartsWithGeneratedCodeAttributeAreNotReported`, 6 rules: the second example of entry 7, unchanged. It holds the three members of the program of `26-spec-checker.md` | SHARED-DIAG-001 | the same | red |
| `VerifyDeclarationsWithoutTextInPartsWithGeneratedCodeAttributeAreNotReported`, one row added for RH8032: the first example of entry 7 | SHARED-DIAG-001, SHARED-DOC-026 | the same | red: 2 for 0 |

The red tests stop under LF. In the temporary clone, where one call of `IsInMarkedPart` was added to each of the six analyzers, all 53 rows pass under LF and CRLF, so the sources compile. That patch served only to check that the tests can pass.

## The examples of entry 7
Both compile. **No output differs from what entry 7 says.** *Before* was run on `main` (efa8bef) in a temporary clone with its own timing log, now deleted; each location was compared with the table.

| Diagnostic | `main`, observed |
|---|---|
| RH8032, first example | on `value` of both extension blocks |
| RH8101, second example | on `size` of `Service` and `value` of `Missing`; not on `Casing` |
| RH8108 | on `T` of `Missing`; not on `Generic` |
| RH8306 | on the summary of `Size`; not on `Joined` |
| RH8033 and RH8032 | on `T` and `values` of the block of `List<T>`; not on the block of `T[]` |
| RH8031 | on `extension` of the block of `long`; not on that of `string` |

*After* (nothing reported) holds in the clone with the check added; on this head these rows are red. This head still reports RH8031 on the keyword, as `28-spec-author.md` read in the code.

## Open question: RH8108 on a nested partial type whose first part lies in a marked outer part

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>Text</summary>
    public partial class Nested<T> { }
}

public partial class Outer
{
    /// <summary>Text</summary>
    public partial class Nested<T> { }
}
```

| State | RH8108 on `T` |
|---|---|
| `main` | on the first `Nested<T>`, inside the marked part |
| with `IsInMarkedPart` only added to RH8108 | not reported at all |
| the alternative | on the second, hand-written `Nested<T>` |

`PartialTypeDocumentation` counts a part as generated only when the attribute stands on the part itself, so it chooses the first `Nested<T>`, and the check then drops the report. The hand-written part lacks the description, and nobody is told.

The specs do not decide it. SHARED-DIAG-001 forbids the report at the first part. SHARED-DOC-026 asks for a report on the first hand-written part, but names as generated only a part "marked with `[GeneratedCode]` itself", which this one is not. Read literally, the two give no report. If a part inside a marked one counts as generated, the report belongs on the second part. That is also what row 19 suggests ("the same code in a hand-written part still reported").

Recommendation: the alternative, by letting `PartialTypeDocumentation` treat a part inside a marked part as generated and stating it in SHARED-DOC-026. This also changes where RH8001 to RH8010 report such a nested type, and whether a malformed part there affects RH8101. No test pins either output. With the hand-written part first, the output is decided and tested.

## Not covered, and why
- A type parameter on the marked part itself: RH8108 already leaves it out through SHARED-DOC-026. Its two rows are green and stand for the position in front and next to a malformed part; `VerifySpecificationExamplePartWithGeneratedCodeAttributeDoesNotCount` pins the described case.
- A union, struct, or interface part for each rule: the check looks at `TypeDeclarationSyntax`, the shared base of all of them (`PartialTypeDocumentation.IsInMarkedPart`), and the kinds are pinned by `VerifySummaryWithoutTextOnPartWithGeneratedCodeAttributeOfEveryKindIsNotReported`.
- `<x:param>` and `<param xmlns="…">`: the same name comparison as `<PARAM>`, before the check is reached.
- An extension declaration in a hand-written part that only a merged one in a marked part documents: SHARED-DOC-013 shares the documentation, and row 19 does not change it.
- Code-fix, formatter, and idempotency classes: the rules have no code fix, and no formatter phase is touched.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~PartialTypeDocumentationTests"
scripts/test.sh --configuration Debug --project architecture
```

115 passed, 51 failed; architecture tests 368 passed, 0 failed.

## Follow-up candidates
_None._
