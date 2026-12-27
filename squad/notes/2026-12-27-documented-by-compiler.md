# documented-by-compiler

| | |
|---|---|
| Date | 2026-12-27 |
| Run | issue #1091 |
| Pull request | #2511 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does malformed XML document a declaration, and which rules still read it? | It documents nothing; the rules on single elements keep reporting, except RH8030 | yes |
| 2 | output question | Are elements of comments the compiler ignores reported? | No, RH8204 included | yes |
| 3 | output question | How often and where is a partial type reported, and what decides its group? | Once, on the first part that would be reported alone; public if any part says so | yes |
| 4 | output question | Are elements in a later (joined) comment checked? | Yes | yes |
| 5 | output question | How often does RH8309 report across joined comments? | At most once per declaration | yes |
| 6 | output question | Does RH8031 count inheritdoc, include, a later comment, and a merged block? | Yes; of two undocumented blocks both are reported | yes |
| 7 | output question | One of several merged extension blocks is malformed: which is reported? | The malformed one only | yes |
| 8 | output question | Does RH8204 keep reporting `<PlaceHolder>` and `<x:placeholder>`? | Yes | yes |
| 9 | output question | A partial type with a malformed part: where is it reported? | On the first malformed part | yes |
| 10 | output question | Does documentation in a generated part count? | No, but its modifiers decide the group | yes |
| 11 | output question | A section in the general notes on comments that do not count? | Yes | yes |
| 12 | output question | RH8101 on a primary constructor with `<inheritdoc/>` next to a malformed hand-written part? | Reported | yes |
| 13 | output question | RH8031 on merged blocks with one written empty summary? | Only the empty element | yes |
| 14 | output question | RH8101 when the malformed part is generated? | Not reported | yes |
| 15 | output question | Correct the last sentence of the new general-notes section? | Yes | yes |

## Cost

- Stops: four output-question batches (3, 8, 2, and 2 questions). The third came after the implementation, the fourth before the audit. The maintainer could not see the problem in the first version of batch 1; it was asked again with one small example for each question that names the mistake first.
- Repair rounds: one, from the audit: 1 high, 2 medium, 1 low. The high finding was a guard that predicted the text a code fix leaves. The repair replaced it with a check on the cause, and the spec check of the repair added a second condition.
- No validator failure.
- One CI repair after publishing, counted as the second repair round: SonarCloud's quality gate failed on S2259, a null access that no input reaches. The implementer added an explicit null check. No second audit and no second full validator run: the change is one condition with the same result for every input, the implementer ran the affected analyzer tests, the architecture tests, and the Release build, and CI ran the rest.
- Roles spawned more than once: spec author 11, test implementer 7, implementer 8, cleaner 2, spec checker 2, auditor 2. Causes: four question batches, the repair round, and three merges of `main`, two of them with conflicts.
- Most expensive: the first test implementer, the full spec draft, the first implementer, and the first audit.
- One departure from the continue-or-fresh table: the third spec author was continued twice for one-sentence corrections.
- `main` took a requirement ID the run already used, so five IDs were renumbered in specs, tests, and comments.
- The issue manager wrapped `scripts/apply-fix.sh` in its own `flock` on the repository, which waited for itself for about ten minutes and held up the validator's build. The validator's build time includes that wait.

## Usage

