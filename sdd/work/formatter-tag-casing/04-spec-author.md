Role: spec author
Commit: 452e19e (code as on `main`, `09564af0`)
Verdict: spec written

The three spec findings of `03-skeptic.md` are resolved, and `sdd/changes/2026-12/formatter-tag-casing.md` has `Status: Accepted` (decision 3 of `00-lead.md`). No output changes beyond what the skeptic's finding 3 names. This handover adds to `02-spec-author.md`, which stays valid otherwise.

## Changed requirements

- RH8307-002 — Other layouts are not reported — clarified: the reason, the kept line breaks, now stands directly behind the inline elements; an element with another casing or in a namespace is "not one" (finding 1)
- RH8305-002 — Other summaries are not reported — clarified: `Why:` names the comment the formatter does not lay out (finding 2)

Change doc, section *RH8307*: the example of `<Summary>` with one content line now also holds `<x:summary xmlns:x="urn:x">` (`B`) and `<summary xmlns="urn:x">` (`D`), and says that RH8305 no longer reports these two (finding 3).

## Examples for the tests

As in `02-spec-author.md`, plus the extended RH8307 example of the change doc: RH8307-004 for the fix result, RH8305-002 for the missing RH8305 diagnostic on two lines.

## Examples checked

- Change doc, RH8307, *Input* and *Before*: `scripts/apply-fix.sh RH8307` gives *Before* under LF and CRLF; `--diagnostics-only RH8305` reports exactly `B` and `D` on today's code.
- Change doc, RH8307, *After*: not built yet. With the names replaced by unknown ones (`zzsummary`, `ZZSummary`), `scripts/apply-fix.sh RH8307` gives the output shown, under LF and CRLF; RH8305 reports neither `B` nor `D` so renamed.
- `scripts/compile-fixture.sh` on the three blocks: 3 compiled.
- RH8305-002 and RH8307-002: no example changed.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, as before: `EveryRequirementOfAnEnforcedSpecIsCovered` names SHARED-DOC-023, until a test is tagged with it.

## Output questions

_None._

## Internal choices

- Finding 3 is resolved with two members in the existing example instead of one sentence, because a change doc lists a visible change as input and output.

## Follow-up candidates

_None._
