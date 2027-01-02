# copyright-header-filled-in

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #2516 |
| Pull request | #2526 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Is a header that is not only comments once filled in an error? | A: error | yes |
| 2 | output question | Is a header accepted that is a comment only once filled in? | A: accepted | yes |
| 3 | output question | Which forms may the filled-in header have? | A: today's two forms | yes |
| 4 | output question | Is a header with a directive or code between its comments an error, also where it works today? | A: error | yes |
| 5 | output question | When is a placeholder inside a value filled in? | A: always, whatever the order of the settings | yes |
| 6 | output question | Is a placeholder filled in that forms only once another one is filled in? | A: no | yes |

With the last answer the maintainer asked for no further questions and to take the recommendation for everything. Two later output questions were decided that way: the name of a placeholder holds no brace, and a missing setting is reported only for the names reported today.

## Cost

Four stops, each a batch of output questions, and two repair rounds. Lane: behavior change; no role skipped except the issue manager, because no candidate passed the follow-up filter.

- Question 4 was asked because question 1 showed only configurations that do not compile today. The spec author had not run a header with a directive that compiles.
- Round 1: the spec checker found that a test pinned how nested placeholders are filled in, which no requirement stated, and that one requirement held two decisions. This led to questions 5 and 6.
- Round 2: the auditor found that the definition of a placeholder's name written in round 1 made an older sentence of RH0001-006 false. Only specs, tests, and a comment changed.
- The spec author ran five times, the test implementer, cleaner, and spec checker three times each, the implementer and the auditor twice.
- No validator failure.

## Usage

