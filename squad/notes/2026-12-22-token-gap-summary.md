# token-gap-summary

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #1641 |
| Pull request | #2424 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked.

## Cost

No stops and no repair rounds; no role spawned more than once. Docs lane: the skeptic, test implementer, implementer, cleaner, and auditor did not run, as the lane states, and no issue manager, because no candidate became an issue. The spec author was the most expensive spawn: it read every caller of the helper and ran the formatter on one fixture per construct. The validator's full run took most of the wall-clock time, for a diff of one documentation comment.

## Usage

Session `4c906826-b58a-524c-bf72-25aaf52c5283`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 4 | 13 | 24 | 7.253 | 714 | 1.579.670 | 125.708 | 0 | 125.708 | 64.141 | 92.365 | 0:03:20 |
| spec-author | 1 | a340ce1f391f71020 | Spec author for #1641 | large | medium | 1 | 13 | 26 | 15.810 | 3.206 | 1.313.939 | 161.208 | 161.208 | 0 | 15.596 | 145.614 | 0:06:29 |
| spec-checker | 1 | ad6c5a98ee4b5399f | Spec checker for #1641 | medium | medium | 1 | 8 | 16 | 6.704 | 3.237 | 282.767 | 63.354 | 63.354 | 0 | 15.066 | 48.290 | 0:01:00 |
| validator | 1 | a3e64d1e83febf027 | Validate final tree for #1641 | small | low | 1 | 9 | 18 | 3.347 | 400 | 148.540 | 47.347 | 47.347 | 0 | 15.042 | 10.196 | 0:14:11 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 26 | 50 | 23.063 | 3.920 | 2.893.609 | 286.916 | 161.208 | 125.708 |
| medium | 8 | 16 | 6.704 | 3.237 | 282.767 | 63.354 | 63.354 | 0 |
| small | 9 | 18 | 3.347 | 400 | 148.540 | 47.347 | 47.347 | 0 |
| **Total** | 43 | 84 | 33.114 | 7.557 | 3.324.916 | 397.617 | 271.909 | 125.708 |

## Time

Spawn durations from the `Duration` column above: spec author 6:29, spec checker 1:00, validator 14:11.

Timing log:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| spec author | 1, 48 s | – | 1 Architecture, 107 s |
| validator | 1, 52 s | – | 7 projects once each, 767 s |

## Decisions taken

2. The summary does not list which constructs use which test, although the issue asks for it, because the list would repeat the construct specs and go stale. The follow-up candidate went to the deferred register instead of the tracker: it damages no code and no corpus file holds the shape.

## Suggestions

_None._
