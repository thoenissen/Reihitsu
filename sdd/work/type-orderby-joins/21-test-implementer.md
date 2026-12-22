Role: test implementer
Commit: 097389a
Verdict: tests written

Repair round 3: decision 14 and finding 5 of `19-auditor.md`. Production code is untouched. All new tests pass on this commit, because the behavior exists already. They were not run on `main`.

## thoenissen/Reihitsu#2105

### Tests

All three are in `RH5403StatementMustNotBeOnSingleLineHeaderTests`, each on LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnAttributedLocalFunctionInAnOrdering` (decision 14) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyFixJoinsAnIndexListInTheHeaderWithAOneLineElementThatFormattingWouldBreak` (finding 5) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-014 | as above | pass |
| `VerifyFixKeepsAnIndexListInTheHeaderWithAnElementWrittenOverSeveralLines` (finding 5, other side) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-014 | as above | pass |

The first test takes its expected value from decision 14; the spec author writes the sentence in FMT-PIPE-035 at the same time.

### Not covered, and why

- The same ordering without the attribute list, which joins: pinned by the lambda row of `VerifyFixJoinsAnOrderByClauseInTheHeaderWithAOneLineOrderingThatFormattingWouldBreak`.
- An index list with an attributed local function: decision 14 asks for one test. `19-auditor.md` ran this shape and reports the same result; no test pins it.
- The other fixes under SHARED-FIX-013: `19-auditor.md` reports the same result for them.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests"
scripts/test.sh --project architecture
```

Results: 70 and 331 passed; none failed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

Nothing to do.