Session `11d7388e-027b-5278-b331-ec0de55c14dc`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 67 | 132 | 45.567 | 4.054 | 12.599.733 | 215.875 | 0 | 215.875 | 64.756 | 193.431 | 0:11:05 |
| spec-author | 1 | a699d2d93c06de5ed | Spec author for #2516 | large | medium | 2 | 18 | 38 | 26.763 | 8.728 | 1.588.017 | 238.560 | 238.560 | 0 | 15.612 | 117.584 | 0:09:00 |
| skeptic | 1 | af6756d3af1b1a1ad | Skeptic for #2516 | large | high | 1 | 12 | 24 | 26.013 | 12.298 | 1.088.555 | 155.033 | 155.033 | 0 | 15.229 | 139.806 | 0:04:38 |
| spec-author | 2 | a33056d768493edc8 | Amend the draft for #2516 | large | medium | 1 | 9 | 18 | 13.472 | 3.507 | 534.873 | 92.503 | 92.503 | 0 | 16.120 | 83.287 | 0:06:41 |
| test-implementer | 1 | abff82659543ca7b7 | Tests for #2516 | large | medium | 1 | 15 | 30 | 26.904 | 7.055 | 1.460.186 | 159.103 | 159.103 | 0 | 15.772 | 149.175 | 0:07:43 |
| implementer | 1 | ac3e173c12c600aca | Implement #2516 | large | medium | 1 | 10 | 20 | 12.642 | 3.868 | 613.621 | 93.439 | 93.439 | 0 | 15.798 | 83.485 | 0:05:40 |
| cleaner | 1 | a85fbf7eca182a053 | Clean #2516 | medium | low | 1 | 6 | 12 | 1.692 | 183 | 132.415 | 32.460 | 32.460 | 0 | 15.692 | 16.770 | 0:01:38 |
| spec-checker | 1 | a75fe85c4547a0ede | Spec check for #2516 | medium | medium | 1 | 10 | 20 | 13.167 | 8.253 | 613.340 | 121.576 | 121.576 | 0 | 15.246 | 106.332 | 0:03:50 |
| spec-author | 3 | a56f8834508c0b03b | Repair round 1 spec #2516 | large | medium | 1 | 10 | 20 | 20.159 | 6.171 | 789.264 | 122.379 | 122.379 | 0 | 16.218 | 113.065 | 0:09:08 |
| spec-author | 4 | af94341a2e617b976 | Add batch 4 answer to spec | large | medium | 1 | 7 | 14 | 12.185 | 3.268 | 332.329 | 77.703 | 77.703 | 0 | 16.198 | 67.349 | 0:07:17 |
| test-implementer | 2 | ab73081523786fb7d | Repair round 1 tests #2516 | large | medium | 1 | 10 | 20 | 22.134 | 5.985 | 758.684 | 117.304 | 117.304 | 0 | 16.259 | 107.951 | 0:07:05 |
| implementer | 2 | a6c796219f706e860 | Repair round 1 code #2516 | large | medium | 1 | 8 | 16 | 8.543 | 1.266 | 387.274 | 73.684 | 73.684 | 0 | 16.133 | 64.454 | 0:05:47 |
| cleaner | 2 | a1401b6b0ea5be5df | Clean repair round 1 | medium | low | 1 | 6 | 12 | 1.545 | 36 | 134.255 | 32.348 | 32.348 | 0 | 15.949 | 16.401 | 0:01:36 |
| spec-checker | 2 | a7c26a26548cce9f9 | Spec check repair round 1 | medium | medium | 1 | 9 | 18 | 10.299 | 6.342 | 521.393 | 101.121 | 101.121 | 0 | 15.588 | 85.535 | 0:03:24 |
| auditor | 1 | a26d5a6200d75e6a0 | Full audit of #2516 | large | high | 1 | 10 | 20 | 19.900 | 10.328 | 958.912 | 169.762 | 169.762 | 0 | 15.683 | 154.081 | 0:04:44 |
| spec-author | 5 | ae48ec8e91fe1b267 | Repair round 2 spec #2516 | large | medium | 1 | 8 | 16 | 11.631 | 2.824 | 514.447 | 110.856 | 110.856 | 0 | 16.225 | 100.475 | 0:05:25 |
| test-implementer | 3 | a32ca3af66ad52685 | Repair round 2 tests #2516 | large | medium | 1 | 10 | 20 | 11.196 | 2.466 | 530.015 | 168.621 | 168.621 | 0 | 16.111 | 80.026 | 0:06:52 |
| cleaner | 3 | a54d0fcca9917af69 | Clean repair round 2 | medium | low | 1 | 7 | 14 | 3.510 | 356 | 186.109 | 33.051 | 33.051 | 0 | 16.095 | 23.861 | 0:03:01 |
| spec-checker | 3 | a86b3854e9a5d28af | Spec check repair round 2 | medium | medium | 1 | 6 | 12 | 5.681 | 2.422 | 215.525 | 74.632 | 74.632 | 0 | 15.588 | 65.489 | 0:03:02 |
| auditor | 2 | a73f712ac9302c950 | Audit repair round 2 | large | high | 1 | 7 | 14 | 8.886 | 2.896 | 322.738 | 97.147 | 97.147 | 0 | 15.715 | 81.434 | 0:01:58 |
| validator | 1 | ac5f0a0ea4ca01318 | Validate #2516 | small | low | 1 | 17 | 34 | 6.082 | 834 | 406.790 | 114.021 | 114.021 | 0 | 15.516 | 21.274 | 0:31:27 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 201 | 402 | 265.995 | 74.714 | 22.478.648 | 1.891.969 | 1.676.094 | 215.875 |
| medium | 44 | 88 | 35.894 | 17.592 | 1.803.037 | 395.188 | 395.188 | 0 |
| small | 17 | 34 | 6.082 | 834 | 406.790 | 114.021 | 114.021 | 0 |
| **Total** | 262 | 524 | 307.971 | 93.140 | 24.688.475 | 2.401.178 | 2.185.303 | 215.875 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, per role:

- spec-author: test runs ArchitectureTests 7 full (787 s).
- test-implementer: test runs Analyzer.Test 8 focused, ArchitectureTests 3 full (865 s).
- implementer: 1 build(s) (47 s); test runs Analyzer.Test 6 focused, Cli.Test 2 focused, Tooling.Test 2 focused, ArchitectureTests 2 full (483 s).
- cleaner: 3 build(s) (197 s); test runs Analyzer.Test 3 focused, ArchitectureTests 1 full (114 s).
- spec-checker: test runs ArchitectureTests 3 full (408 s).
- lead: 1 build(s) (61 s).
- validator: 1 build(s) (62 s); test runs Analyzer.Test 2 full, Formatter.Test 2 full, Core.Test 2 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1737 s).

The skeptic and the auditor logged no run. Two of the test implementer's focused runs came from a throwaway worktree. The validator's first full run was stopped by the time limit of its background command, after three projects, and was started again from the beginning.

## Decisions taken

11. The pull request lists those that change what a user sees.

## Suggestions

- The skeptic saw the nested placeholders in its first pass, with both orders of the settings, and listed them as inputs to test instead of as an output question. A result that depends on the order of JSON settings could be named in `roles/skeptic.md` as one that looks wrong.
- An output question that rejects a class could be required to show a member of the class that works today, or to say that none was found.
- The validator lost about 10 minutes to a background time limit shorter than the default test run, and `scripts/test.sh` runs the projects one after the other. `roles/validator.md` could name the limit to set, and the script could offer one run per project without a build.
