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

Second answer: "as recommended, use the corrected wording for all seven". The seven approved sentences are replaced as follows:

| Page | Text now |
|---|---|
| RH2004 | Members of an interface other than nested types, and partial methods, are not reported. |
| RH5038 | A comment inside the block body of a lambda argument is not reported. |
| `general-notes.md` | Apart from the documentation rules (`RH8###`), rules about blank lines, tabs, and spaces do not report anything in it. |
| RH5030 | A `break` directly under its `case` or `default` label needs none. |
| RH1002 | `Contains` and `SequenceEqual` are checked only as LINQ methods on in-memory collections, not as methods of a type of their own such as `List<T>.Contains`. |
| RH7308 | A nested type inside a region is not reported, whatever the label. |
| RH6017 | ..., with no space in between on the same line. |

The two wording fixes the spec author made on RH5021 and RH4001 were shown in the same message and not objected to.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- `01-spec-author.md`: clarify RH5530-001 and RH5531-002 for one-line owners whose accessor has a body and one-line events. Behavior matches the pages, no damage, no hit in `src/`; to be decided.

- `02-spec-author.md`: `create-rule-doc.md`, *Rule page vs. general notes*, does not list the new general-notes statement on strings and comments. Process; `issue`.
- RH5530-001/RH5531-002: `register` (no corpus hit, no damage).

## State

PR #2428. Second answer recorded. Next: spec author puts in the seven sentences (`03-spec-author.md`), then merge main if behind, spec checker, validator, issue manager, publish.
