Role: spec checker
Commit: 3524cf0
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used. Scope: the whole diff `origin/main...HEAD`, with attention to the repair commit e794e58.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: not required and none present; the diff changes process text only (`squad/**`, `sdd/policy.md`, `AGENTS.md`), no shipped surface. ok.
2. Specs: the diff touches no file under `sdd/specs/`; no spec states the changed process text. ok.
3. IDs: no requirement added, changed, or retired; `sdd/specs/requirement-ids.txt` untouched. ok.
4. Code owners: no spec header touched. ok.
5. User documentation: no rule page affected. ok.
6. Open questions: no spec author or skeptic handover exists in this tooling run; the implementer handovers hold none; `Follow-up candidates` is none. ok.
7. Not run: no spec touched, so the architecture test project does not apply. `scripts/lane-check.sh tooling`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. No tests apply to Markdown process files.
8. Not applicable: no test added.
9. `sdd/work/` holds only this run's folder (`ask-unless-example-decides`), which the lead deletes before publishing.

Repair e794e58 read against `00-lead.md` decisions 2-4: `squad/maintainer.md` states the rule once (bold *Ask unless an example decides it*, which is also the *resolved* paragraph); no second statement and no stale pointer to the removed rare-shape paragraph remain (`rg` over `squad`, `sdd/*.md`, `.claude`, `AGENTS.md`, `CLAUDE.md`). `squad/lead.md` section 5 (line 125) and section 8 step 6 agree with it. The intake claim in section 3 is limited to tests, bug fix, and tooling issues, and the correction wording is "change the claim to the lane the lane check names". The escalation-10 recommendation in `sdd/policy.md` matches `squad/maintainer.md` line 23. The follow-up filter facts are removed for output questions in `AGENTS.md`, `squad/README.md`, `sdd/policy.md`, and the skeptic and spec-author templates, consistently.
