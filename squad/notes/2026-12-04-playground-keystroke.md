# playground-keystroke

| | |
|---|---|
| Date | 2026-12-04 |
| Run | issue #1950 |
| Pull request | #2089 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: nothing visible was in question.

## Cost

No stop for the maintainer. The skeptic narrowed the issue (goal 2 dropped, "Done when" replaced) on measurements. One repair round: the first audit found one missing test (burst, then Format, then one more input event); the code was correct. The tests could pass vacuously on a burst, so the test implementer built dispatcher-level burst helpers; the most expensive spawns were the skeptic, the test implementer, and the first audit (about 100-120k context growth each). The issue manager's first spawn had no GitHub tools and filed nothing; a second spawn used `gh api` REST and filed both issues. Lane check confirmed bug-fix throughout.

## Usage

Session `4f8da8a5-ee34-5a98-be96-6825ea1bc98b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | medium | medium | 15 | 53 | 142 | 16.673 | 1.467 | 5.505.431 | 102.388 | 0 | 102.388 | 52.129 | 82.101 |
| skeptic | 1 | ab6bb980423bed445 | Skeptic premise check | large | high | 1 | 34 | 68 | 40.433 | 21.908 | 2.499.314 | 125.522 | 125.522 | 0 | 12.927 | 112.597 |
| test-implementer | 1 | a446821f6e9f54364 | Test implementer for #1950 | large | medium | 1 | 47 | 94 | 47.826 | 17.917 | 4.198.234 | 126.822 | 126.822 | 0 | 13.413 | 119.291 |
| implementer | 1 | af0c16b68357bbe46 | Implementer for #1950 | large | medium | 1 | 22 | 44 | 27.920 | 13.843 | 1.288.978 | 77.337 | 77.337 | 0 | 13.455 | 69.764 |
| cleaner | 1 | a5db504aedebddbf2 | Cleaner for #1950 | medium | low | 1 | 4 | 8 | 1.306 | 33 | 60.242 | 14.541 | 14.541 | 0 | 13.379 | 7.688 |
| spec-checker | 1 | ab26d9d1ad2221b40 | Spec checker for #1950 | medium | medium | 1 | 6 | 12 | 2.496 | 238 | 112.903 | 21.989 | 21.989 | 0 | 12.924 | 15.131 |
| auditor | 1 | a8b7123915a44eb41 | Auditor for #1950 | large | high | 1 | 26 | 52 | 27.267 | 13.992 | 1.827.524 | 106.651 | 106.651 | 0 | 12.956 | 99.758 |
| test-implementer | 2 | a4b483653610a0ca0 | Repair test for audit finding | large | medium | 1 | 14 | 28 | 7.274 | 1.253 | 495.102 | 41.500 | 41.500 | 0 | 13.428 | 34.599 |
| implementer | 2 | a63ad8f6db11cfab1 | Repair comment for audit hints | large | medium | 1 | 12 | 24 | 4.039 | 105 | 291.083 | 23.819 | 23.819 | 0 | 13.535 | 16.808 |
| cleaner | 2 | ae3d848f3c018cb2d | Cleaner after repair | medium | low | 1 | 5 | 10 | 1.143 | 0 | 68.283 | 19.105 | 19.105 | 0 | 13.407 | 5.700 |
| spec-checker | 2 | af30dda171d209965 | Spec checker after repair | medium | medium | 1 | 5 | 10 | 1.708 | 0 | 82.727 | 27.477 | 27.477 | 0 | 12.934 | 14.545 |
| auditor | 2 | a5b77cae869c54143 | Auditor on repair only | large | high | 1 | 17 | 34 | 7.859 | 2.087 | 720.039 | 68.222 | 68.222 | 0 | 12.995 | 55.229 |
| validator | 1 | acfa1b07edf2dd4bc | Validator final tree | small | low | 1 | 12 | 24 | 4.044 | 666 | 330.424 | 69.635 | 69.635 | 0 | 12.947 | 26.407 |
| issue-manager | 1 | a950cab41c10bc469 | Issue manager follow-ups | medium | medium | 1 | 5 | 10 | 3.080 | 344 | 85.320 | 30.778 | 30.778 | 0 | 12.926 | 17.854 |
| issue-manager | 2 | a9b7ddc6a4c323128 | Issue manager retry via gh api | medium | medium | 1 | 7 | 14 | 3.315 | 209 | 110.297 | 14.188 | 14.188 | 0 | 13.104 | 7.121 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 172 | 344 | 162.618 | 71.105 | 11.320.274 | 569.873 | 569.873 | 0 |
| medium | 85 | 206 | 29.721 | 2.291 | 6.025.203 | 230.466 | 128.078 | 102.388 |
| small | 12 | 24 | 4.044 | 666 | 330.424 | 69.635 | 69.635 | 0 |
| **Total** | 269 | 574 | 196.383 | 74.062 | 17.675.901 | 869.974 | 767.586 | 102.388 |

## Decisions taken

Six: drop goal 2, replace "Done when", drop `PlaygroundHighlighter` from scope, read PLAY-011 "on every change" as following the latest text, accept the `ShouldRender` override, keep coalescing on the measured gain. None needs the maintainer's view beyond the PR's Review notes.

## Suggestions

- The issue manager and other roles that name `mcp__github__*` tools had none in this session; say in the role files that `gh api` REST is the fallback, or give the roles that tool.
- An agent-filed performance issue should ask for a before/after measurement as its "Done when" instead of an absolute millisecond target the baseline may already meet.
