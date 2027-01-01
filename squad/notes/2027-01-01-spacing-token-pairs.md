# spacing-token-pairs

| | |
|---|---|
| Date | 2027-01-01 |
| Run | issue #2359 |
| Pull request | #2570 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Who reports the space in front of a `(`? | RH6006, declarations and attributes included | yes |
| 2 | output question | Who reports `typeof (C)` and its four siblings? | RH6006 | yes |
| 3 | output question | Who reports the space in front of a `[`? | RH6007, types and declarations included | yes |
| 4 | output question | Is `when(b)` reported? | RH6001, in front of a `(` only | yes |
| 5 | output question, 5 | Is a keyword glued to the code in front of it reported? | New rule RH6026 for `switch`, `with`, and `when` | yes |
| 6 | output question | Does that rule report two spaces? | Anything but exactly one | yes |
| 7 | output question | Who reports `global ::`? | RH6016 | yes |
| 8 | output question, 5 | Is a spaced range operator reported? | New rule RH6027, ranges only | yes |
| 9 | output question | Who reports the missing space behind a `{`? | RH6009, every brace but an interpolation's | yes |
| 10 | output question | Are five further parentheses RH6006's? | All five | yes |
| 11 | output question | Does RH6027 report a side without a bound? | It does not | yes |
| 12 | output question | Does RH6009 report `{;`, which RH6003 asks for? | It does not | yes |
| 13 | output question | Does the formatter write the space behind a brace in a one-line interpolation before C# 11? | It does | yes |
| 14 | output question | Title and message of RH6026 | "exactly one space" | yes |
| 15 | output question | Code-fix title of RH6027 | As drafted | yes |
| 16 | output question | Wording of the seven rule pages | As drafted, without two exception notes | yes |

Asked besides, without stopping: may the three settled entries of the deferred register be deleted? The maintainer said yes after CI was green; they were deleted in a commit of their own.

## Cost

Three stops, one per batch of questions (9, 5, and 2), and three repair rounds: documents only, one dead condition with two missing test rows and a rename, and the form of tests only. Three audits; the first had four small findings, none about an output, the others none.

- The third batch was avoidable. Both spec-author drafts listed the code-fix title of RH6027 and the new page texts as visible output, and the lead did not compare that list with the questions before the second batch; the spec checker found it.
- The skeptic paid for itself: it found that the draft contradicted RH6003's fix and that the formatter itself writes a shape RH6009 would report.
- The implementer disputed three cost tests that never ran their analyzer. One of them was green.
- Validator failure: `Reihitsu.SelfHosting.Test`, RH2010 (more than 10 data rows) on 13 test methods of the run. The default set does not show it; the lead had added RH2010 to the validator's filter after reading an earlier note. The test implementer's focused runs could have caught it only through the self-hosting rows. It cost a repair round, an audit, and a second full run.
- The lead paired a cost-test run with an agent that would have run the architecture tests, and called the second one off before it built.

## Usage

