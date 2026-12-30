# Lead state — extern-alias-own-line

- Issue: thoenissen/Reihitsu#2541, `agent-filed` (goals are proposals). Milestone 1.12.0.
- Branch `claude/keen-feynman-0ks27s`, PR #2551 (draft claim).
- Intake check: a new rule; no script can run a rule that does not exist, so no script check. No rule under `src/` reports an extern alias directive's line start, and `sdd/specs/analyzer/RH5114.md` lists it as a non-goal. The goal does not hold yet.
- Lane: `behavior-change` — a new rule. Roles: all (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); skipped: none.
- Clarifications: the only issue comment is agent text (order of runs: before #2543, which decides the blank line behind the extern alias block). The runs it waits for are merged.
- The issue itself names two output questions (behind a namespace's opening brace; a comment on the line). Both are open.

## Maintainer answers

Batch 1 (questions of `01-spec-author.md`): the maintainer took the recommended option for all three.

- 1A: a directive behind another extern alias directive or behind `namespace N;` is reported; one behind a namespace's opening brace is not. The fix writes the line break and no blank line, as the RH5114 fix does for using directives. The posted question did not name the source of the indentation; where the split line and the block's first line are indented differently, the output is still open (batch 2).
- 2A: with a comment between the directives on one line, reported without a fix; with a line break inside the comment, not reported.
- 3A: code behind the directive, such as a class, does not make the directive reported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## Open for batch 2 (before the test implementer)

- Texts and severity of RH5119 (`02-spec-author.md`, question 1).
- Indentation of the moved directive when the split line is indented differently from the block's first directive line: that of the split line (as drafted) or that of the first directive's line (SHARED-USING-010, RH5114).

## Next step

Skeptic running (`03-skeptic.md`). Then batch 2, then the spec author's amendments and `Status: Accepted`.
