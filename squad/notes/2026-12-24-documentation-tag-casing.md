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

A second repair round followed the first CI run: the SonarCloud quality gate failed on one finding of rule S2583 in the new analyzer ("condition always evaluates to False"), a false positive, because the engine did not see a stack being filled by a capturing local function. The implementer made the local function a static method; the cleaner, spec checker, auditor, and validator ran again. No focused run could have caught it: the SonarAnalyzer package the build uses no longer holds the engine behind that rule.

## Usage

Session `7d56f5a6-3443-5c54-9f16-94d13fed4f9e`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 68 | 140 | 37.193 | 2.845 | 12.878.262 | 216.700 | 0 | 216.700 | 70.755 | 188.247 | 0:13:21 |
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
| implementer | 2 | a87d18d3540ce7e1e | Repair Sonar S2583 in RH8205 | large | medium | 1 | 13 | 26 | 9.033 | 1.854 | 532.320 | 52.091 | 52.091 | 0 | 15.577 | 43.417 | 0:07:25 |
| cleaner | 2 | a7c02881222115ee3 | Clean the CI repair | medium | low | 1 | 4 | 8 | 1.175 | 20 | 58.337 | 22.831 | 22.831 | 0 | 15.449 | 7.384 | 0:01:31 |
| spec-checker | 3 | a0b06228c453c4d9f | Spec check of CI repair | medium | medium | 1 | 4 | 8 | 2.469 | 662 | 82.284 | 34.126 | 34.126 | 0 | 14.993 | 25.578 | 0:00:15 |
| auditor | 2 | ad3124ac9464e6457 | Audit of CI repair | large | high | 2 | 5 | 10 | 4.072 | 579 | 178.633 | 74.195 | 74.195 | 0 | 15.199 | 58.998 | 0:01:29 |
| validator | 2 | ac346fb4afe382e2a | Validate the CI repair | small | low | 3 | 11 | 22 | 4.494 | 335 | 191.010 | 70.219 | 70.219 | 0 | 15.294 | 12.435 | 0:10:24 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 178 | 360 | 237.824 | 64.434 | 21.788.948 | 2.077.028 | 1.860.328 | 216.700 |
| medium | 31 | 62 | 23.985 | 8.257 | 1.116.201 | 233.528 | 233.528 | 0 |
| small | 21 | 42 | 7.870 | 439 | 357.398 | 137.989 | 137.989 | 0 |
| **Total** | 230 | 464 | 269.679 | 73.130 | 23.262.547 | 2.448.545 | 2.231.845 | 216.700 |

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

CI repair — spawns: implementer 0:07:25; cleaner 0:01:31; spec checker 0:00:15; auditor 0:01:29; validator 0:10:24. The validator ran the default set as two concurrent lanes, so its test time is a sum over both.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| Implementer | 1 | Analyzer 2, Formatter 1 | Architecture 1 | 63 s | 165 s |
| Cleaner | 1 | Analyzer 1 | 0 | 63 s | 9 s |
| Auditor | 0 | Analyzer 1, Formatter 1 | 0 | 0 s | 65 s |
| Validator | 1 | Self-hosting 1 | Analyzer 1, Tooling 1, Architecture 1, Formatter 1, Core 1, Cli 1, Playground 1 | 57 s | 1343 s |

## Decisions taken

Eleven. Three are cases that follow an answered pattern, listed in the pull request: an empty element in an unclosed element of the same name is reported, `<x:code>` does not count as `<code>`, and an unclosed `<x:para>` does not count as an element of the same name as `<Para>`. The others: the rule number, a clarification of what the diagnostic reports, the reason for the HTML tags, the correction of the test that quoted a resource text, the cleaner skipped in the repair round, no further fix assertion for the empty element, the spec checker and the auditor of the CI repair at the same time, and the validator's default set in two concurrent lanes.

## Suggestions

- The implementer builds in Debug, so a Release-only analyzer finding (S3267) reached the next test implementer spawn, whose Release runs did not compile. A final Release build of the changed project by the implementer would have caught it.
- Each of the three followed cases was a qualifier of a requirement that the spec author knew when writing it, but that was recorded next to its answer only after the spec checker or the auditor asked. Recording every qualifier with visible output in the change doc when the answers are carried in would have saved the repair round and the cleanup.
- SonarCloud reports S2583 although no local build can. A line in the implementer's role file that a loop over a collection filled only by a capturing local function triggers it would save the next run this repair round.
- The validator's default set ran as two concurrent lanes on four cores, Tooling next to the other projects, without a failure. The role file could allow it instead of requiring one call.
