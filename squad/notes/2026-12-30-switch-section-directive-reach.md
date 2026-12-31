# switch-section-directive-reach

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2554 |
| Pull request | #2556 |

## Questions to the maintainer

None. The output questions the spec author raised were decided by an answer the maintainer had recorded for the same kind of shape in an earlier change doc.

## Cost

No stops, no repair rounds. The spec author was spawned twice: the skeptic showed that the drafted requirement demanded braces that hide a local from another build, and the amendment added a fourth condition. The first spec author's agent was too large to continue.

The longest stage was the validator's full test run (24 minutes), about as long as the spec author and the test implementer together.

## Usage

Session `43eade87-49a0-5b09-b05f-69c6050bae04`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 26 | 52 | 18.093 | 2.045 | 3.846.493 | 155.847 | 0 | 155.847 | 71.647 | 125.418 | 0:04:52 |
| spec-author | 1 | a64771e0866df7526 | Spec author for #2554 | large | medium | 1 | 13 | 26 | 31.203 | 12.688 | 1.341.934 | 353.839 | 353.839 | 0 | 16.258 | 176.575 | 0:12:53 |
| skeptic | 1 | a063b6eb46b5d28a6 | Skeptic for #2554 | large | high | 1 | 10 | 20 | 24.530 | 12.446 | 813.472 | 135.091 | 135.091 | 0 | 15.873 | 125.662 | 0:04:15 |
| spec-author | 2 | a8f4f79d695176625 | Spec amendment after skeptic | large | medium | 1 | 8 | 16 | 16.482 | 6.123 | 505.361 | 107.461 | 107.461 | 0 | 16.591 | 97.774 | 0:05:48 |
| test-implementer | 1 | af8c2e685082ee3e3 | Test implementer for #2554 | large | medium | 1 | 19 | 38 | 36.384 | 9.945 | 2.539.741 | 201.119 | 201.119 | 0 | 16.330 | 191.695 | 0:13:26 |
| implementer | 1 | ab4c4b79b6d1a3085 | Implementer for #2554 | large | medium | 1 | 10 | 20 | 15.115 | 2.950 | 676.915 | 118.608 | 118.608 | 0 | 16.380 | 109.131 | 0:07:14 |
| cleaner | 1 | ac756f14c484eb0f4 | Cleaner for #2554 | medium | low | 1 | 6 | 12 | 2.004 | 41 | 140.676 | 25.426 | 25.426 | 0 | 16.205 | 16.126 | 0:02:04 |
| spec-checker | 1 | ad618b0dcaf2a09fd | Spec checker for #2554 | medium | medium | 1 | 13 | 26 | 14.660 | 7.236 | 908.555 | 105.776 | 105.776 | 0 | 15.780 | 96.441 | 0:04:47 |
| auditor | 1 | a8dda4c25a4a3af08 | Full audit for #2554 | large | high | 1 | 11 | 22 | 22.393 | 10.528 | 1.065.721 | 161.606 | 161.606 | 0 | 15.882 | 152.166 | 0:06:53 |
| validator | 1 | afc93bd83b17acd05 | Validator for #2554 | small | low | 1 | 11 | 22 | 4.949 | 750 | 208.785 | 80.592 | 80.592 | 0 | 15.855 | 15.595 | 0:24:14 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 97 | 194 | 164.200 | 56.725 | 10.789.637 | 1.233.571 | 1.077.724 | 155.847 |
| medium | 19 | 38 | 16.664 | 7.277 | 1.049.231 | 131.202 | 131.202 | 0 |
| small | 11 | 22 | 4.949 | 750 | 208.785 | 80.592 | 80.592 | 0 |
| **Total** | 127 | 254 | 185.813 | 64.752 | 12.047.653 | 1.445.365 | 1.289.518 | 155.847 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 3 full (317 s).
- test-implementer: test runs Formatter.Test 13 focused, Analyzer.Test 2 focused, ArchitectureTests 2 full (433 s).
- implementer: builds 1 (53 s); test runs Formatter.Test 3 focused, Analyzer.Test 2 focused, ArchitectureTests 2 full (256 s).
- cleaner: builds 1 (84 s); test runs Formatter.Test 1 focused, Analyzer.Test 1 focused (25 s).
- spec-checker: test runs ArchitectureTests 1 full (172 s).
- validator: builds 1 (74 s); test runs Analyzer.Test, Formatter.Test, Core.Test, Cli.Test, ArchitectureTests, Tooling.Test, and Playground.Test 1 full each, SelfHosting.Test 1 focused (1354 s).

The skeptic and the auditor have no line in the log.

## Decisions taken

5. The maintainer may want to see two, both shown in the pull request: a section with any conditional directive inside it stays unbraced, also where braces would do no harm; and a section that declares a local or a label stays unbraced when a conditional directive stands anywhere in the switch. The second was first kept out of the run and taken in after the skeptic's finding.

`origin/main` moved after the audit. The first merge shared no file with this change and relied on CI. After publishing, a second merge conflicted: another run (#2557) had moved the same check of FMT-STRUCT-003 out of `ControlFlowBraceTransform`, to `Reihitsu.Core`. The maintainer asked for the conflict to be fixed. `Reihitsu.Core` stayed the one owner, this run's copy went, and the merge got an implementer, an audit of the resolution, and a full validator run, side by side. These spawns are not in `Usage` and `Time`.

## Suggestions

- A maintainer's answer that is recorded as a principle, with its reason, saves whole batches later: here it decided every output question of the run. The earlier run that asked for it needed seven stops.
- When a guard is widened for one cause, let the spec author list every way the same cause does harm before the draft. The spec author saw the hidden local as a separate question, although the draft's own boundary demanded the damage.
- Two runs in parallel moved the same private check to two shared places. A look at the open claims of the milestone for the same component, before a shared helper is placed, would show it earlier.
