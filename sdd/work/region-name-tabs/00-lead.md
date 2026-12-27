# Run: region-name-tabs

| | |
|---|---|
| Issues | thoenissen/Reihitsu#1083 (`agent-filed`: goals are proposals) |
| Slug | `region-name-tabs` |
| Branch / PR | `claude/vigilant-sagan-antak7` (designated by the session) / #2517 |
| Lane | `behavior-change` |
| Audited SHA | – |
| Next step | waiting for the maintainer's answers to the shape questions 1-3 of 01-spec-author.md; then continue or respawn the spec author for the full draft |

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

Asked, open (first batch, shape questions of `01-spec-author.md`): 1 the region name in the formatter and the fix; 2 tabs in the text of other directives, a tab at the end of such text included; 3 whether other fixes are offered next to such a tab.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Exception to SHARED-FIX-003 for the region name | None | The fix changes only what its own rule reports | Spec wording only | – |
| 2 | Spec author | Text behind the `#endregion` of an unnamed region | Asked inside question 1, not decided here | It is part of that question's input | – | – |

## Follow-up candidates

None yet.
