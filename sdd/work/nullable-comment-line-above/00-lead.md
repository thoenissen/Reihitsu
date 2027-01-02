# Lead

- Issue: thoenissen/Reihitsu#2612. Pull request: #2631 (draft). Branch: `claude/issue-2612-nullable-comment-line-above`.
- Slug: `nullable-comment-line-above`
- Lane: bug-fix. Reason: the issue reports an observed-versus-expected difference; RH3103-004 demands the fix, and RH3103-005 withholds it only for comments the reported name contains or that stand in other named places, none of which is an ordinary comment line above the type. The issue names an output question only for the case that more than one output is possible; none is known yet, and the lane widens if one appears.
- Roles: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; spec author only if a clarification is needed.

## Intake check

`scripts/apply-fix.sh RH3103` on `main` (fdd8624), LF and CRLF: the goal does not hold yet. For a comment line directly above the type, the diagnostic stays without a fix for a field without a modifier (`//` and `///` summary), a parameter, a local variable, and an interface property. With `private` between the comment and the type, the fix is offered.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Clarify RH3103 in this run? | Yes: one sentence and an example, stated by cause (trivia in front of the replaced name versus trivia inside it); no change doc | The text leaves the boundary implicit, and the code got it wrong | RH3103-004 and SHARED-FIX-006 already demand the output; the clarification changes none | d6a93d2 |
| 2 | Skeptic | Do directives and disabled text above the type belong to the run? | Yes | Same guard, same cause, and the same requirements demand the fix | RH3103-005 withholds only for a directive the name contains; RH3103-004 demands the fix | bf272b8 |
| 3 | Implementer | Take in the adjacent fix 04-implementer.md names under *Disputed tests or scope* (a `/* */` comment in front of the `<`, at the start of its line, in a multi-line interpolated string)? | Yes, with a test first | One word in the guard this run changes; it widens a refusal and adds no reasoning; far cheaper here than in a run of its own | The unchanged RH3103-005 withholds the fix for a comment outside the angle brackets | adjacent-fix stage |

## Follow-up candidates

None.

## Next step

Skeptic done (proceed, 01-skeptic.md). Spec author done (02-spec-author.md, d6a93d2). Test implementer done (reproduced, 03-test-implementer.md, 8864b27). Implementer done (04-implementer.md, bf272b8). Adjacent fix of decision 3: test implementer (05), implementer (06); then cleaner (07), spec checker, auditor, validator.
