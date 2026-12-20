# wall-clock-time

| | |
|---|---|
| Date | 2026-12-17 |
| Run | issue #2320 |
| Pull request | #2321 |

## Questions to the maintainer

None. The issue is `agent-filed` and tooling only, so every departure from its text was the lead's decision.

## Cost

- No stops: no output question, no escalation.
- Two repair rounds and one architecture fix:
  - Audit 1 blocked with four findings (a `Skipped!` summary line gave no counts; two untested exit-code guarantees; an untested millisecond term; a continued spawn's duration included its waits). Repair round 1 fixed all four.
  - Audit 2 found that the per-prompt rounding of decision 9 was untested — the same class as audit 1's millisecond finding. Handled as an architecture finding: every multi-prompt fixture now carries fractions, and a reflection guard test keeps it that way.
  - Audit 3 passed with one text finding (the definition of a prompt was stated in four places that had drifted). The `usage.sh` comment edit fails the text-only proof by path, so it ran as repair round 2.
- The auditor was the most expensive role (four spawns, about a third of the requests), mostly on the rounding and the prompt definition — details of `usage.sh` that the issue's own text left open.

## Usage

Session `d42e7a5f-dd9e-50ae-81d7-2382c0c5f42a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 71 | 141 | 26.261 | 3.591 | 10.020.163 | 185.196 | 0 | 185.196 | 67.840 | 119.430 | 0:18:00 |
| test-implementer | 1 | a0f441f4f6c123c1e | Test implementer for #2320 | large | medium | 1 | 42 | 84 | 53.406 | 16.560 | 3.771.842 | 146.286 | 146.286 | 0 | 14.540 | 131.748 | 0:09:17 |
| implementer | 1 | ac498f13a8be24391 | Implementer for #2320 | large | medium | 1 | 32 | 64 | 26.489 | 7.102 | 2.012.967 | 177.223 | 177.223 | 0 | 14.565 | 83.984 | 0:13:51 |
| cleaner | 1 | a1bb81e03daa219d9 | Cleaner for #2320 | medium | low | 1 | 6 | 12 | 1.530 | 25 | 106.822 | 24.013 | 24.013 | 0 | 14.354 | 9.661 | 0:01:09 |
| spec-checker | 1 | a687041afc41c78a5 | Spec checker for #2320 | medium | medium | 1 | 5 | 10 | 1.860 | 95 | 100.541 | 32.860 | 32.860 | 0 | 13.915 | 18.947 | 0:00:27 |
| auditor | 1 | a8216dfba4c421774 | Auditor for #2320 | large | high | 1 | 42 | 84 | 38.317 | 22.454 | 4.279.023 | 151.841 | 151.841 | 0 | 13.958 | 137.885 | 0:05:59 |
| test-implementer | 2 | ac65b3e5861a3fe8d | Test implementer repair #2320 | large | medium | 1 | 27 | 54 | 25.111 | 5.152 | 1.804.033 | 92.149 | 92.149 | 0 | 14.522 | 83.472 | 0:06:06 |
| implementer | 2 | ab09a8714d94e4add | Implementer repair #2320 | large | medium | 1 | 14 | 28 | 8.789 | 600 | 509.261 | 47.376 | 47.376 | 0 | 14.462 | 38.759 | 0:03:27 |
| cleaner | 2 | a410b60df0e2cae41 | Cleaner repair #2320 | medium | low | 1 | 5 | 10 | 1.152 | 0 | 73.382 | 20.534 | 20.534 | 0 | 14.378 | 6.158 | 0:01:16 |
| spec-checker | 2 | a4d4f138f7b50279d | Spec checker repair #2320 | medium | medium | 1 | 6 | 12 | 2.048 | 162 | 107.624 | 29.428 | 29.428 | 0 | 13.943 | 15.487 | 0:00:30 |
| auditor | 2 | ae50888fe5a3816ee | Auditor repair #2320 | large | high | 1 | 25 | 50 | 22.791 | 10.198 | 1.282.439 | 86.201 | 86.201 | 0 | 14.020 | 72.183 | 0:03:46 |
| test-implementer | 3 | ab0323df9a05024d0 | Test implementer arch fix #2320 | large | medium | 1 | 13 | 26 | 16.447 | 3.496 | 657.552 | 75.962 | 75.962 | 0 | 14.459 | 61.505 | 0:04:35 |
| implementer | 3 | ac2e8a0d674ae6285 | Implementer docs #2320 | large | medium | 1 | 6 | 12 | 2.906 | 320 | 120.776 | 21.237 | 21.237 | 0 | 14.494 | 13.647 | 0:01:03 |
| cleaner | 3 | a304d8e01e0fa9dc8 | Cleaner arch fix #2320 | medium | low | 1 | 5 | 10 | 1.378 | 0 | 77.422 | 13.372 | 13.372 | 0 | 14.383 | 5.895 | 0:01:04 |
| spec-checker | 3 | a55a31a9badb0bbe8 | Spec checker arch fix #2320 | medium | medium | 1 | 5 | 10 | 1.822 | 97 | 105.500 | 28.288 | 28.288 | 0 | 13.949 | 20.785 | 0:00:28 |
| auditor | 3 | ad2317585e30e6214 | Auditor arch fix #2320 | large | high | 1 | 24 | 48 | 18.924 | 8.655 | 1.530.445 | 102.322 | 102.322 | 0 | 14.038 | 88.286 | 0:03:04 |
| implementer | 4 | a17c7c4241c06cfe2 | Implementer repair 2 #2320 | large | medium | 1 | 9 | 18 | 5.581 | 797 | 222.889 | 30.347 | 30.347 | 0 | 14.437 | 21.755 | 0:01:26 |
| spec-checker | 4 | a0ae8b46edc15c991 | Spec checker repair 2 #2320 | medium | medium | 1 | 6 | 12 | 2.503 | 200 | 139.930 | 26.133 | 26.133 | 0 | 13.919 | 18.660 | 0:00:34 |
| auditor | 4 | aada9886cf212c0ae | Auditor repair 2 #2320 | large | high | 1 | 17 | 34 | 14.701 | 8.019 | 652.001 | 58.207 | 58.207 | 0 | 13.992 | 50.658 | 0:02:29 |
| validator | 1 | a8a5ac311478b4d0c | Validator #2320 | small | low | 2 | 10 | 20 | 2.685 | 31 | 150.212 | 71.838 | 71.838 | 0 | 13.899 | 11.879 | 0:17:01 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 322 | 643 | 259.723 | 86.944 | 26.863.391 | 1.174.347 | 989.151 | 185.196 |
| medium | 38 | 76 | 12.293 | 579 | 711.221 | 174.628 | 174.628 | 0 |
| small | 10 | 20 | 2.685 | 31 | 150.212 | 71.838 | 71.838 | 0 |
| **Total** | 370 | 739 | 274.701 | 87.554 | 27.724.824 | 1.420.813 | 1.235.617 | 185.196 |

## Time

Spawn durations are in the `Duration` column above. The lead's 0:18:00 excludes its waits for background roles; the slowest spawns were the validator (0:17:01, the default test set) and the first implementer (0:13:51, which included the slowest-classes measurement below).

The timing log covers only the runs after the implementer added the role rule to `squad/README.md`, and only the roles that set the variables: 13 lines, all test runs, no build. The validator's default run and the cleaners' builds are not in it (see *Suggestions*).

| Project | Full runs | Focused runs |
|---|---|---|
| Reihitsu.Tooling.Test | 3 | 8 |
| Reihitsu.ArchitectureTests | 3 | 0 |

| Role | Test runs | Summed seconds | Builds |
|---|---|---|---|
| test-implementer | 10 | 280 | – |
| implementer | 2 | 107 | – |
| auditor | 1 | 2 | – |

### Slowest analyzer test classes

The issue's one-off measurement. Command, on ff3cbe4 in Release in the cloud sandbox: `scripts/test.sh --project analyzer --logger "trx;LogFileName=analyzer.trx" --results-directory /tmp/trx-measure`. 16,492 tests in 619 classes; `dotnet test` reported 11 m 39 s, the whole command 12 m 27 s. Per-test durations sum to 1,791 s because tests run in parallel, so a class's sum is its share of the work, not wall time it alone adds. About 3 of the 12 minutes overlapped with other Debug test runs on the same machine, so the figures are somewhat high.

| # | Class (`Reihitsu.Analyzer.Test.` omitted) | Tests | Summed seconds |
|---|---|---|---|
| 1 | `Formatting.ParameterListLayoutCodeFixCostTests` | 3 | 63.2 |
| 2 | `Formatting.RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests` | 169 | 43.3 |
| 3 | `Formatting.RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests` | 234 | 34.5 |
| 4 | `Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests` | 2 | 33.1 |
| 5 | `Formatting.RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests` | 90 | 32.4 |
| 6 | `Formatting.RH5404ElementMustNotBeOnSingleLineAnalyzerTests` | 182 | 32.1 |
| 7 | `Formatting.RH5403StatementMustNotBeOnSingleLineAnalyzerTests` | 142 | 28.0 |
| 8 | `Formatting.RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests` | 121 | 28.0 |
| 9 | `Formatting.RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzerTests` | 81 | 27.4 |
| 10 | `Formatting.RH5514MethodAttributeListsMustFollowShapeRulesAnalyzerTests` | 153 | 23.5 |
| 11 | `Design.RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests` | 213 | 23.1 |
| 12 | `Formatting.RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests` | 62 | 23.1 |
| 13 | `Ordering.RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzerTests` | 159 | 23.0 |
| 14 | `Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixCostTests` | 1 | 22.1 |
| 15 | `Ordering.RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzerTests` | 91 | 21.1 |
| 16 | `Formatting.RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzerTests` | 108 | 20.7 |
| 17 | `Formatting.RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzerTests` | 126 | 20.6 |
| 18 | `Formatting.RH7101DoNotCombineFieldsCommentAndDirectiveTests` | 160 | 20.6 |
| 19 | `Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` | 50 | 20.5 |
| 20 | `Formatting.RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests` | 121 | 20.0 |

## Decisions taken

Twelve, all tooling only. The ones a reviewer may want to see: the timing log is opt-in (no default location outside the repository, unlike the issue's proposal); a spawn's duration sums its prompts' spans instead of first-to-last message; the role rule in `squad/README.md` that makes roles write the log.

## Suggestions

- The timing log stays sparse unless the lead's spawn prompts carry `SQUAD_ROLE` and `REIHITSU_TIMING_LOG`: in this run the validator and the cleaners, who read the rule in `squad/README.md` too, did not set them, so the longest test run of the run (the validator's, 17 minutes) is missing. Consider having `squad/lead.md` name the two variables in every role prompt, or having the scripts derive the log path from `sdd/work/<slug>/` themselves.
- Auditor rounds were spent on behavior the issue's text left open (rounding, prompt boundaries). For tooling issues whose output is a number, the test implementer could be asked to pin the computation's edge cases (fractions, several prompts) up front.
