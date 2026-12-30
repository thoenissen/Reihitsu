# field-group-accessibility

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2362 |
| Pull request | #2548 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Whether a change of accessibility between two fields of one kind starts a new group | A: yes | yes |
| 2 | output question | Which kinds are split by accessibility | A: all five | yes |
| 3 | output question | Which accessibilities start a group | A: each of the six | yes |
| 4 | output question | How a field without an accessibility modifier counts | A: with the accessibility C# gives it | yes |
| 5 | output question | Whether `readonly` starts a group within one accessibility | A: no | yes |

## Cost

One stop, the batch of shape questions before the full draft, and no repair round. The audit and the validator passed without a finding.

Spawned more than once: the spec author, twice. The first agent was continued with the answers for the full draft; a fresh one corrected one sentence of rationale and accepted the change doc, next to the test implementer. The most expensive spawns were the skeptic, the auditor, the test implementer, and the first spec author, with a context growth of about 166, 189, 183, and 175 thousand tokens, for a production change of one condition. The skeptic took the longest, 30 minutes: it built a throwaway copy of the branch with the condition added and ran whole test projects on it.

## Usage

Session `2956a005-f183-586a-bdc0-8fb57cd1260d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 12 | 31 | 60 | 18.940 | 1.577 | 5.076.003 | 168.427 | 0 | 168.427 | 70.688 | 138.957 | 0:08:03 |
| spec-author | 1 | a06dc3c85e5b32c98 | Spec author for #2362 | large | medium | 2 | 19 | 40 | 36.655 | 9.918 | 2.007.990 | 293.277 | 293.277 | 0 | 15.654 | 175.206 | 0:10:59 |
| skeptic | 1 | a1a02b4d4ad98a6e2 | Skeptic for #2362 | large | high | 1 | 21 | 42 | 25.807 | 8.779 | 2.250.682 | 497.989 | 497.989 | 0 | 15.082 | 165.554 | 0:30:22 |
| spec-author | 2 | aa36d3d8d3ec566af | Reword Why, accept change doc | large | medium | 1 | 4 | 8 | 2.678 | 781 | 74.550 | 28.695 | 28.695 | 0 | 15.656 | 19.943 | 0:00:21 |
| test-implementer | 1 | a7a025a623357dcd2 | Test implementer for #2362 | large | medium | 3 | 15 | 30 | 24.828 | 4.556 | 1.875.195 | 191.714 | 191.714 | 0 | 15.626 | 182.994 | 0:09:32 |
| implementer | 1 | a2586e26211d6a37a | Implementer for #2362 | large | medium | 1 | 8 | 16 | 5.040 | 295 | 315.082 | 57.378 | 57.378 | 0 | 15.525 | 48.756 | 0:04:53 |
| cleaner | 1 | ab12fe3d4dae93a55 | Cleaner for #2362 | medium | low | 1 | 5 | 10 | 2.061 | 156 | 103.809 | 34.258 | 34.258 | 0 | 15.513 | 18.747 | 0:02:44 |
| spec-checker | 1 | ab3e9461617028cbf | Spec checker for #2362 | medium | medium | 1 | 12 | 24 | 10.372 | 4.341 | 793.205 | 99.270 | 99.270 | 0 | 15.021 | 84.251 | 0:04:22 |
| auditor | 1 | a73ad232d48edbb11 | Auditor for #2362 | large | high | 1 | 13 | 26 | 19.714 | 5.379 | 1.624.660 | 203.733 | 203.733 | 0 | 15.138 | 188.597 | 0:03:44 |
| validator | 1 | ad28690882e94ba08 | Validator for #2362 | small | low | 1 | 17 | 34 | 5.700 | 815 | 394.443 | 55.704 | 55.704 | 0 | 15.019 | 17.778 | 0:16:36 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 111 | 222 | 133.662 | 31.285 | 13.224.162 | 1.441.213 | 1.272.786 | 168.427 |
| medium | 17 | 34 | 12.433 | 4.497 | 897.014 | 133.528 | 133.528 | 0 |
| small | 17 | 34 | 5.700 | 815 | 394.443 | 55.704 | 55.704 | 0 |
| **Total** | 145 | 290 | 151.795 | 36.597 | 14.515.619 | 1.630.445 | 1.462.018 | 168.427 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 1 full (161 s).
- skeptic: test runs Formatter.Test, Cli.Test, Playground.Test, Tooling.Test, and Analyzer.Test 1 full each (1470 s), all on its throwaway copy.
- test-implementer: test runs Formatter.Test, Playground.Test, and Analyzer.Test 1 focused each, ArchitectureTests 1 full (362 s).
- implementer: test runs Formatter.Test 2 focused, Analyzer.Test and Playground.Test 1 focused each, ArchitectureTests 1 full (252 s).
- cleaner: 1 build (80 s); test runs Formatter.Test, Analyzer.Test, and Playground.Test 1 focused each (59 s).
- spec-checker: test runs ArchitectureTests 1 full (174 s).
- lead: 1 build (86 s).
- validator: 1 build (69 s); test runs Core.Test, ArchitectureTests, Cli.Test, Formatter.Test, Playground.Test, Analyzer.Test, and Tooling.Test 1 full each, SelfHosting.Test 1 focused (2370 s).

The sums add up runs that partly ran at the same time. The auditor logged no run. The validator ran the default set as one call per project, up to four at a time, after a single build, and took about 17 minutes. That departs from its role file, which says never to split the run; the session's harness asked for slow suites to run in parallel parts.

## Decisions taken

12: the gaps with a comment or a directive were shown inside question 1 instead of asked apart; "keep the author's blank line" was not offered; FMT-BLANK-022 refers to the shared accessibility requirements instead of restating or widening them (2); it is changed in place; RH5404-003 gets an example; the change doc is filed under December; the split-declaration and RH5404 results were not asked but listed in the pull request; one sentence of rationale was corrected; the change doc was accepted; the validator ran the default set per project; `main`, which moved after the audit without touching a file of the change, was not merged.

## Suggestions

- The validator's role file forbids splitting the default run, while earlier runs split it by project as well. The per-project calls cover the same tests after one build; the rule could name them as allowed.
- The skeptic ran the tooling tests on a copy that was no git repository, so seven of them failed for that reason. A `git worktree` for a throwaway build would avoid it.
