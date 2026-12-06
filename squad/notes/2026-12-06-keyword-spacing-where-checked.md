# keyword-spacing-where-checked

| | |
|---|---|
| Date | 2026-12-06 |
| Run | issues #2115, #2119 |
| Pull request | #2131 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question (shape) | #2115: does a keyword directly in front of an `@` identifier get one space — every keyword, only the constraint `where`, or none? | A — every keyword (a rule, not a list) | yes |
| 2 | output question (shape) | #2119: one space behind the `checked` of every operator and conversion head, only before operator tokens, or none? | A — whatever follows it | yes |
| 3 | output question (shape) | #2115: does the principle cover `var` in a var pattern (`o is var@v`)? | A — one space | yes |

## Cost

Two stops for output questions: the spec author's two shape questions as the first batch, and the skeptic's `var`-pattern question as a second batch before the test implementer. One repair round (an unused `using` in a new test file, routed to the cleaner). The spec author was spawned four times: shape questions, full draft (fresh, because the first agent's context had grown past the cold-cache threshold), the `var`-pattern amendment, and a change-doc correction. The test implementer ran twice: the implementer disputed two RH3205/RH3206 code-fix tests whose expected outputs came from a change-doc prediction that contradicted the unchanged SHARED-BODY-003. The most expensive spawns were the test implementer, the auditor, and the skeptic.

## Usage

Session `92354bb1-3c00-56a9-b3da-22a27b614bdf`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 19 | 71 | 177 | 27.568 | 3.684 | 8.314.099 | 126.385 | 0 | 126.385 | 52.618 | 107.344 |
| spec-author | 1 | a3b84773b2b2a7d56 | Spec author for #2115 #2119 | large | medium | 1 | 20 | 40 | 13.908 | 4.901 | 1.004.682 | 77.913 | 77.913 | 0 | 13.459 | 64.456 |
| spec-author | 2 | a99440b02619b94fe | Spec author full draft | large | medium | 1 | 39 | 78 | 39.328 | 17.898 | 3.088.450 | 115.941 | 115.941 | 0 | 13.547 | 108.794 |
| skeptic | 1 | a694a0735cfc8895e | Skeptic for #2115 #2119 | large | high | 1 | 44 | 88 | 52.663 | 29.321 | 4.128.444 | 150.237 | 150.237 | 0 | 13.053 | 137.186 |
| spec-author | 3 | a0407d3fb8357b681 | Spec author amendment | large | medium | 1 | 31 | 62 | 15.677 | 3.608 | 1.458.986 | 66.909 | 66.909 | 0 | 13.626 | 53.285 |
| test-implementer | 1 | aae8f7b1abcd94189 | Test implementer #2115 #2119 | large | medium | 1 | 62 | 124 | 56.460 | 15.311 | 8.171.848 | 198.441 | 198.441 | 0 | 13.517 | 190.681 |
| implementer | 1 | a954cfae66e9f47f2 | Implementer #2115 #2119 | large | medium | 1 | 38 | 76 | 15.442 | 2.588 | 1.795.241 | 127.817 | 127.817 | 0 | 13.509 | 59.913 |
| test-implementer | 2 | a716bee6b22771f7c | Correct two code-fix tests | large | medium | 2 | 9 | 18 | 5.696 | 742 | 249.880 | 34.730 | 34.730 | 0 | 13.615 | 26.872 |
| spec-author | 4 | a8a5481d6c2db7346 | Spec author correction | large | medium | 1 | 9 | 18 | 5.315 | 936 | 250.490 | 36.421 | 36.421 | 0 | 13.632 | 28.546 |
| cleaner | 1 | a4e5295e254b02634 | Cleaner #2115 #2119 | medium | low | 1 | 5 | 10 | 1.254 | 0 | 62.586 | 17.579 | 17.579 | 0 | 13.396 | 4.185 |
| spec-checker | 1 | a45dead1f0356d037 | Spec checker #2115 #2119 | medium | medium | 1 | 8 | 16 | 3.672 | 265 | 223.723 | 44.633 | 44.633 | 0 | 12.932 | 31.703 |
| auditor | 1 | abdada6687534df81 | Auditor #2115 #2119 | large | high | 1 | 39 | 78 | 38.263 | 22.409 | 4.258.523 | 166.191 | 166.191 | 0 | 13.011 | 153.182 |
| cleaner | 2 | a1474c6e854143c60 | Cleaner repair round 1 | medium | low | 1 | 4 | 8 | 1.313 | 0 | 58.144 | 23.279 | 23.279 | 0 | 13.407 | 9.874 |
| spec-checker | 2 | a3f7893b0c33115b8 | Spec checker repair round 1 | medium | medium | 1 | 4 | 8 | 1.585 | 118 | 73.280 | 22.663 | 22.663 | 0 | 12.964 | 15.640 |
| auditor | 2 | ad103911f39e0495b | Auditor repair round 1 | large | high | 1 | 10 | 20 | 5.930 | 1.054 | 290.631 | 40.366 | 40.366 | 0 | 13.008 | 33.296 |
| validator | 1 | a66d799ebaa6e7595 | Validator #2115 #2119 | small | low | 2 | 31 | 62 | 6.589 | 447 | 707.346 | 75.775 | 75.775 | 0 | 12.942 | 21.010 |
| issue-manager | 1 | a4a1929d1c8f9a15a | Issue manager follow-ups | medium | medium | 1 | 7 | 14 | 2.717 | 80 | 146.698 | 26.611 | 26.611 | 0 | 13.054 | 18.853 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 372 | 779 | 276.250 | 102.452 | 33.011.274 | 1.141.351 | 1.014.966 | 126.385 |
| medium | 28 | 56 | 10.541 | 463 | 564.431 | 134.765 | 134.765 | 0 |
| small | 31 | 62 | 6.589 | 447 | 707.346 | 75.775 | 75.775 | 0 |
| **Total** | 431 | 897 | 293.380 | 103.362 | 34.283.051 | 1.351.891 | 1.225.506 | 126.385 |

## Decisions taken

Six. Two dropped follow-up candidates (an analyzer for `keyword@identifier`, and a delimited documentation comment inside a constraint clause) as rare input classes; accepting the change doc; resolving the disputed RH3205/RH3206 tests by SHARED-BODY-003 (the fixes keep the operator head as written); keeping the implementer's code-owner edits in spec files, owned by the spec author; and one process decision (fresh spec author). The SHARED-BODY-003 decision is the one the maintainer may want to see: those two fixes still write `checked+` until the document is formatted.

## Suggestions

- The spec author listed code-fix results in the change doc as predictions ("will give `checked +`") without checking the fix's own spec; the implementer caught the contradiction with SHARED-BODY-003. A change doc's code-fix results could be required to name the requirement that decides each fix's output region.
- The skeptic stated a Roslyn token-kind fact (`var` in a pattern is an identifier token) that a one-line parse disproved, and it produced a maintainer question that turned out to agree with the token-kind reading. Claims about token kinds could be required to come from a parse probe.
