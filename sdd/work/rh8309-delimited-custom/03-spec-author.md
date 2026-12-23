Role: spec author
Commit: 875fcfe
Verdict: change doc written

All seven answers and both internal points of `02-skeptic.md` are in the spec, the ledger, and the change doc (`Status: Accepted`). No output question is left. The requirement IDs changed: use the list below, not the IDs of handovers 01 and 02.

| ID in 01 and 02 | ID now |
|---|---|
| RH8309-008 (no fix for `/** */`) | dropped by answer 1C |
| RH8309-009 (documents nothing) | RH8309-008 |
| RH8309-010 (custom element) | RH8309-009 |

## Changed requirements

- RH8309-001 — An element out of the prescribed order is reported — changed (`/** */` comments; tag names compared alike in both forms, 7A)
- RH8309-002, RH8309-003 — unchanged
- RH8309-004 — The fix sorts the elements into the prescribed order — changed (`/** */` comments, 1C; custom elements moved to RH8309-009)
- RH8309-005 — The fix is withheld for text, comments, and other nodes beside the elements — changed (holds for `/** */`; the leading `*` is no text)
- RH8309-006 — The fix is withheld for a comment that does not start its own line — changed and retitled (`/**`), clarified (an ordinary comment in front of it on the line withholds the fix as code does; today's behavior for `///`)
- RH8309-007 — The fix is withheld for a later documentation comment — clarified (a comment before it that documents nothing counts; today's behavior, pinned by two tests)
- RH8309-008 — A comment that documents nothing is not reported — added (both forms, 6C)
- RH8309-009 — A custom element moves with the element before it — added (both forms, 2A, 3A, 4A)

Change doc: `sdd/changes/2026-12/rh8309-delimited-comments-and-custom-elements.md`.

Other specs: none is stale. SHARED-DOC-004 and SHARED-DOC-017 name RH8309 and hold for both comment forms; SHARED-COMMENT-001 already defines "documents nothing"; FMT-DOC-012 binds the formatter only. The rule page, the package README row, `sdd/specs/README.md`, and the resource texts stay.

## Examples for the tests

| Requirement | Examples |
|---|---|
| RH8309-001 | second (`/** */` on several lines, on one line, behind code) |
| RH8309-004 | first (new place of `<custom>`), third (`/** */`: four layouts, before and after) |
| RH8309-005 | member `I` |
| RH8309-006 | members `E` and `F` of the first; the second (code only behind the comment, fixed) |
| RH8309-007 | second (`/** */` behind `///`; behind a comment that documents nothing) |
| RH8309-008 | both (not reported; reported although a comment or a blank line follows) |
| RH8309-009 | all three |

Without an example in the spec, because the spec leaves open which spellings count: the input of question 7 in `02-skeptic.md` for the sentence of RH8309-001 that both forms compare tag names alike; its outputs are in the change doc.

The input tables of `02-skeptic.md` still list useful candidates. Their expected results change in these points: `/** */` comments get the fix; a `///` comment that documents nothing is not reported either; Fix All sorts `/** */` comments too.

Existing tests the change contradicts, both in `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzerTests`:

- `VerifyCustomElementBetweenCanonicalElementsStaysPinnedWhileCanonicalElementsAreReordered` (RH8309-009)
- `VerifyFixSortsTheElementsAroundACustomElement` (RH8309-004, RH8309-009)

The other 59 tests of the class passed in the trial build below.

## Examples checked

Every `csharp` block of the spec (26) and the change doc (12) was its own file. `scripts/compile-fixture.sh`: 38 of 38 compile. `scripts/apply-fix.sh RH8309`, with and without `--diagnostics-only`, LF and CRLF, ran on the branch and in a throwaway worktree (deleted) with the behavior built in; no `parse-error`, `invalid-result`, `not-converged`, or `line-ending-drift`. The outputs were written from the answers first and compared afterwards.

- RH8309-001 to RH8309-009, trial build: the reported spans start where the examples mark them, every fix result equals the example's second block, and every "no code fix is offered" example is `no-fix-offered`.
- Change doc: every "Before" equals the output on the branch, every "After" equals the trial build.
- Checked beside the examples: `/* c */ /// <remarks>…` gets no fix today; a `///` comment in front of a namespace is reported and fixed today and not reported in the trial build; a `/** */` comment closed with `**/` on its own line is sorted.

`scripts/test.sh --project architecture`: 366 passed, 1 failed — `EveryRequirementOfAnEnforcedSpecIsCovered`, because no test covers RH8309-008 and RH8309-009 yet.

## Output questions

_None._

## Internal choices

- The two added requirements take the numbers 008 and 009. `sdd/README.md` says IDs are never reused but does not name IDs of an unmerged branch; the CI check compares the ledger with the base branch, so an ID counts as issued once it is merged. Alternative: keep 009 and 010 and leave a gap, which no prefix in the ledger has.
- RH8309-006 names everything that is not white space in front of the comment, not only a token: answer 1C keeps the fix withheld where it is for `///` today, and that includes an ordinary comment on the line. Alternative: leave that case uncovered.
- RH8309-001 uses SHARED-COMMENT-001 to decide which comments document a declaration, because SHARED-DOC-004 leaves a comment separated by an ordinary comment or a directive open.
- RH8309-004 leaves several elements on one `///` line uncovered, as before; the answers do not touch it.

## Follow-up candidates

_None._
