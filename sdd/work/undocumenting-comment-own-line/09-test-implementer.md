Role: test implementer
Commit: 08b292f, with the open merge of a10fb12
Verdict: tests written

The test conflict is resolved, decisions 14 and 15 are carried out, and the new RH3201 cases are written. Nothing is committed. `src/` still has its conflicts and is untouched, so no test has run in the repository itself: every result below comes from a copy outside it with a provisional resolution of `src/`, which is deleted and not handed on. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## The conflict

`Clarity/RH3201EmptyLineBetweenCommentsTests.cs`: both sides added tests at the same place; all are kept unchanged. Of main's file, only two lines are gone, both removed by this branch before the merge (the row `///` that answer 5 moved, and a summary line).

## Tests

Paths are below `tests/Reihitsu.Analyzer.Test`. *Union* is a resolution of `src/` that keeps both sides as they stand, with main's guard for RH3201-009 per trivia. *Resolved* is one that reads RH3201-009 per comment.

| Test | Requirement / failure class | Helper | Union | Resolved |
|---|---|---|---|---|
| `RH3201DetachedDocumentationCommentTests.EmptyDocumentationCommentThatDetachesADocumentationCommentIsReportedWithoutACodeFix` (spec example) | RH3201-009, SHARED-COMMENT-003, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered`, LF and CRLF, modes `Parse` and `None` | red in `Parse`, green in `None` | green |
| `...FixBehindAnEmptyDetachedCommentIsOfferedOnceThatCommentIsGone` (spec example; `///`, `/** */`, and one on two lines) | RH3201-009, SHARED-FIX-002, SHARED-FIX-003 | `VerifyEachFixAllApplicationWithEndOfLine`, and a new private helper that checks which fix is offered, in every mode | red | green |
| `...FixBehindAnEmptyDetachedCommentBehindCodeIsOfferedOnceThatCommentIsGone` (`///`, `/** */`) | RH3201-009 | `VerifyEachFixAllApplicationWithEndOfLine` | `/** */` red, `///` green | green |
| `...FixAllRemovesOnlyTheEmptyLineInFrontOfTheTextOfADetachedComment` | RH3201-009, SHARED-COMMENT-003, SHARED-FIX-003 | the same | red | green |
| `...EmptyLinesOfADetachedCommentAreRemovedOneAfterAnother` | RH3201-009, SHARED-COMMENT-003 | the same | green | green |
| `...FixIsWithheldForEveryFormOfADetachingEmptyComment`, 4 new rows | RH3201-009, SHARED-FIX-003 | `VerifyNoCodeFixIsOffered` | the row *Last of two empty lines* red, 3 green | green |
| `...FixIsOfferedWhereItLeavesTheDocumentationOfTheDeclarationUnchanged`: `_e` of the spec example added | RH3201-009 | as before | green | green |
| `RH3201CommentsMustContainTextAnalyzerTests.CommentOfNothingButStarsIsNotReported` (`/***/`, `/****/`) | RH3201-001, SHARED-COMMENT-001 | `VerifyInEveryDocumentationMode` | green | green |

I read the message of every red test: a fix is offered where none may be, or Fix All gives another text. None is a compile error.

### Existing tests with a changed fixture or expected value

| Test | Change | Decided by |
|---|---|---|
| `UsingDirectiveHeaderBlankLineTests.LineOfSpacesBelowDocumentationCommentEndsTheHeader` | expects one blank line below `/// Doc`; tagged FMT-BLANK-010 too | decision 14: FMT-BLANK-010, batch 1, answer 1 |
| `RH5020CommentsShouldBePrecededByABlankLineAnalyzerTests.DocumentationOfADeclarationIsNotReported` | a blank line above `// note`; the expectation stays | decision 15: RH5020-001 |

No other expected value changed.

## Tests that merged cleanly

