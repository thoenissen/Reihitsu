Role: skeptic
Commit: 002c01f2c5e66110dbde4e9ff6e86eafaa1313e2
Verdict: proceed narrower

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's two numbered changes are a prescribed solution from an `agent-filed` issue, and this handover challenges them as proposals.

## Premise

**What the issue is.** This is a latency report. No requirement covers latency. PLAY-011 asks only that the input's colours follow its text "on every change", and PLAY-004, PLAY-010, and PLAY-014 decide what the page shows, not how fast it shows it. So the code differs from no spec, and no reproduction test can fail today. The run's tests are characterization tests: they pin the unchanged output under the new event handling. The lane stays `bug-fix` only because the diff is production code without a change doc, and no change doc is needed because no visible output changes.

**Caller.** The Playground page itself (`Home`) reaches the case. A user pastes or types about 1000 lines into `#playground-input`, and every `input` event runs `Home.OnInputChanged`, then `PlaygroundHighlighter.Highlight(_input, [], _inputHighlighting)`, then a render of `Home`.

**What the code does per input event.** Each claim below was checked against the code at this commit.
- `@bind="_input" @bind:event="oninput"` (`Home.razor`) passes the whole value on every event, and the render writes the bound `value` back. **Confirmed.**
- `Highlight` copies the whole category list of the earlier text. `ClassifyChanged` builds a new list, and `AddPreviousCategories` copies every reused span. **Confirmed.**
- `RenderChangedLines` reuses the line objects but sums `previousLines` twice and rebuilds the list. `GetChange` scans the common suffix in a scalar loop. **Confirmed, and these are further whole-text steps the issue does not name.**
- `CreateContent` emits one keyed `span` element for every line. **Confirmed.**
- `Home` renders `@_outputContent` on every render, so the output pane's fragment is rebuilt and diffed for every output line on every keystroke. **Confirmed.**
- `OnInputChanged` is synchronous. Every queued event is therefore processed in full, and a burst of N events costs N highlights. **Confirmed.**

**What I measured.** I published a Release build (`dotnet publish src/Reihitsu.Playground/Reihitsu.Playground.csproj -c Release -o /tmp/...`, the command `deploy-pages.yml` uses, without AOT) and served it locally. I drove it with headless Chrome 158 over the Chrome DevTools Protocol from a temporary Node script. All files were outside the repository and have been deleted.

Each "key" sets `textarea.value` with one `x` inserted inside a line comment and dispatches one `input` event. A key is timed from dispatch until after the next animation frame plus a macrotask. This is a synthetic `input` event, not a real key press: Blazor reads only `input` and `target.value`, but keydown handling and the textarea's own update are not counted.

The input generator, with `i` running from 0 to blocks−1, is:

```text
public class Calculator{i} : ICalculator, IDisposable // type {i}
{
    public int Add(int first, int second) => first + second + {i};
    public void Dispose() { System.Console.WriteLine("disposing {i}"); }
    public int AddMany(int first, int second, int third)
    {
        return first + second + third; // comment number {i} here
    }
    private readonly string _name = "a value for instance {i} ok";
}
```

Keys go into `// comment number 50 ` (or `// comment number 60 ` for the burst), so the text keeps parsing. "Output small" means before Format: the output pane holds the 7-line example. "Output large" means after Format: the output pane holds 1600 or 4800 lines.

| Input | Output pane | Key, median / max (ms) | Notes |
|---|---|---|---|
| 300 lines | small | 19 / 23 | |
| 300 lines | large (301 lines, unchanged input with errors) | 19–20 / 30 | |
| 1000 lines, 40 540 chars | small | 35–40 / 54–72 | two runs |
| 1000 lines | large, 1600 lines | 37–43 / 46–76 | two runs, two series each |
| 3000 lines, 122 940 chars | small | 115 / 166 | |
| 3000 lines | large, 4800 lines | 115–120 / 169–204 | |
| 1000 lines | burst | 20 events back to back, each in its own task: 567–672 ms in total, about 30 ms each | |
| 1000 lines | Format | 2.5–2.8 s; 7.3 s at 3000 lines | |

The first key after Format took 21–33 ms in the dispatch part, against a median of 15–17 ms for the other keys.

