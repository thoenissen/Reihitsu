# unsup-type-name-trivia

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2122 |
| Pull request | #2278 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | 10 (shape) | Directive or disabled text between a declaration's type and its name | A, refuse | yes |
| 1.2 | 10 (shape) | Which declarations the type–name place covers | A, the complete list | yes |
| 1.3 | 10 (shape) | Comment inside the type, and between `this` and `[` | B, declare | no |
| 1.4 | 10 (shape) | Comment behind a declaration-head keyword | B, declare | no |
| 2.1 | output question | Directives inside the type and between `this` and `[` | A, refuse | yes |
| 2.2 | 10 | Parameter, lambda-return and conversion-operator types | B, declare | no |
| 2.3 | 10 | Comment inside an explicit interface name | B, declare | no |
| 2.4 | 10 | Comment in front of a parameter list's `(` | B, declare in this change | no |
| 2.5 | output question | Reason texts and the `#region` reason change | A | yes |
| 3.1 | 10 (shape) | Comment behind a lambda's attribute list | A, not declared | yes |

## Cost

- Stops: three batches of questions. The maintainer chose wider than recommended in five places, and each wider answer cost another spec-author pass and another skeptic pass.
- The answers of batches 1 and 2 grew the change from one place to five places plus FMT-UNSUP-024. The test implementer then touched about 120 existing tests; it was the most expensive spawn (about 44M cache read).
- Spec author spawned seven times: the shape question, the full draft, two amendments, one repair round, the merge conflicts, and one audit doc fix. Skeptic spawned twice.
- One lead pattern decision (9) was withdrawn after the second skeptic pass measured its premise false, and was asked as batch 3.
- One repair round (a change-doc sentence). The audit passed with a doc finding; the doc and comment fixes were proven text-only, so there was no second audit.
- CI repair (repair round 2): the `sonarcloud` job failed one cost test this run added (3.13 s against a 3 s budget). Its input was eight times the size of the other cost tests, and the job runs the suite in parallel under coverage. The repair shrank the input to 5000 parameters; a quadratic walk still fails the budget about fivefold. Follow-up #2304 records the check's constant-factor cost. The CI repair's spawns (test implementer, cleaner, validator, issue manager) came after this note's usage was taken and are not in the table.

## Usage

## Usage

