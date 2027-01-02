# wrap-engine

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2228 |
| Pull request | #2423 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Two lists side by side on one long line | A, the last one breaks first | Yes |
| 2 | output question | A primary constructor's parameter list next to its base list | A, with a rule of the maintainer's own: the base list starts its own line | Changed |
| 2.1, 2.2 | output question | That rule confirmed on concrete outputs | A, A; primary constructors only | Yes |
| 3 | output question | A call inside a construct that wraps only with a later issue | A, the line stays long | Yes |
| 4 | output question | A call inside an interpolated string | A, never wrapped | Yes |
| 5 | output question | A line too long only because of its comment | A, the comment does not count | Yes |
| 6 | output question | Attribute arguments | B, never wrapped | No |
| 7 | output question | Property reads in a chain | A, they stay together | Yes |
| 8 | output question | A call in front of a construct that wraps only with a later issue | A, the line stays long | Yes |
| 9 | output question | A call in front of `is` or `as` | A, wrapped now | Yes |
| 10 | output question | Property reads behind a chain's only call | A, they stay behind it | Yes |
| 11 | output question | An `orderby` clause over the limit | B, one ordering per line | Yes |
| 12 | output question | A code fix meets a clause that formatting wrapped | A, joined as today | Yes |

## Cost

- Stops: four question messages (1–7; 2.1 and 2.2; 8–11; 12).
- Repair rounds: two. Round 1 followed the spec check: a README sentence, an answer missing in the change doc, and two code comments. Round 2: three rows of `TriviaFreeCommandAcceptedGapTests` in the tooling tests, failing since the wrap was built, and one row of `InterpolatedAttributeListLayoutTests` in the formatter tests. The focused runs of the test implementer and the implementer could not catch the tooling rows, since their filters left the project out; a full default run directly after the implementer would have caught both.
- Both audits passed on the code. Their four findings were text only.
- The implementer disputed six tests, all rightly. One followed a wrong example in the spec: the line it wrapped had 73 characters at a maximum of 80.
- Two merges of `main` before the audit. The second put an analyzer test class over the 3,000 lines of RH2111, because both sides had added tests to it, and cost one spawn.
- Most expensive: the skeptic, whose throwaway prototype measured the wrap on the whole repository, and the implementer, each more than an hour, and the full audit.

## Usage

Session `37e43966-0b30-598a-86f9-f0563a698a20`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 76 | 152 | 66.254 | 8.517 | 11.631.951 | 686.483 | 0 | 686.483 | 64.137 | 167.072 | 0:14:48 |
| spec-author | 1 | a16f1990c48224ebc | Spec author for #2228 | large | medium | 1 | 11 | 22 | 29.300 | 15.199 | 1.082.664 | 167.340 | 167.340 | 0 | 15.600 | 158.644 | 0:04:29 |
| spec-author | 2 | a9527c006d6e451fa | Full spec draft for #2228 | large | medium | 1 | 28 | 56 | 87.132 | 35.785 | 6.183.784 | 428.381 | 428.381 | 0 | 16.143 | 53.695 | 0:19:47 |
| skeptic | 1 | a973d8677f8d3a9ab | Skeptic on the wrap spec | large | high | 1 | 43 | 86 | 71.076 | 29.855 | 8.148.310 | 1.502.177 | 1.502.177 | 0 | 15.548 | 283.416 | 1:08:00 |
| spec-author | 3 | a9b8b4c58d4abdf3c | Amend the wrap spec | large | medium | 1 | 16 | 32 | 52.108 | 26.167 | 2.476.126 | 231.789 | 231.789 | 0 | 16.077 | 215.714 | 0:11:22 |
| test-implementer | 1 | ac28d685d1f5dd961 | Tests for the wrap engine | large | medium | 1 | 24 | 48 | 86.983 | 26.927 | 4.111.746 | 508.524 | 508.524 | 0 | 16.156 | 79.080 | 0:20:04 |
| implementer | 1 | ae900d65a5b4e51fc | Implement the wrap engine | large | medium | 1 | 38 | 76 | 96.398 | 43.421 | 4.050.305 | 1.404.233 | 1.404.233 | 0 | 16.185 | 135.914 | 1:05:52 |
| spec-author | 4 | a7aa4a5c7ab15994e | Amend wrap example and waiting rule | large | medium | 1 | 14 | 28 | 19.110 | 7.845 | 1.098.790 | 112.158 | 112.158 | 0 | 15.868 | 102.134 | 0:06:08 |
| test-implementer | 2 | a7490dbdc73affc0f | Correct and add wrap tests | large | medium | 1 | 16 | 32 | 20.098 | 4.101 | 1.587.166 | 145.274 | 145.274 | 0 | 15.917 | 135.201 | 0:09:57 |
| cleaner | 1 | af1a717a215ab5e56 | Clean up the wrap change | medium | low | 1 | 8 | 16 | 3.438 | 423 | 203.527 | 97.091 | 97.091 | 0 | 15.441 | 34.570 | 0:09:57 |
| spec-checker | 1 | a35ca50aab301408a | Check specs against the diff | medium | medium | 1 | 13 | 26 | 21.795 | 12.418 | 1.729.686 | 226.191 | 226.191 | 0 | 15.003 | 211.190 | 0:04:13 |
| cleaner | 2 | a14cde39bd6459cbb | Repair two stale code comments | medium | low | 2 | 11 | 22 | 6.610 | 1.443 | 351.128 | 58.084 | 58.084 | 0 | 15.693 | 42.393 | 0:00:39 |
| spec-author | 5 | a9e6b616aefa4b945 | Repair README and change doc | large | medium | 1 | 8 | 16 | 6.285 | 1.052 | 314.333 | 65.987 | 65.987 | 0 | 15.633 | 50.356 | 0:00:52 |
| spec-checker | 2 | a08347900b9c1d42e | Recheck the text repair | medium | medium | 1 | 8 | 16 | 7.271 | 3.396 | 298.595 | 62.347 | 62.347 | 0 | 15.054 | 53.738 | 0:02:44 |
| test-implementer | 3 | a00940072a550859e | Split oversized RH3202 test class | large | medium | 1 | 6 | 12 | 6.832 | 718 | 142.381 | 106.211 | 106.211 | 0 | 15.839 | 40.464 | 0:09:31 |
| auditor | 1 | a8dac766196d23098 | Full audit of the wrap change | large | high | 1 | 37 | 74 | 69.334 | 26.920 | 6.232.377 | 277.644 | 277.644 | 0 | 15.430 | 270.652 | 0:22:48 |
| spec-author | 6 | a5ebaf1aab5f00e09 | Fix the audit's text findings | large | medium | 1 | 11 | 22 | 11.716 | 2.939 | 538.495 | 172.736 | 172.736 | 0 | 15.799 | 78.647 | 0:11:02 |
| test-implementer | 4 | aa4c93907d28c24fb | Repair tooling tests, run everything | large | medium | 1 | 16 | 32 | 13.269 | 1.975 | 835.455 | 242.387 | 242.387 | 0 | 15.899 | 80.090 | 0:27:02 |
| issue-manager | 1 | a959ab3506112220a | File the follow-up issue | medium | medium | 1 | 10 | 20 | 5.920 | 1.385 | 370.440 | 60.923 | 60.923 | 0 | 14.988 | 45.937 | 0:00:46 |
| validator | 1 | ab226663a1461cb3c | Validate the final tree | small | low | 3 | 18 | 36 | 8.310 | 1.832 | 431.377 | 94.441 | 94.441 | 0 | 15.113 | 23.218 | 0:21:25 |
| auditor | 2 | ad79baa65d9e924b1 | Audit the test repair | large | high | 2 | 9 | 18 | 13.842 | 4.832 | 630.277 | 112.959 | 112.959 | 0 | 15.261 | 97.700 | 0:02:50 |
| spec-author | 7 | a92de9b2f9222118a | Correct the two last sentences | large | medium | 1 | 8 | 16 | 5.756 | 1.479 | 198.480 | 101.523 | 101.523 | 0 | 15.510 | 37.392 | 0:08:25 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 361 | 722 | 655.493 | 237.732 | 49.262.640 | 6.265.806 | 5.579.323 | 686.483 |
| medium | 50 | 100 | 45.034 | 19.065 | 2.953.376 | 504.636 | 504.636 | 0 |
| small | 18 | 36 | 8.310 | 1.832 | 431.377 | 94.441 | 94.441 | 0 |
| **Total** | 429 | 858 | 708.837 | 258.629 | 52.647.393 | 6.864.883 | 6.178.400 | 686.483 |

