Role: implementer
Commit: 6103886
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's recorded scope (00-lead.md: coalescing queued input events only, goal 2 dropped). I worked from 00-lead.md, 01-skeptic.md, and 02-test-implementer.md.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Playground/Pages/Home.razor.cs` | `OnInputChanged` is now `async Task`. The first input event is highlighted at once, then the handler yields (`Task.Yield`, i.e. the renderer's dispatcher). Input events that reach the page while that handling is still running only set `_isInputHighlightPending`. After each yield the handler highlights the latest `_input` once, calls `StateHasChanged`, and yields again until nothing is pending. `HighlightInput()` holds the one highlight call that `OnInputChanged` used to make. | PLAY-011, PLAY-014 (latest-text reading, 00-lead.md decision 4) |
| same | `FormatInput` clears `_isInputHighlightPending` after it highlights with marks, so a deferred highlight never runs after a Format and never erases the Format's marks (cell 5). | PLAY-004, PLAY-006, PLAY-008, PLAY-014 |
| same | `ShouldRender` override: the page renders only when `_inputHighlighting` is a different instance from the one it last rendered. Every Format and every highlight creates a new instance, and a Format is the only way the output and the message change. So the only events that skip a render are the coalesced ones, which change only the text area's text, and the extra render when the async handler finishes. Without this, each coalesced event would still rebuild and diff the whole copy, and a single key would render twice. | PLAY-002 (the text area is not written back with an older text) |

Text-area value: Blazor's `@bind` sends `EventFieldInfo`, so the renderer updates the text area's frame to the client's value when the event is dispatched. A skipped render therefore leaves no difference that a later render would write back. Cell 2 pins this for the renders that do happen.

## Policy owners
- `rg -n "ShouldRender|Task.Yield|StateHasChanged|InvokeAsync" src/Reihitsu.Playground`: no owner existed before. The only hits are the new ones in `Home.razor.cs`.
- `rg -n "PlaygroundHighlighter.Highlight\(" src/Reihitsu.Playground`: `Home.FormatInput` (output, and input with marks) and `Home.HighlightInput` (input without marks). The highlighting policy stays in `PlaygroundHighlighter`, which this change does not touch.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 84 insertions(+), 4 deletions(-). No new type, no new public member. Two private fields, one private method, and one `ShouldRender` override were added.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project playground --filter "FullyQualifiedName~Reihitsu.Playground.Test.InputBurstTests|FullyQualifiedName~Reihitsu.Playground.Test.InputBurstHarnessTests"`: Passed 37 of 37.
- `scripts/test.sh --project playground`: Passed 169 of 169 (Release; the same in Debug).
- `scripts/test.sh --project architecture`: Passed 282 of 282.
- Scratch mutation, reverted and not committed: without `_isInputHighlightPending = false` in `FormatInput`, 8 fail (the 2- and 3-event rows of both `FormatPressedDuringABurstMarks…` tests). So the burst tests do reach the coalescing path.
- The tests passed on the unchanged code too (02-test-implementer.md). As FC-017 says, they pin the final state, not the coalescing. The evidence for the coalescing is the measurement below.

## Browser measurement (key-repeat burst, before / after)

**Method.** This follows 01-skeptic.md.
- I published Release with `dotnet publish src/Reihitsu.Playground/Reihitsu.Playground.csproj -c Release -o /tmp/pgm/<before|after>`, where before is `df8bf27` and after is `6103886`.
- I served each build locally and drove it with headless Chrome 158 over CDP from a temporary Node script. All files were outside the repository and are not committed.
- The input is the skeptic's generator. The "1000 lines" text has 1001 lines and 40 565 characters, and the "3000 lines" text has 3001 lines and 122 965 characters. The output pane holds the small example.
- Each key sets `textarea.value` with one more `y` inside `// comment number 60 ` and dispatches one `input` event. This is a synthetic `input` event, not a real key press.

There are two burst shapes:
- **Key repeat:** 30 keys, each timer due 33 ms after the one before, scheduled up front. When the page is busy, keys that are due queue up and run back to back, as OS key repeat does.
- **Back-to-back:** 20 keys, each in its own `setTimeout(0)` task. This is the skeptic's burst.

**Metrics.**
- *lag* is the time from the last key's scheduled time until the copy's `textContent` equals the final text.
- *max key delay* is how late the latest key's handler started against its schedule.
- *copy updates* counts the MutationObserver deliveries on the copy, which is roughly how many renders changed the copy.
- Each burst ran three times, and the final text area value and copy were checked equal to the final text in every run.
- The first set of before numbers came from an earlier script version without the 0 ms burst and the copy-update counter. They agree with the rerun below.

| Input | Burst | Before: lag ms / max key delay ms / copy updates | After: lag ms / max key delay ms / copy updates |
|---|---|---|---|
| 1000 lines | 30 keys @ 33 ms | 15, 18, 26 / 6–15 / 30 | 18, 19, 21 / 5–13 / 30 |
| 1000 lines | 20 keys back to back | 205, 250, 260 / 197–252 / 20 | 111, 115, 126 / 90–105 / 2 |
| 3000 lines | 30 keys @ 33 ms | 162, 199, 238 / 137–232 / 30 | 129, 147, 224 / 111–128 / 22–27 |
| 3000 lines | 20 keys back to back | 607, 702, 730 / 583–707 / 20 | 321, 331, 406 / 262–354 / 2 |

Single keys (20 keys, each timed until the next frame plus a macrotask), median / max in ms:
- 1000 lines: before 40–46 / 57–70, after 36–47 / 48–71.
- 3000 lines: before 94–105 / 139–149, after 93–99 / 141–146.

So a single key shows no regression, and no gain either, as expected.

**Reading.**
- Coalescing happens in the browser. `Task.Yield`'s continuation runs after input tasks that were already queued, so a back-to-back burst of 20 events gives 2 copy updates instead of 20, and its time to catch up is roughly halved at both sizes.
- At a 33 ms key-repeat rate and 1000 lines, this machine builds no backlog at all, even before the change. A key in a burst costs far less than the 40 ms single-key figure, which includes layout and paint. So the change gives **no gain** there.
- At 3000 lines and the same rate, the backlog is small, and the gain is modest: catch-up lag is about 15–20% lower and the worst key delay is lower, with run-to-run spread overlapping.
- The gain grows with the backlog. On a slower machine (the issue reports 93 ms per key at 1000 lines) key repeat would build the back-to-back kind of backlog, but I could not measure that here.

## Disputed tests or scope
- **`ShouldRender`.** This is one override beyond the "async step" the skeptic named. I count it inside the decided scope, because coalescing a queued event without it still rebuilds and diffs the whole copy per event, and it doubles the renders of a single key, since an async handler renders again at completion. It adds no public member. The lead decides if it should be read otherwise.

## Architecture findings
_None._

## Follow-up candidates
1. The measurement suggests that a large share of a single key's 40 ms at 1000 lines (about 95 ms at 3000) is browser layout and paint of the one-element-per-line copy, not .NET work. In the back-to-back burst before the change, each event cost about 10–35 ms without paint. This is input for follow-up candidate 1 of 00-lead.md (profile before prescribing).
