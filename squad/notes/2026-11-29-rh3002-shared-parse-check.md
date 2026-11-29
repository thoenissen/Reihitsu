# rh3002-shared-parse-check

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issues #1603, #877 |
| Pull request | #2036 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None. Every visible change the run makes is demanded by unchanged requirements (RH3002-004, RH3002-006, SHARED-DIAG-011, SHARED-FIX-003).

## Cost

- Lane: bug fix; spec author skipped (no clarification needed), issue manager skipped (no follow-up candidates).
- Stops: none.
- Repair rounds: 1. The first audit found that the new parse-check veto made RH3002 throw (`AD0001`) on a pair at the deep end of a ~20000-term chain, because Roslyn's `ReplaceNodes` recurses per level; the round refused that rare class by letting the guards' decision stand when the stack guard trips. It also fixed a bound-test helper that counted `AD0001` as a diagnostic, and a stale comment.
- Most expensive spawns: the skeptic (sweep of 23000 random statements, cost measurements) and the first audit (probes on base and head trees).

## Usage

Session `39540305-c286-59b6-8ef5-f98fa4af9354`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 51 | 122 | 24.508 | 4.334 | 5.843.357 | 126.291 | 0 | 126.291 | 52.964 | 102.797 |
| skeptic | 1 | a6cf318c549370c89 | Skeptic for 1603/877 | large | high | 1 | 66 | 132 | 89.954 | 49.327 | 8.886.005 | 225.973 | 225.973 | 0 | 13.828 | 212.147 |
| test-implementer | 1 | aaeb4c1e71918d44d | Test implementer 1603/877 | large | medium | 1 | 44 | 88 | 46.861 | 15.587 | 4.704.447 | 151.906 | 151.906 | 0 | 14.241 | 144.626 |
| implementer | 1 | a7231053eac664214 | Implementer 1603/877 | large | medium | 1 | 29 | 58 | 25.649 | 9.596 | 1.804.394 | 170.729 | 170.729 | 0 | 14.286 | 80.968 |
| cleaner | 1 | a77bdde60f4574230 | Cleaner 1603/877 | medium | low | 1 | 4 | 8 | 1.234 | 0 | 61.286 | 15.418 | 15.418 | 0 | 13.645 | 8.173 |
| spec-checker | 1 | ac5e357c801a360a7 | Spec checker 1603/877 | medium | medium | 1 | 6 | 12 | 2.904 | 220 | 139.621 | 30.904 | 30.904 | 0 | 13.195 | 23.649 |
| auditor | 1 | a3a8fac3a758d6659 | Auditor 1603/877 | large | high | 1 | 39 | 78 | 56.450 | 36.826 | 4.125.403 | 294.994 | 294.994 | 0 | 13.804 | 167.020 |
| test-implementer | 2 | afbc652b3619c1592 | Repair tests round 1 | large | medium | 1 | 14 | 28 | 8.462 | 2.010 | 538.812 | 45.867 | 45.867 | 0 | 14.287 | 38.541 |
| implementer | 2 | a8e29c4b583fa4f0a | Repair implementer round 1 | large | medium | 1 | 12 | 24 | 5.772 | 388 | 332.234 | 79.808 | 79.808 | 0 | 14.296 | 30.314 |
| cleaner | 2 | a41e0ce7e460a56a5 | Cleaner repair round 1 | medium | low | 1 | 5 | 10 | 1.349 | 0 | 89.833 | 17.573 | 17.573 | 0 | 13.676 | 10.297 |
| spec-checker | 2 | a84b455efc89d8e14 | Spec checker repair round 1 | medium | medium | 1 | 5 | 10 | 2.192 | 43 | 90.498 | 22.186 | 22.186 | 0 | 13.221 | 14.905 |
| auditor | 2 | ac81d1fb6b6f3dfd0 | Auditor repair round 1 | large | high | 1 | 28 | 56 | 23.840 | 11.213 | 1.636.310 | 141.075 | 141.075 | 0 | 13.871 | 75.583 |
| validator | 1 | a1be54dc5d178c27b | Validator 1603/877 | small | low | 1 | 10 | 20 | 3.871 | 418 | 176.483 | 48.760 | 48.760 | 0 | 13.189 | 13.127 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 283 | 586 | 281.496 | 129.281 | 27.870.962 | 1.236.643 | 1.110.352 | 126.291 |
| medium | 20 | 40 | 7.679 | 263 | 381.238 | 86.081 | 86.081 | 0 |
| small | 10 | 20 | 3.871 | 418 | 176.483 | 48.760 | 48.760 | 0 |
| **Total** | 313 | 646 | 293.046 | 129.962 | 28.428.683 | 1.371.484 | 1.245.193 | 126.291 |

## Decisions taken

16. Those the maintainer may want to see:

- RH3002's private scanner stays; the shared `RewriteParseUtilities.ParsesAsWritten` backs it as a veto on every pair the guards would report, instead of replacing it (#1603's "no private copy" and #877 item 1's "replace" narrowed), because a single-pair re-parse cannot decide Fix All's joint result or which of two pairs is reported.
- For `await ((task))` as the first `for` initializer, the inner pair is reported and the outer stays, read from RH3002-006's general clause; the fixed text is the same under either reading.
- #877 item 4 (fixture hygiene) was dropped.
- The veto costs about 1–2 ms per reported pair in realistic members, but grows with reported pairs × member size: one statement of 5000 `F((a))` terms takes about 88 s instead of 1.7 s.

## Suggestions

- The skeptic flagged that the veto puts a recursive comparison on the analyzer path, and the run bounded it; the first audit then found a second recursion inside Roslyn's own `ReplaceNodes`. A failure-class matrix row for "stack depth on the analyzer path, every recursive Roslyn API called per node" would have let the test implementer cover the deep-end position in the first round.
