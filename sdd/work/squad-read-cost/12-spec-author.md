Role: spec author
Commit: ad3e2cc
Verdict: change doc written

Status follow-up: the lead accepted the change doc as written, scoped to #2008 (`00-lead.md` decision 15); `Status` is now `Accepted`.

Repair round 2, auditor finding #9 (`00-lead.md` decision 13). My prompt carried no intended fix, suspected cause, or hoped-for verdict. It named the task and asked me to decide the doc's scope myself.

## thoenissen/Reihitsu#2008

### Change doc
`sdd/changes/2026-11/squad-fewer-repair-rounds.md`, `Status: Draft`, `Affected requirements: none — process change`, `Depends on` the earlier squad change doc `squad-refuses-by-cause-and-checks-its-text.md` (that doc first asked the spec author to run examples through the scripts). It records the three rules the diff adds: the six matrices with who applies them, the `shape question` verdict and first batch, and the example-check step with `Examples checked`. It also records why they were added (run notes 2026-11-03 to 2026-11-28, repeat-spawn share from #1982). Its *Decisions* cover the departures: decisions 7–9, and the repair-round adjustments to auditor findings #10, #11, #12 and #13. It names no note (`squad/notes/README.md`, *Never referenced*). It lists no visible output change, so the lead can set `Accepted`.

### Why only #2008
- `squad/notes/README.md` requires a process change doc for "a rule that comes out of notes". #2008 is one: it cites the run notes as its source and adds new rules.
- `sdd/README.md` requires a change doc only when intended behavior changes. No spec requirement or surface changes in this run.
- #2005 and #2007 move text. Their source is the #1982 measurement, not notes, and their issues say "No rule changes meaning". The auditor's line comparison confirmed that (09, *Moved text*). So neither rule above applies to them. The required-reads sections they add are what makes the move work, not new rules.
- The repair-round lane classification (decision 12) adds no new rule either. It keeps the tooling gate that the moved agent instructions had in `AGENTS.md`. Its reason is recorded in `scripts/README.md` and `00-lead.md`. I left it out for that reason. If the lead reads it as a new process rule, it is one paragraph to add to *What*.

### Checks
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 278` (link scan and note-reference test included).

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None — the doc has no C# examples._

## Output questions
_None._

## Internal choices
- Scope: one doc for #2008 only, not for all three issues (reasons above). Alternative: one doc for the whole run.
- `Status: Draft`, set by the lead, as `sdd/README.md` says. Alternative: `Accepted` now, since it lists no visible output change.

## Follow-up candidates
_None_ beyond the open one in `00-lead.md` (a fixture compile script). The doc names that script as a follow-up.
