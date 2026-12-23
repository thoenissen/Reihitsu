# Lead — rh8107-owns-void-members

- **Issue:** thoenissen/Reihitsu#1293 (`agent-filed`; its goals are proposals). No comments, so no maintainer clarifications beyond the decision the issue cites.
- **Branch:** `claude/issue-1293-rh8107-owns-void-members`; **draft PR:** thoenissen/Reihitsu#2460.
- **Lane:** behavior change. The issue asks for a changed diagnostic output (RH8106 no longer reports on `void` members), which needs a change doc.
- **Roles:** all of the lane: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Intake check

The goal does not hold on `main` (`dedcf313`). `scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike, on `void` methods of a class:

| Documentation of the `void` method | RH8106 | RH8107 |
|---|---|---|
| `<returns/>` | reported | reported, same span |
| `<returns></returns>` then `<returns/>` | both reported | first reported |
| `<returns>Text</returns>` then `<returns/>` | second reported | first reported |

An `int` method with `<returns/>` is reported by RH8106 only.

The issue states that the maintainer decided the behavior on 2026-10-20 (thoenissen/Reihitsu#912, option A of question 1 of thoenissen/Reihitsu#1196). That citation is the issue's claim; whether it holds and what it covers is not established yet.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Next step

Spec author.
