Role: test implementer
Commit: 276c16a
Verdict: tests written

No intended fix, cause, or hoped-for verdict was in the prompt. Files are under `tests/Reihitsu.Analyzer.Test/Formatting/` unless a path says otherwise. On the unchanged code 207 of the 373 tests of the two rules fail, each because the diagnostic is missing, a fix is offered that has to be withheld, or Fix All corrects a list it has to leave.

**Not proven by the red run alone.** Expected values come from the specs. To find errors in the fixtures, all tests also ran on a throwaway copy under `/tmp` with a rough implementation: 373 of 373 and the 6 cost tests pass there, so no two tests contradict each other and no fix utility or formatter change is needed for them. No expected value was taken from it.

## Tests

`WholeListTests` and `CommentInFrontTests` are new classes, one of each per rule (`RH5305…WholeListTests`, `RH5306…WholeListTests`, and so on), with the same tests for both rules unless noted. "Red" and "green" are the results on the unchanged code. LF and CRLF run in every test but `FixAllCorrectsEveryDiagnostic`, `NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff`, and the offered half of `EveryKindOfCommentInFrontOfTheBracketIsJudgedAlike`. In the tables, `-001` means the rule's own requirement.

| Test (`WholeListTests`) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EveryElementInOneWrongColumn…` | -002, -003, -004 | `VerifyCodeFixWithEndOfLine` | red |
| `OnlyTheMiddleElementOneColumnRight…`, `…OneColumnLeft…`, `OnlyTheLastElementOutOfColumn…` | -002, -004 | same | red |
| `ElementBehindTheLastLineOfAnother…`, `…OfARawString…` | -002, -004 | same | red |
| `ElementBehindTheLastLineOfAVerbatimString…` | -002, -004, SHARED-FIX-003 | same | red |
| `ClosingBracketBehindAnElementInItsColumn…` (RH5306: `…AnInnerPattern…`) | -001, -004 | same | red |
| `WithElementOutOfColumn…`, `SpreadElementOutOfColumn…` (RH5305), `SlicePatternOutOfColumn…` (RH5306) | -002, -004 | same | red |
| `CommaInFrontOfTheNextElement…`, `CommaAloneOnItsLine…`, `TrailingCommaAloneOnItsLine…` | -002, -004 | same | red |
| `ClosingBracketBehindATrailingComma…` | -001, -002, -004 | same | green |
| `CommentThatStartsTheLineOfAnElementOutOfColumn…`, `TwoCommentsThatStart…` | -002, -004, SHARED-COMMENT-011 | same | red |
| `BracketsWithoutAnElementInTwoColumns…` | -001, -004 | same | green |
| `CommentBehindTheClosingBracketOnAnUnchangedLine…` | -002, -004, SHARED-FIX-017, SHARED-FIX-019 | same | RH5305 green, RH5306 red |
| `CommaBehindACommentOrADirectiveOnALaterLine…` (7 gaps) | -002, FMT-UNSUP-009 | `VerifyNoCodeFixIsOffered` | red |
| `SecondElementBehindACommentedElement…` | -002, SHARED-COMMENT-011, SHARED-FIX-017 | same | RH5305 green, RH5306 red |
| `ClosingBracketBehindACommentAndAComma…` | -001, -002, FMT-UNSUP-009 | same | RH5305 green, RH5306 red |
| `ElementBehindTheEndOfACommentOfSeveralLines…` | -002, SHARED-COMMENT-012, FMT-UNSUP-026 | same | red |
| `ClosingBracketBehindTheEndOfACommentOfSeveralLines…` | -001, SHARED-COMMENT-012, FMT-UNSUP-026 | same | red |
| `CommentOnALineTheFixWouldSplit…`, `CommentBehindTheClosingBracketOnAChangedLine…` (4 comment kinds each) | -002, -004, SHARED-FIX-017 | same | RH5305 green, RH5306 red |
| `RegionInsideAListPattern…` (RH5306) | -001, SHARED-FIX-010, FMT-UNSUP-023 | same | red |
| `TriviaOnItsOwnLineInsideTheList…` (6 kinds of trivia, 3 gaps) | -001, -002, -004 | `VerifyCodeFixMatchesFormatter` | RH5305 green, RH5306 red |
| `CommentBehindTheBracketOrAnElement…` (9 rows) | -001, -002, -004, SHARED-FIX-017 | same | RH5305 green, RH5306 red |
| `ElementsOverSeveralLinesInTheirPlace…`, `CommentOnItsOwnLineInAnotherColumn…`, `CommentsBehindElementsInTheirPlace…` | -001, -002 | `Verify` | green |
| `CommaBehindACommentThatEndsOnALaterLine…` | -002, SHARED-COMMENT-012 | same | green |
| `CommentsInThePlaceOfTheElementAndTheBracket…` | -001, -002, SHARED-COMMENT-011 | same | green |
| `BracketsWithoutAnElementInOneColumn…`, `BracketsAroundACommentInOneColumn…` | -001 | same | green |
| `FixAllCorrectsEveryDiagnostic` | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | red |

| Test (`CommentInFrontTests`) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedBehindACommentAnotherRuleForbids` (18 places for RH5305, 6 for RH5306, comment on the token's line and on its own) | SHARED-FIX-019, -002, -004 | `VerifyNoCodeFixIsOffered` | red |
| `FixIsOfferedBehindACommentNoRuleForbidsAtItsPlace` (6 and 9 places) | SHARED-FIX-019, -004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | RH5305 green, RH5306 red |
| `FixIsOfferedBehindACommentInASurroundingList` | SHARED-FIX-019, -004 | `VerifyFixAllInOneIterationWithEndOfLine` | RH5305 green, RH5306 red |
| `FixIsOfferedBehindACommentInATuple` (RH5305) | SHARED-FIX-019, -004, FMT-BREAK-100 | `VerifyCodeFixWithEndOfLine` | green |
| `EveryKindOfCommentInFrontOfTheBracketIsJudgedAlike` | SHARED-FIX-019 | both of the above | red |
| `DirectiveInFrontOfTheBracketDoesNotDecideAboutTheFix` | SHARED-FIX-019, -002, -004 | both | red |
| `NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff` | SHARED-FIX-019 | `VerifyNoCodeFixIsOffered` | red |
| `ElementsOutOfColumnAreFixedInEveryParent` (interpolations included) | -002, -004 | `VerifyCodeFixWithEndOfLine` | red |
| `FixAllLeavesOnlyTheListsWhoseOwnFixIsWithheld` | SHARED-FIX-019, SHARED-FIX-002 | `Verify` with `MarkupMode.Allow` | red |
| `FixAllCorrectsAReportedListPatternInsideAReportedListPattern…` (RH5306) | -004, SHARED-FIX-002 | `Verify` | red |
| `FixAllCorrectsEveryDiagnostic` | SHARED-FIX-001, SHARED-FIX-002 | `BatchCodeFixTestsBase` | green |

| Other test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterFixesElementsCommasAndCommentsOutOfPlace`, in both `Formatter/Formatting/…FormatterTests` | -001, -002, SHARED-DIAG-010 | `VerifyFormatter` | red |
| `WrappedListAnalysisCostTests` (3 lists per rule), listed in `CostTestCategoryTests` | FC-046, no tag | `AssertNodeAnalysisGrowsLinearlyAsync` | green |

Existing tests changed, all in the two `…AnalyzerTests` classes. All are red:

| Rule | Old name | New name and value |
|---|---|---|
| both | `VerifyClosingBracketBehindMisplacedLeadingCommentIsNotReported` | `…IsReportedAndFixed` |
| RH5305 | `VerifyFixIsOfferedForACollectionExpressionBehindACommentedPropertyInitializerEquals` | `VerifyNoFixIsOffered…`; its tags SHARED-FIX-010 and FMT-UNSUP-003 give way to RH5305-004 and SHARED-FIX-019 |
| RH5305 | `GetFixAllScenario` | three diagnostics instead of two: the first inner list has an element in another column, which nobody had named, and is now corrected |
| RH5306 | `ListPatternWithADelimitedDocumentationCommentInFrontOfAPatternIsNotReported` | `…IsReported`, no fix |
| RH5306 | `ListPatternBelowADocumentationCommentBehindTheTokenInFrontIsReported` | same name; no fix |
| RH5306 | `VerifyFixLaysOutListPatternBehindTrailingCommentOfPrecedingToken` and its CRLF twin | one test, `VerifyNoFixIsOfferedForAListPatternBehindTrailingCommentOfPrecedingToken` |
| RH5306 | `VerifyCommentInsideListPatternKeepsItFromBeingReported` | `…DoesNotKeepItFromBeingReported`, no fix |
| RH5306 | `VerifyMultiLineInnerPatternKeepsListPatternFromBeingReported` | `…DoesNotKeep…`, with the fix |
| RH5306 | `SpecExampleListPatternWithACommentIsNotReported` | `…IsReported` |

`rg "RH5305|RH5306" tests` finds no other test that pins an output of the two rules.

## For the lead and the implementer

- **A test that has to wait for the code (decision 4).** If the fixes read one list of the comment-placement rules, a test has to fail when a concrete class derived from `CommentPositionAnalyzerBase` is missing from it. The list has no name yet, so the test cannot be written before it exists; if the rules are found without a list, no test is needed. Until then, a rule missing from the list is caught only for the places in `NoFixIsOfferedBehindACommentAnotherRuleForbids` (assignments, arrows, conditionals, arguments, attributes, a `foreach` header, a base list, `is`, `??`).
- **Cost.** Calling `GetPreviousToken` once per element made the rough implementation quadratic on a list with thousands of elements in place: two of the three cost rows per rule failed. A walk over `GetWithSeparators()` passes. Observation only.
- **Correction for the spec author, no output in question.** The second example of RH5306-001 says the closing bracket stands "in the column of its opening bracket", but `int ]` puts it in column 24 and the opening bracket stands in column 20. The mark is right either way. Indenting that line by 16 instead of 20 spaces makes the text true. The test uses a fixture whose brackets do share a column.

## Not covered, and why

- **Spec examples with several lists** are not copied; each of their lists has its own test. The `with(…)` example is pinned by `WithElementCountsAsAnElement`; an element's own code by `FixKeepsTheCodeOfAnElement` and `FixKeepsTheCodeOfAnInnerPattern`.
- **A comment behind the comma of a tuple:** the fix is offered, but writes `[1, 2]`, because the formatter joins line breaks inside a tuple (FMT-BREAK-100). `main` does the same.
- **`/**/1`** (a comment that touches the element) in the wrong column: no fix, because the formatter's space would change the comment's line (SHARED-FIX-017). Not tested on its own.
- **Comment-placement rules that cannot report a comment in front of `[`:** RH5033 to RH5037, RH5041, RH5046, and RH5047; no compiling fixture is known, the skeptic's table names none.
- **The cost of the check in the fix:** it looks at one gap per diagnostic; `CommentOnChangedLineCheckCostTests` covers the shared check per fix.
- **FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045:** no rename, type, member, or new token. **FC-038 to FC-043:** no shape is declared unsupported. **FC-010 to FC-012:** the formatter does not change; `VerifyFormatter` runs a second pass.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5305|FullyQualifiedName~RH5306"
scripts/test.sh --project cost --filter "FullyQualifiedName~WrappedListAnalysis"
scripts/test.sh --project architecture
```

Results on the unchanged code: 166 passed and 207 failed; 6 passed; architecture: 368 passed.

## Follow-up candidates

_None._
