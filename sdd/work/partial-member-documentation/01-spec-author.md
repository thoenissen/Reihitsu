Role: spec author
Commit: 83a12a0f2559e9f4a2c64ab5a216ae5309a2a36a
Verdict: spec written

The commit is the merge of `main` (e810b121) into 488090c9. The prompt carried no intended fix, cause, or hoped-for verdict to set aside.

## Changed requirements

- SHARED-DOC-022 — A part of a partial member is judged by its own documentation — the run's former SHARED-DOC-020, renumbered by decision 1; its text and examples are unchanged. It stands behind SHARED-DOC-021 in the spec and in `requirement-ids.txt`.
- SHARED-DOC-020 and SHARED-DOC-021 — `main`'s, unchanged in ID and text.
- SHARED-DIAG-004 — clarified: the second paragraph names both kinds of text, a missing element as the rules of SHARED-DOC-022 judge it (run) and the elements of a part's comment as the rules that use SHARED-DOC-020 judge them (`main`). `Uses` names both IDs.
- RH8101-001 — holds `main`'s sentence on the `value` of a setter and the run's paragraphs on parts; `Uses` names SHARED-DIAG-013, SHARED-DOC-021, and SHARED-DOC-022.
- SHARED-DOC-001, -005, -011, -012, RH8017-001, RH8018-001, RH8020-001 to RH8025-001, RH8028-001, RH8029-001, RH8105-001, RH8108-001 — the reference is now SHARED-DOC-022, nothing else.
- `element-documentation.md`, header — `Uses` is the union of both sides; the introduction holds both sides' additions.
- `sdd/changes/2026-12/partial-member-part-documentation.md` — its three references and the affected-requirements row now name SHARED-DOC-022.

Every remaining SHARED-DOC-020 in `sdd/` outside this directory means `main`'s requirement: RH8102, RH8103, RH8109, RH8110, RH8202, SHARED-DIAG-004, and `main`'s change doc.

Nothing was lost: every file that only one side changed equals that side, except the 13 run files with the new ID. In the four conflicted files, the lines that differ from a parent are the ones the other side changed, and the combined ones named above. No file under `src/` or `tests/` was changed by both sides.

## Both sides against each other

No statement of one side is made untrue by the other. The run's requirement is about an element that is missing, `main`'s are about an element that is there, and both judge each part by the comment it carries. Both leave out the defining part of a partial constructor (SHARED-DIAG-013). The `value` of a setter is no parameter for RH8101 (SHARED-DOC-021), on a part of a partial indexer as well. For a partial type, SHARED-DOC-015 judges the elements each part writes, and SHARED-DOC-022 leaves missing elements uncovered, as before.

## Examples for the tests

None new. The tags of existing tests follow the ID:

- `PartialMemberDocumentationTests` (34 lines) and `PartialMemberOpenDocumentationTests` (9 lines): every SHARED-DOC-020 becomes SHARED-DOC-022.
- The tests of RH8102, RH8103, RH8109, RH8110, and RH8202 are `main`'s and keep SHARED-DOC-020; the test of RH8101 keeps SHARED-DOC-021.
- Production comments, for the cleaner: `XmlDocumentationExpander.cs`, lines 21 and 163, become SHARED-DOC-022. `DocumentationAnalysisUtilities.cs`, lines 98 and 282, are `main`'s and stay.

## Examples checked

`scripts/apply-fix.sh --diagnostics-only` on the merged code, for RH8017, RH8020, RH8022, RH8101, RH8102, RH8103, RH8105, RH8108, RH8109, RH8110, and RH8202, over the 29 C# blocks of SHARED-DOC-015, -020, -021, -022, RH8101, RH8105, and RH8108:

- All 116 diagnostics these examples mark for the rules above are reported at the marked position; no fixture has a parse error.
- RH8102, RH8103, RH8109, RH8110, and RH8202 report nothing on the examples of SHARED-DOC-022.
- The rules an example is about report something it does not mark only in the examples with `docs.xml` and in the generated file: the runner gives a fixture no included file and turns the generated-code check off. For those, the existing tests are the proof.
- Not run: RH8018, RH8021, RH8023, RH8024, RH8025, RH8028, RH8029, `scripts/compile-fixture.sh`, and the architecture tests, which cannot pass before the test tags have the new ID. No example text changed in the merge.

## Output questions

_None._

## Internal choices

- SHARED-DIAG-004 lists the run's and `main`'s kinds of text next to each other instead of merging them into one phrase, because they apply to different rules and `main`'s includes the parts of a partial type; the alternative was one phrase for both.

## Follow-up candidates

_None._
