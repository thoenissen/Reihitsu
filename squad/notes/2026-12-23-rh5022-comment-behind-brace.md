# rh5022-comment-behind-brace

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1080 |
| Pull request | #2442 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5022 reports the blank line below a brace with a comment behind it? | Report all of the shown lines, also the one in front of `#region` and the one below an own-line comment; the comment should not stand there | no (wider than A) |
| 2 | output question | Confirmation: the line in front of a region directive (RH5022, RH5031, formatter) | A (reported and removed) | yes |
| 3 | output question | Confirmation: the line below a comment on a line of its own | C (stays) | yes |
| 4 | output question | A new rule for the comment behind the brace? | B (own issue); moot, because RH5104 already reports it | yes |

## Cost

Two stops with output questions, no escalation, one repair round. The first answer widened the run from one analyzer to RH5022, RH5031, the formatter, and several code fixes, which cost a second spec draft and a second skeptic. The first audit found a fix result that does not compile, a quadratic analyzer cost, and a missing brace read as a brace; inside the repair round the spec author ran three times, because the refused class was first too wide (decision 15) and then disagreed with FMT-BLANK-018 (decision 20). The spec author was therefore spawned six times, the test implementer three times, the cleaner four times, the skeptic, the implementer, and the auditor twice, and the spec checker three times. The expensive spawns were the first test implementer, both audits, and the second skeptic. The validator found no failure.

The lead told the maintainer that no rule reports a comment behind a brace, from a search of the rule-page titles that missed RH5104; the second skeptic found it, and the lead corrected it to the maintainer.

The session's network refused the .NET installer's host; the SDK came from Microsoft's container image instead.

## Usage

## Usage

