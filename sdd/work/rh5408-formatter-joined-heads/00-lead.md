# Lead — rh5408-formatter-joined-heads

- Branch: `claude/issues-2120-2124-rh5408-formatter-joined-heads`; draft PR: thoenissen/Reihitsu#2465
- Lane: `behavior-change`, for both issues: each names an output question about what a diagnostic reports (RH5408, RH5401, RH5419).
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when a follow-up candidate is marked `issue`. Roles skipped: none.

## Issues

| Issue | `agent-filed` | Intake check on `main` (dedcf31) |
|---|---|---|
| thoenissen/Reihitsu#2120 | yes | The goal does not hold yet. `scripts/apply-fix.sh` reports `no-diagnostic` for RH5408, RH5401, and RH5419 on the issue's input, under LF and CRLF. `scripts/format.sh` writes `public int P { get; set; }`, `int R => 1;`, and `int this[int i] => i;`. |
| thoenissen/Reihitsu#2124 | yes | The goal does not hold yet: RH5408 reports `no-diagnostic` on the issue's input. The premise has changed: `scripts/format.sh` refuses that input and leaves the file unchanged (`unsupported syntax: a comment or directive between a declaration's type and its name`), so the output the issue quotes no longer occurs. The issue itself names this case under `Blocked by`. |

## Clarifications

Both issues carry only agent-footer comments, which are proposals. They place the two issues in one run under milestone 1.10.0. The maintainer's prompt names both issues for one run, which confirms the batch.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

- The formatter keeps the line breaks in `int[⏎]` and beside the parentheses of a tuple type (01, thoenissen/Reihitsu#2120). No damage; no corpus hit in `src/`, Scruffy not searched. `register`: passes no condition of the filter.

## Progress

- Done: claim, intake check.
- The first session was started without the repository attached and was stopped at the maintainer's request. Its spec author was stopped before it wrote anything, so there is no 01 handover. A new session takes over this branch and draft PR; its lead spawns the roles by their `subagent_type`.
- Done: spec author, `shape question` (01). `scripts/prepare.sh` ran; SDK 11.0.101.
- Waiting: the maintainer's answers to output questions 1 to 5 of 01 (first batch), asked in the chat with the labels of 01.
- Next: record the answers under *Maintainer answers*, then hand them to the spec author for the full draft (continue or fresh by `lead.md` section 4), then the skeptic.
