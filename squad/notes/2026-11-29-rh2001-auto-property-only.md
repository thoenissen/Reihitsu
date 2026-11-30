# rh2001-auto-property-only

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issue #1299 |
| Pull request | #2035 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Do `(field)`, `field!` (and initially `@value`) count as adding no logic? | Only exact forms count; neither reported | Yes |
| 2 | output question (shape) | Trivial `partial` property with `field` accessors | Never report partial properties | Yes |
| 3 | output question | Setter assigning `@value` / `value` (conflict of answer 1 with SHARED-DIAG-002, found by the auditor) | Reported like `value` | Yes, after the maintainer asked back whether `@value` is a field |

## Cost

Stops: two output-question batches (pre-test batch of 2, one question from the first audit). Repair rounds: one (audit 1: `@value` compared by spelling against SHARED-DIAG-002, a private copy of `IsAccessorWithoutBody` (FC-015), rule page missing `init` and `=> field;` forms). The spec author ran three times (draft, amendment after answers, repair), the test implementer, implementer, cleaner, spec checker and auditor twice each. No issue manager: no follow-up candidates. The most expensive spawns were the first audit, the skeptic, and the first test implementer.

## Usage

Session `58a2dc33-11c0-54e5-9415-4d222009b3ac`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 63 | 157 | 26.079 | 2.736 | 7.122.536 | 126.787 | 0 | 126.787 | 52.953 | 103.524 |
| spec-author | 1 | ab161613a14ad9955 | Spec author for #1299 | large | medium | 1 | 27 | 54 | 31.255 | 14.570 | 1.862.703 | 100.793 | 100.793 | 0 | 14.318 | 93.434 |
| skeptic | 1 | aafb0080d8ab9f6af | Skeptic for #1299 | large | high | 1 | 34 | 68 | 40.649 | 23.027 | 3.150.617 | 141.649 | 141.649 | 0 | 13.874 | 134.274 |
| spec-author | 2 | a43deb5fe385b2bac | Spec author amendment #1299 | large | medium | 1 | 20 | 40 | 15.274 | 3.660 | 961.400 | 65.262 | 65.262 | 0 | 14.528 | 57.693 |
| test-implementer | 1 | a493e1be16d083968 | Test implementer for #1299 | large | medium | 1 | 41 | 82 | 45.591 | 12.069 | 3.209.058 | 123.794 | 123.794 | 0 | 14.328 | 116.427 |
| implementer | 1 | a5c3930a4ca958d58 | Implementer for #1299 | large | medium | 1 | 20 | 40 | 10.989 | 2.401 | 792.669 | 46.879 | 46.879 | 0 | 14.288 | 39.549 |
| cleaner | 1 | ac5dfabf3bfe24a21 | Cleaner for #1299 | medium | low | 1 | 4 | 8 | 1.279 | 0 | 57.581 | 13.320 | 13.320 | 0 | 13.686 | 6.034 |
| spec-checker | 1 | a5e9f7167566eee21 | Spec checker for #1299 | medium | medium | 1 | 5 | 10 | 3.645 | 592 | 116.724 | 38.800 | 38.800 | 0 | 13.251 | 31.489 |
| auditor | 1 | add80ad364075b226 | Auditor for #1299 | large | high | 1 | 36 | 72 | 40.725 | 27.186 | 3.478.979 | 158.295 | 158.295 | 0 | 13.859 | 150.933 |
| spec-author | 3 | aa26ae6da2841ab43 | Spec author repair round 1 | large | medium | 1 | 15 | 30 | 12.413 | 2.393 | 586.421 | 56.184 | 56.184 | 0 | 14.521 | 41.665 |
| test-implementer | 2 | a878f6fda59f145d9 | Test implementer repair 1 | large | medium | 1 | 13 | 26 | 10.519 | 1.932 | 520.779 | 51.223 | 51.223 | 0 | 14.445 | 43.094 |
| implementer | 2 | aa86876d2d84ef966 | Implementer repair 1 | large | medium | 1 | 12 | 24 | 6.692 | 414 | 376.239 | 89.255 | 89.255 | 0 | 14.493 | 39.755 |
| cleaner | 2 | a4c48024d84bb1fff | Cleaner repair 1 | medium | low | 1 | 5 | 10 | 1.553 | 0 | 72.113 | 20.314 | 20.314 | 0 | 13.693 | 6.623 |
| spec-checker | 2 | a95dfba3a13659bed | Spec checker repair 1 | medium | medium | 1 | 7 | 14 | 3.043 | 127 | 198.199 | 44.049 | 44.049 | 0 | 13.305 | 30.746 |
| auditor | 2 | ac6a42adfe1f30a29 | Auditor repair 1 | large | high | 1 | 17 | 34 | 12.789 | 4.954 | 979.741 | 88.419 | 88.419 | 0 | 13.966 | 74.455 |
| validator | 1 | abfe5b66e7a316402 | Validator for #1299 | small | low | 1 | 8 | 16 | 3.157 | 275 | 127.808 | 40.339 | 40.339 | 0 | 13.216 | 10.935 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 298 | 627 | 252.975 | 95.342 | 23.041.142 | 1.048.540 | 921.753 | 126.787 |
| medium | 21 | 42 | 9.520 | 719 | 444.617 | 116.483 | 116.483 | 0 |
| small | 8 | 16 | 3.157 | 275 | 127.808 | 40.339 | 40.339 | 0 |
| **Total** | 327 | 685 | 265.652 | 96.336 | 23.613.567 | 1.205.362 | 1.078.575 | 126.787 |

## Decisions taken

Nine, recorded in the run's lead notes. Worth a look: decisions 6/7 (the rule page keeps the partial-property exemption and the list of exact `field` forms despite `create-rule-doc` keeping exceptions in the spec), and decision 8 (the code fix's own copy of the "accessor without body" check was switched to the Core helper as an adjacent fix).

## Suggestions

- Output question 1 bundled `@value` with `(field)`/`field!` without saying that SHARED-DIAG-002 decides spellings of a name for every rule; the maintainer answered, and the first audit had to reopen it. The spec author and skeptic could check each proposed option against the shared diagnostic requirements (`sdd/specs/shared/diagnostics.md`) before an option reaches an output question, and name a conflicting shared requirement in the question.
