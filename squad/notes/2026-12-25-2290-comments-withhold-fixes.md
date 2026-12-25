# 2290-comments-withhold-fixes

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #2290 |
| Pull request | #2487 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | output question | Does a comment withhold every fix of the file or only those that change its line | A, only those that change its line | Yes |
| 1.2 | output question | Do renames and fixes within the line count | A, every kind of fix | Yes |
| 1.3 | output question | A line that is only moved or indented | A, not changed | Yes |
| 1.4 | output question | Which comments count | A, exactly those RH5104 reports, also without a fix | Yes |
| 1.5 | output question | RH5104 turned off | A, the comment still counts | Yes |
| 1.6 | output question | Which fixes are excepted | A, RH3201, RH5104, RH5601, RH6025, RH8401 | Yes |
| 1.7 | output question | Comments in other files a rename changes | A, only the diagnostic's own file | Yes |
| 2.8 | output question | Where the RH5104 fix puts a comment behind the last line of wrapped code | C, above that whole code | Yes |
| 2.9 | output question | Members with attributes or documentation | A, above both | Yes |
| 2.10 | output question | Fixes that change only the line break behind the comment | A, stay offered | Yes |
| 2.11 | output question | Commonly written code loses its fix | A, confirmed | Yes |
| 2.12 | output question | Documentation text and examples | A | Yes |
| 2.13 | escalation 10 | Declare a comment on a code line unsupported | B, no | Yes |
| 3.14 | output question | Behind an accessor or list element over several lines | A, above it | Yes |
| 3.15 | output question | Behind the first line of an attributed or documented member | A, above both | Yes |
| 3.16 | output question | Behind an embedded statement without braces | A, above the inner statement | Yes |
| 3.17 | output question | Behind code that ends with a multi-line string | A, above the statement or member | Yes |
| 3.18 | output question | Where the RH5104 fix is withheld | A, the four causes | Yes |

## Cost

