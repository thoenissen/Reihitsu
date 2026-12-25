Role: test implementer
Commit: ba3915050aa48086910936f1756e90dd4c4f24d4
Verdict: reproduced

## Tests
New class `RH3201DirectiveBehindCommentTests` (`tests/Reihitsu.Analyzer.Test/Clarity/`), 68 cases: 53 red, 15 green today. Every test runs under LF and CRLF, except `FixIsWithheldWithTheUnicodeLineSeparatorAsLineBreak` (U+2028) and the inherited base tests. "No fix" is `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` (documentation modes `Parse` and `Diagnose`).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| EmptyCommentAboveADirectiveBelowATripleSlashCommentIsReportedWithoutACodeFix (2) | RH3201-010, SHARED-FIX-003; the reproduction | No fix | red |
| EmptyCommentsThatKeepADirectiveValidAreReportedWithoutACodeFix | RH3201-010, SHARED-FIX-003; spec block 1 | No fix | red |
| FixIsWithheldForAnEmptyCommentWhoseLineKeepsTheDirectiveBelowValid (11) | RH3201-010, SHARED-FIX-003; W1 | No fix | red |
| FixIsWithheldInEveryPlaceAndAboveEveryDirective (7) | RH3201-010, SHARED-FIX-003; W1 places | No fix | red |
| FixIsWithheldForAnEmptyCommentBetweenCodeAndADirective (10) | RH3201-010, SHARED-FIX-003; W2 | No fix | red |
| FixIsWithheldBetweenCodeAndTheEndOfARegionAtTheEndOfTheFile | RH3201-010, SHARED-FIX-003 | No fix | red |
| FixIsWithheldBetweenCodeAndAConditionalGroupWithDisabledText | RH3201-010, SHARED-FIX-003 | No fix | green (withheld already) |
| FixIsWithheldWithTheUnicodeLineSeparatorAsLineBreak | RH3201-010, SHARED-FIX-003 | VerifyNoCodeFixIsOffered | red |
| EmptyCommentThatNoDirectiveNeedsIsReportedAndFixed (2) | RH3201-010, SHARED-FIX-002; spec blocks 2 and 3 | VerifyFixAllInOneIterationWithEndOfLine | green |
| FixIsOfferedWhereTheDirectiveStaysValid (10) | RH3201-010 | VerifyCodeFixWithEndOfLine | green |
| LastOfTwoEmptyCommentsThatKeepADirectiveValidStays (2) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003; spec blocks 4 and 5 | own, on Verify | red |
| LastOfSeveralEmptyCommentsStays (5) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003 | own, on Verify | red |
| CommentBetweenTwoRemovedCommentsStays (2) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003 | Verify with a batch result of its own | red |
| FirstOfTwoEmptyCommentsStaysWhenTheSecondIsFixedFirst (2) | RH3201-010, SHARED-FIX-003 | TryApplyCodeFixAtAsync | red |
| OnlyTheCommentOnTheLineOfTheDirectiveIsFixed (2) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003 | own, on Verify | red |
| CommentThatIsReportedOnlyAfterAnEarlierFixIsWithheld (2) | RH3201-010, SHARED-FIX-003 | VerifyEachFixAllApplicationWithEndOfLine | red |
| DetachingCommentAndCommentAboveTheDirectiveAreBothWithheld | RH3201-009, RH3201-010, SHARED-FIX-003 | No fix | red |
| FixIsOfferedOnceTheDirectiveNoLongerNeedsTheComment (2) | RH3201-010, SHARED-FIX-002 | VerifyEachFixAllApplicationWithEndOfLine | red |
| DirectiveThatIsAnErrorAlreadyDoesNotDecideAboutTheFix (2) | RH3201-010 | own, on GetCodeFixActionsAsync | red |
| FixAllCorrectsEveryDiagnostic, CodeFixProvidesFixAllProvider (inherited) | SHARED-FIX-001, SHARED-FIX-002 | BatchCodeFixTestsBase | green |

New class `RH3201CommentsMustContainTextCodeFixCostTests` (cost category, added to the list in `CostTestCategoryTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| WithholdingTheFixGrowsLinearlyWithTheCommentsAboveDirectives | RH3201-010; FC-046 | LinearCostVerifier | red (one action, expected none) |
| WithholdingTheFixGrowsLinearlyWithTheDepthOfAnExpression | RH3201-010; FC-046 | LinearCostVerifier | red (one action, expected none) |
| OfferingTheFixGrowsLinearlyWithTheCommentsAboveDirectives | RH3201-010; FC-046 | LinearCostVerifier | green |

Each measures one registration. With the expected count temporarily set to today's one action, all three passed on the unchanged code: ratios 4.3 to 10.9, bound 20.

Reasons for red: "No code fix may be offered" (40), one offered too many (6), a Fix All or single-fix result without the remaining comment (7); in the cost class, the action count.

## Scenarios (bug fix)
| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Issue input with `//` | LF, CRLF | code fix | reproduced | one fix offered; none expected |
| Issue input with `/* */` | LF, CRLF | code fix | reproduced | one fix offered; none expected |

A test stops at its first failing line ending, so CRLF is shown on its own only by the tests with a line-ending row; 02-skeptic.md ran every input under both.

## Not covered, and why
- Two rows of 02-skeptic.md do not hold as listed, by RH3201-002 and RH3201-001:
  - `B`, `//`, `/* */`, `//` on three lines (F): the middle comment is not reported while it stands between two comment lines. The outer two are, and Fix All leaves the middle one. `CommentBetweenTwoRemovedCommentsStays` states this.
  - `B`, `/** */ //` on one line: in front of a field, `/** */` documents the field and is not reported. The test uses a statement.
- `/* b */ /// c`, `/* */ /// d`, `//`, `P` (F): the fix for `/* */` is withheld too, by RH3201-009.
- Documentation mode `None`: no known host passes it to a code fix (`sdd/policy.md`, *Supported inputs*).
- Cost of Fix All: it registers each fix again on the changed code, so its cost is the number of diagnostics times that of one registration, today as well; a linear bound would not hold and an absolute one is not allowed. The bound on one registration limits the guard's part.
- A plain `//` between an ordinary comment and a directive, still fixed: pinned by `RH3201EmptyLineBetweenCommentsTests` (rows "Pragma below", "Conditional group with disabled text below").
- Existing tests that assert a changed output: none found by a search of the four RH3201 classes for directives; none changed.
- FC-010 to FC-014 (formatter), FC-018 and FC-036 (renames), FC-038 to FC-043 (unsupported shapes): the change reaches none of them.

## Commands
All with the timing-log prefix of `squad/README.md`.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201DirectiveBehindCommentTests"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH3201CommentsMustContainTextCodeFixCostTests"`
- `scripts/test.sh --project architecture` (368 passed; the coverage failure of 03-spec-author.md is gone)

## Follow-up candidates
_None._
