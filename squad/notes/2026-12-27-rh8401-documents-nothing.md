# rh8401-documents-nothing

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #1341 |
| Pull request | #2509 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | escalation 4 and output question | Does RH8401 report a `///` comment with XML that documents nothing, although a change doc says "RH8401 is unchanged"? | A, reported with a fix | Yes |
| 2 | output question | Also where it looks like misplaced documentation (local function, behind an attribute list, detached)? | A, reported with a fix | Yes |
| 3 | output question | Is a `/** */` comment that documents nothing reported? | A, no | Yes |

## Cost

One stop, before the first role: the intake check showed that eight of the issue's nine rules already behaved as asked. Two repair rounds, both from the audit, none from a validator failure.

- Round 1: next to a conditional directive, the new reports let the fix remove documentation of another build. The refusal was decided twice, because the first condition missed three members that the spec author then found.
- Round 2: the search for a directive that round 1 added recursed (a stack overflow on deep chains) and ran once per diagnostic.

The spec author ran four times: the draft, the amendment after the skeptic, one header row of the change doc, and the spec of round 1 (continued once for the wider refusal). The second audit was the longest role after the validator; it compared the documentation of every declaration over random documents in four builds.

## Usage

Session `ea615a84-b696-589a-9ba6-4ba0ce9e3fb0`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 24 | 63 | 119 | 47.753 | 6.596 | 12.837.034 | 237.592 | 0 | 237.592 | 70.685 | 212.066 | 0:13:11 |
| spec-author | 1 | a344e9d16e182647f | Spec and change doc RH8401 | large | medium | 1 | 12 | 24 | 24.128 | 8.214 | 1.207.370 | 158.878 | 158.878 | 0 | 15.592 | 150.190 | 0:08:35 |
| skeptic | 1 | a2f3e6a0e60e2cd16 | Challenge RH8401 spec diff | large | high | 1 | 13 | 26 | 32.390 | 15.405 | 1.424.731 | 172.373 | 172.373 | 0 | 15.176 | 163.641 | 0:05:39 |
| spec-author | 2 | a0178f3e09b6896a2 | Amend RH8401 spec | large | medium | 1 | 9 | 18 | 13.503 | 3.902 | 456.756 | 81.024 | 81.024 | 0 | 15.822 | 72.106 | 0:04:38 |
| test-implementer | 1 | a773d2c11db165d9d | Write RH8401 tests | large | medium | 1 | 16 | 32 | 29.350 | 8.330 | 1.802.638 | 324.214 | 324.214 | 0 | 15.669 | 158.461 | 0:15:03 |
| implementer | 1 | a0f08a2cfa577dd36 | Implement RH8401 change | large | medium | 1 | 8 | 16 | 9.210 | 1.954 | 398.792 | 79.289 | 79.289 | 0 | 15.655 | 70.537 | 0:04:43 |
| cleaner | 1 | a7c0ef7b080c8cd41 | Format and warning-free build | medium | low | 1 | 6 | 12 | 2.339 | 397 | 133.731 | 23.088 | 23.088 | 0 | 15.568 | 14.425 | 0:02:17 |
| spec-checker | 1 | a980f735265d489bd | Check RH8401 specs and docs | medium | medium | 1 | 10 | 20 | 14.261 | 9.016 | 686.971 | 110.312 | 110.312 | 0 | 15.122 | 101.635 | 0:03:57 |
| spec-author | 3 | a82f737a14a253383 | Correct change doc header row | large | medium | 1 | 6 | 12 | 2.637 | 371 | 153.908 | 36.626 | 36.626 | 0 | 15.480 | 28.050 | 0:02:19 |
| auditor | 1 | a246b8ff375f018c2 | Full audit of RH8401 change | large | high | 1 | 12 | 24 | 28.440 | 13.956 | 1.297.480 | 186.175 | 186.175 | 0 | 15.272 | 177.345 | 0:04:53 |
| spec-author | 4 | a6281fefffedf2af4 | Spec repair for conditional directives | large | medium | 2 | 13 | 28 | 30.891 | 10.136 | 939.258 | 111.691 | 111.691 | 0 | 15.817 | 102.778 | 0:08:53 |
| test-implementer | 2 | ae5e46ecafbf9e3d4 | Tests for RH8401-009 repair | large | medium | 1 | 9 | 18 | 15.903 | 3.540 | 613.673 | 109.117 | 109.117 | 0 | 15.735 | 100.288 | 0:05:55 |
| implementer | 2 | aac0f882eadb51195 | Implement RH8401-009 repair | large | medium | 1 | 6 | 12 | 5.316 | 487 | 208.764 | 53.129 | 53.129 | 0 | 15.644 | 44.388 | 0:03:28 |
| cleaner | 2 | a55e21ee2e15940b7 | Clean the RH8401 repair | medium | low | 1 | 7 | 14 | 2.458 | 263 | 159.367 | 23.308 | 23.308 | 0 | 15.582 | 14.631 | 0:02:41 |
| spec-checker | 2 | a786f2cb6b2d0da2f | Spec check of the repair | medium | medium | 1 | 9 | 18 | 6.465 | 3.115 | 433.471 | 82.032 | 82.032 | 0 | 15.186 | 73.291 | 0:02:47 |
| auditor | 2 | abde9c83ec5930bca | Audit the RH8401 repair | large | high | 1 | 16 | 32 | 33.113 | 13.292 | 1.809.570 | 357.892 | 357.892 | 0 | 15.322 | 177.742 | 0:18:26 |
| test-implementer | 3 | a09ab78f28e9ded9c | Tests for stack and cost finding | large | medium | 1 | 12 | 24 | 25.175 | 7.616 | 1.034.660 | 133.388 | 133.388 | 0 | 15.771 | 123.461 | 0:10:05 |
| implementer | 3 | a099b09fbd9773397 | Repair stack and cost finding | large | medium | 1 | 7 | 14 | 5.913 | 1.033 | 251.174 | 56.488 | 56.488 | 0 | 15.638 | 46.694 | 0:03:54 |
| cleaner | 3 | ad0218ca570aeed30 | Clean the second repair | medium | low | 1 | 8 | 16 | 2.623 | 564 | 224.817 | 41.925 | 41.925 | 0 | 15.589 | 26.338 | 0:02:41 |
| spec-checker | 3 | a6f65be218319e3f1 | Spec check of second repair | medium | medium | 1 | 8 | 16 | 5.854 | 2.799 | 337.103 | 74.519 | 74.519 | 0 | 15.159 | 59.362 | 0:02:45 |
| auditor | 3 | a254e141f5468dc53 | Audit the second repair | large | high | 1 | 15 | 30 | 30.161 | 13.146 | 1.559.567 | 161.875 | 161.875 | 0 | 15.418 | 146.459 | 0:09:39 |
| validator | 1 | ab8bdfc6846923ea2 | Full build and test run | small | low | 1 | 12 | 24 | 5.208 | 1.003 | 230.792 | 105.452 | 105.452 | 0 | 15.126 | 19.630 | 0:31:30 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 217 | 429 | 333.883 | 107.978 | 25.995.375 | 2.259.751 | 2.022.159 | 237.592 |
| medium | 48 | 96 | 34.000 | 16.154 | 1.975.460 | 355.184 | 355.184 | 0 |
| small | 12 | 24 | 5.208 | 1.003 | 230.792 | 105.452 | 105.452 | 0 |
| **Total** | 277 | 549 | 373.091 | 125.135 | 28.201.627 | 2.720.387 | 2.482.795 | 237.592 |

