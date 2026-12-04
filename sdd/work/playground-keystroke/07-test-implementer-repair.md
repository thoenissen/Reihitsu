Role: test implementer
Commit: 2fc388c
Verdict: tests written

Repair round 1 for finding #1 of 06-auditor.md (missing test for the side after "Format" of the pending-flag clear). The prompt carried no intended fix, suspected cause, or hoped-for verdict. No production code changed.

## Tests

In `tests/Reihitsu.Playground.Test/InputBurstTests.cs`. "Expected now" is on 2fc388c (production as audited at 03037cf).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InputBurstTests.InputAfterAFormatPressedDuringABurstRemovesEveryMark` (errors, unsupported × 1, 2, 3 events before "Format") | PLAY-004, PLAY-011, PLAY-013, PLAY-014 (FC-003, FC-017) | `Format`, `InputBurst` with "Format" clicked and one more `input` event in the same work item, `Settle`, `AssertCopyMatchesFreshPage` | pass |

Shape of each row: format the other marked source first (`UnsupportedSource` before an errors burst, `MissingSemicolonAndBraceSource` before an unsupported burst), so marks are shown when the burst starts; in one dispatcher work item type the end of the source in `count` events, click "Format" (asserting it set marks), then dispatch one more `input` event with `source + " x"`; settle. Asserted: output is the source unchanged (the Format's output, PLAY-004), message lines are the Format's (PLAY-006's second example or the PLAY-008 example, kept per PLAY-013/PLAY-014), no `.playground-mark` (PLAY-014), and the copy equals a fresh page's highlight of the last text (PLAY-011). Expected values come from the same spec examples the existing burst tests use.

**Mutation check (scratch only).** In a throwaway `git worktree` under `/tmp`, since removed and never committed, I applied the auditor's mutation (`_formatted = true` in `FormatInput`, reset when a handling starts, loop condition `_isInputHighlightPending && !_formatted`) and ran the whole project in Debug: 169 pass, all 6 new rows fail, each on "A change of the text after \"Format\" must remove every mark."

## Scenarios (bug fix)

Not applicable: repair round for a missing characterization test; latency has no requirement (02-test-implementer.md).

## Not covered, and why

- **CRLF variant:** the guard under test is event ordering in `OnInputChanged`/`FormatInput`, which never inspects the text; line endings of the copy are pinned by `BurstShowsTheLastTextAsAFreshPageAndNeverWritesBackAnOlderText` (CRLF rows).
- **Two Formats in one backlog (auditor's scratch `FormatTwiceInBacklogKeepsMarks`):** not named by the finding; the second Format's marks staying is the same before-Format side cells 5 and 6 already pin (`FormatPressedDuringABurst…`, with marks before).
- **Valid source before the post-Format event:** a valid Format sets no marks, so the after-Format event can erase nothing; the copy side is pinned by `FormatPressedDuringABurstFormatsTheLastValidText`.

## Commands

```shell
scripts/test.sh --project playground --filter "FullyQualifiedName~Reihitsu.Playground.Test.InputBurstTests.InputAfterAFormatPressedDuringABurstRemovesEveryMark"
scripts/test.sh --project playground
```

Both pass (175 of 175 in the project); `scripts/test.sh --project architecture` passes (282 of 282).

## Follow-up candidates

_None._
