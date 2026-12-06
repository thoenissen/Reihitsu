# line-breaks-clarifications

| | |
|---|---|
| Date | 2026-12-06 |
| Run | issues #1291, #2099 |
| Pull request | #2126 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Is a collection expression or pattern judged on its lines as written or after the line-break phase's joins? | A — as written (today's output) | yes |
| 2.1 | output question (shape) | Does a line break the formatter writes inside a collection element count? | A — it counts (today's output) | yes |
| 2.2 | output question (shape) | Does the declaration type/name join (FMT-BREAK-056) inside a collection or list pattern follow the same rule? | A — yes; code does not meet it yet (follow-up bug) | yes |
| 2.3 | output question (shape) | Confirm answer 1 for the inputs of #2061 (which recommended the opposite) | A — confirmed | yes |
| 2.4 | output question (shape, neighbour) | Does a line break the formatter writes inside a conditional branch count? | A — it counts (today's output) | yes |

## Cost

Two output-question batches, both shape questions: the first from the spec author before the #2099 draft, the second from the skeptic, which showed that the batch-1 principle was wider than the inputs asked (formatter-inserted line breaks, a join that runs before the collection rewriter, a conflicting open issue). The spec author ran twice: once continued with the batch-1 answer, then fresh after the skeptic because the first agent was large. No repair rounds; the spec checker found nothing. The skeptic was the most expensive spawn: it enumerated the joins and inserted line breaks across every FMT-BREAK-022 construct. The run was triaged as a docs run, but the requirement tag the issue asked for is a compiled attribute, so it was claimed as tests from the start.


Session `8f6e7bc3-d36a-57d8-801f-3746f5f22244`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 12 | 52 | 125 | 26.554 | 4.380 | 6.021.655 | 258.569 | 0 | 258.569 | 52.622 | 105.640 |
| spec-author | 1 | a7e40cc5eae3d01e9 | Spec author for #1291 #2099 | large | medium | 2 | 58 | 118 | 43.372 | 17.826 | 5.284.117 | 143.401 | 143.401 | 0 | 13.550 | 129.853 |
| skeptic | 1 | a85dfe75a6d815683 | Skeptic for #1291 #2099 | large | high | 1 | 54 | 108 | 61.920 | 35.752 | 5.511.755 | 157.436 | 157.436 | 0 | 13.088 | 144.350 |
| spec-author | 2 | ae5efbfe87f3f0856 | Spec author amendment #1291 #2099 | large | medium | 1 | 36 | 72 | 31.471 | 12.008 | 2.677.970 | 110.897 | 110.897 | 0 | 13.807 | 97.092 |
| test-implementer | 1 | a411f22d6409e2549 | Test implementer #1291 #2099 | large | medium | 1 | 42 | 84 | 20.346 | 5.033 | 2.744.951 | 94.254 | 94.254 | 0 | 13.600 | 86.411 |
| cleaner | 1 | ab4b9112648dee206 | Cleaner #1291 #2099 | medium | low | 1 | 5 | 10 | 1.524 | 0 | 85.109 | 24.871 | 24.871 | 0 | 13.445 | 11.428 |
| spec-checker | 1 | ae333468cb24d67e4 | Spec checker #1291 #2099 | medium | medium | 1 | 8 | 16 | 3.809 | 592 | 178.107 | 36.966 | 36.966 | 0 | 13.094 | 23.874 |
| validator | 1 | a8dd66e03a3369de2 | Validator #1291 #2099 | small | low | 2 | 15 | 30 | 5.482 | 934 | 309.599 | 86.643 | 86.643 | 0 | 13.088 | 19.221 |
| issue-manager | 1 | a53ff9417fe92a8d4 | Issue manager follow-ups | medium | medium | 1 | 15 | 30 | 9.744 | 1.184 | 475.015 | 40.238 | 40.238 | 0 | 13.235 | 32.299 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 242 | 507 | 183.663 | 74.999 | 22.240.448 | 764.557 | 505.988 | 258.569 |
| medium | 28 | 56 | 15.077 | 1.776 | 738.231 | 102.075 | 102.075 | 0 |
| small | 15 | 30 | 5.482 | 934 | 309.599 | 86.643 | 86.643 | 0 |
| **Total** | 285 | 593 | 204.222 | 77.709 | 23.288.278 | 953.275 | 694.706 | 258.569 |

## Decisions taken

Nine (lane; narrowing the FMT-BREAK-018 `Why:`; dropping two met goals of #1291; the skeptic's wording choices; FMT-BREAK-022 as the one statement of which line breaks count, with FMT-BREAK-039/-040/-041/-053 referring to it; a covering test tagged FMT-BREAK-022; no change doc; no second skeptic run on the amendment; no tests for the two cases today's code does not meet). The one worth seeing: answer 2.2 is stated in FMT-BREAK-022 as a plain requirement although the code does not meet it yet, with no covering test in this run; #2128 carries the fix.

## Suggestions

- A shape question's first batch showed only joined line breaks; the skeptic then found inserted line breaks and a join with a different rewriter order. When a shape question asks "which line breaks count", the spec author could enumerate both removed and inserted line breaks before the first batch, which would have saved the second stop.
- The triage comment called this a docs run although #2099's "Done when" asked for a compiled requirement tag; triage could check `Done when` against the lane-check table.
