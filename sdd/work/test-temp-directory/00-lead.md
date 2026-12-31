# Lead — test-temp-directory

- Issue: thoenissen/Reihitsu#2544 (`agent-filed`: goals, scope, and the listed details are proposals; milestone 1.12.0).
- Branch: `claude/issue-2544-test-temp-directory`; draft PR: #2568.
- Intake check: none — the issue asks for a new rule, whose input no repository script runs.
- Lane: behavior-change (a new analyzer rule needs a change doc). Runs every role: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates.
- Maintainer clarifications: none. The one issue comment carries the agent footer and is agent text.
- Numbers: one rule ID in the RH20## or RH21## range, to be requested from the coordinator (`@parent`) before the test implementer starts.

## Next step

Handover 01 returned `shape question`. Batch 1 is posted in the chat; waiting for the maintainer. Then route the answers to the spec author for the full draft.

## Maintainer answers

Batch 1, asked, not answered yet:

1. Which code is judged (handover 01, question 1).
2. Which uses are reported (handover 01, question 2).
3. The message (handover 01, question 3).
4. Escalation 6, asked early: this repository's own 8 uses in 8 test files. 4A: change them in this run, with a suppression at a single use, with its reason, only where a test cannot work below the test directory; 4B: exempt the rule for this repository with a follow-up issue; 4C: change them all, no suppression.
5. The rule's basics: title, Design, Warning, enabled by default, no code fix, span on the method as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.