I also took a CPU profile of 20 keys at 3000 lines, before Format: 859 ms busy in total. About 75% was WebAssembly (the .NET code: highlighting, render-tree build, and diff), about 4% was `blazor.js`, and garbage collection was under 1%.

**What follows from the measurements.**
1. The scaling claim holds. Per-key cost grows about linearly with the text: about 19, 37, and 115 ms at 300, 1000, and 3000 lines.
2. The output pane is a small share. With the same input in the same session, an output pane of 1600 or 4800 lines adds 0 to about 6 ms per key, against 35–43 ms or about 115 ms. That is within run-to-run noise. Change 2 of the issue removes only this share.
3. A single key costs the same with or without coalescing. Change 1 shortens only a backlog of queued events, such as key repeat once a key costs more than the repeat interval. The issue's own figures give 93 ms per key against a typical repeat interval of about 33 ms, and the 3000-line row here exceeds it too.
4. The issue's absolute numbers do not carry over between machines. Here, at 1000 lines and 40 540 characters, the maximum per key is already 46–76 ms before any change. The issue reports 126 ms on its machine. The "Done when" threshold therefore depends on the machine (see *Issue goals*).
5. The issue names Playwright's `fill` as a burst source. I did not verify how many `input` events `fill` dispatches, so that claim is unconfirmed.

## Mechanism and candidates

**Mechanism.** Every `input` event runs, synchronously and in full, work proportional to the whole input text and to the whole output text: highlighting the input, and building and diffing the render tree of both panes. Events queued behind it each repeat that work.

