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
| 1 | Spec checker | RH5030: the answered sentence reads as if `case 1: if (x) { … } break;` needed a blank line | "The `break` that ends a `case` or `default` section needs none, unless it stands inside a block." | Follows the second answer: its reason is that each sentence matches what the rule reports | Answered pattern; listed in the PR | 25f1767 |
| 2 | Spec checker | RH5020: a comment below a trailing comment is reported | "… and a comment directly below another comment line need none." | As row 1 | Answered pattern; listed in the PR | 25f1767 |
| 3 | Spec checker | RH8201:19 states a corner case the inventory missed | Remove the sentence (RH8201-002 states it) | Follows the first answer: one sentence stays only where everyday code would look like a violation, the rest goes | Answered pattern; listed in the PR | 25f1767 |
| 4 | Spec checker | `general-notes.md`: RH5601 reports a tab in a comment on a directive line, RH5202 a tab in front of a raw string's closing quotes | Keep the answered sentence | Corner cases, which pages leave out; RH5202's page states its own | The answered text stays | - |
| 5 | Spec author | Passages without an inventory row listed in `05-spec-author.md` (RH8201:19 lead-in and :31, exact limits, RH7003, RH7305/RH7305A, RH8308, RH8501, RH8402, RH5112, RH5401) | Keep all | They state the rule's normal scope or an accepted form, which `create-rule-doc.md` asks for in prose | Nothing changes on the pages | - |

## Follow-up candidates

- `01-spec-author.md`: clarify RH5530-001 and RH5531-002 for one-line owners whose accessor has a body and one-line events. Behavior matches the pages, no damage, no hit in `src/`; to be decided.

- `02-spec-author.md`: `create-rule-doc.md`, *Rule page vs. general notes*, does not list the new general-notes statement on strings and comments. Process; `issue` — filed as thoenissen/Reihitsu#2430.
- RH5530-001/RH5531-002: `register` (no corpus hit, no damage).

## State

PR #2428. Repair round 1 written (25f1767). Running in parallel: a fresh spec checker (`07-spec-checker.md`, no builds) and the validator (`08-validator.md`). Then publish: note, register entry for RH5530/RH5531, delete this folder.
