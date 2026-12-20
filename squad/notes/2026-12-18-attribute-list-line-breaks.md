# attribute-list-line-breaks

| | |
|---|---|
| Date | 2026-12-18 |
| Run | issues #1549, #2237 |
| Pull request | #2325 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does a lambda keep its own attribute list (no target, `return:`, `method:`) on its line, for every body? | 1A: yes, for every lambda; RH5513/RH5527 stop reporting a lambda's list | yes |
| 2 | output question | Several attributes on such a lambda: merge lists of one target, one list per attribute, or as written? | 2A: merge, as on a parameter; RH5514/RH5528 stop reporting a lambda's list | yes |
| 3 | 10 | Declare a comment, directive, or disabled text in the four bracket-join gaps unsupported, or keep the local guard? | B: keep the local guard | yes |

## Cost

Two stops: one output-question batch (before the test implementer) and one escalation 10 (before publishing). One repair round (spec checker: an exception note on the RH5513/RH5514 rule pages). The spec author ran four times: the shape-question pass and the full draft (continued), an amendment after the skeptic overturned two lead decisions, a small architecture-doc wording pass, and the repair. The test implementer ran twice (two disputed rows). The most expensive part was the first spec-author pass plus the amendment: the lead first decided the lambda questions as rare shapes on the spec author's "no corpus hit", and the skeptic then showed that an accepted change doc recorded the maintainer deferring exactly this question to #2237, and that minimal-API code writes the shape — so the draft was rewritten once. The implementer built only Debug, so an RH7103 member-order error surfaced only at the Release build of the test implementer's follow-up pass.

## Usage

