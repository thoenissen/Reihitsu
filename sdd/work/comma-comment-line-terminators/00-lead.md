# Lead — comma-comment-line-terminators

- Issue: thoenissen/Reihitsu#2604
- Branch: `claude/issue-2604-comma-comment-line-terminators`; draft PR: thoenissen/Reihitsu#2635
- Lane: `bug-fix` — observed versus expected difference against FMT-UNSUP-009 ("every line break in the text").
- Roles run: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: spec author (no clarification known yet).

## Intake check

`scripts/format.sh` on the issue's argument-list input at `fdd8624`, one file per terminator:

| Terminator | Result |
|---|---|
| LF, CRLF, CR | refused with FMT-UNSUP-009's reason, file unchanged |
| U+2028, U+2029, U+0085 | formatted to `M(a // c,` / `b);` — the comma is inside the comment |

The goal does not hold yet; the run goes on.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## State

- Audited SHA: none
- Last step finished: claim, intake check. Next: skeptic (`01-skeptic.md`).
