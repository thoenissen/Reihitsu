# param-typevar-list-placement

| | |
|---|---|
| Date | 2026-12-19 |
| Run | issues #1557, #1131 (published, rejected by the maintainer, reworked as a behavior change) |
| Pull request | #2329 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | `param:`/`typevar:` list on a declaration starts its own line like every list | A | yes |
| 2 | output question | such a list with several attributes is split like any declaration list | A | yes |
| 3 | output question | accessors: multi-line accessor list lays it out like any list; one-line list unchanged | A | yes |
| 4 | output question | RH5523/RH5524 check only lists whose owner is a parameter | A | yes |

All four were asked only after publishing: the first pass decided the placement itself as a "rare shape" (no `param:`/`typevar:` list in `src/` or Scruffy) and wrote today's output down. The maintainer rejected it: the target of an attribute list must not matter, and asked why it was not asked. Two signs were ignored: the issue said a wrong-looking confirmed output becomes an output question, and the output contradicted the first sentence of FMT-BREAK-027.

## Cost

One stop after publishing (the maintainer's rejection, four output questions), no escalation, no repair round. The first pass (tests lane: spec author ×2, skeptic, test implementer, cleaner, spec checker, validator) was thrown away in substance; the second pass ran the behavior-change lane: spec author ×2, skeptic, test implementer ×2 (one correction of 11 tests with a wrong column and a wrong verifier), implementer (one production line), cleaner ×2 (second: one comment after the audit, proven text-only), spec checker, auditor, validator. The expensive spawns were the second test implementer and the implementer (about 35 minutes each, mostly full analyzer runs of 12–13 minutes) and the skeptics.

## Usage

Session `89a0b838-5d76-5745-9277-6e475c683e16`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 35 | 120 | 256 | 50.117 | 7.298 | 21.514.730 | 251.379 | 0 | 251.379 | 68.715 | 188.944 | 0:13:49 |
| spec-author | 1 | ad28794b06e96f280 | Spec author for #1557, #1131 | large | medium | 1 | 48 | 96 | 45.680 | 24.606 | 5.153.662 | 174.057 | 174.057 | 0 | 15.322 | 158.737 | 0:10:11 |
| skeptic | 1 | a10f486a54e32d5ac | Skeptic for #1557, #1131 | large | high | 1 | 57 | 114 | 51.863 | 27.728 | 6.224.069 | 176.668 | 176.668 | 0 | 14.898 | 161.772 | 0:12:16 |
| spec-author | 2 | a8f37c6caddf03bae | Spec author amendment | large | medium | 1 | 26 | 52 | 16.457 | 3.859 | 1.439.123 | 73.956 | 73.956 | 0 | 15.449 | 58.509 | 0:05:25 |
| test-implementer | 1 | a1a52686b0e695630 | Test implementer for #1557, #1131 | large | medium | 1 | 37 | 74 | 34.229 | 7.491 | 3.145.063 | 120.052 | 120.052 | 0 | 15.339 | 110.558 | 0:07:04 |
| cleaner | 1 | a238d791228ca288a | Cleaner for #1557, #1131 | medium | low | 1 | 5 | 10 | 1.849 | 0 | 94.904 | 27.787 | 27.787 | 0 | 15.299 | 12.490 | 0:01:28 |
| spec-checker | 1 | a2cf486398bfea50c | Spec checker for #1557, #1131 | medium | medium | 1 | 9 | 18 | 3.468 | 235 | 270.821 | 44.420 | 44.420 | 0 | 14.852 | 29.570 | 0:02:18 |
| validator | 1 | af4dd9cc1122a5ff2 | Validator for #1557, #1131 | small | low | 1 | 10 | 20 | 4.208 | 675 | 160.283 | 121.527 | 121.527 | 0 | 14.865 | 18.185 | 0:31:58 |
| spec-author | 3 | abac0fbfc7839c423 | Spec author: maintainer change | large | medium | 4 | 70 | 140 | 71.731 | 30.928 | 9.429.082 | 216.890 | 216.890 | 0 | 15.700 | 201.192 | 0:18:14 |
| skeptic | 2 | a16c33766ebed4b69 | Skeptic: maintainer change | large | high | 2 | 61 | 122 | 67.809 | 38.267 | 8.680.762 | 398.749 | 398.749 | 0 | 15.207 | 212.091 | 0:21:34 |
| spec-author | 4 | a43fa24a56cf57bd9 | Spec author amendment 2 | large | medium | 2 | 53 | 106 | 29.684 | 9.745 | 5.107.789 | 139.134 | 139.134 | 0 | 15.740 | 123.396 | 0:08:27 |
| test-implementer | 2 | afb8d19c2c46b6b48 | Test implementer: maintainer change | large | medium | 3 | 111 | 222 | 101.836 | 30.930 | 22.754.661 | 314.367 | 314.367 | 0 | 15.695 | 304.517 | 0:35:13 |
| implementer | 1 | adcabbe6696fcf59a | Implementer for #1557 | large | medium | 2 | 47 | 94 | 24.699 | 6.712 | 4.359.359 | 549.373 | 549.373 | 0 | 15.674 | 129.884 | 0:34:10 |
| test-implementer | 3 | a855c63b8c374acb5 | Test implementer: disputed tests | large | medium | 2 | 15 | 30 | 8.562 | 657 | 687.606 | 61.520 | 61.520 | 0 | 15.678 | 51.687 | 0:03:22 |
| cleaner | 2 | aedc831294df01749 | Cleaner: maintainer change | medium | low | 1 | 7 | 14 | 2.338 | 31 | 165.182 | 31.548 | 31.548 | 0 | 15.627 | 15.923 | 0:02:41 |
| spec-checker | 2 | af1b53c0a9055a0a0 | Spec checker: maintainer change | medium | medium | 1 | 13 | 26 | 6.828 | 1.219 | 662.818 | 79.504 | 79.504 | 0 | 15.204 | 64.302 | 0:03:09 |
| auditor | 1 | a0242839a0290c455 | Auditor for #1557, #1131 | large | high | 3 | 60 | 120 | 44.757 | 22.543 | 9.878.605 | 248.911 | 248.911 | 0 | 15.248 | 233.665 | 0:08:46 |
| cleaner | 3 | af61d2222805f240e | Cleaner: comment finding | medium | low | 1 | 5 | 10 | 2.135 | 34 | 113.634 | 34.610 | 34.610 | 0 | 15.745 | 18.867 | 0:00:22 |
| validator | 2 | a12ffa030a445184f | Validator: final tree | small | low | 3 | 14 | 28 | 4.483 | 354 | 381.192 | 113.820 | 113.820 | 0 | 15.212 | 25.749 | 0:11:10 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 705 | 1.426 | 547.424 | 210.764 | 98.374.511 | 2.725.056 | 2.473.677 | 251.379 |
| medium | 39 | 78 | 16.618 | 1.519 | 1.307.359 | 217.869 | 217.869 | 0 |
| small | 24 | 48 | 8.691 | 1.029 | 541.475 | 235.347 | 235.347 | 0 |
| **Total** | 768 | 1.552 | 572.733 | 213.312 | 100.223.345 | 3.178.272 | 2.926.893 | 251.379 |

## Time

Spawn durations are the `Duration` column above. From the timing log of the second pass (the first pass's log was deleted with its work folder; its counts are: builds cleaner 1, validator 1; full test runs Architecture 5, the other projects 1 each by the validator): builds — test implementer 2, implementer 2, cleaner 1, validator 1 (about 1 minute each). Full test runs — Analyzer 3 (test implementer 759 s, implementer 697 s, validator 820 s), Formatter 3, Core 3, Architecture 5, Cli/Tooling/Playground 1 each (validator); focused runs — Formatter 13, Analyzer 6, SelfHosting 1. Summed test time per role: spec author 118 s, test implementer about 1 300 s, implementer about 950 s, cleaner 65 s, spec checker 124 s, validator about 1 280 s.

## Decisions taken

Seventeen rows; after the maintainer's answers the ones worth seeing are: RH5529 and the other attribute rules follow answer 4A by pattern (SHARED-ATTR-028); crossed specifiers (`param:` on a type parameter, `typevar:` on a parameter) keep today's diagnostics as a rare shape; the code-fix outputs that follow the formatter (RH5401, RH5404, RH5408, RH5412–RH5419, RH7101); deleting two deferred entries the answers decide.

## Suggestions

- *Rare shapes are the lead's* let the lead decide a question of principle — whether a whole class of attribute lists follows the general rule — because no corpus file holds the class. A rare-shape decision should be excluded when the output it keeps contradicts an unchanged requirement's main statement, or when the issue itself says a wrong-looking output becomes an output question; such a case is an output question even without a corpus hit.
- The validator's default test run exceeds a foreground shell call's limit (the analyzer tests alone take 12–14 minutes); its role file could say to run it in the background from the start.
