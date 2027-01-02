# async-arrow-join

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2098 |
| Pull request | #2376 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Join a wrap at the `=>` of an async alias/custom-task-type method kept by FMT-STRUCT-025 | 1A, join | Yes |
| 2 | output question | Apply the join to every member arrow the formatter keeps, whatever kept it | 2A, every kept arrow | Yes |
| 3 | output question | `=>` behind a head that spans lines joins the head's last token | 3A, but the `where` row superseded by 4/6 | Partly |
| 4 | output question | RH5110 fix result for an expression body behind the last clause | Own rule: no `=>` on the `where` line, it goes below | No (B recommended) |
| 5 | 10 | Declare async unknown-task-type bodies or conditional groups crossing a body unsupported | 5A, declare neither | Yes |
| 6 | output question | Confirm the rule of 4 per head kind (`where`, `: this`, `: base`, wrapped parameter list, one-line head) | `where`/`this`/`base` new line, wrapped parameter list joined | Mixed (row-wise) |
| 7 | output question | RH5110: later line of a multi-line expression keeps its offset to the first token or to the `=>` | 7A, first token | Yes |

## Cost

- Stops: four question batches (shape question 1–2; batch 3–5; ask-back 6, plus a one-line clarification turn; pre-auditor 7).
- The issue's comment recorded "answer A" from a question round but carried the agent footer, so by policy it was asked again; the maintainer confirmed 1A. A recorded round answer that counts would have saved one stop.
- Question 3 showed a `where` row whose join the maintainer rejected in question 4; the answer to 4 stated a rule, which question 6 confirmed per head kind. Showing each head kind as its own row in question 3 would have caught the `where` case in one batch.
- Spec author spawned six times: shape question, full draft, amendment after batch 2/6 (fresh: previous context above the cold threshold), recording 7A, and once per repair round.
- Two repair rounds. Round 1: the RH5110 fix's tab check (SHARED-FIX-013) no longer covered the `=>` line once the kept part started behind the arrow (audit #1, high) plus two text findings. Round 2: the round-1 guard, refusing by cause, also withheld the fix for header and body parts the change doc did not list (#4), and a dead loop (#5). No validator failure caused a repair round.
- Most expensive: the first auditor, the test implementer, and the skeptic (each above 170k context growth).

## Usage

