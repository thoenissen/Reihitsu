# fix-column-from-formatter

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #1684 |
| Pull request | #2279 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | Column of a statement a fix moves to its own line: A today / B one level below the line the list opens on / C whole-document column | B | yes |
| 2 | output question | RH5103 on a block whose `{` stands on the preceding statement's line: keep no fix, or apply B | keep no fix | yes |
| 3 | output question | Opening line starts with code of another nesting level: one level below the line as written, or count nesting | one level below the line | yes |
| 4 | output question | Tab-indented opening line: whitespace as written plus four spaces, or one more tab | whitespace plus four spaces | yes |
| 5 | output question | Opening line starts inside a multi-line comment or string: spec as written, or withhold the fix | spec as written | yes |
| 6 | output question (new rule confirmed) | Maintainer's own idea: withhold every fix when the document holds tabs — in this run or separately; which tabs | separate change; any tab RH5601 reports | yes |
| 7 | output question (new rule confirmed) | Maintainer's own idea: withhold fixes where a comment shares a line with code — in this run or separately; scope | separate issue; scope left to that issue | 7a yes, 7b deferred |

## Cost

- Three maintainer stops: the shape question (1–2), the batch before the test implementer (3–5), and the two follow-up rules the maintainer raised in chat (6, 7).
- Two repair rounds: round 1 a rule-page note (spec checker); round 2 a missing RH5011 Fix All test and stale test summaries (auditor). The repair audit found three more stale summaries of the same class; handled by a comment-only sweep with a text-only proof instead of a third round.
- The spec author ran four times: shape question, full draft, amendment after the skeptic's three output questions and internal findings, and the repair.
- Most expensive spawns: test implementer (≈259k context growth; it built a throwaway implementation to find the 36 affected tests), auditor (≈238k), skeptic (≈190k).
- Lead decision 3 (a switch case decided as an answered pattern) was contested by the skeptic, because the answer's stated reason and its letter gave different outputs; it became question 3.

## Usage