Session `db64185a-516d-5d9c-baa4-689d51ce039f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 75 | 146 | 42.973 | 7.575 | 11.582.923 | 213.221 | 0 | 213.221 | 67.857 | 151.487 | 0:11:43 |
| spec-author | 1 | a41e464546abc59ba | Spec author for #1549 #2237 | large | medium | 2 | 113 | 228 | 108.915 | 42.156 | 19.777.223 | 281.971 | 281.971 | 0 | 14.608 | 273.208 | 0:20:51 |
| skeptic | 1 | af9ccf126782b29f7 | Skeptic for #1549 #2237 | large | high | 1 | 81 | 162 | 72.187 | 37.907 | 11.470.863 | 230.972 | 230.972 | 0 | 14.160 | 216.814 | 0:12:53 |
| spec-author | 2 | a590af1ac57243845 | Spec author amendment #1549 #2237 | large | medium | 1 | 55 | 110 | 39.928 | 13.727 | 6.124.877 | 159.518 | 159.518 | 0 | 14.974 | 144.546 | 0:11:08 |
| test-implementer | 1 | afbcea0726788e55c | Test implementer #1549 #2237 | large | medium | 1 | 168 | 336 | 151.067 | 50.813 | 30.846.503 | 498.941 | 498.941 | 0 | 14.625 | 130.521 | 0:26:20 |
| implementer | 1 | a40b693a72da6e0e2 | Implementer #1549 #2237 | large | medium | 1 | 68 | 136 | 38.880 | 10.680 | 9.676.301 | 196.417 | 196.417 | 0 | 14.622 | 187.640 | 0:22:08 |
| test-implementer | 2 | a85f3640e49f86f43 | Test fixes rows 12-13 | large | medium | 2 | 15 | 30 | 8.024 | 1.801 | 471.709 | 40.089 | 40.089 | 0 | 14.735 | 32.261 | 0:01:33 |
| spec-author | 3 | a44d40a68eadcb00d | Architecture doc wording row 14 | large | medium | 1 | 12 | 24 | 5.796 | 1.266 | 371.757 | 41.319 | 41.319 | 0 | 14.597 | 32.567 | 0:00:49 |
| cleaner | 1 | a5ba6fd8669e2b152 | Cleaner #1549 #2237 | medium | low | 1 | 11 | 22 | 3.089 | 239 | 295.671 | 35.730 | 35.730 | 0 | 14.538 | 21.194 | 0:02:57 |
| spec-checker | 1 | ad88625556b7986cc | Spec checker #1549 #2237 | medium | medium | 1 | 13 | 26 | 5.131 | 841 | 473.595 | 65.798 | 65.798 | 0 | 14.181 | 51.619 | 0:02:08 |
| spec-author | 4 | aa3e865d19da9209e | Rule page repair round 1 | large | medium | 1 | 7 | 14 | 3.384 | 253 | 166.453 | 36.937 | 36.937 | 0 | 14.489 | 22.450 | 0:00:27 |
| spec-checker | 2 | a222c3a2edd051d58 | Spec checker re-run round 1 | medium | medium | 1 | 5 | 10 | 1.730 | 0 | 91.741 | 22.176 | 22.176 | 0 | 14.134 | 14.488 | 0:01:35 |
| auditor | 1 | a70943df27e1fcdc9 | Auditor #1549 #2237 | large | high | 1 | 71 | 142 | 61.955 | 34.322 | 11.533.745 | 420.247 | 420.247 | 0 | 14.195 | 246.525 | 0:21:58 |
| validator | 1 | a1ac25c896b4c2084 | Validator #1549 #2237 | small | low | 1 | 16 | 32 | 5.837 | 1.437 | 435.774 | 65.986 | 65.986 | 0 | 14.077 | 25.939 | 0:17:17 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 665 | 1.328 | 533.109 | 200.500 | 102.022.354 | 2.119.632 | 1.906.411 | 213.221 |
| medium | 29 | 58 | 9.950 | 1.080 | 861.007 | 123.704 | 123.704 | 0 |
| small | 16 | 32 | 5.837 | 1.437 | 435.774 | 65.986 | 65.986 | 0 |
| **Total** | 710 | 1.418 | 548.896 | 203.017 | 103.319.135 | 2.309.322 | 2.096.101 | 213.221 |

## Time

Spawn durations (from `scripts/usage.sh`): lead 0:11:43; spec author 0:20:51, 0:11:08, 0:00:49, 0:00:27; skeptic 0:12:53; test implementer 0:26:20, 0:01:33; implementer 0:22:08; cleaner 0:02:57; spec checker 0:02:08, 0:01:35; auditor 0:21:58; validator 0:17:17.

Test runs from the timing log: Analyzer 2 full, 6 focused; Formatter 2 full, 7 focused; ArchitectureTests 8 full, 1 focused; Core 2 full; Cli 2 full; Tooling 1 full; Playground 1 full; SelfHosting 1 focused.

Summed durations per role: implementer build 76 s, tests 948 s; validator build 111 s, tests 889 s; test implementer build 93 s, tests 264 s; spec author tests 241 s; spec checker tests 171 s; cleaner build 39 s, tests 99 s; lead build 38 s.

## Decisions taken

15 rows. Rows 1, 2, and 4 were withdrawn: 1–2 became output questions, and 4 (offering the split fix for a line break behind a target specifier) was reversed to keep `main`'s withheld fix. The maintainer should see row 9 (the #1549 addendum dropped: the split fix stays withheld, only the formatter writes `[method: A]⏎[method: B]`), row 10 (no attribute rule reports a lambda's own list, whatever its target), row 13 (a disputed test row with a documentation comment between a lambda's lists dropped as undecided), and row 15 (`[A,⏎B] (int x) => x` keeps its line break). All are listed in the PR.

## Suggestions

- The "rare shape" judgement for an output question rests on the corpus search alone in the raising role's handover; it missed that an accepted change doc recorded the maintainer deferring the same question to this issue. A role that hands over a rare-shape output question could also search `sdd/changes/` for the case before calling it rare — that would have saved one spec-author amendment.
- The implementer builds only Debug, so analyzer-rule errors that only the Release build enforces (here RH7103) reach the next role. A Release build at the end of the implementer's pass would catch them a stage earlier.