- Stops: three messages with output questions. The third held cases of the second's answers that the spec author found only while writing them down.
- Repair rounds: three, and two passes that only added tests between them (an architecture finding of a repeated class). Round 1 came from the full audit: the RH5104 fix put a comment above another member, a fix was missing, joint Fix Alls had become quadratic, and comment guards had lost their tests. Round 2 came from a validator failure: `Reihitsu.Analyzer.Test`, `CommentOnChangedLineCheckCostTests.ApplyingAJointFixAllGrowsLinearlyBesideACommentOnALineItDoesNotChange`, ratio 16.7 against a bound of 16. It had passed in the test implementer's copy and in the implementer's run; single runs cannot show a test that stands at its bound.
- Round 3 came from the published pull request's CI: `sonarcloud`, quality gate `new_reliability_rating`, one finding S2583 in `ReihitsuCodeFixProviderBase.GetDiagnosticsWithoutCommentLineChangeAsync`, a false positive on a list filled through a callback. The pinned `SonarAnalyzer.CSharp` 10.38 no longer holds the rule, so no local build showed it. It cost four more spawns and a second full CI run.
- Two merges of `main` during the run. The second (#2486) conflicted in 15 files and needed the spec author, the implementer, and the test implementer once more.
- The class "a comment guard no test isolates any more" took three passes: 11 guards, then 6 and the statement-braces base class, then RH5402 and RH5203. Each enumeration read the code and missed a member.
- Roles spawned more than once: every role but the skeptic, for answers, repairs, and the merges. The validator ran four times; the first was stopped after its build because a test was still missing.
- Most expensive: the spec author's draft (1:22:54), the first test implementer (1:10:08), the cost test repair (about an hour), and a spec author who searched all change docs for replaced decisions (about 38 minutes).

## Usage

Session `19987ae8-5541-50f6-9ffa-a49e89c4a4ca`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 50 | 138 | 267 | 120.643 | 12.807 | 28.836.525 | 718.971 | 0 | 718.971 | 70.756 | 78.831 | 0:45:42 |
| spec-author | 1 | ac7b492d95f4ce3e5 | Spec author for #2290 | large | medium | 1 | 15 | 30 | 30.063 | 10.077 | 1.797.460 | 181.224 | 181.224 | 0 | 15.653 | 172.475 | 0:14:03 |
| spec-author | 2 | a987f812469d27702 | Spec author full draft #2290 | large | medium | 1 | 66 | 132 | 113.932 | 47.386 | 10.725.943 | 1.521.731 | 1.521.731 | 0 | 15.721 | 250.492 | 1:22:54 |
| skeptic | 1 | ae2d8871b003fd25e | Skeptic for #2290 | large | high | 1 | 17 | 34 | 44.392 | 22.823 | 2.371.498 | 459.739 | 459.739 | 0 | 15.191 | 235.332 | 0:20:26 |
| spec-author | 3 | ad5955e20d8adca6b | Spec author amendment #2290 | large | medium | 1 | 22 | 44 | 66.429 | 30.478 | 3.640.732 | 237.421 | 237.421 | 0 | 16.037 | 227.228 | 0:20:40 |
| spec-author | 4 | a5121454f9599a453 | Spec author final answers #2290 | large | medium | 1 | 13 | 26 | 55.702 | 27.993 | 1.570.789 | 185.435 | 185.435 | 0 | 16.193 | 175.086 | 0:14:15 |
| test-implementer | 1 | aea9732d2f6078694 | Test implementer for #2290 | large | medium | 1 | 111 | 222 | 198.244 | 36.903 | 22.905.883 | 1.528.842 | 1.528.842 | 0 | 16.181 | 336.529 | 1:10:08 |
| spec-author | 5 | a069eb2e1189e360b | Spec example corrections #2290 | large | medium | 2 | 13 | 26 | 15.992 | 3.820 | 726.215 | 94.931 | 94.931 | 0 | 15.821 | 86.014 | 0:06:46 |
| test-implementer | 2 | acfd6ed11c247cda2 | Casing Fix All test #2290 | large | medium | 1 | 10 | 20 | 12.110 | 1.585 | 494.241 | 70.572 | 70.572 | 0 | 15.726 | 61.752 | 0:06:42 |
| implementer | 1 | ad4c094e2b190ba2e | Implementer for #2290 | large | medium | 2 | 23 | 46 | 68.734 | 29.911 | 3.686.877 | 545.786 | 545.786 | 0 | 15.813 | 271.541 | 0:23:57 |
| cleaner | 1 | a063d9e7757ce157b | Cleaner for #2290 | medium | low | 2 | 10 | 20 | 3.491 | 615 | 235.781 | 75.507 | 75.507 | 0 | 15.665 | 22.927 | 0:01:32 |
| spec-author | 6 | a6367068f75e2f0ac | Spec wording after implementation #2290 | large | medium | 1 | 10 | 20 | 9.461 | 2.641 | 436.674 | 62.083 | 62.083 | 0 | 15.785 | 52.142 | 0:05:29 |
| spec-checker | 1 | a8d50d4d2555f32e8 | Spec checker for #2290 | medium | medium | 1 | 17 | 34 | 20.843 | 9.007 | 1.613.734 | 153.948 | 153.948 | 0 | 15.286 | 138.664 | 0:05:11 |
| spec-author | 7 | a0b6baf6c8a8cae47 | Spec findings and merge #2290 | large | medium | 1 | 27 | 54 | 29.181 | 8.304 | 3.092.024 | 191.852 | 191.852 | 0 | 16.075 | 182.681 | 0:18:21 |
| test-implementer | 3 | a67b5bc7c872a9a82 | Resolve test merge #2290 | large | medium | 1 | 13 | 26 | 19.140 | 3.522 | 942.586 | 232.952 | 232.952 | 0 | 16.141 | 109.949 | 0:11:36 |
| spec-checker | 2 | a153ddbbc311d0eb4 | Spec re-check after merge #2290 | medium | medium | 2 | 12 | 24 | 12.464 | 5.790 | 817.819 | 103.194 | 103.194 | 0 | 15.364 | 94.275 | 0:01:36 |
| cleaner | 2 | aadb7904203913332 | Cleaner after merge #2290 | medium | low | 1 | 5 | 10 | 2.408 | 340 | 101.721 | 21.099 | 21.099 | 0 | 15.688 | 12.316 | 0:01:33 |
| test-implementer | 4 | a1dffd771b89eaee7 | RH5602 example test #2290 | large | medium | 1 | 7 | 14 | 5.187 | 371 | 199.067 | 39.203 | 39.203 | 0 | 15.744 | 29.303 | 0:03:38 |
| spec-author | 8 | a91e5838e2a1d5a25 | Change doc replaced decisions #2290 | large | medium | 2 | 33 | 66 | 30.577 | 9.272 | 4.122.345 | 321.121 | 321.121 | 0 | 15.732 | 178.419 | 0:37:08 |
| auditor | 1 | abb7ad8377626866b | Full audit of #2290 | large | high | 1 | 36 | 72 | 60.524 | 26.588 | 8.378.292 | 324.586 | 324.586 | 0 | 15.411 | 315.617 | 0:20:09 |
| spec-author | 9 | a0827e0f400873a84 | Spec repair RH5104-007 #2290 | large | medium | 1 | 8 | 16 | 16.270 | 7.861 | 438.239 | 99.073 | 99.073 | 0 | 15.847 | 83.228 | 0:05:25 |
| test-implementer | 5 | a3cef4a8d4ddaa81b | Repair tests round 1 #2290 | large | medium | 2 | 23 | 48 | 45.187 | 11.506 | 3.752.520 | 261.680 | 261.680 | 0 | 16.022 | 245.660 | 0:14:28 |
| implementer | 2 | a9dffddd658828bc6 | Repair round 1 code #2290 | large | medium | 1 | 12 | 24 | 20.513 | 6.664 | 836.115 | 243.365 | 243.365 | 0 | 15.887 | 110.780 | 0:12:43 |
| spec-checker | 3 | a94af00381773acde | Spec check of repair 1 #2290 | medium | medium | 2 | 9 | 18 | 13.550 | 8.192 | 539.715 | 107.695 | 107.695 | 0 | 15.356 | 92.341 | 0:04:42 |
| test-implementer | 6 | a928a6fb7568ea962 | One no-fix test #2290 | large | medium | 1 | 8 | 16 | 6.044 | 933 | 351.509 | 69.021 | 69.021 | 0 | 15.665 | 59.200 | 0:05:12 |
| spec-author | 10 | a5b02e9b231157df8 | Specs of second merge #2290 | large | medium | 2 | 32 | 66 | 39.449 | 11.684 | 7.192.179 | 979.735 | 979.735 | 0 | 16.083 | 336.820 | 0:24:25 |
| implementer | 3 | a600eb9b9f059709f | Provider of second merge #2290 | large | medium | 1 | 9 | 18 | 13.629 | 4.705 | 741.033 | 142.201 | 142.201 | 0 | 15.942 | 132.103 | 0:02:53 |
| test-implementer | 7 | ad999ace12475e02d | Tests of second merge #2290 | large | medium | 1 | 16 | 32 | 24.830 | 4.736 | 1.468.376 | 288.953 | 288.953 | 0 | 15.923 | 137.758 | 0:15:18 |
| spec-checker | 4 | a75b6c3eed0c5b70c | Spec check of second merge #2290 | medium | medium | 2 | 17 | 34 | 17.258 | 8.899 | 1.488.256 | 138.776 | 138.776 | 0 | 15.372 | 123.406 | 0:03:49 |
| cleaner | 3 | afa102e6832141c98 | Cleaner after repair #2290 | medium | low | 1 | 5 | 10 | 1.719 | 111 | 107.241 | 33.398 | 33.398 | 0 | 15.682 | 17.718 | 0:01:37 |
| spec-author | 11 | a19ef500f1df4901b | One change-doc entry #2290 | large | medium | 1 | 5 | 10 | 2.541 | 83 | 99.499 | 29.880 | 29.880 | 0 | 15.644 | 14.238 | 0:02:16 |
| auditor | 2 | a5461a17a04c53a1b | Audit of repair and merge #2290 | large | high | 1 | 36 | 72 | 51.002 | 22.688 | 8.060.922 | 364.811 | 364.811 | 0 | 15.498 | 349.315 | 0:20:07 |
| test-implementer | 8 | a5e6f7354b561f6eb | Guard tests after audit 2 #2290 | large | medium | 1 | 12 | 24 | 21.903 | 5.341 | 1.215.194 | 170.354 | 170.354 | 0 | 15.888 | 154.468 | 0:08:15 |
| validator | 1 | aafaa317bb72fb553 | Validator for #2290 | small | low | 1 | 5 | 10 | 1.307 | 264 | 103.431 | 32.453 | 32.453 | 0 | 15.229 | 17.226 | 0:00:07 |
| auditor | 3 | a9188e1dc19f5dca7 | Audit of the guard tests #2290 | large | high | 1 | 15 | 30 | 24.811 | 11.723 | 1.946.348 | 231.070 | 231.070 | 0 | 15.324 | 215.748 | 0:03:30 |
| test-implementer | 9 | adbc9beb68b2daee2 | RH5402 guard test #2290 | large | medium | 1 | 15 | 30 | 17.320 | 4.237 | 1.244.532 | 282.460 | 282.460 | 0 | 15.811 | 134.827 | 0:17:36 |
| validator | 2 | a35ed87c87ceacd69 | Validator on final tree #2290 | small | low | 2 | 16 | 32 | 7.307 | 1.077 | 474.555 | 118.473 | 118.473 | 0 | 15.286 | 29.686 | 0:19:53 |
| auditor | 4 | a64e7c6c9ca68bd49 | Audit of three tests #2290 | large | high | 1 | 7 | 14 | 7.561 | 1.925 | 340.305 | 96.989 | 96.989 | 0 | 15.279 | 81.712 | 0:01:00 |
| test-implementer | 10 | ab7719a7223e86556 | Cost test at its bound #2290 | large | medium | 1 | 23 | 46 | 33.440 | 9.529 | 1.594.608 | 446.072 | 446.072 | 0 | 16.089 | 109.715 | 0:59:31 |
| auditor | 5 | a9b603cd4ebb9a5d0 | Audit of the cost tests #2290 | large | high | 1 | 5 | 10 | 11.220 | 5.542 | 197.941 | 98.217 | 98.217 | 0 | 15.326 | 82.893 | 0:01:34 |
| cleaner | 4 | ae2d3191759d2bc55 | Two test comments #2290 | medium | low | 1 | 5 | 10 | 3.435 | 760 | 108.904 | 33.412 | 33.412 | 0 | 15.674 | 17.740 | 0:00:30 |
| validator | 3 | aac11b2c4e63b204b | Final validation #2290 | small | low | 1 | 18 | 36 | 5.963 | 764 | 618.205 | 132.583 | 132.583 | 0 | 15.269 | 35.365 | 0:25:33 |
| implementer | 4 | a0822c1659051e16b | SonarCloud finding #2290 | large | medium | 1 | 10 | 20 | 9.968 | 1.749 | 423.625 | 71.370 | 71.370 | 0 | 15.707 | 55.665 | 0:07:08 |
| cleaner | 5 | a7b78b6f7e73b669a | Cleaner after CI repair #2290 | medium | low | 1 | 5 | 10 | 1.590 | 65 | 84.757 | 25.231 | 25.231 | 0 | 15.472 | 9.761 | 0:02:13 |
| validator | 4 | a7c3eaef6bc3ec4b9 | Validation after CI repair #2290 | small | low | 2 | 15 | 30 | 5.641 | 939 | 300.928 | 81.794 | 81.794 | 0 | 15.120 | 17.542 | 0:10:13 |
| auditor | 6 | ac65fe70a8447efcc | Audit of the CI repair #2290 | large | high | 1 | 6 | 12 | 6.441 | 1.248 | 290.352 | 105.437 | 105.437 | 0 | 15.135 | 90.304 | 0:02:08 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 796 | 1.587 | 1.232.440 | 386.635 | 124.120.448 | 10.697.137 | 9.978.166 | 718.971 |
| medium | 85 | 170 | 76.758 | 33.779 | 5.097.928 | 692.260 | 692.260 | 0 |
| small | 54 | 108 | 20.218 | 3.044 | 1.497.119 | 365.303 | 365.303 | 0 |
| **Total** | 935 | 1.865 | 1.329.416 | 423.458 | 130.715.495 | 11.754.700 | 11.035.729 | 718.971 |

## Time

Durations per spawn, from the table above: lead (main session) 0:45:42; spec-author 0:14:03 + 1:22:54 + 0:20:40 + 0:14:15 + 0:06:46 + 0:05:29 + 0:18:21 + 0:37:08 + 0:05:25 + 0:24:25 + 0:02:16; skeptic 0:20:26; test-implementer 1:10:08 + 0:06:42 + 0:11:36 + 0:03:38 + 0:14:28 + 0:05:12 + 0:15:18 + 0:08:15 + 0:17:36 + 0:59:31; implementer 0:23:57 + 0:12:43 + 0:02:53 + 0:07:08; cleaner 0:01:32 + 0:01:33 + 0:01:37 + 0:00:30 + 0:02:13; spec-checker 0:05:11 + 0:01:36 + 0:04:42 + 0:03:49; auditor 0:20:09 + 0:20:07 + 0:03:30 + 0:01:00 + 0:01:34 + 0:02:08; validator 0:00:07 + 0:19:53 + 0:25:33 + 0:10:13.

From the timing log. It covers only runs through the scripts with the prefix. The self-hosting and cost classes count as focused runs; a cost run is logged under Analyzer:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | 0 (0) | – | Analyzer 17 | 1125 |
| cleaner | 4 (277) | Analyzer 1, Architecture 1 | Analyzer 1 | 663 |
| implementer | 3 (103) | Analyzer 3, Architecture 3 | Analyzer 10, Formatter 4 | 1830 |
| lead | 2 (112) | – | Analyzer 6, Formatter 6 | 54 |
| spec-author | 0 (0) | Analyzer 2, Architecture 14 | Analyzer 5 | 2369 |
| spec-checker | 0 (0) | Architecture 4 | Analyzer 1 | 643 |
| test-implementer | 6 (304) | Analyzer 2, Architecture 13, Core 2, Formatter 2 | Analyzer 65, Formatter 6 | 4983 |
| validator | 4 (229) | Analyzer 3, Architecture 3, Cli 3, Core 3, Formatter 3, Playground 3, Tooling 3 | Analyzer 7, Formatter 5, SelfHosting 3 | 3236 |

## Decisions taken

33 decisions. Worth the maintainer's eye: 6, 9, 10, 12, 18, and 24 (cases an answer covers without naming them, all shown in the pull request), 13 (a fix may be withheld for two equal lines), and 14 with 20 (the cost of a Fix All in a file with such a comment).

## Suggestions

- When a change adds a general refusal in front of the providers, the test implementer should mutate every existing guard the refusal can shadow in one pass, starting from a list a script prints, not from reading. Here existing no-fix tests went on passing for a new reason, and three audits each found further ones.
- A new cost test should be run about 20 times, some of them on a loaded machine, before it is handed over, and its handover should state the distance to the bound. Here one passing run hid a test at its bound, which cost a validator run and an hour.
- The spec checker found an incomplete list in the change doc in three checks, twice in `Affected requirements`. A script that compares the list with the requirements the diff changes would settle that one at once.
- A run this wide should merge `main` right before the first audit and once more only before publishing. Overlapping pull requests cost this run two re-checks of all roles.
- SonarCloud still runs the symbolic-execution rules (S2583 here) that the pinned analyzer package lacks. `SonarAnalyzer.CSharp` 9.32.0.97167 reports them. A local run with it over the changed production files before publishing would have saved the CI repair.
