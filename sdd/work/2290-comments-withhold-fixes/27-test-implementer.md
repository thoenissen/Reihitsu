Role: test implementer
Commit: 0ea220d (new tests), on top of 1b239e0 (merge of `origin/main`, da0ea35)
Verdict: tests written

The merge is committed with the test resolution; the tests of the new examples follow in a commit of their own. No test fails, so nothing goes back to the implementer or the spec author. No production code and no spec was edited.

The prompt pointed to expected results in `25`. Each was checked against the requirement in the table; one row of `25` is too wide, see *Difference from `25`*.

## Tests

### The conflicts (1b239e0)

| File | Resolution |
|---|---|
| RH3201, RH3202, RH5002, RH5030, RH7103 | the tests of both sides |
| RH5306 | the side of `main`: RH5306-001 no longer reports a list pattern with a comment inside |
| RH3208 | the three conflicted tests moved to the new class `RH3208ExpressionStyleLocalFunctionsCommentTests`, so that the old class stays below the limit of RH2111. The new class has a Fix All scenario of its own, with two local functions inside an interpolated string |

### Changed in the merge (1b239e0)

"Every mode" is `VerifyNoCodeFixIsOfferedInEveryDocumentationMode`: `Parse`, `Diagnose`, `None`, and the same code with `//` and `/* */`, LF and CRLF. "`None`" is `VerifyCodeFixWhereDocumentationIsNotParsed`. All pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3103 `DelimitedDocumentationCommentNextToTheTypeWithholdsTheFixInEveryDocumentationMode` | RH3103-005, SHARED-FIX-017 | every mode | no fix |
| RH5101, RH5102, RH5107, RH5108, RH5109 `DelimitedDocumentationCommentInFrontOfTheOpeningParenthesisWithholdsTheFixInEveryDocumentationMode` | the `-004` of each rule, SHARED-FIX-017 | every mode | no fix |
| RH5101 `SingleLineDocumentationCommentInFrontOfTheOpeningParenthesisKeepsTheFixWithoutDocumentationParsing` | RH5101-004 | `None` | the fix; the `///` half of the old test |
| RH5114 `DelimitedDocumentationCommentBehindThePreviousDirectiveWithholdsTheFix` | SHARED-FIX-017 | every mode | no fix |
| RH5114 `SpecExampleEveryDirectiveMovesOntoItsOwnLine` | RH5114-003 | `VerifyCodeFixInEveryDocumentationMode` | the fix; the first example, without comments |
| RH7004 `DocumentationCommentBehindTheUsingDeclarationWithholdsTheFixInEveryDocumentationMode` | RH7004-007, SHARED-FIX-017 | every mode | no fix for `M` and `N` of the example |
| RH7004 `DocumentationCommentBehindTheLastMovedStatementStaysThereWithoutDocumentationParsing` | RH7004-007 | `None` | the fix, for `/** done */` and for `O` of the example |
| RH3208 `SpecExampleDocumentationCommentBehindTheLocalFunctionWithholdsTheFix` | SHARED-AFTERBRACE-001, SHARED-FIX-017 | every mode | no fix |
| RH3208 `DelimitedDocumentationCommentBehindTheLocalFunctionWithholdsTheFix` | SHARED-FIX-017 | every mode | no fix |

### New (0ea220d)

They pin behavior the merged code already has, so all pass and none was seen failing.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5104 `SpecExampleNoFixIsOfferedPastTheDocumentationOfAMemberInsideTheTypeThatEndsInFrontOfTheComment` (shared target line), the input of decision 24 | RH5104-007 | `VerifyNoCodeFixIsOffered`, LF and CRLF | no fix |
| RH5101, RH5102, RH5107, RH5108, RH5109 `SpecExampleDocumentationCommentInFrontOfTheOpeningParenthesisInsideAnInterpolatedStringFollowsTheDocumentationMode` | the `-004` of each rule | `VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed` and `None` | no fix in `Parse` and `Diagnose`, the fix in `None` |
| RH3103 `SpecExampleDocumentationCommentNextToTheTypeInsideAnInterpolatedStringFollowsTheDocumentationMode` | RH3103-005 | the same two | the same |
| RH5114 `SpecExampleCommentsBetweenTheDirectivesWithholdTheFix` | RH5114-003, SHARED-FIX-017 | every mode | no fix |
| RH7004 `SpecExampleACommentBehindTheDeclarationInsideAnInterpolatedStringStaysBehindTheHeader` | RH7004-004 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | the fix |
| RH3208 `SpecExampleDocumentationCommentBehindTheLocalFunctionInsideAnInterpolatedStringStaysBehindTheBrace` | SHARED-AFTERBRACE-001, SHARED-COMMENT-013 | `VerifyCodeFixInEveryDocumentationMode` | the fix |
| RH3208 `DelimitedDocumentationCommentBehindTheLocalFunctionInsideAnInterpolatedStringStaysBehindTheBrace` | SHARED-AFTERBRACE-001, SHARED-COMMENT-013 | the same | the fix |

## Difference from `25`

`25` expects no fix in any documentation mode for the whole RH5101 test. That holds for its `/** note */` only. In its second input, `_ = M /// note` stands above a line that starts with the parenthesis; the fix leaves that line as it is, so SHARED-FIX-017 does not apply, and RH5101-004 keeps the fix in `None`. The specs decide this and the code does it; no spec has to change.

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **The no-fix example of SHARED-AFTERBRACE-001**: no second test; the changed RH3208 test above has its input.
- **The second clarification of RH5104-007** (a line that step 3 goes to is judged, the comment's own line is not): already pinned in `RH5104CommentsMustBeOnTheirOwnLinePlacementTests`: the judged line by `NoFixIsOfferedWhereTheMemberStartsBehindAnotherMember` (its `// attributed`), the comment's own line by `ACommentBehindASecondMemberOnTheFirstLineOfADocumentedMemberGoesAboveTheDocumentation`.
- **Merged tests of `main` that expect no fix**: they pass, but were not read for whether SHARED-FIX-017 alone now satisfies them. `25` names those of the RH5101 family and RH3103; the new examples isolate their conditions.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH3103|ClassName~RH3208|ClassName~RH5101|ClassName~RH5102|ClassName~RH5104|ClassName~RH5107|ClassName~RH5108|ClassName~RH5109|ClassName~RH5114|ClassName~RH7004"
scripts/test.sh --project architecture
```

Results:

- On the tree of 1b239e0, whole projects: analyzer 21414, formatter 14526, Core 1195, architecture 368, all passed. `scripts/build.sh`: no warning, no error.
- On 0ea220d: the 12 new cases pass, in a focused run of 21, and all 368 architecture tests pass. The whole analyzer project was not repeated; the commit only adds tests.
- Not run: the CLI, Playground, tooling, cost, and self-hosting tests.

## Output questions

_None._

## Follow-up candidates

_None._
