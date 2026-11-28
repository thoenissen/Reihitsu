Role: spec checker
Commit: d9130b5
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. This is the check after repair round 2 (handovers 09 to 13, change doc `sdd/changes/2026-11/squad-fewer-repair-rounds.md`).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | None | - |

## thoenissen/Reihitsu#2005
Checked: the repair moves no requirement. Auditor findings 1, 2, 6 and 7 hold in the files: `AGENTS.md:49` and the five role files read `sdd/formatter-architecture.md` for every code fix (the spec author's wording is "a formatter spec or the spec of a code fix"); the five non-formatter assembly bullets are gone from `sdd/formatter-architecture.md`; `CLAUDE.md` no longer says "single source". The lane table in `scripts/README.md:160` names the three agent-instruction files under tooling and matches `LaneClassifier`. `scripts/lane-check.sh tooling`: "LANE CHECK: confirmed — claimed tooling, diff needs tooling". The shared helper `TemporaryDocuments` (finding 4) and the `.git` fixtures (finding 5) are tests the test implementer's table (10) lists, and no requirement tag is involved.

## thoenissen/Reihitsu#2007
Checked: `squad/notes/README.md:10` now names the squad parts and `sdd/` process files as homes (finding 8). No other part was touched in this round.

## thoenissen/Reihitsu#2008
Checked: the process change doc exists, is `Accepted`, says `Affected requirements: none — process change`, has `Visible output changes` ("None") and `Decisions`, has no task list, and its `Depends on` link resolves. Its content matches the files: the picked-element exemption (`squad/failure-classes.md:159`, `squad/roles/test-implementer.md:45`), the `shape` marker's consumer (`squad/lead.md:116`), the single home of refuse-at-repeat in `squad/findings.md`, and the parsed-only wording in `squad/roles/spec-author.md:53-54,88`. Scope to #2008 only is lead decision 15; #2005 and #2007 move text and add no rule, which fits `squad/notes/README.md`.

## Checked
1. Change doc: ok. Required for the rules from notes (#2008) and present; none required for #2005, #2007, or the lane classification, since no requirement changes.
2. Specs match the diff: ok. The 13 `sdd/specs/` edits only re-point `AGENTS.md` section references to `sdd/policy.md`. No requirement text changed.
3. IDs: ok. No ID added, and `sdd/specs/requirement-ids.txt` is unchanged.
4. Code owners: ok. `SpecConsistencyTests` ran inside the architecture project.
5. User documentation: ok. No rule page and no diagnostic changed.
6. Open questions: ok. None open. Decisions 11 to 15 are recorded in `00-lead.md`, and the one follow-up (a fixture compile script) is listed there.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 278, Skipped: 0, Total: 278". No new active requirement.
8. Requirement tags: ok, not applicable. No requirement is added or newly tagged.
9. Nothing left behind: ok. `sdd/work/` holds only `squad-read-cost`.
