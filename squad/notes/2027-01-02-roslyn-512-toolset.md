# roslyn-512-toolset

| | |
|---|---|
| Date | 2027-01-02 |
| Run | issue #2340 |
| Pull request | #2591 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Roslyn 5.12 reports a syntax error for a `#!` line in a branch the build does not compile: skip such a file, keep formatting it with a special case, or stay on 5.13? | A: skip it; it works again with the next update | yes |

## Cost

One stop, for the output question, raised in the repair round. One repair round, caused by the first validator: `Reihitsu.Analyzer.Test`, nine failed cases in `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests`, `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`, `RH5601UseTabsCorrectlyDirectiveTests`, and `RH5601UseTabsCorrectlyFormatterTests`, because the older compiler reports CS9378 and CS9314 there. The implementer's focused runs could not be expected to catch it: the diff named no rule, and a whole test project is the validator's run.

Skipped: the spec author and the skeptic, which the tooling lane does not run, and at first the test implementer, because no tool test was needed. The repair round added the spec author once and the test implementer twice (before and after the answer); the cleaner, spec checker, auditor, and validator ran twice.

The two full default runs took most of the wall-clock time. The first audit passed on a tree whose default run failed, since the audit comes before the validator.

## Usage

Session `33dca777-255f-524b-8480-7b2384990fa4`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 38 | 74 | 26.737 | 3.928 | 6.380.806 | 191.553 | 0 | 191.553 | 58.564 | 174.428 | 0:07:14 |
| implementer | 1 | a22e900fa6e16830f | Implementer for #2340 | large | medium | 1 | 10 | 20 | 12.875 | 2.518 | 536.516 | 83.290 | 83.290 | 0 | 14.881 | 74.253 | 0:06:54 |
| cleaner | 1 | a26815c16be542bfc | Cleaner for #2340 | medium | low | 1 | 5 | 10 | 1.700 | 309 | 93.187 | 18.752 | 18.752 | 0 | 14.616 | 10.624 | 0:03:16 |
| spec-checker | 1 | a2c81c0db5f31c95f | Spec check for #2340 | medium | medium | 1 | 7 | 14 | 4.017 | 1.096 | 183.465 | 44.766 | 44.766 | 0 | 14.194 | 30.574 | 0:02:40 |
| auditor | 1 | a98374bfc7d4fbf60 | Audit for #2340 | large | high | 1 | 8 | 16 | 13.574 | 4.361 | 428.402 | 103.920 | 103.920 | 0 | 14.332 | 94.971 | 0:03:31 |
| validator | 1 | a4541be5af1863d43 | Validate the final tree | small | low | 1 | 12 | 24 | 8.285 | 1.933 | 240.057 | 80.997 | 80.997 | 0 | 14.161 | 22.331 | 0:20:25 |
| test-implementer | 1 | ad9762ddf1431597f | Test repair for #2340 | large | medium | 1 | 16 | 32 | 25.646 | 7.033 | 1.959.198 | 187.609 | 187.609 | 0 | 14.857 | 179.241 | 0:17:04 |
| spec-author | 1 | ac9d118d72ffa4334 | Spec clarification for #2340 | large | medium | 1 | 9 | 18 | 9.833 | 3.052 | 405.406 | 71.474 | 71.474 | 0 | 14.959 | 56.517 | 0:04:36 |
| test-implementer | 2 | a79515bc7ae792566 | RH5404 tests for #2340 | large | medium | 1 | 13 | 26 | 11.162 | 1.275 | 749.170 | 177.692 | 177.692 | 0 | 14.991 | 83.282 | 0:12:55 |
| cleaner | 2 | a0bb6333bc2f61650 | Clean repair 1 | medium | low | 1 | 6 | 12 | 2.024 | 227 | 142.936 | 27.797 | 27.797 | 0 | 14.783 | 19.502 | 0:03:02 |
| spec-checker | 2 | a6a0349d836b7402f | Spec check of repair 1 | medium | medium | 1 | 7 | 14 | 5.486 | 2.333 | 253.025 | 69.008 | 69.008 | 0 | 14.410 | 60.626 | 0:03:04 |
| auditor | 2 | a33d6e4527a51a4be | Audit of repair 1 | large | high | 1 | 11 | 22 | 13.765 | 5.202 | 863.829 | 135.717 | 135.717 | 0 | 14.524 | 127.218 | 0:02:25 |
| validator | 2 | a426f9b81e6063401 | Validate the repaired tree | small | low | 1 | 13 | 26 | 4.504 | 827 | 294.321 | 83.386 | 83.386 | 0 | 14.333 | 20.755 | 0:23:40 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 105 | 208 | 113.592 | 27.369 | 11.323.327 | 951.255 | 759.702 | 191.553 |
| medium | 25 | 50 | 13.227 | 3.965 | 672.613 | 160.323 | 160.323 | 0 |
| small | 25 | 50 | 12.789 | 2.760 | 534.378 | 164.383 | 164.383 | 0 |
| **Total** | 155 | 308 | 139.608 | 34.094 | 12.530.318 | 1.275.961 | 1.084.408 | 191.553 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- implementer: builds 1 (174 s); test runs ArchitectureTests 1 full, SelfHosting.Test 1 focused (73 s).
- cleaner: builds 3 (200 s); test runs ArchitectureTests 2 full, Analyzer.Test 1 focused, Formatter.Test 1 focused (150 s).
- spec-checker: test runs ArchitectureTests 2 full (270 s).
- validator: builds 2 (128 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 2 full, ArchitectureTests 2 full, Tooling.Test 2 full, Playground.Test 2 full, SelfHosting.Test 1 focused (2453 s).
- test-implementer: test runs Analyzer.Test 7 focused, Formatter.Test 3 focused, ArchitectureTests 3 full (1146 s).
- spec-author: test runs Formatter.Test 1 focused, Analyzer.Test 1 focused, ArchitectureTests 1 full (151 s).

The auditor's builds are not in the log.

## Decisions taken

7. Two the maintainer may want to see: the binaries were rebuilt from the source of 1.11.0 and not from `main`, so the rules merged since then do not yet check this repository; and the spec examples that no longer hold under Roslyn 5.12 stay, each naming the condition it holds under. Decision 5, that the repair changes no visible output, was wrong and was corrected once the test implementer had run both versions.

## Suggestions

- A change of the Roslyn version can change visible output without any production path in the diff, and the tooling lane has neither a skeptic nor a full test run before the audit. The lead could run the default tests once on both versions, or have the implementer do it, before the audit, when `RoslynVersion` changes.
- The lead read the failing tests' extra compiler errors as proof that no output changes. A syntax error in a file decides whether the formatter and its fixes run at all, so a new compiler error in a fixture should be checked against FMT-PIPE-005 first.
