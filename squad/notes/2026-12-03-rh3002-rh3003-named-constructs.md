# rh3002-rh3003-named-constructs

| | |
|---|---|
| Date | 2026-12-03 |
| Run | issue #1278 |
| Pull request | #2069 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH3002 whole-expression positions: issue's own plus statement/clause siblings, or issue's own only | A (siblings included) | yes |
| 2 | output question | RH3002 operands: binary and prefix unary, or binary only | A (binary and prefix) | yes |
| 3 | output question | RH3002 receivers: add typeof, default, sizeof, checked, unchecked, interpolated string, anonymous object | A | yes |
| 4 | output question | RH3003 reports `""` in a case label's `when` clause | A | yes |
| 5 | output question | RH3002 operands around the forms added in 3 (and `await`) | A | yes |
| 6 | output question | RH3002 left operand of `as`/`is` | A | yes |
| 7 | output question | RH3002 receiver of `?.`/`?[]` | A | yes |
| 8 | output question | RH3002 operand pairs inside a `#if` condition | A | yes |
| 9 | output question | `#elif` treated like `#if` (short dialog) | Yes | yes |
| 10 | output question (1, at once) | `(7)` in `M((G < A), (B > (7)))` reported | A | yes |

## Cost

Stops: four (batch 1 shape questions, batch 2 before tests, `#elif` follow-up, batch 3 blocking 11 existing tests). Repair rounds: one (audit 1 rename), plus two architecture refusals for the same class (Fix All writing a generic invocation when two operand pairs are removed together); the second refusal restated the first one's range by tokens after audit 2 found list kinds the first one missed. Spec author spawned five times, test implementer five times, implementer three times, auditor three times. The expensive part was the generic-name class: the first refusal enumerated containers, and audit 2 found the next cell — the FC-044 pattern the process warns about. Stating the refusal by tokens from the start would have saved a full role cycle. Batch 2 and the `#elif` and `(7)` questions were neighbours of batch 1 that the spec author found only while writing the full draft.


