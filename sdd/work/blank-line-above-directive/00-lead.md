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

- **Standing offer: accepted** on 2027-01-02, in the answer to the first batch. It covers the questions `squad/maintainer.md`, *The standing offer*, names; escalations 2, 3, 5, 7, and 10 are still asked.
- **Question 1** (`01-skeptic.md`, *Output questions*; the lead had added option D, leave today's output and close the issue): the maintainer named no option, so the standing offer decides it on the recommendation, **A**: a blank line behind a body that gets braces ends up where it would if the author had already written the braces, in every row of the table.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | Lane | Widen bug-fix to behavior-change | An accepted visible output is in question and FMT-STRUCT-026 has to change under A, B, or C | The lane changes no output; the output itself is question 1 | this commit |
| 2 | skeptic | How the spec states the separator behind an inserted `}` (internal choice 1) | By its cause, not as a longer list of followers | The list is what left this case out | Both wordings give the same output | spec author |
| 3 | output questions | Question 1: where a blank line behind a body that gets braces goes | Option A, every row of the table in `01-skeptic.md` | The same code gets the same blank lines whoever writes the braces, and no single blank line the author wrote is lost | standing offer | spec author, implementer |

## Follow-up candidates

None yet.

## State

Done: skeptic premise check (`01-skeptic.md`), question 1 decided (A), spec draft (`02-spec-author.md`). Next step: fresh skeptic on the spec diff (`03-skeptic.md`), then request one FMT-STRUCT number (draft: 033) from `@parent`, set the change doc to Accepted, test implementer.

## Running commands

The session asks for slow commands to finish sooner without skipping any check: independent slow parts run at the same time in one call, as far as the machine carries it and they do not share build output; fixtures are formatted in one call.
