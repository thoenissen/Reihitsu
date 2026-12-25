Role: test implementer
Commit: c5da67f
Verdict: tests written

Decision 25 only: one test that pins `MaximumNormalizationRounds` above its former value of 16. The production file is unchanged.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DocumentationMovedLineIndentationTests.LongChainOfJoinedElementsWhoseStartTagsSpanLinesIsSettledInOneRun` | FMT-PIPE-004 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |

The fixture is a chain of 17 `<note>` elements with ` and ` in between, each start tag on two lines and each end tag joined.

## Proof that the test is not vacuous

| Limit | Elements | Result of the new test | Observed |
|---|---|---|---|
| 16 (temporary, reverted) | 17 | fails | Under LF, the first 16 end tags are joined and the 17th stays on its own line; the run stops there, before CRLF |
| 64 (as committed) | 17 | passes | - |
| 16 (temporary, reverted) | 16 | passes | A shorter chain proves nothing, so 17 is the smallest length of this shape |

20-implementer.md names 16 chained elements as the length that needed a second run. For this fixture it is 17.

## Not covered, and why

- **The nested shape of 20-implementer.md** (8 levels, one wait each): the same limit in the same loop; the task asks for the smallest test.
- **The limit of 64 itself:** a chain of 70 elements still needs a second run, as 20-implementer.md records. No test asserts it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationMovedLineIndentationTests"
scripts/test.sh --project architecture
```

Results at the committed limit: formatter 16 passed; architecture 368 passed (run with 16 elements in the fixture; only that count changed afterwards).

## Follow-up candidates

_None._
