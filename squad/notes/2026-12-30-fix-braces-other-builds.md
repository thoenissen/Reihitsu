# fix-braces-other-builds

| | |
|---|---|
| Date | 2026-12-30 |
| Run | issue #2553 |
| Pull request | #2557 |

## Questions to the maintainer

None. The answer *What cannot be formatted safely is not formatted*, recorded in `sdd/changes/2026-12/brace-embedded-statements.md`, covers every owner of a body and says that further shapes of this kind need no question.

## Cost

No stops and no repair rounds. No role was skipped except the issue manager, because no candidate was marked `issue`.

Spawned more than once: the spec author (the skeptic's three small amendments) and the test implementer (one new test contradicted the new requirement, and the shared check in `Reihitsu.Core` got direct tests once it existed).

The most expensive part in time was the validator, with 39 minutes. Its log lines add up to 22 minutes; about 7 minutes lie between the build and the first test project and about 10 minutes between the last project and the line-count rows.

`origin/main` gained one commit after the audit. It overlapped only in the requirement-ID ledger and in other sections of `sdd/specs/shared/code-fixes.md`, and merged without a conflict. The lead built the merged tree and ran the architecture tests and the tests of the affected rules on it; the full test set ran only before the merge.

## Usage

Session `00f62bb5-521f-5b67-b7cf-250e163fee50`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 11 | 35 | 65 | 28.325 | 3.670 | 6.464.692 | 209.539 | 0 | 209.539 | 71.650 | 179.107 | 0:09:48 |
| spec-author | 1 | aff6cd317f6b30d19 | Spec author for #2553 | large | medium | 1 | 15 | 30 | 31.462 | 9.907 | 1.646.522 | 186.786 | 186.786 | 0 | 16.383 | 177.307 | 0:09:04 |
| skeptic | 1 | a56ed3b24c6df4d58 | Skeptic for #2553 | large | high | 1 | 16 | 32 | 31.651 | 14.964 | 1.923.554 | 182.414 | 182.414 | 0 | 15.937 | 172.921 | 0:06:29 |
| spec-author | 2 | a0718411af108d238 | Spec amendment after skeptic | large | medium | 1 | 7 | 14 | 7.169 | 1.187 | 431.296 | 103.723 | 103.723 | 0 | 16.429 | 94.198 | 0:03:49 |
| test-implementer | 1 | abc63ebb8cbfd06e8 | Test implementer for #2553 | large | medium | 1 | 15 | 30 | 33.555 | 8.496 | 1.645.707 | 183.063 | 183.063 | 0 | 16.477 | 172.430 | 0:08:48 |
| implementer | 1 | ac5063224475ffb54 | Implementer for #2553 | large | medium | 1 | 11 | 22 | 13.083 | 2.438 | 787.318 | 114.301 | 114.301 | 0 | 16.534 | 103.611 | 0:07:28 |
| test-implementer | 2 | a925d1b76c64ac0b8 | Correct disputed test, Core tests | large | medium | 1 | 7 | 14 | 11.407 | 1.315 | 435.720 | 108.684 | 108.684 | 0 | 16.521 | 99.069 | 0:05:42 |
| cleaner | 1 | ac7faf1cec4421632 | Cleaner for #2553 | medium | low | 1 | 6 | 12 | 2.046 | 90 | 129.182 | 31.264 | 31.264 | 0 | 16.305 | 14.961 | 0:02:13 |
| spec-checker | 1 | a450b8e29b0c6e2c0 | Spec checker for #2553 | medium | medium | 1 | 9 | 18 | 14.368 | 7.715 | 645.457 | 118.974 | 118.974 | 0 | 15.926 | 103.050 | 0:04:42 |
| auditor | 1 | abb05418ea3d045b0 | Full audit for #2553 | large | high | 1 | 10 | 20 | 20.386 | 9.084 | 1.135.961 | 219.075 | 219.075 | 0 | 16.015 | 203.062 | 0:03:26 |
| validator | 1 | a4156e0d3b9ec61c1 | Validate the final tree | small | low | 1 | 15 | 30 | 4.409 | 188 | 262.605 | 114.831 | 114.831 | 0 | 15.856 | 13.741 | 0:39:18 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 116 | 227 | 177.038 | 51.061 | 14.470.770 | 1.307.585 | 1.098.046 | 209.539 |
| medium | 15 | 30 | 16.414 | 7.805 | 774.639 | 150.238 | 150.238 | 0 |
| small | 15 | 30 | 4.409 | 188 | 262.605 | 114.831 | 114.831 | 0 |
| **Total** | 146 | 287 | 197.861 | 59.054 | 15.508.014 | 1.572.654 | 1.363.115 | 209.539 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 3 full, Analyzer.Test 1 focused (333 s).
- test-implementer: test runs Analyzer.Test 3 focused, ArchitectureTests 2 full, Formatter.Test 1 focused, Core.Test 1 focused (422 s).
- implementer: test runs Analyzer.Test 3 focused, Formatter.Test 1 focused, Core.Test 1 focused, ArchitectureTests 1 full (338 s).
- cleaner: builds 1 (74 s); test runs Analyzer.Test 1 focused, Core.Test 1 focused, Formatter.Test 1 focused (34 s).
- spec-checker: test runs ArchitectureTests 1 full, Analyzer.Test 1 focused (182 s).
- validator: builds 1 (71 s); test runs Analyzer.Test, Formatter.Test, Core.Test, Cli.Test, ArchitectureTests, Tooling.Test, and Playground.Test 1 full each, SelfHosting.Test 1 focused (1264 s).
- lead: builds 1 (79 s); test runs ArchitectureTests 1 full and Analyzer.Test 1 focused, at the same time on the built tree (168 s).

The skeptic and the auditor ran only `scripts/apply-fix.sh`, `scripts/format.sh`, and `scripts/compile-fixture.sh`, which the log does not record.

## Decisions taken

Nine. The ones the maintainer may want to see: the fixes are withheld for all three conditions under which the formatter refuses braces next to a conditional directive, not only for the `#if` behind the body that the issue names; the case is a requirement of its own, SHARED-BRACE-004, instead of a case in SHARED-BRACE-003; and the conditions got one owner in `Reihitsu.Core`, used by the formatter and the fixes.

## Suggestions

- The validator's waits between its script calls cost about 17 minutes in this run. Its role file could ask for the build, the default run, and the line-count rows in one background command.
- The test implementer wrote two tests that contradicted each other on one shape. The wrong one asserted that the fix stays offered, so it was green until the implementation. The formatter already had the same condition, and running that source through `scripts/format.sh` would have shown the contradiction. When a run brings one surface in line with another, the role file could ask to run the guards' inputs through the surface that already behaves as required.
