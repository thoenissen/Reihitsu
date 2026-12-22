# embedded-statement-lines

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issues #2250, #2232 |
| Pull request | #2383 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Statements other than `if` behind a label: braces under the first token? | Not answered; superseded by 5 | – |
| 2 | output question | RH5204 accepts both columns for a statement that does not start its line? | A, later withdrawn by 13 | yes, then withdrawn |
| 3 | output question | Empty statement as a loop body starts its own line? | A | yes |
| 4 | output question | Confirm the issue comments' recorded decisions (agent footer) | Asked for examples; superseded by 6 | – |
| 5 | output question | Statement behind a label: label on its own line, or braces under the label? | C (braces under the label) | no (A recommended) |
| 6 | output question | Examples of the embedded-statement rule | yes | yes |
| 7 | output question | Braces for loop/resource bodies in this run? | C (own issue) | yes |
| 8 | output question | RH5204 mixed columns | Superseded by 13 | – |
| 9 | output question | RH5204 keyword column of `else if` / behind a label | Superseded by 13 | – |
| 10 | output question | One-line loop in a switch section braces the switch | A | yes |
| 11 | output question | Which label the RH5403 braces go under | "a label is the first element of a line"; confirmed as 11' | – |
| 12 | output question | RH5403 fix on `while (a) if (…)` | Expected two diagnostics; asked back as 12', answered C | yes |
| 13 | output question | RH5204 checks the formatter's column (confirmation of a new rule) | yes | – |
| 14 | 10 | Declare a comment directly in front of a label's statement unsupported? | B (no) | yes |

## Cost

Five batches of output questions and one escalation 10. The first batches were spent on the shape: the issue comments carried the agent footer, so their decisions had to be confirmed, and the maintainer reshaped the label layout (5C) and RH5204 (13) after first answers. One repair round (audit 1: RH3208 regression on a rare shape, an untested FMT-PIPE-036 output, a structural nit); inside it the refused class was widened twice (decisions 18, 19) and a spec-checker wording finding needed another spec/test pass. `main` moved twice; the second merge collided on requirement IDs (`main` took FMT-BREAK-070–072), which cost a spec-author, test-implementer, cleaner, and spec-checker pass. Disputed tests after the first implementer pass cost one test-implementer spawn. The expensive spawns were the skeptic, the full audit, the test implementer, and the full spec draft (each over 200 thousand tokens of context growth). The validator found no failure.

## Usage


