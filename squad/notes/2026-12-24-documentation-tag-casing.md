# documentation-tag-casing

| | |
|---|---|
| Date | 2026-12-24 |
| Run | issue #1356 |
| Pull request | #2480 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Are tags that do not belong together, such as `List<Item>`, reported? | No | yes |
| 2 | output question | Is an unescaped type named like the unclosed tag around it reported? | No | yes |
| 3 | output question | Are tags inside `<code>` and `<c>` reported? | No | yes |
| 4 | output question | Do the known tags include `a`, `b`, `br`, `i`, `u`? | Yes | yes |
| 5 | output question | One diagnostic per element or per wrong tag? | Per element | yes |
| 6 | output question | Are tags in an XML namespace reported? | No | yes |
| 7 | output question | Severity and texts | Warning, fixed text | yes |

## Cost

One stop (all seven questions in one batch). Lane: behavior change, every role ran. One repair round, for two documentation findings of the spec checker; the cleaner was skipped in it because only Markdown changed. The full audit passed at the first attempt with one text finding.

Spawned more than once: the spec author four times (draft, answers, repair round, text cleanup), the test implementer twice (a test quoted a resource text, which the architecture test could only report once the resource entry existed), the spec checker twice (repair round).

The most expensive spawn was the test implementer, by duration and by tokens: it wrote 92 cases and checked them in a separate worktree against stubs and a throwaway implementation. Its context grew by more than 200 thousand tokens.

## Usage

Session `7d56f5a6-3443-5c54-9f16-94d13fed4f9e`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 15 | 37 | 71 | 21.899 | 1.629 | 5.605.373 | 160.724 | 0 | 160.724 | 70.755 | 131.611 | 0:07:41 |
| spec-author | 1 | af165f6d7cf81caaa | Spec for tag casing rule | large | medium | 1 | 12 | 24 | 32.198 | 10.779 | 1.217.075 | 170.846 | 170.846 | 0 | 15.474 | 161.216 | 0:08:10 |
| skeptic | 1 | a705288efd1c34fd4 | Challenge the tag casing premise | large | high | 1 | 12 | 24 | 30.601 | 14.099 | 1.161.442 | 157.311 | 157.311 | 0 | 15.040 | 142.273 | 0:05:02 |
| spec-author | 2 | a4ad14d486908fed0 | Amend RH8205 spec with answers | large | medium | 1 | 8 | 16 | 17.160 | 3.576 | 430.017 | 94.132 | 94.132 | 0 | 15.736 | 85.300 | 0:04:57 |
| test-implementer | 1 | ab38fcb25ba79a04b | Write RH8205 tests | large | medium | 1 | 22 | 44 | 48.388 | 11.630 | 2.809.965 | 830.788 | 830.788 | 0 | 15.496 | 218.537 | 0:46:54 |
| implementer | 1 | aaa0c3d2bff0bbd9c | Implement RH8205 | large | medium | 1 | 12 | 24 | 22.642 | 6.415 | 1.168.559 | 156.232 | 156.232 | 0 | 15.556 | 147.579 | 0:06:38 |
| test-implementer | 2 | a7e1dd2333290b181 | Correct quoted resource text in test | large | medium | 1 | 5 | 10 | 3.427 | 308 | 140.039 | 39.028 | 39.028 | 0 | 15.565 | 30.369 | 0:02:45 |
| cleaner | 1 | a64268f3272a584f0 | Format and clear Release warnings | medium | low | 1 | 6 | 12 | 2.704 | 469 | 136.283 | 26.126 | 26.126 | 0 | 15.487 | 17.544 | 0:03:05 |
| spec-checker | 1 | a93c0e866156f8de2 | Check RH8205 specs and tags | medium | medium | 1 | 10 | 20 | 12.980 | 5.924 | 616.127 | 103.436 | 103.436 | 0 | 14.989 | 88.449 | 0:03:22 |
| spec-author | 3 | aa1ddf4a3d6fa8d43 | Repair two RH8205 doc findings | large | medium | 1 | 7 | 14 | 5.863 | 567 | 222.153 | 43.666 | 43.666 | 0 | 15.553 | 33.957 | 0:03:41 |
| spec-checker | 2 | a368785104f4c6450 | Re-check repaired RH8205 docs | medium | medium | 1 | 7 | 14 | 4.657 | 1.182 | 223.170 | 47.009 | 47.009 | 0 | 15.018 | 38.436 | 0:03:06 |
| auditor | 1 | a2b94e4fe33c8d150 | Full audit of RH8205 | large | high | 1 | 9 | 18 | 23.024 | 11.454 | 900.489 | 180.752 | 180.752 | 0 | 15.049 | 172.145 | 0:03:46 |
| spec-author | 4 | ac46bbbe01cbeb777 | Text cleanup after audit | large | medium | 1 | 5 | 10 | 4.223 | 328 | 149.994 | 61.287 | 61.287 | 0 | 15.496 | 51.635 | 0:02:29 |
| validator | 1 | a4f640548aa6ac801 | Full validation run | small | low | 1 | 10 | 20 | 3.376 | 104 | 166.388 | 67.770 | 67.770 | 0 | 14.926 | 13.577 | 0:21:37 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 129 | 255 | 209.425 | 60.785 | 13.805.106 | 1.894.766 | 1.734.042 | 160.724 |
| medium | 23 | 46 | 20.341 | 7.575 | 975.580 | 176.571 | 176.571 | 0 |
| small | 10 | 20 | 3.376 | 104 | 166.388 | 67.770 | 67.770 | 0 |
| **Total** | 162 | 321 | 233.142 | 68.464 | 14.947.074 | 2.139.107 | 1.978.383 | 160.724 |

