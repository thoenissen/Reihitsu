# cognitive-complexity-visualizer

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #2047 |
| Pull request | #2481 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Batch 1, eight questions: place, notes, lambdas, totals of 0, .NET types, unknown types, limit, wording | A for all eight | yes |
| 2 | output question | Batch 2, nine questions the skeptic and the draft raised: implicit usings, positions, narrow screens, names, messages, `[GeneratedCode]`, loading | all recommendations | yes |
| 3 | output question | Batch 3, two: no line about unknown types for enum flags; the margin as one Tab stop with arrow keys | A, A | yes |
| 4 | output question | Batch 4, two: which line of notes is current; what a screen reader says | A, A | yes |
| 5 | output question | Batch 5: a simple rule for the line about unknown types instead of a model of the compiler | A | yes |
| 6 | output question | Batch 6: no line at a call on `base` | A, and no further questions in this run | yes |

## Cost

Six stops, all output questions. Three repair rounds, one structural change between the second and the third, and one final narrowing round. Every role but the skeptic and the validator was spawned several times; the first two batches and the first build took about a third of the run, everything after it one line of text.

That line, "Some types in this code are unknown here …", caused all twelve audit findings. The first answer asked for it "only when a total can change", so the code predicted what the compiler would do with declarations it does not have. Each audit found another shape the prediction missed. The simple rule of batch 5 removed about 630 lines and closed the class; the findings after it were about which names are unknown, one more list of what the compiler reports.

No repair round came from the validator: its one run passed.

## Usage

