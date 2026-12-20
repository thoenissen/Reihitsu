# Lead — rule-pages-withheld-fixes

- Issue: thoenissen/Reihitsu#2287 — `agent-filed` (goals are proposals). Milestone 1.9.0.
- Branch: `claude/kind-einstein-mb863u` (session-designated). Draft PR: #2367.
- Slug: `rule-pages-withheld-fixes`
- Lane: **docs**. Reason: the issue changes rule pages under `documentation/rules/` and, where needed, analyzer specs — text only. If the spec author adds a requirement to an enforced spec, it needs a covering test and the lane widens to tests (`squad/lanes.md`).
- Roles: spec author → spec checker → validator (the diff touches rule pages, so the validator runs). Skipped by the docs lane: skeptic, test implementer, implementer, cleaner, auditor.
- Intake check: text goal, read on `main` at 4826d71. Does not hold yet: `documentation/rules/RH5103.md:22` still states a withheld fix ("No code fix is offered when a stray semicolon separates the statements"); further pages hold sentences of the same kind. The run goes on.
- Maintainer clarifications: the only issue comment is agent text (triage note: milestone 1.9.0, own docs run after v1.8.0); no maintainer clarification.

## Maintainer answers

- Q1 (rule pages drop withheld-fix sentences): A — the new texts are fine. But the appended sentence "The code fix does this for you." is unnecessary (the fix has nothing else to do); keep the pages clean, i.e. delete only, append nothing. Also: a general note in `general-notes.md` that only safe fixes are applied is enough. Both points asked back for confirmation with concrete text (new rule, `asking-the-maintainer.md`).
- Confirmation 1: OK — remove the sentences and append nothing on the 30 pages where "The code fix does this for you." was appended; pages that described the fix before keep their original sentence (RH5417 keeps "The code fix applies this change automatically.").
- Confirmation 2: A — `documentation/rules/general-notes.md`, *A diagnostic without a code fix*, becomes exactly: "Some violations can only be corrected by hand. A code fix is offered only where it can change the code safely; where the change could alter what the code does, or the corrected name would collide with a name that already exists, the diagnostic is reported without a code fix. This is intended behavior, not an error in the rule."

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 (overruled by Q1 answer) | spec author | Append "The code fix does this for you." where a deletion left a fix page silent about the fix | Accept | `create-rule-doc` requires *How to fix it* to say whether the fix does it | Part of the rule-page change asked as output question 1 (the shown *After* carries it) | 11b85ca |
| 2 | spec author | RH5417: drop the list of member kinds the fix applies to | Accept | The list states the withheld fix by omission | Part of output question 1 | 11b85ca |
| 3 | spec author | No spec change | Accept | Each removed behavior is already a requirement (handover table) | Specs are internal | 11b85ca |

## Follow-up candidates

- Rule pages still state rule-specific exceptions to what is reported (RH3001:24, RH1002:24, RH7310:12, RH8203:16, RH8306:37-39, others) — `01-spec-author.md` — `issue`: a documentation defect against `create-rule-doc` on a visible surface, not code behavior, so the code-behavior conditions of the filter do not apply and it is not a cleanup.

## State

- Last step: validator pass at a555349 (handover 6bfcbcd); lane check confirmed docs. Validated SHA: 6bfcbcd.
- Next: issue manager (1 candidate), note, delete sdd/work, trigger commit, PR.
