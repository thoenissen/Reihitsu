# work-folder-pointer-check

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2219 |
| Pull request | #2263 |

## Questions to the maintainer

None.

## Cost

No stops. One repair round: the first audit blocked on one finding, because the new scan hard-coded the work-folder path instead of building it from the `TemporaryDocuments` helper that owns it. The re-audit passed. The validator ran three times. Both full default runs failed on a load-sensitive wall-clock ratio row of `LongExpressionCostTests`, a different row each time, which an open issue already tracks. Both runs also reported nothing for the projects after the formatter tests. A third pass ran those projects one by one, and all of them passed. The auditors were the most expensive spawns.

## Usage

Session `f6e31bb8-789f-5058-80fe-1a7ce9d2c068`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 10 | 50 | 115 | 21.825 | 2.855 | 5.521.439 | 115.215 | 0 | 115.215 | 52.972 | 94.008 |
| test-implementer | 1 | a7750fb3005fc4f7f | Test implementer for #2219 | large | medium | 1 | 18 | 36 | 21.141 | 7.767 | 750.098 | 63.037 | 63.037 | 0 | 13.689 | 55.808 |
| implementer | 1 | aa4bbf3060185b311 | Implementer for #2219 | large | medium | 1 | 14 | 28 | 10.016 | 1.854 | 449.984 | 38.947 | 38.947 | 0 | 13.607 | 31.797 |
| cleaner | 1 | afcdcf549ef6e82de | Cleaner for #2219 | medium | low | 1 | 4 | 8 | 1.060 | 0 | 55.189 | 11.938 | 11.938 | 0 | 13.480 | 4.917 |
| spec-checker | 1 | a1967f1cfb2a99d91 | Spec checker for #2219 | medium | medium | 1 | 5 | 10 | 1.508 | 71 | 90.835 | 19.705 | 19.705 | 0 | 13.050 | 12.654 |
| auditor | 1 | a6b1c677a3d9b4294 | Auditor for #2219 | large | high | 1 | 32 | 64 | 25.609 | 12.311 | 1.954.978 | 97.403 | 97.403 | 0 | 13.071 | 90.328 |
| implementer | 2 | a576f963b2998978f | Implementer repair round 1 | large | medium | 1 | 7 | 14 | 5.872 | 672 | 171.007 | 32.210 | 32.210 | 0 | 13.607 | 25.060 |
| cleaner | 2 | aed5f0e977b2080f2 | Cleaner repair round 1 | medium | low | 1 | 5 | 10 | 1.122 | 0 | 74.144 | 13.422 | 13.422 | 0 | 13.465 | 6.416 |
| spec-checker | 2 | ac9489bf8bcf7408d | Spec checker repair round 1 | medium | medium | 1 | 6 | 12 | 2.100 | 87 | 132.872 | 25.619 | 25.619 | 0 | 13.052 | 18.566 |
| auditor | 2 | a5ecaddf88318844d | Auditor repair round 1 | large | high | 1 | 9 | 18 | 6.642 | 1.735 | 232.464 | 34.876 | 34.876 | 0 | 13.115 | 27.757 |
| validator | 1 | a9ad0d7804e6b21db | Validator for #2219 | small | low | 1 | 23 | 46 | 7.304 | 1.006 | 504.518 | 41.690 | 41.690 | 0 | 12.980 | 20.984 |
| validator | 2 | a9237c64622b95ab8 | Validator rerun for #2219 | small | low | 1 | 18 | 36 | 6.749 | 999 | 403.482 | 43.405 | 43.405 | 0 | 13.049 | 21.145 |
| validator | 3 | aae1ccb33941edf3b | Validator remaining projects | small | low | 1 | 9 | 18 | 4.108 | 855 | 181.016 | 20.066 | 20.066 | 0 | 13.197 | 12.886 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 130 | 275 | 91.105 | 27.194 | 9.079.970 | 381.688 | 266.473 | 115.215 |
| medium | 20 | 40 | 5.790 | 158 | 353.040 | 70.684 | 70.684 | 0 |
| small | 50 | 100 | 18.161 | 2.860 | 1.089.016 | 105.161 | 105.161 | 0 |
| **Total** | 200 | 415 | 115.056 | 30.212 | 10.522.026 | 557.533 | 442.318 | 115.215 |

## Decisions taken

The lead took 10 decisions. The maintainer may want to see two of them:
- The check was built as an architecture test, not as a step of the lead's publishing section.
- The tooling claim was kept even though the diff needs only the tests lane, which would also have run the skeptic.

## Suggestions

- The default run stops reporting after a failing project, even though the script's run exits 0. A validator then cannot tell whether the later projects passed. The test script, or the validator's role, should make sure that every project of the default run reports a result even when an earlier one fails. Evidence: validator handovers 10 and 11 of this run.
- An issue whose `Lane:` line says tooling but whose change is a test under `tests/` is still claimed as tooling, so the skeptic is skipped. The lane rule could name that case.
