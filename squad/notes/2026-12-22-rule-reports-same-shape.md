# rule-reports-same-shape

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2130 |
| Pull request | #2437 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked.

## Cost

No stops, one repair round. Docs lane: the skeptic, test implementer, implementer, cleaner, and auditor did not run, as the lane states. The validator did not run, because the diff is build-free and touches no rule page; no issue manager, because no candidate became an issue. The spec author ran three times: the first draft, an adjacent correction of SHARED-ATTR-005 (fresh, because the first agent was large), and the repair round. The spec checker ran twice, the second time after the repair. The first draft was the most expensive spawn: it verified nine rationales against the rule specs and on fixtures.

The repair round fixed five statements in three rationales, each a boundary the draft stated too broadly (FMT-BREAK-016, FMT-BREAK-024, FMT-BREAK-027).

## Usage

Session `be3a0926-f580-5690-a673-f07135f4290f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 18 | 33 | 15.784 | 1.415 | 2.418.983 | 136.932 | 0 | 136.932 | 70.288 | 103.937 | 0:02:32 |
| spec-author | 1 | a0697138767565574 | Spec author for #2130 | large | medium | 1 | 13 | 26 | 27.792 | 10.132 | 1.524.191 | 185.028 | 185.028 | 0 | 15.680 | 175.192 | 0:10:53 |
| spec-author | 2 | a15ff7a19152a3103 | Correct SHARED-ATTR-005 rationale | large | medium | 1 | 7 | 14 | 8.063 | 2.030 | 265.377 | 55.858 | 55.858 | 0 | 15.921 | 46.841 | 0:04:07 |
| spec-checker | 1 | af69bdab77fcfef6f | Spec checker for #2130 | medium | medium | 1 | 11 | 22 | 16.853 | 10.398 | 705.780 | 106.600 | 106.600 | 0 | 15.322 | 97.723 | 0:04:00 |
| spec-author | 3 | a03e2cb01ee8179bf | Repair round 1 for #2130 | large | medium | 1 | 9 | 18 | 14.093 | 5.015 | 634.973 | 113.037 | 113.037 | 0 | 15.985 | 103.956 | 0:06:09 |
| spec-checker | 2 | a36e327ad4daba71f | Second spec check for #2130 | medium | medium | 1 | 16 | 32 | 14.978 | 6.462 | 837.162 | 84.342 | 84.342 | 0 | 15.346 | 68.998 | 0:08:25 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 47 | 91 | 65.732 | 18.592 | 4.843.524 | 490.855 | 353.923 | 136.932 |
| medium | 27 | 54 | 31.831 | 16.860 | 1.542.942 | 190.942 | 190.942 | 0 |
| **Total** | 74 | 145 | 97.563 | 35.452 | 6.386.466 | 681.797 | 544.865 | 136.932 |

## Time

Spawn durations from the `Duration` column above: spec author 10:53, 4:07, and 6:09; spec checker 4:00 and 8:25.

Timing log:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| spec author | – | 1 Architecture, 13 s | 3 Architecture, 315 s |
| spec checker | – | – | 1 Architecture, 101 s |

## Decisions taken

4. Two adjacent text corrections were taken in: FMT-BREAK-069, which made the same claim, and SHARED-ATTR-005, whose rationale contradicted the formatter. The rationales describe the rules' reports in words instead of citing their requirement IDs. Two gaps of RH5111 on nested assignments went to the deferred register as one entry.

## Suggestions

- A rationale that restates what a rule reports copies the rule's spec and can drift from it; all five findings were in such restatements. A short pointer to the rule's requirement, as FMT-BREAK-018 has for RH5308, would leave nothing to go stale.
