# change-doc-work-pointers

| | |
|---|---|
| Date | 2026-12-10 |
| Run | issue #1772 |
| Pull request | #2215 |

## Questions to the maintainer

None.

## Cost

No stops, no repair rounds. The spec author ran twice: once for the issue's text, once for the skeptic's findings (one missed pointer without the literal `sdd/work/` string, two wrong question counts, a missing scope sentence). The skeptic was the most expensive spawn, because it re-read four deleted handovers through `gh api` to check each restored fact. The claim was docs; the lane check widened it to behavior-change because every path under `sdd/changes/**` counts as a change doc, although the diff is text-only (text-only proof PASS). Test implementer, implementer, cleaner, auditor, and validator were skipped, with the reasons recorded: no compiled file changed.

## Usage

Session `cab42c86-b240-5e8c-8ade-62885b4d9901`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 27 | 61 | 11.506 | 2.360 | 2.374.038 | 80.612 | 0 | 80.612 | 52.314 | 58.254 |
| spec-author | 1 | ad16cc5721c51da38 | Spec author for #1772 | large | medium | 1 | 25 | 50 | 13.511 | 4.056 | 964.658 | 57.641 | 57.641 | 0 | 13.446 | 49.952 |
| skeptic | 1 | a22e0c0a68cebcabe | Skeptic for #1772 | large | high | 1 | 34 | 68 | 24.694 | 11.541 | 2.217.016 | 98.096 | 98.096 | 0 | 13.103 | 90.933 |
| spec-author | 2 | ae18ba45ae273bf8b | Spec author follow-up #1772 | large | medium | 1 | 17 | 34 | 10.033 | 2.311 | 759.047 | 66.150 | 66.150 | 0 | 13.729 | 58.821 |
| spec-checker | 1 | ac7cc177e3e9a4cb8 | Spec checker for #1772 | medium | medium | 1 | 8 | 16 | 2.739 | 248 | 182.296 | 26.994 | 26.994 | 0 | 13.052 | 19.883 |
| issue-manager | 1 | ae0df4611fe584899 | Issue manager for #1772 | medium | medium | 1 | 7 | 14 | 3.209 | 88 | 169.236 | 29.081 | 29.081 | 0 | 12.897 | 22.102 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 103 | 213 | 59.744 | 20.268 | 6.314.759 | 302.499 | 221.887 | 80.612 |
| medium | 15 | 30 | 5.948 | 336 | 351.532 | 56.075 | 56.075 | 0 |
| **Total** | 118 | 243 | 65.692 | 20.604 | 6.666.291 | 358.574 | 277.962 | 80.612 |

## Decisions taken

Five: the three extra `sdd/work/` pointers taken in as an adjacent fix; the lane widening; the roles the widened lane skipped for a text-only diff; the skeptic's missed "handover 05" pointer taken in, with the issue's grep goal restated as "no pointer to a deleted work file"; the skeptic's wording findings accepted. The maintainer may want to see the third: skipping the auditor and validator in the behavior-change lane rests on the text-only proof.

## Suggestions

- A text-only correction of an existing change doc has no lane short of behavior-change, which runs roles that have nothing to do (filed as #2218).
- Pointers to a run's working folder enter change docs in forms a literal `sdd/work/` grep misses ("handover 05", "the run's lead note"); a check before the folder is deleted would catch them at the source (filed as #2219).