## Time

Durations per spawn, from the table above: lead (main session) 0:14:48; spec-author 0:04:29 + 0:19:47 + 0:11:22 + 0:06:08 + 0:00:52 + 0:11:02 + 0:08:25; skeptic 1:08:00; test-implementer 0:20:04 + 0:09:57 + 0:09:31 + 0:27:02; implementer 1:05:52; cleaner 0:09:57 + 0:00:39; spec-checker 0:04:13 + 0:02:44; auditor 0:22:48 + 0:02:50; issue-manager 0:00:46; validator 0:21:25.

From the timing log (builds and test runs of the validator included):

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| cleaner | 2 (113) | Architecture 1, SelfHosting 1 | Analyzer 2, Cli 1, Formatter 2, Playground 1 | 501 |
| implementer | 8 (232) | Architecture 3 | Analyzer 4, Cli 3, Formatter 6, Playground 2 | 603 |
| lead | 1 (48) | Architecture 1 | – | 26 |
| skeptic | 3 (114) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1 | Analyzer 2, Formatter 2, SelfHosting 1 | 1312 |
| spec-author | 1 (131) | Architecture 7, Tooling 2 | Tooling 2 | 1438 |
| spec-checker | – | Architecture 2 | – | 226 |
| test-implementer | 7 (282) | Analyzer 2, Architecture 5, Cli 1, Core 1, Formatter 2, Playground 1, SelfHosting 2, Tooling 1 | Analyzer 7, Cli 2, Formatter 6, Playground 2, Tooling 2 | 2625 |
| validator | 1 (73) | Analyzer 2, Architecture 1, Cli 1, Core 1, Formatter 2, Playground 1, SelfHosting 1, Tooling 1 | SelfHosting 1 | 1788 |

## Decisions taken

20 decisions. Worth the maintainer's eye: 5 (this repository's own files keep their long lines until the remaining constructs are wrapped by width, so the format command in `AGENTS.md` carries a length for now), 6 (the cost is linear for flat lists and chains, one more layout per nesting level otherwise), and 12 (a line waits while a line in front that can move it still has a break to make). Decisions 14, 16, and 20 left out a separate cleaner or spec checker after changes that touched only text or tests.

## Suggestions

- The run that first makes a formatter change pass could end with one full default test run, instead of focused filters only. Four outdated test rows surfaced two stages later here, after the audit.
- Examples of a spec that depend on a line length could be counted by a script when they are written. The one wrong example cost a disputed test, a spec author, and a test implementer spawn.
- The skeptic's prototype paid for itself: it found the size of the rewrite of this repository's files and the cost of nested lists before anything was built.
- Running the audit of a test repair, the validator, and the issue manager at once saved about four minutes and caused no conflict.
