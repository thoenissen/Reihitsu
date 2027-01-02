# Run: blank-line-above-directive

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2610 |
| Branch | `claude/issue-2610-blank-line-above-directive` |
| Draft PR | #2634 |
| Lane | behavior-change (claimed as bug-fix, widened after the skeptic) |
| Coordinator | `@parent` started this run; its messages settle only numbers, areas, and taking over `main` |

## Intake check

`scripts/format.sh` on `main` (fdd8624): the goal does not hold yet. The issue's input gives the output the issue reports. `while (a) F();`, a blank line, `#pragma warning disable CS0168`, `F();` loses the blank line above the pragma in the same way and gets one behind it. With the braces already written, the blank line above `#if` stays and none is inserted behind `#endif`.

## Lane

Bug fix: the issue reports an observed-versus-expected difference in the formatter. It names no concrete output question, only that one may arise; a changed requirement widens the lane to behavior change.

Widened to behavior change: the skeptic shows that the goal reverses a visible output that `sdd/changes/2026-12/brace-embedded-statements.md` (item 4 of *Visible output changes*) lists and `EmbeddedStatementBraceTests.BlankLineBetweenALoopBodyAndADirectiveMovesBehindTheDirective` pins. The intake check above missed both.

Roles: skeptic (premise, done), spec author, skeptic on the spec diff, test implementer, implementer, cleaner, spec checker, auditor, validator.

## Maintainer's clarifications

None in this session's chat. What the issue says about a maintainer's decision is a proposal (`sdd/policy.md`, *Issue intake*).

## Maintainer answers

Open, asked 2027-01-02: question 1 of `01-skeptic.md`, *Output questions* (options A, B, C as there; D added by the lead: leave today's output in every row and close the issue, escalation 4). The standing offer was made with it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Lane | Widen bug-fix to behavior-change | An accepted visible output is in question and FMT-STRUCT-026 has to change under A, B, or C | The lane changes no output; the output itself is question 1 | this commit |
| 2 | skeptic | How the spec states the separator behind an inserted `}` (internal choice 1) | By its cause, not as a longer list of followers | The list is what left this case out | Both wordings give the same output | spec author |

## Follow-up candidates

None yet.

## State

Done: skeptic premise check (`01-skeptic.md`, output question). Waiting for the maintainer's answer to question 1. Next step: record the answer, then spawn the spec author (change doc, spec diff).
