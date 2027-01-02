# pattern-combinator-line

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #1930 |
| Pull request | #2566 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question, 5 | Does the new rule exist? | It exists, as a warning with a Fix All code fix | yes |
| 2 | output question | Is a combinator alone on its line reported? | Reported | yes |
| 3 | output question | Is a combinator that starts its line in another column reported? | Reported | yes |
| 4 | output question | Is a combinator in the middle of a line reported when its chain is wrapped elsewhere? | Reported | yes |
| 5 | output question | Is a combinator with a comment behind it reported? | Reported, without a fix | yes |
| 6 | output question | Does the fix write a chain in a `for` header or a tuple on one line? | It does | yes |
| 7 | output question | Does the fix format the code inside the patterns? | It does | yes |
| 8 | output question | Is a combinator in the middle of a line next to a multi-line pattern reported? | Reported | yes |
| 9 | output question | Is a combinator in the right column reported in a tuple or a `for` header? | Not reported | yes |
| 10 | output question | Is a combinator alone above a multi-line brace reported there? | Not reported | yes |
| 11 | output question | The texts of the rule, the fix, and the rule page | As drafted | yes |
| 12 | 9 | Do two new shared types stay in `Reihitsu.Core`? | They stay | yes |
| 13 | output question | Is a combinator reported when a comment over several lines stands between it and its pattern? | Not reported | yes |

With the answer to question 13 the maintainer asked to do everything further as recommended, so the run did not stop again.

## Cost

Four stops: three batches of output questions (6, 5, and 1) and escalation 9. Three repair rounds, a final round that changed only text and tests, and a change of test form. Four audits; the first two had findings.

- Spec author, 11 spawns: the shape questions, the draft, and nine amendments or corrections, most of one requirement or example each.
- Test implementer, 6 spawns; implementer, 3; spec checker, 5; cleaner, 3; auditor, 4; validator, 2.

Where the run got expensive:

- The decision to refuse the fix for a tested expression over several lines named the shapes found by then, not the cause. The first audit found the same defect behind a tested expression on one line that the formatter spreads, which took a whole round; the second audit found one more member, which needed text only.
- Comments that span several lines raised findings in the first two spec checks, and one of them an output question late in the run. The test implementer had named the shape in its first handover as not covered by the spec, and the lead did not act on it.
- The cost tests varied the length of one chain only and measured stored answers, so quadratic growth was found in two rounds.

Escalation 9 was asked too late: the implementer had built the two shared types before the maintainer was asked. The lead's decision named one condition to share and did not say that a further one has to come back first.

Validator failures: none in the default set. The lead's own self-hosting run of RH2010 (more than 10 data rows) failed on five test methods of the run, which the validator's rows (RH2008 and RH2111) do not cover. The test implementer's focused runs could have caught it with that row added. The second validator run took the whole self-hosting project; its one failure was the check that `sdd/work/` is empty, which holds only after the folder is deleted.

## Usage