Session `979668b6-ee72-59dd-874f-e2fe0884fe21`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 22 | 84 | 165 | 49.211 | 8.026 | 13.154.954 | 362.533 | 0 | 362.533 | 66.419 | 168.985 | 0:53:48 |
| spec-author | 1 | aa9c2975fd7eef892 | Spec author for #2098 | large | medium | 1 | 21 | 42 | 13.897 | 5.734 | 1.206.450 | 83.444 | 83.444 | 0 | 15.405 | 73.884 | 0:02:19 |
| spec-author | 2 | aaf9b5ce32b12f0eb | Spec author full draft #2098 | large | medium | 1 | 56 | 112 | 45.198 | 19.702 | 5.770.700 | 150.120 | 150.120 | 0 | 15.450 | 141.575 | 0:09:11 |
| skeptic | 1 | a554ff7af552d6d94 | Skeptic for #2098 | large | high | 1 | 57 | 114 | 51.249 | 27.984 | 6.835.602 | 189.104 | 189.104 | 0 | 14.935 | 174.171 | 0:09:04 |
| spec-author | 3 | a98fcdbcedd57abc1 | Spec author amendment #2098 | large | medium | 1 | 40 | 80 | 35.931 | 13.078 | 3.014.877 | 118.332 | 118.332 | 0 | 15.910 | 102.424 | 0:07:02 |
| test-implementer | 1 | a95d08da0564d9678 | Test implementer for #2098 | large | medium | 1 | 60 | 120 | 51.579 | 18.954 | 8.791.520 | 230.696 | 230.696 | 0 | 15.689 | 220.852 | 0:09:35 |
| implementer | 1 | a21ccaa684a1e5b93 | Implementer for #2098 | large | medium | 1 | 57 | 114 | 33.435 | 8.873 | 5.390.343 | 137.225 | 137.225 | 0 | 15.646 | 127.424 | 0:11:31 |
| cleaner | 1 | a01b6212fa27c8754 | Cleaner for #2098 | medium | low | 1 | 5 | 10 | 1.348 | 21 | 90.099 | 25.521 | 25.521 | 0 | 15.603 | 9.920 | 0:00:58 |
| spec-checker | 1 | a983bba16a4e927b6 | Spec checker for #2098 | medium | medium | 1 | 10 | 20 | 4.297 | 508 | 329.956 | 47.518 | 47.518 | 0 | 15.226 | 32.294 | 0:01:57 |
| spec-author | 4 | a318df53939463794 | Record answer 7A in change doc | large | medium | 1 | 9 | 18 | 3.772 | 452 | 258.390 | 41.577 | 41.577 | 0 | 15.888 | 25.691 | 0:00:42 |
| auditor | 1 | aa1a4985b876ef2c8 | Auditor for #2098 | large | high | 1 | 60 | 120 | 61.937 | 40.195 | 9.022.809 | 241.315 | 241.315 | 0 | 15.401 | 225.916 | 0:10:46 |
| spec-author | 5 | a9e5d875438f70c86 | Repair round 1 spec author | large | medium | 1 | 25 | 50 | 23.570 | 10.985 | 1.630.675 | 94.583 | 94.583 | 0 | 15.972 | 78.613 | 0:06:21 |
| test-implementer | 2 | a9bd7bdfafecd344e | Repair round 1 tests | large | medium | 1 | 28 | 56 | 21.157 | 6.507 | 1.540.028 | 78.462 | 78.462 | 0 | 15.822 | 68.485 | 0:05:23 |
| implementer | 2 | a66106f1890682add | Repair round 1 implementer | large | medium | 1 | 16 | 32 | 9.119 | 2.305 | 541.254 | 46.521 | 46.521 | 0 | 15.813 | 36.553 | 0:03:55 |
| cleaner | 2 | ace276415ab7bc4eb | Repair round 1 cleaner | medium | low | 1 | 5 | 10 | 1.718 | 0 | 82.331 | 23.832 | 23.832 | 0 | 15.833 | 8.001 | 0:01:09 |
| spec-checker | 2 | a6b97350e6f39d2b3 | Repair round 1 spec checker | medium | medium | 1 | 6 | 12 | 2.759 | 190 | 127.330 | 34.682 | 34.682 | 0 | 15.365 | 19.319 | 0:01:59 |
| auditor | 2 | a817829180d19f9d6 | Audit repair round 1 | large | high | 1 | 29 | 58 | 34.842 | 22.868 | 2.543.156 | 148.922 | 148.922 | 0 | 15.420 | 133.504 | 0:06:35 |
| spec-author | 6 | a465351f5f5d6959a | Repair round 2 spec author | large | medium | 1 | 19 | 38 | 10.800 | 2.553 | 856.061 | 62.201 | 62.201 | 0 | 15.996 | 46.207 | 0:04:29 |
| test-implementer | 3 | ac38764c2a474b969 | Repair round 2 tests | large | medium | 1 | 15 | 30 | 11.022 | 1.791 | 585.578 | 56.562 | 56.562 | 0 | 15.829 | 46.578 | 0:05:39 |
| implementer | 3 | a108123097578154d | Repair round 2 implementer | large | medium | 1 | 11 | 22 | 5.396 | 811 | 369.641 | 44.923 | 44.923 | 0 | 15.850 | 34.918 | 0:03:32 |
| cleaner | 3 | a485c801ecfb0c8e7 | Repair round 2 cleaner | medium | low | 1 | 4 | 8 | 1.021 | 0 | 55.381 | 20.431 | 20.431 | 0 | 15.722 | 4.711 | 0:01:17 |
| spec-checker | 3 | ae694a040ed691848 | Repair round 2 spec checker | medium | medium | 1 | 8 | 16 | 2.671 | 32 | 182.462 | 36.005 | 36.005 | 0 | 15.353 | 20.654 | 0:02:08 |
| auditor | 3 | a4f13d89f740dcee7 | Audit repair round 2 | large | high | 1 | 16 | 32 | 12.013 | 4.740 | 700.728 | 70.369 | 70.369 | 0 | 15.420 | 54.951 | 0:02:04 |
| validator | 1 | ae6f90e080ffc68df | Validator for #2098 | small | low | 1 | 14 | 28 | 5.463 | 599 | 319.973 | 60.611 | 60.611 | 0 | 15.269 | 18.731 | 0:14:50 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 603 | 1.203 | 474.128 | 195.558 | 62.212.766 | 2.156.889 | 1.794.356 | 362.533 |
| medium | 38 | 76 | 13.814 | 751 | 867.559 | 187.989 | 187.989 | 0 |
| small | 14 | 28 | 5.463 | 599 | 319.973 | 60.611 | 60.611 | 0 |
| **Total** | 655 | 1.307 | 493.405 | 196.908 | 63.400.298 | 2.405.489 | 2.042.956 | 362.533 |

## Time

Spawn durations are the `Duration` column above: lead 0:53:48 (own turns); spec author 0:02:19 + 0:09:11 + 0:07:02 + 0:00:42 + 0:06:21 + 0:04:29; skeptic 0:09:04; test implementer 0:09:35 + 0:05:23 + 0:05:39; implementer 0:11:31 + 0:03:55 + 0:03:32; cleaner 0:00:58 + 0:01:09 + 0:01:17; spec checker 0:01:57 + 0:01:59 + 0:02:08; auditor 0:10:46 + 0:06:35 + 0:02:04; validator 0:14:50.

From the timing log (56 lines):

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| lead | 1 (116) | – | – | – |
| spec author | – | Architecture 5 | – | 405 |
| test implementer | – | Architecture 3 | Analyzer 11, Formatter 3 | 493 |
| implementer | 3 (50) | Architecture 3, Cli 1 | Analyzer 5, Formatter 4 | 663 |
| cleaner | 3 (129) | – | Analyzer 1, Formatter 1 | 22 |
| spec checker | – | Architecture 3 | – | 292 |
| validator | 1 (46) | Analyzer, Architecture, Cli, Core, Formatter, Playground, Tooling 1 each | SelfHosting 1 | 812 |

The auditor's runs are not in the log.

## Decisions taken

16 decisions. Worth the maintainer's eye: decision 5 (a blank line between a `where` and a `=>` that starts a line is removed, as the answered pattern of 1A and 6), decision 6 (the RH5110 fix falls back to a block body for more multi-line expression bodies under FMT-PIPE-035), decision 8 (RH5110 on `where U : class =>⏎1+2;` gives an expression body below the clause, where `main` gives a block body), and decisions 11, 14 and 15 (the RH5110 fix is withheld for a tab on the line of the first token of a kept part that spans lines, wider than the auditor's cells: by cause).

## Suggestions

- An output question whose options draw a boundary over several syntactic kinds (here the token in front of a `=>`) could show one row per kind from the start, as *Both sides of a boundary* asks; question 3's table had the rows, but the `where` row's join was not singled out as its own choice.
- A role that moves the start of a kept part (here behind the `=>`) could be pointed at the checks keyed to that start (SHARED-FIX-013's tab check); both repair rounds came from that one move.
