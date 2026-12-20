Role: spec checker
Commit: 78ac648
Verdict: consistent

The prompt carried no intended fix or verdict; none was used.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
_None._

## Checked
1. Change doc: ok — N/A; tooling lane, no intended product behavior changes, no change doc needed.
2. Specs match the diff: ok — the diff touches no spec; the rule has one statement (`squad/maintainer.md`, *Ask unless an example decides it*), and every other file points to it. No leftover "rare shapes are the lead's" text or anchor remains in process files.
3. IDs: ok — N/A, no requirement changed.
4. Code owners: ok — N/A, no spec header touched.
5. User documentation: ok — N/A, no rule page touched.
6. Open questions: ok — none raised; the implementer's reading of "example" (decision 1) is recorded in `00-lead.md` under *Decisions taken*.
7. Requirements covered: ok — N/A, `sdd/specs/` not touched, architecture project not run.
8. Test tags: ok — N/A, no tests added.
9. Nothing left behind: ok — `sdd/work/` holds only this run's directory (the lead deletes it before publishing).

Issue goals 1 (rule in `squad/maintainer.md`, pointers updated, follow-up filter limited to issue vs. register), 2 (lane claim at intake in `squad/lead.md` section 3) and 3 (escalation-10 recommendation in `sdd/policy.md`) are each stated once in the diff. The goal-1 wording "answered pattern whose reason gives exactly one output" is carried by the existing answered-pattern paragraph, which this diff did not change.
