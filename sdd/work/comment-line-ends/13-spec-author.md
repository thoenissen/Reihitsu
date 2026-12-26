Role: spec author
Commit: e8425688f569db854ad1eb32e9c4ab41784d98ae
Verdict: spec written

Repair round 2: finding 1 of `12-auditor.md`, on row 14 of `Decisions taken`. No code or test was touched.

## Changed requirements

- FMT-DOC-009 — Content that starts on the start-tag line and continues is moved off it — changed: it defines the content of an element; whitespace at the end of a comment's line (FMT-CLEAN-012) is none
- FMT-DOC-010, FMT-DOC-016 — clarified: they use that definition
- FMT-PIPE-032 — changed: the element's lines lose the whitespace at their end also when the element is not rebuilt
- RH8307-001 — clarified: what is reported stays; `U+FEFF` and `U+001A` count as content for the rule
- RH8307-004 — changed: the fix removes such a character and gives the element the layout it has without it
- Change doc — section 9, a case that follows decision 1, and `Affected requirements`

RH8305 is unchanged: it judges only how many lines a summary spans.

## Examples for the tests

- FMT-DOC-009, the last example, for `U+FEFF` and `U+001A`: one content line; an empty line and two content lines; no content; an end tag behind the last content line; and, as the other side, a character with text behind it on its line
- FMT-DOC-009, by its text only: `&#xFEFF;` behind the start tag stays content
- RH8307-004, the last example

For the implementer: `GetContentSpan` in Core is shared with the RH8307 analyzer, whose reports must not change. The reported element is then canonical for the formatter, so the entry point of FMT-PIPE-032 must still remove the character; otherwise the fix changes nothing and the diagnostic stays.

## Examples checked

- FMT-DOC-009: `scripts/compile-fixture.sh`: input and output compile. `scripts/format.sh` leaves the output's layout unchanged, and turns the input without the characters at the line ends into exactly that output. Not built yet: today the input collapses `<remarks>`, `<param name="a">`, and `<returns>`, and drops the empty line of `<example>`.
- RH8307-004, change doc 9: input and output compile, and the output is stable under `scripts/format.sh`. Not built yet. The *Before* output was produced with `scripts/format.sh` and `scripts/apply-fix.sh RH8307` on `origin/main`; the formatter gives the same for `U+001A`. The element is reported there.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ Row 14 decides every changed output.

## Internal choices

- The definition stands in FMT-DOC-009, and the others refer to it. The alternative, a requirement of its own, would separate it from the only decision that needs it.
- The two characters are named as explanation; the end of the line, as FMT-CLEAN-012 defines whitespace, decides.
- The rule page of RH8307 stays: this is a corner case.
- The maintainer's messages copied into my prompt as background were not used; `00-lead.md` holds the answers.

## Follow-up candidates

_None._
