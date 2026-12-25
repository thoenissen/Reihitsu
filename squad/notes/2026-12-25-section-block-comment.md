# section-block-comment

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #1563 |
| Pull request | #2491 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | The `{` of a switch section's block behind a comment on a line of its own | A: it stays behind the comment | yes |
| 2 | output question | The `{` behind the `*/` of a comment that starts on the label's line and ends on a later one | A: it starts the line below the comment | yes |
| 3 | output question | Comments that stand on the label's line in front of the block | A: they stay there and the `{` starts its own line | yes |

## Cost

- Stops: one batch of output questions, before the full spec draft.
- Repair rounds: two, neither caused by a validator failure. Round 1, after the spec checker: the change doc did not list kept spacing in front of the comment, and FMT-BREAK-002 contradicted the new requirement. Round 2, after the audit: ten test cases stated an output nobody had decided.
- Before the first audit, the implementer's first version was replaced: it moved the `{` of a block behind `;`, in some inputs only in the second run. The implementer found it by comparing with `main`.
- Spawned more than once: the spec author four times (shape questions, full draft, the skeptic's findings, round 1), the test implementer four times (matrix, the disputed row and the `;` cases, rounds 1 and 2), the implementer twice, the cleaner and the spec checker three times, the auditor twice.
- Most expensive: the skeptic, the first audit, the first test pass, and the full spec draft, for a production change of about 35 lines.
- The round 2 finding came from the lead's own decision, which had asked for tests that hold `main`'s output for the `;` shape.

## Usage

Session `dd1450b7-749c-5eb4-988a-20bd55ae7224`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 22 | 55 | 105 | 39.465 | 4.484 | 10.690.751 | 219.797 | 0 | 219.797 | 70.756 | 193.787 | 0:09:43 |
| spec-author | 1 | addeae17720ed9084 | Spec author for #1563 | large | medium | 1 | 10 | 20 | 14.905 | 4.070 | 929.088 | 156.069 | 156.069 | 0 | 15.562 | 147.411 | 0:03:17 |
| spec-author | 2 | afddf6c2d1f9768f3 | Spec author full draft #1563 | large | medium | 1 | 15 | 30 | 28.064 | 8.693 | 1.713.479 | 349.016 | 349.016 | 0 | 15.646 | 183.782 | 0:18:23 |
| skeptic | 1 | a31f63673b0530328 | Skeptic for #1563 | large | high | 1 | 18 | 36 | 28.792 | 9.880 | 2.387.172 | 216.187 | 216.187 | 0 | 15.146 | 201.043 | 0:14:48 |
| spec-author | 3 | a1f63c763b74d391a | Amend spec draft #1563 | large | medium | 1 | 8 | 16 | 7.160 | 1.144 | 419.737 | 73.846 | 73.846 | 0 | 15.617 | 65.133 | 0:04:21 |
| test-implementer | 1 | a07955808164b99e0 | Tests for #1563 | large | medium | 1 | 17 | 34 | 24.320 | 5.338 | 1.887.084 | 179.726 | 179.726 | 0 | 15.603 | 169.967 | 0:08:32 |
| implementer | 1 | a15af1f867ba6061c | Implement #1563 | large | medium | 1 | 19 | 38 | 22.512 | 7.158 | 1.581.097 | 128.655 | 128.655 | 0 | 15.598 | 118.901 | 0:08:54 |
| test-implementer | 2 | a912b7957a857ba95 | Test corrections #1563 | large | medium | 1 | 9 | 18 | 12.173 | 2.002 | 554.172 | 94.370 | 94.370 | 0 | 15.749 | 85.527 | 0:05:43 |
| implementer | 2 | a95df71e475fba1d0 | Rework fix #1563 | large | medium | 1 | 11 | 22 | 18.632 | 6.290 | 923.853 | 110.330 | 110.330 | 0 | 15.838 | 101.395 | 0:08:53 |
| cleaner | 1 | aea6f47b3abf9e004 | Cleaner for #1563 | medium | low | 1 | 6 | 12 | 1.784 | 62 | 134.302 | 33.000 | 33.000 | 0 | 15.533 | 17.469 | 0:01:26 |
| spec-checker | 1 | ac561dd385e270a86 | Spec checker for #1563 | medium | medium | 1 | 12 | 24 | 14.289 | 7.907 | 788.433 | 109.280 | 109.280 | 0 | 15.093 | 94.189 | 0:04:08 |
| spec-author | 4 | aab9a427ff528cae7 | Spec repair round 1 | large | medium | 1 | 8 | 16 | 9.817 | 2.274 | 407.685 | 79.473 | 79.473 | 0 | 15.678 | 69.639 | 0:04:24 |
| test-implementer | 3 | a3e661408560cacf2 | Tests repair round 1 | large | medium | 1 | 6 | 12 | 4.693 | 801 | 201.427 | 53.668 | 53.668 | 0 | 15.648 | 43.864 | 0:02:55 |
| cleaner | 2 | a6b72d8337be6b37a | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.386 | 107 | 69.438 | 17.719 | 17.719 | 0 | 15.529 | 9.095 | 0:01:22 |
| spec-checker | 2 | ae0227ff0791b265e | Spec re-check #1563 | medium | medium | 1 | 9 | 18 | 6.204 | 2.206 | 303.334 | 49.725 | 49.725 | 0 | 15.165 | 41.005 | 0:03:26 |
| auditor | 1 | a560782c02c4981c9 | Audit #1563 | large | high | 1 | 18 | 36 | 25.706 | 8.792 | 2.138.744 | 177.604 | 177.604 | 0 | 15.203 | 167.784 | 0:07:47 |
| test-implementer | 4 | a53ac6ea70caa60fd | Tests repair round 2 | large | medium | 1 | 7 | 14 | 6.456 | 816 | 352.385 | 82.787 | 82.787 | 0 | 15.640 | 72.991 | 0:03:48 |
| cleaner | 3 | abf03122f90587997 | Cleaner repair round 2 | medium | low | 1 | 7 | 14 | 4.008 | 679 | 169.946 | 41.622 | 41.622 | 0 | 15.731 | 25.893 | 0:01:44 |
| spec-checker | 3 | af1e72eee7f4330e8 | Spec check round 2 | medium | medium | 1 | 7 | 14 | 4.263 | 1.060 | 233.417 | 75.371 | 75.371 | 0 | 15.101 | 60.272 | 0:02:53 |
| auditor | 2 | a1efb548e3c6e2277 | Audit repair round 2 | large | high | 1 | 8 | 16 | 10.303 | 2.236 | 533.982 | 123.291 | 123.291 | 0 | 15.192 | 113.482 | 0:02:39 |
| validator | 1 | a34fee8df008c7fee | Validate final tree | small | low | 1 | 13 | 26 | 5.728 | 1.388 | 312.490 | 91.834 | 91.834 | 0 | 15.135 | 22.944 | 0:21:55 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 209 | 413 | 252.998 | 63.978 | 24.720.656 | 2.044.819 | 1.825.022 | 219.797 |
| medium | 45 | 90 | 31.934 | 12.021 | 1.698.870 | 326.717 | 326.717 | 0 |
| small | 13 | 26 | 5.728 | 1.388 | 312.490 | 91.834 | 91.834 | 0 |
| **Total** | 267 | 529 | 290.660 | 77.387 | 26.732.016 | 2.463.370 | 2.243.573 | 219.797 |

## Time

Each spawn's duration is in the `Duration` column above; the validator (0:21:55), the full spec draft (0:18:23), and the skeptic (0:14:48) took longest.

From the timing log; "full" is a whole test project:

| Role | Builds | Test runs | Test time |
|---|---|---|---|
| spec-author | 0 (0:00) | 3 full ArchitectureTests | 7:23 |
| skeptic | 0 (0:00) | 1 focused Formatter.Test | 1:25 |
| test-implementer | 0 (0:00) | 10 focused Formatter.Test, 1 focused Analyzer.Test, 4 full ArchitectureTests | 12:18 |
| implementer | 0 (0:00) | 6 focused Formatter.Test, 2 focused Analyzer.Test, 2 full ArchitectureTests | 7:13 |
| cleaner | 3 (2:58) | 3 focused Formatter.Test, 1 focused Analyzer.Test | 0:27 |
| spec-checker | 0 (0:00) | 2 focused Formatter.Test, 3 full ArchitectureTests | 6:43 |
| auditor | 0 (0:00) | 3 focused Formatter.Test | 0:53 |
| validator | 1 (1:06) | 1 full run of each of the 7 default projects, 1 focused SelfHosting.Test | 20:23 |

Some failed runs are not failures of the branch: one of the test implementer and two of the auditor ran in worktrees with other code.

## Decisions taken

14. The pull request shows the maintainer the case that follows answer 2 and the kept spacing. The run also decided to leave a block behind an empty statement as `main` has it; the deferred register holds that question.

## Suggestions

- A test that guards an output outside the run's issue should assert stability, not the text, when no spec decides that text. Neither the lead's decision nor the test implementer saw that here; it cost the second repair round.
- The change doc's list of visible changes was written before the code existed, so the changed spacing was only seen by the spec checker. The implementer's comparison with `main` had shown it for tabs; its handover could name such differences as missing from the change doc.
