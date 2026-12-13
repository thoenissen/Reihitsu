# layout-fix-part-writeback

| | |
|---|---|
| Date | 2026-12-09 |
| Run | issue #1774 |
| Pull request | #2169 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Later lines of a part that spans lines: move by the first line's shift (A), formatter's columns (B), or keep `main` (C) | A | yes |
| 2 | 9 | Build a shared write-back step in the code-fix layer | build it | yes |
| 3 | output question | A trailing multi-line part whose shifted lines land left of its statement: keep 1A, or lay it out as on `main` (M) | M | yes |
| 4 | output question | A line break inside a part that formatting would join (RH5101, RH5102, RH5303, RH5305, RH5308): keep or join | join | yes |
| 5 | 9 | Re-confirm the step as a layout-only mode of the formatter's node-level entry point, not a code-fix-layer step | yes | yes |
| 6 | output question | The same join for RH5304, RH5403, RH5404, RH5417, which question 4's "complete" list missed | join | yes |
| 7 | output question | A later line aligned behind a joined token: aligned as `main`, or moved by the part's shift | aligned | yes |
| 8 | output question | A later line hanging from a token a join moved, at an offset: follow the token, keep the shift, or formatter's column | follow the token | yes |

## Cost

- Eight questions in six stops. Questions 6–8 were neighbours that earlier batches should have carried: question 4 was declared a complete list but missed four rules, and the join cases of questions 7 and 8 surfaced one at a time from the spec author and the test implementer.
- Three repair rounds plus two architecture-finding passes (A and B after audit 17 went into round 2; A″ after audit 32 ran outside the rounds). The audits found the same two classes three times: (1) whether a removed line break is a move or a join, and (2) who owns the column of a later line inside a part. Each round fixed the members found and the next audit found another member.
- The expensive stage was the first implementation (about 1,500 production lines) and the four audits, each 170–290k tokens.
- The spec author ran eight times, mostly for follow-ups after maintainer answers and audit findings.

## Usage

## Usage

