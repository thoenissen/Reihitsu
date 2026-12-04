# host-reference-helper

| | |
|---|---|
| Date | 2026-12-04 |
| Run | issue #2038 |
| Pull request | #2078 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None.

## Cost

No stops, no repair rounds; every role spawned once. Tests lane: skeptic, test implementer, cleaner, spec checker, validator; spec author, implementer, and auditor skipped by the lane. The test implementer and the validator were the longest stages (about 11 minutes each, dominated by the full analyzer test run and the default test set).

## Usage

Session `b084b544-7762-5ae1-9027-d918591a5057`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 26 | 59 | 8.436 | 1.067 | 2.155.192 | 103.125 | 0 | 103.125 | 52.602 | 50.637 |
| skeptic | 1 | a3599e16b03828bcb | Skeptic premise check #2038 | large | high | 1 | 14 | 28 | 10.349 | 3.261 | 476.637 | 53.062 | 53.062 | 0 | 12.939 | 40.125 |
| test-implementer | 1 | a48baf20ff34b8912 | Test implementer #2038 | large | medium | 1 | 19 | 38 | 11.090 | 997 | 738.029 | 96.803 | 96.803 | 0 | 13.478 | 42.362 |
| cleaner | 1 | ab3bf9e516a66a256 | Cleaner #2038 | medium | low | 1 | 4 | 8 | 1.335 | 0 | 51.214 | 20.048 | 20.048 | 0 | 13.336 | 6.714 |
| spec-checker | 1 | ab5794e13e00b06d0 | Spec checker #2038 | medium | medium | 1 | 4 | 8 | 1.334 | 0 | 57.193 | 23.276 | 23.276 | 0 | 12.880 | 10.398 |
| validator | 1 | a0080d07cfca4ff0e | Validator #2038 | small | low | 1 | 8 | 16 | 3.239 | 403 | 110.452 | 44.525 | 44.525 | 0 | 12.880 | 10.492 |
| issue-manager | 1 | a650e37e7ff0f726c | Issue manager #2038 | medium | medium | 1 | 6 | 12 | 2.804 | 300 | 108.381 | 27.354 | 27.354 | 0 | 12.978 | 14.378 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 59 | 125 | 29.875 | 5.325 | 3.369.858 | 252.990 | 149.865 | 103.125 |
| medium | 14 | 28 | 5.473 | 300 | 216.788 | 70.678 | 70.678 | 0 |
| small | 8 | 16 | 3.239 | 403 | 110.452 | 44.525 | 44.525 | 0 |
| **Total** | 81 | 169 | 38.587 | 6.028 | 3.697.098 | 368.193 | 265.068 | 103.125 |

## Decisions taken

Four, all on the skeptic's recommendations: an empty set when `TRUSTED_PLATFORM_ASSEMBLIES` is missing (the majority behavior; RH5048's copy threw instead), a materialized array so RH4109 keeps one shared reference set per solution, no static cache, and no site stating an exception because none had to differ. One follow-up was filed for the five copies outside the analyzer test project.

## Suggestions

_None._
