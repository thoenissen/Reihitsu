# Lead: thoenissen/Reihitsu#1562

- Issue: #1562, `agent-filed`; its two comments carry the agent footer, so they are proposals, not maintainer clarifications.
- Slug: `break-comment-blank-line`; branch `claude/great-goldberg-e4r079`; draft PR #2403.
- Lane: not claimed; the intake check raised escalation 4. If a test is wanted: `tests`.

## Intake check (base 6890905)

- `scripts/format.sh` on the issue's input writes the blank line above the comment (option A), for `/* */` and `//`. `scripts/apply-fix.sh --diagnostics-only RH5020` reports the input and not the output.
- Existing tests pin the behavior:
  - `RH5020CommentsShouldBePrecededByABlankLineFormatterTests.VerifyFormatterSeparatesCommentBeforeTerminalBreakOfUnbracedSection`: same shape with `//`, formatter output and RH5020 on input and output (class run: 8 passed).
  - `TerminalBreakCommentTests.CommentBeforeTerminalBreakInUnbracedSwitchGetsBlankLine`: same shape with `//`, formatter only.
  - `TerminalBreakCommentTests`, input at line 161: `/* */` before `break`, in a section the formatter braces.
- Not pinned literally: `/* */` before `break` in a switch that stays unbraced.

## Maintainer answers

- Open: escalation 4, close the issue without a run, or add the one missing test.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None.

## Next step

Close answer: drop `Closes #1562` from the PR, close the PR, end the run. Test answer: claim the `tests` lane and run its roles.
