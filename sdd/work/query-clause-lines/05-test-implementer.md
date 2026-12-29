Role: test implementer
Commit: 544e2ca2
Verdict: tests written

243 rows of new or changed tests fail on the unchanged code and 172 pass (rows of the touched methods, not whole classes). Every failure is the asserted difference: a query on one line where one clause per line is expected, an `into` that is not joined, or a fix offered where it must be withheld. None fails for a fixture that does not compile or an exception. No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

The tests use the recommendations 7A to 11A of `00-lead.md`; the rows that rest on one of them are marked below.

## Tests

`LB/` is `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/`. `AssertRuleResult` runs LF and CRLF, a second pass, and the check that each phase alone keeps the output (FMT-PIPE-027).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LB/QueryClauseLineTests`, 7 `SpecExample…` | FMT-BREAK-104, with FMT-BREAK-001, 013, 014, 018, 022, 030, 046, 048, 075, 077, 100, FMT-SWITCH-001 | `AssertRuleResult` | fail |
| `…ClauseOfEachKindStartsItsOwnLine` (10) | FMT-BREAK-104 | same | fail |
| `…TriviaBetweenTwoClausesKeepsItsPlace` (10: comments, `///`, `/** */`, directives, blank lines) | FMT-BREAK-104, FMT-BREAK-001 | same | fail |
| `…GapsThatAreNotBetweenTwoClausesAreNotBroken` (3) | FMT-BREAK-104, FMT-BREAK-041, FMT-BREAK-048 | same | fail |
| `…ConstructInsideAClauseBreaksFromOneCharacterOverTheMaximum` (3) | FMT-BREAK-104, FMT-BREAK-077 | same | fail |
| `LB/QueryClausePositionTests` (71: 51 statements and expressions, 12 nested queries, 8 members) | FMT-BREAK-104, nested also FMT-INDENT-035 | same | fail |
| `LB/QueryContinuationIntoTests`: main example, `IntoOnItsOwnLineJoins…` (7), `IntoOfAJoinClause…` | FMT-BREAK-105, with FMT-BREAK-104, FMT-BREAK-048 | same | fail |
| `…`: comment and width examples, `TriviaInFrontOfTheInto…` (9; answer 11A) | FMT-BREAK-105, with FMT-BREAK-001, FMT-BREAK-077, FMT-INDENT-035 | same | pass |
| `LB/QueryInInterpolatedStringTests` | FMT-BREAK-106, with FMT-BREAK-044, 048, 099, 100, 104, 105, FMT-INDENT-035 | same | pass, except `SpecExampleAQueryAroundAString…`; answers 7A (`into` stays) and 10A (tuple and header join) |
| `LB/QueryInJoinedConstructTests`: 2 examples, tuple (10), `for` header (7); answer 8A | FMT-BREAK-099, FMT-BREAK-100, FMT-BREAK-104, FMT-BREAK-105 | same | fail |
| `Unit/ReihitsuFormatterNodeJoinedConstructTests`: `TargetInsideAnInterpolatedString…` (6) | FMT-PIPE-024, FMT-BREAK-106 | `AssertFormatsTarget` | pass |
| same class: `TargetOutside…` (3), `ClausesOfATargetInAJoinedConstruct…` (4) | FMT-PIPE-024, FMT-BREAK-104 | same | 5 fail, 2 pass (string and tuple) |
| `LongExpressionCostTests.NestedQueriesOnOneLineCostAboutAsMuch…` | FMT-BREAK-104, cost class | `AssertCostComparableToControl` | pass |
| RH5111 `VerifyFixWritesOneClausePerLineForAQueryOnTheRight` | FMT-BREAK-104 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5302 `VerifyFixOutsideAnInterpolatedStringWrites…` | FMT-BREAK-104, FMT-PIPE-024 | same | fail |
| RH5302, RH3004, RH5201 `VerifyFixInsideAnInterpolatedString…` | FMT-BREAK-106, FMT-PIPE-024 | same | pass |
| RH5101 `VerifyFixWritesNoLineBreakBetweenTheClauses…` (answer 9A) | FMT-PIPE-035, FMT-BREAK-105 | same | fail (the `into`) |
| RH5102, RH5303, RH5307, RH5308 `VerifyFixWritesNoLineBreakBetweenTheClauses…` | FMT-PIPE-035 | same | pass |
| RH5401, RH5419 `VerifyFixIsWithheldForAQuery` | RH5401-004, RH5419-004 | `VerifyNoCodeFixIsOffered` | fail |
| RH5401 formatter test `VerifyFormatterGivesAQueryOneClausePerLine…` | FMT-BREAK-104, FC-013 | `VerifyFormatter` | fail |

### Existing tests changed

Each asserted a query with clauses that share a line.

