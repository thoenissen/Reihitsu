# linear-cost-timing

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2221 |
| Pull request | #2261 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None; the run changes only test code and put no visible output in question.

## Cost

No stops and no repair rounds. Tests lane: skeptic, test implementer, cleaner, spec checker, validator, issue manager. The skeptic was the most expensive spawn (load experiments over the cost tests); the validator's full default test run took about 17 minutes. The issue manager was continued once: it had filed an issue for a candidate the lead had dropped (it read the candidate list from the skeptic's handover rather than only from `Follow-up candidates` in `00-lead.md`), and closed it as not planned.

## Usage

Session `4d3d7ce4-a3ff-52f9-bf0b-5cbb6c301e6d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 8 | 34 | 81 | 12.466 | 1.496 | 3.331.770 | 90.790 | 0 | 90.790 | 52.980 | 69.186 |
| skeptic | 1 | aa7b4c1b39b5e217b | Skeptic for issue 2221 | large | high | 1 | 35 | 70 | 38.335 | 20.879 | 2.465.277 | 123.496 | 123.496 | 0 | 12.996 | 110.502 |
| test-implementer | 1 | a48fcf1ebe071b06d | Test implementer for issue 2221 | large | medium | 1 | 27 | 54 | 31.918 | 12.299 | 1.583.786 | 86.515 | 86.515 | 0 | 13.475 | 78.855 |
| cleaner | 1 | a46cf03b075b324b5 | Cleaner for issue 2221 | medium | low | 1 | 5 | 10 | 1.212 | 0 | 82.003 | 14.987 | 14.987 | 0 | 13.430 | 8.016 |
| spec-checker | 1 | ae7f8739a0c2fda57 | Spec checker for issue 2221 | medium | medium | 1 | 5 | 10 | 1.632 | 0 | 73.614 | 16.741 | 16.741 | 0 | 13.016 | 9.724 |
| validator | 1 | a3d520e9ed23cd768 | Validator for issue 2221 | small | low | 3 | 10 | 20 | 3.381 | 172 | 164.688 | 32.074 | 32.074 | 0 | 12.968 | 10.820 |
| issue-manager | 1 | a1eeefd8653edac26 | Issue manager for issue 2221 | medium | medium | 2 | 13 | 28 | 6.071 | 318 | 403.583 | 38.583 | 38.583 | 0 | 12.973 | 30.964 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 96 | 205 | 82.719 | 34.674 | 7.380.833 | 300.801 | 210.011 | 90.790 |
| medium | 23 | 48 | 8.915 | 318 | 559.200 | 70.311 | 70.311 | 0 |
| small | 10 | 20 | 3.381 | 172 | 164.688 | 32.074 | 32.074 | 0 |
| **Total** | 129 | 273 | 95.015 | 35.164 | 8.104.721 | 403.186 | 312.396 | 90.790 |

## Decisions taken

Five: premise is load noise (lane stays tests); both measurement helpers of the class in scope; the issue's proposed remedies (more rounds, dropping the time assertion) not taken, the time guard kept and the misleading load comments corrected; deep conditional-chain growth at depth 3200+ dropped as a rare input class; time bounds at twice the allocation bounds, accepting that a time-only cost with ratio 16-32 that allocates linearly is no longer caught. The last one is the one the maintainer may want to see.

## Suggestions

- The issue manager's prompt named the skeptic's handover for candidate detail, and it filed every candidate listed there, including one the lead had dropped. `roles/issue-manager.md` could state that only `Follow-up candidates` in `00-lead.md` selects what is filed; other handovers supply detail only.