Session `385ed3b7-7b5f-59dc-bf53-3c42db2517d5`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 36 | 139 | 274 | 90.514 | 23.471 | 29.259.098 | 703.692 | 0 | 703.692 | 66.436 | 264.498 | 1:04:17 |
| spec-author | 1 | a9e1737be51c28fc2 | Spec author for #2250/#2232 | large | medium | 1 | 23 | 46 | 23.055 | 12.515 | 1.753.887 | 114.049 | 114.049 | 0 | 15.566 | 105.388 | 0:04:07 |
| spec-author | 2 | af40de9aa20d26af8 | Spec author full draft | large | medium | 1 | 87 | 174 | 80.365 | 39.640 | 11.906.893 | 208.138 | 208.138 | 0 | 16.275 | 198.768 | 0:20:09 |
| skeptic | 1 | a135460cd76040fea | Skeptic for #2250/#2232 | large | high | 1 | 68 | 136 | 95.141 | 61.616 | 10.736.886 | 250.643 | 250.643 | 0 | 15.662 | 234.983 | 0:25:35 |
| spec-author | 3 | a03b4683329d85723 | Spec author revision on answers | large | medium | 1 | 59 | 118 | 46.805 | 16.616 | 6.418.522 | 151.162 | 151.162 | 0 | 16.801 | 141.266 | 0:10:47 |
| test-implementer | 1 | adfe2443fdebf9099 | Test implementer for the run | large | medium | 1 | 79 | 158 | 84.866 | 28.815 | 14.627.685 | 278.662 | 278.662 | 0 | 16.539 | 269.030 | 0:16:23 |
| implementer | 1 | a0b34b4d31263a627 | Implementer for the run | large | medium | 1 | 75 | 150 | 53.010 | 16.441 | 10.973.998 | 218.541 | 218.541 | 0 | 16.608 | 207.778 | 0:17:11 |
| test-implementer | 2 | a809d33ae406d15a4 | Test fixes for disputed tests | large | medium | 2 | 30 | 60 | 19.857 | 5.422 | 1.928.688 | 81.611 | 81.611 | 0 | 16.592 | 71.926 | 0:05:45 |
| spec-author | 4 | ad5c5216a59208f01 | Architecture doc adjacent fix | large | medium | 1 | 12 | 24 | 6.675 | 829 | 487.194 | 50.044 | 50.044 | 0 | 16.564 | 40.385 | 0:04:22 |
| cleaner | 1 | aa2603c7be2907620 | Cleaner for the run | medium | low | 1 | 7 | 14 | 2.543 | 47 | 151.611 | 31.220 | 31.220 | 0 | 16.463 | 14.759 | 0:01:50 |
| spec-checker | 1 | acbadb2a3b5b8f326 | Spec checker for the run | medium | medium | 1 | 14 | 28 | 5.107 | 567 | 466.900 | 48.404 | 48.404 | 0 | 16.067 | 32.339 | 0:05:22 |
| auditor | 1 | aac6084edb77ec44b | Full audit of the run | large | high | 1 | 71 | 142 | 77.756 | 49.614 | 12.889.779 | 281.387 | 281.387 | 0 | 16.130 | 271.700 | 0:13:43 |
| test-implementer | 3 | a85090185a204876d | Repair round 1 tests | large | medium | 2 | 43 | 86 | 27.817 | 7.380 | 3.394.470 | 113.378 | 113.378 | 0 | 16.768 | 102.455 | 0:13:24 |
| spec-author | 5 | a53aa605a8812007a | Repair round 1 spec texts | large | medium | 1 | 23 | 46 | 18.320 | 6.452 | 1.173.631 | 69.748 | 69.748 | 0 | 16.624 | 60.029 | 0:08:28 |
| test-implementer | 4 | adb8a8b125cdb7500 | Repair 1: tests for widened refusal | large | medium | 2 | 45 | 90 | 39.876 | 11.325 | 4.146.542 | 138.908 | 138.908 | 0 | 16.740 | 129.075 | 0:11:25 |
| spec-author | 6 | a62661ae63c7dd76f | Repair 1: widen refusal in specs | large | medium | 1 | 39 | 78 | 37.201 | 16.286 | 2.842.829 | 104.081 | 104.081 | 0 | 16.553 | 93.373 | 0:09:42 |
| implementer | 2 | a31fbe366f5a0849c | Repair 1 implementer | large | medium | 1 | 33 | 66 | 21.129 | 6.638 | 2.848.501 | 121.014 | 121.014 | 0 | 16.713 | 110.146 | 0:09:26 |
| cleaner | 2 | aa687139e3c9f8f60 | Cleaner, repair round 1 | medium | low | 1 | 4 | 8 | 1.097 | 0 | 55.067 | 20.115 | 20.115 | 0 | 16.482 | 3.635 | 0:02:41 |
| spec-checker | 2 | aa74c0a499374bf04 | Spec checker, repair round 1 | medium | medium | 1 | 11 | 22 | 5.570 | 1.069 | 431.874 | 67.338 | 67.338 | 0 | 16.091 | 51.249 | 0:04:24 |
| test-implementer | 5 | aa1a77305ab925893 | Pin the offered-side case | large | medium | 2 | 13 | 26 | 7.199 | 742 | 390.461 | 43.906 | 43.906 | 0 | 16.558 | 27.350 | 0:02:08 |
| spec-author | 7 | af8fb66b7a28c1557 | Spec wording 'directly in front' | large | medium | 1 | 14 | 28 | 8.834 | 1.463 | 517.353 | 56.625 | 56.625 | 0 | 16.506 | 40.121 | 0:02:01 |
| spec-checker | 3 | a8f72de7fbf457188 | Spec checker, repair 1 recheck | medium | medium | 1 | 7 | 14 | 2.763 | 99 | 170.466 | 30.173 | 30.173 | 0 | 16.076 | 20.543 | 0:03:20 |
| spec-author | 8 | a8db35a7713976645 | Resolve merge, renumber IDs | large | medium | 1 | 19 | 38 | 9.744 | 1.334 | 766.436 | 55.186 | 55.186 | 0 | 16.902 | 38.286 | 0:03:56 |
| test-implementer | 6 | a216c8a14b46c76e5 | Retag tests to 073/074 | large | medium | 1 | 12 | 24 | 7.481 | 494 | 342.922 | 34.383 | 34.383 | 0 | 16.612 | 23.616 | 0:04:02 |
| cleaner | 3 | ae5d8c740266fa099 | Cleaner: src comment renumber | medium | low | 1 | 4 | 8 | 1.572 | 0 | 55.868 | 20.631 | 20.631 | 0 | 16.570 | 4.063 | 0:01:30 |
| spec-checker | 4 | a08b95041f47cae1c | Spec checker after renumber | medium | medium | 1 | 8 | 16 | 4.251 | 407 | 258.160 | 50.394 | 50.394 | 0 | 16.120 | 34.276 | 0:04:20 |
| auditor | 2 | a923fed6409b97c09 | Repair-round audit | large | high | 1 | 51 | 102 | 42.727 | 20.938 | 6.791.083 | 200.382 | 200.382 | 0 | 16.176 | 184.208 | 0:07:54 |
| spec-author | 9 | a6a28788ebd8e30e8 | Audit text cleanup | large | medium | 1 | 10 | 20 | 6.112 | 1.748 | 304.608 | 47.259 | 47.259 | 0 | 16.584 | 30.677 | 0:00:51 |
| validator | 1 | a268e89748d9ed4d3 | Validator on final tree | small | low | 1 | 11 | 22 | 4.338 | 219 | 250.703 | 48.689 | 48.689 | 0 | 16.000 | 16.771 | 0:16:21 |
| issue-manager | 1 | aa17dbb7a54a6e07c | File follow-up issues F1, F5 | medium | medium | 1 | 10 | 20 | 9.302 | 3.552 | 424.582 | 73.332 | 73.332 | 0 | 16.156 | 57.178 | 0:01:07 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 945 | 1.886 | 804.484 | 329.779 | 124.501.466 | 3.322.799 | 2.619.107 | 703.692 |
| medium | 65 | 130 | 32.205 | 5.741 | 2.014.528 | 341.607 | 341.607 | 0 |
| small | 11 | 22 | 4.338 | 219 | 250.703 | 48.689 | 48.689 | 0 |
| **Total** | 1.021 | 2.038 | 841.027 | 335.739 | 126.766.697 | 3.713.095 | 3.009.403 | 703.692 |