After publishing, CI failed on a time-bounded RH3002 test (20000-operand `+` chain, 30 s bound) that passed locally: a first-token check walked the whole chain at every level (quadratic). The CI repair (round 2) fixed it; its audit found the test could not catch the regression and a `<`/`>` chain still quadratic, repaired in round 3 (new test inputs on literal and cast operands, because Roslyn's own parse of `a < a < …` dominated the first bound). A container restart lost one auditor and one validator, which were re-run. Three repair rounds used in total. The usage table below predates the CI repair.

## Usage

## Usage

Session `1eb98537-2db1-50cc-9ed7-8b4fd1c9d75a`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 30 | 108 | 263 | 49.936 | 6.253 | 16.546.450 | 183.400 | 0 | 183.400 | 52.538 | 169.960 |
| spec-author | 1 | a7f1627eff51519f0 | Spec author for #1278 | large | medium | 1 | 16 | 32 | 17.762 | 7.744 | 766.861 | 74.783 | 74.783 | 0 | 13.447 | 67.093 |
| spec-author | 2 | a0e865b56e12e72c0 | Spec author full draft #1278 | large | medium | 1 | 35 | 70 | 48.096 | 22.469 | 2.773.079 | 114.753 | 114.753 | 0 | 13.560 | 107.593 |
| skeptic | 1 | a443805650f981d20 | Skeptic for #1278 | large | high | 1 | 64 | 128 | 92.216 | 63.943 | 8.758.875 | 219.457 | 219.457 | 0 | 13.078 | 212.319 |
| spec-author | 3 | ac177b97b6e181278 | Spec author amendment #1278 | large | medium | 1 | 26 | 52 | 32.673 | 10.451 | 2.181.590 | 112.343 | 112.343 | 0 | 13.819 | 104.281 |
| test-implementer | 1 | a7845672e874fc225 | Test implementer #1278 | large | medium | 1 | 62 | 124 | 89.485 | 33.997 | 8.579.441 | 223.065 | 223.065 | 0 | 13.571 | 215.896 |
| spec-author | 4 | a05231659f42e7461 | Spec author batch-3 amendment | large | medium | 1 | 21 | 42 | 20.051 | 9.510 | 1.078.287 | 67.739 | 67.739 | 0 | 13.548 | 60.591 |
| test-implementer | 2 | a46c7d6eed844fb6c | Test implementer batch-3 tests | large | medium | 2 | 32 | 64 | 43.244 | 16.269 | 2.131.006 | 96.725 | 96.725 | 0 | 13.577 | 89.550 |
| implementer | 1 | a2d7817db089e673b | Implementer #1278 | large | medium | 1 | 26 | 52 | 21.914 | 6.202 | 2.011.158 | 218.259 | 218.259 | 0 | 13.568 | 104.651 |
| test-implementer | 3 | a2f0773a709eaab79 | Restructure disputed tests | large | medium | 1 | 17 | 34 | 9.458 | 1.755 | 518.613 | 36.795 | 36.795 | 0 | 13.549 | 29.648 |
| cleaner | 1 | a01f88c511cbf2109 | Cleaner #1278 | medium | low | 1 | 4 | 8 | 772 | 0 | 44.879 | 16.209 | 16.209 | 0 | 13.402 | 2.809 |
| spec-checker | 1 | ac8239f59405c17f0 | Spec checker #1278 | medium | medium | 1 | 7 | 14 | 3.563 | 334 | 205.380 | 46.654 | 46.654 | 0 | 12.946 | 33.710 |
| auditor | 1 | a53983620102e08f4 | Auditor #1278 | large | high | 1 | 48 | 96 | 71.346 | 51.139 | 6.565.529 | 235.894 | 235.894 | 0 | 13.011 | 222.885 |
| spec-author | 5 | a43733c54ccf06527 | Spec author audit refusal | large | medium | 1 | 35 | 70 | 62.335 | 43.285 | 3.557.043 | 151.607 | 151.607 | 0 | 13.580 | 138.029 |
| test-implementer | 4 | a8c911a5d68264cce | Tests for audit refusal | large | medium | 1 | 35 | 70 | 42.941 | 18.883 | 2.836.742 | 125.328 | 125.328 | 0 | 13.554 | 117.531 |
| implementer | 2 | a50383659c967dacb | Implementer repair round 1 | large | medium | 1 | 30 | 60 | 25.388 | 8.073 | 2.042.073 | 184.661 | 184.661 | 0 | 13.676 | 86.434 |
| cleaner | 2 | ab1067af470cc9f65 | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 972 | 0 | 44.878 | 16.448 | 16.448 | 0 | 13.413 | 3.037 |
| spec-checker | 2 | aedf1e36358b21abc | Spec checker repair round 1 | medium | medium | 1 | 7 | 14 | 3.503 | 328 | 193.706 | 44.419 | 44.419 | 0 | 12.988 | 31.433 |
| auditor | 2 | a583c12b41a16f7b6 | Auditor repair round 1 | large | high | 1 | 31 | 62 | 46.303 | 28.117 | 2.913.962 | 148.536 | 148.536 | 0 | 13.097 | 135.441 |
| spec-author | 6 | a9b572ccc942cd2bd | Spec author token-range refusal | large | medium | 1 | 30 | 60 | 40.459 | 21.938 | 2.014.210 | 103.710 | 103.710 | 0 | 13.600 | 90.112 |
| test-implementer | 5 | a4f10a066cb137616 | Tests for token span refusal | large | medium | 1 | 44 | 88 | 39.547 | 14.694 | 3.463.534 | 110.142 | 110.142 | 0 | 13.584 | 102.315 |
| implementer | 3 | a07da743ebd9c393d | Implementer token span | large | medium | 1 | 15 | 30 | 11.105 | 3.974 | 433.343 | 90.663 | 90.663 | 0 | 13.555 | 36.146 |
| cleaner | 3 | a65a6d56b52d6cd4f | Cleaner after span change | medium | low | 1 | 6 | 12 | 1.218 | 0 | 80.165 | 17.796 | 17.796 | 0 | 13.398 | 4.400 |
| spec-checker | 3 | ac836ae898f58460c | Spec checker after span change | medium | medium | 1 | 6 | 12 | 2.721 | 186 | 123.730 | 39.098 | 39.098 | 0 | 12.977 | 26.123 |
| auditor | 3 | a605a528acf46e0c0 | Auditor after span change | large | high | 1 | 33 | 66 | 52.423 | 36.626 | 3.371.757 | 166.071 | 166.071 | 0 | 13.094 | 152.979 |
| issue-manager | 1 | aa5e6927deb7e246e | Issue manager follow-ups | medium | medium | 1 | 7 | 14 | 4.031 | 257 | 132.353 | 28.276 | 28.276 | 0 | 12.981 | 15.297 |
| validator | 1 | af29a636c4200792c | Validator #1278 | small | low | 2 | 10 | 20 | 3.747 | 652 | 207.458 | 64.092 | 64.092 | 0 | 12.979 | 20.698 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 708 | 1.463 | 816.682 | 405.322 | 72.543.553 | 2.663.931 | 2.480.531 | 183.400 |
| medium | 41 | 82 | 16.780 | 1.105 | 825.091 | 208.900 | 208.900 | 0 |
| small | 10 | 20 | 3.747 | 652 | 207.458 | 64.092 | 64.092 | 0 |
| **Total** | 759 | 1.565 | 837.209 | 407.079 | 73.576.102 | 2.936.923 | 2.753.523 | 183.400 |

## Decisions taken

15. The ones the maintainer may want to see: decision 4 (`-(2147483648)` not reported, by the rule's own definition) and decisions 13–15 (the token-span refusal also stops reports the answers 2A/B2-1A would give, and receiver pairs `main` reported, in rare shapes such as `if (a < (s).Length && (s).Length > (d + 1))`, two declarators in one statement, and switch arms); both are named in the PR's review notes.

## Suggestions

- A time-bounded test should be sized so the regression it guards against exceeds the bound by a wide margin on a fast machine, and its input should not let the parser dominate the bound; here a quadratic path passed locally at 11 s under a 30 s bound and failed only under CI coverage.

- The spec author's shape questions should enumerate operand and receiver neighbours (operators, `as`/`is`, `?.`, directive conditions) in the first batch; batch 2 consisted only of neighbours of batch 1.
- When a refusal concerns what the parser reads across tokens, state it by tokens from the first round; the node-kind enumeration cost one extra audit cycle here.
