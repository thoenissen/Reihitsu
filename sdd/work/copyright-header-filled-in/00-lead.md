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

Batch 1 (the shape questions of `01-spec-author.md`), answered as recommended:

- 1A: RH0001 checks the header after its placeholders are filled in; it may hold only comments, white space, and line breaks.
- 2A: only the filled-in header counts, so a text that becomes a comment only once filled in is accepted.
- 3A: today's two forms stay and apply to the filled-in header: every line starts with `//`, or the header starts with `/*` and ends with `*/`. The configuration `"// {company}\n// c"` with `"A\n"` becomes an error; the maintainer was shown that it works today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | A file name that breaks the header (U+2028 in the name) | Withhold the RH8402 fix for that file, keep the diagnostic, state it in RH8402-005 by its cause | The result would not compile | SHARED-FIX-003 already demands it; rare input class | - |
| 2 | Spec author | `"// {company}"` with `"A\n/* B */"` works today and becomes an error; the maintainer was not shown it | Error, as answer 3A gives; list it in the PR under `Review notes` | Its second line does not start with `//`, so the rule of 3A gives exactly one output | Answered pattern: 3A | 45d00a63 |

## Follow-up candidates

_None yet._

## State

Audited SHA: none. Last step: `01-spec-author.md` (shape question). Then `02-spec-author.md` (change doc and spec diff). Next step: skeptic.