- `Spacing/`: `QueryKeywordSpacingTests` (the gaps between clauses are now pinned inside an interpolated string, where they still exist), `DeclaredNameSpacingTests`, `HorizontalSpacingRequirementTests`, `PrefixKeywordSpacingTests`.
- `LB/`: `QueryClauseKeywordJoinTests`, `OrderByClauseLayoutTests`, `ArgumentListLineStartTests`, `AttachedPartLineStartTests`, `MemberAccessInsideListElementTests`, `JoinedDeclarationInsideWrappedConstructTests`, `TupleLayoutTests`, `InterpolatedAttributeListLayoutTests`, `WrapByWidthTests`, `WrapByWidthConstructTests`, `WrapByWidthOrderByTests`, `WrapByWidthOuterConstructTests`.
- Other: `QueryClauseAlignmentTests`, `DocumentationCommentThatDocumentsNothingTests`, `SwitchSectionSharedLocalTests`, `ThrowOperandPrecedenceExpressionBodyTests`; Analyzer: RH5115 formatter test, RH3202 (2), RH5403 header (1).
- Renamed, as the old name stated the old output: `SpecExampleWrapInsideAnExpressionAndContinuationStay` → `…AndBetweenClausesStays`, `SpecExampleAQueryInsideAnArgumentIsJoined` → `SpecExampleTheOrderingsOfAQueryInsideAnArgumentAreJoined`, `ChainArgumentListInQueryClauseLeavesListOnOneLine` → `…JoinsItsName`, `RequirementExampleJudgesListAsTheLineItBecomes…` → `…OnTheLinesLeft…`, `MemberAccessSplitInQueryClauseLeavesListOnOneLine` → `…IsJoinedOnTheLineOfItsClause`, `SecondPassLeavesALineBehindSeveralBreaksUnchanged` → `QueryOverTheMaximumBreaksBetweenItsClausesAndNothingInsideThem`. The last one's former purpose, a line that waits for a later break, stays pinned by `SpecExampleALineWaitsForEveryBreakInFrontThatCanMoveIt`.
- Removed: the row "Clause in front of an operator" of `WrapByWidthOuterConstructTests.BothSidesBreakWhenTheLineIsStillTooLong`; the clause and the operator no longer share a line.

### Existing tests left, still pinning

- `NonVerbatimInterpolationLineBreakTests.QueryExpressionInInterpolationKeepsItsLineInCSharp10` (FMT-BREAK-106 in C# 10).
- `UnsupportedUnownedGapCommentTests.CommentOutsideTheNewGapsIsSupported`: a comment between two clauses and in front of the `into` is not refused.
- RH5102 and RH5403: the kept query with a wrapped `orderby`; RH5403: `VerifyFixKeepsASelect…`, `VerifyFixKeepsAQueryClause…`.
- CLI, tooling, and playground tests pin no query output.

## How the expected values were found

- Outside a tuple and a `for` header, the expected text was fed to today's formatter, which leaves it unchanged; the many-row texts of `QueryClausePositionTests` are today's output for the clauses written on their own lines.
- In a tuple, a `for` header, and a string one of them joins, and for the `into` join in a kept argument, the expected text comes from the requirements and spec examples alone.
- A throwaway copy with a crude change of the line-break phase, outside the repository and removed, only located the affected existing tests and checked that the fixtures reach their condition. No expected value comes from it (FC-035). It differed from 13 expected values in a tuple or a header, all because its line-break phase left a trailing space where it broke a gap that a tuple or a header had joined (FMT-PIPE-027). It also gave one more line in the RH5101 test: `into y` and `select y` apart, against answer 9A.

## Not covered, and why

- FMT-BREAK-088, *join again* bullet: no input shows it alone (lead decision). Its second example is updated in `WrapByWidthOrderByTests`.
- `FormatNode` on a query in a string: it has no such fact by FMT-PIPE-024. `FormatNodeOnAQueryExpressionWritesTheSpaces` pins clause per line for a detached query; its input holds one line break, because `FormatNode` reads the line ending from its node alone.
- RH3203, RH3208, RH3209, RH3210, RH5112, RH5205, RH5206, RH5301, RH7101: these fixes format the whole node through the same entry points as RH3202, RH5111, and RH5302 and make no decision about a query.
- Fix All: the change adds no fix and no Fix All path; each class's `GetFixAllScenario` stays.
- No matrix for a refused shape: the run declares none (answer 11A).
- Naming, rename, and documentation failure classes: the change reaches none of them.
- `query` on several tab-indented lines: tabs are normalized before the line-break phase (FMT-PIPE-019) and pinned there.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~.QueryClause|FullyQualifiedName~.QueryContinuation|FullyQualifiedName~.QueryIn|FullyQualifiedName~.QueryKeyword|FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests|FullyQualifiedName~OrderByClauseLayoutTests|FullyQualifiedName~WrapByWidth|FullyQualifiedName~SpacingTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~LineStartTests|FullyQualifiedName~MemberAccessInsideListElementTests|FullyQualifiedName~JoinedDeclarationInsideWrappedConstructTests|FullyQualifiedName~TupleLayoutTests|FullyQualifiedName~InterpolatedAttributeListLayoutTests|FullyQualifiedName~DocumentationCommentThatDocumentsNothingTests|FullyQualifiedName~SwitchSectionSharedLocalTests|FullyQualifiedName~ThrowOperandPrecedenceExpressionBodyTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixWrites|FullyQualifiedName~VerifyFixInsideAnInterpolatedString|FullyQualifiedName~VerifyFixOutsideAnInterpolatedString|FullyQualifiedName~VerifyFixIsWithheldForAQuery|FullyQualifiedName~VerifyFormatterGivesAQuery|FullyQualifiedName~RH3202|FullyQualifiedName~RH5115|FullyQualifiedName~RH5403"
scripts/test.sh --project cost --filter "FullyQualifiedName~NestedQueriesOnOneLine"
scripts/test.sh --project architecture
```

`--project architecture`: 368 passed, the coverage of FMT-BREAK-104, FMT-BREAK-105, and FMT-BREAK-106 included.

## Follow-up candidates

_None._