Session `4a96de73-2e4b-5f05-83cf-46d2546aa0f2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 65 | 123 | 48.137 | 7.311 | 13.807.594 | 402.052 | 0 | 402.052 | 70.824 | 219.021 | 0:16:09 |
| spec-author | 1 | accd4852ff4226d41 | Spec author for #1080 | large | medium | 1 | 10 | 20 | 18.066 | 5.151 | 699.799 | 117.310 | 117.310 | 0 | 15.729 | 108.485 | 0:11:26 |
| skeptic | 1 | a3eb82c5ae3805e95 | Skeptic for #1080 | large | high | 1 | 11 | 22 | 28.396 | 12.405 | 1.214.046 | 180.139 | 180.139 | 0 | 15.273 | 170.249 | 0:08:44 |
| spec-author | 2 | ac517ec3e4570ad26 | Spec author rework on answers | large | medium | 1 | 16 | 32 | 34.018 | 10.746 | 2.077.596 | 208.350 | 208.350 | 0 | 16.081 | 199.173 | 0:07:57 |
| skeptic | 2 | a7af61e5a5d60a915 | Skeptic on the reworked draft | large | high | 1 | 19 | 38 | 40.023 | 16.616 | 2.869.239 | 454.242 | 454.242 | 0 | 15.576 | 233.106 | 0:21:32 |
| spec-author | 3 | a4ef01f2b9add59c0 | Spec amendment after skeptic 2 | large | medium | 1 | 11 | 22 | 16.225 | 4.410 | 820.193 | 107.834 | 107.834 | 0 | 16.057 | 97.621 | 0:04:31 |
| test-implementer | 1 | aeb2ebaa0631109c1 | Tests for #1080 | large | medium | 1 | 17 | 34 | 48.288 | 7.875 | 2.605.764 | 251.499 | 251.499 | 0 | 15.942 | 241.401 | 0:08:41 |
| implementer | 1 | a64db2fccce8b4d04 | Implement #1080 | large | medium | 1 | 11 | 22 | 23.997 | 8.129 | 1.382.867 | 201.158 | 201.158 | 0 | 15.937 | 191.065 | 0:05:55 |
| cleaner | 1 | a59d44d776428bb7d | Cleaner for #1080 | medium | low | 1 | 7 | 14 | 2.459 | 251 | 187.222 | 29.809 | 29.809 | 0 | 15.800 | 20.914 | 0:02:21 |
| spec-checker | 1 | a11ff8502dcd1f5eb | Spec checker for #1080 | medium | medium | 1 | 9 | 18 | 11.746 | 7.966 | 615.595 | 137.135 | 137.135 | 0 | 15.397 | 121.740 | 0:02:46 |
| auditor | 1 | a867482e28cebf879 | Full audit of #1080 | large | high | 1 | 17 | 34 | 39.746 | 16.267 | 2.962.606 | 257.638 | 257.638 | 0 | 15.467 | 248.613 | 0:12:41 |
| spec-author | 4 | a808f1a86052e93d7 | Repair 1: spec refusal class | large | medium | 1 | 11 | 22 | 26.725 | 10.945 | 1.128.939 | 175.665 | 175.665 | 0 | 16.053 | 159.614 | 0:06:26 |
| spec-author | 5 | a83e7d3bb51e7b3df | Narrow SHARED-BLANK-011 | large | medium | 1 | 7 | 14 | 8.199 | 2.603 | 315.922 | 70.922 | 70.922 | 0 | 15.873 | 61.953 | 0:03:09 |
| test-implementer | 2 | a674a2c93056a1319 | Repair 1: tests | large | medium | 1 | 15 | 30 | 36.691 | 8.087 | 1.827.401 | 201.216 | 201.216 | 0 | 16.038 | 191.022 | 0:07:39 |
| implementer | 2 | ad72ded1b5ff3f75c | Repair 1: implement | large | medium | 1 | 11 | 22 | 21.692 | 7.112 | 941.359 | 142.108 | 142.108 | 0 | 15.946 | 132.006 | 0:05:37 |
| cleaner | 2 | a30b98d4da3cc9ffe | Repair 1: cleaner | medium | low | 1 | 7 | 14 | 2.700 | 403 | 186.654 | 37.521 | 37.521 | 0 | 15.807 | 21.716 | 0:02:41 |
| spec-checker | 2 | a7f7933aab6030d36 | Repair 1: spec checker | medium | medium | 1 | 8 | 16 | 13.090 | 8.037 | 431.776 | 94.894 | 94.894 | 0 | 15.391 | 79.505 | 0:02:59 |
| spec-author | 6 | a478512ec1e011e4c | State FMT-BLANK-018 exception | large | medium | 1 | 7 | 14 | 9.719 | 2.178 | 379.748 | 87.393 | 87.393 | 0 | 15.938 | 78.359 | 0:04:00 |
| test-implementer | 3 | ab2ff5f17fa36c2d9 | Pin glued-comment example | large | medium | 1 | 8 | 16 | 5.328 | 341 | 412.811 | 72.726 | 72.726 | 0 | 15.912 | 63.720 | 0:02:25 |
| cleaner | 3 | acf062f9484ccf0fd | Repair 1: final cleaner | medium | low | 1 | 4 | 8 | 1.630 | 85 | 69.147 | 27.903 | 27.903 | 0 | 15.816 | 12.089 | 0:01:54 |
| spec-checker | 3 | ad7c09a0318b92ffa | Repair 1: spec re-check | medium | medium | 1 | 9 | 18 | 6.650 | 3.083 | 330.174 | 61.833 | 61.833 | 0 | 15.396 | 46.439 | 0:02:27 |
| auditor | 2 | a14f43ad4f507faf9 | Audit of repair round 1 | large | high | 1 | 18 | 36 | 32.101 | 15.139 | 2.439.677 | 374.724 | 374.724 | 0 | 15.539 | 191.320 | 0:23:59 |
| cleaner | 4 | a2549ea86945b02e3 | Audit text cleanup | medium | low | 1 | 5 | 10 | 3.192 | 227 | 123.014 | 42.507 | 42.507 | 0 | 15.884 | 26.625 | 0:01:57 |
| issue-manager | 1 | a8f28f40757a9c601 | File follow-up F5 | medium | medium | 2 | 11 | 22 | 5.343 | 896 | 398.534 | 52.585 | 52.585 | 0 | 15.330 | 37.257 | 0:02:03 |
| validator | 1 | a78cd2fb87fff359c | Validate the final tree | small | low | 3 | 15 | 30 | 5.577 | 1.224 | 484.663 | 90.955 | 90.955 | 0 | 15.417 | 33.056 | 0:13:48 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 254 | 501 | 437.351 | 135.315 | 35.885.561 | 3.304.976 | 2.902.924 | 402.052 |
| medium | 60 | 120 | 46.810 | 20.948 | 2.342.116 | 484.187 | 484.187 | 0 |
| small | 15 | 30 | 5.577 | 1.224 | 484.663 | 90.955 | 90.955 | 0 |
| **Total** | 329 | 651 | 489.738 | 157.487 | 38.712.340 | 3.880.118 | 3.478.066 | 402.052 |

## Time

Spawn durations are in the `Duration` column above. The timing log holds these builds and test runs, in seconds:

| Role | Builds | Seconds |
|---|---|---|
| spec-author | 1 | 44 |
| implementer | 3 | 78 |
| cleaner | 4 | 189 |
| validator | 1 | 44 |

| Role | Test project | Full runs | Focused runs | Seconds |
|---|---|---|---|---|
| spec-author | ArchitectureTests | 6 | 0 | 574 |
| test-implementer | ArchitectureTests | 5 | 0 | 293 |
| test-implementer | Analyzer.Test | 0 | 6 | 231 |
| test-implementer | Formatter.Test | 0 | 4 | 114 |
| implementer | Formatter.Test | 0 | 5 | 107 |
| implementer | Analyzer.Test | 0 | 5 | 179 |
| implementer | Core.Test | 0 | 2 | 5 |
| implementer | ArchitectureTests | 2 | 0 | 161 |
| cleaner | Analyzer.Test | 0 | 4 | 55 |
| cleaner | Formatter.Test | 0 | 4 | 34 |
| cleaner | Core.Test | 0 | 2 | 5 |
| cleaner | ArchitectureTests | 3 | 0 | 137 |
| spec-checker | ArchitectureTests | 3 | 0 | 268 |
| spec-checker | Formatter.Test | 0 | 1 | 3 |
| spec-checker | Analyzer.Test | 0 | 1 | 6 |
| validator | SelfHosting.Test | 0 | 1 | 99 |
| validator | Analyzer.Test | 1 | 0 | 378 |
| validator | Formatter.Test | 1 | 0 | 57 |
| validator | Core.Test | 1 | 0 | 8 |
| validator | Cli.Test | 1 | 0 | 61 |
| validator | ArchitectureTests | 1 | 0 | 51 |
| validator | Tooling.Test | 1 | 0 | 237 |
| validator | Playground.Test | 1 | 0 | 6 |

## Decisions taken

21, all internal. The maintainer sees those that show in an output in the pull request: the documentation comment behind a brace in front of a region directive, the formatter's removal below `{ /** a */ // b`, and the refused class of SHARED-BLANK-011.

## Suggestions

- Before a question that offers a new rule, run the shape through every shipped analyzer, not only a search of the rule titles: question 4 was asked on a wrong fact.
- The skeptic's matrix held no row with an ordinary comment in front of a `///` comment and a directive below, the class the audit found. A line in `squad/failure-classes.md` that a directive needs a real line break above it would let the skeptic and the test implementer cover it.
