# rh7103-instance-operators

| | |
|---|---|
| Date | 2026-12-09 |
| Run | issue #2072 |
| Pull request | #2188 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does a C# 14 operator without `static` count as an instance member for RH7103 (A: no, B: yes)? | B | Yes |
| 2 | output question | Under B, does `static` alone decide for every operator, including non-compiling CS0558 code (B1), or only compound-assignment/increment/decrement operators (B2)? | B1 | Yes |

## Cost

One stop: the spec author's shape question was asked as the first batch, before the full draft; no batch before the tests or the auditor was needed. No repair rounds. The test implementer ran twice: the implementer disputed two test expectations that missed a diagnostic the spec's interface example requires (decided by the spec, fixed by a fresh test implementer). The spec author ran three times (shape question, full draft continued, a fresh status/header follow-up). The validator ran twice: the first run hit a wall-clock ratio failure in a formatter cost test (17.2 against a bound of 16) that the diff cannot reach, and `set -e` in `test.sh` then skipped five projects; the re-run passed everything. The expensive spawns were the test implementer, the auditor, and the skeptic.

## Usage

```text
## Usage

Session `542fca71-2b98-5fda-8dce-36500e7560e9`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 59 | 144 | 19.870 | 2.142 | 6.542.128 | 116.038 | 0 | 116.038 | 52.581 | 93.259 |
| spec-author | 1 | aed82f8402f693cb6 | Spec author for #2072 | large | medium | 2 | 26 | 54 | 25.259 | 7.048 | 1.457.984 | 76.723 | 76.723 | 0 | 13.457 | 69.023 |
| skeptic | 1 | adec0d5c6d9858be9 | Skeptic for #2072 | large | high | 1 | 31 | 62 | 27.000 | 12.951 | 2.098.084 | 104.556 | 104.556 | 0 | 13.016 | 97.480 |
| spec-author | 2 | a5cdb9324e7f8b5ee | Spec author header+accept | large | medium | 1 | 5 | 10 | 2.004 | 79 | 95.648 | 23.077 | 23.077 | 0 | 13.499 | 15.978 |
| test-implementer | 1 | a47d78b78618a726a | Test implementer for #2072 | large | medium | 1 | 33 | 66 | 30.355 | 7.687 | 2.886.233 | 134.902 | 134.902 | 0 | 13.470 | 127.189 |
| implementer | 1 | a7efb080cd4c9f8b5 | Implementer for #2072 | large | medium | 1 | 14 | 28 | 6.469 | 443 | 499.341 | 94.352 | 94.352 | 0 | 13.426 | 41.595 |
| test-implementer | 2 | af01b7bfaaa0f9203 | Test fix for #2072 | large | medium | 1 | 12 | 24 | 4.561 | 406 | 285.340 | 26.965 | 26.965 | 0 | 13.630 | 19.737 |
| cleaner | 1 | ae3bca5bb0c4a8fe6 | Cleaner for #2072 | medium | low | 1 | 7 | 14 | 1.285 | 0 | 93.657 | 17.158 | 17.158 | 0 | 13.351 | 3.809 |
| spec-checker | 1 | af60184c3ec8fde54 | Spec checker for #2072 | medium | medium | 1 | 5 | 10 | 2.699 | 382 | 91.373 | 35.160 | 35.160 | 0 | 12.895 | 22.267 |
| auditor | 1 | ad1ff4f30d82943dc | Auditor for #2072 | large | high | 1 | 31 | 62 | 20.636 | 8.241 | 2.594.805 | 139.098 | 139.098 | 0 | 12.938 | 131.456 |
| validator | 1 | ab61b2be6fe866fa8 | Validator for #2072 | small | low | 2 | 14 | 28 | 6.329 | 1.299 | 325.304 | 63.260 | 63.260 | 0 | 12.879 | 23.472 |
| issue-manager | 1 | ad2a1b642d1b7df55 | Issue manager for #2072 | medium | medium | 1 | 7 | 14 | 2.500 | 241 | 136.267 | 21.951 | 21.951 | 0 | 12.887 | 14.360 |
| validator | 2 | a5ba28fa6bcd0ebaf | Validator rerun for #2072 | small | low | 1 | 12 | 24 | 3.857 | 385 | 238.446 | 39.765 | 39.765 | 0 | 12.967 | 14.928 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 211 | 450 | 136.154 | 38.997 | 16.459.563 | 715.711 | 599.673 | 116.038 |
| medium | 19 | 38 | 6.484 | 623 | 321.297 | 74.269 | 74.269 | 0 |
| small | 26 | 52 | 10.186 | 1.684 | 563.750 | 103.025 | 103.025 | 0 |
| **Total** | 256 | 540 | 152.824 | 41.304 | 17.344.610 | 893.005 | 776.967 | 116.038 |
```

## Decisions taken

Eight. The one the maintainer might want to see: decision 1 — the skeptic's extra inputs (records, unions, abstract/virtual/override/sealed/readonly/extern instance operators, interface default bodies, a conversion operator without `static`, an `#if`-placed `static`, explicit `++`/`--` implementations, `++` in an extension block) were decided by the answered pattern of 1B/2B1 and listed in the PR.

## Suggestions

- `scripts/test.sh` stops at the first failing project under `set -e`, so one flaky timing test hides the results of every later project and forces a full re-run. Running every project and failing at the end would keep one validator run informative.
- `LongExpressionCostTests` uses a wall-clock and processor-time ratio bound that a shared 4-core sandbox exceeded once (17.2 against 16) and met on the re-run; it is a recurring source of spurious validator failures.
