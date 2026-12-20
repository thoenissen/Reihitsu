# max-line-length

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2227 |
| Pull request | #2308 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | output question | CLI on a nearest `reihitsu.json` that cannot give the limit (silent / warning / warning incl. section problems / error per file) | B2 (warnings) | yes — later superseded by 2.1 |
| 1.2 | output question | RH0001 texts for the `formatting` section | A | yes |
| 1.3 | output question | `--max-line-length` texts and parsing | A | yes |
| 2.1 | output question | Does a file refused as unsupported get the configuration warning? | New rule instead: an invalid configuration stops the CLI at once | no (own rule) |
| 3.1–3.4 | output question | Confirming the stop rule: form of the stop, which problems stop, which files are checked, `--max-line-length` | A, A, A, A ("for now" on 3.4) | yes |
| 3.5 | output question | Code fixes on an invalid `reihitsu.json` | New rule instead: code fixes never wrap (int.MaxValue) | no (own rule) |
| 4.1 | output question | Confirming "code fixes never wrap" | A | yes |
| 5.1 | output question | Order of `Error:` lines for paths that differ only in case | A (ordinal) | yes |

## Cost

- Stops: five question batches. Batches 2–4 came from the maintainer replacing the warning answer (B2) with a stop rule when shown its edge case (an unsupported file), and from a reply that stated a new rule for code fixes; each new rule was confirmed before anything was built on it. The test implementer kept working through batches 2–4 on the unaffected part of its matrix, with the affected tests held, which avoided a stall but cost a second spec amendment and a second test pass (spec-author ×3, test-implementer ×2 for the matrix).
- The maintainer asked to merge `main` mid-run; the merge brought three spec conflicts and a requirement-ID collision (FMT-PIPE-037 → FMT-PIPE-040), resolved by the spec author in its amendment pass.
- One extra test-implementer spawn for four CLI mocks that read the cancellation token at its old argument index after the signature change (implementer disputed, lead decided the test was wrong).
- One repair round, test-only: the audit found two `FormatNodeInDocumentWithContextAsync` paths (split field, target-is-context) that no observer test reached. No validator failure caused a repair.
- Most expensive spawns: test implementer 1 (≈290k context growth), implementer (≈265k), auditor 1 (≈250k), test implementer 2 (≈207k).

## Usage

Session `f1daf6a4-498b-51ca-9d0a-2aa9920b47b7`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 23 | 93 | 195 | 48.972 | 9.558 | 14.147.144 | 278.990 | 0 | 278.990 | 53.001 | 175.658 | 0:11:24 |
| spec-author | 1 | a97d8f7a4c0decafb | Spec author for #2227 | large | medium | 1 | 50 | 100 | 51.994 | 21.367 | 5.757.255 | 158.756 | 158.756 | 0 | 13.574 | 151.673 | 0:08:32 |
| skeptic | 1 | a6eebc7be36f1c4e8 | Skeptic for #2227 | large | high | 1 | 45 | 90 | 55.679 | 34.477 | 5.036.832 | 181.402 | 181.402 | 0 | 13.043 | 168.361 | 0:09:22 |
| spec-author | 2 | ac820a664558a69cf | Spec author amendment #2227 | large | medium | 1 | 39 | 78 | 31.622 | 8.879 | 2.801.939 | 109.760 | 109.760 | 0 | 14.840 | 101.408 | 0:07:21 |
| test-implementer | 1 | ae9bad41411fb4d0f | Test implementer #2227 | large | medium | 4 | 100 | 204 | 81.087 | 20.545 | 17.182.150 | 289.374 | 289.374 | 0 | 14.697 | 280.522 | 0:14:18 |
| spec-author | 3 | a8b3902ac828a3fc5 | Spec amendment batches 2-4 | large | medium | 2 | 42 | 84 | 34.615 | 8.393 | 3.372.730 | 111.521 | 111.521 | 0 | 15.220 | 102.789 | 0:07:14 |
| test-implementer | 2 | aa876c8868766c2b5 | Test implementer held tests | large | medium | 1 | 73 | 146 | 88.794 | 35.639 | 9.307.886 | 215.697 | 215.697 | 0 | 15.199 | 206.988 | 0:14:40 |
| implementer | 1 | a9b67f73c90a7b493 | Implementer #2227 | large | medium | 1 | 89 | 178 | 63.204 | 18.489 | 16.339.790 | 272.105 | 272.105 | 0 | 15.091 | 263.501 | 0:16:42 |
| test-implementer | 3 | ad4bf4535e73c2c68 | Test fix: mock arg index | large | medium | 1 | 7 | 14 | 3.165 | 78 | 154.434 | 26.132 | 26.132 | 0 | 15.058 | 16.919 | 0:01:48 |
| cleaner | 1 | acd4684dbf3e3f335 | Cleaner #2227 | medium | low | 1 | 13 | 26 | 6.022 | 617 | 383.516 | 32.533 | 32.533 | 0 | 15.027 | 23.995 | 0:03:13 |
| spec-checker | 1 | aa61255ac6dd8829a | Spec checker #2227 | medium | medium | 1 | 8 | 16 | 3.443 | 333 | 213.658 | 45.365 | 45.365 | 0 | 14.597 | 30.770 | 0:02:08 |
| auditor | 1 | a427d721f420ad6ad | Auditor #2227 | large | high | 1 | 51 | 102 | 36.890 | 19.934 | 9.155.759 | 259.178 | 259.178 | 0 | 14.638 | 250.566 | 0:05:53 |
| test-implementer | 4 | a2f9c0659fe4733fa | Repair 1 test implementer | large | medium | 1 | 29 | 58 | 19.003 | 5.031 | 1.885.965 | 84.235 | 84.235 | 0 | 15.086 | 74.994 | 0:06:44 |
| cleaner | 2 | a5351b25c16412ce6 | Cleaner repair 1 | medium | low | 1 | 4 | 8 | 1.307 | 0 | 55.507 | 21.147 | 21.147 | 0 | 15.028 | 6.121 | 0:02:06 |
| spec-checker | 2 | a5aaa2e966081d8df | Spec checker repair 1 | medium | medium | 1 | 5 | 10 | 1.961 | 102 | 96.527 | 29.301 | 29.301 | 0 | 14.601 | 14.702 | 0:02:02 |
| auditor | 2 | aa299b2fd8c4f967d | Auditor repair 1 | large | high | 1 | 13 | 26 | 8.218 | 2.857 | 459.169 | 53.221 | 53.221 | 0 | 14.925 | 44.322 | 0:01:15 |
| validator | 1 | a3f6c764ff39d873a | Validator #2227 | small | low | 1 | 10 | 20 | 3.980 | 568 | 229.886 | 57.021 | 57.021 | 0 | 14.775 | 18.803 | 0:13:44 |
| issue-manager | 1 | af4512614d27c1f87 | Issue manager #2227 | medium | medium | 1 | 6 | 12 | 2.334 | 68 | 134.338 | 25.332 | 25.332 | 0 | 14.752 | 16.586 | 0:00:18 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 631 | 1.275 | 523.243 | 185.247 | 85.601.053 | 2.040.371 | 1.761.381 | 278.990 |
| medium | 36 | 72 | 15.067 | 1.120 | 883.546 | 153.678 | 153.678 | 0 |
| small | 10 | 20 | 3.980 | 568 | 229.886 | 57.021 | 57.021 | 0 |
| **Total** | 677 | 1.367 | 542.290 | 186.935 | 86.714.485 | 2.251.070 | 1.972.080 | 278.990 |

