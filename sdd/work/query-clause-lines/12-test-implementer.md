Role: test implementer
Commit: 63cc508d
Verdict: tests written

Repair of finding 2 of `10-auditor.md`. No production code is touched. The auditor's suggested change was read as a suggestion; the repair follows the last bullet of FMT-BREAK-104: in a part a code fix keeps, clauses that share a line, "all of them or only some", still share it.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5102 `VerifyFixWritesNoLineBreakBetweenTheClausesOfAQueryInAnArgument` (LF, CRLF): the third argument is now a query of which only some clauses share a line; the summary names both arguments | FMT-PIPE-035; FC-017, FC-031 | `VerifyCodeFixWithEndOfLine` | pass |
| RH5307, same name: the summary claims only a query on one line; fixture unchanged | FMT-PIPE-035; FC-031 | same | pass |
| `QueryInJoinedConstructTests.ClausesOfAQueryInATupleStartTheirOwnLines`, new row "Pragma directive below a blank line" | FMT-BREAK-100, FMT-BREAK-104, FMT-BREAK-105 (tags of the method) | `AssertRuleResult` | pass |
| `QueryKeywordSpacingTests.KeywordStartingAClauseBehindPunctuationGetsOneSpace`, new row "join behind a closing parenthesis" | FMT-SPACE-030 | same | pass |

The new cases cover behavior that already exists, so they pass at once. Their expected values come from the requirements named, not from output.

### The same mismatch in the other tests of this run

Every summary of the tests the run added, and every summary it changed, was compared with its fixtures.

Fixture extended, as the claim is a condition of a requirement:

- `ClausesOfAQueryInATupleStartTheirOwnLines` claims that a gap with a directive keeps its blank line; no row had a blank line in such a gap.
- `KeywordStartingAClauseBehindPunctuationGetsOneSpace` claims each kind of clause; no row had a `join`. This run moved its rows into an interpolated string and put the `join` of the specification example on its own line, so no test held that gap on one line any more.

Summary narrowed, fixtures unchanged:

- `ATupleAndAForHeaderJoinTheirGapsInsideAndAroundAString` and `ClausesOfATargetInAJoinedConstructStartTheirLinesOutsideAStringOnly`: "whichever stands in the other" held for a tuple only. The `for` header in a string is pinned by `SpecExampleATupleAndAForHeaderInAStringJoinTheirQuery`.
- `QueryInAStatementGetsOneClausePerLine` ("each kind of expression that can hold it"), `IntoOnItsOwnLineJoinsTheClauseInFront` ("each clause and construct"), and `QueryInAStringOfEachKindIsLeftUnchanged` ("each place in a hole"): the rows are a selection.

In `QueryKeywordSpacingTests`, two summaries were only wrapped at the usual line length.

## Not covered, and why

- RH5307 with a query over several lines: by `10-auditor.md`, the rule did not report an index list with such an element, so its fix never keeps one. RH5101 and RH5102 cover clauses that only partly share a line.
- A `for` header around a string, or in one, through `FormatNodeInDocumentAsync`: no summary claims it any more, and the document-level tests above pin the layout.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5102|FullyQualifiedName~RH5307"
scripts/test.sh --project formatter --filter "FullyQualifiedName~.QueryClausePosition|FullyQualifiedName~.QueryContinuation|FullyQualifiedName~.QueryIn|FullyQualifiedName~QueryKeywordSpacingTests|FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests"
scripts/test.sh --project architecture
```

Analyzer: 252 passed, 0 failed. Formatter: 282 passed, 0 failed. Architecture: 368 passed, 0 failed.

## Follow-up candidates

_None._
