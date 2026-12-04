Role: test implementer
Commit: 1b5e57c
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. No requirement covers latency (01-skeptic.md, *Premise*), so no test can reproduce the issue: every test below is a characterization test that passes on the unchanged code and pins the final state of the page under a burst of input events (cells 2–8 of 01-skeptic.md). Per FC-017, none of them shows that coalescing happens; the evidence for that is the browser measurement the lead assigned to the implementer.

## Tests

All in `tests/Reihitsu.Playground.Test`. "Expected now" is on the unchanged code at 1b5e57c.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InputBurstHarnessTests.BurstDispatchesEveryEventBeforeDeferredWorkRuns` | FC-033 (harness self-test) | `InputBurst`, `Settle` on the test-only `DeferredInputProbe` | pass |
| `InputBurstHarnessTests.TypeWaitsForDeferredWork` | FC-033 (harness self-test) | `Type` on `DeferredInputProbe` | pass |
| `InputBurstTests.BurstShowsTheLastTextAsAFreshPageAndNeverWritesBackAnOlderText` (2, 3, 5 events × LF, CRLF) — cell 2 | PLAY-002, PLAY-011 | `InputBurst`, `Settle` | pass |
| `InputBurstTests.BurstDoesNotChangeTheOutput` (2, 3 events) — cell 7 | PLAY-004 | `InputBurst`, `Settle` | pass |
| `InputBurstTests.BurstAfterAFormatThatSetMarksRemovesEveryMark` (errors, unsupported × 2, 3 events) — cell 3 | PLAY-013, PLAY-014 | `Format`, `InputBurst`, `Settle` | pass |
| `InputBurstTests.BurstThatEndsInTheFormattedTextStillRemovesEveryMark` (errors, unsupported × 2, 3 events) — cell 4 | PLAY-013, PLAY-014 | `Format`, `InputBurst`, `Settle` | pass |
| `InputBurstTests.FormatPressedDuringABurstMarksTheErrorsOfTheLastText` (1, 2, 3 events × marks before or not) — cell 5 | PLAY-004, PLAY-006, PLAY-014 | `InputBurst` with "Format" clicked in the same work item, `Settle` | pass |
| `InputBurstTests.FormatPressedDuringABurstMarksTheUnsupportedShapeOfTheLastText` (1, 2, 3 events × marks before or not) — cell 5 | PLAY-004, PLAY-008, PLAY-014 | same | pass |
| `InputBurstTests.FormatPressedDuringABurstFormatsTheLastValidText` (1, 2, 3 events × marks before or not) — cell 6 | PLAY-004, PLAY-006, PLAY-011, PLAY-014 | same | pass |
| `InputBurstTests.NullCharacterTypedWithinABurstIsKeptInTheCopy` — cell 8 | PLAY-010 | `InputBurst`, `Settle`, `PlaygroundBrowserDocument` | pass |

Expected values come from the spec examples and the existing tests that pin them: PLAY-003's formatted example, PLAY-006's second example (message lines and marks `58:}`, `59:`), the PLAY-008 example (message line and mark `41:/* c */`), and for the copy the fresh highlighting `PlaygroundHighlighter.Highlight(text, [])`, the oracle `IncrementalHighlightingTests` already uses.

**The harness (`PlaygroundMarkup.cs`).**
- `InputBurst(page, texts, afterBurst)` dispatches one `input` event per text inside a single `page.InvokeAsync` work item, so every event reaches the page before any work a handler deferred to the renderer's dispatcher runs; `afterBurst` runs in the same work item (the Format-while-pending cells click "Format" there). It returns, per event, the text area's `value`, the output text, and `RenderCount`. `InputBurstHarnessTests` proves on a probe component that defers behind `Task.Yield` that no deferred work runs during the burst and all of it runs after `Settle`.
- `Settle(page)` queues 8 empty work items on the dispatcher, one after the other, and waits for each.
- `Type(page, text)` is one `input` event followed by `Settle`. `PlaygroundMarkup.Format` now types through `Type` and settles after the click.
- The render assertion of cell 2 does not assume the page renders after every event: for each event after which `RenderCount` grew, the rendered `value` must be that event's text, at least one event must have rendered, and after `Settle` the value must be the last text.

**Contract the harness assumes.** Deferred work is scheduled on the renderer's dispatcher (`await Task.Yield()`, `InvokeAsync`, or similar) and needs at most 8 queued rounds to finish. A timer-based debounce (`Task.Delay(n)`) or deferral through JS interop is not waited for by `Settle`; such a design would need the harness changed through the lead, not the assertions.

**Existing tests changed (no assertion changed).** Every `page.Find("#playground-input").Input(text)` in `ErrorMarkTests`, `HighlightingTests`, `HomePageTests`, `IncrementalHighlightingTests`, `InputHighlightingTests`, and `NullCharacterTests` (40 call sites) now goes through `PlaygroundMarkup.Type(page, text)`, so each assertion after a single event reads the page once deferred work has finished. This is a determinism guard: in one scratch run (below) the unconverted tests also passed against a deferring implementation, so a failure without it was not observed, only the race is closed.

**Mutation check (scratch only).** In a throwaway `git worktree` under `/tmp`, since removed and never committed, I replaced `OnInputChanged` with four coalescing variants (`await Task.Yield()`, one pending highlight at a time) and ran the whole project in Debug with analyzers off:

| Variant | Result |
|---|---|
| Pending highlight dropped when "Format" ran in between | all 169 pass |
| Pending highlight still runs after "Format" | 12 fail: every row of both `FormatPressedDuringABurstMarks…` tests |
| Highlight skipped when the text equals the last formatted or highlighted text | 4 fail: every row of `BurstThatEndsInTheFormattedTextStillRemovesEveryMark` |
| Deferred work writes the burst's first text back into `_input` | 15 fail: all of cell 2 (LF and CRLF), cells 3 and 4, and the null-character burst |

The same check with the unconverted test files against the first variant: 132 of 132 passed.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Burst of 2/3/5 input events, then settle | LF, CRLF | Playground page (bUnit) | not reproduced | copy equals a fresh page's, value equals the last text; as expected |
| Burst after marks, ending in new or original text | LF | Playground page | not reproduced | no marks, message unchanged; as expected |
| "Format" pressed while a burst is pending | LF | Playground page | not reproduced | output, message, marks of the last text; as expected |

Nothing is reproduced because the issue reports latency, which no requirement covers and no deterministic test measures (01-skeptic.md).

## Not covered, and why

- **Cell 1 (one event, no marks):** pinned by `IncrementalHighlightingTests.TypingCharacterByCharacterMatchesAFreshPageAfterEveryKey` and the other `IncrementalHighlightingTests`, now run through `Type`.
- **A burst of one event, ending in a new text after marks (cells 3 and 4 for one event):** pinned by `ErrorMarkTests.SpecExampleMarksDisappearAtTheFirstEditAndComeBackWithTheNextFormat` and `MarkOfAnUnsupportedShapeDisappearsAtTheFirstEdit`. One event cannot end in the text it started from.
- **Change 2 (output pane out of typing renders):** dropped by the lead (00-lead.md, decision 1), so its inputs get no tests.
- **That coalescing happens, and how many highlights a burst costs:** not asserted (FC-017). A render-count or highlight-count assertion would pin an internal design, and the gain is browser scheduling, which the implementer's browser measurement shows.
- **Failure classes:** FC-033 is addressed by the harness and its self-test; FC-017 is named above; FC-003 by bursts of 1, 2, and 3 or more events (and 5 for cell 2); FC-016 is covered by the Format-while-pending cells (`FormatInput`) and by the existing load tests (`HomePageTests.PageOpensWithTheFormattedExample`, `OnInitialized`). FC-031 (stale XML docs) is the auditor's to check against the implementer's diff and cannot be tested. The other classes are about Roslyn rewrites, formatter phases, and code fixes, none of which the change reaches. No catalog matrix applies by its condition. By analogy, *Picking the last element* is covered by the 1/2/3+ event counts, with the final text always different from the middle ones.
- **Generated and hidden-code inputs under a burst:** they set no marks (PLAY-014), so a pending highlight cannot erase anything they set. The output and message after their Format are pinned by `HomePageTests`, and they take the same `FormatInput` path as the cells above.

## Commands

```shell
scripts/test.sh --project playground --filter "FullyQualifiedName~Reihitsu.Playground.Test.InputBurstTests|FullyQualifiedName~Reihitsu.Playground.Test.InputBurstHarnessTests"
scripts/test.sh --project playground
```

Both pass on 1b5e57c plus this commit (169 of 169 in the project). `scripts/test.sh --project architecture` passes too (282 of 282).

## Follow-up candidates

_None._
