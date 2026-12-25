Role: spec author
Commit: 6cd6e80
Verdict: spec written

Repair of the two findings of 14-spec-checker.md. No behavior changes; the change doc stays `Accepted`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH8305-002 — Other summaries are not reported — clarified, `Why:` only (finding 1). It says that the rule judges how many lines a summary spans, counted from the line on which its start tag starts to the line on which its end tag starts, and that content beside the start tag is RH8307's concern. It no longer says that a summary on three lines has the required shape. The normative sentence is unchanged.

Change doc (finding 2): new item 11 under *Visible output changes*, "Content that starts with `///` right behind a start tag", for the formatter and the fixes of RH8305 and RH8307. Item 9 names item 11 among the items the formatting code fixes follow. FMT-DOC-011 is unchanged, so *Affected requirements* stays as it is.

## Examples for the tests

_None._ The spec gained no example; decision 14 asked for its test in an earlier stage.

## Examples checked

- Change doc, item 11: `scripts/compile-fixture.sh` on input and *After*: both compile. `scripts/format.sh`: on `main` (c0c1e29) it gives *Before*, on this branch *After*, and a second run changes nothing. The only difference is the line break at the end of the file, which the formatter removes.
- Item 11, the fixes: `scripts/apply-fix.sh RH8305` and `RH8307`, LF and CRLF: fixed, `///` kept on the branch. On `main`, run on a fixture with `<remarks>` for both shapes, `///` is dropped. `/// <remarks>/// Only line.</remarks>` stays as written on both.
- RH8305-002: examples unchanged. On finding 1's input `scripts/apply-fix.sh RH8305` reports nothing, on `main` and on the branch, as the new `Why:` says.
- `scripts/test.sh --project architecture`: Passed, Failed: 0, Passed: 368, Skipped: 0, Total: 368.

## Output questions

_None._

## Internal choices

- The `Why:` states the rule's own count and does not mention that the formatter counts from the end of the start tag; that gap is an open candidate, so it is not written into the spec as intended. Alternative: name FMT-DOC-008 there.
- Item 11 has no entry under *Decisions*, because it restores FMT-DOC-011 and rests on no maintainer answer. Alternative: an entry that cites decision 14.

## Follow-up candidates

_None_ new; the candidate of finding 1 stands in 00-lead.md as `register`.
