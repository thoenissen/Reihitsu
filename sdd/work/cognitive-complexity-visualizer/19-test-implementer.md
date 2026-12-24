Role: test implementer
Commit: 3ee4df1 (base; the test and this handover are the commit on top of it)
Verdict: tests written

The behavior was handed to me as built, and it is. The test passes on the unchanged production code; the focused class gives 15 of 15, in four runs.

## Tests

| Test | Requirement / failure class | Helper | Expected now | Fails against |
|---|---|---|---|---|
| `ComplexityKeyboardTests.FormatWithAnUnchangedInputStartsAtTheFirstLine` | PLAY-017 | `ComplexityPage.FormatAgain` (new) | passes | the margin's `@key` set to the output's text instead of the count: `+2 if (nesting 1), +1 &&` stays current; only this test fails. Since reverted |

`FormatAgain` is new because `ComplexityPage.Format` does not wait for an unchanged output: the old output and notes already satisfy `WaitForCount`. My first version used `Format` and failed on correct production code for that reason. `FormatAgain` presses the button without typing and waits for the page's next render, which comes only when the count is finished.

## Not covered, and why

- `ComplexityPage.Format` keeps its limit: a test that calls it with the source already shown can read the page before the count is finished. I did not search the other classes for such calls, and changed no shared wait, because only the focused class was to be run.

## Commands

`scripts/test.sh --project playground --filter "FullyQualifiedName~ComplexityKeyboardTests"`

The architecture tests were not run: the lead asked for the focused class only, and no requirement ID is new.

## Follow-up candidates

_None._
