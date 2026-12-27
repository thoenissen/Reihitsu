Role: spec author
Commit: 77c5e03a (code as on `main`, `09564af0`)
Verdict: change doc written

Change doc: `sdd/changes/2026-12/formatter-tag-casing.md`, `Status: Draft`. No resource text and no rule page changes.

## Changed requirements

- FMT-DOC-008 — A summary spans at least three lines — changed: exact name, in no XML namespace
- FMT-DOC-017 — Inline elements keep their line breaks — changed: exact name, in no XML namespace; the `<EM>` example is now `<em>`
- FMT-DOC-018 — Elements inside `<code>` stay as written — changed: a default XML namespace counts, any casing stays
- FMT-DOC-020 — An element directly behind another one starts its own line when one of the two spans lines — example added, statement unchanged
- RH8305-001 — A summary on fewer than three lines is reported — changed: refers to FMT-DOC-008 for what a `<summary>` is
- RH8305-002 — Other summaries are not reported — changed: another casing, a prefix, a default namespace
- RH8305-004 — The fix lays the summary out on three lines — example added, statement unchanged
- RH8307-002 — Other layouts are not reported — changed: a tag that is no inline element under FMT-DOC-017 is judged like every other element
- RH8307-004 — The fix lays the element out as the formatter does — clarified: `<summary>` as FMT-DOC-008 defines it; examples added
- SHARED-DOC-023 — An element in an XML namespace is not a documentation element — added (existing test of RH8205, moved)
- RH8205-003 — An element with a prefix or in an XML namespace is not reported — clarified: refers to SHARED-DOC-023; no output changes

## Examples for the tests

The new examples of FMT-DOC-008, FMT-DOC-017, FMT-DOC-018, FMT-DOC-020, RH8305-002, RH8305-004, RH8307-002, RH8307-004, and SHARED-DOC-023.

Existing tests that pin the old statement: `DocumentationInlineElementTests` holds a test with `<EM>` at the top level and one that checks each inline name "compared without regard to casing". SHARED-DOC-023 has no covering test yet.

## Examples checked

No code gives the new outputs yet. For each example, the names that lose their meaning were replaced by unknown names (`<Summary>` as `<ZZSummary>`), today's formatter, analyzers, and fixes ran on that, and the names were put back.

- FMT-DOC-008, FMT-DOC-017, FMT-DOC-018, FMT-DOC-020: `scripts/format.sh` on the replaced inputs gives the example's output, and `--check` finds it stable. Every *Before* in the change doc is `scripts/format.sh` on the original input.
- FMT-DOC-017, the changed `<em>` example: `scripts/format.sh` leaves it unchanged, apart from the line break at the end of the file.
- RH8305-002, RH8305-004, RH8307-002, RH8307-004: `scripts/apply-fix.sh`, with and without `--diagnostics-only`, on the original inputs (*Before*) and the replaced ones (*After*); LF and CRLF. All fixes converge and the results compile.
- SHARED-DOC-023: `scripts/apply-fix.sh --diagnostics-only RH8205` reports exactly the two marked spans on today's code.
- `scripts/compile-fixture.sh` on every new block of the specs and the change doc: 54 fixtures, 54 compiled.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-DOC-023, until a test is tagged with it.

## Output questions

_None._ The outputs the change doc lists beyond the four answers follow from them or from unchanged requirements:

- `<x:summary xmlns:x="urn:x">` and `<summary xmlns="urn:x">` on several lines are laid out like every other element: the issue leaves this to the run, and the reason of answer 3 gives this output.
- `<Code xmlns="urn:x">` is an unknown element: answers 2 and 4 together.
- `<Summary>` without content gets no line between its tags: FMT-DOC-010.
- An element behind a one-line `<Summary>` stays on its line, and one that spans lines leaves the line of `<B>`: FMT-DOC-020.
- The changed fix results of RH8305 and RH8307: FMT-PIPE-032.

## Internal choices

- The namespace test becomes SHARED-DOC-023, because the formatter, RH8205, RH8305, and RH8307 all rely on it. Alternative: the formatter spec refers to RH8205-003, which leaves a shared rule in the spec of one analyzer.
- SHARED-DOC-023 binds only requirements that refer to it, since other documentation rules still recognize tags in a namespace (thoenissen/Reihitsu#1091).
- Rule pages of RH8305 and RH8307 stay as they are: only corner cases change. Alternative: name the casing there; RH8205's page already covers it.

## Follow-up candidates

_None._
