# usage-first-context

| | |
|---|---|
| Date | 2026-11-28 |
| Run | issue #2006 |
| Pull request | #2009 |

## Questions to the maintainer

None.

## Cost

No stops and no repair rounds. Every role ran once: implementer, cleaner, spec checker, auditor, validator. The test implementer was skipped because `scripts/usage.sh` has no tests. The validator's full default test run, about ten minutes, was the longest stage of a run whose diff touches no compiled file.

## Usage

## Usage

Session `1c3c2521-075d-50e7-844b-13d4f59830a1`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 6 | 26 | 63 | 6.674 | 308 | 2.395.473 | 79.950 | 0 | 79.950 | 62.226 | 47.057 |
| implementer | 1 | a64e1fb9ac5ed9402 | Implement issue 2006 | large | medium | 1 | 11 | 22 | 5.747 | 462 | 365.478 | 45.444 | 45.444 | 0 | 24.896 | 20.550 |
| cleaner | 1 | a81d323ac036d3b01 | Clean issue 2006 change | medium | low | 1 | 4 | 8 | 837 | 0 | 80.971 | 28.850 | 28.850 | 0 | 24.117 | 4.735 |
| spec-checker | 1 | a975b567f69225088 | Spec-check issue 2006 | medium | medium | 1 | 4 | 8 | 1.428 | 89 | 97.104 | 40.201 | 40.201 | 0 | 23.651 | 16.552 |
| auditor | 1 | a7cf7cc0d44383bb2 | Audit issue 2006 change | large | high | 1 | 15 | 30 | 9.197 | 2.577 | 745.993 | 77.559 | 77.559 | 0 | 24.290 | 53.271 |
| validator | 1 | a7a37215e914a10fa | Validate issue 2006 change | small | low | 1 | 6 | 12 | 2.707 | 480 | 114.189 | 63.229 | 63.229 | 0 | 23.641 | 9.755 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 52 | 115 | 21.618 | 3.347 | 3.506.944 | 202.953 | 123.003 | 79.950 |
| medium | 8 | 16 | 2.265 | 89 | 178.075 | 69.051 | 69.051 | 0 |
| small | 6 | 12 | 2.707 | 480 | 114.189 | 63.229 | 63.229 | 0 |
| **Total** | 66 | 143 | 26.590 | 3.916 | 3.799.208 | 335.233 | 255.283 | 79.950 |

## Decisions taken

One: skip the test implementer, because the script has no tests. The auditor's two non-blocking hints were not taken. The first, 5m/1h parts that do not add up when a transcript records no lifetime split, is `main`'s JSON behavior and occurs in no transcript seen. The second, a `-` cell that cannot print, mirrors the existing *Context growth* cell.

## Suggestions

In the tooling lane, a diff that only touches a Bash script and Markdown could skip the cleaner, since there is nothing for it to format or build. This run's cleaner changed nothing.