## Time

Durations per spawn stand in the `Duration` column above.

From the timing log:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| spec-author | 1 (166) | Architecture 4 | – | 408 |
| test-implementer | – | Architecture 4 | Analyzer 15, Formatter 5 | 828 |
| implementer | – | Architecture 3 | Analyzer 9, Formatter 2 | 584 |
| cleaner | 3 (172) | Architecture 3 | Analyzer 8, Formatter 5 | 255 |
| spec-checker | – | Architecture 3 | Analyzer 2 | 394 |
| lead | 2 (119) | – | – | – |
| auditor | – | Architecture 1 | Analyzer 3, Formatter 1 | 172 |
| validator | 1 (73) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | SelfHosting 1 | 1366 |

## Decisions taken

Eleven. The ones the maintainer may want to see are in the pull request: no fix for a comment with XML in a file that holds an `#if`, the safe fixes given up for rare shapes, and `/// <auto-generated/>`.

## Suggestions

- Conditional directives were in no handover before the first audit, although SHARED-FIX-009 and the failure classes FC-005 and FC-020 name them. When a run widens what a rule with a code fix reports, the skeptic could always run the new reports next to an `#if`.
- A repair that adds a search over the whole document could be checked against FC-046 (recursion, and work per diagnostic) by the implementer before the handover; that would have avoided round 2.
