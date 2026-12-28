Role: spec author
Commit: 06606d6
Verdict: change doc written

Files: `sdd/changes/2026-12/rh8204-keep-documentation.md` (Accepted), `sdd/specs/analyzer/RH8204.md`. This amends 01 with decisions 2 to 4 of `00-lead.md`.

## Changed requirements

- RH8204-004 — The fix is withheld where a removed tag keeps a `/` or `*` apart from another — added by this run, now restated (title included): withheld when the characters that meet at a removed tag are each a `/` or a `*`, whatever the comment kind or position.
- RH8204-003 — The fix replaces the element with its content — changed as in 01; not touched again.

## Examples for the tests

RH8204-004: ten withheld elements in three blocks (the third holds the harmless pairs), five offered ones in one before/after pair. Beyond the examples:

- The tables of 02 still hold, except that three elements it lists in *Refuse option* as harmless are now withheld: `///<placeholder>* text</placeholder>`, `/// a*<placeholder>/ b</placeholder>`, `/** a<placeholder>*</placeholder>*/`.
- Change doc, section 5: `/// Reads <placeholder>text</placeholder> / writes` stays offered.

## Examples checked

30 fixtures, `scripts/apply-fix.sh RH8204` (LF and CRLF, same status for each) and `scripts/compile-fixture.sh`. The blocks were extracted from the documents by a script; the withheld and offered blocks were also split into one file per method. All 30 inputs compile. The change is not built, so today every fix is still offered.

- RH8204-004, `///` block: today gives `//// text`, `//// text`, and `//// text</remarks>`.
- RH8204-004, `/** */` block: today `Run` gives `/***/`, `Stop` gives `/*** text ...`; `Load` and `Save` give `invalid-result`.
- RH8204-004, harmless pairs: today's results compile.
- RH8204-004, offered: the fix result equals the shown output, which compiles.
- Change doc, sections 1 to 4: today's fix gives the *before* blocks exactly; that of section 3 does not compile, as the doc says (CS1003, CS1031, CS1519).
- Change doc, section 5 and the inline examples of section 4: today's results are the ones shown.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` names RH8204-004, which has no test yet. Afterwards one prose sentence of RH8204-004 (malformed XML) was reworded; no ID or `Uses` row changed.

## Output questions

_None._

## Internal choices

- RH8204-004 got a new title, because it now also withholds harmless fixes. Alternative: keep the old one, which would name only the harmful pairs.
- The change doc lists the newly withheld harmless fixes as a visible change of their own (section 4).

## Follow-up candidates

None new; the malformed-XML candidate of 01 and 02 stands as decided in `00-lead.md`.