## Time

Spawn durations are in the `Duration` column above (lead 1:04:17 of active time; the longest roles: skeptic 0:25:35, spec author full draft 0:20:09, implementer 0:17:11, test implementer 0:16:23, validator 0:16:21, full audit 0:13:43).

From the timing log (count, summed seconds):

- spec-author: ArchitectureTests 9 full (891 s), 2 focused (27 s).
- test-implementer: Analyzer.Test 24 focused (832 s); ArchitectureTests 11 full (1001 s); Formatter.Test 7 focused (93 s).
- implementer: 7 builds (319 s); Analyzer.Test 5 focused (206 s); Formatter.Test 8 focused (83 s); Core.Test 1 focused (3 s); ArchitectureTests 3 full (226 s).
- cleaner: 4 builds (185 s); Formatter.Test 1 full (88 s), 1 focused (7 s).
- spec-checker: ArchitectureTests 5 full (579 s).
- auditor: Formatter.Test 1 focused (17 s).
- validator: 1 build (66 s); one full run of Analyzer (391 s), Formatter (58 s), Core (11 s), Cli (77 s), Architecture (55 s), Tooling (207 s), Playground (9 s); SelfHosting line-count rows focused (82 s).
- lead: 3 builds (181 s).

## Decisions taken

23 decisions. Worth the maintainer's eye: decision 13/18/19 (the RH3208 and RH5403 fixes are withheld when a comment stands directly in front of a label's anchor — a rare class, asked as escalation 10 and kept supported); decision 4 (one Core owner for "the first label on the line", now shared by RH3208 and RH5403); decision 23 (the run's requirement IDs renumbered to FMT-BREAK-073/074 after `main` took 070–072).

## Suggestions

- Issue comments that record a maintainer decision but carry the agent footer cost a confirmation round; a recorded decision could carry a marker the intake can trust, or be written without the footer.
- Requirement-ID collisions between parallel runs surfaced only at merge time; a run could reserve its new IDs in the ledger on `main` early, or the lead could check `origin/main`'s ledger before the test implementer tags tests.
- Running the architecture tests in full is the most frequent repeated cost of the spec author and test implementer (20 full runs); a focused filter for the spec-consistency checks would cut it.
