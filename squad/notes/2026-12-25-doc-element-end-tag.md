# doc-element-end-tag

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #961 |
| Pull request | #2490 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does an end tag behind the last of several content lines get its own line? | Yes, in every laid-out element | yes |
| 2 | output question | Is a one-line content with the end tag behind it joined, or does the end tag move? | It moves | yes |
| 3 | output question | Which elements keep their wrap: a complete inline list, or everything but a block list? | The inline list | yes |
| 4 | output question | How are the lines indented that an indented nested element gains? | Like the line of the start tag | yes |
| 5 | output question | Is content beside the end of a wrapped start tag laid out? | Yes, like any other | yes |
| 6 | output question | Are elements inside `<code>` laid out? | No | yes |
| 7 | output question | Does an empty first line go when the end tag moves? | Yes | yes |
| 8 | output question | Do empty lines at the edge of `<code>` go when its tags are laid out? | Yes | yes |
| 9 | output question | How is an element indented that starts behind an end tag that moves? | Own rule: it gets a line of its own; confirmed as "when one of the two spans lines" | no |
| 10 | output question | Is an element that is joined onto one line judged as written or by the result? | By the result | yes |
| 11 | output question | Does an element without an end tag count like any other? | Yes | yes |
| 12 | output question | Does an element behind an inline one move? | No | yes |
| 13 | output question | Does the moved element take the indentation of the start tag or of the end tag in front? | Start tag | yes |
| 14 | output question | Do the RH8307 and RH8305 fixes read the line as written or as formatted? | As written | yes |

## Cost

Six stops, all for output questions: 1 to 3 (shape), 4 to 7, 8, 9, the confirmation of the rule that answered 9, and 10 to 14. Two repair rounds. Lane: behavior change, no role skipped; the issue manager had no candidate.

- **Round 1, first spec check:** two text findings (a `Why:` of RH8305, a visible change missing in the change doc).
- **Round 2, first audit:** an element behind a rebuilt one whose tag spans lines was indented by the wrong line. Repaired by one more round for the rest of that line, with one rare member excluded in the spec; the audit of the repair asked for one wording change.

The spec author ran nine times, the test implementer four, the implementer, the spec checker, and the cleaner three each, the skeptic and the auditor twice. The most expensive part was the maintainer's rule for question 9: it came after the first implementation was green and took a second pass of the spec author (twice), the skeptic, the test implementer, and the implementer. The open question behind it was found by the implementer; neither the skeptic nor the spec author had named an element behind an end tag that moves.

`main` moved by three commits after the audit. Only the requirement-ID ledger overlapped, so the merged tree got a cleaner run and CI instead of a second audit and validator run.

## Usage

