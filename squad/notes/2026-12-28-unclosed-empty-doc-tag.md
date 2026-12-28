# unclosed-empty-doc-tag

| | |
|---|---|
| Date | 2026-12-28 |
| Run | issue #2529 |
| Pull request | #2530 |

## Questions to the maintainer

_None._

## Cost

No stops. One repair round, for a spec checker finding: one stray requirement ID in a non-goal. No validator failure.

Spawned more than once: the spec author three times (the first draft's boundary still lost text when a `>` stands later in the prose, which the skeptic found; then the repair round), the test implementer and the implementer twice each (an adjacent fix the implementer found in the changed helper), and the spec checker twice (the repair).

The most expensive spawns were the skeptic, the test implementer, and the auditor. No role of the bug-fix lane was skipped; the cleaner did not run again after the repair round, which changed one line of Markdown.

## Usage

Session `1953ec74-4202-5801-9486-0466a1438f6c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 36 | 68 | 19.657 | 1.820 | 6.711.286 | 193.288 | 0 | 193.288 | 70.683 | 164.128 | 0:06:46 |
| spec-author | 1 | a0508b9096af1866d | Spec clarification for #2529 | large | medium | 1 | 12 | 24 | 19.265 | 6.346 | 1.033.521 | 130.176 | 130.176 | 0 | 15.650 | 120.370 | 0:06:30 |
| skeptic | 1 | ab2b864409e340f17 | Premise check for #2529 | large | high | 1 | 14 | 28 | 27.226 | 9.034 | 1.279.015 | 159.977 | 159.977 | 0 | 15.115 | 144.864 | 0:05:55 |
| spec-author | 2 | a746ffb9f0af2a441 | Amend SHARED-DOC-029 boundary | large | medium | 1 | 8 | 16 | 14.209 | 3.226 | 428.597 | 91.050 | 91.050 | 0 | 15.766 | 75.286 | 0:04:55 |
| test-implementer | 1 | aeb1772bcc5f7a467 | Tests for #2529 | large | medium | 1 | 18 | 36 | 24.828 | 5.216 | 1.697.536 | 145.734 | 145.734 | 0 | 15.623 | 135.955 | 0:11:59 |
| implementer | 1 | ab2d2a3446626711b | Implement #2529 | large | medium | 1 | 6 | 12 | 6.658 | 1.768 | 221.285 | 69.795 | 69.795 | 0 | 15.574 | 60.065 | 0:04:03 |
| test-implementer | 2 | afd1e824e3f5401a8 | Tests for the adjacent fix | large | medium | 1 | 13 | 26 | 15.332 | 3.354 | 1.082.688 | 133.277 | 133.277 | 0 | 15.712 | 124.471 | 0:06:13 |
| implementer | 2 | acfd7ee312471150f | Implement the adjacent fix | large | medium | 1 | 5 | 10 | 3.753 | 532 | 155.253 | 50.601 | 50.601 | 0 | 15.624 | 40.821 | 0:03:28 |
| cleaner | 1 | a73282269f0504443 | Clean #2529 changes | medium | low | 1 | 7 | 14 | 2.184 | 285 | 150.048 | 30.442 | 30.442 | 0 | 15.563 | 14.881 | 0:01:35 |
| spec-checker | 1 | a641b6e514bb7ed34 | Spec check for #2529 | medium | medium | 1 | 7 | 14 | 8.353 | 4.755 | 288.940 | 83.778 | 83.778 | 0 | 15.109 | 68.671 | 0:02:51 |
| spec-author | 3 | a873f1264d6d5aae2 | Repair non-goal pointer | large | medium | 1 | 4 | 8 | 1.497 | 110 | 71.687 | 29.313 | 29.313 | 0 | 15.537 | 13.778 | 0:02:12 |
| spec-checker | 2 | acc9bf27e32e6ab26 | Re-check spec repair | medium | medium | 1 | 4 | 8 | 1.710 | 262 | 70.844 | 23.374 | 23.374 | 0 | 15.090 | 14.729 | 0:02:19 |
| auditor | 1 | afc754285718e69aa | Audit #2529 | large | high | 2 | 11 | 22 | 17.093 | 6.908 | 1.036.346 | 166.282 | 166.282 | 0 | 15.240 | 157.484 | 0:02:17 |
| validator | 1 | a73ff73de86fdbd01 | Validate #2529 | small | low | 2 | 10 | 20 | 4.363 | 258 | 190.375 | 79.622 | 79.622 | 0 | 15.092 | 17.850 | 0:19:43 |
| issue-manager | 1 | a988fc8110f544b79 | File the RH8309 follow-up | medium | medium | 1 | 10 | 20 | 4.998 | 810 | 353.185 | 56.881 | 56.881 | 0 | 15.016 | 47.248 | 0:00:39 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 127 | 250 | 149.518 | 38.314 | 13.717.214 | 1.169.493 | 976.205 | 193.288 |
| medium | 28 | 56 | 17.245 | 6.112 | 863.017 | 194.475 | 194.475 | 0 |
| small | 10 | 20 | 4.363 | 258 | 190.375 | 79.622 | 79.622 | 0 |
| **Total** | 165 | 326 | 171.126 | 44.684 | 14.770.606 | 1.443.590 | 1.250.302 | 193.288 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 3 full (368 s).
- test-implementer: test runs Analyzer.Test 11 focused, ArchitectureTests 3 full (715 s).
- implementer: test runs Analyzer.Test 4 focused, ArchitectureTests 2 full (352 s).
- cleaner: 1 build (56 s); test runs Analyzer.Test 1 focused (22 s).
- spec-checker: test runs ArchitectureTests 2 full (247 s).
- validator: 1 build (59 s); test runs SelfHosting.Test 1 focused, Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full (1288 s).

The skeptic, the auditor, and the lead logged no run. The validator ran the line-count rows next to the default set, so its sum is longer than its wall-clock time.

## Decisions taken

9. The ones that shape the change: the fix is withheld whenever the parser repaired one of the element's own tags, also when no text would be lost; the missing `>` of an end tag is included; an unclosed start tag directly in front of `*/` is taken in as an adjacent fix; the RH8309 defect is a follow-up.

## Suggestions

- Most of the run's test time was one full `ArchitectureTests` run per spawn, also for a spec edit that removed one ID. A role file could name the filter for the spec-structure tests, since the validator runs the whole project anyway.
- The adjacent fix cost two more spawns for two production lines. The skeptic listed neighbouring shapes, but not the `*/` that ends the comment directly behind a start tag; the failure-class catalog could name it as a position to vary for documentation elements.
