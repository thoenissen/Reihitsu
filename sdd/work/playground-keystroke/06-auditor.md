Role: auditor
Commit: 03037cf15cec565b119197fe9cc23ac6c7a4d7f0
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head 03037cf (checked out, clean tree). `origin/main` and `git ls-remote origin refs/heads/main` are both 5b674b595f7ec09cf16f9014c274c255901e931e, which is an ancestor of the head. The diff against it is what the handovers describe: `src/Reihitsu.Playground/Pages/Home.razor.cs` (+84/-4), the new `InputBurstTests`, `InputBurstHarnessTests`, and `DeferredInputProbe`, the `PlaygroundMarkup` harness (`Type`, `Settle`, `InputBurst`), the conversion of 40 `Input(...)` calls to `PlaygroundMarkup.Type` with no assertion changed, and `sdd/work/playground-keystroke/`. `scripts/lane-check.sh bug-fix`: confirmed.

Counterparts opened outside the diff: `Pages/Home.razor` (the `@bind`/`@bind:after` and the panes), `PlaygroundHighlighter.Highlight` (whether it can return `previous`), `PlaygroundHighlightedLine` and `CreateContent` (FC-031 candidates from 01-skeptic.md), and `sdd/specs/playground/playground.md` (PLAY-002, PLAY-004, PLAY-011, PLAY-013, PLAY-014).

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Playground.Test/InputBurstTests.cs` (missing cell); guarded code `Home.FormatInput` (`_isInputHighlightPending = false`) and the `while (_isInputHighlightPending)` loop of `Home.OnInputChanged` | FC-003, FC-017 | – | new mechanism | The change makes one deferred handling span a "Format" click: `FormatInput` clears the pending flag but leaves `_isInputHighlightingDeferred` set, so an input event that arrives after the Format and before the handling's next continuation only sets the flag again, and the loop must still serve it. Only the side *before* the Format is tested (cells 5 and 6: burst, then Format, then settle). The side *after* it — burst, Format, one more input event, then settle — has no test. The code holds there today (scratch test below: marks gone, copy equals a fresh page of the last text, output and message stay those of the Format, for 1, 2, and 3 events before the Format). But a scratch mutation in which a Format ends the deferred handling (the loop also stops once a Format ran) passes all 169 committed playground tests and fails only that scratch test. Under that mutation the page shows, after `Bad` + Format + typing ` x`, the copy of the old text with the Format's marks still on it while the text area shows the new text, until the next key: a break of PLAY-011 (colours follow the text) and PLAY-014 (marks disappear at the first change). | Add a characterization test: Format input with syntax errors (`MissingSemicolonAndBraceSource`), then in one `page.InvokeAsync` work item dispatch 1 and 2+ input events, click "Format", dispatch one more input event with a new text; `Settle`. Assert no `.playground-mark`, the copy equals a fresh page of the last text (`AssertCopyMatchesFreshPage`), the output is the Format's output, and the message lines are the Format's. Owner: test implementer; no production change. |

Evidence for #1: in a throwaway `git worktree` under `/tmp` (removed, nothing committed), a scratch test `InputAfterFormatWithinBacklogRemovesMarks(1|2|3)` and `FormatTwiceInBacklogKeepsMarks` passed on 03037cf (`scripts/test.sh --project playground --configuration Debug`, analyzer diagnostics suppressed in the scratch files only: 4 of 4). With the mutation (`_formatted = true` in `FormatInput`, reset when a handling starts, loop condition `_isInputHighlightPending && !_formatted`): 170 of 173 passed — every committed test plus `FormatTwiceInBacklogKeepsMarks` — and the three `InputAfterFormatWithinBacklogRemovesMarks` rows failed.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether an input event is highlighted at once or left to the running handling (`_isInputHighlightingDeferred`) | Set before the first `HighlightInput`, cleared in `finally` after the last `Task.Yield` returns with nothing pending | The loop condition `_isInputHighlightPending` | Agree: an event that arrives during any yield sets the flag and the loop re-checks after every yield; the flag is cleared synchronously after the final check, so no event falls between "loop exited" and "deferred cleared". An exception in `HighlightInput` still clears it (`finally`) | holds |
| Whether a pending highlight still runs after a Format (`_isInputHighlightPending = false` in `FormatInput`) | Events before the Format within the handling | Events after the Format within the same handling set the flag again and are served by the loop | Agree in the code (traced and scratch-tested); the after-Format side is untested | holds; test gap is #1 |
| Whether the page renders (`ShouldRender`: `_inputHighlighting` is another instance than the last rendered one) | Reference identity of `_inputHighlighting` | Every state change that must render: `FormatInput` (output, message, marks) and `HighlightInput` both assign `PlaygroundHighlighter.Highlight(...)`, which returns a new `PlaygroundHighlighting` on every path (lines 112 and 120). A coalesced event changes only `_input`; Blazor's `EventFieldInfo` already moved the text area's frame value to the client's, so a skipped render leaves no difference to write back later. The first render bypasses `ShouldRender` (`_hasNeverRendered`), so `_renderedInputHighlighting` stays `null` until the next render: one possibly redundant render, harmless | Agree | holds (see *Hints* on the implicit contract) |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Render suppression | `rg -n "ShouldRender\|StateHasChanged\|Task.Yield\|InvokeAsync" src/Reihitsu.Playground`: only `Home.ShouldRender`, `Home.OnInputChanged` | one owner |
| Highlighting of the input | `rg -n "PlaygroundHighlighter.Highlight\(" src/Reihitsu.Playground`: `Home.FormatInput` (output; input with marks) and `Home.HighlightInput` (input without marks); the colouring policy stays in `PlaygroundHighlighter` | one owner per decision; unchanged |
| "Input highlighting follows the latest text" state (`_isInputHighlightPending`) | Written in `OnInputChanged` (set/clear) and `FormatInput` (clear) | Two writers of one flag by design: each is a place that colours the latest text. No private copy |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `InputBurstHarnessTests.BurstDispatchesEveryEventBeforeDeferredWorkRuns` | Every burst event reaches the component before any `Task.Yield` continuation runs; `Settle` runs them all | `Processed` non-empty during the burst, or not `abc ×3` after `Settle` | `DeferredInputProbe` | adequate; closes FC-033 for the burst harness |
| `InputBurstHarnessTests.TypeWaitsForDeferredWork` | `Type` waits for deferred work | `Processed` empty after `Type` | same | adequate |
| `BurstShowsTheLastTextAsAFreshPageAndNeverWritesBackAnOlderText` (2/3/5 × LF/CRLF) | Every render during a burst writes the latest received text; final copy equals a fresh page's | A render with an older `value`; copy `InnerHtml` differs from a fresh highlight | `InputBurst`, `Settle`, `AssertCopyMatchesFreshPage` (exact `InnerHtml`) | adequate; the write-back check is conditional on renders but asserts at least one rendered event, so not vacuous. It reads the render tree's `value`, the same tree the browser diff uses |
| `BurstDoesNotChangeTheOutput` (2/3) | PLAY-004 during and after a burst | Output text changes, a message appears | `InputBurst`, `Settle` | adequate |
| `BurstAfterAFormatThatSetMarksRemovesEveryMark`, `BurstThatEndsInTheFormattedTextStillRemovesEveryMark` | PLAY-014 removal at a change, including a net-zero change; PLAY-013 message kept | A mark left; message changed; copy differs from fresh | `Format`, `InputBurst`, `Settle` | adequate; mutation-checked by 02-test-implementer.md |
| `FormatPressedDuringABurst…` (three tests, 1/2/3 events × marks before) | A Format inside the backlog wins over the pending highlight | Marks erased after `Settle`; output/message of an older text | `InputBurst` with click, `Settle` | adequate for the before-Format side; the after-Format side is #1 |
| `NullCharacterTypedWithinABurstIsKeptInTheCopy` | PLAY-010 under coalescing | Code units of the browser-parsed copy differ | `PlaygroundBrowserDocument` | adequate |
| 40 converted `Type` call sites | Unchanged assertions read the page after deferred work | – | `Type` | no assertion changed (diff of all six files is call-site only) |

No test asserts that coalescing happens or how many renders a key costs; that is FC-017-acknowledged in 02 and 03, and the browser measurement in 03-implementer.md is the evidence. The test implementer's mutation table and the implementer's `FormatInput` mutation show the burst tests reach the coalescing path.

## Visible output

No expected value of an existing test changed. Every expected value the new tests add comes from an unchanged requirement or an existing test: PLAY-003's formatted example, PLAY-006's second example (`playground.md` line 94; `MessageBoxTests`, `ErrorListTests`), the PLAY-008 example message (`playground.md` line 122; `HomePageTests`, `MessageBoxTests`), the marks `58:}`, `59:` and `41:/* c */` (`ErrorMarkTests`), and the fresh-highlight oracle `IncrementalHighlightingTests` uses. No rule page changed. Transient frames during a drained backlog are decision 4 of `00-lead.md`; no final page state differs.

## Failure classes dismissed

- FC-001, FC-002: traced under *Guard scope*; the three guards cover the decisions they protect.
- FC-003: the boundary cells of event count (1, 2, 3+, 5) are covered; the after-Format side of the pending-flag clear is not (#1).
- FC-004, FC-005, FC-019, FC-020, FC-021: no token, gap, trivia, or directive is edited; the change is page event handling.
- FC-006, FC-022 to FC-029, FC-036: no rewrite of C#, no Roslyn node handled, no formatter call changed.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code fix.
- FC-010, FC-011, FC-012, FC-013, FC-014: no formatter phase. FC-011 by analogy (a loop until stable): the `while` loop ends because each iteration clears the flag and only a new event, which is finite, sets it again.
- FC-015: one owner per policy (*Policy ownership*).
- FC-016: sibling paths that set `_inputHighlighting`: `FormatInput` (Format, `OnInitialized`) and `HighlightInput`; both covered.
- FC-017: see *Assertion adequacy*; the only weak spot is #1.
- FC-031: `OnInputChanged`, `HighlightInput`, `FormatInput`, the three new fields, and the `ShouldRender` comment describe the new code. `PlaygroundHighlightedLine`'s and `CreateContent`'s "only the lines an edit changes are replaced" still hold for a coalesced edit. No `TODO`, no tracker number in the changed files.
- FC-032: no project result reused across a compiled change; the cleaner's Release build is on the final production commit (6103886 precedes dfabc5b).
- FC-033: addressed by `InputBurst` inside one dispatcher work item and its self-test.
- FC-034, FC-035: no reproduction (latency has no requirement); expected values come from the spec, not from the patched code.
- FC-037: no text-only claim.
- FC-038 to FC-044: no unsupported shape declared or checked; no computed result modelled.
- Matrices: none applies by its condition; *Picking the last element* by analogy is covered by bursts of 1, 2, 3+ with distinct middle texts.

Check 11 (cost of special cases): not applicable. The coalescing serves every backlog, not a rare input class, and `sdd/policy.md`'s refusal options concern code fixes and the formatter. Decision 6 keeps it on the recorded measurement.

## Architecture findings

_None._

## Hints

1. `Home.ShouldRender` infers "the output, the message, or the copy changed" from the reference identity of `_inputHighlighting`. That rests on an unstated postcondition of `PlaygroundHighlighter.Highlight` (it never returns `previous`). An optimization that returned `previous` for an unchanged text and no marks would stop a Format of typed valid text from rendering its output. `HomePageTests.OutputChangesOnlyWhenFormatIsPressed` pins that path (type, Format, assert output), so the coupling is enforced and this is not a finding. If the owner touches the area anyway, stating "a new instance on every call" in `Highlight`'s `<returns>` would make the contract visible at the producer.
2. The `_isInputHighlightingDeferred` summary ("an input event is being handled whose highlighting waits behind input events queued meanwhile") reads as if the first event's highlighting waits; it runs at once and only later changes wait. Accurate enough not to be a finding.

## Follow-up candidates

_None_ beyond the three already in `00-lead.md`.
