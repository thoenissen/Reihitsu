# Lead — test-temp-directory

- Issue: thoenissen/Reihitsu#2544 (`agent-filed`: goals, scope, and the listed details are proposals; milestone 1.12.0).
- Branch: `claude/issue-2544-test-temp-directory`; draft PR: #2568.
- Intake check: none — the issue asks for a new rule, whose input no repository script runs.
- Lane: behavior-change (a new analyzer rule needs a change doc). Runs every role: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates.
- Maintainer clarifications: none. The one issue comment carries the agent footer and is agent text.
- Numbers: one rule ID in the RH20## or RH21## range, to be requested from the coordinator (`@parent`) before the test implementer starts.

## Next step

Skeptic (handover 03) on the draft of handover 02. Then the rule ID from the coordinator, then the test implementer. Before publishing: move the change doc to the month of the merge when that is 2027-01.

## Maintainer answers

Batch 1, answered: every question as recommended (1A, 2A, 3A, 4A, 5A). Inputs and outputs of questions 1 to 3 are in handover 01.

1. Which code is judged — A: all code of a test project, decided as RH2008 and RH2111 decide it; nothing outside a test project.
2. Which uses are reported — A: `Path.GetTempPath`, `Path.GetTempFileName`, `Directory.CreateTempSubdirectory`, and `Microsoft.VisualBasic.FileIO.FileSystem.GetTempFileName`, as a call or a method group, also through `using static` or an alias. The list is complete; the environment variables, `nameof`, `Path.GetRandomFileName`, wrappers and mocks, and literal paths are not reported.
3. The message — A: "Tests should not use the system's temporary directory. Use the test directory instead." in every project; the rule page names the directory of each of the three frameworks.
4. Escalation 6, this repository's own 8 uses in 8 test files — A: change them in this run; a suppression with its reason is allowed at a single use, only where a test cannot work below the test directory. No exemption of the rule and no severity change.
5. The rule's basics — A: title "Tests should not use the system's temporary directory", Design, Warning, enabled by default, no code fix, the method as written is marked, once per use.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | Is a documentation `cref` to one of the four methods reported? | Not reported | Follows answer 2A: the list of reported uses (call, method group) is complete | Decided by the answer; listed in the PR's review notes | spec draft |
| 2 | spec | Continue or replace the spec author for the full draft | Fresh agent | Context growth 95 thousand with a cold cache | Internal | – |

## Follow-up candidates

None yet.
