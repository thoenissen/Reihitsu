# using-comment-own-line

| | |
|---|---|
| Date | 2026-12-26 |
| Run | issue #2483 |
| Pull request | #2498 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Formatter: does a comment above the directive that moves to the top keep its own line behind a brace or a semicolon? | Yes | yes |
| 2 | output question | Code fixes behind a brace: which column do the directives take? | The comment's | yes |
| 3 | output question | Code fixes behind a semicolon: is a blank line written above the comment? | No | yes |
| 4 | output question | Does the same hold behind a comment in front of the first directive? | Yes | yes |
| 5 | output question | Code fixes behind a semicolon: which column do the comment and the directives take? | The comment's | yes |
| 6 | output question | Does the author's blank line above the comment stay? | Yes | yes |
| 7 | output question | Does a comment that ends on the directive's line start its own line too? | Yes | yes |
| 8 | output question | Code fixes: how many of several blank lines stay? | One | yes |

## Cost

Three stops, all for output questions: 1 to 4 before the full draft, 5 to 7 after the skeptic, 8 after the amendment. No repair round; the first audit passed with two text findings, whose corrections were proven text-only. No role was skipped except the issue manager, which had no candidate.

Spawned more than once: the spec author five times (shape questions, full draft, second answers, eighth answer, change-doc correction), each fresh because the earlier agent was large and its cache cold; the cleaner twice (the second time for one comment).

Where it got expensive:

- **The second and third stops came from neighbours of the first answers.** Each answer left a neighbour open: the column behind the other token, the blank line, then the number of blank lines. The third stop cost a fresh spec author for one sentence.
- **The audit took over half an hour** for 8170 generated inputs on the head and on `main`. It found the two outputs the change doc denied.

## Usage

## Usage

Session `c1ae392b-7d7f-5f41-89c6-efd0d6a1a0f5`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 48 | 93 | 39.068 | 3.450 | 8.850.537 | 412.780 | 0 | 412.780 | 64.820 | 194.421 | 0:09:47 |
| spec-author | 1 | a537af0e5f7d1f37f | Spec author for #2483 | large | medium | 1 | 13 | 26 | 19.779 | 6.905 | 1.359.075 | 168.494 | 168.494 | 0 | 15.578 | 159.820 | 0:04:01 |
| spec-author | 2 | ae128748757177917 | Full spec draft for #2483 | large | medium | 1 | 15 | 30 | 43.585 | 18.229 | 2.015.254 | 210.317 | 210.317 | 0 | 15.775 | 200.386 | 0:09:48 |
| skeptic | 1 | a7948bea62d7aedd7 | Skeptic for #2483 | large | high | 1 | 19 | 38 | 46.531 | 20.353 | 2.707.318 | 233.064 | 233.064 | 0 | 15.251 | 217.815 | 0:09:49 |
| spec-author | 3 | ab16b11ed3764a54d | Amend spec for #2483 | large | medium | 1 | 11 | 22 | 31.665 | 12.581 | 1.118.818 | 158.039 | 158.039 | 0 | 16.010 | 148.933 | 0:09:06 |
| spec-author | 4 | a224d8295640c6a94 | Small spec amendment for #2483 | large | medium | 1 | 6 | 12 | 4.480 | 405 | 177.951 | 52.578 | 52.578 | 0 | 15.952 | 36.628 | 0:04:08 |
| test-implementer | 1 | a50471bcd6033691a | Tests for #2483 | large | medium | 1 | 17 | 34 | 40.516 | 8.352 | 2.369.040 | 213.034 | 213.034 | 0 | 15.897 | 202.981 | 0:09:47 |
| implementer | 1 | a791597b3e9518cb3 | Implement #2483 | large | medium | 1 | 12 | 24 | 21.383 | 9.255 | 1.125.660 | 156.872 | 156.872 | 0 | 15.896 | 146.820 | 0:06:32 |
| cleaner | 1 | a7e9cdb3635af0398 | Clean #2483 | medium | low | 1 | 11 | 22 | 9.491 | 3.578 | 383.137 | 56.287 | 56.287 | 0 | 15.755 | 40.534 | 0:03:40 |
| spec-checker | 1 | a5f3aaab38698978d | Spec check for #2483 | medium | medium | 1 | 9 | 18 | 11.704 | 8.096 | 569.600 | 118.014 | 118.014 | 0 | 15.320 | 102.696 | 0:03:02 |
| auditor | 1 | a2e506865cd38617f | Audit #2483 | large | high | 1 | 28 | 56 | 43.531 | 19.109 | 5.220.519 | 728.476 | 728.476 | 0 | 15.453 | 271.992 | 0:34:00 |
| cleaner | 2 | a3a6d4cafcb26593f | Fix one code comment | medium | low | 1 | 7 | 14 | 3.201 | 734 | 144.732 | 27.694 | 27.694 | 0 | 15.926 | 18.673 | 0:01:28 |
| spec-author | 5 | a61a79de2ba1389f8 | Correct change doc for #2483 | large | medium | 2 | 8 | 16 | 7.331 | 1.375 | 297.104 | 53.428 | 53.428 | 0 | 15.857 | 43.415 | 0:03:17 |
| validator | 1 | ae9ca9df9bee2c783 | Validate #2483 | small | low | 1 | 11 | 22 | 4.233 | 248 | 201.037 | 49.821 | 49.821 | 0 | 15.618 | 11.867 | 0:16:35 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 177 | 351 | 297.869 | 100.014 | 25.241.276 | 2.387.082 | 1.974.302 | 412.780 |
| medium | 27 | 54 | 24.396 | 12.408 | 1.097.469 | 201.995 | 201.995 | 0 |
| small | 11 | 22 | 4.233 | 248 | 201.037 | 49.821 | 49.821 | 0 |
| **Total** | 215 | 427 | 326.498 | 112.670 | 26.539.782 | 2.638.898 | 2.226.118 | 412.780 |

