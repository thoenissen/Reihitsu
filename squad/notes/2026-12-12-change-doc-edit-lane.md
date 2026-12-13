# change-doc-edit-lane

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2218 |
| Pull request | #2259 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None: tooling lane, the issue is `agent-filed`, and its open choice (which lane admits a text-only edit of an existing change doc) is internal.

## Cost

No stops. One repair round (two low audit findings: a claim-check message that became false for a modified change doc, and stale doc comments — FC-031). The validator ran twice: the first run failed on the known flaky `LongExpressionCostTests` timing assertion (#2221), and because `scripts/test.sh` stops at the first failing project, Core, Cli, ArchitectureTests, Tooling, and Playground had no result, so a full second run was needed (about 16 minutes each). The auditor's first pass was the largest spawn.

## Usage

Session `bc5f3db6-4a4d-5442-b605-f3b00124a420`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 57 | 129 | 23.893 | 3.624 | 6.249.308 | 111.607 | 0 | 111.607 | 52.970 | 91.441 |
| test-implementer | 1 | ae4c72458fbe16010 | Tests for change-doc lane rule | large | medium | 1 | 13 | 26 | 12.962 | 3.625 | 561.821 | 62.218 | 62.218 | 0 | 13.519 | 55.159 |
| implementer | 1 | af8aed8cc65272ec8 | Implement change-doc lane rule | large | medium | 1 | 17 | 34 | 8.782 | 1.350 | 611.006 | 45.346 | 45.346 | 0 | 13.561 | 38.242 |
| cleaner | 1 | a058c2c8687ea718c | Clean change-doc lane change | medium | low | 1 | 5 | 10 | 1.213 | 0 | 70.579 | 11.752 | 11.752 | 0 | 13.439 | 4.772 |
| spec-checker | 1 | a43d4556ccdf03857 | Spec check change-doc lane | medium | medium | 1 | 5 | 10 | 1.918 | 122 | 88.172 | 26.038 | 26.038 | 0 | 12.973 | 19.064 |
| auditor | 1 | ae0f76a45a4eab90b | Audit change-doc lane change | large | high | 1 | 18 | 36 | 17.852 | 8.756 | 1.118.138 | 93.090 | 93.090 | 0 | 12.993 | 86.093 |
| implementer | 2 | a6cfbedf70bad14ba | Repair round 1 implementer | large | medium | 1 | 10 | 20 | 5.064 | 168 | 264.345 | 29.818 | 29.818 | 0 | 13.498 | 22.777 |
| cleaner | 2 | a260f81585d96acad | Repair round 1 cleaner | medium | low | 1 | 5 | 10 | 1.273 | 0 | 72.993 | 13.014 | 13.014 | 0 | 13.436 | 6.037 |
| spec-checker | 2 | abb918cc5665fc8bb | Repair round 1 spec check | medium | medium | 1 | 5 | 10 | 1.591 | 35 | 92.438 | 25.198 | 25.198 | 0 | 13.011 | 18.186 |
| auditor | 2 | ad599b060ec805b07 | Audit repair round 1 | large | high | 1 | 10 | 20 | 6.133 | 1.472 | 280.307 | 38.266 | 38.266 | 0 | 13.055 | 31.207 |
| validator | 1 | a0fc88c5400034d6c | Validate final tree | small | low | 1 | 14 | 28 | 5.752 | 1.064 | 286.757 | 39.947 | 39.947 | 0 | 13.002 | 16.410 |
| validator | 2 | a06dc7f825c6aa4cd | Re-validate final tree | small | low | 1 | 10 | 20 | 3.725 | 474 | 182.903 | 36.933 | 36.933 | 0 | 13.009 | 13.243 |
| issue-manager | 1 | a6891ecb1b79bfcf3 | File follow-up issues | medium | medium | 1 | 6 | 12 | 1.984 | 0 | 103.506 | 26.099 | 26.099 | 0 | 12.960 | 13.141 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 125 | 265 | 74.686 | 18.995 | 9.084.925 | 380.345 | 268.738 | 111.607 |
| medium | 26 | 52 | 7.979 | 157 | 427.688 | 102.101 | 102.101 | 0 |
| small | 24 | 48 | 9.477 | 1.538 | 469.660 | 76.880 | 76.880 | 0 |
| **Total** | 175 | 365 | 92.142 | 20.690 | 9.982.273 | 559.326 | 447.719 | 111.607 |

## Decisions taken

Seven. The one the maintainer may want to see: an edit of an existing change doc (status `M`/`T`) is now text, admitted by `docs`; added and deleted change docs keep today's rules. Consequently no lane check can tell a record correction from a new decision written into a merged change doc; that rests on `sdd/README.md` (merged change docs are history) and the spec checker.

## Suggestions

- `scripts/test.sh` stops at the first failing project, so one flaky test hides every later project's result and forces a full re-run of about 16 minutes. Running every project and failing at the end would let the validator report the whole set in one pass. Evidence: the two validator runs of this note.
