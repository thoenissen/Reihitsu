Role: test implementer
Commit: 74fec1c (base; the tests and this handover are the commit on top of it)
Verdict: tests written

The behavior was handed to me as built. The expected values come from PLAY-017 and PLAY-025 as 74fec1c states them. All tests pass on the unchanged code: the three classes below give 48 of 48. Each new test failed against a temporary change of `PlaygroundComplexityMargin`, since reverted, on the asserted line or name.

## Tests

| Test | Requirement / failure class | Helper | Expected now | Fails against |
|---|---|---|---|---|
| `ComplexityKeyboardTests.SpecExampleComingBackToTheMarginKeepsTheCurrentLine` | PLAY-017 | `ComplexityPage.EnterMargin`, `LeaveMargin` | passes | reset to the first line when the focus leaves |
| `ComplexityKeyboardTests.SpecExampleTappedLineIsTheCurrentOne`, down and up | PLAY-017 | `ComplexityPage.Tap` | passes | no focus handler on the lines; the reset above |
| `ComplexityKeyboardTests.TapOnTheSecondNoteOfALineMakesTheLineTheCurrentOne` | PLAY-017 | `ComplexityPage.Tap` | passes | no focus handler on the lines |
| `ComplexityKeyboardTests.SpecExampleTickingTheCheckboxAgainStartsAtTheFirstLine` | PLAY-017 | `Untick`, `Tick` | passes | a current line that outlives the margin |
| `ComplexityCheckboxTests.SpecExampleMarginIsNamedForAssistiveTechnology` | PLAY-025 | `PlaygroundMarkup.GetAccessibleName` | passes | no `aria-label`; no `role` |

`GetAccessibleName` and its two helpers moved unchanged from `HomePageTests` to `PlaygroundMarkup`, so both classes use one copy.

## Not covered, and why

- Only a browser shows that Shift+Tab and a click really move the focus, and what a screen reader says. The tests raise the events a browser raises, on the element it would give the focus to, and check the one tab stop, the name, and that no other name replaces a line's text.
- New notes after "Format" start at the first line: `NewNotesStartAtTheirFirstLine` pins it.
- "Format" with an unchanged input: no example says whether the same notes count as new ones. Not pinned.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityKeyboardTests|FullyQualifiedName~ComplexityCheckboxTests|FullyQualifiedName~HomePageTests"`

The architecture tests were not run: the lead asked for the focused classes only, and no requirement ID is new.

## Follow-up candidates

_None._
