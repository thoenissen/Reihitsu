# type-semicolon-removal

| | |
|---|---|
| Date | 2026-12-01 |
| Run | issue #1960 |
| Pull request | #2056 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Semicolon behind a type's closing brace: remove, join, or unindent | A (remove) | yes |
| 2 | output question | Include extension blocks and block-scoped namespaces | A | yes |
| 3 | output question | Insert a blank line between types after removal | A now, follow-up for a blank line between types | yes |
| 4 | output question | Blank line between brace and own-line `;` goes with it | as 3 | yes |
| 5 | output question | Comment behind the brace before the `;` keeps the `;` | B (remove) | no |
| 6 | output question | Blank line above a comment between brace and kept `;` | remove the `;`, keep the blank line | no (new rule) |
| 7 | output question | `/* c */ ;` on one line takes the brace's column | A, asked whether the `;` can go | partly (new rule) |
| 8 | 10 | Declare trivia between brace and `;` unsupported | asked whether the `;` can go (moot) | — |
| 9 | output question | Confirm the stated rule: always remove the `;` (comment, directive) | A, after asking whether directives are dangerous | yes |
| 10 | output question | Empty type with a comment in the gap: convert to `class C;` | A | yes |
| 11 | output question | Doc comment `} /** c */;` ends up documenting the next type | A | yes |
| 12 | output question | Own-line block comment before `;` with code behind it | B | yes |

## Cost

- Stops: five maintainer exchanges (batch 1; rule confirmation; directive follow-up; question 11 at once; question 12 at once after the first repair audit).
- Repair rounds: two (audit 1: three findings incl. two architecture findings; audit 2: one undecided output). One architecture finding before the cleaner (node-level code fixes lose whole-document blank-line decisions) was resolved by withholding RH5110/RH5404 for a rare class, which cost a spec, test, and implementer round outside the repair count.
- Expensive: the first batch's answers reversed the issue comment's proposal for the kept case (5B/6/7/8 -> always remove), so the first full spec draft (kept case, FMT-STRUCT-032, FMT-INDENT-039) was discarded. The auditor runs were the largest single spawns.
- The validator lost its per-project log (overwrote it); the default run's exit code 0 was taken as the verdict, CI re-runs all.

## Usage


