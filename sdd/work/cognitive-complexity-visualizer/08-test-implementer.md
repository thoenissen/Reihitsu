Role: test implementer
Commit: f93a246 (base of this stage; the tests and this handover are the commit on top of it)
Verdict: tests written

The whole Playground project: 365 cases, 325 pass, 40 fail. All 40 are the behavior of the third batch: 32 show the line about unknown types where PLAY-024 now asks for none, 8 miss the one tab stop, the arrow keys, or the current line. 63 cases are new; 24 of them pass today and guard the other side of a boundary. No intended fix or suspected cause was handed to me.

## Decision 10: the wait

`ComplexityPage.Format` and `ComplexityPage.Tick` now wait until the page shows the text the formatter gives and, with the checkbox ticked, notes or a line; the line about the download ends the wait only while the site still has to answer. Code with a syntax error or a generated marker shows neither, so the wait ends there. No asserted output changed. The 8 disputed tests pass.

Every other test that presses "Format" or ticks goes through these two methods, so the same race is gone there too (among them `TypeInformationIsDownloadedOnceAtTheFirstTick`, `SpecExampleTickingShowsTheNotesAndUntickingRemovesThem`, `DownloadThatEndsAfterUntickingShowsNothing`). `Untick` does not wait: the notes have to go at once. Check: with a delay of 700 ms put in front of every count, in a throwaway worktree, all Complexity tests outside `ComplexityUnknownTypeTests` passed (100 of 100).

The wait alone would no longer notice a page that shows the new output with the old notes for a moment, so `FormatReplacesTheOutputAndTheNotesTogether` reads every rendering. It passes today.

## The markup the keyboard tests rely on

Stated in the summary of `ComplexityPage`; it adds to the contract of `05-test-implementer.md`:

- **Tab stop**: exactly one element of `.playground-notes`, itself included, is a tab stop, with `tabindex="0"`: the margin as a whole, or the current line of notes. Anything else in it that takes the focus has `tabindex="-1"`. In the document it stands between the output pane's stop and the "Format" button.
- **Current line**: exactly one element of the margin has `aria-current="true"`, always, also without the focus. Its text is all the notes of its row.
- **Keys**: the component handles `keydown` of the tab stop, with the keys `ArrowDown` and `ArrowUp`. It may call JavaScript to move the focus or to scroll, but must not need an answer; a key handler written only in JavaScript is not seen by the tests.
- **No `@onkeydown:preventDefault`** on the page: Blazor applies it to every key, so Tab would no longer leave the margin. If the arrow keys have to be kept from scrolling the pane, that needs another way.
- **Tap**: a line of notes that is not the current one has a `tabindex` in its row, or its `click` makes it the current one.
- **Style**: a rule that names `.playground-note…` with `:hover`, and one with `:focus…`.

I ran the keyboard, margin, and checkbox tests against a throwaway margin in the worktree (removed): 26 of 26 passed. With `preventDefault` added and the reset at new notes removed, the tests for them failed. No expected value was taken from it.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ComplexityKeyboardTests.SpecExampleMarginIsOneTabStopBetweenTheOutputAndTheButton` (3) | PLAY-017 | `ComplexityPage` | 2 fail (10 and 14 stops instead of 4); one line of notes passes |
| `…SpecExampleWithoutAMarginTheButtonFollowsTheOutput` | PLAY-017 | `ComplexityPage` | passes |
| `…SpecExampleArrowKeysMoveTheCurrentLineOfNotes` | PLAY-017 | `ComplexityPage` | fails: no current line |
| `…ArrowKeysStopAtTheFirstAndTheLastLineOfNotes`, `NewNotesStartAtTheirFirstLine` | PLAY-017; FC-003 | `ComplexityPage` | fail: more than one stop |
| `…ArrowKeysKeepTheOnlyLineOfNotes` (2) | PLAY-017; FC-003 | `ComplexityPage` | fail: no `keydown` handler |
| `ComplexityCheckboxTests.FormatReplacesTheOutputAndTheNotesTogether` | PLAY-017 | `ComplexityPage` | passes |
| `ComplexityUnknownTypeTests.SpecExampleEnumFlagsShowNoLine` (9) | PLAY-024 | `ComplexityPage` | fail: the line shows |
| `…SpecExampleOperatorThatIsNoFlagTestShowsTheLine` (5) | PLAY-024 | `ComplexityPage` | pass |
| `…ValuesOfOneUndeclaredTypeShowNoLine` (9) | PLAY-024; FC-003 | `ComplexityPage` | 8 fail: the line shows; `declared method` passes |
| `…ValuesThatAreNotOfOneUndeclaredTypeShowTheLine` (8) | PLAY-024; FC-002, FC-003 | `ComplexityPage` | pass |
| `…ComparisonWithANumberShowsNoLine` (12) | PLAY-024 | `ComplexityPage` | fail: the line shows |
| `…ComparisonWithAnythingElseShowsTheLine` (4) | PLAY-024; FC-003 | `ComplexityPage` | pass |
| `…FlagTestLeavesTheCodeAroundItAlone` (5) | PLAY-024; FC-039 | `ComplexityPage` | 2 fail (`condition`, `&&`); the 3 with a further unknown name pass |

### Existing tests changed

| Test | Change |
|---|---|
| `ComplexityUnknownTypeTests.UnknownNameThatCanChangeATotalShowsTheLine`, row `initializer` | `Order.IsPaid & Order.IsOpen` is now two members of one undeclared type. The row uses `Order.IsPaid & true`; the old code moved to `UnknownNameThatChangesNoTotalShowsNoLine` as `two members of one type`, without the line, and fails today |
| `ComplexityMarginTests.LongNotesAreReachedByPointerTapAndKeyboard` | asked for a focus stop on the long line itself; now for the rules, and for a tap on a line that is not the current one. Fails today |

I searched the test projects for `PLAY-024`, `UnknownTypesLine`, and `tabindex`: no other test asserts an output the amendment changes. `(mask & order.Flags) != 0`, `Flag`, and `order.IsPaid & order.IsOpen` keep theirs.

## Not covered, and why

**Only a browser can check:**

- the focus really goes input, output pane, margin, "Format" with three presses of Tab, also after the arrow keys moved the current line, and Shift+Tab goes back;
- the current line is shown in full only while the margin has the focus, is visibly marked, and is not covered or clipped;
- the current line is scrolled into view, at both ends of a long code, and an arrow key does not scroll the pane besides that;
- a real tap shows a cut line in full, and only that one;
- a screen reader announces the line the arrow keys reach.

**Not decided by the spec, so not tested:** which line is current after a return without new notes, after a tick without "Format", or after a tap; other keys such as Home and End; an `is` with a relational pattern or `or` (`is > 0`); an operator inside a call or a lambda in an operand of a compared operator, such as `(order.Get(a & order.IsPaid) & order.Mask) != 0`, which PLAY-024 read literally excuses; `settings.A & settings.B` with an undeclared name that is no type.

**Nested type `Order.Kind.A | Order.Kind.B`**: the same form as the tested `Settings.Current.A & Settings.Current.B`.

**Line endings and the formatter and code-fix classes**: the change decides about one operator and about key events; neither reads or writes line breaks.

## Commands

```shell
scripts/test.sh --project playground --filter "FullyQualifiedName~Complexity"
scripts/test.sh --project playground
scripts/test.sh --project architecture
```

The architecture tests pass: 368 of 368.

## Follow-up candidates

_None._
