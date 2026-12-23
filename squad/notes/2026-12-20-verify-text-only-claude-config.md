# verify-text-only-claude-config

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2353 |
| Pull request | #2354 |

## Questions to the maintainer

None. The issue is `agent-filed` and nothing visible was in question; every question was decided by the lead.

## Cost

- No stops. Tooling lane (spec author and skeptic skipped).
- One repair round, from the first full audit: Markdown under `.claude/**` (agent and command definitions) carries frontmatter that sets tools and model, so leaving it text, as the issue proposed, kept open the route the issue meant to close. The lead widened the goal to every file under `.claude/**`; an adjacent fix removed the dead `plans/` text prefix and the test fixture's private copy of the process launcher.
- The cleaner ran twice in the first pass: the first spawn stated without running the formatter that `scripts/proof/verify-text-only.cs` is outside its set; a fresh spawn ran it (the formatter skips the file because of its `#:` directive).
- The most expensive part was the validator's full default run (analyzer tests alone 630 s), and the first audit (large tier, high effort).

## Usage

Session `02043c07-126e-510c-97eb-e0553fd34fb0`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 49 | 95 | 18.667 | 3.934 | 6.275.037 | 133.221 | 0 | 133.221 | 68.948 | 101.078 | 0:07:15 |
| test-implementer | 1 | a2e63b4ae4a67c32a | Test implementer for #2353 | large | medium | 1 | 22 | 44 | 18.102 | 5.023 | 1.001.354 | 63.119 | 63.119 | 0 | 15.481 | 53.483 | 0:04:54 |
| implementer | 1 | a1eb51b0a6474542a | Implementer for #2353 | large | medium | 1 | 11 | 22 | 4.889 | 428 | 297.634 | 30.511 | 30.511 | 0 | 15.469 | 21.946 | 0:01:15 |
| cleaner | 1 | ab616973eca5c89a5 | Cleaner for #2353 | medium | low | 1 | 5 | 10 | 1.172 | 0 | 72.496 | 20.149 | 20.149 | 0 | 15.400 | 4.751 | 0:01:05 |
| cleaner | 2 | a6a1c3e7036b6a826 | Cleaner follow-up for #2353 | medium | low | 1 | 4 | 8 | 1.491 | 54 | 59.844 | 12.738 | 12.738 | 0 | 15.538 | 4.106 | 0:01:00 |
| spec-checker | 1 | ae7812aa07060fe62 | Spec checker for #2353 | medium | medium | 1 | 5 | 10 | 2.048 | 123 | 86.765 | 18.410 | 18.410 | 0 | 14.852 | 10.004 | 0:00:27 |
| auditor | 1 | ac76480fc8394fafb | Auditor for #2353 | large | high | 1 | 27 | 54 | 24.647 | 14.537 | 1.860.164 | 105.332 | 105.332 | 0 | 14.941 | 96.834 | 0:03:44 |
| test-implementer | 2 | a6ff2c6ac7553b09b | Test implementer repair #2353 | large | medium | 1 | 13 | 26 | 10.884 | 1.487 | 480.718 | 46.070 | 46.070 | 0 | 15.470 | 36.445 | 0:03:34 |
| implementer | 2 | a356b6900c8a58486 | Implementer repair #2353 | large | medium | 1 | 12 | 24 | 5.697 | 436 | 348.539 | 31.592 | 31.592 | 0 | 15.455 | 23.041 | 0:02:44 |
| cleaner | 3 | af366f85724fc3eed | Cleaner repair #2353 | medium | low | 1 | 4 | 8 | 1.206 | 0 | 52.669 | 19.453 | 19.453 | 0 | 15.472 | 3.983 | 0:01:00 |
| spec-checker | 2 | a3f0f96bcc8d8f4ab | Spec checker repair #2353 | medium | medium | 1 | 6 | 12 | 2.390 | 87 | 135.778 | 27.173 | 27.173 | 0 | 14.913 | 18.706 | 0:00:30 |
| auditor | 2 | a8c6539eeb6add298 | Auditor repair #2353 | large | high | 1 | 13 | 26 | 12.590 | 4.594 | 568.185 | 71.581 | 71.581 | 0 | 15.063 | 62.961 | 0:01:49 |
| validator | 1 | a19e1a32675b39e21 | Validator for #2353 | small | low | 1 | 12 | 24 | 3.847 | 519 | 230.825 | 53.283 | 53.283 | 0 | 14.894 | 13.278 | 0:17:09 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 147 | 291 | 95.476 | 30.439 | 10.831.631 | 481.426 | 348.205 | 133.221 |
| medium | 24 | 48 | 8.307 | 264 | 407.552 | 97.923 | 97.923 | 0 |
| small | 12 | 24 | 3.847 | 519 | 230.825 | 53.283 | 53.283 | 0 |
| **Total** | 183 | 363 | 107.630 | 31.222 | 11.470.008 | 632.632 | 499.411 | 133.221 |

## Time

Spawn durations (from `Duration` above): test implementer 4:54 and 3:34; implementer 1:15 and 2:44; cleaner 1:05, 1:00, 1:00; spec checker 0:27 and 0:30; auditor 3:44 and 1:49; validator 17:09; lead 7:15.

From the timing log:

- Builds (Release): cleaner 4 (170 s), lead 2 (80 s), validator 1 (42 s).
- Tooling tests: 9 focused runs (test implementer 3, implementer 3, cleaner 3; 75 s), 6 full runs (test implementer 2, implementer 2 in Debug, validator 1, plus one test-implementer run that failed to start; 152 s).
- Architecture tests: 4 full runs (test implementer 2, implementer 1, validator 1; 305 s).
- Validator's default run: analyzer 630 s, formatter 92 s, CLI 64 s, Core 6 s, Playground 8 s; self-hosting line-count rows 64 s.

## Decisions taken

8. The ones worth the maintainer's eye: widening the issue's goal so that Markdown under `.claude/**` is behavioral too (the issue proposed keeping it text), and accepting that a `.claude/**` Markdown edit next to a comment-only C# edit under `src/` now gets "no lane" from the lane check instead of `tooling`.

## Suggestions

- The implementer used `git stash` in the shared tree to show the tests failing before its change in the repair round; no other role ran at the time, so nothing collided, but the rule in `squad/README.md` forbids it. The role file could name the alternative for a before/after check (a worktree at the previous commit).
- The first cleaner wrote an unchecked claim about the formatter's file set as fact. The cleaner's handover could require the `scripts/format.sh` result line for every changed C# file.