## Time

Spawns: lead (main session) 0:09:47; spec-author 0:04:01, 0:09:48, 0:09:06, 0:04:08, 0:03:17; skeptic 0:09:49; test-implementer 0:09:47; implementer 0:06:32; cleaner 0:03:40, 0:01:28; spec-checker 0:03:02; auditor 0:34:00; validator 0:16:35; large 412.780; medium 0; small 0.

From the timing log:

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| spec-author | 0 | 0 | Architecture 5 | 0 s | 519 s |
| test-implementer | 3 | Formatter 3, Analyzer 4 | Architecture 2 | 100 s | 232 s |
| implementer | 1 | Formatter 2, Analyzer 2 | Architecture 1 | 46 s | 180 s |
| cleaner | 5 | Formatter 1, Analyzer 1 | Architecture 1 | 115 s | 185 s |
| lead | 1 | 0 | 0 | 50 s | 0 s |
| spec-checker | 0 | 0 | Architecture 1 | 0 s | 99 s |
| auditor | 0 | Formatter 1, Analyzer 1 | 0 | 0 s | 117 s |
| validator | 1 | SelfHosting 1 | Analyzer 1, Formatter 1, Core 1, Cli 1, Architecture 1, Tooling 1, Playground 1 | 61 s | 1288 s |

The validator ran the default set as its seven projects in two groups at the same time, so its test time is a sum and not the time that passed.

## Decisions taken

14. The maintainer may want to see two, which the pull request shows with input and output: a directive that shares the line of the comment's directive takes the comment's column too, and with several comments in different columns the first one's column counts. The validator's split departs from `squad/roles/validator.md`, which says never to split the default run; the session's harness asked for it.

## Suggestions

- **Ask for the count with the blank line.** A question whether a blank line stays could always state what several blank lines become. The missing sentence cost this run its third stop.
- **The change doc's "unchanged" statements need a run on `main`.** The auditor found a sentence saying the formatter's output does not change for one comment kind, which was wrong in two shapes. The spec author could run each such statement on `main` and compare it with the expected output.
- **`squad/roles/validator.md` could allow the split by project.** The same tests run against the same build, and the two groups did not disturb each other.
