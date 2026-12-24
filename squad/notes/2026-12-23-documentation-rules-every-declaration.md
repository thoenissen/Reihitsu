# documentation-rules-every-declaration

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1292 |
| Pull request | #2463 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | An existing claim, made by a session that had started without the repository | Take the claim over: same branch, same pull request | - |
| 2 | output question | The five rules on an enum member | A: reported | yes |
| 3 | output question | The five rules on an extension block | A: reported | yes |
| 4 | output question | RH8102 and RH8103 on a union, against an earlier answer | A: reported, which reverses the earlier answer for these two rules | yes |
| 5 | output question | `<param name="value">` alone on a property with a `set` or `init` accessor | A: not reported | yes |
| 6 | output question | `<param>` on a part of a partial type without the parameter list | A: reported | yes |
| 7 | output question | `value` that does not stand directly behind the parameters | A: its position counts, so it is reported | yes |
| 8 | output question | The wider scope on the rule pages | A: on all five pages | yes |

## Cost

- Stops: the takeover, and two batches of output questions, one for the shape of the draft and one after the skeptic.
- Repair rounds: one, after the full audit. Five tests of one shared specification example could not fail in 13 of 20 places, and five test summaries were misworded. No production code changed, and no validator failure caused it.
- Spec author four times: the shape questions, the full draft, the amendment with the answers, and the merge of `main` with its conflict. The first two follow-ups went to fresh agents because the earlier one was large.
- Merges of `main`: two between the audit and publishing. The first conflicted in one paragraph of a shared spec and cost a spec author, a cleaner, a spec checker, and a second full validation. The second had no conflict and cost a cleaner.
- The first validator was cut off by a usage limit and repeated the full run after it was continued.
- Most expensive: the full audit, the test implementer, and the two spec-author drafts, for a production change of +95/-81 lines.

## Usage

Session `27213947-c3be-5d32-858b-b1891ac34bdf`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 24 | 67 | 130 | 55.275 | 5.375 | 12.817.247 | 412.678 | 0 | 412.678 | 71.691 | 209.630 | 0:10:13 |
| spec-author | 1 | a973e6388647dd073 | Spec author for issue 1292 | large | medium | 1 | 11 | 22 | 21.812 | 8.126 | 1.160.073 | 170.465 | 170.465 | 0 | 16.024 | 161.345 | 0:05:39 |
| spec-author | 2 | ac5794116a8cae2f8 | Full spec draft for issue 1292 | large | medium | 1 | 14 | 28 | 40.235 | 10.852 | 1.658.063 | 181.357 | 181.357 | 0 | 15.840 | 172.421 | 0:10:56 |
| skeptic | 1 | a6ec414c90f100b37 | Skeptic for issue 1292 | large | high | 1 | 11 | 22 | 30.570 | 14.601 | 1.043.528 | 164.039 | 164.039 | 0 | 15.285 | 155.198 | 0:06:04 |
| spec-author | 3 | a5913ec62fcd32dd6 | Amend spec with answers | large | medium | 1 | 10 | 20 | 16.874 | 4.144 | 761.717 | 124.180 | 124.180 | 0 | 16.055 | 115.029 | 0:06:10 |
| test-implementer | 1 | a0029333aaed5f355 | Tests for issue 1292 | large | medium | 1 | 14 | 28 | 32.760 | 8.112 | 1.781.189 | 194.928 | 194.928 | 0 | 15.878 | 185.956 | 0:06:47 |
| implementer | 1 | a0939a36d931b89d1 | Implement issue 1292 | large | medium | 1 | 10 | 20 | 12.733 | 3.157 | 790.296 | 116.184 | 116.184 | 0 | 15.856 | 107.231 | 0:06:19 |
| cleaner | 1 | a54163732c4460500 | Cleaner for issue 1292 | medium | low | 1 | 6 | 12 | 2.356 | 169 | 161.816 | 34.995 | 34.995 | 0 | 15.764 | 26.136 | 0:02:53 |
| spec-checker | 1 | a85fc3d4b5cf16c4d | Spec check for issue 1292 | medium | medium | 1 | 7 | 14 | 11.914 | 6.935 | 389.569 | 116.396 | 116.396 | 0 | 15.387 | 107.454 | 0:03:19 |
| auditor | 1 | ad9d6c511d96bee41 | Full audit for issue 1292 | large | high | 1 | 10 | 20 | 22.163 | 9.313 | 1.346.995 | 245.910 | 245.910 | 0 | 15.454 | 236.898 | 0:04:10 |
| test-implementer | 2 | aa1a0919725278148 | Repair round 1 tests | large | medium | 1 | 9 | 18 | 8.623 | 1.378 | 551.267 | 88.580 | 88.580 | 0 | 15.889 | 79.597 | 0:05:53 |
| cleaner | 2 | a0c855ee96307d45f | Cleaner after repair round | medium | low | 1 | 5 | 10 | 1.493 | 14 | 108.893 | 25.328 | 25.328 | 0 | 15.773 | 16.460 | 0:01:30 |
| spec-checker | 2 | ad5e6e1217ebb8d8d | Spec check of the repair | medium | medium | 1 | 6 | 12 | 3.504 | 792 | 198.087 | 55.708 | 55.708 | 0 | 15.401 | 46.752 | 0:02:38 |
| auditor | 2 | a46da9302c119c06b | Audit of the repair | large | high | 1 | 8 | 16 | 7.027 | 1.038 | 435.734 | 85.027 | 85.027 | 0 | 15.489 | 75.980 | 0:03:07 |
| validator | 1 | a0f9e9b67a408b824 | Validate final tree | small | low | 2 | 22 | 44 | 7.694 | 1.531 | 633.862 | 103.539 | 103.539 | 0 | 15.349 | 29.840 | 0:26:13 |
| spec-author | 4 | ada64b0f01789015c | Merge main, resolve spec conflict | large | medium | 2 | 14 | 30 | 13.112 | 2.381 | 1.418.586 | 145.973 | 145.973 | 0 | 16.219 | 136.658 | 0:08:44 |
| cleaner | 3 | a994e0a09e347b8ef | Cleaner on merged tree | medium | low | 1 | 5 | 10 | 1.527 | 88 | 100.214 | 29.894 | 29.894 | 0 | 15.888 | 14.008 | 0:02:05 |
| spec-checker | 3 | acf150662ff1a3d84 | Spec check of the merge | medium | medium | 1 | 8 | 16 | 7.939 | 3.055 | 482.841 | 116.979 | 116.979 | 0 | 15.612 | 101.369 | 0:04:02 |
| validator | 2 | ab15e2ef165ca22b1 | Validate merged tree | small | low | 1 | 11 | 22 | 4.110 | 168 | 260.264 | 95.921 | 95.921 | 0 | 15.509 | 22.975 | 0:27:09 |
| cleaner | 4 | a8b000abc0fde669d | Cleaner after second merge | medium | low | 1 | 7 | 14 | 2.252 | 270 | 165.413 | 32.905 | 32.905 | 0 | 15.947 | 16.960 | 0:03:18 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 178 | 354 | 261.184 | 68.477 | 23.764.695 | 1.929.321 | 1.516.643 | 412.678 |
| medium | 44 | 88 | 30.985 | 11.323 | 1.606.833 | 412.205 | 412.205 | 0 |
| small | 33 | 66 | 11.804 | 1.699 | 894.126 | 199.460 | 199.460 | 0 |
| **Total** | 255 | 508 | 303.973 | 81.499 | 26.265.654 | 2.540.986 | 2.128.308 | 412.678 |

