# indexer-parameter-join

| | |
|---|---|
| Date | 2026-12-06 |
| Run | issues #1889, #2123 |
| Pull request | #2139 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Which declarations join a wrapped indexer parameter list: every indexer, expression-bodied only, every parameter list, or none | Every indexer; methods stay wrapped | yes |
| 2 | output question (shape) | Does a parameter that spans lines keep the list one parameter per line | Yes, it keeps the list split | yes |
| 3 | output question | Does a break the formatter itself joins inside a parameter count as spanning | No; judged after the phase's own joins (one pass) | yes |
| 4 | output question | Do RH5417 and RH5110 fix results join the indexer list like the formatter | Yes | yes |
| 5 | 10 | Declare a comment/directive/disabled text inside a wrapped indexer parameter list unsupported | No; the list is left as written | yes |

## Cost

Two stops: the shape batch (1–2) after the first spec author, and one batch (3–5) after the skeptic and the amendment. No repair round: the audit passed with four text findings, fixed by the spec author and the cleaner and proven text-only against the audited commit. The spec author was spawned five times (shape questions, full draft fresh because the first agent's cache was cold above the threshold, the skeptic's amendment, recording the answers, the audit's text fixes); the cleaner twice. The expensive spawns were the test implementer (~241k context growth), the auditor (~248k), the skeptic (~176k), and the full spec draft (~165k).

## Usage

Session `ec02a7a8-3af8-5f90-a27b-3d7ca89b2f5f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 69 | 167 | 32.107 | 5.156 | 8.309.147 | 160.362 | 0 | 160.362 | 40.191 | 124.369 |
| spec-author | 1 | a2cc1950b1b3f3b5e | Spec author for indexer join | large | medium | 1 | 15 | 30 | 10.262 | 4.285 | 663.510 | 67.351 | 67.351 | 0 | 13.545 | 53.808 |
| spec-author | 2 | a9472d38b6600ccb2 | Spec author full draft | large | medium | 1 | 69 | 138 | 48.797 | 19.643 | 8.358.446 | 179.016 | 179.016 | 0 | 13.641 | 165.377 |
| skeptic | 1 | aa16d68a342118a99 | Skeptic on spec diff | large | high | 1 | 56 | 112 | 57.030 | 33.728 | 6.517.595 | 188.714 | 188.714 | 0 | 13.093 | 175.623 |
| spec-author | 3 | a73844507d9842239 | Spec author amendment | large | medium | 1 | 28 | 56 | 21.845 | 6.167 | 1.737.304 | 91.828 | 91.828 | 0 | 13.740 | 78.090 |
| spec-author | 4 | aee15edfcaca22914 | Spec author records answers | large | medium | 1 | 6 | 12 | 2.998 | 392 | 138.270 | 35.650 | 35.650 | 0 | 13.549 | 22.103 |
| test-implementer | 1 | ad370f61ec174c017 | Test implementer for indexer join | large | medium | 1 | 99 | 198 | 81.083 | 24.846 | 15.953.270 | 249.005 | 249.005 | 0 | 13.609 | 241.153 |
| implementer | 1 | a8194adedfbf5426d | Implementer for indexer join | large | medium | 1 | 45 | 90 | 31.125 | 9.558 | 3.619.501 | 223.911 | 223.911 | 0 | 13.602 | 110.131 |
| cleaner | 1 | a0618af80bb06b24f | Cleaner for indexer join | medium | low | 1 | 6 | 12 | 1.480 | 31 | 95.551 | 22.719 | 22.719 | 0 | 13.468 | 9.253 |
| spec-checker | 1 | a1eb88ccd775df922 | Spec checker for indexer join | medium | medium | 1 | 10 | 20 | 3.785 | 780 | 326.977 | 53.095 | 53.095 | 0 | 13.007 | 40.090 |
| auditor | 1 | aa03c16fb32fe3773 | Auditor for indexer join | large | high | 1 | 59 | 118 | 63.479 | 41.312 | 8.925.950 | 260.798 | 260.798 | 0 | 13.203 | 247.597 |
| spec-author | 5 | a6332e3202fc3f5ef | Spec author audit text fixes | large | medium | 1 | 25 | 50 | 18.651 | 6.249 | 1.398.395 | 82.931 | 82.931 | 0 | 13.665 | 69.268 |
| cleaner | 2 | ab12eaa5316a51dc8 | Cleaner comment fixes | medium | low | 1 | 5 | 10 | 2.362 | 0 | 99.115 | 31.208 | 31.208 | 0 | 13.644 | 17.566 |
| validator | 1 | abd21ed369ffa195a | Validator for indexer join | small | low | 1 | 10 | 20 | 3.464 | 426 | 180.356 | 50.825 | 50.825 | 0 | 12.978 | 14.194 |
| issue-manager | 1 | acd7519d8216eb12f | Issue manager follow-ups | medium | medium | 1 | 10 | 20 | 6.038 | 1.104 | 286.213 | 43.232 | 43.232 | 0 | 13.283 | 29.951 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 471 | 971 | 367.377 | 151.336 | 55.621.388 | 1.539.566 | 1.379.204 | 160.362 |
| medium | 31 | 62 | 13.665 | 1.915 | 807.856 | 150.254 | 150.254 | 0 |
| small | 10 | 20 | 3.464 | 426 | 180.356 | 50.825 | 50.825 | 0 |
| **Total** | 512 | 1.053 | 384.506 | 153.677 | 56.609.600 | 1.740.645 | 1.580.283 | 160.362 |

## Decisions taken

13 decisions. Worth the maintainer's eye: decision 12 — to judge a parameter as the line-break phase leaves it, the indexer join runs two later in-phase rewriters over the parameter (a prediction by calling the real code, not a copy); the ordering fix is filed with the pre-existing index-list two-pass defect as #2142. Decision 13 — RH5404's fix result also changes (it formats the whole type); not asked, as the unchanged RH5404-003 and answer 4A cover it. The RH5419 fix still joins lists with a parameter spanning lines through trivia, which the formatter keeps split; filed as #2141 with an output question.

## Suggestions

- The change doc's code-fix section enumerated the fixes that format an indexer by hand and missed RH5404, found only by the auditor. A searchable list of the code fixes that format a whole type or member through the formatter would let the spec author check it mechanically.
- The GitHub MCP server named by the role tool lists was not connected; every role read and wrote issues with `gh api`. The prompts had to say so explicitly.