## Time

Spawn durations (from `scripts/usage.sh`):

- lead (main session) 1 (-): 0:11:24
- spec-author 1 (Spec author for #2227): 0:08:32
- skeptic 1 (Skeptic for #2227): 0:09:22
- spec-author 2 (Spec author amendment #2227): 0:07:21
- test-implementer 1 (Test implementer #2227): 0:14:18
- spec-author 3 (Spec amendment batches 2-4): 0:07:14
- test-implementer 2 (Test implementer held tests): 0:14:40
- implementer 1 (Implementer #2227): 0:16:42
- test-implementer 3 (Test fix: mock arg index): 0:01:48
- cleaner 1 (Cleaner #2227): 0:03:13
- spec-checker 1 (Spec checker #2227): 0:02:08
- auditor 1 (Auditor #2227): 0:05:53
- test-implementer 4 (Repair 1 test implementer): 0:06:44
- cleaner 2 (Cleaner repair 1): 0:02:06
- spec-checker 2 (Spec checker repair 1): 0:02:02
- auditor 2 (Auditor repair 1): 0:01:15
- validator 1 (Validator #2227): 0:13:44
- issue-manager 1 (Issue manager #2227): 0:00:18

From the timing log (one session, complete):

| Role | Builds (count, s) | Test runs, full | Test runs, focused | Test time (s) |
|---|---|---|---|---|
| spec-author | – | Architecture 3 | Architecture 1 | 329 |
| test-implementer | – | Architecture 2, Cli 1 | Analyzer 3, Architecture 5, Cli 6, Formatter 9 | 691 |
| implementer | 3, 119 | Architecture 2, Cli 1 | Analyzer 2, Cli 2, Formatter 2 | 246 |
| cleaner | 5, 120 | Architecture 2 | Formatter 2 | 123 |
| spec-checker | – | Architecture 2 | – | 207 |
| validator | 1, 118 | Analyzer, Architecture, Cli, Core, Formatter, Playground, Tooling (1 each) | SelfHosting line-count rows 1 | 687 |
| lead | 1, 48 | – | – | – |

## Decisions taken

17 rows. Ones the maintainer may want to see: the CLI uses `ConfigurationManager` from `Reihitsu.Analyzer` (the tool now ships the analyzer assembly) instead of moving the loader to Core (row 1); the CLI probes the exact name `reihitsu.json` while RH0001 matches the name case-insensitively (row 4, shown in batch 3); `maximumLineLength` follows `cancellationToken` on the public entry points (row 17); the two other code-fix entry points (`OrganizeUsingDirectivesInDocumentAsync`, `FormatDocumentationElementInDocumentAsync`) were left to the wrap engine issue (row 15).

## Suggestions

- An output question whose options are messages should show at least one edge case per option in the first batch. Here the warning option (B2) was answered, then reversed by the maintainer once an edge case (an unsupported file) was shown; asking with that row first would have saved a spec amendment and a test pass.
- A run that adds a parameter to an interface the CLI tests mock should have the test implementer search the mocks for positional `ArgAt<…>(n)` reads of that interface; four tests broke silently on the shift.
