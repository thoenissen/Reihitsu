Role: spec author
Commit: 310fb3a
Verdict: spec written

## Changed requirements

- PLAY-015 — Input marked as generated is shown unchanged with a message — clarified: its disappearance sentence now reads "The message MUST disappear on the next format that does not show it: a format of input that is not marked as generated, or of input marked as generated that has a syntax error, which shows the message of PLAY-006." (lead decision 3, skeptic's 02 finding). No visible outcome changes; the old sentence missed generated input with a syntax error.
- Change doc `sdd/changes/2026-12/playground-generated-note.md`: `Status: Accepted`. The Decisions heading "Generated input is explained (maintainer, thoenissen/Reihitsu#934 Q1)" is replaced by "Generated input is explained (maintainer, answers 1A, 2A, 3A)", which records the maintainer's answer "1A, 2A, 3A" option by option, with the rejected options B and C of question 1, and notes that the #934 comment is agent text. The `Why` section no longer credits #934; it credits this run's answers and, for the hiding-carrier case, the predecessor change doc.

The spec already matched 1A, 2A, and 3A as drafted in b97fd32 (wording, already-formatted input, unsupported shape with no PLAY-008 message and no mark), so no other requirement changed. No requirement ID, `Uses` row, or code owner was added or removed.

## Examples for the tests

Unchanged from 01: PLAY-015 (all four examples and its closing sentences), PLAY-009 (second example), PLAY-014 (new line for PLAY-015), PLAY-013. The reworded sentence adds no new case; the skeptic's cases 8, 10, and 12 cover both sides of it.

## Examples checked

No example changed; the checks in 01 stand.

## Output questions

_None._

## Internal choices

- The reworded sentence names both formats that do not show the message, rather than only "the next format that does not show it", so the syntax-error case is explicit. Alternative: the bare sibling form.

## Follow-up candidates

_None._
