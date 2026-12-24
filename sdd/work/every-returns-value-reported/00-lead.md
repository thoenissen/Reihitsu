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

## Follow-up candidates

None.

## Next step

Spec author done (9e276a5). Skeptic running; then amend and accept the change doc, then the test implementer.
