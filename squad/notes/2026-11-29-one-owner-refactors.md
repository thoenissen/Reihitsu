# one-owner-refactors

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issues #1517, #1519, #1654, #862, #1937, #1989 |
| Pull request | #2017 |

## Questions to the maintainer

None. No output question or escalation arose: every role found the visible output unchanged, and the auditor confirmed byte-identical formatter output against `main` on about 5,700 mutated copies of the repository's sources and identical code-fix results.

## Cost

No stops, no repair rounds. The lane widened once, from bug fix to behavior change, because FMT-BREAK-029's reach changed (a change doc with no visible output change). The spec author ran twice: once for the spec diff, once fresh for the status-only change-doc acceptance. The expensive spawns were the skeptic, the test implementer, and the auditor (each about 250–320 thousand tokens of context growth): six issues across the line-break phase, indentation, Core, and two analyzers meant each of them read many components. The auditor's differential run of the CLI built at `main` and at the head was the strongest evidence of the run.

## Usage

Session `ede5ff1c-610b-50fe-ba88-fb9149db0460`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 40 | 95 | 21.896 | 3.023 | 4.430.527 | 145.473 | 0 | 145.473 | 53.368 | 94.273 |
| spec-author | 1 | aa3e129bf4ff48117 | Spec author: one-owner run | large | medium | 1 | 55 | 110 | 50.051 | 26.716 | 6.217.418 | 182.908 | 182.908 | 0 | 14.269 | 168.641 |
| skeptic | 1 | a2ce7d7f7119acff5 | Skeptic: one-owner run | large | high | 1 | 88 | 176 | 84.040 | 44.399 | 14.036.075 | 267.990 | 267.990 | 0 | 13.872 | 254.120 |
| test-implementer | 1 | a17ab70f14084a43a | Test implementer: one-owner run | large | medium | 1 | 87 | 174 | 87.124 | 32.864 | 14.626.001 | 256.821 | 256.821 | 0 | 14.352 | 242.471 |
| implementer | 1 | a97ce42d21a2d1bda | Implementer: one-owner run | large | medium | 1 | 60 | 120 | 45.098 | 12.792 | 7.911.695 | 407.263 | 407.263 | 0 | 14.337 | 204.003 |
| cleaner | 1 | a1730a39b74c6f775 | Cleaner: one-owner run | medium | low | 1 | 6 | 12 | 1.815 | 37 | 126.037 | 29.455 | 29.455 | 0 | 13.708 | 15.749 |
| spec-author | 2 | aa4287580ec077da2 | Spec author: accept change doc | large | medium | 1 | 4 | 8 | 1.419 | 27 | 65.594 | 16.004 | 16.004 | 0 | 14.307 | 8.656 |
| spec-checker | 1 | aee1f5e0b5b8f9af3 | Spec checker: one-owner run | medium | medium | 1 | 11 | 22 | 4.201 | 485 | 342.822 | 56.224 | 56.224 | 0 | 13.249 | 42.977 |
| auditor | 1 | ae1f05f75c639aea1 | Auditor: one-owner run | large | high | 1 | 94 | 188 | 80.552 | 43.439 | 18.686.671 | 326.242 | 326.242 | 0 | 13.884 | 318.213 |
| validator | 1 | ae84b9aba53a35b85 | Validator: one-owner run | small | low | 2 | 13 | 26 | 5.355 | 998 | 286.663 | 57.049 | 57.049 | 0 | 13.234 | 20.939 |
| issue-manager | 1 | a39967d982000567d | Issue manager: follow-ups | medium | medium | 1 | 7 | 14 | 7.852 | 950 | 296.906 | 78.720 | 78.720 | 0 | 17.163 | 61.559 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 428 | 871 | 370.180 | 163.260 | 65.973.981 | 1.602.701 | 1.457.228 | 145.473 |
| medium | 24 | 48 | 13.868 | 1.472 | 765.765 | 164.399 | 164.399 | 0 |
| small | 13 | 26 | 5.355 | 998 | 286.663 | 57.049 | 57.049 | 0 |
| **Total** | 465 | 945 | 389.403 | 165.730 | 67.026.409 | 1.824.149 | 1.678.676 | 145.473 |

## Decisions taken

22. The lead would have liked the maintainer to see: decision 2 (lane widened to behavior change for a change doc that lists no visible output change), decision 5 (event accessor lists taken in as an adjacent fix of #1519), decision 16 (two new public helpers in `Reihitsu.Core` for #862), and decision 20 (no single-owner test for #1519's accessor-list braces, unlike #1654 and #1989).

## Suggestions

- A run of ownership refactors needs a test that runs one rewriter alone to prove single ownership; a pipeline test passes whichever rewriter does the work. The test implementer found this on its own for #1654 and #1989 but not for #1519. The test-implementer role could name this for "one owner" issues.
- Six issues in one run kept the batch's agents large (three spawns above 240 thousand tokens of context growth) without any stop; the batch was cheap in turns but not in context.
