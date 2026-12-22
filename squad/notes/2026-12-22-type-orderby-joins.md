# type-orderby-joins

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issues #2105, #2106 (#2097 left the run at the intake check) |
| Pull request | #2402 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 4 | Close #2097: `main` already joins `global⏎using` and `using static⏎`, and a test pins it | Close; the lead was asked to close it | Yes |
| 2 | output question | Join an ordering behind a comma on the next line | A, join | Yes |
| 3 | output question | Join the `?`, the `*`, and the type argument list onto the token in front | A, join | Yes |
| 4 | output question | Join a comma that starts the next line | A, join | Yes |
| 5 | output question | An ordering that spans several lines | A, one ordering per line | Yes |
| 6 | output question | A comment or directive that keeps the break behind a comma | A, one ordering per line | Yes |
| 7 | output question | The joined line exceeds 150 characters | A, join whatever the length | Yes |
| 8 | output question | Type arguments of a generic method call | A, join | Yes |
| 9 | 10 | Declare a comment or directive in the three type gaps unsupported | A, declare | Yes |
| 10 | output question | A fix that keeps the parts of its construct meets a wrapped `orderby` whose one-line lambda only the formatter would split | A, join | Yes |

## Cost

- Stops: three question batches (1–3, 4–9, 10).
- The recorded "1.9.0 question round" answers carried the agent footer, so 2 and 3 were asked again; both were confirmed as recorded. They shared the stop with question 1.
- The intake check paid for itself: #2097 was implemented by an earlier run after the issue was written.
- Repair rounds: three, and one final round after the third. Round 1: one sentence of FMT-UNSUP-017. Round 2: question 10 and two texts. Round 3: an exception in FMT-PIPE-035 for an attributed local function, and a missing test. Final round: before C# 11, a one-line `$"..."` interpolation takes back a line break the list judgment had counted. No validator failure caused a round.
- After publishing, `main` took the requirement IDs FMT-BREAK-073 and FMT-BREAK-074 with #2383 and conflicted in four documents. A spec author renamed the branch's two IDs to FMT-BREAK-075 and FMT-BREAK-076 and merged; a spec checker confirmed the text. That cost two spawns and a second CI run, not counted in the usage and time below.
- The first CI run failed in SonarCloud's test step, in the trace test for deeply nested files: build warnings stood in the trace report in a varying order. #2411 had corrected that on `main`, and the merge brought it in.
- Findings 1, 4, and 6 of the audits share one mechanism: `LineBreakListRewriter.SpansLinesAfterThisPass` predicts line breaks that another component takes back. Each audit found the next component.
- Four new tests were disputed by the implementer and corrected: three expected outputs contradicted unchanged requirements about what a fix may change (SHARED-BODY-003, SHARED-FIX-013), one used the wrong helper. The change doc carried the same mistake for RH3202.
- Most expensive: the first audit, the full spec draft, the first test implementer, and the first implementer (each above 260k context growth).

## Usage

