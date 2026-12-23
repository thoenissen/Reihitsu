# Lead — documentation-rules-every-declaration

- Issue: thoenissen/Reihitsu#1292 (`agent-filed`)
- Branch: `claude/issue-1292-documentation-rules-every-declaration`; draft PR: thoenissen/Reihitsu#2463
- Slug: `documentation-rules-every-declaration`
- Blocker thoenissen/Reihitsu#1260: closed as completed.

## Intake check

Run with `scripts/apply-fix.sh --diagnostics-only` on `main` at `dedcf31`, LF and CRLF. The goal does not hold yet:

- RH8102: silent for a named `<param>` on a class without a primary constructor, a parameterless constructor, a property, and a field; reported for a mismatch on `M(int a, int b)`.
- RH8103: reported on a class; silent on an interface.
- RH8109: silent for `<typeparam name="T">` on a non-generic class, a constructor, a property, and a non-generic method.
- RH8110: reported on a class and an interface. Unnamed elements (`<typeparam name="T">` was used on the constructor) were not run on a constructor.
- RH8202: silent on a class, an interface, a method, and a field.

## Lane

`behavior-change`: the issue requests new diagnostics of existing rules; a change doc is required. Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when there are candidates marked `issue`. None skipped.

## Maintainer answers

- Before the run (recorded in the closing comments of thoenissen/Reihitsu#1195 and thoenissen/Reihitsu#1199, round 7b of thoenissen/Reihitsu#912, 2026-10-20): option A for both. RH8102, RH8103, RH8109, RH8110, and RH8202 report on every documentable declaration. These comments carry the agent footer and record the maintainer's round answers.
- First batch, 2026-12-23, questions 1 to 5 of `01-spec-author.md`: "as recommended", option A for each.
  - 1A: all five rules report on an enum member.
  - 2A: all five rules report on an extension block; correctly named elements there are not reported.
  - 3A: RH8102 and RH8103 report `<param>` on a union; this reverses thoenissen/Reihitsu#1766, output question 2, for these two rules. RH8101 and RH8104 stay silent.
  - 4A: `<param name="value">` is not reported on a property with a `set` or `init` accessor; it is reported on a get-only property and an event, and another name is reported on every property.
  - 5A: RH8102 reports a `<param>` on a part of a partial type that does not carry the parameter list.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Take in `<param name="value">` on an indexer with a `set` or `init` accessor (thoenissen/Reihitsu#1449)? | Yes (output question 4 was answered A) | Same decision, same code, small; otherwise a property and an indexer differ | The output is decided in thoenissen/Reihitsu#1449 (P8b) | pending |
| 2 | Spec author | RH8202 on explicit interface implementations of every kind, properties and indexers included? | Yes | Otherwise an explicit method is reported next to a silent explicit property | Decided in thoenissen/Reihitsu#1199 Q1 | pending |
| 3 | Spec author | Widen RH8104 and RH8111 too? | No, they keep their declarations | The issue does not name them | Their output does not change | pending |
| 4 | Spec author | One shared requirement (SHARED-DOC-020) names the checked declarations by the compiler's documentation entry, instead of a list per rule? | Yes | One statement of the rule, by its cause | Spec wording only | 85a4fc1 |
| 5 | Spec author | The setter's `value` as a requirement of its own (SHARED-DOC-021)? | Yes | It decides one thing and is tested alone | Spec wording only | 85a4fc1 |
| 6 | Spec author | SHARED-DIAG-004 names the elements of one part's comment as independently written text? | Yes | Otherwise it contradicts answer 5A | Spec wording; the output is answer 5A | 85a4fc1 |

## Follow-up candidates

None yet.

## State

- Taken over by a new session (escalation 8 answered by the maintainer): same branch, same draft pull request, no new claim. `scripts/prepare.sh` was run; the intake check and the lane stand.
- Done: spec author, `01-spec-author.md`, verdict `shape question`; no spec or change doc written yet.
- Done: full draft, `02-spec-author.md` at 85a4fc1, change doc `Status: Draft`.
- Open output questions for the batch before the test implementer: 1 and 2 of `02-spec-author.md` (position of the setter's `value`; the five rule pages), plus the skeptic's.
- For the issue manager: this change carries out two items of thoenissen/Reihitsu#1449 (`value` on an indexer with a setter; RH8202 on explicit implementations), to be noted there.
- Next step: skeptic, `03-skeptic.md`; then amendment if needed, then the output questions.
- Parallel runs with claims in neighbouring rules, from the list of open pull requests: thoenissen/Reihitsu#1293 (RH8107), #1349 and #1710 (RH8306), #1711 (partial member documentation), #1352 (RH8309). Check for overlap when merging `main`.
