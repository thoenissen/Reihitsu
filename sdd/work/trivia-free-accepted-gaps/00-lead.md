# Run: trivia-free-accepted-gaps

- Issue: thoenissen/Reihitsu#2231 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.9.0. No comments.
- Branch: `claude/gifted-wozniak-uhuao3` (session-designated). Draft PR: thoenissen/Reihitsu#2310.
- Slug: `trivia-free-accepted-gaps`.

## Intake check

Text goal checked on `main` (94398a0): the trivia-free section of `scripts/README.md` and *Formatter completeness* in `sdd/policy.md` state no accepted gaps; the report has no accepted count. The goal does not hold yet; the run goes on. The tooling part (classification in `Reihitsu.Tooling`) has no script that runs it as an input before it exists.

## Lane

**Tooling.** Every path the issue names is tooling or test by the lane-check table: `src/Reihitsu.Tooling/**`, `scripts/README.md`, `sdd/policy.md` (agent-instruction file under `sdd/`), and `tests/Reihitsu.Tooling.Test/**`.

Roles: test implementer (the tool has tests) → implementer (also writes the `scripts/README.md` and `sdd/policy.md` text, since the tooling lane has no spec author) → cleaner (C# changes) → spec checker → auditor → validator. Skipped: spec author and skeptic (the tooling lane runs neither).

No visible surface (`squad/maintainer.md`) is touched: `trivia-free.sh` is repository tooling, not the `reihitsu-format` CLI.

## Issue summary (for roles)

The issue proposes: the measurement counts two kinds of differing gaps as accepted rather than failures — (1) `break-missing` where A's line holding the gap's construct fits the line limit and B's line does not exceed it either; (2) `blank-missing` between two statements of a block, two switch-expression arms, or two collection elements. A file whose only differences are accepted gaps passes. The report lists accepted gaps per class apart from failing classes; the quotable line becomes `TRIVIA-FREE: <P> / <N> passed (<rate> %), <G> accepted gaps`. Limit: `formatting.maximumLineLength` from the corpus `reihitsu.json` once that setting exists (it does not exist on `main`), else 150. Read the issue itself for the exact wording.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | Tooling | All paths are tooling or test | Tooling is no visible surface | claim |

## Follow-up candidates

_None yet._

## Audited SHA

_Not audited yet._

## Next step

Spawn the test implementer.
