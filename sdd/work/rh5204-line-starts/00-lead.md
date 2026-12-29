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

Batch 1 (shape), answered 2026-12-29, all as recommended (option A):

1. Misindented using directives (also inside a namespace), extern aliases, `[assembly: ...]` and `[module: ...]` lists, and the comment lines above them are reported and fixed. The list is complete. A wrapped argument stays unreported.
2. The `while` of a `do` statement on its own line, and a comment line above it, are reported and fixed.
3. A misindented comment line at the end of the file is reported and fixed to the first column.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Full draft written (02, d5b34da). Next: skeptic; then the output questions before the test implementer, change doc case 6 (a line that holds a string literal) among those to decide.
