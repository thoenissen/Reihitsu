Role: spec author
Commit: 10ceab1
Verdict: #1829: change doc written; #2102: change doc written

This is a follow-up amendment of `sdd/changes/2026-12/declaration-head-joins.md`, made after the skeptic's review (`03-skeptic.md`, *Internal choices* 1) and the lead's decision 4 in `00-lead.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The two issues share one change doc, so the section for thoenissen/Reihitsu#2102 points to the section for thoenissen/Reihitsu#1829.

## thoenissen/Reihitsu#1829

### Changed requirements

No requirement changed. Only the change doc changed:

- *What*: the paragraph on code fixes now states the principle: every code fix that lays out its result through the formatter produces the joined head wherever its result holds a declaration's head. It says that the fixes shown are examples and the list is not complete. It names the other fixes the skeptic measured (RH3206, RH3208, RH3209, RH3210, RH5110, RH5113, RH5417) and states that RH5111's result does not change, because its target starts behind the gap.
- *Code-fix results*: an opening sentence marks the results as examples of the principle. Two measured examples were added: RH3205 (`public static C⏎operator +` → `public static C operator +`) and RH2001 (`private int⏎_value;` → `private int _value;`).
- `Status: Draft` → `Status: Accepted`, as the lead accepts the doc.

Other points from `03-skeptic.md`:
- *Internal choices* 2 (RH5419-004's list of joined gaps): kept as drafted, which is the skeptic's recommendation. No edit.
- *Internal choices* 3 (FMT-BREAK-056 owns `out int⏎x`): no edit.
- Nothing else in the skeptic's handover is a spec or change-doc point for me. The *Follow-up candidates* and *Issue goals* belong to the lead and the issue manager.

### Examples for the tests

No change from `02-spec-author.md`. In addition, the new change-doc examples RH3205 and RH2001 seed code-fix tests if the test implementer wants them.

### Examples checked

- RH3205 input (`/tmp/sa4/rh3205`): `scripts/compile-fixture.sh` compiles it. `scripts/apply-fix.sh RH3205` gives `fixed` under LF and CRLF, and the diff matches the *Before* block exactly.
- RH2001 input (`/tmp/sa4/rh2001`): compiles. `scripts/apply-fix.sh RH2001` gives `fixed` under LF and CRLF, and the diff matches the *Before* block exactly.
- Both *After* blocks (`/tmp/sa4/after`): they compile. `scripts/format.sh` on a copy leaves them unchanged except for the newline at the end of the file.
- Both checks ran at 10ceab1. `git diff 5662d19 HEAD -- src` is empty, so the doc's claim that every *Before* is from `main` at 5662d19 still holds.

### Output questions

_None._ These results follow from each fix's existing requirement to format as the formatter does, together with answer 1A (lead decision 4).

### Internal choices

1. I wrote the list as examples plus the fixes that were measured. I did not try to list all 32 providers with `FormatsThroughFormatter => true`, because most of them were never measured on a declaration head. A full list would be a claim no command checked.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2102

Shared with thoenissen/Reihitsu#1829. Nothing applies to this issue alone.
