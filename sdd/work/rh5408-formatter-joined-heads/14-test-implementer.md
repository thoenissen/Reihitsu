Role: test implementer
Commit: <the commit that adds this file; on top of c59a299c>
Verdict: tests written

Repair of the failure in 13. No production code changed.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` (6 rows, parameters unchanged: 97 LF, 150 LF and CRLF accepted; 151 LF and CRLF, 187 LF rejected) | none: it tests a tool (`scripts/README.md`, *The trivia-free measurement*) | `TriviaFreeCommand.ExecuteAsync` on a temporary directory | pass |

**What the test proves.** A `break-missing` gap is accepted when the joined line of the trivia-free output has at most 150 characters, and fails the file when that line is longer. The rejected side needs a construct with two properties: the formatter keeps an author's line break in it, and never breaks it because of the line's length. With a construct that wraps by length, the trivia-free output is wrapped too and no gap arises; `ExecuteAsyncFindsNoGapInAnAuthoredArgumentListWrapOverTheLimit` pins that case.

**Why it failed.** The input was a wrapped tuple type, which FMT-BREAK-100 now joins, so both outputs were equal and no gap was left.

**The new input.** An operator directly in an index, `x[aaa⏎ + bbb] = c;`. FMT-BREAK-101 states both properties: the length does not break the line in front of such an operator, and a line break the author wrote there stays. The expected gap class is `break-missing in AddExpression` instead of `break-missing in TupleType`; every other assertion is unchanged. The helper, its length constant, and the summaries are renamed to match, and the constant shared with the argument-list test is now `FirstPartLength`. No case was dropped.

## Not covered, and why
- The other two conditions of an accepted `break-missing` gap (each of the two lines of the written file fits the limit) had no test on their rejected side before and have none now; the changed formatter behavior does not reach them.
- Other tests, helpers, and texts outside the Formatter, Analyzer, and Core projects: none relies on or describes the old behavior. Searched in every other test project, `scripts/`, and `.github/`: a line break inside a tuple type (raw and escaped `\n`), `delegate*`, a line break between empty array brackets, and the words `tuple`, `TupleType`, and `authored`. The only tuple hits are the test repaired here and `CliMaxLineLengthEndToEndTests.CheckReportsAFileWithAWrappedTupleAtEveryLength`, which uses a tuple value, joined before and after this run.
- `scripts/README.md` and `scripts/trivia-free.sh` name no construct for a kept wrap ("an authored wrap the formatter does not have to make"), so both stay correct and unchanged.
- Seen next to the search, not changed: `src/Reihitsu.Cli/README.MD` line 70 says that tuple types "are not wrapped" because of a line's length, which stays true, and that "a tuple such as `(name, owner)` stands on one line". It does not say that a tuple type is joined as well. Whether it should is for the lead.

## Commands
- `scripts/test.sh --project tooling`: 629 passed, 0 failed, 0 skipped
- `scripts/test.sh --project architecture`: 367 passed, 0 failed
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TriviaFreeCommandAcceptedGapTests"` runs the changed class alone

## Follow-up candidates
_None._
