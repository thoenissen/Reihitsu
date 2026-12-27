# Lead — rh8402-header-line-end

- Issue: thoenissen/Reihitsu#1450 (`agent-filed`; its one comment is agent text too)
- Branch: `claude/eloquent-johnson-0d1btm` (designated by the session); PR: #2512 (draft)
- Lane: `behavior-change` — the issue requests that RH8402 reports a file it accepts today and widens RH8402-003's coverage. Roles: all; none skipped.
- Timing log: `/home/user/Reihitsu/sdd/work/rh8402-header-line-end/timing.log`

## Intake check

Run with `scripts/apply-fix.sh RH8402` on `main`, LF and CRLF, configured header of two `//` lines ending in `// </copyright>`:

- `// </copyright> extra` as the header's last line: `no-diagnostic`. The goal does not hold yet.
- `// Copyright (c) Old Corp.` / `// File note` / blank line / `namespace N;`: the fix replaces both comments and keeps the blank line. The behavior the issue's comment asks to state holds; RH8402-006 says such a run is "not covered". `sdd/specs/analyzer/RH8402.md` does not state it yet.

## Maintainer answers

None in this run. The issue and its comment name two earlier decisions, reported there in agent text (round 8 of #912): item 21, the configured header must be followed by a line break or the end of the file; item 20, the fix replaces the whole leading comment run, a comment without the word `copyright` included.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

Next: spec author.
