# Run: blank-line-above-directive

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2610 |
| Branch | `claude/issue-2610-blank-line-above-directive` |
| Draft PR | #2634 |
| Lane | bug-fix |
| Coordinator | `@parent` started this run; its messages settle only numbers, areas, and taking over `main` |

## Intake check

`scripts/format.sh` on `main` (fdd8624): the goal does not hold yet. The issue's input gives the output the issue reports. `while (a) F();`, a blank line, `#pragma warning disable CS0168`, `F();` loses the blank line above the pragma in the same way and gets one behind it. With the braces already written, the blank line above `#if` stays and none is inserted behind `#endif`.

## Lane

Bug fix: the issue reports an observed-versus-expected difference in the formatter. It names no concrete output question, only that one may arise; a changed requirement widens the lane to behavior change.

Roles: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. The spec author runs only for a clarification.

## Maintainer's clarifications

None in this session's chat. What the issue says about a maintainer's decision is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next step: skeptic (`01-skeptic.md`).
