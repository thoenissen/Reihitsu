# chained-members-fix-order

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2192 |
| Pull request | #2245 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Member fixes on a member that starts behind the end of the member in front of it: leave order-dependent (A), separate from the chain's start line (B), new rule (C), or withhold until the member in front is fixed (D) | B | yes |
| 2 | output question | Empty-type fixes (RH5412–RH5416, RH5418) behind a sibling type's closing brace: offer in both cases (A) or keep the withheld case (B) | A | yes |
| 3 | output question | A member behind the tail of a comment that spans lines: no chain, unchanged (A), or separate the next member (B) | A | yes |

## Cost

- Stops: three — the shape question (1), then one batch of two output questions (2, 3) before the test implementer.
- Repair rounds: one. The auditor found a PR-introduced output change for an empty type at end of file (whitespace behind the semicolon); restored to `main`'s output with one test.
- Roles spawned more than once: the spec author five times (shape question, full draft fresh after a cold, large context, amendment after batch 2, round-1 wording, post-audit wording); the test implementer, implementer, cleaner, spec checker, and auditor twice each for the repair round.
- Expensive: the test implementer (largest context growth, about 247k, writing the order helper and 86 cells), the skeptic (about 189k, W1–W17 enumeration) and the first audit (about 187k).

## Usage


Session `61e479cb-2431-5634-ae19-515937a57dfe`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 21 | 85 | 199 | 31.931 | 3.844 | 11.549.472 | 283.170 | 0 | 283.170 | 52.774 | 134.906 |
| spec-author | 1 | ac3225973645240d9 | Spec author for #2192 | large | medium | 1 | 25 | 50 | 20.218 | 11.466 | 1.425.214 | 91.317 | 91.317 | 0 | 13.549 | 77.770 |
| spec-author | 2 | a0750d1ceb9f2878d | Spec author full draft #2192 | large | medium | 1 | 56 | 112 | 56.425 | 27.302 | 6.457.720 | 174.193 | 174.193 | 0 | 13.649 | 167.002 |
| skeptic | 1 | a8fbddfaa34022bea | Skeptic for #2192 | large | high | 1 | 61 | 122 | 70.523 | 45.102 | 8.429.249 | 337.763 | 337.763 | 0 | 13.042 | 188.642 |
| spec-author | 3 | ad8d7ee087e859303 | Spec author amendment #2192 | large | medium | 1 | 32 | 64 | 18.585 | 4.006 | 1.715.269 | 80.703 | 80.703 | 0 | 13.843 | 66.862 |
| test-implementer | 1 | a477d1e44c7937a01 | Test implementer for #2192 | large | medium | 1 | 89 | 178 | 89.553 | 29.369 | 13.840.086 | 255.025 | 255.025 | 0 | 13.539 | 247.301 |
| implementer | 1 | a64b62e9848245d57 | Implementer for #2192 | large | medium | 1 | 35 | 70 | 22.512 | 7.172 | 2.475.676 | 193.575 | 193.575 | 0 | 13.547 | 95.988 |
| cleaner | 1 | a4d9bc669b38ca4b4 | Cleaner for #2192 | medium | low | 1 | 6 | 12 | 1.275 | 27 | 81.232 | 18.254 | 18.254 | 0 | 13.452 | 4.804 |
| spec-checker | 1 | a9280328c74e3a34c | Spec checker for #2192 | medium | medium | 1 | 9 | 18 | 2.961 | 232 | 206.894 | 30.434 | 30.434 | 0 | 13.036 | 23.397 |
| auditor | 1 | a080fa7aa62d384ab | Auditor for #2192 | large | high | 1 | 42 | 84 | 41.185 | 25.923 | 5.462.000 | 199.801 | 199.801 | 0 | 13.100 | 186.703 |
| spec-author | 4 | a8389321f3c6e35f9 | Repair spec wording audit hint | large | medium | 2 | 11 | 24 | 4.475 | 406 | 325.088 | 35.524 | 35.524 | 0 | 13.549 | 27.790 |
| test-implementer | 2 | a1963892c2128bd29 | Repair test for audit #1 | large | medium | 3 | 18 | 36 | 8.161 | 1.347 | 761.977 | 61.356 | 61.356 | 0 | 13.539 | 53.632 |
| implementer | 2 | a2205801bafeb2f12 | Repair implementer audit #1 | large | medium | 1 | 13 | 26 | 5.846 | 875 | 408.345 | 81.745 | 81.745 | 0 | 13.521 | 35.009 |
| cleaner | 2 | ad87d26c71b7c327c | Cleaner repair round 1 | medium | low | 1 | 5 | 10 | 1.209 | 0 | 63.485 | 17.847 | 17.847 | 0 | 13.480 | 4.369 |
| spec-checker | 2 | a38c3316ba64ec2c8 | Spec checker repair round 1 | medium | medium | 1 | 7 | 14 | 2.281 | 97 | 133.931 | 33.530 | 33.530 | 0 | 13.045 | 20.487 |
| auditor | 2 | a5da10b27cfb774d8 | Auditor repair round 1 | large | high | 1 | 20 | 40 | 11.325 | 3.400 | 905.733 | 73.439 | 73.439 | 0 | 13.126 | 60.315 |
| spec-author | 5 | aa5665e70d7d5899d | Spec author post-audit wording | large | medium | 1 | 7 | 14 | 2.472 | 208 | 151.499 | 24.557 | 24.557 | 0 | 13.607 | 17.408 |
| validator | 1 | aabcc14e38906c0a9 | Validator for #2192 | small | low | 1 | 13 | 26 | 4.119 | 478 | 259.279 | 48.489 | 48.489 | 0 | 12.996 | 16.342 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 494 | 1.019 | 383.211 | 160.420 | 53.907.328 | 1.892.168 | 1.608.998 | 283.170 |
| medium | 27 | 54 | 7.726 | 356 | 485.542 | 100.065 | 100.065 | 0 |
| small | 13 | 26 | 4.119 | 478 | 259.279 | 48.489 | 48.489 | 0 |
| **Total** | 534 | 1.099 | 395.056 | 161.254 | 54.652.149 | 2.040.722 | 1.757.552 | 283.170 |

## Decisions taken

Eight. Worth the maintainer's eye: decision 2 (one helper, `TryGetMemberColumn`, now owns the line that decides both the separation and the column for the member fixes and the empty-type fixes) and decision 3 (the answered-pattern cases — wrapped initializers, sibling braces, raw and verbatim string closing lines, sibling body statements, nested members — decided under answer 1 without a further stop).

## Suggestions

- `scripts/apply-fix.sh` cannot apply the fix at a chosen diagnostic, so the spec author, skeptic, and auditor simulated non-document orders by editing fixtures by hand. An option to pick the diagnostic by position would have made the premise check of this issue a script call.
