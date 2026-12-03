# Run: rh3002-rh3003-named-constructs

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1278 (`agent-filed`: goals are proposals) |
| Slug | rh3002-rh3003-named-constructs |
| Branch | claude/bold-wright-xcsgef (session-designated) |
| PR | thoenissen/Reihitsu#2069 (draft claim) |
| Lane | behavior-change |
| Base at claim | 2cd52bd111ced78fabfc5234bf0b2b921bbd4d7c |

## Lane and reason

Behavior change: the issue asks RH3002 (redundant parentheses) and RH3003 (empty-string literal) to report constructs they do not report today — new diagnostics, so a change doc is required. Decided under principle P11 (formatter may do more than analyzers; a gap inside the rule's own construct is that rule's gap). Blocker #1161 is closed.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Issue summary

- RH3002 reports none of: `[Obsolete(("x"))]`, `if ((c))`, `while ((c))`, `x => (x)`, `a switch { _ => (a) }`, `a + (a)`, `(typeof(int)).Name`. Proposed: reported.
- RH3003 does not report `""` in a `case var x when x == "":` clause guard, while the same `""` in a switch-arm `when` is reported. Proposed: exempt only the pattern itself, not the `when` guard.
- Requirements named by the issue: RH3002-001, RH3002-002, RH3003-001, RH3003-002. Done when: each input behaves as stated, has a regression test; specs and rule pages updated.
- No issue comments.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub access: playbook says GitHub MCP server, but this session exposes no `mcp__github__*` tools to the lead | Lead uses `gh api` (REST) for reading issues and managing the PR, as the session's environment instructs | Only working route | Tooling only | – |

## Follow-up candidates

_None yet._

## Progress

- Claim pushed, draft PR #2069 open, SDK prepared.
- Spec author 01: shape question (3 RH3002 scope questions); RH3003 case-label `when` change asked in the same batch as Q4.
- Waiting: first output-question batch (Q1-Q4) sent to maintainer. Next: continue spec author (or fresh) with the answers for full draft.
