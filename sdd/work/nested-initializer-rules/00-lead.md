# Run nested-initializer-rules

- **Issues:** thoenissen/Reihitsu#1271 (`agent-filed`), thoenissen/Reihitsu#2052 (`agent-filed`), in this order.
- **Branch:** `claude/issues-1271-2052-nested-initializer-rules`
- **Pull request:** thoenissen/Reihitsu#2583 (draft claim)
- **Base at claim:** 909710e6f122f1fe9dfe6d2f57c4179fd1a4774d
- **Lane:** behavior change. Both issues ask for diagnostics that `main` does not report. Both concern which initializers inside an object initializer the RH530x rules check, so they share a mechanism.
- **Roles:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. None skipped.

## Intake check

Run on `main` with `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, RH5304, and RH5111, under LF and CRLF, and with `scripts/format.sh`.

- #1271 instance 1 (`Inner = { P = 1,⏎ Q = 2 }`): none of the four rules reports. Goal does not hold.
- #1271 instance 2 (`{   P = 1,⏎ Q = 2⏎ }`, first member on the brace line): none reports. Goal does not hold.
- #1271 instance 3 (nested element braces, run as `L2 =⏎{⏎{⏎1⏎}⏎}`): RH5304 and RH5111 both report, each on the whole assignment. The fixture also has the opening brace below `=`, so the run does not show whether the nested element is checked. The case without that other violation was not run.
- #2052 (`Items = {⏎ }`, `Inner = {⏎X = 1⏎ }`, `Headers = {⏎["a"] = "b"⏎ }`, each misaligned): none of the four rules reports, the dictionary case included. Goal does not hold.
- The formatter lays out each of these with the members one level deeper than the opening brace and the closing brace in the opening brace's column. The issue #2052 "Preferred Compliant Example" shows a different layout (closing brace under the member name).

## Maintainer clarifications

- Triage of 2026-12-01 on #2052 (the comment carries the agent footer, so it is a proposal by `sdd/policy.md`, *Issue intake*): one run together with #1271; the run settles how far #2052 duplicates it.
- #1271 refers to decisions on #1211 (Q1, Q2) and #1214 (Q2) and to P11; #1161 (P11 wording) is closed as completed, so nothing blocks the run.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next step: spec author.