Session `4cfdcaa3-7226-5b09-9b6f-5037e5ff834d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 43 | 112 | 218 | 91.516 | 12.399 | 25.805.603 | 532.575 | 0 | 532.575 | 70.684 | 151.569 | 0:41:23 |
| spec-author | 1 | a2d776f933e7daa07 | Spec author for issue 1091 | large | medium | 1 | 14 | 28 | 27.380 | 11.172 | 2.417.887 | 288.765 | 288.765 | 0 | 15.659 | 280.010 | 0:07:33 |
| spec-author | 2 | a98831283ea3edf6f | Full spec draft for issue 1091 | large | medium | 1 | 24 | 48 | 94.327 | 32.281 | 3.839.992 | 821.591 | 821.591 | 0 | 15.872 | 127.182 | 0:28:06 |
| skeptic | 1 | a86a1cba1132ec7ba | Skeptic for issue 1091 | large | high | 1 | 21 | 42 | 52.880 | 27.555 | 4.097.140 | 301.839 | 301.839 | 0 | 15.230 | 293.053 | 0:13:41 |
| spec-author | 3 | af7769697e03f5f19 | Spec amendment for issue 1091 | large | medium | 3 | 25 | 54 | 46.209 | 14.351 | 4.440.882 | 463.967 | 463.967 | 0 | 16.039 | 234.919 | 0:13:53 |
| test-implementer | 1 | a124014781dac2582 | Tests for issue 1091 | large | medium | 3 | 37 | 74 | 96.318 | 29.358 | 6.135.058 | 556.826 | 556.826 | 0 | 15.859 | 194.600 | 0:23:18 |
| implementer | 1 | ab186e679de4bcb34 | Implement issue 1091 | large | medium | 1 | 20 | 40 | 81.608 | 33.079 | 4.501.772 | 350.982 | 350.982 | 0 | 15.840 | 342.045 | 0:21:29 |
| spec-author | 4 | af7af3a413887adad | Spec update after implementation | large | medium | 1 | 11 | 22 | 19.031 | 5.880 | 999.059 | 133.100 | 133.100 | 0 | 16.125 | 123.879 | 0:09:47 |
| test-implementer | 2 | aa7e0682f8df21b1a | Correct and add tests | large | medium | 3 | 19 | 42 | 26.936 | 5.195 | 2.520.830 | 183.113 | 183.113 | 0 | 16.086 | 173.933 | 0:11:29 |
| spec-author | 5 | a1e2863d14d147453 | Narrow RH8030-001 for unions | large | medium | 1 | 6 | 12 | 6.148 | 1.935 | 205.581 | 61.367 | 61.367 | 0 | 15.843 | 52.428 | 0:00:45 |
| implementer | 2 | aa8c6398e6039fc35 | Remove test-only code | large | medium | 1 | 7 | 14 | 5.971 | 1.074 | 269.948 | 57.115 | 57.115 | 0 | 16.038 | 46.921 | 0:03:30 |
| cleaner | 1 | a190f33b48d1d6cb8 | Clean up issue 1091 | medium | low | 1 | 7 | 14 | 2.979 | 487 | 186.077 | 40.158 | 40.158 | 0 | 15.838 | 24.322 | 0:03:11 |
| spec-author | 6 | a490000ea828ddcd4 | Resolve spec merge conflicts | large | medium | 2 | 9 | 18 | 13.126 | 4.560 | 617.259 | 124.043 | 124.043 | 0 | 16.004 | 113.883 | 0:01:40 |
| test-implementer | 3 | a3b754a83d2ce4195 | Resolve test merge conflicts | large | medium | 1 | 9 | 18 | 8.029 | 1.464 | 420.659 | 79.528 | 79.528 | 0 | 15.957 | 69.415 | 0:01:14 |
| implementer | 3 | a5b0bffcd4aedeb9c | Resolve code merge conflicts | large | medium | 2 | 10 | 20 | 9.221 | 1.599 | 617.762 | 101.113 | 101.113 | 0 | 16.282 | 90.675 | 0:04:46 |
| spec-checker | 1 | abc06361dc0a17525 | Spec check for issue 1091 | medium | medium | 1 | 16 | 32 | 20.461 | 10.565 | 2.242.751 | 225.491 | 225.491 | 0 | 15.525 | 209.968 | 0:04:57 |
| spec-author | 7 | a57861778ff16eaff | Spec update for batch 4 | large | medium | 1 | 11 | 22 | 15.450 | 5.488 | 755.694 | 117.282 | 117.282 | 0 | 16.045 | 101.239 | 0:03:23 |
| test-implementer | 4 | ae39e642470f2364c | Tests for batch 4 answer | large | medium | 2 | 11 | 22 | 13.843 | 3.170 | 665.214 | 97.971 | 97.971 | 0 | 16.140 | 81.833 | 0:10:41 |
| implementer | 4 | ab84f3eb7ff3ef5d7 | RH8101 with generated parts | large | medium | 1 | 8 | 16 | 9.911 | 2.342 | 319.141 | 65.340 | 65.340 | 0 | 16.102 | 55.082 | 0:08:10 |
| spec-author | 8 | a1a930a6324bcb2c6 | Resolve second spec merge | large | medium | 1 | 9 | 18 | 13.332 | 5.363 | 870.015 | 173.344 | 173.344 | 0 | 15.974 | 164.274 | 0:01:50 |
| implementer | 5 | abe9c86d8110ef172 | Resolve second code merge | large | medium | 2 | 10 | 20 | 7.972 | 1.089 | 651.569 | 95.008 | 95.008 | 0 | 16.397 | 85.514 | 0:03:55 |
| test-implementer | 5 | a3cdfe6b93d8d41f0 | Close two test gaps | large | medium | 1 | 9 | 18 | 12.120 | 2.081 | 578.606 | 101.767 | 101.767 | 0 | 16.158 | 91.453 | 0:06:45 |
| auditor | 1 | ae7bddc9b4296effe | Audit issue 1091 | large | high | 1 | 25 | 50 | 62.376 | 30.228 | 4.324.912 | 502.023 | 502.023 | 0 | 15.709 | 158.805 | 0:17:31 |
| test-implementer | 6 | a91f99db6cfb11f65 | Repair round 1: tests | large | medium | 2 | 14 | 28 | 20.095 | 5.550 | 965.068 | 119.054 | 119.054 | 0 | 15.779 | 110.181 | 0:06:55 |
| spec-author | 9 | a7d6395831c522783 | Repair round 1: specs | large | medium | 1 | 10 | 20 | 18.602 | 5.684 | 812.391 | 128.823 | 128.823 | 0 | 15.692 | 118.975 | 0:03:55 |
| implementer | 6 | affa0bd1a893d1193 | Repair round 1: code | large | medium | 1 | 12 | 24 | 12.899 | 2.576 | 871.110 | 111.795 | 111.795 | 0 | 15.696 | 101.943 | 0:10:00 |
| cleaner | 2 | a214ae36bbc66bd36 | Repair round 1: cleanup | medium | low | 1 | 5 | 10 | 1.615 | 80 | 86.555 | 25.165 | 25.165 | 0 | 15.526 | 9.641 | 0:02:22 |
| spec-checker | 2 | aa6897adbd3c07f2e | Repair round 1: spec check | medium | medium | 1 | 10 | 20 | 15.204 | 9.132 | 726.256 | 121.146 | 121.146 | 0 | 15.141 | 106.007 | 0:04:21 |
| spec-author | 10 | a850ad8883574a2ec | State decisions 27 and 28 | large | medium | 1 | 11 | 22 | 16.362 | 4.153 | 864.244 | 131.379 | 131.379 | 0 | 15.610 | 115.771 | 0:05:25 |
| test-implementer | 7 | a0efe8a209f6f9e97 | Tests for decision 27 | large | medium | 2 | 11 | 22 | 13.749 | 3.224 | 570.701 | 85.294 | 85.294 | 0 | 15.748 | 69.548 | 0:05:06 |
| implementer | 7 | a07be24462dcc2db0 | Implement decision 27 | large | medium | 1 | 8 | 16 | 6.574 | 733 | 262.365 | 52.676 | 52.676 | 0 | 15.654 | 42.866 | 0:06:40 |
| auditor | 2 | a8e5ac00ffddde472 | Audit repair round 1 | large | high | 1 | 13 | 26 | 24.547 | 11.011 | 1.765.254 | 214.790 | 214.790 | 0 | 15.199 | 199.593 | 0:04:48 |
| issue-manager | 1 | a0fb29ac6c6ce90e0 | File the follow-up issue | medium | medium | 3 | 14 | 28 | 8.106 | 2.806 | 615.681 | 130.480 | 130.480 | 0 | 14.938 | 54.980 | 0:11:08 |
| spec-author | 11 | a9ac5cec65f661cd0 | Fix change doc header row | large | medium | 1 | 4 | 8 | 1.539 | 16 | 60.874 | 30.989 | 30.989 | 0 | 15.429 | 15.562 | 0:00:11 |
| validator | 1 | a85421677c8ced107 | Full validation | small | low | 3 | 18 | 36 | 4.672 | 246 | 399.780 | 164.868 | 164.868 | 0 | 15.034 | 23.326 | 0:28:56 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 490 | 982 | 828.071 | 264.610 | 71.226.590 | 6.083.459 | 5.550.884 | 532.575 |
| medium | 52 | 104 | 48.365 | 23.070 | 3.857.320 | 542.440 | 542.440 | 0 |
| small | 18 | 36 | 4.672 | 246 | 399.780 | 164.868 | 164.868 | 0 |
| **Total** | 560 | 1.122 | 881.108 | 287.926 | 75.483.690 | 6.790.767 | 6.258.192 | 532.575 |

## Time

Duration of each spawn:

| Role | Spawn | Duration |
|---|---|---|
| lead (main session) | 1 | 0:41:23 |
| spec-author | 1 | 0:07:33 |
| spec-author | 2 | 0:28:06 |
| skeptic | 1 | 0:13:41 |
| spec-author | 3 | 0:13:53 |
| test-implementer | 1 | 0:23:18 |
| implementer | 1 | 0:21:29 |
| spec-author | 4 | 0:09:47 |
| test-implementer | 2 | 0:11:29 |
| spec-author | 5 | 0:00:45 |
| implementer | 2 | 0:03:30 |
| cleaner | 1 | 0:03:11 |
| spec-author | 6 | 0:01:40 |
| test-implementer | 3 | 0:01:14 |
| implementer | 3 | 0:04:46 |
| spec-checker | 1 | 0:04:57 |
| spec-author | 7 | 0:03:23 |
| test-implementer | 4 | 0:10:41 |
| implementer | 4 | 0:08:10 |
| spec-author | 8 | 0:01:50 |
| implementer | 5 | 0:03:55 |
| test-implementer | 5 | 0:06:45 |
| auditor | 1 | 0:17:31 |
| test-implementer | 6 | 0:06:55 |
| spec-author | 9 | 0:03:55 |
| implementer | 6 | 0:10:00 |
| cleaner | 2 | 0:02:22 |
| spec-checker | 2 | 0:04:21 |
| spec-author | 10 | 0:05:25 |
| test-implementer | 7 | 0:05:06 |
| implementer | 7 | 0:06:40 |
| auditor | 2 | 0:04:48 |
| issue-manager | 1 | 0:11:08 |
| spec-author | 11 | 0:00:11 |
| validator | 1 | 0:28:56 |

From the timing log, 121 lines, number of runs and summed seconds. Runs that were started at the same time are added up, so the sums are above the wall-clock time:

| Role | Project | Scope | Runs | Seconds |
|---|---|---|---|---|
| spec-author | architecture | full | 6 | 786 |
| test-implementer | analyzer | focused | 29 | 1,897 |
| test-implementer | architecture | full | 11 | 1,646 |
| test-implementer | core | focused | 1 | 5 |
| test-implementer | formatter | focused | 3 | 7 |
| implementer | analyzer | focused | 18 | 1,676 |
| implementer | architecture | full | 8 | 925 |
| implementer | core | focused | 5 | 23 |
| implementer | core | full | 3 | 129 |
| implementer | formatter | focused | 7 | 360 |
| cleaner | analyzer | focused | 2 | 95 |
| cleaner | core | focused | 1 | 4 |
| spec-checker | architecture | full | 2 | 314 |
| validator | analyzer, architecture, cli, core, formatter, playground, tooling | full | 7 | 1,286 |
| validator | selfhosting | focused | 1 | 115 |

Builds: implementer 12 (906 s), cleaner 2 (172 s), lead 2 (169 s), validator 1 (646 s).
Tests in sum: test implementer 3,555 s, implementer 3,113 s, validator 1,401 s, spec author 786 s, spec checker 314 s, cleaner 99 s.
The cost tests of the implementer do not appear as a project of their own: they ran without the log or are missing from it.

## Decisions taken

29. The ones a reviewer could overrule are in the pull request's review notes. One of them, 25, was withdrawn: it deferred a defect that `squad/maintainer.md`, escalation 2, does not let the lead defer; the spec checker noticed.

## Suggestions

- State in the role files that a repository script is never wrapped in a `flock` of its own. The script takes the same lock, so the call waits for itself (this run: about ten minutes).
- A run that adds requirement IDs should check `origin/main` for new IDs right before the test implementer starts. The collision here cost three spawns.
- The guard behind the high finding passed the skeptic and the spec checker. A check question for both, whether a guard predicts what a fix writes, would have found it before the audit.
- SonarCloud's rules run only in CI, so a finding costs a full CI round after publishing.
