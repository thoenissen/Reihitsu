# squad-intake-failure-classes

| | |
|---|---|
| Date | 2026-12-07 |
| Run | issues #2157, #2158 |
| Pull request | #2162 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked; the run is process-only and put no visible output in question.

## Cost

No stops. One spec author was spawned at the start for the process change doc only, outside the tooling lane's role list, as the previous tooling run suggested; it had to amend the doc after every implementer pass (four amendments), because the doc restates the process edits in detail. Repair rounds: two (spec checker's two low findings; the first audit's ten findings). After that, the second audit's three findings and the third audit's one finding each repeated an earlier class and were handled as architecture findings (refuse by the cause: one statement, pointers elsewhere), which took two more implementer → spec author → spec checker → auditor passes. The FC-045 boundary drifted three times because it was stated in the catalog row, the matrix, and the change doc. The auditors were the most expensive spawns.

## Usage

Session `815643e4-6f4b-5805-bade-2d9c0665f7f1`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 23 | 75 | 190 | 37.705 | 5.821 | 9.775.698 | 155.512 | 0 | 155.512 | 52.140 | 134.419 |
| spec-author | 1 | afaf760bb96172548 | Spec author change doc #2157 #2158 | large | medium | 2 | 19 | 40 | 19.660 | 8.072 | 1.052.644 | 85.754 | 85.754 | 0 | 13.806 | 71.950 |
| implementer | 1 | a93903d5356ec899e | Implementer for #2157 #2158 | large | medium | 2 | 36 | 74 | 27.547 | 10.135 | 2.720.886 | 109.625 | 109.625 | 0 | 13.883 | 101.499 |
| spec-author | 2 | a7fe742f08ff2195c | Spec author change doc amendment | large | medium | 2 | 13 | 28 | 7.314 | 721 | 453.523 | 43.109 | 43.109 | 0 | 13.775 | 35.091 |
| spec-checker | 1 | a96244b9eb372158b | Spec checker for #2157 #2158 | medium | medium | 1 | 11 | 22 | 5.968 | 1.198 | 302.661 | 44.935 | 44.935 | 0 | 13.264 | 31.673 |
| spec-checker | 2 | ade45241c5a43d42c | Spec checker repair #2157 #2158 | medium | medium | 1 | 3 | 6 | 1.654 | 0 | 40.190 | 17.370 | 17.370 | 0 | 13.107 | 10.204 |
| auditor | 1 | a885a80ce884814fd | Auditor for #2157 #2158 | large | high | 1 | 42 | 84 | 45.367 | 28.955 | 3.818.857 | 155.255 | 155.255 | 0 | 13.219 | 142.038 |
| implementer | 2 | a98aacda76a2ea0c8 | Implementer repair round 2 | large | medium | 1 | 41 | 82 | 31.643 | 12.575 | 3.265.504 | 122.864 | 122.864 | 0 | 13.867 | 108.999 |
| spec-author | 3 | a74a513e7d24cce76 | Spec author repair round 2 | large | medium | 2 | 20 | 42 | 12.377 | 889 | 946.001 | 62.537 | 62.537 | 0 | 13.672 | 54.622 |
| spec-checker | 3 | ad0575ed20e6574f3 | Spec checker repair round 2 | medium | medium | 1 | 14 | 28 | 5.836 | 1.181 | 411.309 | 51.228 | 51.228 | 0 | 13.176 | 38.054 |
| auditor | 2 | a69bc202719cc7338 | Auditor repair round 2 | large | high | 1 | 32 | 64 | 32.257 | 18.844 | 2.469.140 | 127.023 | 127.023 | 0 | 13.200 | 113.825 |
| implementer | 3 | a460c9e154fe65f18 | Implementer architecture findings | large | medium | 1 | 23 | 46 | 16.167 | 5.136 | 1.098.822 | 70.924 | 70.924 | 0 | 13.732 | 57.194 |
| spec-author | 4 | af78f4c5174f6eb5c | Spec author arch-finding amendment | large | medium | 1 | 13 | 26 | 6.792 | 490 | 459.499 | 45.245 | 45.245 | 0 | 13.662 | 37.340 |
| spec-checker | 4 | a359da23a4a12acd0 | Spec checker arch-finding repair | medium | medium | 1 | 5 | 10 | 3.161 | 256 | 108.870 | 42.501 | 42.501 | 0 | 13.155 | 29.348 |
| auditor | 3 | aa9be9a8b44870f30 | Auditor arch-finding repair | large | high | 1 | 25 | 50 | 28.401 | 15.179 | 1.763.393 | 117.802 | 117.802 | 0 | 13.212 | 104.592 |
| implementer | 4 | aa94129aae37dd012 | Implementer FC-045 single statement | large | medium | 1 | 10 | 20 | 5.035 | 551 | 272.618 | 40.790 | 40.790 | 0 | 13.644 | 27.148 |
| spec-author | 5 | a07eeb93cd709dca7 | Spec author FC-045 change doc | large | medium | 1 | 8 | 16 | 3.727 | 479 | 175.628 | 24.762 | 24.762 | 0 | 13.666 | 16.853 |
| auditor | 4 | a8c77e5bc537deaf0 | Auditor FC-045 repair | large | high | 2 | 16 | 32 | 18.432 | 10.967 | 839.048 | 80.338 | 80.338 | 0 | 13.218 | 73.058 |
| spec-checker | 5 | a5b95c710d7db55f2 | Spec checker FC-045 repair | medium | medium | 1 | 4 | 8 | 2.425 | 128 | 74.218 | 32.599 | 32.599 | 0 | 13.167 | 19.434 |
| validator | 1 | a6d8c137c9fddf63e | Validator for #2157 #2158 | small | low | 1 | 9 | 18 | 3.735 | 716 | 150.356 | 52.362 | 52.362 | 0 | 13.021 | 14.748 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 373 | 794 | 292.424 | 118.814 | 29.111.261 | 1.241.540 | 1.086.028 | 155.512 |
| medium | 37 | 74 | 19.044 | 2.763 | 937.248 | 188.633 | 188.633 | 0 |
| small | 9 | 18 | 3.735 | 716 | 150.356 | 52.362 | 52.362 | 0 |
| **Total** | 419 | 886 | 315.203 | 122.293 | 30.198.865 | 1.482.535 | 1.327.023 | 155.512 |

## Decisions taken

32. The ones the maintainer may want to see: decision 5 (the lead decides a follow-up case that an answered pattern covers, without a stop, and lists it in the PR), which narrows what reaches the maintainer; decisions 4 and 19 (the intake check keeps the *Not reproduced* handling for bugs and runs only where a script runs the input or the goal is text); and decision 21 (when an output question is resolved is now stated once, in `squad/maintainer.md`).

## Suggestions

- A process change doc that restates each process edit in detail has to be amended after every repair, and became a third place where a rule could drift (FC-045). Suggest that a process change doc names the files and the reasons, and points to the process files for the rule text, instead of restating it.
- Stop hooks that ask to push fire while a role is mid-stage; the lead declines them each time because pushes happen at stage boundaries.
