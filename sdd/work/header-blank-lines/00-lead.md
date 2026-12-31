# Run header-blank-lines

- Issue: thoenissen/Reihitsu#2543 (`agent-filed`; its goals are proposals)
- Branch: `claude/issue-2543-header-blank-lines`; draft PR: 2562
- Lane: behavior-change — requested new formatter output and new analyzer rules
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped
- Prerequisites named in the issue's comment (2541, 2542, 2362) are closed and merged into the base `27e63c0`.

## Intake check

`scripts/format.sh` on the issue's inputs at `27e63c0`: the goal does not hold yet. No blank line is written behind a file attribute list or behind an extern alias directive; one is written behind the last using directive. Every "Before" output of the issue is confirmed. No rule reports the gaps.

## State

- Last step finished: spec author, `shape question` (`01-spec-author.md`)
- Next step: wait for the maintainer's answers to output questions 1 to 9 of `01-spec-author.md` (first batch, asked in the chat with the same numbers and labels); then the spec author writes the full draft
- Audited SHA: none
- Open worklist: none

## Maintainer answers

None yet. Output questions 1 to 9 are asked and open (1, 3, and 4 are the issue's own; 5 also covers escalation 5, the new rules); the issue text's recommendations are not answers.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
