# Lead — statement-on-last-line

- Issue: thoenissen/Reihitsu#1156 (`agent-filed`: goals are proposals)
- Branch: `claude/zen-thompson-ybbpjc` (designated by the session)
- Lane: behavior change — RH5103 gains diagnostics; change doc first
- Roles run: all of the lane. Skipped: none
- Intake check: the goal does not hold on `main` (c2cfb76). `scripts/apply-fix.sh --diagnostics-only RH5103`: `M(1,⏎ 2); M(3, 4);` and `} M(3, 4);` behind an `if` block not reported; two top-level statements on one line not reported. `scripts/format.sh` splits all of them.
- Maintainer clarifications: the issue records a decision of question round 5c (thoenissen/Reihitsu#1116): Q1, RH5103 reports a statement that starts on the line on which its predecessor ends; Q3, RH5103 checks top-level statements and FMT-BREAK-006 names them.
- The issue's one comment carries the agent footer, so it is a proposal, not a clarification: it proposes to report also a statement that starts on the line on which the last statement of the previous switch section ends (`case 4: break; case 5: M();`). RH5103-001 decides "not reported" today. A visible output of the issue's rule that no maintainer answer covers.

## State

- Last step: spec author full draft (bdad0ca) with two open output questions (empty statement between; rule-page text). Next: skeptic, then batch 2 to the maintainer, then the test implementer.

## Maintainer answers

- Batch 1, question 1 (statement behind the last statement of the previous switch section; options A, B, C in `01-spec-author.md`): answered as recommended, option A. A statement is compared only with the statements of its own section; the first statement of a section is not reported behind the previous section's last statement.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)
