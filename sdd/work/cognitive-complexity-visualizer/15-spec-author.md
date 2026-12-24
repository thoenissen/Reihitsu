Role: spec author
Commit: 728840e06ef6a08a15c0515a7667b575e8e9f6a8
Verdict: spec written

The prompt carried no intended fix or suspected cause; the recommendations it refers to are the maintainer's fourth batch of answers.

## Changed requirements
- PLAY-017 — The notes stand left of the output's code — changed: when the current line of notes is the first one, when it stays, and that a click or tap sets it
- PLAY-025 — The lines about the complexity stand below the button — changed: the margin's accessible name `Cognitive complexity`

The change doc has the same in its keyboard table, the sentence below it, two decisions, and one rejected alternative. No requirement ID changed.

## Examples for the tests
PLAY-017 (the three new rows of the keyboard table), PLAY-025 (the new example).

## Examples checked
- PLAY-017, PLAY-025: no new code, so nothing to compile. Compared by reading with `PlaygroundComplexityMargin` and its use in `Home.razor`: the component keeps `_currentRow`, sets it on focus, and is created anew for new notes and for a new tick; the group has the `aria-label`. Not tried in a browser or with a screen reader.

## Output questions
_None._

## Internal choices
- The accessible name stands in PLAY-025, which already holds what assistive technology reads; the alternative was PLAY-017.
- "Format" always starts at the first line, also when it gives the same notes; the answer speaks of new notes "after Format".
- Repair after `18-spec-checker.md`, finding 1 (decision 16): PLAY-017 now says that every "Format" starts at the first line of notes, also with the same notes; the change doc already says so and is unchanged.

## Follow-up candidates
_None._