## Time

Spawns: spec author 0:08:10, 0:04:57, 0:03:41, and 0:02:29; skeptic 0:05:02; test implementer 0:46:54 and 0:02:45; implementer 0:06:38; cleaner 0:03:05; spec checker 0:03:22 and 0:03:06; auditor 0:03:46; validator 0:21:37.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| Spec author | 0 | 0 | Architecture 4 | 0 s | 481 s |
| Test implementer | 0 | Analyzer 5, Formatter 1 | Architecture 3 | 0 s | 266 s |
| Implementer | 0 | Analyzer 5, Formatter 2, Architecture 1 | Architecture 1 | 0 s | 222 s |
| Cleaner | 1 | Analyzer 2, Formatter 1 | Architecture 1 | 53 s | 100 s |
| Spec checker | 0 | 0 | Architecture 2 | 0 s | 213 s |
| Lead | 1 | 0 | 0 | 53 s | 0 s |
| Validator | 1 | Self-hosting 1 | Analyzer 1, Formatter 1, Core 1, Cli 1, Architecture 1, Tooling 1, Playground 1 | 49 s | 1023 s |

The first runs of the test implementer in its worktree went without the timing-log prefix and are missing.

## Decisions taken

Nine. Three are cases that follow an answered pattern, listed in the pull request: an empty element in an unclosed element of the same name is reported, `<x:code>` does not count as `<code>`, and an unclosed `<x:para>` does not count as an element of the same name as `<Para>`. The others: the rule number, a clarification of what the diagnostic reports, the reason for the HTML tags, the correction of the test that quoted a resource text, the cleaner skipped in the repair round, and no further fix assertion for the empty element.

## Suggestions

- The implementer builds in Debug, so a Release-only analyzer finding (S3267) reached the next test implementer spawn, whose Release runs did not compile. A final Release build of the changed project by the implementer would have caught it.
- Each of the three followed cases was a qualifier of a requirement that the spec author knew when writing it, but that was recorded next to its answer only after the spec checker or the auditor asked. Recording every qualifier with visible output in the change doc when the answers are carried in would have saved the repair round and the cleanup.