Session `9a6af735-e3dc-5fe4-a2c0-3d8c55f2b49c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 27 | 72 | 141 | 71.943 | 8.368 | 16.158.970 | 276.744 | 0 | 276.744 | 58.570 | 272.169 | 0:15:08 |
| spec-author | 1 | ad7608b001de1a0ba | Spec author for #2359 | large | medium | 1 | 14 | 28 | 34.042 | 10.925 | 1.222.704 | 145.668 | 145.668 | 0 | 15.078 | 137.077 | 0:08:52 |
| spec-author | 2 | a0748c76fdfc93d0f | Full spec draft for #2359 | large | medium | 1 | 23 | 46 | 67.974 | 20.772 | 4.753.108 | 310.003 | 310.003 | 0 | 15.222 | 301.268 | 0:14:21 |
| skeptic | 1 | a2dac881998178a46 | Skeptic for #2359 | large | high | 1 | 15 | 30 | 43.420 | 21.085 | 2.172.481 | 247.398 | 247.398 | 0 | 14.617 | 238.808 | 0:08:49 |
| spec-author | 3 | a1a47b3c56e64d834 | Amend spec draft for #2359 | large | medium | 2 | 23 | 48 | 47.460 | 10.238 | 4.035.075 | 249.737 | 249.737 | 0 | 15.380 | 240.844 | 0:19:55 |
| test-implementer | 1 | a51eaacfa53510fee | Write tests for #2359 | large | medium | 1 | 29 | 58 | 92.322 | 13.596 | 7.665.626 | 376.116 | 376.116 | 0 | 15.182 | 367.423 | 0:19:07 |
| implementer | 1 | a424e032e21badc25 | Implement #2359 | large | medium | 1 | 16 | 32 | 38.199 | 9.312 | 2.586.157 | 242.871 | 242.871 | 0 | 15.211 | 234.146 | 0:14:57 |
| test-implementer | 2 | a81843039d553a686 | Correct cost tests for #2359 | large | medium | 2 | 10 | 20 | 14.116 | 2.956 | 584.328 | 193.515 | 193.515 | 0 | 15.242 | 90.636 | 0:13:06 |
| spec-author | 4 | a860ea94bd5577fd4 | Move change doc to 2027-01 | large | medium | 1 | 6 | 14 | 4.441 | 294 | 124.889 | 32.575 | 32.575 | 0 | 15.048 | 23.371 | 0:00:34 |
| cleaner | 1 | a7346ba387f4bef44 | Clean up #2359 | medium | low | 1 | 8 | 16 | 3.146 | 494 | 248.046 | 35.316 | 35.316 | 0 | 14.937 | 26.867 | 0:03:39 |
| spec-checker | 1 | a4ca9e46721811943 | Spec check for #2359 | medium | medium | 1 | 19 | 38 | 24.913 | 15.554 | 2.399.706 | 201.064 | 201.064 | 0 | 14.655 | 186.411 | 0:03:44 |
| spec-author | 5 | a237875d44e9c28e3 | Repair documents of #2359 | large | medium | 1 | 7 | 14 | 6.826 | 975 | 355.395 | 74.805 | 74.805 | 0 | 15.220 | 66.072 | 0:01:54 |
| spec-checker | 2 | a424090960407a570 | Re-check document repair | medium | medium | 1 | 6 | 12 | 6.021 | 2.475 | 181.674 | 54.831 | 54.831 | 0 | 14.712 | 46.147 | 0:00:37 |
| auditor | 1 | abae161ecc5aa8629 | Full audit of #2359 | large | high | 2 | 26 | 52 | 51.522 | 21.012 | 7.412.524 | 405.797 | 405.797 | 0 | 14.858 | 390.941 | 0:16:41 |
| implementer | 2 | a6332586932326fc7 | Repair audit finding 3 | large | medium | 1 | 5 | 10 | 3.567 | 700 | 133.428 | 37.302 | 37.302 | 0 | 15.065 | 28.081 | 0:02:20 |
| test-implementer | 3 | ac82967effc3ac198 | Repair audit findings 1, 4 | large | medium | 1 | 7 | 14 | 7.243 | 1.058 | 233.394 | 49.868 | 49.868 | 0 | 15.241 | 41.116 | 0:03:57 |
| cleaner | 2 | ad767dc7f4778a17b | Clean up repair round 2 | medium | low | 1 | 6 | 12 | 2.309 | 212 | 126.758 | 34.077 | 34.077 | 0 | 15.076 | 19.003 | 0:02:20 |
| spec-checker | 3 | a6e258b86c5ebe472 | Spec check of repair 2 | medium | medium | 1 | 6 | 12 | 4.586 | 1.688 | 192.638 | 68.870 | 68.870 | 0 | 14.644 | 54.228 | 0:00:46 |
| auditor | 2 | a6b408de08a2a02e3 | Audit repair round 2 | large | high | 2 | 7 | 14 | 8.410 | 1.842 | 355.153 | 78.365 | 78.365 | 0 | 14.739 | 69.009 | 0:01:10 |
| validator | 1 | aff97e902ed4715d0 | Full validation of #2359 | small | low | 1 | 12 | 24 | 7.849 | 417 | 221.058 | 50.463 | 50.463 | 0 | 15.114 | 14.840 | 0:14:13 |
| test-implementer | 4 | a140f1e36bcfb2ee4 | Bring tests within RH2010 | large | medium | 1 | 12 | 24 | 22.425 | 3.916 | 967.013 | 128.989 | 128.989 | 0 | 15.332 | 120.146 | 0:10:14 |
| validator | 2 | a36912647de632d46 | Validate the final tree | small | low | 2 | 9 | 18 | 4.776 | 859 | 153.654 | 51.208 | 51.208 | 0 | 15.212 | 12.094 | 0:03:12 |
| auditor | 3 | ac4e5ce915dd92087 | Audit repair round 3 | large | high | 1 | 6 | 12 | 9.167 | 1.668 | 258.725 | 85.787 | 85.787 | 0 | 14.766 | 77.046 | 0:01:56 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 278 | 557 | 523.077 | 128.717 | 49.018.970 | 2.935.540 | 2.658.796 | 276.744 |
| medium | 45 | 90 | 40.975 | 20.423 | 3.148.822 | 394.158 | 394.158 | 0 |
| small | 21 | 42 | 12.625 | 1.276 | 374.712 | 101.671 | 101.671 | 0 |
| **Total** | 344 | 689 | 576.677 | 150.416 | 52.542.504 | 3.431.369 | 3.154.625 | 276.744 |

## Time

Durations per spawn are in the table above. The two figures for the validators leave out waits between prompts; the second one's runs took about 11 minutes.

Builds and test runs from the timing log, as count and summed seconds. Runs at the same time are summed, so the wall-clock time is shorter.

| Role | Builds | Full runs | Focused runs |
|---|---|---|---|
| spec-author | - | architecture 3 (346), formatter 1 (194), analyzer 1 (526), CLI 1 (67) | analyzer 2 (32), architecture 1 (14) |
| test-implementer | 5 (236) | architecture 5 (400) | analyzer 43 (830), formatter 17 (78), self-hosting 3 (234), architecture 1 (86) |
| implementer | 6 (256) | architecture 2 (174) | analyzer 9 (349), formatter 6 (100), architecture 1 (57), core 1 (4) |
| cleaner | 2 (114) | architecture 1 (53) | analyzer 3 (91), formatter 3 (42), architecture 1 (61), self-hosting 1 (2) |
| spec-checker | - | architecture 1 (62) | analyzer 1 (17) |
| auditor | - | - | analyzer 1 (8), formatter 1 (4) |
| lead | 1 (56) | architecture 1 (124) | - |
| validator | 2 (116) | analyzer 2 (1208), tooling 2 (1070), formatter 2 (450), CLI 2 (185), architecture 2 (185), core 2 (45), playground 2 (41) | self-hosting 3 (246) |

The maintainer asked for shorter slow commands, without dropping a check. The validator therefore ran the seven projects of the default set in three groups at the same time: analyzer, tooling, and the other five in a row. The first run took 594 s of wall-clock time for 1,551 s of summed test time. The summed time is inflated by the shared machine, so it is not the time of a serial run. No test failed because of it.

## Decisions taken

Twenty. The maintainer sees in the pull request: the slower Fix All of RH6009 (row 18) and the space behind a documentation comment in a one-line interpolation (row 8). Three departures from the process: the validator's split run (19), and in the last repair, which changed test files only, no cleaner and no spec checker and the validator next to the auditor (17, 20).

## Suggestions

- Let the validator run every analyzer row of the self-hosting scan (`Name~AnalyzerReportsNoViolationsOnOwnSourceCode`) instead of the RH2008 and RH2111 rows alone. They share one analysis pass, so it costs about the same, and RH2010 has now failed two runs late.
- Let `test.sh` run the projects of the default set at the same time on request, so the split needs no script in a prompt.
- Before the batch ahead of the tests, compare the change doc's `Visible output changes` with the asked questions, texts and rule pages included.
