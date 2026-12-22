# Test implementer — wrap-remaining-constructs, corrections

Role: test implementer
Commit: the commit that adds this file
Verdict: tests written; one test outside the worklist hangs on the production code (see *Finding*)

I checked every dispute against the requirements. All eleven cases were wrong in the tests; none is left red. No prompt carried an intended fix. Paths are below `tests/`.

## Issue thoenissen/Reihitsu#2229

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Dispute 1: `WrapByWidthListTests.BaseListBehindAParameterListBreaksAfterIt`, row "Base list that is still too long" | FMT-BREAK-096, 081, 087 | `AssertRuleResult` | passes. The line had 40 characters; one more in a name gives 41 |
| Dispute 2: `ForHeaderLayoutTests.PartOfAHeaderBreaksWhenItsLineIsStillTooLong`, row "Pattern chain in the condition" | FMT-BREAK-099, 079 | `AssertRuleResult` | passes. One more digit gives 41 |
| Dispute 3: `WrapByWidthListTests.BaseListBreaksBetweenItsBaseTypes`, row "Constraint behind the base list" | FMT-BREAK-096 | `AssertRuleResult` | passes. FMT-BREAK-023 puts the clause on its own line, so the base list has to be too long without it: 41 characters now |
| The same method, new row "Constraint behind a base list that fits on its line" | FMT-BREAK-096; FC-003 | `AssertRuleResult` | passes. 40 characters, the base list stays |
| Dispute 4: `ForHeaderLayoutTests.CommentWithoutALineBreakKeepsTheHeaderOnOneLine` | FMT-BREAK-099 | `AssertRuleResult` | passes. The comment counts (FMT-BREAK-078), so `var` is gone: 39 characters |
| Dispute 5: helper `LengthWrappedForHeaders`; four cases of `ForHeaderLayoutTests` | FMT-PIPE-027, FMT-BREAK-099 | `PhaseStabilityCheck` | pass. The phase writes joins without spaces (FMT-BREAK-031); the helper now measures the line after the spacing phase |
| `PhaseStabilityCheckTests.JoinOfAForHeaderIsAcceptedOnlyWhenItsLineIsTooLong`, three new rows with the separators the phase writes | FMT-PIPE-027; FC-003 | constructed changes | pass: 41 characters with spaces accepted, 40 refused, and 40 refused where a joined gap gets no space |
| `WrapByWidthListTests.ArrayRowOverSeveralLinesKeepsItsLineBreaksWhileItsLinesFit` (new, 4 rows) | FMT-BREAK-095, 077, 046 | `AssertRuleResult` | passes: the row's longest line has 40 or 41 characters; the row stands last, first, and between other rows |

### Not covered, and why

The array-row test was never red: the sentence describes what the implementation already does.

### Commands

See *Whole run*.

### Follow-up candidates

_None._

## Issue thoenissen/Reihitsu#2230

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Dispute 6: `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit`, rows 151 LF, 151 CRLF, 187 | tool, no tag | `TriviaFreeCommand` | pass. All six rows wrap a tuple type now, which never breaks because of its length and keeps an authored break (FMT-BREAK-097) |
| `ReihitsuFormatterLayoutOnlyModeTests.TupleAndForHeaderThatCannotStandOnOneLineKeepTheirLineBreaksInsideAPart` (new) | FMT-PIPE-035, FMT-BREAK-099, 100 | `FormatNodeInDocumentAsync`, two passes, LF and CRLF | passes |
| `ReihitsuFormatterLayoutOnlyModeTests.OtherLineBreaksOfATupleAndAForHeaderInsideAPartAreJoined` (new) | FMT-PIPE-035, FMT-BREAK-099, 100 | as above | passes; the other side, which joins |

I watched the first of the two fail in a throwaway worktree without the new block in `KeptParts`: the blank line in the tuple's gap is lost. A first version without a blank line in that gap passed there, so only the blank line shows the difference. The second test passes with and without the block.

### Not covered, and why

_None._

### Commands

See *Whole run*.

### Follow-up candidates

_None._

## Whole run

### Finding: deep nesting makes the wrap by width very slow

`TraceScriptDeepNestingTests.TraceReportsADeeplyNestedFileTheSameWayUnderEveryStackSize` (nesting 6400 and 1600) does not finish. The full tooling run was aborted after 10 idle minutes, and the class alone had not finished after 7 minutes. I did not change the test.

Time of the Release CLI with `--check` on the test's fixture, one run each, process start included:

| Nesting | `origin/main`, 150 | this branch, 150 | `origin/main`, no limit | this branch, no limit |
|---|---|---|---|---|
| 50 | 0.4 s | 1.2 s | 0.4 s | 0.3 s |
| 100 | 0.4 s | 2.9 s | 0.5 s | 0.5 s |
| 200 | 0.5 s | 6.0 s | 0.4 s | 0.6 s |
| 400 | 0.6 s | 21.1 s | 0.5 s | 0.5 s |

- The slowdown appears only with a maximum line length (FC-046).
- `08-implementer.md` reports 3 failed and 572 passed for the whole tooling project. A trace process started during that run (22:25:41 UTC) was still running at 23:34 UTC, so the test did not finish there either.
- That trace is still running: PIDs 29138 and 29210. I did not start it, so I did not stop it. It takes one core and will disturb cost tests.

### Commands and results

- `scripts/build.sh`: 0 warnings, 0 errors.
- `scripts/test.sh --no-build --project formatter`: 12751 passed, 0 failed. This was before the four array rows; `WrapByWidthListTests` with them: 46 passed.
- `scripts/test.sh --no-build --project tooling`: aborted as above; 627 passed, 0 failed until then.
- The same with `--filter "FullyQualifiedName!~TraceScriptDeepNestingTests"`: complete, 0 failed.
- `scripts/test.sh --no-build --project architecture`: 367 passed, 0 failed, on the final tree.
- The self-hosting tests were not run.

### Formatting

`PhaseStabilityCheckTests` and `TriviaFreeCommandAcceptedGapTests` keep lines over 150 characters for the later rewrite step. The other four files need no formatting.
