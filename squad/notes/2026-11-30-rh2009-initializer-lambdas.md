# rh2009-initializer-lambdas

| | |
|---|---|
| Date | 2026-11-30 |
| Run | issue #1916 |
| Pull request | #2043 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | How is a lambda in a field, property, or event initializer judged: like a property's expression body on the member name, on its own at `=>`, or not at all? | A — like a property's expression body, on the member's name | yes |
| 2 | output question (shape) | Are lambdas in constructor initializers, primary-constructor base arguments, and top-level statements judged too? | A — no, they stay unjudged | yes |
| 3 | output question | One judgment per variable or one summed judgment per declaration (`Up = …, Down = …`)? | A — per variable | yes |

The maintainer also asked, with the answer to 1 and 2, for a follow-up: a Playground visualizer of the complexity counting (filed as #2047).

## Cost

Two stops for output questions (the shape batch, then the pre-test batch with one question). No repair rounds; the audit passed with a comment-only finding, fixed by the cleaner and proven text-only. The spec author ran three times: shape question, full draft (fresh, because the first agent's cache was cold above the growth threshold), and the amendment after the per-variable answer. The expensive spawns were the skeptic, test implementer, and auditor (each about 110–130 thousand tokens of context growth). The issue's agent-filed proposed solution (judge each lambda on its own) was the option the maintainer rejected.

## Usage

Session `68db5b8d-7de0-566c-8612-90c10b5af296`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 61 | 146 | 25.738 | 1.862 | 7.106.685 | 128.138 | 0 | 128.138 | 52.894 | 105.003 |
| spec-author | 1 | a8ae9843dda4c2ce7 | Spec author for #1916 | large | medium | 1 | 16 | 32 | 19.265 | 10.836 | 860.891 | 80.752 | 80.752 | 0 | 13.763 | 73.388 |
| spec-author | 2 | ad9b99b71f7d84b47 | Spec author full draft #1916 | large | medium | 1 | 35 | 70 | 35.211 | 12.704 | 2.517.736 | 106.543 | 106.543 | 0 | 13.897 | 99.045 |
| skeptic | 1 | ad7eb2f6ce9f11412 | Skeptic for #1916 spec diff | large | high | 1 | 35 | 70 | 36.946 | 18.723 | 2.848.307 | 117.982 | 117.982 | 0 | 13.390 | 110.531 |
| spec-author | 3 | a6121665d8ccb1246 | Spec amendment #1916 | large | medium | 1 | 16 | 32 | 9.570 | 1.131 | 601.536 | 44.811 | 44.811 | 0 | 13.974 | 37.236 |
| test-implementer | 1 | ad43eb2681d77dd1e | Test implementer #1916 | large | medium | 1 | 39 | 78 | 38.592 | 11.675 | 2.975.409 | 117.388 | 117.388 | 0 | 13.821 | 109.968 |
| implementer | 1 | a96f22feedfb7f43f | Implementer #1916 | large | medium | 1 | 16 | 32 | 8.889 | 1.218 | 669.505 | 54.371 | 54.371 | 0 | 13.807 | 46.962 |
| cleaner | 1 | af41a4785fdaad9e7 | Cleaner #1916 | medium | low | 1 | 5 | 10 | 1.138 | 0 | 68.952 | 19.132 | 19.132 | 0 | 13.696 | 5.438 |
| spec-checker | 1 | ae4d690e571352e23 | Spec checker #1916 | medium | medium | 1 | 6 | 12 | 2.440 | 196 | 130.747 | 40.118 | 40.118 | 0 | 13.310 | 26.810 |
| auditor | 1 | aa5fd62dafc9e50db | Auditor #1916 | large | high | 1 | 33 | 66 | 28.252 | 15.762 | 2.831.484 | 136.057 | 136.057 | 0 | 13.380 | 127.972 |
| cleaner | 2 | a373884d8c0c22efd | Cleaner comment fixes #1916 | medium | low | 1 | 5 | 10 | 2.060 | 0 | 87.774 | 17.792 | 17.792 | 0 | 13.744 | 10.448 |
| validator | 1 | a97d7c20399ba1c71 | Validator #1916 | small | low | 1 | 8 | 16 | 3.496 | 541 | 118.876 | 37.213 | 37.213 | 0 | 13.299 | 9.639 |
| issue-manager | 1 | a664e414ad439db44 | Issue manager #1916 follow-ups | medium | medium | 1 | 6 | 12 | 2.393 | 133 | 106.832 | 19.589 | 19.589 | 0 | 13.324 | 11.560 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 251 | 526 | 202.463 | 73.911 | 20.411.553 | 786.042 | 657.904 | 128.138 |
| medium | 22 | 44 | 8.031 | 329 | 394.305 | 96.631 | 96.631 | 0 |
| small | 8 | 16 | 3.496 | 541 | 118.876 | 37.213 | 37.213 | 0 |
| **Total** | 281 | 586 | 213.990 | 74.781 | 20.924.734 | 919.886 | 791.748 | 128.138 |

## Decisions taken

Nine rows; none needs the maintainer's attention. The ones a reviewer may question: the RH2009-007 tests live in a new test class that repeats six private helpers, because the existing class would exceed RH2111's 3000-line limit; and the initializer selection stays in the RH2009 analyzer rather than moving into `MemberBodyUtilities`, since only RH2009 judges initializers.

## Suggestions

- `scripts/apply-fix.sh` refuses a rule without a code fix, so the spec author, the skeptic, and the test implementer each wrote or reused a scratch runner to see an analyzer-only rule's diagnostics. An analyzer-only mode (report diagnostics, no fix) would have given the "Before" outputs of the output questions from a real run instead of from reading the registration.
