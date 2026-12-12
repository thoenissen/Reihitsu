# rh3004-brace-comment

| | |
|---|---|
| Date | 2026-12-12 |
| Run | issue #2208 |
| Pull request | #2280 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH3004: a comment behind the closing brace of a single-return anonymous method in a position without added parentheses — expression body with the comment behind it (A) or keep the block body (B) | A; the maintainer also told the lead to take every further recommendation and ask nothing more | yes |

## Cost

One stop: the shape question, asked as the run's first batch before the full spec draft. One repair round: the auditor found that the `/** */` test did not exercise the change, because the test harness parses documentation comments and the comment then belongs to the next token; the test implementer added DocumentationMode.None rows. Every role ran once in the main pass, the spec author was continued twice (the answer, then the amendment after the skeptic). The expensive spawns were the test implementer (52 cases over many positions), the auditor, and the skeptic; the production change was one method.

## Usage

Session `bdf1a574-618f-55f3-b6de-02488c37702f`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 60 | 148 | 22.807 | 1.731 | 6.790.397 | 120.107 | 0 | 120.107 | 52.608 | 100.330 |
| spec-author | 1 | a53621fda064cae69 | Spec author for #2208 | large | medium | 3 | 40 | 84 | 29.131 | 7.490 | 2.317.468 | 218.527 | 218.527 | 0 | 13.477 | 82.014 |
| skeptic | 1 | a84a842762684d90c | Skeptic for #2208 | large | high | 1 | 36 | 72 | 41.558 | 23.931 | 2.929.342 | 128.719 | 128.719 | 0 | 13.020 | 121.697 |
| test-implementer | 1 | a0dbb4184c1cae21d | Test implementer for #2208 | large | medium | 1 | 47 | 94 | 41.359 | 13.130 | 4.647.412 | 152.909 | 152.909 | 0 | 13.518 | 145.206 |
| implementer | 1 | adf22336482045250 | Implementer for #2208 | large | medium | 1 | 15 | 30 | 6.050 | 804 | 543.936 | 100.380 | 100.380 | 0 | 13.477 | 43.962 |
| cleaner | 1 | a42d3d99457051dce | Cleaner for #2208 | medium | low | 1 | 6 | 12 | 1.376 | 0 | 82.077 | 18.446 | 18.446 | 0 | 13.470 | 4.978 |
| spec-checker | 1 | a90b4388b7ff527b9 | Spec checker for #2208 | medium | medium | 1 | 7 | 14 | 3.716 | 644 | 170.097 | 39.338 | 39.338 | 0 | 13.009 | 26.331 |
| auditor | 1 | ae2b8ee37648ef601 | Auditor for #2208 | large | high | 1 | 41 | 82 | 35.191 | 18.909 | 4.112.713 | 157.447 | 157.447 | 0 | 13.053 | 149.748 |
| test-implementer | 2 | a236faa0657a3da29 | Test repair round 1 #2208 | large | medium | 1 | 17 | 34 | 10.860 | 2.206 | 623.455 | 49.939 | 49.939 | 0 | 13.514 | 42.885 |
| cleaner | 2 | a067b25bd9c0b731f | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.195 | 0 | 54.276 | 21.215 | 21.215 | 0 | 13.466 | 7.751 |
| spec-checker | 2 | a3ac6617affc38092 | Spec checker repair round 1 | medium | medium | 1 | 5 | 10 | 1.971 | 107 | 89.257 | 30.130 | 30.130 | 0 | 13.125 | 17.007 |
| auditor | 2 | aa794ebd2d3f2375d | Auditor repair round 1 | large | high | 1 | 19 | 38 | 12.502 | 5.158 | 967.183 | 79.486 | 79.486 | 0 | 13.113 | 66.375 |
| validator | 1 | a50ffd924e0bcd491 | Validator for #2208 | small | low | 1 | 23 | 46 | 6.160 | 1.182 | 494.644 | 80.926 | 80.926 | 0 | 13.005 | 18.548 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 275 | 582 | 199.458 | 73.359 | 22.931.906 | 1.007.514 | 887.407 | 120.107 |
| medium | 22 | 44 | 8.258 | 751 | 395.707 | 109.129 | 109.129 | 0 |
| small | 23 | 46 | 6.160 | 1.182 | 494.644 | 80.926 | 80.926 | 0 |
| **Total** | 320 | 672 | 213.876 | 75.292 | 23.822.257 | 1.197.569 | 1.077.462 | 120.107 |

## Decisions taken

Five. Three are answered-pattern cases of answer A that the maintainer may want to see: inputs that a block-body-path gate withheld only while the comment counted as part of the block become fixable (tab in front of a moving line, multi-line comment in the parameter list, multi-line block in an interpolation hole); and the outputs for `/** */` and `///` behind `}` with documentation comments not parsed. The others were spec wording after the skeptic and a correction of a handover's evidence.

## Suggestions

- Fixtures with a documentation-style comment (`/** */`, `///`) depend on the documentation mode for which token owns the comment; the code-fix harness parses in `DocumentationMode.Parse`, so such a test can pass on `main` without exercising a change. The failure-class catalog could name this, so the test implementer checks ownership in mode None.
- A spec author's claim that `scripts/format.sh` leaves an output unchanged should quote the CLI's result line; here the CLI refused the file as unsupported syntax and the claim was unfounded.
