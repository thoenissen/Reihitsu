# Run: region-name-tabs

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1083 (`agent-filed`: goals are proposals) |
| Slug | `region-name-tabs` |
| Branch / PR | `claude/vigilant-sagan-antak7` (designated by the session) / #2517 |
| Lane | `behavior-change` |
| Audited SHA | – |
| Next step | spec author |

**Lane reason.** The issue changes intended behavior of RH5601 (diagnostic and fix) and of the formatter. All roles of the lane run; none is skipped.

**Intake check** (on `main` at 2803b10, `scripts/apply-fix.sh RH5601` and `scripts/format.sh`, tab written `→`): the goal does not hold yet.

| Input | RH5601 and its fix today | Formatter today |
|---|---|---|
| `#region Na→me`, `#endregion // Na→me` | reported, four spaces | tab kept |
| `#pragma warning disable CS1591 // a→b` | reported, four spaces | tab kept |
| `#warning a→b` | reported, four spaces | tab kept |

FMT-CLEAN-003, which the issue names, is retired; FMT-TAB-002 states the rule today.

**Clarifications.** The issue text and its one comment are agent text that reports maintainer decisions of 2026-10-18; no comment is written by the maintainer directly. The comment reports that SHARED-FIX-003 needs no exception, because a fix may change text its own rule reports.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
