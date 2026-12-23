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
- Second batch, 2026-12-23, questions 1 and 2 of `03-skeptic.md`: "as recommended", option A for both.
  - S1A: the `value` of a `set` or `init` accessor counts as the last parameter, so its position counts; the outputs are column A of the table in `03-skeptic.md`. This refines 4A, which covers a lone `value` on a property.
  - S2A: all five rule pages change, with the texts of section 9 of the change doc and the two corrected texts of `03-skeptic.md` (RH8202 *Why*, RH8102 *Description*).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Take in `<param name="value">` on an indexer with a `set` or `init` accessor (thoenissen/Reihitsu#1449)? | Yes (output question 4 was answered A) | Same decision, same code, small; otherwise a property and an indexer differ | The output is decided in thoenissen/Reihitsu#1449 (P8b) | 85a4fc1 |
| 2 | Spec author | RH8202 on explicit interface implementations of every kind, properties and indexers included? | Yes | Otherwise an explicit method is reported next to a silent explicit property | Decided in thoenissen/Reihitsu#1199 Q1 | 85a4fc1 |
| 3 | Spec author | Widen RH8104 and RH8111 too? | No, they keep their declarations | The issue does not name them | Their output does not change | 85a4fc1 |
| 4 | Spec author | One shared requirement (SHARED-DOC-020) names the checked declarations by the compiler's documentation entry, instead of a list per rule? | Yes | One statement of the rule, by its cause | Spec wording only | 85a4fc1 |
| 5 | Spec author | The setter's `value` as a requirement of its own (SHARED-DOC-021)? | Yes | It decides one thing and is tested alone | Spec wording only | 85a4fc1 |
| 6 | Spec author | SHARED-DIAG-004 names the elements of one part's comment as independently written text? | Yes | Otherwise it contradicts answer 5A | Spec wording; the output is answer 5A | 85a4fc1 |
| 7 | Skeptic | `<param name="__arglist">`: RH8102, which is silent today? | Reported; SHARED-DOC-015 names `__arglist`, and section 1 of the change doc lists the input | The compiler binds no parameter to it (CS1572) | Answered pattern: thoenissen/Reihitsu#1195 Q2, the element documents something that does not exist. List in the PR | c1e7a05 |
| 8 | Skeptic | `<param name="value">` on `extension(string)`, and an element on a member of an extension block that names the receiver or the block's type parameter | Reported | The declaration has no such parameter (CS1572, CS1711) | Answered patterns: 2A, and thoenissen/Reihitsu#1195 Q2. List in the PR | 85a4fc1 |
| 9 | Skeptic | SHARED-DOC-020 names merged extension blocks next to partial parts as checked one by one? | Yes | Same cause as the parts of a partial type | Covered by 2A; wording only | c1e7a05 |
| 10 | Skeptic | SHARED-DOC-021 states that a missing description of `value` is not reported? | Yes | The title can be read otherwise | Today's output | c1e7a05 |
| 11 | Skeptic | RH8202-001 *Why* is false for a constant, a field, and an enum member | Corrected; the rule-page text is output question 2 | They do have a value | No diagnostic changes | c1e7a05 |
| 12 | Skeptic (architecture finding) | The pairing loop is copied in RH8102 and RH8109, the name filter in RH8103 and RH8110 | One shared helper each, in this run, without a new type | The run changes both copies the same way; small, in components it changes | Refactoring; the outputs are pinned by the rules' tests | 58d5f9d |
| 13 | Skeptic | Ask the output questions before the skeptic's amendment is written (departure from section 5)? | Yes; one spec-author pass carries out the amendment and the answers | The amendment is decided and changes neither question; saves one spawn | Order of work only | - |
| 14 | Spec author | RH8101-001 references SHARED-DOC-021? | Yes | Decision 10 binds RH8101 | Clarification; output as today | c1e7a05 |
| 15 | Spec checker | SHARED-DOC-015, second paragraph, reads against SHARED-DOC-021 for `value` on a settable property when read alone; amend? | No | Its coverage sentence hands `value` to SHARED-DOC-021 | Spec wording only | - |
| 16 | Lead | Spawn the issue manager only to note on thoenissen/Reihitsu#1449 that two of its items are carried out? | No; the PR names them and links the issue with `Refs` | No candidate is marked `issue` | Tracker only | - |
| 17 | Lead | `origin/main` moved after the audit (thoenissen/Reihitsu#2455, #2457, #2459, #2460, #2466) and conflicts in SHARED-DIAG-004: merge and re-audit? | Merge; the spec author resolves the conflict, then cleaner, spec checker on the merged requirement, and validator on the merged tree; no second audit | Both sides changed one paragraph and the `Uses` row of one spec, and added ledger entries; no code or test file is changed by both | Spec wording; the outputs of both sides are decided | 7b089ba |
| 18 | Spec author | SHARED-DOC-020 says each part of a partial member is checked; SHARED-DIAG-013 says nothing is reported on the defining part of a partial constructor. Amend? | Yes, as recommended: SHARED-DOC-020 names the exception and the spec uses SHARED-DIAG-013 | Two requirements must not contradict each other as written | The code follows the unchanged SHARED-DIAG-013; no output changes | 1122612 |
| 19 | Lead | `origin/main` moved again after the validator (thoenissen/Reihitsu#2456, #2461, #2468): repeat the audit and the full run? | No; merge, cleaner on the merged tree, rely on CI, and say so in the PR | No conflict; the run's own changed lines in code, tests, and rule pages are identical; the shared helper file is changed in another method | No output of the five rules depends on the new commits | e749139 |

## Follow-up candidates

- RH8104 stays silent on an empty `<param name="value"></param>` on a settable property and on an empty receiver description on an extension block (`03-skeptic.md`): `register`; damages no user code, no corpus file named.

## State

- Taken over by a new session (escalation 8 answered by the maintainer): same branch, same draft pull request, no new claim. `scripts/prepare.sh` was run; the intake check and the lane stand.
- Done: spec author, `01-spec-author.md`, verdict `shape question`; no spec or change doc written yet.
- Done: full draft, `02-spec-author.md` at 85a4fc1, change doc `Status: Draft`.
- Done: skeptic, `03-skeptic.md` at 4f00980, verdict `output question`.
- Done: amendment, `04-spec-author.md` at 45033cf, change doc `Status: Accepted`; no open output question.
- Done: tests, `05-test-implementer.md` at e150c4c (87 tests, 73 red, 14 green; no output question).
- Done: implementation, `06-implementer.md` at a7c0263 (production in 58d5f9d, +95/-81 lines, no new type); documentation tests, architecture and self-hosting tests green.
- Watch: `DocumentationAnalysisUtilities` is close to the 500-line limit of a type (about 488 by the implementer's count); check the Release build again after every merge of `main`.
- Done: cleaner, `07-cleaner.md` at 52a717a, no file changed, Release build green.
- Done: spec checker, `08-spec-checker.md` at c600d7b, verdict consistent, no findings. No open output question before the audit.
- Audited SHA: 9acee93 (full audit, `origin/main` dedcf31), `09-auditor.md` at e42bfc9, verdict findings; no production defect, no output question, no architecture finding.
- Repair round 1 of 3, open worklist, both to the test implementer: #1 (medium, same requirement: the SHARED-DOC-020 tests for comments without a documentation entry leave 13 of 20 rule/place cells uncovered) and #2 (low, PR-introduced: five test summaries of RH8202). The wording hint on SHARED-DIAG-004 is not taken up; its meaning is clear.
- Repair round 1: #1 and #2 resolved, `10-test-implementer.md` at fa8cae2 (tests in 9126eec, five new tests, no production code).
- Repair round 1: cleaner done, `11-cleaner.md` at 17ee4be, no file changed, Release build green.
- Repair round 1: spec checker done, `12-spec-checker.md` at 220c85f, consistent, no findings.
- Audited SHA: 7a1f6ac, `13-auditor.md` at 9221eb5, verdict pass; #1 and #2 closed. One repair round used.
- Done: validator, `14-validator.md` at 9d2ebf8, pass on 23984d4 (the first run was cut off by a usage limit and repeated in full).
- Done: `origin/main` 6ff1143 merged by the spec author in 7b089ba, `15-spec-author.md`; no output question.
- Decision 18 carried out in 1122612.
- Done: cleaner on the merged tree, `16-cleaner.md` at 5a84b5f, no file changed, Release build green.
- Done: spec checker, `17-spec-checker.md` at b259c90, consistent, no findings.
- Done: validator, `18-validator.md` at aef3b07, pass on 7d48035.
- `origin/main` 2ad336e merged (decision 19).
- Next step: `19-cleaner.md`; then publish (`squad/lead.md`, section 8), with a register entry for the RH8104 case. Later commits on `main` are merged only when they conflict.
- Parallel runs with claims in neighbouring rules, from the list of open pull requests: thoenissen/Reihitsu#1293 (RH8107), #1349 and #1710 (RH8306), #1711 (partial member documentation), #1352 (RH8309). Check for overlap when merging `main`.
