# Run nested-doc-elements

- Issue: thoenissen/Reihitsu#1712 (`agent-filed`: goals are proposals)
- Branch: `claude/zen-cannon-2xy8cc`; draft PR: #2523
- Lane: `behavior-change` — requested new diagnostic behavior (a new rule or an extension of RH8307), with a change doc. All roles run.
- Intake check: goal does not hold yet. `scripts/apply-fix.sh RH8307` on the example of the issue: `no-diagnostic` (LF and CRLF); `scripts/format.sh` moves the `<para>` tags onto lines of their own.
- Maintainer clarifications: no comments on the issue. An accepted change doc (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, *Decisions*) limits RH8307 to top-level elements and leaves nested elements, and whether they become a new rule, to a feature of its own.

## Maintainer answers

Batch 1, the four output questions of `01-spec-author.md`; the maintainer accepted every recommendation:

- **1A** — a new rule RH8310 (warning, on by default, code fix with Fix All), titled as in question 1; RH8307 is unchanged. This also answers escalation 5 (a new rule).
- **2A** — every nested element the formatter lays out is checked: all except the inline elements (the existing complete list) and everything inside `<code>`.
- **3A** — each element is judged on its own; a reported element inside another reported one is reported too.
- **4A** — an end tag behind the last content line, and content beside the end of a start tag that spans lines, are not reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Done: spec author, `shape question` (`01-spec-author.md`).
- Batch 1 answered; full draft written (`02-spec-author.md`, change doc `Draft`).
- Open for batch 2 (before the test implementer): the message, fix title, and rule page text of RH8310 (`02-spec-author.md`), and anything the skeptic raises.
- Next: skeptic (`03-skeptic.md`).
