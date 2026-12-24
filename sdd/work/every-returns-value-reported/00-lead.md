# Run every-returns-value-reported

- Issue: thoenissen/Reihitsu#1709 (`agent-filed`; its one comment carries the agent footer and is agent text)
- Branch: `claude/charming-rubin-l080a9` (designated by the session); pull request: thoenissen/Reihitsu#2478 (draft)
- Lane: `behavior-change`. Reason: the issue asks for more diagnostics on two rules and names two output questions.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped.

## Intake check

Run with `scripts/apply-fix.sh` on `62a9563`:

- RH8107, two `<returns>` on a `void` method: only the first is reported. The goal does not hold.
- RH8202, two `<value>` on a method: only the first is reported. The goal does not hold.
- With a top-level element and one nested in `<remarks>`, both rules report only the top-level one.
- RH8107 fix: one application removes the reported element; three elements need three iterations. RH8202 fix: one application removes every `<value>` element of the comment outside samples (RH8202-003).
- The RH8107 goal contradicts an accepted change doc: `sdd/changes/2026-12/rh8107-owns-void-members.md`, *Only the first of several `<returns>` elements on a `void` member is reported* (maintainer answer for thoenissen/Reihitsu#1293). This is escalation 4. No change doc decides the count for RH8202; RH8202-001 and RH8202-002 state one per declaration.

## Maintainer answers

Batch 1, answered 2026-12-24: 1A, 2A, 3A, 4A, all as recommended. 1A reverses the answer given for thoenissen/Reihitsu#1293. The options as asked:

1. RH8107, several top-level `<returns>`: A each reported (reverses the earlier answer); B as today, and RH8107 leaves the run.
2. RH8202, several top-level `<value>`: A each reported; B as today.
3. Both rules, a nested element next to a top-level one: A nested ones reported too, outside `<code>` and `<example>`, including one inside another element of the same kind; B only the top-level ones, nested ones only when no top-level one exists.
4. RH8202 fix with one diagnostic per element: A removes only its own element, Fix All removes all; B each fix removes every `<value>` element of the comment, as today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Ask the close question alone, or with the shape questions? | Together, before the spec author | The issue names the output questions itself, and the answers decide the draft; one stop instead of two | Every visible output is asked, none decided | - |
| 2 | Spec author | A closed element inside one of the same kind without an end tag: its own diagnostic with a fix? | Yes, as change 4 of the change doc; list it under the PR's Review notes | Answer 3A names an element inside another of the same kind; the inner one has its own end tag, so the unchanged SHARED-DOC-017 does not withhold its fix | Decided by answer 3A and an unchanged requirement | 9e276a5 |
| 3 | Skeptic | Fix All must remove all elements in one application, also on a shared line | Both providers meet SHARED-DOC-018; reusing the existing `DocumentOrderFixAllProvider` is accepted | SHARED-FIX-002 is unchanged and an owner for it exists | Decided by SHARED-FIX-002 and answer 4A; the change doc lists the changed RH8202 result | - |
| 4 | Skeptic | RH8202-003 repeats the rule of SHARED-DOC-018 | It points to SHARED-DOC-018 instead | One statement of the rule | Spec wording | - |
| 5 | Skeptic | `GetFirstDocumentingTag` loses both callers | Deleted with the change, remarks that describe the old behavior updated | Dead code | Internal helper | - |
| 6 | Implementer | Both providers now hold the same three-statement `ApplyCodeFixAsync` | Left as it is; a cleanup for the register | A shared method saves about five lines; the removal rule itself already has one owner | Structure only | - |
| 7 | Spec check | The change doc does not show the RH8107 Fix All change | Repair round 1, routed to the spec author; the cleaner is skipped in it | The repair changes only Markdown | Decided by answer 1A and SHARED-FIX-002 | - |
| 8 | Validation | One default run, or its projects in two parallel streams? | Two streams: tooling tests in a worktree of the same commit, every other project of the default set in the shared tree | The session asks for slow suites to be split and run at the same time; the set of tests is the same, and separate trees keep the builds apart | Process only | - |

## Follow-up candidates

- `register` — RH8107 and RH8202 do not report an element in a second documentation comment of one declaration, while RH8204 does (`02-skeptic.md`). No user code is damaged; no hit in `src/`, `thoenissen/Scruffy` not checked, so no corpus file is named.
- `register` (cleanup) — the same `ApplyCodeFixAsync` body in the RH8107 and RH8202 code-fix providers (`05-implementer.md`).

## Next step

Audit passed (audited 69684ff); comment fixed and proven text-only (d9b2f38). Validator running; then publish (`squad/lead.md`, section 8).
