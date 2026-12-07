# case-literal-spacing

| | |
|---|---|
| Date | 2026-12-07 |
| Run | issue #2134 |
| Pull request | #2152 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | The gap behind `case` when no space is written: every token (A), string/char literals only (B), the issue's three forms only (C), or unchanged (D) | A | yes |

## Cost

One stop: the shape question, asked as the first batch before the full spec draft. No repair rounds. The spec author was spawned three times: the full draft after the answer went to the continued first agent; the skeptic's amendment went to a fresh agent because the first one was large with a cold cache; the auditor's text hint went to a third, small agent and was proven text-only, so no second audit ran. The skeptic and the auditor were the most expensive spawns (each about 146 thousand tokens of context growth). `main` moved once before the audit and was merged without overlap.

## Usage

Session `5c19eb9d-6448-5e85-966b-f6f5f2c33e88`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 67 | 159 | 23.435 | 3.187 | 7.143.079 | 109.895 | 0 | 109.895 | 52.595 | 89.932 |
| spec-author | 1 | a2879ef1771168c89 | Spec author for #2134 | large | medium | 2 | 45 | 92 | 30.309 | 9.198 | 3.023.822 | 162.255 | 162.255 | 0 | 13.364 | 97.869 |
| skeptic | 1 | a1436eb9ee729324d | Skeptic for #2134 | large | high | 1 | 62 | 124 | 53.369 | 30.414 | 6.151.270 | 159.219 | 159.219 | 0 | 12.934 | 146.287 |
| spec-author | 2 | ad73a69156b66a305 | Spec author amendment #2134 | large | medium | 1 | 24 | 48 | 14.333 | 4.175 | 1.198.969 | 72.355 | 72.355 | 0 | 13.604 | 58.753 |
| test-implementer | 1 | a150de1eeebaa972b | Test implementer for #2134 | large | medium | 1 | 44 | 88 | 30.701 | 6.545 | 3.392.557 | 115.564 | 115.564 | 0 | 13.496 | 107.825 |
| implementer | 1 | a134cf25c020a2ab5 | Implementer for #2134 | large | medium | 1 | 13 | 26 | 7.316 | 1.100 | 443.733 | 104.162 | 104.162 | 0 | 13.468 | 43.644 |
| cleaner | 1 | a680affdc6cff3e57 | Cleaner for #2134 | medium | low | 1 | 5 | 10 | 1.189 | 0 | 64.424 | 18.410 | 18.410 | 0 | 13.326 | 5.086 |
| spec-checker | 1 | abea46740730ffa7a | Spec checker for #2134 | medium | medium | 1 | 6 | 12 | 2.558 | 271 | 117.910 | 35.049 | 35.049 | 0 | 12.895 | 22.156 |
| auditor | 1 | ac268f1ea3a4b454b | Auditor for #2134 | large | high | 1 | 51 | 102 | 35.643 | 18.207 | 5.018.049 | 159.669 | 159.669 | 0 | 13.031 | 146.640 |
| spec-author | 3 | a56aef2e822b29145 | Change doc clarification #2134 | large | medium | 1 | 6 | 12 | 2.876 | 217 | 96.851 | 23.627 | 23.627 | 0 | 13.535 | 10.094 |
| validator | 1 | abaa6af3a0742ad53 | Validator for #2134 | small | low | 2 | 10 | 20 | 3.706 | 294 | 191.205 | 52.184 | 52.184 | 0 | 12.930 | 15.875 |
| issue-manager | 1 | a4579e0ad621d9b2c | Issue manager for #2134 | medium | medium | 1 | 7 | 14 | 3.114 | 120 | 165.551 | 35.139 | 35.139 | 0 | 13.111 | 22.030 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 312 | 651 | 197.982 | 73.043 | 26.468.330 | 906.746 | 796.851 | 109.895 |
| medium | 18 | 36 | 6.861 | 391 | 347.885 | 88.598 | 88.598 | 0 |
| small | 10 | 20 | 3.706 | 294 | 191.205 | 52.184 | 52.184 | 0 |
| **Total** | 340 | 707 | 208.549 | 73.728 | 27.007.420 | 1.047.528 | 937.633 | 109.895 |

## Decisions taken

Seven. The one the maintainer may want to see: the requirement stays its own (FMT-SPACE-033), while the code carries it in the existing keyword spacing rule, one added line, rather than a new rule type.

## Suggestions

- The issue's own "Why A" claimed `case` was spaced in front of every other operand, which was false; the spec author's premise check caught it and turned a single-case question into a principle question. Agent-filed output questions could be required to state the observed outputs of the neighbouring shapes, not only the asked ones.
- The GitHub MCP server named by the playbook was not available in this session; `gh api` (REST) was used instead for reading issues, the draft PR, and the issue manager's writes.