Main's additions to RH3202, RH5034, RH5412, RH7501, RH8302, `DocumentingCommentUtilitiesTests`, and `SwitchSectionBlockBehindCommentTests` hold against the resolved specs: none expects an output this change alters, and all are green. The same holds for this branch's tests under main's reading of `/***`. I found no output that nothing decides.

## What ran, and against which code

In the copy, Release, on the resolved provisional `src/`:

| Project | Scope | Result |
|---|---|---|
| analyzer | RH3201 | 318 passed (union: 309 passed, 9 failed) |
| analyzer | second filter below | 5359 passed |
| formatter | filter below | 3068 passed |
| core | `Comment` | 227 passed |
| architecture | complete | 367 passed, 1 skipped; the copy has no `.git` |

These results do not prove the implementer's resolution. Run the filters again on it.

## For the implementer

- A resolution that keeps both sides of the RH3201 fix as they stand compiles once `IsEmptyComment` is visible to it, and is still wrong: the nine red cases above.
- A later empty line of a `///` comment has its older comment in the same trivia.
- An empty `///` or `/** */` that is itself detached counts as an older comment.

## Not covered, and why

- **RH3201-009 in the mode `None` with the older comment behind code**: there it is trailing trivia of the token in front. No known caller passes `None` to a code fix (`sdd/policy.md`, *Supported inputs*), and main's test of that position runs in `Parse` only.
- **`/** */` or `/***/` lines with a `*` on later lines**: pinned by `SpecExampleDocumentationCommentsThatDocumentNothingAreReported`.
- **`/***` next to an empty comment**: pinned by main's `FixIsOfferedNextToAnOrdinaryCommentThatLooksLikeDocumentation` and `FixRemovesTheEmptyLineBehindADocumentationCommentAboveAThreeStarComment`.
- **The complete formatter and analyzer projects**: left to the validator. The spec author ran the complete formatter project on its own provisional resolution; the test of decision 14 was its one failure.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH3201"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH3102|FullyQualifiedName~.RH3103|FullyQualifiedName~.RH3202|FullyQualifiedName~.RH3208|FullyQualifiedName~.RH5002|FullyQualifiedName~.RH5008|FullyQualifiedName~.RH5020|FullyQualifiedName~.RH5030|FullyQualifiedName~.RH5033|FullyQualifiedName~.RH5034|FullyQualifiedName~.RH5038|FullyQualifiedName~.RH510|FullyQualifiedName~.RH5114|FullyQualifiedName~.RH5203|FullyQualifiedName~.RH5303|FullyQualifiedName~.RH5306|FullyQualifiedName~.RH5405|FullyQualifiedName~.RH5406|FullyQualifiedName~.RH5407|FullyQualifiedName~.RH5412|FullyQualifiedName~.RH6025|FullyQualifiedName~.RH7004|FullyQualifiedName~.RH710|FullyQualifiedName~.RH7501|FullyQualifiedName~.RH830"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationComment|FullyQualifiedName~DocumentingComment|FullyQualifiedName~BlankLineThatDirectiveNeedsTests|FullyQualifiedName~FirstCommentBehindOpeningTokenTests|FullyQualifiedName~GluedCommentBlankLineTests|FullyQualifiedName~FinalLineBreakTests|FullyQualifiedName~IndexerParameterListJoinTests|FullyQualifiedName~LabelColonSpacingTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~SwitchSection|FullyQualifiedName~UsingDirective|FullyQualifiedName~BlankLinePhaseTests|FullyQualifiedName~PhaseLineEndingOwnershipTests|FullyQualifiedName~ReihitsuFormatterNodeBlankLineTests|FullyQualifiedName~CommentTouchesCode|FullyQualifiedName~OpeningBracketComment|FullyQualifiedName~ExpressionBodySemicolonComment"
scripts/test.sh --project core --filter "FullyQualifiedName~Comment"
scripts/test.sh --project architecture
```

The test files are formatted with `scripts/format.sh` from the copy.

## Follow-up candidates

_None._
