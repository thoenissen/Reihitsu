Role: spec author
Commit: 7b089ba8551dc832d5a558d0490d93101fe0e644 (merge of `origin/main` at 6ff1143 into 3121274); 1122612 (amendment after decision 18)
Verdict: spec written

The merge conflicted in `sdd/specs/shared/diagnostics.md` only. `requirement-ids.txt` is the only other file both sides changed.

## Changed requirements

- SHARED-DIAG-004 — A partial declaration is one declaration — merged. Both sides extended the list in the second paragraph. It now names, in one list: the accessibility modifier (RH7104); the order of the modifiers (RH7105, RH7106); the documentation comment of a part of a partial member (RH8201 and RH8203 for `<inheritdoc>`, RH8306 for the wording of the summary — from `main`); and the elements of the documentation comment of a part of a partial type or member (the rules that use SHARED-DOC-020 — from this run). The sentence "The rules named here are examples, not a complete list." from `main` follows. The rest of the paragraph is the same on both sides.
- `Uses` row of the same spec: SHARED-DOC-020 added (this run), RH8306-001 removed (`main`; no text of the spec references it any more).

What `main` changed elsewhere in that spec merged without a conflict and is unchanged: the last sentence of SHARED-DIAG-004 before its *Why* is gone, its RH8306 example is added, and SHARED-DIAG-012 has lost its documentation-comment wording and RH8306 example.

- SHARED-DOC-020 — Documentation elements are checked on every declaration that can be documented — clarified (decision 18, 1122612): the first paragraph ends with "The defining part of a partial constructor is not checked, as SHARED-DIAG-013 states." SHARED-DIAG-013 is added to the `Uses` row of `element-documentation.md`. The output is today's.

`requirement-ids.txt`: against dedcf31, exactly RH8106-003, RH8309-008, RH8309-009 (`main`), SHARED-DOC-020, and SHARED-DOC-021 (this run) are added; nothing is removed; ordinal order confirmed with `sort -c`.

## Text of this run against main

The merge made no text of this run stale. The first bullet of *What* in the change doc got the exception of decision 18: "Neither is one on the defining part of a partial constructor, as SHARED-DIAG-013 states." Its other statements about parts name partial types only and stay. Compared with what `main` brought:

- RH8306 (each part of a partial property or indexer): the same reading as SHARED-DOC-020, which checks each part on its own.
- RH8309 (`/** */` comments, comments that document nothing): SHARED-DOC-020 names the same places without a documentation entry as SHARED-COMMENT-001. RH8309 leaves the order of `<param>` and `<typeparam>` among themselves to RH8102 and RH8109, as before.
- RH8106 and RH8107 (`void` members): `<returns>` only, which no text of this run judges.
- RH5108: a layout rule; no overlap.
- Change doc and the pages of RH8102, RH8103, RH8109, RH8110, and RH8202: no sentence names a behavior `main` changed; `main` touched none of these pages.

## Examples for the tests

_None new._

## Examples checked

On the merged tree, with fixtures outside the repository, LF and CRLF, all compiling (`scripts/compile-fixture.sh --lang-version preview`: 3 compiled, 0 with errors):

- SHARED-DIAG-004, RH8306 example (`P`, `Q`), with a `<param>` and a `<value>` added on both parts of `P`: `scripts/apply-fix.sh --diagnostics-only` reports RH8306 on both parts of `P` and the implementing part of `Q`, and RH8102 and RH8202 on both parts of `P`. Both sides of the merged paragraph hold together.
- SHARED-DOC-015, partial type: RH8102 on the second part only; matches.
- `/** */` comments: RH8102 reports `value` on a get-only property and not on a settable one; RH8202 and RH8309 both report on one comment; on an accessor, none of RH8102, RH8202, and RH8309 reports.
- SHARED-DOC-020, partial constructor with the same wrong `<param>` and `<value>` on both parts: RH8102 and RH8202 report on the implementing part only; matches the added sentence.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed, on the merge and again on the amendment.

The analyzer tests were not run in this step.

## Output questions

_None._

## Internal choices

- `Uses` drops RH8306-001 although this run's side still listed it: `main` removed the only sentence that referenced it, and SHARED-DIAG-004 names RH8306 by its rule ID.
- SHARED-DOC-020 contradicted the unchanged SHARED-DIAG-013 on the defining part of a partial constructor, as written; the code follows SHARED-DIAG-013. Accepted as decision 18 and carried out in 1122612. Alternative: leave it, since SHARED-DIAG-013 applies to every rule without being listed.

## Follow-up candidates

_None._
