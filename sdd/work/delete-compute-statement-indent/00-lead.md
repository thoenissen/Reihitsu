# Lead — thoenissen/Reihitsu#2288

- Issue: thoenissen/Reihitsu#2288 "Reihitsu.Core: delete ComputeStatementIndentLevel and its tests" — `agent-filed` (goals are proposals). Labels: maintenance, agent-filed. Milestone 1.9.0.
- Maintainer clarifications: none. The only comment is a triage note carrying the agent footer (milestone 1.9.0, small own run) — agent text, not a clarification.
- Slug: `delete-compute-statement-indent`
- Branch: `claude/zen-cori-0dvv62` (session-designated). Draft PR: thoenissen/Reihitsu#2366.
- Intake check: none — the goal is deleting an internal method; no repository script runs that input and it is not a text goal. The skeptic keeps the premise check (that no production caller remains).
- Lane: bug-fix — the diff holds a production path (`src/Reihitsu.Core/SyntaxIndentationUtilities.cs`) and test paths, no change doc; no visible surface changes (Core is internal, `sdd/policy.md`, *Supported inputs*).
- Roles run: skeptic → test implementer (repoints the two tests, decision 3; no reproduction exists for dead code) → implementer → cleaner → spec checker → auditor → validator.
- Roles skipped: spec author — no spec, rule page, or documentation names the method (search over the repository outside `src/` and `tests/` found nothing), so no clarification is needed.
- Timing log prefix: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/delete-compute-statement-indent/timing.log`

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Which lane | bug-fix | Production and test paths, no change doc | Internal Core method, no visible surface | claim |
| 2 | Lane | Skip spec author | Skip | No spec or doc names the method | — | — |
| 3 | Skeptic | Delete the two tests (issue goal) or keep them | Keep both, renamed to `ComputeIndentLevel…` and calling `ComputeIndentLevel` with unchanged inputs and expected values | They are the only direct tests of `ComputeIndentLevel` (lead confirmed: no other call in `tests`); the deleted method only forwarded to it; agent-filed goal adjusted | Tests are internal | — |
| 4 | Skeptic | Stale `<see cref>` references at lines 71 and 211 | In scope for the implementer: repoint them; keep the deleted summary's contrast with `ComputeBaseIndentLevel` where it still holds | Deleting the method leaves them dangling | Doc comments of an internal assembly | — |

## Follow-up candidates

None yet.

## State

- Audited SHA: c8c240675a8b12874bc1bbd2e1662ec71769c63c (full audit, pass, 06-auditor.md, 0230b2f)
- Skeptic: proceed narrower (01-skeptic.md, 5359257).
- Test implementer: tests written (02-test-implementer.md, 70cf594).
- Implementer: tests pass (03-implementer.md, 73df583).
- Cleaner: clean (04-cleaner.md, 69278a2).
- Spec checker: consistent (05-spec-checker.md, 9b82948).
- Next step: validator.
