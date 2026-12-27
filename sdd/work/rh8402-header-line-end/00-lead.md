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
| 1 | Skeptic | SHARED-FIX-003 names its own exceptions; RH8402-006 overrides it from outside | Add one clause to SHARED-FIX-003 naming the exception | One statement of what a fix may remove | Output of the mixed run is today's; confirmed by output question 1 | pending |
| 2 | Skeptic | U+FEFF and U+001A behind the header on its last line make an accepted file reported | Keep; one sentence in the change doc, and the test covers the last line too | FMT-CLEAN-012 does not count them as white space | FMT-CLEAN-012 with RH8402-003 decides it like on every other header line | pending |

## Follow-up candidates

- `issue` (a fix result that does not compile): the RH8402 fix writes the header in front of `#!` in a file-based app (CS9378). From `02-skeptic.md`; that order was compiled, the fix itself was not run on such a file. No corpus hit.

## State

Spec author and skeptic done. Output questions 1 to 3 asked; waiting for the maintainer. Next: spec author amendment (decisions 1, 2, the answers, `Status: Accepted`), then test implementer.
