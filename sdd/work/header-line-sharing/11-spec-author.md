Role: spec author
Commit: 959b6aa
Verdict: spec written

Repair round 1, decision 14 of `00-lead.md`. The prompt carried the decided behavior and no other fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#2252

Nothing to do: decision 14 concerns the attribute placement rules only.

## thoenissen/Reihitsu#2251

### Changed requirements

- SHARED-ATTR-008 — The separate-line fix breaks the line after the list — changed: the fix is withheld as a whole when the gap behind the list, which it would replace, holds text the parser skipped; for every list that SHARED-ATTR-004 reports, one inside an initializer included. Three examples added.
- SHARED-ATTR-032 — The separate-line fix breaks the line in front of a list behind a directive — wording only: its sentence about skipped text in a gap the fix leaves as written moved to SHARED-ATTR-008, which it now references for the gap behind the list.

Change doc: SHARED-ATTR-008 moved from clarified to changed; What, Why, visible output change 6, a decision (taken without the maintainer, rare class), and a rejected alternative added. The status stays `Accepted`.

### Examples for the tests

SHARED-ATTR-008: the `)` behind a list at the start of its line, and behind a list behind a directive (both in `SkippedTextBehindTheListWithholdsTheFix`), and the `)` on the line below the list (`SkippedTextBelowTheListDoesNotWithholdTheFix`, tagged SHARED-ATTR-032 today; it covers SHARED-ATTR-008's last sentence of that paragraph too).

### Examples checked

`compile-fixture`, prebuilt app, `--no-build`, LF. Fix results were not run: `apply-fix` ends with `parse-error` on such input (08-spec-author).

- SHARED-ATTR-008, `)` behind the list: parsed only, `(1,39): error CS1022`.
- SHARED-ATTR-008, the same behind a directive: parsed only, `(1,46): error CS1022`.
- SHARED-ATTR-008, `)` on the next line: input `(2,1): error CS1022`, output `(3,1): error CS1022`; parsed only. The result matches the passing test of 09-test-implementer.
- Change 6 of the change doc: input `(1,39): error CS1022`; the output before compiles and is row 1 of 09-test-implementer. That output was observed on the branch, not on `main`, and the change doc says so. By reading: `main` has the same guard and replaces the gap in the same way.

### Output questions

_None._

### Internal choices

- The change doc shows no output before for the list behind a directive, because `main`'s result for it was never run. Alternative: run it on `main`.
- SHARED-ATTR-010 (the same-line fix, RH5523) is unchanged: 09-test-implementer found no input that loses text there. Alternative: state the withholding for both placements.
- The fix-withheld requirements of the single rules (such as RH5505-004) and the rule pages are unchanged: each rule's fix requirement already references SHARED-ATTR-008, and a withheld fix does not change a page. Alternative: repeat it in each rule's spec.

### Follow-up candidates

_None._

## Whole run

- No build and no test run, as the prompt says; `scripts/test.sh --project architecture` is left to the later roles. No requirement, `Uses` row, or code owner is added or removed.
- Correction after the handover: the output before of change 6 has since been run on `main` (`00-lead.md`, *Verified on `main`*), for the list behind a directive as well, and matches the change doc, which now says that every output before was checked on `main`; the statements above that it was observed on the branch only, or never run, are superseded.
