# Run nested-doc-elements

- Issue: thoenissen/Reihitsu#1712 (`agent-filed`: goals are proposals)
- Branch: `claude/zen-cannon-2xy8cc`; draft PR: #2523
- Lane: `behavior-change` — requested new diagnostic behavior (a new rule or an extension of RH8307), with a change doc. All roles run.
- Intake check: goal does not hold yet. `scripts/apply-fix.sh RH8307` on the example of the issue: `no-diagnostic` (LF and CRLF); `scripts/format.sh` moves the `<para>` tags onto lines of their own.
- Maintainer clarifications: no comments on the issue. An accepted change doc (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, *Decisions*) limits RH8307 to top-level elements and leaves nested elements, and whether they become a new rule, to a feature of its own.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Done: spec author, `shape question` (`01-spec-author.md`).
- Waiting: maintainer answers to output questions 1 to 4 of `01-spec-author.md`, asked in the chat with the same labels. Next: record them, then the spec author writes the full draft.
