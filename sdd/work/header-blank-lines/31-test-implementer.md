Role: test implementer
Commit: 167036b4 (tests; spec as of ed8d3e5f, production code as of f03f6ee8)
Verdict: tests written

Repair round 2, finding 4 (decision 22): the example that `ed8d3e5f` adds to SHARED-DIAG-010. No existing test pinned it: no test of either rule had a comment next to text the parser skips.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5020….SpecExampleCommentBelowSkippedTextIsReported` (new, 1 case: LF and CRLF, every documentation mode) | SHARED-DIAG-010, RH5020-001, RH5020-005 | `VerifyCodeFixInEveryDocumentationMode` | passes |
| `RH8303….SpecExampleDocumentationBelowSkippedTextIsReported` (new, 2 cases: LF and CRLF) | SHARED-DIAG-010, RH8303-001, RH8303-005 | `VerifyCodeFixWithEndOfLine` | passes |

Each test holds the whole input of the example, so it also shows that the rule does not report the other rule's comment. The fixed text shows that the blank line ends the report. The two rule classes: 106 passed, 0 failed. `Reihitsu.ArchitectureTests`: 375 passed.

## Scenarios (bug fix)

_None._ Not a bug-fix lane.

## Not covered, and why

- **"The formatter leaves the input unchanged":** `SkippedTextBlankLineTests.CommentOnItsOwnLineNextToSkippedTextGetsNoBlankLine` pins it by shape: the `//` comment behind the using block and between two classes, and the `///` comment behind the using block. No row has the `///` comment between two classes; `26-spec-author.md` ran the formatter on the whole example.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Analyzer.Test.Formatting.RH5020|FullyQualifiedName~Analyzer.Test.Formatting.RH8303"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