**Dispatch.** The candidates come from what changes `Home`'s state or renders it, not from the issue's text:
- `OnInputChanged` (via `@bind:after`, on every `input` event);
- `FormatInput` (the Format button's `@onclick`, and `OnInitialized`);
- every render of `Home`. It always renders the input copy (`_inputHighlighting.Content`), the textarea's bound `value`, the output pane (`_outputContent`), and the message box (`_messageLines`).

The state that this event handling decides is `_input`, `_inputHighlighting` (its `IsMarked` included), `_outputContent`, and `_messageLines`. Coalescing introduces a new state that does not exist today: a highlight that is pending while another event or a Format click runs.

## Breaking inputs

Most of the catalog's classes are about Roslyn rewrites and do not reach a Blazor page. None of the *Matrices for every change* applies by its stated condition: there is no code fix, no formatter phase, and no Roslyn node handled. The one with a bearing here, by analogy, is *Picking the last element*: coalescing keeps the last of a list of events.

These classes reach the change:
- **FC-033.** In the existing tests, bUnit's `Input()` dispatches one event at a time and each handler finishes before the next. A burst test can stay green because the harness never leaves a highlight pending.
- **FC-017.** A test that compares the final markup with a fresh page cannot show that coalescing took place. That is acceptable, since coalescing is internal, but name it rather than present such a test as proof of coalescing.
- **FC-016.** Sibling paths that set `_inputHighlighting` or `_outputContent`: `FormatInput` and `OnInitialized`.
- **FC-003.** Bursts of one, two, and three or more events.
- **FC-031.** Stale XML docs: `OnInputChanged`'s summary, and `PlaygroundHighlightedLine`'s and `CreateContent`'s statements about which elements a render replaces.

**Class matrix of change 1 (coalescing).** Every cell holds today, because each event is processed in full. Each cell is a hazard the new event handling must keep holding. The four axes are:
- the number of events in the burst: one, two, three or more;
- how the burst's text ends: a new text; the text it started from (insert `x`, then delete it);
- what happens next: nothing; Format pressed before the pending highlight runs;
- the state before the burst: no marks; marks from a Format of input with syntax errors or an unsupported shape.

These are the candidate inputs, with the existing test that pins each one ("none found" means no test covers it):
1. **One event, no marks.** The copy equals a freshly rendered page. Pinned by `IncrementalHighlightingTests.TypingCharacterByCharacterMatchesAFreshPageAfterEveryKey` and the other `IncrementalHighlightingTests`.
2. **A burst of two, and of three or more, events, all dispatched before the first is processed.** The copy equals a fresh page for the final text, and the textarea's `value` equals the final text after every event of the burst. If a value older than the textarea's text is written back, typed characters are lost and the caret moves, a visible break of PLAY-002. None found for a burst; `HomePageTests.OutputChangesOnlyWhenFormatIsPressed` checks `value` after single events.
3. **A burst after a Format that set marks, ending in a new text.** No mark remains (PLAY-014), and the message box keeps its lines (PLAY-013). Single events are pinned by `ErrorMarkTests.SpecExampleMarksDisappearAtTheFirstEditAndComeBackWithTheNextFormat` and `MarkOfAnUnsupportedShapeDisappearsAtTheFirstEdit`. None found for a burst.
4. **A burst after a Format that set marks, ending in the text it started from.** The input typed `x` and then deleted it. The text did change, so PLAY-014 demands that every mark is gone even though the final text equals the formatted one. Today the first event removes them. A coalescing that skips "no net change" would keep them. None found.
5. **Format pressed while a highlight is pending, on input with syntax errors.** The marks of the current text are shown and stay (PLAY-014). The output and message are those of the current text (PLAY-004, PLAY-006). If the pending highlight runs after `FormatInput`, it re-highlights without marks and erases them. None found.
6. **Format pressed while a highlight is pending, on valid input.** The output is the formatted current text (PLAY-005), there are no marks, and the copy equals a fresh page. None found.
7. **Typing does not change the output during and after a burst** (PLAY-004). Single events are pinned by `HomePageTests.OutputChangesOnlyWhenFormatIsPressed` and `InputHighlightingTests.SpecExampleTypingColoursTheInputAtOnceAndLeavesTheOutput`. None found for a burst.
8. **A null character typed within a burst** (lines rendered as frames). Single events are pinned by `NullCharacterTests.NullCharacterTypedIntoTheInputIsKeptInTheCopy`. A burst cell is needed only if the coalescing path renders differently from the single-event path.

**Inputs for change 2 (output pane kept out of typing renders), if the lead keeps it.**
- The output after each kind of Format, with typing in between: formatted, PLAY-006, PLAY-008, PLAY-009, PLAY-015. Pinned by `HomePageTests`, `MessageBoxTests`, and `GeneratedInputTests`.
- Two consecutive Formats whose output text is identical. Pinned by `ErrorMarkTests.FormatAgainSetsTheSameMarksOnce` for marks only; none found for the output.
- A null character in the output. Pinned by `NullCharacterTests.NullCharacterIsShownInTheOutput`.
- The output pane's `role`, `tabindex`, and `aria-labelledby` (PLAY-002, PLAY-012). Pinned by `HomePageTests.PanesAreNamedByTheirLabels` and `LayoutTests`.
- The page on load (PLAY-003). Pinned by `HomePageTests.PageOpensWithTheFormattedExample`.
- The output pane is not rebuilt by a keystroke. None found, and only a test of the render count or of render-tree identity can show it, which FC-017 marks as weaker than a measurement.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Pages/Home.razor`, `Home.razor.cs` (event handling) | Must change, for change 1 |
| Output pane render scope (`Home.razor`) | Must change only if the lead keeps change 2. The measured gain is 0 to about 6 ms per key |
| `PlaygroundHighlighter` (incremental highlighting) | Not involved in either of the two changes the issue names. The issue lists it under *Files*, but its whole-text steps are a separate change (see *Follow-up candidates*) |
| `sdd/specs/playground/playground.md` (PLAY-004, PLAY-010, PLAY-011, PLAY-013, PLAY-014) | Must stay. No requirement changes, and no change doc |
| `tests/Reihitsu.Playground.Test` | Must change: burst and Format-while-pending cells 2–6 |
| Formatter, analyzer, code fixes, Fix All, `Reihitsu.Core`, CLI, rule docs | Not involved |

## Refuse option

**Do not make the change.** It costs zero production lines, and the PR links `Refs #1950`. No requirement is violated. Measured here, a key at 1000 lines takes about 40 ms median and at most 76 ms, under the issue's own 100 ms target before any change. The input class (pastes of 1000 lines or more into a playground) is uncommon but plausible, so it is not rare in the policy's sense. What refusing gives up is the backlog under key repeat when a key costs more than the repeat interval: on the issue's machine at 1000 lines, and here at 3000 lines.

**Requested change.**
- Change 1 is an asynchronous step in `Home` and the only part that addresses that backlog. It brings the ordering hazards of cells 2, 4, and 5, which do not exist today because every handler is synchronous.
- Change 2 is a render-scope split of the output pane, for a measured 0 to about 6 ms per key.
- Neither touches the cost that dominates a single key: the whole-text highlighting and input-pane render steps listed under *Premise*, about 75% of the profiled time.

**Recommended narrower option.** Make change 1 alone, covering cells 2–6, and drop change 2 for its small measured share. Whether coalescing removes anything in the browser depends on whether a queued `input` event runs before the deferred highlight, which is browser scheduling. No deterministic test can show it, so the PR's evidence for it is a before/after browser measurement of a key-repeat burst. This sandbox can take one: it has `google-chrome` (Chrome for Testing 158) and Node 22, and the CDP method above works. If that measurement shows no reduction, change 1 is dropped too, and the run ends as the refuse option.

**Unsupported shape.** Not applicable: no formatter shape is involved.

## Output questions

_None._ Both changes keep the final state of every pane, every mark, and every message identical for the same inputs. The transient state is covered under *Internal choices*.

## Internal choices

1. **How to read "on every change" (PLAY-011) under coalescing.**
   - One reading requires a coloured copy for every intermediate text.
   - The other requires that the copy follows the latest text once the page has processed the events.

   They differ only in which transient frames are painted while a backlog drains, and today's code already gives no guarantee about those: the browser need not paint between queued events, and during a backlog the copy shows a text older than the textarea's. The same holds for PLAY-014's "at the first change": marks disappear when the coalesced highlight runs, not on the first queued event, but before any later Format and in the same final state. The Why of PLAY-011 ("colours that match what is on the screen") is served better by reaching the latest text sooner.

   Recommendation: the latest-text reading. No requirement edit is needed. I classified this as internal because the steady-state output is identical. If the lead counts transient frames as visible output, this becomes an output question.
2. **Whether to keep change 2.** Recommendation: drop it. Its measured effect is within noise, and it adds a second render path for the output pane, which every Format kind must keep correct. If it is kept, the inputs listed for change 2 apply.

## Issue goals

- **Goal 1 (coalescing).** Keep, narrowed to what it can achieve: shortening a backlog of queued events. It does not lower the cost of a single key.
- **Goal 2 (output pane out of typing renders).** Drop. The measured share is 0 to about 6 ms per key at 1000 and at 3000 lines (*Premise*). No visible output changes.
- **"Done when: a keystroke at 1000 lines stays clearly under 100 ms at the maximum, … the first key after Format included".** Change it.
  - The threshold depends on the machine: on this one it is already met before any change, at 46–76 ms maximum, so it cannot show that the change did anything.
  - The two changes the issue names do not target the cost of a single key, so on the issue's machine (93 ms median) they would not reach it either.
  - The issue gives no mechanism for its 251 ms "first key after Format" figure. Here the first key after Format took about twice the median dispatch time, cause unknown.

  Replace it with: the page's output is unchanged for the same inputs (cells 1–8), and a before/after browser measurement of a key-repeat burst at 1000 lines is recorded in the PR. No visible output changes.
- **"Each change needs a deterministic test … after a burst of input events, the copy's markup equals the copy of a freshly rendered page with the final text".** Keep it, extended by cells 2–6. Such a test pins correctness, not coalescing (FC-017), and in bUnit it needs events dispatched before the earlier handler finishes, or it passes vacuously (FC-033).
- **`PlaygroundHighlighter.cs (incremental highlighting)` under *Files*.** Not needed by either change. Drop it from this run's scope.

## Architecture findings

_None._

## Follow-up candidates

1. **The cost of a single key is still linear in the text.** This is the part neither change touches: about 75% of the profiled time is .NET code in WebAssembly. Whole-text steps visible in the code for every key:
   - `GetChange`'s scalar suffix scan;
   - the full copy of the category list (`ClassifyChanged` / `AddPreviousCategories`);
   - `RenderChangedLines`' two `Sum`s and list rebuild;
   - `CreateContent` emitting an element for every input line;
   - the two-way marshalling of the whole bound value.

   Measured here: about 19, 37, and 115 ms per key at 300, 1000, and 3000 lines. A follow-up should profile which of these dominates before prescribing a change. It is internal, with no output question.
2. **Format latency.** A Format at 1000 lines took 2.5–2.8 s and at 3000 lines 7.3 s in this sandbox, during which the page does not respond. That is outside this issue's scope and no requirement covers it. The lead decides whether it is worth a measurement issue; it is internal, with no output question.