Session `61ebb3c1-a9c3-53ab-908a-ce8c95067bf2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 33 | 84 | 169 | 63.977 | 6.694 | 18.217.637 | 271.571 | 0 | 271.571 | 70.753 | 254.627 | 0:11:10 |
| spec-author | 1 | a62b02f18df10f7fd | Spec author for #961 | large | medium | 1 | 11 | 22 | 17.341 | 6.080 | 823.038 | 120.489 | 120.489 | 0 | 15.545 | 111.848 | 0:03:39 |
| spec-author | 2 | abd71cad4ae238f86 | Full spec draft for #961 | large | medium | 1 | 20 | 40 | 41.171 | 15.098 | 2.676.515 | 182.525 | 182.525 | 0 | 15.686 | 173.743 | 0:10:51 |
| skeptic | 1 | a1dda4dd6745da164 | Skeptic for #961 | large | high | 1 | 11 | 22 | 32.730 | 15.159 | 1.125.625 | 172.714 | 172.714 | 0 | 15.112 | 164.046 | 0:05:50 |
| spec-author | 3 | a03a0911e9c1a0f34 | Carry answers into the spec | large | medium | 1 | 14 | 28 | 42.091 | 14.948 | 1.586.095 | 169.273 | 169.273 | 0 | 15.959 | 160.218 | 0:12:10 |
| spec-author | 4 | aa3f3ed55d1c6494b | Carry answer 8A into spec | large | medium | 1 | 6 | 12 | 6.004 | 1.157 | 186.107 | 54.730 | 54.730 | 0 | 15.845 | 45.789 | 0:03:11 |
| test-implementer | 1 | a643fe82a890b1df7 | Write tests for #961 | large | medium | 1 | 14 | 28 | 37.330 | 11.004 | 1.915.998 | 227.912 | 227.912 | 0 | 15.864 | 218.954 | 0:09:08 |
| implementer | 1 | af73c3284f9f4d596 | Implement #961 | large | medium | 1 | 10 | 20 | 22.079 | 7.670 | 789.833 | 133.784 | 133.784 | 0 | 15.863 | 124.824 | 0:07:47 |
| spec-author | 5 | a83e3fc4eeac8c91c | Carry rule 9C into spec | large | medium | 1 | 18 | 36 | 43.054 | 16.012 | 2.754.588 | 212.395 | 212.395 | 0 | 16.277 | 203.022 | 0:14:17 |
| skeptic | 2 | af70b617df21aec9f | Skeptic on rule 9C | large | high | 1 | 11 | 22 | 35.290 | 21.029 | 1.025.164 | 154.732 | 154.732 | 0 | 15.753 | 145.423 | 0:06:29 |
| spec-author | 6 | a8092de547f0865fb | Carry 10A-14A into spec | large | medium | 1 | 12 | 24 | 27.012 | 8.921 | 1.270.170 | 174.409 | 174.409 | 0 | 16.366 | 158.045 | 0:07:11 |
| test-implementer | 2 | a9bef8c7a04f6eec8 | Tests for rule 9C to 14A | large | medium | 1 | 15 | 30 | 32.622 | 7.442 | 2.021.321 | 198.500 | 198.500 | 0 | 16.472 | 187.872 | 0:10:30 |
| implementer | 2 | aa675bc0d8fd4a7f2 | Implement rule 9C to 14A | large | medium | 1 | 13 | 26 | 28.510 | 13.568 | 1.218.575 | 136.087 | 136.087 | 0 | 16.264 | 125.667 | 0:08:50 |
| cleaner | 1 | a0bac77145fb2670d | Clean the tree for #961 | medium | low | 1 | 8 | 16 | 3.829 | 349 | 247.339 | 48.292 | 48.292 | 0 | 16.132 | 32.162 | 0:03:22 |
| spec-checker | 1 | a55301fcfb4845074 | Spec check for #961 | medium | medium | 1 | 22 | 44 | 24.766 | 15.333 | 2.874.372 | 201.431 | 201.431 | 0 | 15.693 | 185.740 | 0:05:28 |
| spec-author | 7 | a056319328a45be29 | Repair two spec texts | large | medium | 1 | 8 | 16 | 6.639 | 1.111 | 326.135 | 62.435 | 62.435 | 0 | 16.166 | 53.173 | 0:04:10 |
| spec-checker | 2 | ab88e56edd578a383 | Check the text repair | medium | medium | 1 | 6 | 12 | 5.614 | 2.097 | 163.287 | 45.607 | 45.607 | 0 | 15.691 | 36.361 | 0:03:27 |
| auditor | 1 | a6e471bc7358cbf9b | Full audit of #961 | large | high | 2 | 14 | 28 | 34.240 | 17.246 | 1.932.161 | 251.493 | 251.493 | 0 | 15.858 | 235.637 | 0:06:43 |
| spec-author | 8 | a1378d9efa7a73206 | Narrow FMT-DOC-019 for rare class | large | medium | 1 | 8 | 16 | 9.651 | 4.652 | 305.388 | 56.608 | 56.608 | 0 | 16.223 | 47.289 | 0:03:35 |
| test-implementer | 3 | a6a782a0dfc2fc067 | Tests for audit finding 1 | large | medium | 2 | 6 | 12 | 8.494 | 1.760 | 271.703 | 80.417 | 80.417 | 0 | 16.291 | 69.970 | 0:03:32 |
| implementer | 3 | a579f85dde01b45f1 | Repair audit findings | large | medium | 1 | 12 | 24 | 19.529 | 6.325 | 715.545 | 86.863 | 86.863 | 0 | 16.285 | 76.422 | 0:10:48 |
| test-implementer | 4 | a4bb84132363cd58d | Pin the round limit | large | medium | 1 | 8 | 16 | 6.064 | 948 | 255.301 | 43.334 | 43.334 | 0 | 16.212 | 34.028 | 0:04:53 |
| cleaner | 2 | a37f70f397da07fa3 | Clean the repair | medium | low | 1 | 8 | 16 | 2.362 | 285 | 157.476 | 26.193 | 26.193 | 0 | 16.124 | 10.071 | 0:02:21 |
| spec-checker | 3 | a3df6321dd897ddcb | Spec check of the repair | medium | medium | 1 | 7 | 14 | 9.587 | 5.500 | 253.382 | 79.884 | 79.884 | 0 | 15.756 | 64.130 | 0:03:37 |
| auditor | 2 | aff8732e96370a438 | Audit the repair | large | high | 2 | 10 | 20 | 20.754 | 8.631 | 704.849 | 114.974 | 114.974 | 0 | 15.901 | 99.075 | 0:04:24 |
| spec-author | 9 | a357cda064ae2d4e5 | Restate the exclusion | large | medium | 1 | 5 | 10 | 4.488 | 1.096 | 126.221 | 40.788 | 40.788 | 0 | 16.160 | 31.532 | 0:00:49 |
| validator | 1 | af42827f8ce40cb3b | Validate the final tree | small | low | 1 | 25 | 50 | 6.645 | 1.011 | 819.539 | 43.885 | 43.885 | 0 | 15.666 | 28.221 | 0:23:40 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 310 | 621 | 539.070 | 186.551 | 40.247.969 | 2.946.033 | 2.674.462 | 271.571 |
| medium | 51 | 102 | 46.158 | 23.564 | 3.695.856 | 401.407 | 401.407 | 0 |
| small | 25 | 50 | 6.645 | 1.011 | 819.539 | 43.885 | 43.885 | 0 |
| **Total** | 386 | 773 | 591.873 | 211.126 | 44.763.364 | 3.391.325 | 3.119.754 | 271.571 |

The third cleaner run, on the merged tree, ran while this note was written and is not in the table.

## Time

Spawns: lead (main session) 0:11:10; spec-author 0:03:39, 0:10:51, 0:12:10, 0:03:11, 0:14:17, 0:07:11, 0:04:10, 0:03:35, 0:00:49; skeptic 0:05:50, 0:06:29; test-implementer 0:09:08, 0:10:30, 0:03:32, 0:04:53; implementer 0:07:47, 0:08:50, 0:10:48; cleaner 0:03:22, 0:02:21; spec-checker 0:05:28, 0:03:27, 0:03:37; auditor 0:06:43, 0:04:24; validator 0:23:40.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| spec-author | 0 | Formatter 3, Analyzer 3, Architecture 1 | Architecture 7, Formatter 1 | 0 s | 1176 s |
| test-implementer | 0 | Formatter 12, Analyzer 5, Core 1 | Architecture 6 | 0 s | 1114 s |
| implementer | 2 | Formatter 9, Analyzer 7, Core 2 | Architecture 4 | 69 s | 787 s |
| cleaner | 3 | Formatter 2, Analyzer 2, Core 1 | Architecture 1 | 132 s | 151 s |
| spec-checker | 0 | Formatter 1, Analyzer 1 | Architecture 3 | 0 s | 389 s |
| validator | 1 | SelfHosting 1 | Analyzer 1, Formatter 1, Core 1, Cli 1, Architecture 1, Tooling 1, Playground 1 | 63 s | 1235 s |

The table ends with the validator's run.

## Decisions taken

28. The maintainer may want to see four: comment text that was lost right behind a start tag was repaired in this run; Fix All of RH8305 and RH8307 now applies the fixes in document order; a one-line `<summary>` inside an element whose start tag spans lines is excluded from the indentation rule; and the limit of layout rounds per comment rose from 16 to 64.

## Suggestions

- An answer about where a tag moves to should bring up, in the same batch, what stands behind that tag on its line. The skeptic's enumeration covered the element itself and its content, not its neighbour, and the gap cost a second pass of five roles.
- A second skeptic pass on an amendment, before its questions are asked, collected five questions in one batch and dropped an option that contradicted an answer. `lead.md` could name it for an amendment that adds a rule.
- The spec checker ran at the same time as the auditor after each repair. Neither changes the tree, so this saved a stage; `lead.md` could allow it.
