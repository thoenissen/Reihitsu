# Lead — region-name-casing

- **Issue:** thoenissen/Reihitsu#1354 (`agent-filed`: its goals are proposals)
- **Branch:** `claude/issue-1354-region-name-casing`; **PR:** thoenissen/Reihitsu#2464 (draft)
- **Lane:** behavior-change. The issue asks for changed diagnostics and changed formatter output, so a change doc is required.
- **Roles run:** all of the lane. **Skipped:** none.

## Intake check

Run on `main` (dedcf313): `scripts/format.sh` writes `#region MyBase`, `#region IFoo`, `#region Fields`, and `#region Äpfel und birnen` for the issue's four inputs. The formatter goal does not hold yet, so the run goes on.

## Maintainer answers

Recorded before the run in thoenissen/Reihitsu#1304 (question 5) and thoenissen/Reihitsu#912 (round 8, item 10), as the issue reports them:

- Region names that a rule prescribes are ignored by the region-naming rules.
- The formatter no longer changes the casing of region names.
- RH7302 keeps reporting, and its fix keeps capitalizing, every other description that starts with a lower-case letter.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Retire FMT-REGION-001 or turn it into its opposite | Retire it and add FMT-REGION-008 | An ID keeps its meaning | Requirement IDs are internal | 35237cb |
| 2 | Spec author | Where the prescribed name is defined | Once, in SHARED-REGGROUP-007 | One statement of the rule | Spec ownership is internal | 35237cb |
| 3 | Skeptic | Architecture finding: a second owner for "which types a type's members come from" next to `GetOverrideRegionNames` in `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase` | One owner in this run: the override names of a type are collected in one shared place that RH7405-RH7408 and the new check both use; no private copy | A narrow fix would itself add a copy, and the components are already in the run | RH7405-RH7408 keep their diagnostics | pending |
| 4 | Skeptic | What SHARED-REGGROUP-007 names as the source of a name | The cause, a member that a grouping rule checks; record parameters, synthesized record members, and operators prescribe nothing | A list of kinds misses members | The recorded answer covers only names RH7401-RH7412 require; these cases stay as on `main` | pending |
| 5 | Skeptic | The broad second paragraph of SHARED-REGGROUP-007 | Name the affected rules as a complete list | It contradicts RH7311-001 | Wording only; which rules are on the list is asked | pending |
| 6 | Skeptic | README row of RH7302 under *Formatter*, and `RH7302RegionsShouldStartWithAUpperCaseLetterFormatterTests` | Change the row and remove the test class in this run (its input moves to the formatter tests); the change doc says so | The formatter no longer clears RH7302 | Follows from the recorded answer on the formatter | pending |
| 7 | Lead | Amendments 3 to 6 before the questions, or together with the answers | Together, in one spec-author pass; a departure from the order in `maintainer.md` | The open answers rewrite the same requirement | Ordering only | - |

## Follow-up candidates

- `register` - RH7405 reports the implementation of an interface in the region RH7409 requires, when a base type and an interface share a simple name; from 02-skeptic.md. No damage to user code, no hit in `src/`; Scruffy not searched.
- RH7308 (from 01-spec-author.md) is now output question 1 of the first batch.

## Open output questions (first batch, asked in the chat)

1. RH7308 and a prescribed name (02-skeptic.md, question 1)
2. RH7311 and two prescribed names that differ only in casing (02, question 2); neighbour: only one of the two is prescribed, still reported
3. Region and override in an excluded branch (02, question 3)
4. The name decides, not the region's content or place; members in a generated part count (visible change 3 of the change doc)
5. RH7302 rule page (01, question 2)

Visible changes 1, 2 and 4 of the change doc rest on the recorded answers and are not asked.

## State

- Finished: claim, intake check, `scripts/prepare.sh`, spec author (01), skeptic (02).
- Waiting for the maintainer's answers to the first batch.
- Next: one fresh spec-author pass with the answers and decisions 3 to 6, change doc to `Accepted`; then the test implementer.
