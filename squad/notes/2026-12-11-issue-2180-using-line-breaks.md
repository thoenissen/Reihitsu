# issue-2180-using-line-breaks

| | |
|---|---|
| Date | 2026-12-11 |
| Run | issue #2180 |
| Pull request | #2246 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape, first batch) | Should an extern alias, a using directive, or a file attribute list that shares a line with the directive in front of it start its own line? | A — each starts its own line; a comment behind a directive stays on its line | yes |

## Cost

- One stop: the shape question, asked after the skeptic and before the full spec draft.
- One repair round, after the first audit: a weak comment test (PR-introduced) and a wrong spec citation (same requirement). The second audit passed.
- Lane widened from bug fix to behavior change: the spec author found that the new requirement adds behavior, so a change doc was required. The skeptic did not run a second time on the spec diff, because it had already enumerated the class the spec states.
- The cleaner was spawned twice in its stage. The first pass was given a comment-only item in addition to its job, did only that item, and ran neither the formatter nor the Release build.
- The most expensive spawns were the skeptic, the test implementer, and the first audit, at about 130–160 thousand context growth each.

## Usage

Session `23a41b70-315e-5731-a5da-5cf61053dd81`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 70 | 174 | 23.891 | 3.350 | 8.240.997 | 126.211 | 0 | 126.211 | 52.773 | 105.751 |
| skeptic | 1 | a7a257b0939b1b655 | Skeptic premise check #2180 | large | high | 1 | 51 | 102 | 41.671 | 20.008 | 4.388.047 | 141.527 | 141.527 | 0 | 12.978 | 128.551 |
| spec-author | 1 | a6132df453be1ce10 | Spec clarification #2180 | large | medium | 2 | 33 | 68 | 23.632 | 8.603 | 2.136.196 | 90.414 | 90.414 | 0 | 13.598 | 83.274 |
| test-implementer | 1 | ad58d0e3ee00ca625 | Tests for #2180 | large | medium | 1 | 49 | 98 | 36.391 | 10.857 | 4.729.433 | 137.255 | 137.255 | 0 | 13.523 | 130.192 |
| implementer | 1 | ad9cc3976e4ad879c | Implement #2180 | large | medium | 1 | 20 | 40 | 13.290 | 3.060 | 855.518 | 118.252 | 118.252 | 0 | 13.468 | 55.804 |
| cleaner | 1 | a4523b8accd5f7851 | Clean #2180 | medium | low | 1 | 4 | 8 | 1.340 | 0 | 53.330 | 11.032 | 11.032 | 0 | 13.524 | 3.967 |
| cleaner | 2 | a96337c68cedf1ae6 | Full clean pass #2180 | medium | low | 1 | 5 | 10 | 1.264 | 0 | 69.744 | 11.090 | 11.090 | 0 | 13.503 | 4.046 |
| spec-author | 2 | a89d0484982b12c7e | Architecture doc row #2180 | large | medium | 1 | 14 | 28 | 5.035 | 874 | 396.730 | 33.822 | 33.822 | 0 | 13.574 | 26.063 |
| spec-checker | 1 | a811f7e273e122d3d | Spec check #2180 | medium | medium | 1 | 8 | 16 | 3.294 | 351 | 221.407 | 36.453 | 36.453 | 0 | 12.959 | 29.493 |
| auditor | 1 | a802edcc887603bb9 | Audit #2180 | large | high | 1 | 47 | 94 | 39.800 | 23.272 | 4.972.004 | 165.625 | 165.625 | 0 | 13.016 | 158.605 |
| test-implementer | 2 | ab8237d14a227e117 | Repair test finding #2180 | large | medium | 1 | 14 | 28 | 8.318 | 1.827 | 487.280 | 41.417 | 41.417 | 0 | 13.489 | 34.388 |
| spec-author | 3 | a73811f5e8edc8345 | Repair spec citation #2180 | large | medium | 2 | 12 | 24 | 7.270 | 2.233 | 356.763 | 36.030 | 36.030 | 0 | 13.489 | 28.999 |
| cleaner | 3 | ad9eb821d50692331 | Clean repair round #2180 | medium | low | 1 | 5 | 10 | 1.075 | 0 | 62.061 | 17.004 | 17.004 | 0 | 13.516 | 3.490 |
| spec-checker | 2 | a3c2b71ccf2cced8a | Spec check repair #2180 | medium | medium | 1 | 6 | 12 | 2.213 | 57 | 99.406 | 28.097 | 28.097 | 0 | 13.015 | 15.084 |
| auditor | 2 | ac100baa86eb269ca | Audit repair #2180 | large | high | 1 | 18 | 36 | 12.188 | 4.897 | 887.608 | 73.586 | 73.586 | 0 | 13.102 | 60.486 |
| validator | 1 | a14e29646e3b4f97c | Validate #2180 | small | low | 2 | 10 | 20 | 3.510 | 378 | 149.719 | 35.402 | 35.402 | 0 | 13.007 | 9.986 |
| issue-manager | 1 | a26d233d175807967 | File follow-ups #2180 | medium | medium | 1 | 7 | 14 | 5.643 | 878 | 169.693 | 34.150 | 34.150 | 0 | 13.032 | 26.472 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 328 | 692 | 211.486 | 78.981 | 27.450.576 | 964.139 | 837.928 | 126.211 |
| medium | 35 | 70 | 14.829 | 1.286 | 675.641 | 137.826 | 137.826 | 0 |
| small | 10 | 20 | 3.510 | 378 | 149.719 | 35.402 | 35.402 | 0 |
| **Total** | 373 | 782 | 229.825 | 80.645 | 28.275.936 | 1.137.367 | 1.011.156 | 126.211 |

## Decisions taken

Seven, recorded in the run's lead file:
- drop the stacked-`using`-statements goal of the `agent-filed` issue, because it contradicts FMT-INDENT-004 (now follow-up #2250);
- give the line start to the line-break phase rather than the using phase, so the using-ordering code fixes keep their output;
- widen the lane;
- skip a second skeptic pass;
- no output batch before the test implementer;
- route the doc gaps;
- the PR link.

The maintainer may want to see the first decision.

## Suggestions

- When the lead hands the cleaner an extra item, the cleaner may treat it as its whole job. The cleaner's role file could say that an extra item never replaces formatting and the Release build.
- Running the skeptic before the spec author in the bug-fix lane, and then widening to behavior change, left the skeptic's spec-diff check implicit. The lane rules could say whether a widening after the skeptic re-runs it.
