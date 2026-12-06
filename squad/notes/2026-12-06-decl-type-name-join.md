# decl-type-name-join

| | |
|---|---|
| Date | 2026-12-06 |
| Run | issues #1829, #2102 |
| Pull request | #2116 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Join a declaration's type and its name on every declaration kind? | A (join) | yes |
| 2 | output question | Also join the other head gaps (`delegate`, `event`, `implicit`/`explicit`, around `operator`)? | A (join) | yes |
| 3 | output question / escalation 10 | Comment between type and name on a non-variable declaration: keep as written, or declare unsupported? | A (keep) | yes |

With the answer, the maintainer gave a standing instruction: take the recommended option for every further question of the run and only present the result once the PR is ready. Three later visible-output choices (typed range variables and `var` patterns in the join, the FMT-SPACE-021 extension `int?Get()` → `int? Get()`, the RH5419-004 fix now offered) were taken under it.

## Cost

- One stop (the shape-question batch, answered at once).
- One repair round (auditor: four own-line comment tests asserted only one of two line breaks; test-only).
- Spec author spawned three times: full draft, a change-doc amendment after the skeptic (incomplete code-fix list), and an amendment after the implementer disputed tests (change doc and two code-fix tests contradicted the unchanged SHARED-BODY-003; one spec example carried a blank line no requirement inserts).
- Test implementer spawned three times (initial, disputed tests, repair).
- Most expensive spawns: test implementer (initial), auditor (first audit), implementer, skeptic.

## Usage

Session `d75b3e5c-3440-5387-920e-346f49bdbe12`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 19 | 65 | 159 | 29.006 | 3.517 | 7.533.103 | 131.540 | 0 | 131.540 | 52.245 | 113.507 |
| spec-author | 1 | a6dd7e9026b38bd29 | Spec author for #1829 #2102 | large | medium | 2 | 87 | 176 | 74.393 | 31.361 | 9.992.975 | 266.829 | 266.829 | 0 | 13.460 | 169.632 |
| skeptic | 1 | a624df7c2813a965b | Skeptic for #1829 #2102 | large | high | 1 | 65 | 130 | 59.759 | 31.450 | 8.121.728 | 196.918 | 196.918 | 0 | 13.072 | 183.848 |
| spec-author | 2 | a45d0de40afb368a3 | Spec author amendment | large | medium | 1 | 14 | 28 | 6.839 | 1.072 | 489.437 | 51.443 | 51.443 | 0 | 13.572 | 37.873 |
| test-implementer | 1 | a310e48205d37a4aa | Test implementer #1829 #2102 | large | medium | 1 | 101 | 202 | 89.353 | 24.584 | 17.687.135 | 541.580 | 541.580 | 0 | 13.529 | 270.920 |
| implementer | 1 | aea47717628e648d4 | Implementer #1829 #2102 | large | medium | 1 | 76 | 152 | 49.926 | 18.721 | 10.468.923 | 594.014 | 594.014 | 0 | 13.522 | 196.628 |
| spec-author | 3 | a9d419d60785fa246 | Spec author: amend per decisions 7-8 | large | medium | 1 | 27 | 54 | 14.288 | 3.865 | 1.528.733 | 76.072 | 76.072 | 0 | 13.509 | 68.320 |
| test-implementer | 2 | a7dec26eddf981341 | Test implementer: disputed tests | large | medium | 1 | 17 | 34 | 9.606 | 1.018 | 710.680 | 110.351 | 110.351 | 0 | 13.569 | 47.079 |
| cleaner | 1 | ab40aa341a84ab912 | Cleaner #1829 #2102 | medium | low | 1 | 6 | 12 | 1.264 | 0 | 81.393 | 18.259 | 18.259 | 0 | 13.426 | 4.835 |
| spec-checker | 1 | a83b733064b4ee317 | Spec checker #1829 #2102 | medium | medium | 1 | 8 | 16 | 3.750 | 487 | 212.997 | 42.147 | 42.147 | 0 | 13.001 | 29.148 |
| auditor | 1 | ab6ef22e9858f336d | Auditor #1829 #2102 | large | high | 1 | 62 | 124 | 78.214 | 52.787 | 11.664.200 | 290.924 | 290.924 | 0 | 13.085 | 277.841 |
| test-implementer | 3 | aefae9c580552afe0 | Test implementer: repair round 1 | large | medium | 1 | 16 | 32 | 9.067 | 1.639 | 525.885 | 48.298 | 48.298 | 0 | 13.461 | 34.839 |
| cleaner | 2 | a4e9324ef8253152e | Cleaner repair round 1 | medium | low | 1 | 5 | 10 | 1.352 | 0 | 67.505 | 18.750 | 18.750 | 0 | 13.419 | 5.333 |
| spec-checker | 2 | a4c2a6599ecc5b1d4 | Spec checker repair round 1 | medium | medium | 1 | 6 | 12 | 1.966 | 39 | 94.639 | 23.549 | 23.549 | 0 | 13.024 | 10.527 |
| auditor | 2 | a9e17a31a88fff774 | Auditor repair round 1 | large | high | 1 | 17 | 34 | 10.227 | 2.645 | 709.926 | 66.532 | 66.532 | 0 | 13.132 | 53.402 |
| validator | 1 | a56267473a1da5408 | Validator #1829 #2102 | small | low | 2 | 20 | 40 | 5.902 | 818 | 510.010 | 96.016 | 96.016 | 0 | 12.981 | 23.533 |
| issue-manager | 1 | a3f636d2191059611 | Issue manager follow-ups | medium | medium | 1 | 10 | 20 | 6.787 | 685 | 255.334 | 33.965 | 33.965 | 0 | 13.070 | 26.191 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 547 | 1.125 | 430.678 | 172.659 | 69.432.725 | 2.374.501 | 2.242.961 | 131.540 |
| medium | 35 | 70 | 15.119 | 1.211 | 711.868 | 136.670 | 136.670 | 0 |
| small | 20 | 40 | 5.902 | 818 | 510.010 | 96.016 | 96.016 | 0 |
| **Total** | 602 | 1.235 | 451.699 | 174.688 | 70.654.603 | 2.607.187 | 2.475.647 | 131.540 |

## Decisions taken

Nine. The ones the maintainer may want to see: the FMT-SPACE-021 extension changes code already written on one line (`int?Get()` → `int? Get()`); the expression-body fixes (RH3202, RH3205, …) keep a split head as written under SHARED-BODY-003, so a fix result can still hold the break until the next format; two pre-existing rare-shape quirks were dropped instead of filed (blank line before an own-line comment in a declaration head; FMT-BREAK-041 join inside a pattern running after the pattern layout).

## Suggestions

- The spec author's first draft predicted code-fix results from the principle "every fix formats through the formatter" without checking each fix's own requirement; SHARED-BODY-003 contradicted two examples and was only caught by the implementer. A spec-author check that a predicted fix result is consistent with the fix's own spec (not just with the formatter) would have saved a spec-author and a test-implementer spawn.
- The validator's default test run exceeded its own 590 s wrapper on the first attempt; the role could note the expected duration of the full run.
