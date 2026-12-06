# Lead — collection-declaration-join

- Issue: thoenissen/Reihitsu#2128 — `agent-filed` (goals are proposals). Labels: bug, formatter.
- Slug: `collection-declaration-join`
- Branch: `claude/zen-maxwell-2efdtd` (session-designated)
- Draft PR: thoenissen/Reihitsu#2137
- Lane: **bug-fix** — the issue reports an observed-versus-expected difference against FMT-BREAK-022 and FMT-BREAK-056 in `sdd/specs/formatter/line-breaks.md`, which already state the required output (`[Ov(out int⏎z), 2]` and `q is [var⏎y, 2]` become one element per line). No spec change is needed.
- Roles run: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator.
- Roles skipped: spec author — the bug-fix lane runs it only for a clarification; the spec already decides the output.

## Maintainer clarifications

- The issue text records that the maintainer chose the reading "one element per line, like every other join" for FMT-BREAK-022/056 (agent text, but the spec as merged by thoenissen/Reihitsu#2126 states it).
- The only issue comment is agent text (triage footer): it proposes one run with thoenissen/Reihitsu#2127. The prompt named only #2128, so the run covers #2128 alone; #2127 is already closed.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Start | Include #2127 as the triage comment proposes? | No; run #2128 alone | The prompt sets the batch; #2127 is closed | Not a visible output | — |

## Follow-up candidates

(none yet)

## State

- Last step finished: claim, prepare.
- Next: skeptic (`01-skeptic.md`).