Session `287bad57-963e-5903-9607-337031bb6f48`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 41 | 107 | 216 | 76.875 | 10.271 | 24.324.687 | 345.261 | 0 | 345.261 | 58.566 | 294.083 | 0:19:52 |
| spec-author | 1 | adc7d4b2dd6decf2b | Spec author for #1930 | large | medium | 1 | 7 | 14 | 10.454 | 3.327 | 448.158 | 110.485 | 110.485 | 0 | 14.713 | 102.259 | 0:02:12 |
| spec-author | 2 | a78be16328a9fba63 | Full spec draft for #1930 | large | medium | 1 | 17 | 34 | 41.908 | 15.691 | 1.875.114 | 178.633 | 178.633 | 0 | 14.980 | 170.140 | 0:09:54 |
| skeptic | 1 | a0bae20f52cdb099a | Skeptic for #1930 | large | high | 1 | 19 | 38 | 37.992 | 18.521 | 2.617.905 | 201.773 | 201.773 | 0 | 14.473 | 193.327 | 0:07:15 |
| spec-author | 3 | abaa0def4b0217604 | Amend spec draft for #1930 | large | medium | 2 | 13 | 26 | 35.401 | 10.836 | 1.356.259 | 163.451 | 163.451 | 0 | 15.189 | 154.749 | 0:08:37 |
| test-implementer | 1 | a78df24be999d96d1 | Tests for RH5309 | large | medium | 1 | 31 | 62 | 67.045 | 17.647 | 5.951.144 | 272.211 | 272.211 | 0 | 14.935 | 263.765 | 0:21:15 |
| spec-author | 4 | a21a36e9fa6ee252d | Correct three RH5309 spec examples | large | medium | 1 | 8 | 16 | 6.330 | 1.332 | 346.637 | 61.676 | 61.676 | 0 | 15.000 | 53.163 | 0:01:11 |
| implementer | 1 | a7e2b24be4736e410 | Implement RH5309 | large | medium | 1 | 16 | 32 | 37.231 | 10.968 | 2.477.681 | 252.660 | 252.660 | 0 | 15.022 | 244.124 | 0:11:48 |
| spec-author | 5 | a6fab6a622c57213e | Move RH5309 change doc to 2027-01 | large | medium | 1 | 5 | 10 | 3.840 | 749 | 159.887 | 60.115 | 60.115 | 0 | 14.995 | 51.607 | 0:00:45 |
| cleaner | 1 | a49a84887ef6199d8 | Clean up RH5309 changes | medium | low | 1 | 7 | 14 | 2.984 | 461 | 198.917 | 38.052 | 38.052 | 0 | 14.987 | 29.553 | 0:06:55 |
| spec-checker | 1 | afb618d73fd93bde5 | Spec check for RH5309 | medium | medium | 1 | 17 | 34 | 22.224 | 14.273 | 1.753.962 | 153.921 | 153.921 | 0 | 14.534 | 145.415 | 0:04:14 |
| spec-author | 6 | aaa971be50880c88d | Repair spec findings for RH5309 | large | medium | 1 | 9 | 18 | 12.627 | 3.924 | 492.612 | 92.637 | 92.637 | 0 | 15.056 | 84.068 | 0:05:01 |
| spec-author | 7 | a9ca50faeedcfa1b0 | Amend spec for batch 3 answer | large | medium | 1 | 7 | 14 | 10.545 | 3.174 | 371.459 | 102.063 | 102.063 | 0 | 15.246 | 93.304 | 0:03:41 |
| test-implementer | 2 | adae17816d860b08a | Repair tests for RH5309 | large | medium | 2 | 16 | 34 | 21.718 | 5.463 | 1.585.728 | 134.148 | 134.148 | 0 | 15.213 | 125.424 | 0:11:57 |
| implementer | 2 | a32158e9fa4feeed2 | Repair RH5309 analyzer | large | medium | 1 | 7 | 14 | 8.435 | 3.374 | 340.666 | 80.744 | 80.744 | 0 | 15.270 | 71.960 | 0:05:48 |
| cleaner | 2 | a50d2937c2a877d19 | Clean up RH5309 repair | medium | low | 1 | 7 | 14 | 2.258 | 317 | 171.111 | 25.838 | 25.838 | 0 | 15.150 | 17.176 | 0:03:21 |
| spec-checker | 2 | a42a13f65f008e48b | Second spec check for RH5309 | medium | medium | 1 | 11 | 22 | 11.372 | 5.820 | 678.915 | 106.712 | 106.712 | 0 | 14.739 | 91.975 | 0:02:40 |
| spec-author | 8 | a8b465ebd88daab26 | Repair round 2 spec text | large | medium | 1 | 8 | 16 | 13.478 | 4.577 | 485.643 | 104.970 | 104.970 | 0 | 15.232 | 95.582 | 0:04:50 |
| test-implementer | 3 | acf7912188f8155e9 | Add two requirement tags | large | medium | 1 | 8 | 16 | 4.119 | 241 | 251.004 | 43.736 | 43.736 | 0 | 15.193 | 34.387 | 0:03:30 |
| spec-checker | 3 | abfa1d8e84cfd3b67 | Third spec check for RH5309 | medium | medium | 1 | 10 | 20 | 10.779 | 5.544 | 629.940 | 102.710 | 102.710 | 0 | 14.745 | 87.967 | 0:04:23 |
| auditor | 1 | a25fd56864683c034 | Full audit for RH5309 | large | high | 2 | 21 | 42 | 42.008 | 17.096 | 4.180.755 | 298.605 | 298.605 | 0 | 14.855 | 289.133 | 0:13:56 |
| spec-author | 9 | af0144705bbf33243 | Repair round 3 spec for RH5309 | large | medium | 1 | 9 | 18 | 16.246 | 4.349 | 565.777 | 109.604 | 109.604 | 0 | 15.250 | 94.356 | 0:05:13 |
| test-implementer | 4 | a3f9b387a1b7384c9 | Round 3 tests for RH5309 | large | medium | 1 | 12 | 24 | 23.482 | 7.603 | 1.010.595 | 129.152 | 129.152 | 0 | 15.224 | 119.772 | 0:07:44 |
| implementer | 3 | ab5bfbe1293681933 | Round 3 repair of RH5309 | large | medium | 1 | 10 | 20 | 19.267 | 7.986 | 766.877 | 118.921 | 118.921 | 0 | 15.355 | 109.410 | 0:09:25 |
| cleaner | 3 | a32284f507b637096 | Clean up round 3 repair | medium | low | 1 | 6 | 12 | 1.868 | 53 | 143.429 | 34.783 | 34.783 | 0 | 15.152 | 19.633 | 0:03:13 |
| spec-checker | 4 | a62c78de9de77af75 | Round 3 spec check for RH5309 | medium | medium | 1 | 11 | 22 | 12.186 | 6.720 | 843.285 | 127.236 | 127.236 | 0 | 14.756 | 112.482 | 0:03:25 |
| auditor | 2 | a6a41e112ccab3de6 | Repair audit for RH5309 | large | high | 2 | 21 | 42 | 26.287 | 8.527 | 2.361.569 | 168.667 | 168.667 | 0 | 14.935 | 153.734 | 0:09:26 |
| spec-author | 10 | aea9dae4d553f9676 | Final round spec text for RH5309 | large | medium | 1 | 10 | 20 | 13.573 | 3.731 | 542.909 | 89.559 | 89.559 | 0 | 15.313 | 74.248 | 0:04:46 |
| test-implementer | 5 | a974ed64b5fb03814 | Final round tests for RH5309 | large | medium | 2 | 12 | 26 | 13.341 | 3.019 | 695.289 | 187.340 | 187.340 | 0 | 15.313 | 82.113 | 0:14:24 |
| auditor | 3 | a24a67240e1fd3982 | Final delta audit for RH5309 | large | high | 2 | 12 | 24 | 15.289 | 4.042 | 1.108.570 | 141.023 | 141.023 | 0 | 14.961 | 126.064 | 0:04:51 |
| spec-checker | 5 | aedd4b3d415269d94 | Final spec check for RH5309 | medium | medium | 1 | 6 | 12 | 6.034 | 3.169 | 205.079 | 70.344 | 70.344 | 0 | 14.755 | 55.591 | 0:02:38 |
| spec-author | 11 | a3164106bc5a4cb66 | Correct one change doc sentence | large | medium | 1 | 5 | 10 | 2.749 | 640 | 97.589 | 31.529 | 31.529 | 0 | 15.117 | 16.414 | 0:00:24 |
| validator | 1 | acd8d86d00674ce48 | Full validation for RH5309 | small | low | 2 | 10 | 20 | 4.283 | 875 | 167.093 | 85.138 | 85.138 | 0 | 14.688 | 15.769 | 0:11:16 |
| test-implementer | 6 | adcb844a3a2b85d2b | Split tests over the row limit | large | medium | 1 | 8 | 16 | 10.826 | 1.618 | 323.829 | 69.023 | 69.023 | 0 | 15.496 | 53.529 | 0:05:19 |
| validator | 2 | ac5e7c35b313b3b12 | Validate the final tree | small | low | 2 | 13 | 26 | 6.768 | 921 | 247.475 | 120.919 | 120.919 | 0 | 14.763 | 21.250 | 0:18:07 |
| auditor | 4 | a331dd5af270fc57f | Audit the test split | large | high | 1 | 8 | 16 | 7.216 | 825 | 381.894 | 79.765 | 79.765 | 0 | 14.859 | 64.908 | 0:02:08 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 406 | 818 | 578.282 | 169.531 | 55.120.237 | 3.627.751 | 3.282.490 | 345.261 |
| medium | 75 | 150 | 69.705 | 36.357 | 4.624.638 | 659.596 | 659.596 | 0 |
| small | 23 | 46 | 11.051 | 1.796 | 414.568 | 206.057 | 206.057 | 0 |
| **Total** | 504 | 1.014 | 659.038 | 207.684 | 60.159.443 | 4.493.404 | 4.148.143 | 345.261 |