Session `d36d309c-e94d-5e4d-b1f1-d00d3b8932d2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 37 | 83 | 160 | 59.387 | 5.154 | 17.818.638 | 549.921 | 0 | 549.921 | 69.247 | 251.041 | 0:10:33 |
| spec-author | 1 | a6cdda176296d9dda | Spec author: orderby and type joins | large | medium | 1 | 12 | 24 | 20.805 | 5.932 | 1.112.948 | 154.223 | 154.223 | 0 | 15.663 | 144.404 | 0:03:44 |
| spec-author | 2 | aa8c8c3147ef066b8 | Spec author: full draft of joins | large | medium | 1 | 21 | 42 | 56.329 | 19.599 | 3.968.916 | 297.697 | 297.697 | 0 | 15.893 | 288.708 | 0:13:30 |
| skeptic | 1 | a2be124688192ee7e | Skeptic: challenge the spec diff | large | high | 1 | 15 | 30 | 41.832 | 21.123 | 1.986.905 | 214.989 | 214.989 | 0 | 15.258 | 206.175 | 0:06:30 |
| spec-author | 3 | a04d72ae61965dc08 | Spec author: small amendment | large | medium | 1 | 9 | 18 | 7.250 | 791 | 321.181 | 46.365 | 46.365 | 0 | 15.772 | 37.497 | 0:04:01 |
| test-implementer | 1 | ad121b52b610a44e9 | Tests for orderby and type joins | large | medium | 1 | 28 | 56 | 66.806 | 14.040 | 5.705.291 | 297.138 | 297.138 | 0 | 15.760 | 288.284 | 0:14:49 |
| implementer | 1 | a73ffc3c31f1dd0ba | Implement orderby and type joins | large | medium | 1 | 23 | 46 | 33.049 | 8.378 | 4.027.626 | 272.455 | 272.455 | 0 | 15.763 | 262.536 | 0:15:10 |
| spec-author | 4 | a4386498de38646dd | Correct change doc code-fix section | large | medium | 3 | 13 | 26 | 15.485 | 3.427 | 869.049 | 104.894 | 104.894 | 0 | 16.006 | 94.732 | 0:05:02 |
| test-implementer | 2 | a52d4f6bbfa30c649 | Correct the four disputed tests | large | medium | 1 | 8 | 16 | 10.206 | 1.972 | 448.010 | 95.732 | 95.732 | 0 | 15.815 | 85.761 | 0:04:51 |
| cleaner | 1 | ad6f414c555908401 | Clean changed files, Release build | medium | low | 1 | 8 | 16 | 2.668 | 209 | 205.315 | 35.467 | 35.467 | 0 | 15.710 | 19.759 | 0:02:56 |
| spec-checker | 1 | a883383e2a85319b8 | Check specs and requirement tags | medium | medium | 1 | 16 | 32 | 19.983 | 12.115 | 2.024.188 | 184.023 | 184.023 | 0 | 15.223 | 174.183 | 0:04:12 |
| spec-author | 5 | a887ae96348131a28 | Repair FMT-UNSUP-017 wording | large | medium | 1 | 8 | 16 | 7.132 | 1.688 | 395.700 | 76.507 | 76.507 | 0 | 15.756 | 67.655 | 0:03:20 |
| spec-checker | 2 | ab9dca21f7b0af2e5 | Recheck the spec repair | medium | medium | 1 | 7 | 14 | 5.438 | 2.153 | 188.296 | 34.274 | 34.274 | 0 | 15.231 | 25.488 | 0:03:21 |
| auditor | 1 | a1f6a26471090a558 | Full audit of the change | large | high | 2 | 29 | 58 | 49.708 | 19.140 | 5.974.159 | 340.785 | 340.785 | 0 | 15.351 | 325.436 | 0:12:37 |
| spec-author | 6 | a34328e521d8e7a4c | Spec text for question 7 | large | medium | 2 | 11 | 22 | 14.285 | 3.058 | 751.584 | 108.135 | 108.135 | 0 | 16.010 | 97.969 | 0:09:13 |
| test-implementer | 3 | abbc1437a7d8bf719 | Pin the answered fix output | large | medium | 4 | 14 | 28 | 18.506 | 4.171 | 1.117.977 | 127.327 | 127.327 | 0 | 15.955 | 118.278 | 0:07:51 |
| implementer | 2 | ae7b4b09391ca3277 | Correct one code remark | large | medium | 1 | 6 | 12 | 3.157 | 304 | 153.250 | 35.527 | 35.527 | 0 | 15.774 | 25.597 | 0:00:33 |
| cleaner | 2 | a1b9673c461ec7283 | Clean repair round 2 | medium | low | 1 | 6 | 12 | 2.279 | 197 | 115.905 | 27.083 | 27.083 | 0 | 15.799 | 11.286 | 0:02:02 |
| spec-checker | 3 | a075306364d855dda | Spec check of repair round 2 | medium | medium | 1 | 12 | 24 | 11.132 | 6.209 | 735.974 | 111.232 | 111.232 | 0 | 15.376 | 95.858 | 0:04:13 |
| auditor | 2 | a0edd9d09498d47f3 | Audit of repair round 2 | large | high | 2 | 14 | 28 | 23.189 | 7.957 | 1.576.800 | 172.720 | 172.720 | 0 | 15.563 | 162.540 | 0:04:39 |
| spec-author | 7 | a0d06ea026476ec49 | Spec text for repair round 3 | large | medium | 2 | 10 | 20 | 14.560 | 4.869 | 691.060 | 104.662 | 104.662 | 0 | 16.066 | 95.500 | 0:02:44 |
| test-implementer | 4 | a796f501169886396 | Tests for repair round 3 | large | medium | 1 | 6 | 12 | 5.571 | 520 | 212.893 | 51.864 | 51.864 | 0 | 15.883 | 42.887 | 0:03:50 |
| cleaner | 3 | a16b0696c392f64d4 | Clean repair round 3 | medium | low | 1 | 4 | 8 | 1.433 | 0 | 56.363 | 21.584 | 21.584 | 0 | 15.748 | 5.838 | 0:01:30 |
| spec-checker | 4 | a8eb0d71f591f803d | Spec check of repair round 3 | medium | medium | 1 | 10 | 20 | 8.761 | 3.881 | 449.556 | 67.458 | 67.458 | 0 | 15.387 | 58.516 | 0:03:36 |
| auditor | 3 | a82405992a8aa3811 | Audit of repair round 3 | large | high | 2 | 12 | 24 | 21.658 | 8.105 | 807.101 | 112.079 | 112.079 | 0 | 15.543 | 102.978 | 0:05:56 |
| test-implementer | 5 | a91ae3ba942cdb580 | Tests for the C# 10 finding | large | medium | 1 | 11 | 22 | 17.465 | 3.601 | 753.103 | 117.424 | 117.424 | 0 | 15.943 | 101.483 | 0:05:32 |
| implementer | 3 | a69ce5ba39a3dbad3 | Fix the C# 10 line judgment | large | medium | 1 | 9 | 18 | 9.125 | 2.155 | 551.019 | 92.658 | 92.658 | 0 | 15.836 | 83.725 | 0:07:30 |
| test-implementer | 6 | a1812941c9f78e0d2 | Pin the list inside an interpolation | large | medium | 1 | 6 | 12 | 5.026 | 461 | 274.964 | 71.188 | 71.188 | 0 | 15.903 | 61.129 | 0:03:34 |
| cleaner | 4 | a78119d4b54470dd5 | Clean the final round | medium | low | 1 | 5 | 10 | 1.665 | 56 | 84.227 | 24.430 | 24.430 | 0 | 15.813 | 8.619 | 0:02:17 |
| spec-author | 8 | a4ff188f03b5b0b32 | Change doc: C# 10 list output | large | medium | 2 | 9 | 18 | 12.714 | 3.038 | 595.736 | 107.411 | 107.411 | 0 | 15.965 | 97.290 | 0:06:18 |
| test-implementer | 7 | a18afe0f3a07b1ba6 | Pin two C# 10 fix outputs | large | medium | 1 | 12 | 24 | 10.999 | 1.433 | 521.309 | 141.936 | 141.936 | 0 | 15.896 | 62.475 | 0:11:57 |
| spec-checker | 5 | ae4e36905f7a4aed3 | Spec check of the final round | medium | medium | 1 | 11 | 22 | 10.494 | 4.903 | 565.769 | 88.410 | 88.410 | 0 | 15.360 | 73.052 | 0:06:10 |
| auditor | 4 | a670376985ea90139 | Audit of the final round | large | high | 2 | 16 | 32 | 26.433 | 7.176 | 1.566.814 | 453.870 | 453.870 | 0 | 15.513 | 154.271 | 0:23:30 |
| validator | 1 | a8438f6ff09c6513a | Build and run the default tests | small | low | 1 | 11 | 22 | 3.640 | 430 | 222.333 | 55.967 | 55.967 | 0 | 15.280 | 14.541 | 0:16:16 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 385 | 764 | 550.677 | 148.092 | 52.202.033 | 4.147.507 | 3.597.586 | 549.921 |
| medium | 79 | 158 | 63.853 | 29.723 | 4.425.593 | 593.961 | 593.961 | 0 |
| small | 11 | 22 | 3.640 | 430 | 222.333 | 55.967 | 55.967 | 0 |
| **Total** | 475 | 944 | 618.170 | 178.245 | 56.849.959 | 4.797.435 | 4.247.514 | 549.921 |

## Time

Durations per spawn, from the table above: lead (main session) 0:10:33; spec-author 0:03:44 + 0:13:30 + 0:04:01 + 0:05:02 + 0:03:20 + 0:09:13 + 0:02:44 + 0:06:18; skeptic 0:06:30; test-implementer 0:14:49 + 0:04:51 + 0:07:51 + 0:03:50 + 0:05:32 + 0:03:34 + 0:11:57; implementer 0:15:10 + 0:00:33 + 0:07:30; cleaner 0:02:56 + 0:02:02 + 0:01:30 + 0:02:17; spec-checker 0:04:12 + 0:03:21 + 0:04:13 + 0:03:36 + 0:06:10; auditor 0:12:37 + 0:04:39 + 0:05:56 + 0:23:30; validator 0:16:16.

From the timing log (builds and test runs of the validator included):

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | – | Architecture 1 | – | 109 |
| cleaner | 4 (276) | – | Analyzer 4, Formatter 3, Cli 1 | 148 |
| implementer | – | Architecture 2 | Formatter 10, Analyzer 4, Cli 1 | 645 |
| spec author | – | Architecture 9 | – | 1001 |
| spec checker | – | Architecture 5 | Analyzer 1 | 761 |
| test implementer | 8 (214) | Architecture 7 | Formatter 20, Analyzer 15, Architecture 2, Cli 1 | 1971 |
| validator | 1 (71) | Analyzer, Architecture, Cli, Core, Formatter, Playground, Tooling 1 each | SelfHosting 1 | 878 |

## Decisions taken

20 decisions, three of them (18 to 20) about the merge after publishing. Worth the maintainer's eye: 14 (a clause or index list whose one-line element holds an attributed local function keeps its line break under a fix that keeps parts, instead of being joined as in answer 10) and 16 (the C# 10 correction also covers argument and index lists, which `main` lays out against unchanged requirements). Decision 13 ran the spec checker and the auditor at once in the repair rounds, decision 17 skipped the cleaner after the last two tests.

## Suggestions

- A spec diff that lets a layout depend on "spans several lines" could name, from the first draft, every component that takes a line break back (kept parts, one-line interpolations); two of the four audits found one each.
- The change doc's *Code fixes* examples could be derived from what each fix leaves alone (SHARED-BODY-003, SHARED-FIX-013) before the code exists; the wrong RH3202 example cost a disputed test and a correction spawn.
- Two runs at the same time take the same next free requirement ID. A fetch of `main` directly before the final check would have shown the collision before publishing.
- Running the spec checker and the auditor at once on a text or test repair saved several minutes per round and caused no repeated work here.
