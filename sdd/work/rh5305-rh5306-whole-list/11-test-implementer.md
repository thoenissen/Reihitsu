Role: test implementer
Commit: 363eade
Verdict: tests written

Repair round 1, the missing tests of 10-spec-author.md. No intended fix, cause, or hoped-for verdict was in the prompt.

## Tests

All in the two `…WholeListTests` classes under `tests/Reihitsu.Analyzer.Test/Formatting/`, with `VerifyCodeFixWithEndOfLine`, LF and CRLF. "RH530x-004" is the class's own requirement.

| Test | Requirement / failure class | Rule | Expected now |
|---|---|---|---|
| `ListInATupleIsWrittenOnOneLine` | RH530x-004, FMT-BREAK-100 | both | green |
| `ListWithACommentInATupleGetsOneElementPerLine` | RH530x-004, FMT-BREAK-100 | both | green |
| `ListWithAOneLineLambdaBlockInATupleIsWrittenOnOneLine` | RH5305-004, FMT-BREAK-100 | RH5305 | green |
| `ListInALambdaBlockInATupleGetsOneElementPerLine` | RH530x-004, FMT-BREAK-100 | both | green |
| `ListInAForHeaderIsWrittenOnOneLine` | RH530x-004, FMT-BREAK-099 | both | green |
| `ListWithACommentInAForHeaderGetsOneElementPerLine` | RH530x-004, FMT-BREAK-099 | both | green |
| `ListInALambdaBlockInAForHeaderGetsOneElementPerLine` | RH530x-004, FMT-BREAK-099 | both | green |

They are green on their first run because the code of this branch already does what the clarified requirements state; none was seen failing. The expected values come from the examples of RH5305-004 and RH5306-004. For the comment and the lambda block in a `for` header, which have no example, they follow from the normative sentence, laid out like the tuple examples.

## Not covered, and why

- **The object initializer and the switch expression as braces between:** the same joined-construct fact of FMT-PIPE-024 as the lambda block, which the formatter owns; one kind is tested per place.
- **A line break a join removes inside an element:** already required before this run, and not on the worklist.
- **SHARED-FIX-019 with the rule turned off:** `NoFixIsOfferedWhereTheRuleOfTheCommentIsTurnedOff` pins it for both rules.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~CorrectlyWholeListTests"
scripts/test.sh --project architecture
```

Results: 230 passed, 0 failed; 368 passed, 0 failed.

## Follow-up candidates

_None._
