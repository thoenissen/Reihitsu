# Lead — copyright-header-filled-in

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2516 (`agent-filed`: goals are proposals) |
| Lane | behavior-change |
| Branch | `claude/gallant-mendel-n8m0ty` |
| Pull request | #2526 (draft) |

**Lane reason.** The issue changes what RH0001 reports, a visible output that RH0001-006 states today, and names an output question.

**Roles.** spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.

**Intake check** (on `main` d8b2b03, `scripts/apply-fix.sh RH8402 <dir> --config <file>`, input `namespace N;`): the goal does not hold yet. All three configurations are accepted and end in `invalid-result`, with LF and CRLF. Headers written:

1. `"// {company}"`, `"company": "A\nB"`: `// A` and `B` on two lines
2. `"/* a */ b /* c */"`: `/* a */ b /* c */`
3. `"/* {company} */"`, `"company": "A */ B /* C"`: `/* A */ B /* C */`

**Order.** The issue's comment asks for this run after thoenissen/Reihitsu#2515; that one is closed and merged (cf0b97b).

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Audited SHA: none. Next step: spec author.