Session `7d86f29e-a9cb-5137-a183-51d7ddffe7dd`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 47 | 146 | 371 | 87.381 | 16.337 | 28.792.212 | 315.196 | 0 | 315.196 | 52.576 | 267.449 |
| spec-author | 1 | a239ca3988c07b06c | Spec author for issue 1774 | large | medium | 2 | 77 | 156 | 92.997 | 45.112 | 10.492.322 | 220.610 | 220.610 | 0 | 13.512 | 213.498 |
| skeptic | 1 | ad3b03b068e75ed11 | Skeptic for issue 1774 | large | high | 1 | 47 | 94 | 89.967 | 65.645 | 6.323.945 | 221.402 | 221.402 | 0 | 12.971 | 214.371 |
| spec-author | 2 | a35f9382997860d54 | Spec author amendment 1774 | large | medium | 1 | 84 | 168 | 106.316 | 52.790 | 14.797.048 | 261.881 | 261.881 | 0 | 13.722 | 253.916 |
| spec-author | 3 | a3ae9ef0daede8cd3 | Spec author status follow-up | large | medium | 1 | 12 | 24 | 4.657 | 444 | 279.378 | 25.932 | 25.932 | 0 | 13.522 | 18.810 |
| test-implementer | 1 | adf596fc3f8981470 | Test implementer for 1774 | large | medium | 1 | 126 | 252 | 128.381 | 57.030 | 22.304.660 | 452.918 | 452.918 | 0 | 13.511 | 89.429 |
| spec-author | 4 | a83a3159caf2a9459 | Spec author batch-4 amendment | large | medium | 1 | 39 | 78 | 34.240 | 17.659 | 2.695.179 | 95.728 | 95.728 | 0 | 13.661 | 87.824 |
| implementer | 1 | a2ac728950f85112e | Implementer for 1774 | large | medium | 2 | 149 | 298 | 167.201 | 89.423 | 25.411.185 | 638.418 | 638.418 | 0 | 13.638 | 99.352 |
| spec-author | 5 | a37f3e451a01efb53 | Spec author batch-5 amendment | large | medium | 1 | 36 | 72 | 30.195 | 12.814 | 2.579.981 | 97.848 | 97.848 | 0 | 13.602 | 90.646 |
| test-implementer | 2 | a81f3fad6ecbb43c2 | Test implementer repairs 1774 | large | medium | 1 | 47 | 94 | 28.442 | 6.836 | 4.928.375 | 157.965 | 157.965 | 0 | 13.570 | 150.152 |
| implementer | 2 | ae83a8a083634b189 | Implementer anchor structural fix | large | medium | 2 | 52 | 104 | 42.483 | 13.667 | 5.104.415 | 280.184 | 280.184 | 0 | 13.510 | 134.957 |
| spec-author | 6 | a6825a742870e6567 | Spec author parts wording | large | medium | 2 | 24 | 50 | 9.235 | 1.607 | 1.032.847 | 110.653 | 110.653 | 0 | 13.500 | 51.283 |
| cleaner | 1 | af4b19952d101ff7c | Cleaner for 1774 | medium | low | 1 | 16 | 32 | 10.216 | 1.212 | 615.064 | 62.368 | 62.368 | 0 | 13.392 | 48.978 |
| spec-checker | 1 | ae690f9579f52e570 | Spec checker for 1774 | medium | medium | 1 | 11 | 22 | 4.172 | 420 | 324.951 | 43.479 | 43.479 | 0 | 12.983 | 30.498 |
| spec-author | 7 | aeb234475eb07adf5 | Spec author repair round 1 | large | medium | 1 | 13 | 26 | 5.920 | 1.289 | 438.373 | 53.050 | 53.050 | 0 | 13.381 | 39.671 |
| spec-checker | 2 | aa355824f373f1a4f | Spec checker re-check 1774 | medium | medium | 1 | 4 | 8 | 1.879 | 0 | 72.168 | 22.708 | 22.708 | 0 | 12.959 | 15.690 |
| auditor | 1 | a6a8dc2cbdb464dfa | Auditor for 1774 | large | high | 1 | 70 | 140 | 87.323 | 59.084 | 12.890.064 | 500.758 | 500.758 | 0 | 13.018 | 272.468 |
| test-implementer | 3 | af7002b5d34547430 | Test implementer repair round 2 | large | medium | 3 | 79 | 160 | 60.237 | 19.439 | 7.995.648 | 174.731 | 174.731 | 0 | 13.643 | 161.090 |
| spec-author | 8 | a8850f18f9b823a7b | Spec author repair round 2 | large | medium | 1 | 29 | 58 | 21.090 | 7.893 | 1.600.366 | 80.244 | 80.244 | 0 | 13.603 | 66.643 |
| implementer | 3 | a802b01323b99617d | Implementer repair round 2 | large | medium | 1 | 62 | 124 | 60.218 | 25.136 | 7.777.083 | 574.986 | 574.986 | 0 | 13.517 | 186.245 |
| spec-author | 9 | aab75fc05640c0a34 | Spec author change-doc blocks | large | medium | 1 | 24 | 48 | 12.046 | 3.113 | 1.026.062 | 55.993 | 55.993 | 0 | 13.633 | 48.117 |
| test-implementer | 4 | ad44a9fc0bfff575e | Test implementer dispute fix | large | medium | 2 | 18 | 36 | 11.342 | 2.468 | 651.707 | 45.563 | 45.563 | 0 | 13.458 | 37.862 |
| test-implementer | 5 | a9d068ca63e19f962 | Resolve merge conflict in test | large | medium | 1 | 15 | 30 | 6.888 | 1.562 | 527.186 | 95.212 | 95.212 | 0 | 13.643 | 38.195 |
| cleaner | 2 | a58d0814b84ddf945 | Cleaner repair round 2 | medium | low | 1 | 9 | 18 | 1.881 | 80 | 168.856 | 53.017 | 53.017 | 0 | 13.422 | 13.740 |
| spec-checker | 3 | af8adf26118e1bd70 | Spec checker repair round 2 | medium | medium | 1 | 13 | 26 | 5.719 | 1.548 | 434.945 | 50.168 | 50.168 | 0 | 13.036 | 37.134 |
| auditor | 2 | a6e5b130d87db0243 | Auditor repair round 2 | large | high | 1 | 65 | 130 | 75.967 | 48.929 | 9.809.575 | 246.400 | 246.400 | 0 | 13.053 | 233.349 |
| spec-author | 10 | a6baa112c4ef16d6b | Spec author repair round 3 | large | medium | 1 | 49 | 98 | 52.012 | 30.003 | 5.205.103 | 163.790 | 163.790 | 0 | 13.543 | 150.249 |
| test-implementer | 6 | a4baa109621922abe | Test implementer repair round 3 | large | medium | 1 | 40 | 80 | 24.436 | 6.648 | 2.821.696 | 102.468 | 102.468 | 0 | 13.480 | 94.745 |
| implementer | 4 | a7900c7920eb954f6 | Implementer repair round 3 | large | medium | 1 | 25 | 50 | 17.594 | 4.390 | 1.559.893 | 176.513 | 176.513 | 0 | 13.479 | 81.244 |
| cleaner | 3 | af2ec69b8f8bfee4d | Cleaner repair round 3 | medium | low | 1 | 7 | 14 | 1.878 | 86 | 158.191 | 30.694 | 30.694 | 0 | 13.396 | 17.300 |
| spec-checker | 4 | a0c538c4a0748ee48 | Spec checker repair round 3 | medium | medium | 1 | 10 | 20 | 4.077 | 409 | 329.468 | 46.692 | 46.692 | 0 | 12.942 | 33.752 |
| auditor | 3 | ab78a5ea86c65651b | Auditor repair round 3 | large | high | 2 | 54 | 108 | 43.934 | 23.322 | 5.967.592 | 490.398 | 490.398 | 0 | 13.076 | 160.128 |
| test-implementer | 7 | ad3a46fe230e6d419 | Test implementer arch finding A'' | large | medium | 2 | 23 | 46 | 14.512 | 2.935 | 1.298.434 | 84.243 | 84.243 | 0 | 13.605 | 70.640 |
| spec-author | 11 | a127d9d31bd07c14d | Spec author arch finding A'' | large | medium | 1 | 21 | 42 | 13.813 | 4.739 | 920.304 | 63.525 | 63.525 | 0 | 13.563 | 49.964 |
| implementer | 5 | ac3d253eb6f2d8100 | Implementer arch finding A'' | large | medium | 1 | 16 | 32 | 5.998 | 608 | 419.116 | 67.879 | 67.879 | 0 | 13.496 | 25.565 |
| cleaner | 4 | a1639ac14034b1c7d | Cleaner after A'' plus #9 | medium | low | 1 | 7 | 14 | 2.282 | 15 | 135.779 | 28.269 | 28.269 | 0 | 13.490 | 14.781 |
| spec-checker | 5 | a235aa357217a6deb | Spec checker after A'' | medium | medium | 1 | 8 | 16 | 3.066 | 159 | 232.054 | 49.146 | 49.146 | 0 | 12.940 | 36.208 |
| auditor | 4 | ab097a6df0d596f27 | Auditor after A'' | large | high | 1 | 47 | 94 | 73.142 | 54.793 | 5.679.964 | 346.332 | 346.332 | 0 | 13.088 | 184.339 |
| validator | 1 | a9ee76de3849000ad | Validator final tree 1774 | small | low | 1 | 12 | 24 | 3.636 | 370 | 232.298 | 53.775 | 53.775 | 0 | 12.968 | 16.132 |
| issue-manager | 1 | a8ded1faec6453763 | Issue manager for 1774 | medium | medium | 1 | 9 | 18 | 4.368 | 417 | 230.000 | 39.118 | 39.118 | 0 | 12.917 | 26.203 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 1.489 | 3.063 | 1.407.967 | 675.715 | 191.329.713 | 6.200.820 | 5.885.624 | 315.196 |
| medium | 94 | 188 | 39.538 | 4.346 | 2.701.476 | 425.659 | 425.659 | 0 |
| small | 12 | 24 | 3.636 | 370 | 232.298 | 53.775 | 53.775 | 0 |
| **Total** | 1.595 | 3.275 | 1.451.141 | 680.431 | 194.263.487 | 6.680.254 | 6.365.058 | 315.196 |

## Decisions taken

37 decisions. Ones worth the maintainer's eye:
- 18, 22, 23, 35: structural changes inside the formatter that the run made itself as architecture findings, within the structure question 5 confirmed (the anchor token recorded in `LayoutModel`, the move/join classification by cause, one owner of a later line's column inside a part, and the move-first precedence).
- 31: a part with a line break the formatter moves across two or more tokens (`?.⏎`, `!.⏎`, `!?.⏎` before `()` or the end) is laid out as on `main`.
- 34: a part laid out as on `main` gets the blank-line phase's blank line in front of the next statement.

## Suggestions

- Before an output question names a list of rules as complete, have the spec author or the skeptic measure every rule of the issue against the question's input; question 6 cost a stop only because question 4's list was not checked.
- The move-versus-join classification was found defective in three audits. The class needs a matrix in `failure-classes.md` (operand length between two moved line breaks × token kind × side), so the first audit enumerates it fully.