Session `2083b5e5-aa85-5b57-a0a9-847b7d27495f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 31 | 99 | 249 | 52.004 | 9.604 | 15.293.854 | 195.005 | 0 | 195.005 | 52.949 | 171.815 |
| spec-author | 1 | a6f06bb4574d23bdd | Spec author for #1960 | large | medium | 1 | 53 | 106 | 47.797 | 20.655 | 5.406.502 | 150.367 | 150.367 | 0 | 13.800 | 142.966 |
| skeptic | 1 | a6299a6b1415c7748 | Skeptic for #1960 | large | high | 1 | 53 | 106 | 66.966 | 40.677 | 5.708.274 | 185.485 | 185.485 | 0 | 13.248 | 178.176 |
| spec-author | 2 | a1d64981c9ecfc1be | Spec author: apply answers | large | medium | 1 | 63 | 126 | 57.868 | 25.704 | 6.687.610 | 146.736 | 146.736 | 0 | 14.006 | 138.486 |
| test-implementer | 1 | a1fdd44ebd6620c9e | Test implementer for #1960 | large | medium | 1 | 59 | 118 | 64.544 | 15.268 | 7.032.860 | 197.537 | 197.537 | 0 | 13.881 | 183.658 |
| implementer | 1 | a0f31ec5757b24e87 | Implementer for #1960 | large | medium | 1 | 51 | 102 | 54.732 | 30.599 | 5.715.208 | 166.269 | 166.269 | 0 | 13.857 | 158.168 |
| spec-author | 3 | aeac2b68734bf8bad | Spec author: refusal + answer 11 | large | medium | 1 | 35 | 70 | 25.745 | 10.098 | 2.544.525 | 100.339 | 100.339 | 0 | 13.943 | 92.152 |
| test-implementer | 2 | ab52841212d239956 | Test implementer round 2 | large | medium | 1 | 28 | 56 | 29.087 | 6.503 | 1.804.044 | 95.755 | 95.755 | 0 | 14.045 | 87.466 |
| implementer | 2 | a06c44af9ec568fff | Implementer round 2 | large | medium | 1 | 24 | 48 | 18.199 | 5.388 | 1.248.971 | 155.285 | 155.285 | 0 | 13.809 | 69.487 |
| cleaner | 1 | abe5eac6b32f60351 | Cleaner for #1960 | medium | low | 1 | 6 | 12 | 1.590 | 0 | 111.910 | 25.689 | 25.689 | 0 | 13.643 | 12.048 |
| spec-checker | 1 | a709edc47bc36d4d4 | Spec checker for #1960 | medium | medium | 1 | 8 | 16 | 3.133 | 274 | 216.961 | 45.480 | 45.480 | 0 | 13.235 | 32.247 |
| auditor | 1 | a15046ae362a821e6 | Auditor for #1960 | large | high | 1 | 63 | 126 | 75.141 | 50.651 | 9.908.473 | 244.123 | 244.123 | 0 | 13.284 | 230.841 |
| spec-author | 4 | aecad2edcc429172c | Spec author repair round 1 | large | medium | 1 | 20 | 40 | 17.604 | 7.218 | 969.700 | 73.945 | 73.945 | 0 | 13.823 | 60.124 |
| test-implementer | 3 | afbc8c414d313e97e | Test implementer repair 1 | large | medium | 1 | 42 | 84 | 34.355 | 8.227 | 3.447.547 | 117.627 | 117.627 | 0 | 13.878 | 109.505 |
| implementer | 3 | aaf3634cb7a57c287 | Implementer repair 1 | large | medium | 1 | 20 | 40 | 16.100 | 4.792 | 1.066.228 | 157.745 | 157.745 | 0 | 13.824 | 70.820 |
| cleaner | 2 | a2877070ff54d2a3a | Cleaner repair 1 | medium | low | 1 | 5 | 10 | 1.243 | 0 | 64.671 | 18.359 | 18.359 | 0 | 13.667 | 4.694 |
| spec-checker | 2 | a9121af0d71b8b4a4 | Spec checker repair 1 | medium | medium | 1 | 8 | 16 | 2.910 | 280 | 216.088 | 44.961 | 44.961 | 0 | 13.246 | 31.717 |
| auditor | 2 | a32be01e9db0d9b10 | Auditor repair 1 | large | high | 1 | 40 | 80 | 49.339 | 31.322 | 4.355.222 | 179.454 | 179.454 | 0 | 13.326 | 166.130 |
| spec-author | 5 | ab53bb3e3c209c6f6 | Spec author repair 2 | large | medium | 1 | 18 | 36 | 16.857 | 5.252 | 895.517 | 70.465 | 70.465 | 0 | 13.904 | 56.563 |
| test-implementer | 4 | aadaf784c2c4a57e1 | Test implementer repair 2 | large | medium | 1 | 20 | 40 | 16.204 | 3.265 | 1.052.248 | 68.672 | 68.672 | 0 | 13.817 | 60.611 |
| implementer | 4 | a804426cdedf71d88 | Implementer repair 2 | large | medium | 1 | 10 | 20 | 5.215 | 515 | 265.046 | 81.233 | 81.233 | 0 | 13.758 | 31.155 |
| cleaner | 3 | adbd14400f55e29a5 | Cleaner repair 2 | medium | low | 1 | 5 | 10 | 1.125 | 0 | 65.807 | 18.764 | 18.764 | 0 | 13.667 | 5.099 |
| spec-checker | 3 | a0fe14e73f80f4017 | Spec checker repair 2 | medium | medium | 1 | 6 | 12 | 2.322 | 175 | 126.983 | 39.918 | 39.918 | 0 | 13.240 | 26.680 |
| auditor | 3 | a1dff35e509d17079 | Auditor repair 2 | large | high | 1 | 25 | 50 | 27.443 | 14.922 | 1.485.235 | 103.490 | 103.490 | 0 | 13.372 | 90.120 |
| validator | 1 | a91d567d8eae7c815 | Validator for #1960 | small | low | 2 | 16 | 32 | 6.883 | 2.041 | 388.794 | 60.181 | 60.181 | 0 | 13.184 | 23.855 |
| issue-manager | 1 | a784c7f75452cbaa9 | Issue manager for #1960 | medium | medium | 1 | 8 | 16 | 4.719 | 77 | 197.285 | 35.855 | 35.855 | 0 | 13.357 | 22.500 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 723 | 1.497 | 675.200 | 290.660 | 74.887.064 | 2.489.532 | 2.294.527 | 195.005 |
| medium | 46 | 92 | 17.042 | 806 | 999.705 | 229.026 | 229.026 | 0 |
| small | 16 | 32 | 6.883 | 2.041 | 388.794 | 60.181 | 60.181 | 0 |
| **Total** | 785 | 1.621 | 699.125 | 293.507 | 76.275.563 | 2.778.739 | 2.583.734 | 195.005 |

## Decisions taken

14 rows. Worth the maintainer's look: row 7 (RH5110/RH5404 fixes withheld when a comment, directive, or disabled text lies between the declaration's own `}` and `;`), and row 13 (one Core owner `IsSemicolonBehindClosingBrace`).

## Suggestions

- The issue comment that carried "Decided" bore the agent footer and was treated as a proposal; asking the maintainer to confirm it was right, since answers 5-8 departed from it. A triage session that relays maintainer decisions into an issue comment could mark them as the maintainer's own (for example without the agent footer, or quoting the maintainer), so a run can tell a relayed decision from a proposal.
- When the maintainer's answers turn a set of options into a principle ("same output as the code without the token"), the spec author could test that principle against every cell before the first audit; finding #4 (block comment before the `;`) was a member of that principle's class the first enumeration missed.
