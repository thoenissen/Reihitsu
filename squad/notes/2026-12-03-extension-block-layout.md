# extension-block-layout

| | |
|---|---|
| Date | 2026-12-03 |
| Run | issues #1785, #1636 |
| Pull request | #2067 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Extension-block braces start their own lines | A | yes |
| 2 | output question | Each `where` clause of an extension block starts its own line | A | yes |
| 3 | output question | Empty extension block: braces on two lines, or semicolon form | A (braces) | yes |
| 4 | output question | RH5110 reports and fixes extension-block constraint clauses | A | yes |
| 5 | output question | RH5404 fix offered for an extension block | A | yes |
| 6 | output question | RH5404 fix on an enclosing type lays out its extension blocks | A | yes |

## Cost

One stop (the output-question batch before the test implementer). The issues' own change (two formatter kind lists, one RH5110 registration, one removed RH5404 guard) passed its first audit for #1785 and needed one spec-only repair round before it. Almost all further cost came from RH5110: the run added extension blocks to a rule whose `where` column is anchored at the declaration's first token while the formatter anchors at the line start. Audits 13, 19, 28, 32 found, in turn, a comment in front of the first token, a multi-line comment tail and a label, a comment between two members, and two drifts of a restated shared-line rule. Rounds: repair 1 (change doc), repair 2 (first refusal), architecture round (refusal by cause, widened once from the test implementer's finding), repair 3 (spec text and a comment), architecture round (spec cites the shared-line rule instead of restating it). Five audits (large tier, high effort) are the biggest item; spec author ran nine times, test implementer seven. Two tests were wrong against unchanged requirements (a line-ending fallback, an empty class turned into a semicolon form) and were corrected without a question.

## Usage

Session `6944096b-d9bc-531f-b1a8-5464fb1a32e4`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 29 | 136 | 344 | 57.313 | 8.605 | 21.514.236 | 347.289 | 0 | 347.289 | 52.968 | 190.921 |
| spec-author | 1 | a57a2d8c2af02f31e | Spec author for extension-block-layout | large | medium | 1 | 56 | 112 | 41.498 | 15.562 | 5.926.477 | 163.854 | 163.854 | 0 | 13.759 | 150.097 |
| skeptic | 1 | a2d8240e474c6dda6 | Skeptic for extension-block-layout | large | high | 1 | 57 | 114 | 57.003 | 30.757 | 6.240.369 | 176.315 | 176.315 | 0 | 13.336 | 162.981 |
| spec-author | 2 | a9381d45b9c90cbc5 | Spec author: record answers, accept doc | large | medium | 1 | 12 | 24 | 5.432 | 517 | 333.149 | 42.654 | 42.654 | 0 | 13.885 | 28.771 |
| test-implementer | 1 | abf33f9153aadf490 | Test implementer for extension-block-layout | large | medium | 2 | 67 | 134 | 67.080 | 18.779 | 9.368.525 | 440.102 | 440.102 | 0 | 13.817 | 217.977 |
| spec-author | 3 | a8706318c593adc60 | Spec author: RH5404-004 adjacent fix | large | medium | 1 | 8 | 16 | 4.579 | 906 | 215.023 | 33.005 | 33.005 | 0 | 13.912 | 24.850 |
| test-implementer | 2 | adfa555e34863b80b | Test implementer: RH5404-004 test | large | medium | 1 | 9 | 18 | 4.077 | 383 | 231.085 | 28.034 | 28.034 | 0 | 13.826 | 20.610 |
| implementer | 1 | af0b9b633d990e855 | Implementer for extension-block-layout | large | medium | 1 | 29 | 58 | 13.784 | 1.287 | 1.812.259 | 174.997 | 174.997 | 0 | 13.815 | 79.344 |
| test-implementer | 3 | aedeea6db17490df8 | Test implementer: fix CRLF row | large | medium | 1 | 10 | 20 | 6.033 | 1.272 | 310.388 | 40.887 | 40.887 | 0 | 13.879 | 32.765 |
| cleaner | 1 | a2e6cddbe4570d86f | Cleaner for extension-block-layout | medium | low | 1 | 6 | 12 | 1.434 | 0 | 80.929 | 18.136 | 18.136 | 0 | 13.684 | 4.454 |
| spec-checker | 1 | ae829e112a4554a9a | Spec checker for extension-block-layout | medium | medium | 1 | 9 | 18 | 4.495 | 901 | 321.620 | 55.724 | 55.724 | 0 | 13.262 | 42.464 |
| spec-author | 4 | a241b7f84c0820cf8 | Spec author: repair round 1 | large | medium | 1 | 8 | 16 | 2.846 | 223 | 182.095 | 26.141 | 26.141 | 0 | 13.687 | 18.854 |
| spec-checker | 2 | af963cb4225559273 | Spec checker re-run, round 1 | medium | medium | 1 | 4 | 8 | 1.280 | 0 | 60.207 | 15.615 | 15.615 | 0 | 13.255 | 8.301 |
| auditor | 1 | a46519a86b5850d7a | Auditor for extension-block-layout | large | high | 1 | 46 | 92 | 40.108 | 20.885 | 6.296.875 | 215.770 | 215.770 | 0 | 13.359 | 207.707 |
| spec-author | 5 | ac489eeb069769f84 | Spec author: repair round 2 | large | medium | 1 | 24 | 48 | 19.279 | 7.032 | 1.267.884 | 69.960 | 69.960 | 0 | 13.857 | 62.503 |
| test-implementer | 4 | a215730a024fdce67 | Test implementer: repair round 2 | large | medium | 1 | 21 | 42 | 20.887 | 3.873 | 1.005.697 | 69.283 | 69.283 | 0 | 13.765 | 61.275 |
| implementer | 2 | aa615e31da953f48c | Implementer: repair round 2 | large | medium | 1 | 15 | 30 | 8.424 | 2.996 | 548.847 | 97.969 | 97.969 | 0 | 13.743 | 43.417 |
| cleaner | 2 | a48153b04d6aa05b7 | Cleaner: repair round 2 | medium | low | 1 | 4 | 8 | 1.202 | 0 | 61.194 | 24.723 | 24.723 | 0 | 13.698 | 11.027 |
| spec-checker | 3 | a00963d57709c5cb2 | Spec checker: repair round 2 | medium | medium | 1 | 6 | 12 | 2.476 | 278 | 122.160 | 34.462 | 34.462 | 0 | 13.288 | 21.176 |
| auditor | 2 | a76a7b86394992f40 | Auditor: repair round 2 | large | high | 1 | 47 | 94 | 46.682 | 27.289 | 4.016.651 | 145.941 | 145.941 | 0 | 13.376 | 132.567 |
| spec-author | 6 | ad005551699f6a304 | Spec author: architecture refusal | large | medium | 1 | 25 | 50 | 26.151 | 10.093 | 1.430.226 | 85.901 | 85.901 | 0 | 13.911 | 77.747 |
| test-implementer | 5 | a29a98fb2d7b6aa71 | Test implementer: architecture refusal | large | medium | 1 | 26 | 52 | 35.351 | 11.274 | 1.974.411 | 116.302 | 116.302 | 0 | 13.815 | 108.889 |
| spec-author | 7 | ad512bcf15b1d3d66 | Spec author: widen RH5110-006 | large | medium | 1 | 22 | 44 | 21.510 | 7.358 | 1.230.332 | 79.512 | 79.512 | 0 | 13.859 | 72.053 |
| test-implementer | 6 | a73a9e1b7cae5f319 | Test implementer: widened RH5110-006 | large | medium | 1 | 31 | 62 | 29.540 | 7.558 | 1.905.821 | 91.860 | 91.860 | 0 | 13.835 | 84.427 |
| implementer | 3 | a4852580c557c46f0 | Implementer: widened RH5110-006 | large | medium | 1 | 22 | 44 | 11.732 | 2.588 | 944.593 | 123.599 | 123.599 | 0 | 13.759 | 56.374 |
| test-implementer | 7 | a562eca046096f33e | Test implementer: fix disputed test | large | medium | 1 | 9 | 18 | 4.386 | 556 | 230.268 | 30.412 | 30.412 | 0 | 13.838 | 22.976 |
| cleaner | 3 | adf7e5321519cb2b1 | Cleaner: architecture round | medium | low | 1 | 10 | 20 | 3.456 | 70 | 206.831 | 21.005 | 21.005 | 0 | 13.811 | 13.595 |
| spec-checker | 4 | a9d1121fd22b57164 | Spec checker: architecture round | medium | medium | 1 | 7 | 14 | 3.196 | 382 | 197.471 | 43.995 | 43.995 | 0 | 13.293 | 36.643 |
| auditor | 3 | a412b256a010ec644 | Auditor: architecture round | large | high | 1 | 46 | 92 | 53.444 | 32.474 | 4.965.147 | 173.962 | 173.962 | 0 | 13.389 | 166.511 |
| spec-author | 8 | af6aeb7ef9f993091 | Spec author: repair round 3 | large | medium | 1 | 24 | 48 | 15.116 | 4.758 | 1.079.797 | 63.519 | 63.519 | 0 | 13.793 | 56.126 |
| cleaner | 4 | a7e0a3e24dc6602ff | Cleaner: repair round 3 | medium | low | 1 | 5 | 10 | 1.788 | 0 | 71.787 | 21.582 | 21.582 | 0 | 13.796 | 7.788 |
| spec-checker | 5 | ab88303744ff8b58b | Spec checker: repair round 3 | medium | medium | 1 | 5 | 10 | 1.863 | 189 | 99.798 | 32.742 | 32.742 | 0 | 13.267 | 19.477 |
| auditor | 4 | a64bc67ec5ee5833e | Auditor: repair round 3 | large | high | 1 | 21 | 42 | 23.176 | 12.632 | 1.032.872 | 89.251 | 89.251 | 0 | 13.393 | 75.860 |
| spec-author | 9 | ae359db104bdfa5e9 | Spec author: remove restated rule | large | medium | 1 | 21 | 42 | 13.268 | 4.724 | 913.755 | 58.332 | 58.332 | 0 | 13.798 | 50.934 |
| spec-checker | 6 | af50b5b707706955e | Spec checker: finding 6 round | medium | medium | 1 | 6 | 12 | 2.208 | 60 | 118.352 | 32.693 | 32.693 | 0 | 13.250 | 19.445 |
| auditor | 5 | a71633d518409bb08 | Auditor: finding 6 round | large | high | 1 | 23 | 46 | 25.389 | 15.434 | 1.178.245 | 83.937 | 83.937 | 0 | 13.340 | 70.599 |
| issue-manager | 1 | acd95bf4db257c671 | Issue manager: follow-ups | medium | medium | 1 | 9 | 18 | 4.876 | 668 | 205.571 | 33.331 | 33.331 | 0 | 13.370 | 19.963 |
| validator | 1 | a390c45e9a19a1cb8 | Validator on final tree | small | low | 2 | 11 | 22 | 4.834 | 498 | 203.361 | 84.579 | 84.579 | 0 | 13.223 | 18.099 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 815 | 1.702 | 654.088 | 249.815 | 76.155.027 | 3.068.788 | 2.721.499 | 347.289 |
| medium | 71 | 142 | 28.274 | 2.548 | 1.545.920 | 334.008 | 334.008 | 0 |
| small | 11 | 22 | 4.834 | 498 | 203.361 | 84.579 | 84.579 | 0 |
| **Total** | 897 | 1.866 | 687.196 | 252.861 | 77.904.308 | 3.487.375 | 3.140.086 | 347.289 |

## Decisions taken

25 rows. The ones a reviewer could reasonably overrule: RH5110 stops reporting a declaration that has comment text or its own label directly in front of it on its line, for every kind it reports (rows 11, 12, 16), rather than aligning RH5110's column anchor with the formatter's; the RH5404-004 spec now names the extension block (row 9, spec follows existing code); the issues' "one owner of the kind set" goals were dropped (rows 2, 7, 8).

## Suggestions

- A rule whose analyzer computes a column the formatter also computes (RH5110's `where` column) should get the failure-class enumeration "what can stand in front of the anchor token on its line" from the skeptic before the first audit; here it took three audits to reach the cause.
- A spec requirement that describes what a shared fix helper does should cite the requirement that owns the helper's rule from the first draft; restating it as token lists drifted twice.
