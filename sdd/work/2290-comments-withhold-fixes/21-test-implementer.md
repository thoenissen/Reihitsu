Role: test implementer
Commit: 2951166
Verdict: tests written

Repair round 1, decisions 18 to 21, with decision 22 and RH5104-007 as of ade4b4f. This adds to `06`, `14`, and `18-test-implementer.md`. The prompt carried no suspected cause and no hoped-for verdict. No production code and no spec was edited. "Expected now" is the result on the unchanged production code.

## Tests

### Decisions 18 and 19: `RH5104CommentsMustBeOnTheirOwnLineSharedTargetLineTests` (new class)

32 tests, each under LF and CRLF; 22 fail. The failing tests named `NoFix…` fail because a fix is offered; the failing tests named `AComment…` fail because no fix is offered.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| NoFixIsOfferedBehindADeclaratorOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindADeclaratorOnTheLineOfAnotherMemberWithDocumentation | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAParameterOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAParameterOnTheLineOfAnotherMemberWithDocumentationAndAttributes | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAParameterWithAnAttributeListOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAStatementOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindALocalFunctionWithAnAttributeListOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAnAccessorOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindASwitchArmOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAnInitializerElementOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAnAttributeListOfAMemberOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAStatementOnTheLineOfTheHeaderOfItsType | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAStatementOnTheLineOfTheClosingBraceOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAnEnumMemberOnTheLineOfAnotherEnumMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| NoFixIsOfferedBehindABaseListOfATypeOnTheLineOfAnotherType | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| NoFixIsOfferedBehindABaseListOfATypeOnTheLineOfATopLevelStatement | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| NoFixIsOfferedBehindTheTypeOfAParameterWithAnAttributeListOnTheLineOfAnotherMember | RH5104-007 | `VerifyNoCodeFixIsOffered` | fails |
| NoFixIsOfferedBehindAWrappedFieldBehindTheOpeningBraceOfItsType | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| ACommentBehindAUsingDirectiveBehindAnotherUsingDirectiveGoesAboveTheLineOfBoth | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | passes |
| ACommentGoesAboveTheLineThatStartsWithTheMemberThatHoldsIt | RH5104-007, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | passes |
| ACommentBehindATopLevelStatementThatStartsBehindAnotherStatementGoesAboveTheLineOfBoth | RH5104-007, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| ACommentBehindAWrappedFieldGoesAboveTheDocumentationOnItsFirstLine | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAFieldBelowItsAttributeListGoesAboveTheDocumentationOnTheLineOfTheList | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAWrappedMethodGoesAboveTheDocumentationOnItsFirstLine | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAParameterGoesAboveTheDocumentationOnTheFirstLineOfTheMethod | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAStatementGoesAboveTheDocumentationOnTheFirstLineOfTheMethod | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindABaseListGoesAboveTheDocumentationOnTheFirstLineOfTheType | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAnEnumMemberGoesAboveTheDocumentationOnItsFirstLine | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | fails |
| ACommentBehindAWrappedFieldGoesAboveTheDocumentationThatEndsOnItsFirstLine | RH5104-007, RH5104-010 | `VerifyCodeFixWithEndOfLine` | passes |
| NoFixIsOfferedPastADocumentationCommentOnTheLineOfTheComment | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| NoFixIsOfferedPastAnOrdinaryCommentBehindTheDocumentationOfAWrappedField | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |
| NoFixIsOfferedBehindAFieldOnTheLineOfAnotherMemberWithItsDocumentation | RH5104-007 | `VerifyNoCodeFixIsOffered` | passes |

The class also has a Fix All scenario with two comments in the shape of decision 18's other side; it passes.

