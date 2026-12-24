Role: test implementer
Commit: b85114d0
Verdict: tests written

Tests of SHARED-ATTR-030 (decisions 18 and 19). No production code changed. Paths are relative to `tests/Reihitsu.Analyzer.Test/`. Of the 29 rows below, 21 are red and 8 are green; the other 314 tests of the four classes are green. Expected outputs come from the spec.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5514 `VerifySplitFixWaitsForTheSplitOfTheListItsLineBeginsInside` (9 rows, LF and CRLF in each; the first is the first example) | SHARED-ATTR-017, SHARED-ATTR-030, SHARED-FIX-002; FC-003, FC-008 | `VerifyEachFixAllApplicationWithEndOfLine` (new) | red |
| `VerifySplitFixWaitsForTheSplitOfTheListOfTheTypeInFrontOfIt` (RH5506), `…OfTheListOfTheMethodInFrontOfIt` (RH5514), `…OfTheFirstListOfTheSameAccessor` (RH5531), LF and CRLF (6 rows) | same | same | red |
| RH5514 `VerifyNoSplitFixOnALineThatBeginsInsideAListTheRuleDoesNotSplit`, the second example, LF and CRLF (2 rows) | SHARED-ATTR-019, SHARED-ATTR-030; FC-003 | `VerifyNoCodeFixIsOffered` | red |
| RH5514 `VerifyNoSplitFixOnALineThatBeginsInsideAListWithACommentOrDirective` (4 rows, LF and CRLF in each) | SHARED-ATTR-019, SHARED-ATTR-030; FC-005, FC-019, FC-020 | same | red |
| RH5514 `VerifySplitFixIsOfferedOnALineThatBeginsInsideNoListWithSeveralAttributes` (5 rows, LF and CRLF in each; covers both shapes of the third example) | SHARED-ATTR-017, SHARED-ATTR-030, SHARED-FIX-002; FC-003 | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine` | green |
| RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsBehindASplitListOverSeveralLines`, tag added | SHARED-ATTR-017, SHARED-ATTR-030, SHARED-FIX-002; FC-003 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| RH5524 `VerifyMergeFixIsOfferedOnALineThatBeginsInsideAListWithSeveralAttributes`, LF and CRLF (2 rows): only a split is withheld | SHARED-ATTR-018, SHARED-ATTR-030; FC-003 | `VerifyCodeFixWithEndOfLine` | green |

The new helper in `Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs` takes the code before and after each application, with markup. For each step it checks the reported diagnostics and that one single fix and one Fix All application (document, project, solution) give the next code.

### Existing tests brought in line

- The three tests of a list behind another owner's or accessor's list were renamed (second row of the table). The final text is unchanged; it now takes two applications.
- RH5514 `VerifyFixAllSplitsAListThatStartsOnALineBegunInsideAnotherList` became the first row of the table: seven of its rows moved there with an unchanged final text, and `FirstListWithOneAttribute` moved to the offered cases.
- RH5514 `VerifyFixAllSplitsAListWhoseLineBeginsInsideAListTheFixIsWithheldFor` was replaced: its input is the row `CommentInFrontOfTheLineBreak`, which now expects no fix.
- A search of all test sources for a list with several attributes over several lines, followed by another list on its last line, found no further contradicting test.

### Why the red rows are red

- Waiting tests: "Fix all in document" splits the later list in the first application, where the spec leaves it reported.
- No-fix tests: "No code fix may be offered for the diagnostic".

In a throwaway worktree with a temporary guard, every one of these tests passed, and so did every other test matching `.RH55`. This only shows that the tests can pass; no expected value came from it.

## Not covered, and why

- **The other split rules:** the decision to offer a split is one private method of the shared base, `TryGetFixableAttributeList`, without an override; RH5506, RH5514, and RH5531 cover the next type, the next member, and the same owner.
- **A reported list nested in an attribute argument of another list:** a list that is split can stand there only on a local function, and the parser rejects a local function in an attribute argument (CS1002, `scripts/compile-fixture.sh`), so no diagnostic was reported in the attempt.
- **FC-046:** no cost test, as in `04-test-implementer.md`. The spec asks for a cheap check around the start of the line; the implementer should not scan the whole document per list.
- **Formatter:** it does not change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~.RH5506|FullyQualifiedName~.RH5514|FullyQualifiedName~.RH5524|FullyQualifiedName~.RH5531"
```

Architecture tests: 368 passed.

## Follow-up candidates

_None._
