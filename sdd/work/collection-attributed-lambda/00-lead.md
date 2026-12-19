# Run: collection-attributed-lambda

- Issue: thoenissen/Reihitsu#2234 (`agent-filed`, `bug`, `formatter`)
- Branch: `claude/cool-bohr-dfls4o` (session-designated); draft PR thoenissen/Reihitsu#2336
- Lane: bug-fix (provisional; issue reports an observed-versus-expected difference)
- Base: `origin/main` d459ad6

## Intake check

Ran the issue's three inputs (declaration, argument, wrapped index) through `scripts/format.sh` on `main` d459ad6, twice each:

- First pass keeps each collection on one line: `[null, [A] (int x) => x]`, `P([null, [A] (int x) => x], 1);`, `m[(Func<int, int>[])[null, [A] (int x) => x], 1]`. The CLI reports `Formatted 0 of 1` on the second pass; the second pass changes nothing (FMT-PIPE-004 holds).
- The line break behind the lambda's attribute list that the issue's mechanism relies on is no longer written: FMT-BREAK-027 now keeps every own attribute list of a lambda on its line.
- Variants also stable in two passes: author line break behind `[A]`, line break behind `[` inside the list, lambda with a block body (all one element per line, stable).
- The issue's required output (`[A]` + line break + `(int x) => x`) contradicts the accepted change doc `sdd/changes/2026-12/attribute-list-line-breaks.md` (thoenissen/Reihitsu#2325, from #1549 and #2237), which decided that a lambda's own attribute lists stay on its line.

Result: the goal contradicts an accepted change doc, and the reported instability does not show → escalation 4 (ask whether to close).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none)

## Next step

Wait for the maintainer's answer to escalation 4. Close → drop `Closes #2234`, close draft PR thoenissen/Reihitsu#2336, end the run. Continue → test implementer for the reproduction alone.
