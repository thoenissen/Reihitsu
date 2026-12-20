Role: spec checker
Commit: 9564a34
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| none | | | | |

Note (not a finding): the run is a clarification and dead-code removal, so check 1 would not require a change doc by itself. The doc exists because `sdd/formatter-architecture.md` is a tooling path and no lane admits production next to tooling without one (`00-lead.md` decision 5). It follows the format: Status Accepted, `Visible output changes` (none), `Decisions`, no task list.

## Checked
1. ok (see note; doc is Accepted, lists no visible output change, so no maintainer answer is owed)
2. ok: the reworded non-goal states behavior the diff keeps (FMT-SWITCH-001, -008, FMT-BREAK-008); no requirement added or changed
3. ok: no ID touched
4. ok: no spec header or owner changed; the dropped guard name is gone from the ownership map and no reference remains
5. ok: no rule page affected
6. ok: no output questions in 01 or 02; no follow-up candidates
7. ok: `scripts/test.sh --project architecture`: Passed 331, Failed 0, Total 331. No new requirement, so no new covering test is owed
8. ok: the new and renamed tests carry the tags the table lists; the new test is untagged by design (input unreachable through the pipeline), and no `Examples for the tests` were named
9. ok: `sdd/work/` holds only `switch-brace-dead-path`; the lead deletes it before publishing