Session `f07f067e-b3a5-5b65-82cd-c2a3c1993f54`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 22 | 83 | 201 | 39.281 | 6.430 | 11.379.995 | 153.578 | 0 | 153.578 | 52.609 | 137.815 |
| spec-author | 1 | af00d9779b9b53a92 | Spec author for #2122 | large | medium | 1 | 32 | 64 | 19.851 | 9.761 | 2.142.391 | 103.741 | 103.741 | 0 | 13.462 | 96.737 |
| spec-author | 2 | aca79ac9469a607be | Spec author full draft #2122 | large | medium | 1 | 115 | 230 | 101.022 | 48.256 | 19.531.898 | 262.502 | 262.502 | 0 | 13.820 | 255.140 |
| skeptic | 1 | acf71449e4b113488 | Skeptic for #2122 spec diff | large | high | 1 | 84 | 168 | 87.012 | 51.849 | 13.276.170 | 239.789 | 239.789 | 0 | 13.038 | 232.749 |
| spec-author | 3 | a90fc66bbf705e38b | Spec author amendment #2122 | large | medium | 1 | 83 | 166 | 81.730 | 40.503 | 12.437.301 | 219.510 | 219.510 | 0 | 14.110 | 211.858 |
| skeptic | 2 | aaee49c35856c0409 | Skeptic on amendment #2122 | large | high | 1 | 54 | 108 | 70.254 | 44.736 | 7.400.218 | 215.252 | 215.252 | 0 | 13.122 | 207.484 |
| spec-author | 4 | a952bc5c85cf41b5b | Spec author final amendment #2122 | large | medium | 1 | 33 | 66 | 15.943 | 4.066 | 2.158.717 | 92.012 | 92.012 | 0 | 13.705 | 78.309 |
| test-implementer | 1 | acbf7bc97f4e09549 | Test implementer for #2122 | large | medium | 1 | 229 | 458 | 212.821 | 48.666 | 44.137.750 | 621.650 | 621.650 | 0 | 13.588 | 260.769 |
| implementer | 1 | a21edf5c4127a97c3 | Implementer for #2122 | large | medium | 1 | 63 | 126 | 48.716 | 16.073 | 8.448.888 | 745.872 | 745.872 | 0 | 13.503 | 192.333 |
| cleaner | 1 | aabe050cd17d28061 | Cleaner for #2122 | medium | low | 1 | 7 | 14 | 1.616 | 50 | 106.304 | 20.286 | 20.286 | 0 | 13.461 | 6.827 |
| spec-checker | 1 | ab51e658d78ab95f3 | Spec checker for #2122 | medium | medium | 1 | 9 | 18 | 4.264 | 482 | 238.789 | 44.219 | 44.219 | 0 | 13.035 | 31.186 |
| spec-author | 5 | a8c269108b2dc4eb1 | Spec author repair #2122 | large | medium | 1 | 13 | 26 | 5.743 | 1.046 | 435.527 | 43.257 | 43.257 | 0 | 13.503 | 36.212 |
| spec-checker | 2 | a2a505e5bcd24b2fd | Spec checker re-run #2122 | medium | medium | 1 | 4 | 8 | 1.716 | 0 | 67.841 | 20.573 | 20.573 | 0 | 13.029 | 13.543 |
| spec-author | 6 | a52f17b6e23370b57 | Resolve merge conflicts #2122 | large | medium | 1 | 11 | 22 | 4.765 | 866 | 313.124 | 35.541 | 35.541 | 0 | 13.672 | 28.327 |
| auditor | 1 | a84edd08569b83ac6 | Auditor for #2122 | large | high | 1 | 73 | 146 | 79.873 | 56.931 | 14.422.729 | 330.800 | 330.800 | 0 | 13.092 | 323.704 |
| spec-author | 7 | a2bfc6de6ba947b6b | Spec author audit doc fix #2122 | large | medium | 1 | 8 | 16 | 3.673 | 697 | 229.022 | 36.893 | 36.893 | 0 | 13.455 | 29.896 |
| cleaner | 2 | a9fed07bf26f2d566 | Cleaner comment fix #2122 | medium | low | 1 | 5 | 10 | 2.045 | 83 | 75.910 | 22.364 | 22.364 | 0 | 13.556 | 8.810 |
| validator | 1 | a8e990895abdf86d9 | Validator for #2122 | small | low | 1 | 12 | 24 | 4.052 | 532 | 222.428 | 71.625 | 71.625 | 0 | 12.990 | 17.363 |
| issue-manager | 1 | a18436fa51bdd71b1 | Issue manager for #2122 | medium | medium | 1 | 8 | 16 | 5.109 | 771 | 220.124 | 41.496 | 41.496 | 0 | 13.016 | 28.482 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 881 | 1.797 | 770.684 | 329.880 | 136.313.730 | 3.100.397 | 2.946.819 | 153.578 |
| medium | 33 | 66 | 14.750 | 1.386 | 708.968 | 148.938 | 148.938 | 0 |
| small | 12 | 24 | 4.052 | 532 | 222.428 | 71.625 | 71.625 | 0 |
| **Total** | 926 | 1.887 | 789.486 | 331.798 | 137.245.126 | 3.320.960 | 3.167.382 | 153.578 |

## Decisions taken

13 decisions; one (9) was withdrawn and asked instead. The maintainer may want to see the pattern-decided cases: the one-line comment between type and name (1), the owners of the `(` place that were not shown (7), and every parameter list's types (8). They are listed in the PR's review notes.

## Suggestions

- A cost test should keep its input size close to the existing cost tests', or the test implementer should run it once the way CI's coverage job runs it. This run's local validator passed a cost test that failed under CI's coverage job.

- When the maintainer has already answered to declare a shape, and the answer's reason is "positions we don't want comments in", the first batch could offer a wide option covering the whole declaration head next to the narrow one. In this run the answers widened in three steps, and each step re-ran the spec author and the skeptic.
- A pattern decision that rests on a claim about the formatter's output should be measured before it is recorded. Decision 9 rested on an unmeasured claim and had to be withdrawn.