Session `08fc1fa8-8a8a-5297-9591-989f3f37f75b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 64 | 135 | 266 | 99.617 | 11.311 | 32.684.229 | 458.551 | 0 | 458.551 | 70.753 | 108.476 | 0:17:04 |
| spec-author | 1 | adcc1fdfdab20a76c | Spec author for #2047 | large | medium | 1 | 12 | 24 | 19.906 | 7.891 | 1.007.221 | 125.340 | 125.340 | 0 | 15.684 | 116.560 | 0:05:50 |
| spec-author | 2 | ad127c351a274142f | Spec author full draft #2047 | large | medium | 1 | 15 | 30 | 39.439 | 14.795 | 1.600.505 | 159.814 | 159.814 | 0 | 15.742 | 150.976 | 0:09:28 |
| skeptic | 1 | ac6df84c2bb39f089 | Skeptic for #2047 | large | high | 1 | 25 | 50 | 51.928 | 21.813 | 3.368.939 | 200.654 | 200.654 | 0 | 15.412 | 191.686 | 0:14:53 |
| spec-author | 3 | a67e8d9765a9d29b4 | Spec author amendment #2047 | large | medium | 1 | 14 | 28 | 37.524 | 13.154 | 1.409.321 | 152.360 | 152.360 | 0 | 15.989 | 143.275 | 0:11:18 |
| test-implementer | 1 | a7ac50fb1b88b6552 | Test implementer for #2047 | large | medium | 1 | 20 | 40 | 85.928 | 22.797 | 3.314.457 | 249.396 | 249.396 | 0 | 15.786 | 240.516 | 0:16:26 |
| implementer | 1 | abcf8ed3bb1cfd856 | Implementer for #2047 | large | medium | 1 | 36 | 72 | 120.161 | 49.806 | 8.724.138 | 518.048 | 518.048 | 0 | 16.062 | 338.252 | 0:34:26 |
| spec-author | 4 | afdb8008b3755d6a2 | Spec author third batch #2047 | large | medium | 3 | 13 | 28 | 24.790 | 10.527 | 1.112.899 | 123.421 | 123.421 | 0 | 16.044 | 114.281 | 0:06:12 |
| test-implementer | 2 | aa3978d4528b233fb | Test repair and new tests #2047 | large | medium | 2 | 10 | 20 | 32.602 | 11.311 | 830.209 | 129.645 | 129.645 | 0 | 16.376 | 119.113 | 0:08:14 |
| implementer | 2 | adcf6d1c674ae2fb2 | Implementer third batch #2047 | large | medium | 1 | 14 | 28 | 39.698 | 14.505 | 1.277.390 | 142.052 | 142.052 | 0 | 16.462 | 131.434 | 0:12:38 |
| spec-author | 5 | af1788a2f7cf29451 | Spec wording for decision 13 | large | medium | 1 | 5 | 10 | 4.323 | 1.087 | 143.502 | 40.681 | 40.681 | 0 | 16.001 | 30.524 | 0:01:23 |
| test-implementer | 3 | a36a3a0e5533c3652 | Tests for decisions 13 and 14 | large | medium | 2 | 4 | 8 | 5.425 | 1.125 | 98.700 | 38.375 | 38.375 | 0 | 16.175 | 28.044 | 0:01:10 |
| implementer | 3 | abbd2515f049983e8 | Implement decision 13 | large | medium | 1 | 6 | 12 | 3.767 | 555 | 171.364 | 36.479 | 36.479 | 0 | 16.088 | 27.294 | 0:03:10 |
| cleaner | 1 | a984a59c8912d466b | Cleaner for #2047 | medium | low | 1 | 7 | 14 | 2.503 | 424 | 202.406 | 42.968 | 42.968 | 0 | 16.017 | 26.953 | 0:02:37 |
| spec-checker | 1 | a1e7e610c84efc785 | Spec checker for #2047 | medium | medium | 1 | 8 | 16 | 13.444 | 8.017 | 556.986 | 140.612 | 140.612 | 0 | 15.568 | 125.046 | 0:03:40 |
| test-implementer | 4 | af7cde55da3503fea | Tests for the fourth batch | large | medium | 2 | 10 | 20 | 12.041 | 2.210 | 477.841 | 65.240 | 65.240 | 0 | 16.261 | 55.885 | 0:04:38 |
| spec-author | 6 | a57bab7fa21e178ef | Spec for the fourth batch | large | medium | 2 | 9 | 20 | 5.139 | 382 | 251.461 | 71.084 | 71.084 | 0 | 16.153 | 27.604 | 0:00:40 |
| cleaner | 2 | a860089559c88bf42 | Second cleaner run | medium | low | 1 | 4 | 8 | 1.385 | 135 | 58.805 | 22.651 | 22.651 | 0 | 16.094 | 6.559 | 0:03:08 |
| spec-checker | 2 | a203ad17071d836f7 | Second spec check | medium | medium | 1 | 7 | 14 | 7.104 | 4.050 | 216.547 | 63.025 | 63.025 | 0 | 15.656 | 47.371 | 0:00:50 |
| test-implementer | 5 | a4229d683cabaf2d0 | Pin decision 16 | large | medium | 2 | 8 | 16 | 6.159 | 1.596 | 265.213 | 47.958 | 47.958 | 0 | 16.157 | 38.707 | 0:01:31 |
| auditor | 1 | a549c6fa10fd3c0ce | Full audit of #2047 | large | high | 1 | 21 | 42 | 49.048 | 21.831 | 3.686.953 | 299.662 | 299.662 | 0 | 15.979 | 283.685 | 0:09:42 |
| test-implementer | 6 | aca031600848fe741 | Repair tests, round 1 | large | medium | 1 | 6 | 12 | 7.616 | 1.898 | 229.664 | 70.240 | 70.240 | 0 | 16.229 | 60.917 | 0:01:29 |
| implementer | 4 | a55315556f638db9c | Repair code, round 1 | large | medium | 1 | 11 | 22 | 12.262 | 3.243 | 648.417 | 82.111 | 82.111 | 0 | 16.365 | 71.590 | 0:06:32 |
| cleaner | 3 | a96b1e05839ad8fc5 | Cleaner after repair 1 | medium | low | 1 | 7 | 14 | 2.157 | 107 | 140.328 | 26.971 | 26.971 | 0 | 16.154 | 10.819 | 0:02:15 |
| spec-checker | 3 | a241b09a3c5891c99 | Spec check of repair 1 | medium | medium | 1 | 7 | 14 | 5.577 | 2.140 | 237.569 | 67.743 | 67.743 | 0 | 15.684 | 52.061 | 0:00:36 |
| auditor | 2 | a9f5a3c152c0d5ede | Audit of repair 1 | large | high | 2 | 13 | 26 | 26.340 | 8.887 | 1.051.662 | 123.486 | 123.486 | 0 | 15.887 | 114.041 | 0:05:14 |
| test-implementer | 7 | a82e92d503ce00cfe | Repair tests, round 2 | large | medium | 1 | 10 | 20 | 15.282 | 2.872 | 600.768 | 85.464 | 85.464 | 0 | 16.289 | 76.081 | 0:02:38 |
| implementer | 5 | a64858c91d18266a4 | Repair code, round 2 | large | medium | 1 | 16 | 32 | 45.288 | 20.404 | 1.240.142 | 247.486 | 247.486 | 0 | 16.356 | 116.350 | 0:20:38 |
| test-implementer | 8 | aa5fcdd2384ff8a9d | Tests for decision 23 | large | medium | 1 | 11 | 22 | 13.346 | 4.093 | 479.969 | 63.452 | 63.452 | 0 | 16.243 | 53.053 | 0:03:32 |
| cleaner | 4 | a19f448560f15e068 | Cleaner after repair 2 | medium | low | 1 | 7 | 14 | 1.999 | 153 | 130.423 | 26.370 | 26.370 | 0 | 16.143 | 10.229 | 0:02:42 |
| spec-checker | 4 | a0ad1ffaacfc2a7be | Spec check of repair 2 | medium | medium | 1 | 7 | 14 | 6.704 | 3.407 | 306.010 | 90.678 | 90.678 | 0 | 15.659 | 75.021 | 0:00:43 |
| auditor | 3 | a17ceb85531878f06 | Audit of repair 2 | large | high | 2 | 13 | 26 | 31.555 | 12.749 | 1.104.887 | 131.288 | 131.288 | 0 | 15.900 | 115.390 | 0:04:46 |
| spec-author | 7 | af37a47319df66682 | Spec for the simple rule | large | medium | 1 | 16 | 32 | 43.613 | 17.502 | 1.968.104 | 184.322 | 184.322 | 0 | 16.646 | 167.678 | 0:11:31 |
| spec-author | 8 | afb74a41d38ade104 | Spec: exception for base calls | large | medium | 1 | 6 | 12 | 5.810 | 1.430 | 176.728 | 49.577 | 49.577 | 0 | 16.367 | 33.212 | 0:01:49 |
| test-implementer | 9 | aa36a8d04ef7612ce | Tests for the simple rule | large | medium | 2 | 11 | 22 | 26.419 | 8.477 | 861.355 | 131.505 | 131.505 | 0 | 16.695 | 114.812 | 0:03:11 |
| implementer | 6 | ac4b23746b57de2cf | Build the simple rule | large | medium | 1 | 15 | 30 | 39.372 | 13.493 | 1.559.437 | 153.141 | 153.141 | 0 | 16.874 | 142.111 | 0:09:39 |
| cleaner | 5 | afbdf7108508423b0 | Cleaner after the simple rule | medium | low | 1 | 7 | 14 | 2.870 | 427 | 165.022 | 35.228 | 35.228 | 0 | 16.370 | 18.860 | 0:02:53 |
| spec-checker | 5 | a7f23b9911537733f | Spec check of the simple rule | medium | medium | 1 | 10 | 20 | 12.501 | 7.649 | 545.662 | 99.467 | 99.467 | 0 | 15.932 | 83.537 | 0:01:22 |
| auditor | 4 | aaf89aa5fc91d7935 | Audit of the simple rule | large | high | 2 | 21 | 42 | 51.173 | 19.250 | 2.862.096 | 206.935 | 206.935 | 0 | 16.295 | 190.642 | 0:09:53 |
| test-implementer | 10 | a3ea968a92d76aca1 | Tests, round 3 | large | medium | 2 | 11 | 22 | 14.302 | 2.415 | 617.589 | 84.832 | 84.832 | 0 | 16.617 | 68.217 | 0:02:34 |
| spec-author | 9 | afc2efe4ef7eeda4b | Spec text, round 3 | large | medium | 1 | 9 | 18 | 10.599 | 2.733 | 387.371 | 66.991 | 66.991 | 0 | 16.414 | 50.579 | 0:02:15 |
| implementer | 7 | a58c2b5d3348c108b | Repair code, round 3 | large | medium | 1 | 15 | 30 | 42.582 | 17.995 | 1.198.304 | 145.055 | 145.055 | 0 | 16.584 | 134.315 | 0:11:41 |
| test-implementer | 11 | a09dc446ba6e2dc89 | Tests for decision 30 | large | medium | 1 | 5 | 10 | 3.819 | 722 | 128.208 | 36.906 | 36.906 | 0 | 16.443 | 26.307 | 0:01:13 |
| cleaner | 6 | af3f8af2ba4bc4d47 | Last cleaner run | medium | low | 1 | 5 | 10 | 1.632 | 83 | 91.987 | 26.806 | 26.806 | 0 | 16.388 | 10.420 | 0:02:43 |
| spec-checker | 6 | aa5eb1968cc99828f | Spec check of repair 3 | medium | medium | 1 | 12 | 24 | 11.714 | 5.017 | 676.787 | 88.752 | 88.752 | 0 | 15.905 | 72.849 | 0:01:23 |
| auditor | 5 | a5857cb217946e558 | Audit of repair 3 | large | high | 2 | 17 | 34 | 45.183 | 14.208 | 1.563.595 | 148.313 | 148.313 | 0 | 16.112 | 132.203 | 0:10:10 |
| implementer | 8 | a0129f764b2513bca | Remove dead arms, fix comments | large | medium | 1 | 4 | 8 | 2.766 | 422 | 90.456 | 40.582 | 40.582 | 0 | 15.684 | 24.900 | 0:01:04 |
| spec-author | 10 | aff78ac1f548955bf | Spec text, final round | large | medium | 2 | 8 | 16 | 13.335 | 4.698 | 369.975 | 78.076 | 78.076 | 0 | 15.737 | 62.341 | 0:01:37 |
| test-implementer | 12 | a3f880c42b6b983c5 | Four missing tests | large | medium | 2 | 6 | 12 | 3.887 | 347 | 187.165 | 43.588 | 43.588 | 0 | 15.790 | 33.642 | 0:01:05 |
| cleaner | 7 | ae5464fd0d0e9ba59 | Cleaner, final round | medium | low | 1 | 6 | 12 | 1.755 | 42 | 101.145 | 22.685 | 22.685 | 0 | 15.622 | 7.065 | 0:02:32 |
| spec-checker | 7 | a2d9ad413c56cdb4c | Spec check, final round | medium | medium | 1 | 10 | 20 | 10.895 | 5.297 | 513.360 | 84.526 | 84.526 | 0 | 15.141 | 69.387 | 0:01:12 |
| auditor | 6 | aacca9f6630fe91b5 | Audit, final round | large | high | 2 | 12 | 24 | 26.595 | 9.830 | 858.048 | 119.211 | 119.211 | 0 | 15.347 | 103.866 | 0:04:00 |
| cleaner | 8 | a438fa6f0ae827090 | Comment cleanup | medium | low | 1 | 5 | 10 | 1.925 | 168 | 83.780 | 24.922 | 24.922 | 0 | 15.617 | 9.307 | 0:00:26 |
| spec-author | 11 | ac755d37e74952fdd | Spec text cleanup | large | medium | 1 | 5 | 10 | 3.742 | 1.306 | 146.007 | 60.036 | 60.036 | 0 | 15.621 | 44.417 | 0:00:29 |
| validator | 1 | a87da1335b54212be | Validate the final tree | small | low | 2 | 12 | 24 | 3.799 | 281 | 236.570 | 90.160 | 90.160 | 0 | 15.049 | 16.976 | 0:16:52 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 598 | 1.196 | 1.122.381 | 375.670 | 78.754.289 | 5.211.357 | 4.752.806 | 458.551 |
| medium | 109 | 218 | 84.165 | 37.116 | 4.026.817 | 863.404 | 863.404 | 0 |
| small | 12 | 24 | 3.799 | 281 | 236.570 | 90.160 | 90.160 | 0 |
| **Total** | 719 | 1.438 | 1.210.345 | 413.067 | 83.017.676 | 6.164.921 | 5.706.370 | 458.551 |

## Time

Spawns: lead (main session) 0:17:04; spec-author 0:05:50, 0:09:28, 0:11:18, 0:06:12, 0:01:23, 0:00:40, 0:11:31, 0:01:49, 0:02:15, 0:01:37, 0:00:29; skeptic 0:14:53; test-implementer 0:16:26, 0:08:14, 0:01:10, 0:04:38, 0:01:31, 0:01:29, 0:02:38, 0:03:32, 0:03:11, 0:02:34, 0:01:13, 0:01:05; implementer 0:34:26, 0:12:38, 0:03:10, 0:06:32, 0:20:38, 0:09:39, 0:11:41, 0:01:04; cleaner 0:02:37, 0:03:08, 0:02:15, 0:02:42, 0:02:53, 0:02:43, 0:02:32, 0:00:26; spec-checker 0:03:40, 0:00:50, 0:00:36, 0:00:43, 0:01:22, 0:01:23, 0:01:12; auditor 0:09:42, 0:05:14, 0:04:46, 0:09:53, 0:10:10, 0:04:00; validator 0:16:52.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| spec-author | 0 | Playground 4 | Architecture 7 | 0 s | 946 s |
| test-implementer | 0 | Playground 37 | Architecture 2, Playground 2 | 0 s | 959 s |
| implementer | 3 | Analyzer 4, Playground 17 | Analyzer 1, Architecture 9, Cli 1, Core 1, Formatter 1, Playground 17, Tooling 1 | 119 s | 1723 s |
| cleaner | 7 | Analyzer 2 | Architecture 7, Playground 7 | 424 s | 850 s |
| spec-checker | 0 | 0 | Architecture 1 | 0 s | 135 s |
| lead | 2 | 0 | 0 | 142 s | 0 s |
| auditor | 0 | Playground 1 | 0 | 0 s | 38 s |
| validator | 1 | SelfHosting 1 | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | 69 s | 1234 s |

## Decisions taken

34, all in the run's working documents. The maintainer should see these, and the pull request names them: a class whose `bool` members look like enum flags gets no line; another overload chosen because of an unknown type gets no line; a lambda that the compiler rejects as a whole gets no line; some mistakes in the code itself get an unneeded one.

One decision, which line of notes is current, was a visible output that the lead had decided alone; the spec checker found it, and it was asked in batch 4.

## Suggestions

- Ask for the price of precision before asking for the precision. Batch 1 offered "only when a total can change" without saying that it needs a model of the compiler. A rule in `sdd/asking-the-maintainer.md` that an option states what has to be predicted would have led to the simple rule two repair rounds earlier.
- Treat the second audit finding on one class as an architecture finding even when its predicate differs. Finding 2 was repaired as related to finding 1, and findings 3 and 4 followed from the same model.
- Three maintainer stops came after the build. The skeptic judged the spec before the build; a short look at the first build's visible output, before the tests of the details are written, might collect such questions in one stop.