## Time

Durations per spawn, from the table above: lead (main session) 0:10:13; spec-author 0:05:39 + 0:10:56 + 0:06:10 + 0:08:44; skeptic 0:06:04; test-implementer 0:06:47 + 0:05:53; implementer 0:06:19; cleaner 0:02:53 + 0:01:30 + 0:02:05 + 0:03:18; spec-checker 0:03:19 + 0:02:38 + 0:04:02; auditor 0:04:10 + 0:03:07; validator 0:26:13 + 0:27:09.

From the timing log:

| Role | Builds | Full test runs | Focused test runs |
|---|---|---|---|
| spec-author | - | 4 ArchitectureTests (634 s) | 2 Analyzer (44 s) |
| test-implementer | - | 2 ArchitectureTests (195 s) | 5 Analyzer (210 s) |
| implementer | 1 (57 s) | 1 ArchitectureTests (111 s) | 3 Analyzer (116 s) |
| cleaner | 4 (249 s) | 2 ArchitectureTests (132 s) | 5 Analyzer (108 s) |
| spec-checker | - | 3 ArchitectureTests (408 s) | - |
| auditor | - | - | 1 Analyzer (52 s) |
| validator | 2 (125 s) | 3 Analyzer (1225 s), 3 Formatter (270 s), 3 Core (43 s), 3 Cli (252 s), 3 ArchitectureTests (250 s), 2 Tooling (935 s), 2 Playground (26 s) | 2 SelfHosting (204 s) |

The validator's full runs include the one that was cut off, whose last project has no line. The later cleaner, spec-checker, and validator stages belong to the repair and to the merges of `main`.

## Decisions taken

19, none left visible output undecided. Two decided a visible output by an answered pattern, and the pull request lists them: RH8102 on `<param name="__arglist">`, and the elements of an extension block or its members that name something the declaration does not have. One departed from the playbook: the second batch of output questions was asked before the skeptic's amendment was written, so one spec-author pass carried out both.

## Suggestions

- A specification example shared by several rules gives each rule a passing test even where the example holds nothing that rule judges. The test implementer could state per rule which places of a shared example would be reported if the rule were wrong; here only the audit found it, at the price of a repair round.
- `main` moved twice within the time a full validation takes. The playbook says when a merge needs no second audit, but not when a run stops merging; this run merged again only for a conflict or a file changed by both sides.
- A role that writes "every part" or "every declaration" in a shared requirement could search the other `shared/` specs for an exception first. The contradiction with the partial-constructor requirement passed the skeptic, two spec checks, and the full audit.
