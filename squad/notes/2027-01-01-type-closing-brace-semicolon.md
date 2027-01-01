# type-closing-brace-semicolon

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2064 |
| Pull request | #2573 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question, escalation 5 | A new rule for the semicolon, its range, and its texts | A Clarity rule, RH3108, with the proposed texts | yes |
| 2 | output question | An empty type that the RH5412 family also reports | Reported beside it; the fix removes only the semicolon | yes |
| 3 | output question | A semicolon the formatter keeps for another build | Not reported | yes |
| 4 | output question | A comment or directive between the brace and the semicolon | Reported, no fix | yes |
| 5 | output question | A declaration behind the semicolon on the brace's line | Stays on that line | yes |
| 6 | output question | Something behind a semicolon that starts its own line | Keeps its own line | yes |

## Cost

Two stops, both output questions before the tests (5 questions, then 1). Three repair rounds. The first came from the spec check: the change doc missed a changed RH5110 result and showed the RH5404 one without blocks; two tests followed from it. The second came from the full audit: a private copy of a shared whitespace helper, and a stale list in a formatter spec. The third came from CI after publishing: two RH3108 test methods had 13 and 16 data rows, over RH2010's limit of 10 (`Reihitsu.SelfHosting.Test`, `AnalyzerReportsNoViolationsOnOwnSourceCode`, the RH2010 row). No local run could catch it: the focused runs do not include the self-hosting project, and the validator's filter selects only the RH2008 and RH2111 rows.

Spawned more than once: the spec author, six times (shape questions, full draft, amendment after the skeptic, a wrong reason the test implementer found, and one per repair round); the cleaner, five times (the first pass, the three repair rounds, and the first merge of `main`); the spec checker and the test implementer, three times; the implementer, auditor, and validator, twice each.

The run was most expensive in the specification and in the first test pass, which alone wrote about 280 thousand cache tokens. `main` was merged twice after a full test run, both times with no conflict; the full run was repeated locally after the second merge, in the CI repair, together with the whole self-hosting project.

## Usage

