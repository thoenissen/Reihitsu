# rh3005-swapped-operand-layout

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2253 |
| Pull request | #2282 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does the RH3005 fix keep the code inside the swapped operands (A) or format the whole comparison (B)? | A | yes |
| 2 | output question | Is a line break inside an operand that formatting would join removed (A) or kept (B)? | A | yes |

## Cost

- Two stops for output questions: one after the skeptic, one after the first spec author.
- Two repair rounds. Round 1 came from an audit finding: the fix still reached the formatter's other layout mode. Round 2 was a missing test and one spec wording fix.
- The spec author ran four times, the test implementer five, and the implementer three. Most of this came from refusing the class too narrowly, step by step:
  - first by column 0;
  - then by the comparison line's indentation;
  - then, after the audit, by "both operands span lines".
- Each step was the cheapest refusal that covered the cells known at the time. The next tests or the audit then found a member it missed.
- The skeptic, the first test implementer, and the first auditor were the most expensive spawns, at 130k to 180k context growth each.

## Usage

Session `35db97b1-9be6-5a72-bd7c-0eb7cb95b007`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 22 | 89 | 219 | 40.436 | 9.309 | 12.912.189 | 173.827 | 0 | 173.827 | 52.610 | 153.747 |
| skeptic | 1 | ae4845d4a13a345a1 | Skeptic for issue #2253 | large | high | 1 | 43 | 86 | 46.890 | 24.667 | 3.670.369 | 146.059 | 146.059 | 0 | 12.977 | 133.084 |
| spec-author | 1 | a13210edf424955e6 | Spec clarification for #2253 | large | medium | 1 | 23 | 46 | 20.269 | 10.058 | 1.650.804 | 93.355 | 93.355 | 0 | 13.562 | 86.251 |
| test-implementer | 1 | abc35dd9ed7f38a4d | Tests for issue #2253 | large | medium | 1 | 42 | 84 | 49.703 | 21.131 | 4.771.915 | 180.078 | 180.078 | 0 | 13.471 | 173.067 |
| implementer | 1 | a3b43bd6bb02c5cc0 | Implement fix for #2253 | large | medium | 1 | 42 | 84 | 34.942 | 15.843 | 3.772.575 | 261.697 | 261.697 | 0 | 13.449 | 128.604 |
| test-implementer | 2 | a1d60056bf966a4f2 | Two gap tests for #2253 | large | medium | 1 | 30 | 60 | 31.087 | 15.607 | 2.168.009 | 97.190 | 97.190 | 0 | 13.686 | 89.964 |
| spec-author | 2 | ad9ca54faf5627f22 | Amend RH3005-009 withholding | large | medium | 2 | 25 | 52 | 26.284 | 11.244 | 1.637.377 | 86.193 | 86.193 | 0 | 13.556 | 79.095 |
| test-implementer | 3 | a9f183a12fd3548b6 | RH3005-010 tests and split | large | medium | 1 | 32 | 64 | 31.350 | 13.278 | 2.338.831 | 104.740 | 104.740 | 0 | 13.711 | 97.489 |
| implementer | 2 | a7c7bc206e72bf2bb | Implement RH3005-010 withholding | large | medium | 1 | 17 | 34 | 13.466 | 4.194 | 711.921 | 122.292 | 122.292 | 0 | 13.548 | 55.923 |
| cleaner | 1 | ad3cb7f98d99b4594 | Cleaner for #2253 | medium | low | 1 | 4 | 8 | 1.244 | 0 | 63.246 | 16.082 | 16.082 | 0 | 13.391 | 9.150 |
| spec-checker | 1 | a078a29fbc8c62045 | Spec checker for #2253 | medium | medium | 1 | 9 | 18 | 3.835 | 433 | 217.890 | 30.397 | 30.397 | 0 | 12.944 | 23.452 |
| auditor | 1 | ae1fed93b7e433f0e | Audit for #2253 | large | high | 1 | 42 | 84 | 54.219 | 37.449 | 4.563.442 | 186.635 | 186.635 | 0 | 13.026 | 179.605 |
| spec-author | 3 | a27e2a0a504958044 | Repair: RH3005 spec round 1 | large | medium | 1 | 33 | 66 | 31.313 | 15.304 | 2.128.211 | 88.965 | 88.965 | 0 | 13.564 | 81.859 |
| test-implementer | 4 | ab5e42a257b91d17e | Repair: RH3005-011 tests | large | medium | 1 | 32 | 64 | 32.141 | 11.205 | 2.267.370 | 110.863 | 110.863 | 0 | 13.637 | 103.686 |
| implementer | 3 | a35a9498a82d25e62 | Repair: implement RH3005-011 | large | medium | 1 | 13 | 26 | 8.000 | 1.360 | 436.682 | 89.421 | 89.421 | 0 | 13.512 | 38.982 |
| cleaner | 2 | a271c1a8317ecfe2f | Repair cleaner for #2253 | medium | low | 1 | 7 | 14 | 2.176 | 29 | 126.794 | 24.679 | 24.679 | 0 | 13.464 | 11.217 |
| spec-checker | 2 | abde2dc4318afaad7 | Repair spec check for #2253 | medium | medium | 1 | 10 | 20 | 3.576 | 238 | 233.423 | 38.317 | 38.317 | 0 | 12.964 | 25.355 |
| auditor | 2 | ad94371e23343f1e0 | Repair audit for #2253 | large | high | 1 | 37 | 74 | 37.056 | 21.006 | 3.182.693 | 128.656 | 128.656 | 0 | 13.074 | 121.578 |
| test-implementer | 5 | acb4a99f8c34868e7 | Repair 2: left-operand test | large | medium | 2 | 17 | 34 | 8.792 | 2.144 | 646.642 | 45.394 | 45.394 | 0 | 13.517 | 38.337 |
| spec-author | 4 | ac56a8cae5bdf8f7d | Repair 2: spec wording | large | medium | 1 | 7 | 14 | 2.762 | 149 | 188.449 | 32.899 | 32.899 | 0 | 13.475 | 25.882 |
| cleaner | 3 | a491b9584d63af5af | Repair 2 cleaner | medium | low | 1 | 5 | 10 | 1.109 | 0 | 79.187 | 23.179 | 23.179 | 0 | 13.411 | 9.770 |
| spec-checker | 3 | aec17eb8279219620 | Repair 2 spec check | medium | medium | 1 | 6 | 12 | 2.495 | 125 | 131.448 | 35.818 | 35.818 | 0 | 12.976 | 22.844 |
| auditor | 3 | a5486b2cff45e8471 | Repair 2 audit | large | high | 1 | 11 | 22 | 7.477 | 2.363 | 331.072 | 45.400 | 45.400 | 0 | 13.071 | 32.331 |
| validator | 1 | ab8db54540febbcca | Validate #2253 final tree | small | low | 2 | 13 | 26 | 4.007 | 368 | 260.864 | 55.852 | 55.852 | 0 | 12.970 | 18.015 |
| issue-manager | 1 | aaaf4f33647057c80 | File follow-ups for #2253 | medium | medium | 1 | 7 | 14 | 5.452 | 438 | 174.905 | 35.630 | 35.630 | 0 | 12.995 | 27.989 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 535 | 1.113 | 476.187 | 216.311 | 47.378.551 | 1.993.664 | 1.819.837 | 173.827 |
| medium | 48 | 96 | 19.887 | 1.263 | 1.026.893 | 204.102 | 204.102 | 0 |
| small | 13 | 26 | 4.007 | 368 | 260.864 | 55.852 | 55.852 | 0 |
| **Total** | 596 | 1.235 | 500.081 | 217.942 | 48.666.308 | 2.253.618 | 2.079.791 | 173.827 |

## Decisions taken

18 decisions. The ones the maintainer may want to see:

- **The fix is withheld for two rare classes, and the diagnostic stays:**
  - an operand whose moving later line would start left of the comparison line's indentation (RH3005-010);
  - comparisons in which both operands span lines (RH3005-011). This over-refuses some inputs whose layout would have been correct.
- **No fix in a document with a syntax error:** with the change, the fix is no longer offered there, also for single-line comparisons, as SHARED-FIX-011 requires.

## Suggestions

- Before deciding on a refusal, ask whoever names a rare class to give its cause on the code as the formatter will see it, after its joins, not on the code as written.
- In this run the guard was stated on the code as written, before the formatter's joins. An audit found the members that only appear after the joins. Taking the broader cause-based refusal at the first finding (decision 9) would have saved a repair round.
