# issues-1349-1710-rh8306

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issues #1349, #1710 |
| Pull request | #2459 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH8306 on the summary of an indexer | A, judged exactly like a property | Yes |
| 2 | output question | The title and message, now that indexers are reported | A, "Property or indexer summary must …" for both | Yes |
| 3 | output question | A partial property or indexer with a summary on both parts | A, each part is judged on its own | Yes |

## Cost

- Stops: one batch of three output questions, asked before the full spec draft. The run moved to a second session while it waited, so the batch was posted twice.
- Repair rounds: none. Spec checker, auditor, and validator passed at the first try.
- Roles spawned more than once: the spec author, three times: the shape question, the full draft, and the correction of two sentences the skeptic found.
- Most expensive: the auditor, the skeptic, and the full spec draft, each with a context growth above 120 thousand tokens for a change of one analyzer. The validator's run took most of the wall-clock time.

## Usage

The first spec-author spawn, the one that ended with the shape question, and the lead's work up to it ran in another session. They are missing from the table.

Session `2b5958d0-3f56-5707-b7ed-a74c54664eb6`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 11 | 26 | 52 | 15.544 | 655 | 3.307.521 | 124.112 | 0 | 124.112 | 72.389 | 96.003 | 0:03:08 |
| spec-author | 1 | a36096a29707798f2 | Spec author full draft | large | medium | 1 | 10 | 20 | 19.295 | 3.532 | 738.892 | 129.790 | 129.790 | 0 | 15.658 | 121.036 | 0:06:28 |
| skeptic | 1 | ac9fd4194b5a89b89 | Skeptic on RH8306 draft | large | high | 1 | 10 | 20 | 19.225 | 6.297 | 848.217 | 130.680 | 130.680 | 0 | 15.140 | 121.984 | 0:05:00 |
| spec-author | 2 | a9147879b6b7975f8 | Spec author amendment | large | medium | 1 | 6 | 12 | 4.601 | 1.264 | 244.824 | 58.221 | 58.221 | 0 | 15.758 | 49.367 | 0:03:43 |
| test-implementer | 1 | a86d6d9df4a6dec6b | Tests for RH8306 | large | medium | 1 | 8 | 16 | 16.723 | 2.585 | 459.763 | 96.117 | 96.117 | 0 | 15.606 | 87.417 | 0:04:26 |
| implementer | 1 | a2297f5725e668403 | Implement RH8306 change | large | medium | 1 | 9 | 18 | 6.928 | 692 | 401.206 | 68.236 | 68.236 | 0 | 15.603 | 59.536 | 0:04:30 |
| cleaner | 1 | a22433c8c3af0b9f7 | Clean RH8306 change | medium | low | 1 | 5 | 10 | 1.817 | 203 | 115.133 | 26.183 | 26.183 | 0 | 15.563 | 17.525 | 0:01:29 |
| spec-checker | 1 | a8204860ce72607df | Spec check RH8306 | medium | medium | 1 | 9 | 18 | 8.111 | 3.323 | 499.833 | 99.485 | 99.485 | 0 | 15.053 | 90.877 | 0:04:21 |
| auditor | 1 | aa8a6501fc073bb81 | Audit RH8306 change | large | high | 1 | 9 | 18 | 13.863 | 3.247 | 730.677 | 153.000 | 153.000 | 0 | 15.109 | 144.333 | 0:02:22 |
| validator | 1 | a87be17bfa2d827aa | Validate RH8306 tree | small | low | 1 | 14 | 28 | 6.499 | 1.182 | 295.289 | 60.282 | 60.282 | 0 | 15.027 | 17.134 | 0:22:53 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 78 | 156 | 96.179 | 18.272 | 6.731.100 | 760.156 | 636.044 | 124.112 |
| medium | 14 | 28 | 9.928 | 3.526 | 614.966 | 125.668 | 125.668 | 0 |
| small | 14 | 28 | 6.499 | 1.182 | 295.289 | 60.282 | 60.282 | 0 |
| **Total** | 106 | 212 | 112.606 | 22.980 | 7.641.355 | 946.106 | 821.994 | 124.112 |

## Time

Spawn durations are in the `Duration` column above. The first spec-author spawn ran in another session, so neither that column nor the timing log holds it.

Timing log:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| spec author | – | – | 2 Architecture; 277 s |
| skeptic | – | 1 Analyzer; 59 s | – |
| test implementer | – | 1 Analyzer; 63 s | 1 Architecture; 73 s |
| implementer | – | 3 Analyzer; 123 s | 1 Architecture; 82 s |
| cleaner | 1, 62 s | 1 Analyzer; 7 s | – |
| spec checker | – | – | 1 Architecture; 148 s |
| validator | 1, 56 s | 1 SelfHosting; 102 s | 1 Analyzer, 1 Formatter, 1 Core, 1 Cli, 1 Architecture, 1 Tooling, 1 Playground; 1184 s |

## Decisions taken

6. Two concern how the first spec author was started, because the first session did not offer the role definitions at that time. Two correct spec wording. One accepts the change doc. One drops a goal of #1349 that contradicted the issue's own first instance and answer 1A; the pull request states it. One cleanup went to the deferred register.

## Suggestions

- The full architecture tests ran six times (695 s) on a change of one analyzer. The spec author's correction of two sentences alone cost 127 s. A focused run of the tests that read the changed documents would do between the validator's runs.
