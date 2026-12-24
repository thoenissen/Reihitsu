Role: spec author
Commit: f8cd18111b825f7ae4cb58f125a43ca2c14fd720 (the merge of `main` 2ad336e2; the change-doc edit is in the commit that adds this file)
Verdict: spec written

Repair round 1, merge of `main`. `sdd/specs/shared/diagnostics.md` is resolved in the merge commit.

## Changed requirements

- SHARED-DIAG-004 — clarified by the merge. Second paragraph: names RH8201 and RH8203, RH8306 (`main`), and the rules of SHARED-DOC-020 (this run), and keeps `main`'s sentence that the named rules are examples. Last paragraph: keeps this run's limit on the parameters a part declares; the sentence that RH8306 reports a partial property once is gone, because thoenissen/Reihitsu#2459 made it untrue. `Uses`: SHARED-DOC-020 stays, RH8306-001 goes, because the text no longer refers to it

Change doc, `What`: SHARED-DIAG-004 names the rules next to RH8201, RH8203, and RH8306, no longer only the first two.

Checked and left as they are:

- RH8203-001 and RH8203-003 (thoenissen/Reihitsu#2461) decide which base constructor matches. The change doc's RH8203 sections are about which `<inheritdoc>` of a partial method counts; its statement that RH8203-001 covers none of those comments is still true, because the paragraph on coverage did not change.
- RH8306-001 judges each part by its own comment, the same principle as SHARED-DOC-020. It requires no element, so SHARED-DOC-020 does not cover it, and it leaves a part with several documentation comments uncovered.
- SHARED-DIAG-012 no longer names the documentation comment; no text of this run refers to that.
- RH8024 and RH8025 hold both sides' edits. RH8106-003 concerns empty `<returns>` elements and touches no statement of this run.
- `sdd/specs/requirement-ids.txt`: sorted, no duplicate, SHARED-DOC-020 once, with one heading in the specs.

## Examples for the tests

None new or changed.

## Examples checked

On the merged tree, `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF, for RH8017, RH8018, RH8020 to RH8025, RH8028, RH8029, RH8101, RH8105, RH8108, RH8203, and RH8306. Run on every block with marks of the change doc (not those under `Before`), SHARED-DOC-020, and SHARED-DIAG-004:

- Without an `<include>`: every mark of these rules is reported where it stands, and the rules an example is about report nothing else. One exception is the fixture's: the first example of the change doc does not show `I`, so RH8203 also reports the `<inheritdoc/>` of `Read`.
- With an `<include>` (two blocks in the change doc, two in SHARED-DOC-020): not confirmed on the merged tree. The script does not bring in `docs.xml`, so its results differ there. The analyzer tests with an included file have to confirm them.
- Not run: RH2102, RH7104, and RH7106 in SHARED-DIAG-004, `scripts/compile-fixture.sh`, and the `Before` blocks. No example changed.

`scripts/test.sh --project architecture`, on the merge commit plus the change-doc edit: 367 passed, 0 failed. Its build of the solution has 0 warnings and 0 errors. The analyzer tests were not run.

## Output questions

_None._ The two sides decide no output differently.

## Internal choices

- RH8306-001 leaves `Uses` of `diagnostics.md`, as on `main`; alternative: refer to it from the second paragraph, which names the rule only as an example.

## Follow-up candidates

_None._
