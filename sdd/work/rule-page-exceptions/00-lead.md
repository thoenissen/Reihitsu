# rule-page-exceptions — lead

- Issue: thoenissen/Reihitsu#2370, `agent-filed` (goals are proposals).
- Branch: `claude/blissful-lovelace-f21yk3`. PR: see *State*.
- Intake check: text goal, read on `main` (3eba3a46): does not hold yet; about 52 pages have an *Exceptions* section, and others state exceptions in *Description* or under *Exclusions*, *Exemptions*, *Scope*.
- Lane: docs — only `documentation/rules/` pages change. Widens to tests if a removed behavior is not yet a requirement of its spec.
- Roles run: spec author, spec checker, validator (rule pages touched), issue manager if there are candidates. Skipped by the lane: skeptic, test implementer, implementer, cleaner, auditor.
- Maintainer clarifications: none on the issue; its one comment is agent text.

## Earlier maintainer answers that bear on it

- thoenissen/Reihitsu#2287 (PR #2367): withheld-fix sentences were removed from the pages; no sentence such as "The code fix does this for you." is appended in their place.
- thoenissen/Reihitsu#1053 (PR #2415) and PR #2426: a paragraph on each RH8001–RH8036 private/non-private page says which declarations count as private. It was put there on the maintainer's answer and stays.

## Maintainer answers

The maintainer answered the batch of ten output questions with "as recommended": option A of every question 1 to 10 in `01-spec-author.md`, *Output questions*, with the texts and page lists shown there. The table *Clear changes, for the complete visible change* was shown in the same message for information, and nothing in it was objected to.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- `01-spec-author.md`: clarify RH5530-001 and RH5531-002 for one-line owners whose accessor has a body and one-line events. Behavior matches the pages, no damage, no hit in `src/`; to be decided.

- `02-spec-author.md`: `create-rule-doc.md`, *Rule page vs. general notes*, does not list the new general-notes statement on strings and comments. Process; `issue`.
- RH5530-001/RH5531-002: `register` (no corpus hit, no damage).

## State

PR #2428. Pages written (f94cea8). Seven approved texts turned out wrong or imprecise (`02-spec-author.md`, *Approved texts that do not fit*, plus RH6017); a second question with corrected wording is asked in the chat, waiting. Next: record the answer, continue the spec author with the wording fixes, then merge main if behind, spec checker, validator, issue manager, publish.