Session `7eef14b1-0dd3-5973-bf60-54a2a09efde3`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 31 | 82 | 168 | 49.487 | 3.731 | 15.421.766 | 233.744 | 0 | 233.744 | 58.572 | 219.479 | 0:08:45 |
| spec-author | 1 | af2ed517211ac4ede | Spec author for #2064 | large | medium | 1 | 10 | 20 | 16.033 | 6.111 | 1.167.336 | 199.753 | 199.753 | 0 | 14.661 | 191.579 | 0:03:34 |
| spec-author | 2 | ac6978850defad46b | Full spec draft for #2064 | large | medium | 1 | 10 | 20 | 26.458 | 9.168 | 1.135.527 | 192.421 | 192.421 | 0 | 14.894 | 184.014 | 0:07:07 |
| skeptic | 1 | ac09b9eb77b42a4b4 | Skeptic for #2064 | large | high | 1 | 18 | 36 | 30.387 | 15.066 | 2.239.765 | 185.579 | 185.579 | 0 | 14.337 | 177.269 | 0:07:51 |
| spec-author | 3 | a623adee9154a89aa | Amend spec draft for #2064 | large | medium | 2 | 12 | 24 | 23.685 | 9.051 | 1.235.399 | 163.366 | 163.366 | 0 | 15.090 | 154.763 | 0:05:01 |
| test-implementer | 1 | a5ff45a202f61b7a4 | Write tests for #2064 | large | medium | 1 | 25 | 50 | 58.731 | 14.956 | 4.625.267 | 281.275 | 281.275 | 0 | 14.886 | 272.878 | 0:18:09 |
| spec-author | 4 | a1a3ceccc2373a248 | Correct RH3108-003 reason | large | medium | 2 | 8 | 18 | 8.525 | 2.425 | 298.771 | 57.577 | 57.577 | 0 | 14.897 | 48.524 | 0:01:08 |
| implementer | 1 | a6e91e5934ad58190 | Implement #2064 | large | medium | 2 | 11 | 22 | 17.510 | 2.917 | 1.074.152 | 161.672 | 161.672 | 0 | 15.030 | 152.486 | 0:05:49 |
| cleaner | 1 | a89ed297b9da2f268 | Clean up #2064 | medium | low | 1 | 6 | 12 | 2.082 | 196 | 142.078 | 35.832 | 35.832 | 0 | 14.820 | 21.014 | 0:02:08 |
| spec-checker | 1 | a56c2057a873d3b40 | Spec check for #2064 | medium | medium | 1 | 8 | 16 | 12.456 | 7.617 | 464.735 | 121.198 | 121.198 | 0 | 14.389 | 106.811 | 0:03:00 |
| spec-author | 5 | a5c9fae9e080251af | Repair change doc for #2064 | large | medium | 1 | 10 | 20 | 11.587 | 3.022 | 511.247 | 82.504 | 82.504 | 0 | 14.941 | 73.407 | 0:06:05 |
| test-implementer | 2 | a45b2404fef566c96 | Fix-result tests for #2064 | large | medium | 1 | 10 | 20 | 9.286 | 1.203 | 649.816 | 110.071 | 110.071 | 0 | 14.970 | 101.590 | 0:03:53 |
| cleaner | 2 | a96b5a648efb67641 | Clean up repair round 1 | medium | low | 1 | 7 | 14 | 2.064 | 193 | 131.465 | 19.688 | 19.688 | 0 | 14.850 | 11.326 | 0:01:58 |
| spec-checker | 2 | a07b72684415c46b8 | Spec check repair round 1 | medium | medium | 1 | 11 | 22 | 11.191 | 5.647 | 671.327 | 97.538 | 97.538 | 0 | 14.428 | 89.138 | 0:03:44 |
| auditor | 1 | a0ebdc384f410a7f8 | Full audit of #2064 | large | high | 1 | 13 | 26 | 24.056 | 12.289 | 1.772.766 | 257.595 | 257.595 | 0 | 14.459 | 243.138 | 0:03:48 |
| implementer | 2 | af5707153b05a9224 | Implement repair round 2 | large | medium | 2 | 8 | 16 | 6.144 | 946 | 323.092 | 63.349 | 63.349 | 0 | 14.904 | 54.289 | 0:02:26 |
| spec-author | 6 | a9d2532aa5b87cadc | Repair formatter spec texts | large | medium | 1 | 7 | 14 | 5.958 | 1.298 | 309.332 | 81.771 | 81.771 | 0 | 14.857 | 72.758 | 0:00:51 |
| cleaner | 3 | ab942d6aef63293eb | Clean up repair round 2 | medium | low | 1 | 6 | 12 | 1.615 | 67 | 107.106 | 25.931 | 25.931 | 0 | 14.846 | 11.087 | 0:01:54 |
| spec-checker | 3 | a3c69f7b207981e1a | Spec check repair round 2 | medium | medium | 1 | 8 | 16 | 5.713 | 2.171 | 265.338 | 53.198 | 53.198 | 0 | 14.451 | 44.775 | 0:02:20 |
| auditor | 2 | a94d564f61a89e0ca | Audit repair round 2 | large | high | 1 | 8 | 16 | 7.248 | 1.523 | 399.854 | 85.581 | 85.581 | 0 | 14.555 | 77.051 | 0:01:21 |
| validator | 1 | a822547eb56c357ad | Validate #2064 | small | low | 2 | 12 | 24 | 4.296 | 517 | 206.469 | 87.130 | 87.130 | 0 | 14.350 | 14.781 | 0:30:56 |
| cleaner | 4 | a31c6065f17dd360a | Clean up merged tree | medium | low | 1 | 4 | 8 | 1.714 | 148 | 71.667 | 22.497 | 22.497 | 0 | 14.899 | 14.086 | 0:03:01 |
| test-implementer | 3 | aee3cafe289b2706a | Repair CI test finding | large | medium | 1 | 7 | 14 | 8.028 | 849 | 290.267 | 72.636 | 72.636 | 0 | 14.904 | 64.221 | 0:07:49 |
| cleaner | 5 | a0e15e1278dde34ab | Clean up CI repair | medium | low | 1 | 6 | 12 | 2.163 | 245 | 111.374 | 26.152 | 26.152 | 0 | 14.843 | 11.311 | 0:02:48 |
| validator | 2 | afbe5f4586fc7e9d4 | Validate CI repair | small | low | 1 | 14 | 28 | 6.437 | 1.111 | 261.580 | 115.858 | 115.858 | 0 | 14.482 | 19.258 | 0:31:25 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 239 | 484 | 303.123 | 84.555 | 31.454.357 | 2.228.894 | 1.995.150 | 233.744 |
| medium | 56 | 112 | 38.998 | 16.284 | 1.965.090 | 402.034 | 402.034 | 0 |
| small | 26 | 52 | 10.733 | 1.628 | 468.049 | 202.988 | 202.988 | 0 |
| **Total** | 321 | 648 | 352.854 | 102.467 | 33.887.496 | 2.833.916 | 2.600.172 | 233.744 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 3 full, Analyzer.Test 1 focused (291 s).
- test-implementer: test runs Formatter.Test 1 focused, ArchitectureTests 2 full, Analyzer.Test 3 focused (179 s).
- implementer: builds 2 (54 s); test runs Formatter.Test 3 focused, Analyzer.Test 5 focused, Core.Test 1 focused, ArchitectureTests 2 full (318 s).
- cleaner: builds 4 (208 s); test runs Analyzer.Test 6 focused, Formatter.Test 2 focused, Core.Test 1 focused, ArchitectureTests 4 full (260 s).
- spec-checker: test runs ArchitectureTests 3 full, Analyzer.Test 2 focused (291 s).
- validator: builds 1 (43 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 2 full, ArchitectureTests 2 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1709 s).

After publishing, the CI repair ran in a fresh working folder, whose log holds:

- test-implementer: test runs SelfHosting.Test 2 focused, Analyzer.Test 1 focused, ArchitectureTests 1 full (369 s).
- cleaner: builds 1 (63 s); test runs Analyzer.Test 1 focused, Formatter.Test 1 focused, ArchitectureTests 1 focused (81 s).
- validator: builds 1 (63 s); test runs Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 full (1360 s).

In the first validation, the default test set ran twice up to the architecture tests: the first run has no lines for the projects after them.

## Decisions taken

16. Worth the maintainer's eye: an adjacent fix in the formatter, which now keeps the semicolon of an extension block below a conditional directive, also in the results of the RH5404 and RH5110 fixes; and the sentence that SHARED-DIAG-008 gained, which lets a rule stay silent where the requested change can break another build.

## Suggestions

- A decision that changes the formatter also changes every code fix that formats the node. The amendment after the skeptic named one of two affected fixes, and the other one cost the first repair round. The spec author's role file asks for this list for the first draft; it could ask for it again in an amendment that adds a formatter change.
- The question about a declaration behind the semicolon showed it only on the brace's line, so the other position needed a stop of its own. A question about what stands behind a token could always show that token on both lines.
- The validator's self-hosting filter covers the line-count rules only, although RH2010 also judges every new test file. Running the analyzer rows (`Name~AnalyzerReportsNoViolationsOnOwnSourceCode`) when a test file grew would have caught the CI failure before publishing.
