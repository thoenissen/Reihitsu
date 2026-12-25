Role: test implementer
Commit: dbf49fb
Verdict: tests written

Repair of finding 1 of 17-auditor.md, members 3 and 4. New test cases (each `DataRow` counts): 6 fail, 3 pass. Every failure is the difference in indentation the finding describes. 17-auditor.md and decision 24 name forms of a code change; the tests do not depend on them. The expected values come from FMT-DOC-019 and FMT-DOC-020.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`tests/Reihitsu.Formatter.Test/Unit/DocumentationComments/DocumentationMovedLineIndentationTests`** | | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | |
| `ElementBehindTextAndAJoinedElementWhoseStartTagSpansLinesTakesTheLaidOutIndentation` (member 3, text) | FMT-DOC-019 | | fails |
| `ElementBehindAnInlineElementAndAJoinedElementWhoseStartTagSpansLinesTakesTheLaidOutIndentation` (member 3, inline element) | FMT-DOC-019 | | fails |
| `ElementSeparatedFromAOneTagElementBehindAJoinedStartTagThatSpansLinesIsIndentedAsItsStartTag` (member 3, element of one tag) | FMT-DOC-019, FMT-DOC-020 | | fails |
| `ElementBehindARebuiltElementWhoseEndTagSpansLinesTakesTheIndentationOfTheLaterLine` (member 4) | FMT-DOC-019 | | fails |
| `ElementBehindAJoinedElementWithTagsOnOneLineTakesTheIndentationOfItsStartTag` (member 2, boundary) | FMT-DOC-019 | | passes |
| `ElementBehindARebuiltElementWhoseStartTagSpansLinesTakesTheIndentationOfTheMovedEndTag` (member 6, boundary) | FMT-DOC-019 | | passes |
| `ElementSeparatedFromAJoinedElementWhoseStartTagSpansLinesIsIndentedAsThatStartTag` (member 8, boundary) | FMT-DOC-019, FMT-DOC-020 | | passes |
| **`tests/Reihitsu.Analyzer.Test/Documentation/RH8307…AnalyzerTests`** | | | |
| `VerifyFixIndentsANestedElementBehindAJoinedStartTagThatSpansLinesAsItIsLaidOut` (LF, CRLF; member 3 nested in the reported element) | FMT-DOC-019, RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 fail |

## Not covered, and why

- **Member 5.** Decision 24 excludes it.
- **Member 1.** Pinned by `LineThatAnEndTagMovesToIsReadAsItIsLaidOut`.
- **Member 7.** Not rebuilt in front, with text in between: no test. Finding 1 lists it as holding, and its line is not changed by a rebuild.
- **Member 4 through the RH8307 fix.** 17-auditor.md, *Failure classes dismissed*, FC-028: phase and entry point share `BuildChanges`; member 3 covers that path.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationMovedLineIndentationTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8307"
scripts/test.sh --project architecture
```

Results: formatter 4 failed, 11 passed; analyzer 2 failed, 75 passed; architecture 368 passed. Only new tests fail.

## Follow-up candidates

_None._
