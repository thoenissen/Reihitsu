# typeregion-extension

| | |
|---|---|
| Date | 2026-12-04 |
| Run | issue #2073 |
| Pull request | #2085 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked.

## Cost

No stops, no repair rounds, every role spawned once. Tests lane: spec author, skeptic, test implementer, cleaner, spec checker, validator; implementer and auditor skipped (no production change). The skeptic and spec author each ran throwaway analyzer tests in worktrees; the validator's full default run was the slowest step.

## Usage

Session `e3e8394c-5386-57bc-9031-c3eeea75d691`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | medium | medium | 7 | 26 | 63 | 6.758 | 530 | 2.346.601 | 78.411 | 0 | 78.411 | 52.132 | 56.544 |
| spec-author | 1 | a9ec9f4cf8cf83afc | Spec author | large | medium | 1 | 32 | 64 | 21.002 | 8.064 | 1.996.166 | 88.714 | 88.714 | 0 | 13.355 | 81.884 |
| skeptic | 1 | ae4af320d2b702a25 | Skeptic | large | high | 1 | 36 | 72 | 32.910 | 15.221 | 2.675.411 | 109.810 | 109.810 | 0 | 12.918 | 102.957 |
| test-implementer | 1 | a84d9df93e56eeffb | Test implementer | large | medium | 1 | 34 | 68 | 27.721 | 7.335 | 2.253.998 | 92.284 | 92.284 | 0 | 13.396 | 85.415 |
| cleaner | 1 | adcc4d5643f5b222e | Cleaner | medium | low | 1 | 6 | 12 | 1.466 | 0 | 97.547 | 22.152 | 22.152 | 0 | 13.366 | 8.788 |
| spec-checker | 1 | ab934d2e06411cfb1 | Spec checker | medium | medium | 1 | 6 | 12 | 2.234 | 165 | 119.830 | 33.710 | 33.710 | 0 | 12.915 | 20.797 |
| validator | 1 | ab17b42ee575a0dfa | Validator | small | low | 1 | 10 | 20 | 3.393 | 260 | 173.034 | 50.548 | 50.548 | 0 | 12.930 | 14.032 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 102 | 204 | 81.633 | 30.620 | 6.925.575 | 290.808 | 290.808 | 0 |
| medium | 38 | 87 | 10.458 | 695 | 2.563.978 | 134.273 | 55.862 | 78.411 |
| small | 10 | 20 | 3.393 | 260 | 173.034 | 50.548 | 50.548 | 0 |
| **Total** | 150 | 311 | 95.484 | 31.575 | 9.662.587 | 475.629 | 397.218 | 78.411 |

## Decisions taken

One: the spec author's candidate follow-up (region rules do not look at regions inside an extension block) was dropped; the specs of RH7308, RH7309, and RH7311 already list the declaration kinds they check.

## Suggestions

_None._
