# rh5111-fix-guard-span

| | |
|---|---|
| Date | 2026-12-04 |
| Run | issue #2050 |
| Pull request | #2081 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | RH5111 fix: withhold only for a comment/directive/excluded code in the two gaps around `=` (B), keep today's whole-construct guard (A), or narrow for comments only (C)? | B | yes |
| 2 | output question | Conditional-access assignment with a comment line in the target: offer the fix with the formatter's layout (adds a blank line above the comment) or withhold? | A (offer) | yes |
| 3 | escalation 10 | Declare a comment/directive in front of an assignment operator or a declaration's `=` unsupported? | A (do not declare) | yes |

## Cost

Two stops: the shape question as the first batch, and one batch (Q2 plus the escalation 10) before the test implementer. One repair round (auditor finding FC-015: the new guard copied the shared gap predicate instead of calling it; no output change). The spec author ran three times: shape question, full draft, and an amendment after the skeptic (an architecture finding on the gap behind `=` and two answers); each was a fresh spawn because the earlier agent's context grew above the cold-cache threshold. The test implementer ran twice: two tests expected a declarator re-indent that unchanged requirements forbid. The skeptic and the first audit were the most expensive spawns (~180k context growth each), both driven by probing ~30 fixtures across five construct kinds.

## Usage

Session `d9418dec-349f-5394-9a47-ceeeaddcaa3a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 72 | 179 | 27.874 | 3.576 | 8.288.893 | 124.199 | 0 | 124.199 | 52.604 | 105.193 |
| spec-author | 1 | a29735f3732ddba50 | Spec author for #2050 | large | medium | 1 | 27 | 54 | 17.102 | 6.516 | 1.734.811 | 90.405 | 90.405 | 0 | 13.383 | 83.422 |
| spec-author | 2 | ab363e79727988ab6 | Spec author full draft #2050 | large | medium | 1 | 26 | 52 | 24.495 | 8.152 | 1.578.908 | 89.150 | 89.150 | 0 | 13.520 | 82.030 |
| skeptic | 1 | a0181b29b734acab1 | Skeptic for #2050 spec diff | large | high | 1 | 53 | 106 | 70.069 | 42.743 | 6.452.758 | 189.239 | 189.239 | 0 | 12.997 | 182.182 |
| spec-author | 3 | a6765edc729ec5411 | Spec author amendment #2050 | large | medium | 1 | 21 | 42 | 13.177 | 2.387 | 928.724 | 58.303 | 58.303 | 0 | 13.663 | 50.397 |
| test-implementer | 1 | a2a3afd7698116ebc | Test implementer for #2050 | large | medium | 1 | 45 | 90 | 52.348 | 16.206 | 4.722.126 | 158.753 | 158.753 | 0 | 13.480 | 151.030 |
| implementer | 1 | ab8b0cee2d42b746d | Implementer for #2050 | large | medium | 1 | 28 | 56 | 13.053 | 2.654 | 1.283.834 | 67.884 | 67.884 | 0 | 13.488 | 60.153 |
| test-implementer | 2 | a59e084ed97e78700 | Repair two disputed tests | large | medium | 1 | 9 | 18 | 4.650 | 422 | 233.399 | 31.696 | 31.696 | 0 | 13.544 | 23.909 |
| cleaner | 1 | aca9249226f06790b | Cleaner for #2050 | medium | low | 1 | 4 | 8 | 1.238 | 0 | 56.121 | 22.157 | 22.157 | 0 | 13.367 | 8.792 |
| spec-checker | 1 | ad073ac2b1b0c827f | Spec checker for #2050 | medium | medium | 1 | 6 | 12 | 3.498 | 439 | 160.861 | 46.463 | 46.463 | 0 | 12.890 | 33.575 |
| auditor | 1 | a077489dd5ce6886f | Auditor for #2050 | large | high | 1 | 45 | 90 | 44.031 | 25.551 | 5.309.508 | 199.799 | 199.799 | 0 | 12.962 | 186.839 |
| implementer | 2 | a0fa0fbe857ce4ac6 | Repair round 1 implementer | large | medium | 1 | 9 | 18 | 4.593 | 155 | 234.940 | 38.437 | 38.437 | 0 | 13.437 | 25.002 |
| cleaner | 2 | a426ac4b4b72636e6 | Cleaner repair round 1 | medium | low | 1 | 6 | 12 | 2.015 | 0 | 84.211 | 19.546 | 19.546 | 0 | 13.495 | 6.053 |
| spec-checker | 2 | a0f1705c21a6c91f5 | Spec checker repair round 1 | medium | medium | 1 | 4 | 8 | 2.162 | 0 | 70.001 | 30.466 | 30.466 | 0 | 12.943 | 17.525 |
| auditor | 2 | a6e97f0a0b84ae2af | Auditor repair round 1 | large | high | 1 | 18 | 36 | 8.038 | 1.357 | 800.917 | 72.796 | 72.796 | 0 | 13.001 | 59.797 |
| validator | 1 | a7f0e7ad04eacdbe9 | Validator for #2050 | small | low | 2 | 15 | 30 | 3.706 | 373 | 269.018 | 45.611 | 45.611 | 0 | 12.874 | 11.654 |
| issue-manager | 1 | a0a39bf90945dad50 | Issue manager for #2050 run | medium | medium | 1 | 6 | 12 | 3.064 | 392 | 119.157 | 25.680 | 25.680 | 0 | 12.962 | 18.014 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 353 | 741 | 279.430 | 109.719 | 31.568.818 | 1.120.661 | 996.462 | 124.199 |
| medium | 26 | 52 | 11.977 | 831 | 490.351 | 144.312 | 144.312 | 0 |
| small | 15 | 30 | 3.706 | 373 | 269.018 | 45.611 | 45.611 | 0 |
| **Total** | 394 | 823 | 295.113 | 110.923 | 32.328.187 | 1.310.584 | 1.186.385 | 124.199 |

## Decisions taken

Eight. The ones the maintainer may want to see: decision 2 (the fix's own guard covers only the gap in front of `=`; the gap behind is left to the formatter's unsupported-syntax precheck, which refuses it for every construct kind), and decision 6 (two tests whose `for`/`using` declarator sat off-column were repaired by moving the input, not by asserting a re-indent).

## Suggestions

- The spec author's scratch copy of the tree (a narrowed guard outside the repository) was useful for showing real "after" outputs in the shape question, but its Release build failed on an analyzer rule, so the skeptic could not run the RH5111 tests against it. A short note in the spec-author role about building such a probe in Debug would have let the skeptic list the flipping tests mechanically instead of by reading assertions.
