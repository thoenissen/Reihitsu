Role: test implementer
Commit: 78d65ff
Verdict: tests written

Lane: behavior change. This pass aligns the tests with the spec as `06-spec-author.md` (a6fd4e0) left it: decision 7 of `00-lead.md` (finding 9) and the spec changes for findings 1–4 and 6–8 of `05-test-implementer.md`. My prompt carried no intended fix, no suspected cause, and no hoped-for verdict. No production code was touched. Every expected value comes from the corrected FMT-BREAK-048 example or from a sentence a6fd4e0 added (FC-035).

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `QueryClauseKeywordJoinTests.SpecExampleEveryKeywordGapIsJoined`: expected changed from `group y by y into z` to `group y by y` + `into z` on its own line in the clause column, as the corrected example shows; summary reworded | FMT-BREAK-048 | `AssertRuleResult` (LF, CRLF, second pass) | fails: no keyword gap is joined yet (actual keeps `from x in⏎arr`, `x⏎equals b`, …) |
| `ExpressionBodiedAccessorTests.ConditionalBeforeStatementSemicolonKeepsBlock`: tag added. FMT-STRUCT-012 now states that a directive or disabled text is all the phase meets in front of the statement's `;`, and this test is the kept side of that place | FMT-STRUCT-012 | `AssertRuleResult` | passes |
| `UsingDirectiveNameValueTests.CommentBetweenTheTokensOfADirectivesNameIsUnsupported`: tag added. SHARED-USING-004 now states that formatting a document refuses such a name | SHARED-USING-004, FMT-UNSUP-017 | `AssertUnsupportedFor` | fails (refusal not built yet), as before |
| `ReihitsuFormatterUsingDirectivesTests.DirectiveWithACommentNextToTheDotOfItsNameIsOrganizedByItsValue` (new): `using System/* x */.IO;` is organized into the `System` group by `OrganizeUsingDirectivesInDocumentAsync`, which refuses no input | SHARED-USING-004, FMT-UNSUP-002 | `AssertOrganizes` (LF, CRLF) | passes; it has to keep passing once FMT-UNSUP-017 refuses the shape on the document entry points |
| RH5419 `VerifyFixJoinsALineBreakBetweenAnExplicitInterfaceNameAndItsDot` (new): `int I⏎.this[…]` is fixed to one line ("a bare line break on either side of the `.`") | RH5419-004, FMT-BREAK-052 | `Verify` (LF, CRLF) | fails: the fix output keeps `int I⏎.this[int a,⏎int b]` |
| RH5419 `VerifyNoFixIsOfferedForACommentNextToTheDotOfAnExplicitInterfaceSpecifier` (new; rows `I. /* c */ this`, `I /* c */ .this`, `I. // c⏎this`) | RH5419-004, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | the two block-comment rows fail (a fix is offered); the line-comment row passes today, because the kept line break already withholds the fix |

The FMT-BREAK-048 other-side example and the data rows already match the corrected bullets. The row `In front of the into of a query continuation` (`group v by v⏎into g` kept) and the row `Behind the into of a query continuation` (`into⏎z` joined) are the two halves of the corrected example, so no row changed.

### Checked against a6fd4e0 and left unchanged

- **Finding 1, FMT-UNSUP-011 example (`n is > 1 /* c4 */ or 3`).** `UnsupportedBinaryOperatorCommentTests.SpecExampleCommentsInFrontOfTheOperatorsAreSupported` (line 373) already uses the new text.
- **Finding 2, FMT-UNSUP-017 *These gaps only* (`Use(await t /* c */);`).** `UnsupportedJoinedGapCommentTests.CommentOutsideTheGapsIsSupported`, row "Behind the operand", already uses the new text.
- **Finding 3, FMT-PIPE-013 example.** `PipelineRequirementTests.WrappingInABlockKeepsOwnLineAndTrailingCommentsOnTheirLines` already lacks the `42 /* why */` member. The spec author confirmed that it matches the example exactly.
- **Finding 4, SHARED-BODY-003 RH3207 example (comment dropped).** `VerifyNoFixIsOfferedForACommentBetweenTheExpressionAndTheSemicolon` keeps the comment case as a no-fix case under SHARED-BODY-001, SHARED-FIX-010, and FMT-UNSUP-017, which the spec still requires. The new example (`~C() =>⏎Release();` → block) is pinned by `VerifyExpressionOnNextLineIsFixedToExpressionStatement` (SHARED-BODY-002, SHARED-BODY-003). It has the same shape, an expression on the line after `=>` fixed to an expression statement, so I added no verbatim test.
- **Finding 6, FMT-STRUCT-012.** The comment cases that are now refused are already refusal tests in `ExpressionBodiedAccessorTests`: `CommentAfterReturnKeywordIsUnsupported`, `CommentBeforeReturnedExpressionIsUnsupported`, `BlockCommentBeforeTheSemicolonOfTheReturnIsUnsupported`, `LineCommentBeforeTheSemicolonOfTheReturnIsUnsupported`, and `OwnLineCommentBeforeTheSemicolonOfTheStatementIsUnsupported`. No FMT-STRUCT-012 test asserts a kept block for a comment in a refused place. The other eleven FMT-STRUCT-012 tests cover places outside the refused gaps.
- **Finding 7, RH5419-004.** The two tests from `05` still match. The new sentences are covered by the two new tests above.
- **Finding 8, SHARED-USING-009.** The example is unchanged on the analyzer side. The formatter side is already a refusal (`UsingDirectiveCommentTextTests.PragmaInFrontOfTheDotOfADirectivesNameIsUnsupported`). The RH7201, RH7203, and RH7207 `System/* x */.…` tests take the name by its value and are analyzer-only (`Verify(testCode)`). They stay unchanged, as SHARED-USING-004 says.

## Not covered, and why

- **A verbatim test of the new RH3207 example.** This is pinned by `VerifyExpressionOnNextLineIsFixedToExpressionStatement` (see finding 4 above).
- **A directive behind `return` or in front of the returned expression of an accessor (FMT-STRUCT-012).** FMT-UNSUP-017's keyword-operand row refuses a directive there as well, so there is no kept-block case to pin. See *Follow-up candidates* for the wording.
- **FC-033 sibling shapes and the matrices.** These were walked in `05-test-implementer.md`. This pass adds no new condition beyond the RH5419-004 sentences, and both sides of each are tested: a bare line break on each side of the dot is joined, while a comment on either side withholds the fix.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~QueryClauseKeywordJoinTests|FullyQualifiedName~ConditionalBeforeStatementSemicolonKeepsBlock|FullyQualifiedName~UsingDirectiveNameValueTests|FullyQualifiedName~ReihitsuFormatterUsingDirectivesTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5419"
```

On this head the RH5419 run gives 6 failed of 109: the four `05` / new join rows (LF, CRLF) and the two block-comment rows.

## Follow-up candidates

- FMT-STRUCT-012's new sentence says that in the places behind `return`, in front of the returned expression, and in front of the `;`, "the phase meets only a directive or disabled text". In front of the `;` this holds (12B). Behind `return`, FMT-UNSUP-017's keyword-operand row refuses a directive and disabled text too (the example "a directive and disabled text between `return` and its value refuse the input in every build"), so the phase meets nothing there. This is wording only, and no output differs. It is for the spec author if the lead wants it tightened.