Session `08f5e1e8-fec0-5d6f-b779-8c768b37e63d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 22 | 94 | 233 | 44.133 | 7.709 | 13.135.591 | 159.153 | 0 | 159.153 | 52.604 | 144.791 |
| spec-author | 1 | afa145d081350b760 | Spec author for #1684 | large | medium | 1 | 33 | 66 | 34.110 | 21.527 | 2.779.691 | 144.606 | 144.606 | 0 | 13.504 | 131.104 |
| spec-author | 2 | a0e186d2278ca684b | Spec author full draft #1684 | large | medium | 1 | 48 | 96 | 54.767 | 28.082 | 5.276.785 | 156.866 | 156.866 | 0 | 13.620 | 149.704 |
| skeptic | 1 | a42f1195b96235b8d | Skeptic for #1684 | large | high | 1 | 48 | 96 | 67.890 | 44.555 | 5.487.314 | 196.999 | 196.999 | 0 | 13.195 | 189.802 |
| spec-author | 3 | ade835b29fc78f2bb | Spec author amendment #1684 | large | medium | 4 | 40 | 82 | 30.374 | 8.582 | 3.039.603 | 104.444 | 104.444 | 0 | 13.816 | 97.086 |
| test-implementer | 1 | afd9ebb28680b5f00 | Test implementer #1684 | large | medium | 1 | 90 | 180 | 78.961 | 24.632 | 14.834.722 | 265.873 | 265.873 | 0 | 13.711 | 258.622 |
| implementer | 1 | a6913a8a417af1c88 | Implementer #1684 | large | medium | 1 | 58 | 116 | 35.583 | 9.637 | 6.239.698 | 311.801 | 311.801 | 0 | 13.569 | 153.534 |
| cleaner | 1 | a312bb2da8c71ca66 | Cleaner #1684 | medium | low | 1 | 7 | 14 | 2.759 | 460 | 145.058 | 21.732 | 21.732 | 0 | 13.527 | 14.664 |
| spec-checker | 1 | aab56c949cbd0bdc6 | Spec checker #1684 | medium | medium | 1 | 9 | 18 | 4.418 | 601 | 246.977 | 40.052 | 40.052 | 0 | 13.092 | 32.959 |
| spec-author | 4 | a2accab9ed984936e | Spec author repair #1684 | large | medium | 1 | 7 | 14 | 2.803 | 267 | 160.019 | 26.768 | 26.768 | 0 | 13.489 | 19.094 |
| spec-checker | 2 | a8331c26bad4b43de | Spec checker re-run #1684 | medium | medium | 1 | 5 | 10 | 1.655 | 126 | 91.299 | 19.506 | 19.506 | 0 | 13.056 | 12.449 |
| auditor | 1 | a9f1e2d8de51aa94a | Auditor #1684 | large | high | 1 | 57 | 114 | 53.195 | 32.633 | 8.847.630 | 245.494 | 245.494 | 0 | 13.069 | 238.421 |
| test-implementer | 2 | a04e40321db87ef68 | Test implementer repair #1684 | large | medium | 1 | 32 | 64 | 21.443 | 3.589 | 1.898.124 | 83.226 | 83.226 | 0 | 13.535 | 76.151 |
| cleaner | 2 | aee291dc156d46c63 | Cleaner repair #1684 | medium | low | 1 | 5 | 10 | 1.473 | 29 | 89.331 | 26.256 | 26.256 | 0 | 13.443 | 12.815 |
| spec-checker | 3 | a21434484c129a097 | Spec checker repair #1684 | medium | medium | 1 | 6 | 12 | 2.246 | 173 | 138.635 | 36.835 | 36.835 | 0 | 13.104 | 23.733 |
| auditor | 2 | ae82bcba3e4709e7b | Auditor repair #1684 | large | high | 1 | 29 | 58 | 20.765 | 9.491 | 1.800.825 | 96.373 | 96.373 | 0 | 13.093 | 83.282 |
| cleaner | 3 | a9b581c7eca0c39a0 | Cleaner comment sweep #1684 | medium | low | 1 | 5 | 10 | 2.459 | 25 | 82.641 | 16.148 | 16.148 | 0 | 13.690 | 8.917 |
| validator | 1 | a545384f8015356de | Validator #1684 | small | low | 1 | 13 | 26 | 3.732 | 207 | 261.394 | 53.194 | 53.194 | 0 | 13.003 | 15.468 |
| issue-manager | 1 | a960af5776640267f | Issue manager #1684 | medium | medium | 1 | 12 | 24 | 9.329 | 1.196 | 397.682 | 43.889 | 43.889 | 0 | 13.104 | 36.139 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 536 | 1.119 | 444.024 | 190.704 | 63.500.002 | 1.791.603 | 1.632.450 | 159.153 |
| medium | 49 | 98 | 24.339 | 2.610 | 1.191.623 | 204.418 | 204.418 | 0 |
| small | 13 | 26 | 3.732 | 207 | 261.394 | 53.194 | 53.194 | 0 |
| **Total** | 598 | 1.243 | 472.095 | 193.521 | 64.953.019 | 2.049.215 | 1.890.062 | 159.153 |

## Decisions taken

14 decisions (one withdrawn and asked instead). Worth the maintainer's eye: RH5011-005 taken in as an answered-pattern case of question 1 (its column moves from the `break` line's to one level below the opening line); the issue's mechanism goal ("the fix no longer computes a column") dropped, because the node-level entry points never choose their target's first-token column and formatting the list would move its siblings; Fix All of the statement blank-line fixes, RH5103 and RH5011 switched to document order, as SHARED-FIX-002 requires.

## Suggestions

- An answered pattern should be checked against the reason the question's option stated, not only its letter, before the lead decides a case by it; here the option text carried a "Why"-like sentence that the skeptic read as part of the answer. Option texts of shape questions could avoid stating a mechanism-based justification inside the option itself.
- Stale test summaries were found in two consecutive audits. The test implementer could sweep the summaries of every test whose expected output it changes, and those of unchanged tests in the same class that describe the replaced rule.