### Decision 20

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentOnChangedLineCheckCostTests.ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange` (LF and CRLF) | SHARED-FIX-017 (FC-046) | `LinearCostVerifier` | fails: 200 and 1600 RH5518 diagnostics give a ratio of 24, the bound is 16 |

It also asserts the exact text of the Fix All result. With the joint fix applied first in a throwaway copy, the test passes, in 5 s for both line endings; until then it takes about 55 s. The other three tests of the class pass; only their set-up moved into helper methods. `Base/FixedDiagnosticProvider.cs` is new and gives a Fix All its diagnostics.

### Decision 21: one no-fix test per guard

All of these pass now. Each comment is one SHARED-FIX-017 does not count: on a line without code, or, where marked *string*, inside an interpolated string that spans lines. The helper is `VerifyNoCodeFixIsOffered`.

| Test | Requirement / failure class | Guard removed in the copy |
|---|---|---|
| RH3002 `CommentOnItsOwnLineInsideTheParenthesesWithholdsTheCodeFix` | RH3002-009 | `IsFixable` |
| RH3101 `CommentOnItsOwnLineInFrontOfTheDotIsReportedWithoutACodeFix` | RH3101-006 | the check of the gap between `base` and the name |
| RH3105 `CommentOnItsOwnLineInFrontOfTheDotIsReportedWithoutACodeFix` | RH3105-006 | the check of the gap between `this` and the name |
| RH3104 `CommentOnItsOwnLineInsideTheArgumentListIsReportedWithoutACodeFix` | RH3104-006 | the check inside the creation |
| RH3106 `CommentOnItsOwnLineInsideTheParameterListIsReportedWithoutACodeFix` | SHARED-PARENS-003 | the check in `EmptyParenthesesCodeFixProviderBase` |
| RH3107 `CommentOnItsOwnLineInsideTheArgumentListIsReportedWithoutACodeFix` | SHARED-PARENS-003 | the same |
| RH5518 `VerifyDiagnosticWithoutCodeFixWhenACommentStandsOnItsOwnLineBetweenTheAttributes` | SHARED-ATTR-019 | the check in `TargetAttributeListShapeCodeFixProviderBase`, split |
| RH5011 `VerifyCommentBetweenBreakAndSameLineStatementInsideAnInterpolatedStringIsReportedWithoutFix` (*string*) | RH5011-006 | only whitespace between the two statements |
| RH5030 `VerifyNoFixIsOfferedWhenCommentHoldsEveryLineBreakInsideAnInterpolatedString` (*string*, LF and CRLF) | RH5030-003 | `AreSeparatedByEndOfLine` |
| RH5403 `NoFixIsOfferedForAnIfBehindALabelBehindACommentInsideAnInterpolatedString` (*string*) | RH5403-003 | `HasCommentInFrontOfLabelAnchor` |
| RH3208 `FixIsWithheldForACommentInFrontOfTheLabelInsideAnInterpolatedString` (*string*) | RH3208-003 | `HasCommentInFrontOfLabelAnchor` |

Isolation: one build of a throwaway clone outside the repository, now deleted, had all these guards removed and SHARED-FIX-017 left on. Every test in the table failed there because a fix was offered. In that clone each check was removed as a whole, its directive part included (RH5011: any gap without a line break was let through).

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **Fix All of a joint provider with one diagnostic withheld and the others corrected:** `FixAllLeavesTheParenthesesWithACommentOnTheirLine` (RH3002), `FixAllLeavesTheListsWithACommentOnTheirLine` (RH5514), and `FixAllLeavesTheFieldWithACommentOnItsLine` (RH7101) already pin it. The first two were run on the current code and in the clone with the joint fix applied first, and pass in both.
- **Holding rows that a test already pins:** a field, a member with an attribute list, and a member with documentation behind another member (`NoFixIsOfferedWhereTheMemberStartsBehindAnotherMember`); a statement and a local function behind a statement in a method (`ACommentBehindAStatementThatStartsBehindAnotherStatementGoesAboveTheLineOfBoth`); `int _s; int _t; // t` below documentation (`ACommentBehindASecondMemberOnTheFirstLineOfADocumentedMemberGoesAboveTheDocumentation`).
- **The cost for the other joint providers:** the check is in the shared `ReihitsuCodeFixProviderBase.CreateFixAllProvider`, so RH5518 stands for all of them.
- **The other attribute-list shape rules:** they share the one check in their base class.
- **RH5113:** the auditor found no input that isolates its guard, and decision 21 covers only the guards the auditor names in its table.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5104CommentsMustBeOnTheirOwnLine"
scripts/test.sh --project analyzer --filter "ClassName~RH3002Statement|ClassName~RH3101|ClassName~RH3104|ClassName~RH3105|ClassName~RH3106|ClassName~RH3107|ClassName~RH5518|ClassName~RH5011|ClassName~RH5030|ClassName~RH5403|ClassName~RH3208"
scripts/test.sh --project cost --filter "ClassName~CommentOnChangedLineCheckCostTests"
scripts/test.sh --project architecture
```

Results: the second command passes, 1484 of 1484; the architecture tests pass, 368 of 368. Of the first command, only the new class was run; the other RH5104 classes are unchanged.

## Output questions

_None._

## Follow-up candidates

- `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests` and `RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests` each hold a private `FixedDiagnosticProvider`. They could use the new shared one. This is test code only, with no effect on user code.