## Time

The duration of every spawn is in the `Duration` column above. From the timing log:

| Role | Full runs | Focused runs | Builds | Build time | Test time |
|---|---|---|---|---|---|
| spec-author | architecture 6 | - | 0 | - | 12:49 |
| test-implementer | architecture 6 | analyzer 31, formatter 20, self-hosting 1 | 3 | 3:02 | 32:09 |
| implementer | architecture 3 | analyzer 12, formatter 6, self-hosting 3 | 6 | 5:10 | 21:28 |
| cleaner | architecture 3 | analyzer 7, formatter 5, self-hosting 1 | 3 | 4:06 | 14:56 |
| spec-checker | architecture 5 | analyzer 4 | 0 | - | 9:38 |
| auditor | - | analyzer 13, formatter 13 | 1 | 1:14 | 9:51 |
| validator | analyzer, architecture, CLI, Core, formatter, Playground, and tooling 2 each, self-hosting 1 | self-hosting 2 | 2 | 2:15 | 45:17 |
| lead | - | self-hosting 1 | 1 | 1:13 | 1:32 |

Runs that took place at the same time are counted in full each. The cost tests are counted under the project the log names for them.

## Decisions taken

22. The maintainer may want to see that the fix is withheld for a whole class: wherever the formatter's own layout of the `is` expression would put the `is` on a later line, in a tuple, a `for` header, and an interpolated string too, where a fix would sometimes work.

## Suggestions

- Add RH2010 to the self-hosting rows the validator runs when a test file grew. This is the second run in two days that broke it; the first one found it in CI.
- When the lead decides to share one condition through `Reihitsu.Core`, have the decision say that any further shared type comes back before it is built, so that escalation 9 is asked in time.
- When a handover names a shape the spec does not cover, have the lead route it before the next role, also when the role calls it rare.
