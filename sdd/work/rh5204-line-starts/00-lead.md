# Run rh5204-line-starts

| | |
|---|---|
| Issue | thoenissen/Reihitsu#1157 (`agent-filed`) |
| Branch | `claude/dazzling-dijkstra-wwpu75` (designated by the session) |
| Pull request | thoenissen/Reihitsu#2534 (draft) |
| Lane | behavior-change — RH5204 gains new diagnostics; the issue asks for a change doc |
| Roles | all of the lane; none skipped |
| Audited SHA | — |

## Intake check

`scripts/apply-fix.sh --diagnostics-only RH5204` on `main` (c2cfb76), LF and CRLF, on a class with every misindented line the issue and its comment name: only the two controls (`private int _control;`, `return;`) are reported. `int _a;`, `[Obsolete]`, `/// ` and `//` in front of a member that starts with a type, `int P { get; set; }`, `bool Value { get; }`, `M(1);`, and `var y = 1;` are not reported. The goal does not hold yet. The blocker thoenissen/Reihitsu#951 is closed as completed.

## Maintainer's clarifications

- thoenissen/Reihitsu#1124, question round 5c, Q1 (recorded there as the maintainer's decision of 2026-10-19): a line's indentation does not depend on its first token, so RH5204 reports misindented lines that start with a type, an identifier, an attribute list, or a `///` comment. A change doc comes first. P11 is in `sdd/README.md`.
- The comment on thoenissen/Reihitsu#1157 carries the agent footer: a proposal (a member that starts with a predefined type, and a comment line above it, as covering tests).

## Maintainer answers

Batch 1 (shape), asked 2026-12-29, waiting: the three output questions of `01-spec-author.md` (using directives, extern aliases, and file attribute lists; the `while` of a `do`; a comment at the end of the file).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Spec author handed over `shape question` (01). Next: record the maintainer's answers, then the full draft by the spec author.
