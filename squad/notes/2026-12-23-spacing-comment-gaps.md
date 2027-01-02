# spacing-comment-gaps

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1078 |
| Pull request | #2440 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Which spacing rules stop reporting a gap that touches a comment: all, only the named ones, or only where the formatter keeps the gap | All, RH6001 to RH6024 | yes |
| 2 | output question | RH6016 and RH6021, a comment on one side and wrong spacing on the other: is the fix offered for the other side | Yes, for that side only | yes |
| 3 | output question | The same for RH6002, which question 2 had left out | A rule of the maintainer's own instead of an option: spacing rules are about whitespace between code, and a comment that sticks to code is a separate rule (#1160) | no, asked back as 4 and 5 |
| 4 | output question | Does the RH6002 fix correct only the side without the comment, or also add the spaces around the comment | Only the side without the comment | yes |
| 5 | output question | Is a space between a comment and the comma reported | No | yes |

## Cost

Three question stops: the shape question before the draft (1 and 2), one after the skeptic (3, with a second round over PR #2445, which touches the same area), and its confirmation (4 and 5). Two repair rounds. The first came from the spec checker (one requirement did not open with its normative sentence). The second came from the first audit: the shared comment check used a Roslyn lookup that is quadratic in the number of siblings, and a similar cost in RH6002 that `main` already had was taken in. No validator failure.

Spawned more than once: spec author five times (shape question, full draft, amendment after the answers, code owners, sentence order), test implementer three times (tests, disputed tests, cost tests), spec checker three times, and implementer, cleaner, and auditor twice. No role was skipped. The run was most expensive in the full spec draft (28:29, 23 specs) and the first audit (24:30).

Before the claim's build, the environment refused the download host of `dotnet-install.sh`; the SDK came from the official container image instead.

## Usage

Session `8b6bd1b5-a7c7-5195-bdce-6f58caa18728`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 25 | 63 | 121 | 53.824 | 8.441 | 11.592.120 | 516.753 | 0 | 516.753 | 70.823 | 199.573 | 0:12:18 |
| spec-author | 1 | acafc212865b57c96 | Spec author for #1078 | large | medium | 1 | 14 | 28 | 18.110 | 5.683 | 1.452.578 | 148.034 | 148.034 | 0 | 15.741 | 139.197 | 0:10:16 |
| spec-author | 2 | a2b316d4ae4b96cb1 | Full spec draft for #1078 | large | medium | 1 | 14 | 28 | 42.439 | 14.448 | 1.698.314 | 638.521 | 638.521 | 0 | 15.858 | 221.700 | 0:28:29 |
| skeptic | 1 | aa1669eacbf6abb7d | Skeptic for #1078 spec | large | high | 1 | 16 | 32 | 37.332 | 16.937 | 1.953.548 | 381.617 | 381.617 | 0 | 15.336 | 207.171 | 0:17:56 |
| spec-author | 3 | a27b4739347a25d4f | Spec amendment for #1078 | large | medium | 1 | 12 | 24 | 20.547 | 5.661 | 1.100.815 | 152.154 | 152.154 | 0 | 16.597 | 135.559 | 0:07:43 |
| test-implementer | 1 | a6dc044ef440d78c5 | Tests for #1078 | large | medium | 1 | 24 | 48 | 56.902 | 9.835 | 3.997.927 | 385.695 | 385.695 | 0 | 16.449 | 266.354 | 0:18:19 |
| implementer | 1 | a1d94bceaa2878cbf | Implement #1078 | large | medium | 1 | 13 | 26 | 24.656 | 7.726 | 1.215.810 | 151.159 | 151.159 | 0 | 16.514 | 140.489 | 0:07:33 |
| spec-author | 4 | a55499da013c8790b | Add SHARED-SPACING code owners | large | medium | 1 | 5 | 10 | 2.888 | 257 | 158.570 | 45.575 | 45.575 | 0 | 16.499 | 34.920 | 0:02:28 |
| test-implementer | 2 | a5539784dd4e9d86b | Correct disputed tests | large | medium | 2 | 9 | 18 | 14.923 | 2.592 | 511.970 | 83.280 | 83.280 | 0 | 16.653 | 72.471 | 0:05:09 |
| cleaner | 1 | aebf69380d3e7ac30 | Clean the #1078 change | medium | low | 1 | 10 | 20 | 4.343 | 572 | 297.673 | 41.808 | 41.808 | 0 | 16.380 | 25.430 | 0:03:07 |
| spec-checker | 1 | aefc259f3eb67dc00 | Spec check for #1078 | medium | medium | 1 | 11 | 22 | 20.692 | 13.688 | 1.084.734 | 179.901 | 179.901 | 0 | 15.947 | 163.956 | 0:04:14 |
| spec-author | 5 | a5e326cb1d4f2cbfe | Reorder SHARED-SPACING-001 sentences | large | medium | 1 | 4 | 8 | 2.122 | 239 | 80.125 | 33.231 | 33.231 | 0 | 16.482 | 16.751 | 0:02:07 |
| auditor | 1 | a132b1595293891b8 | Audit #1078 | large | high | 2 | 17 | 34 | 32.736 | 12.163 | 2.822.622 | 497.821 | 497.821 | 0 | 16.075 | 268.244 | 0:24:30 |
| spec-checker | 2 | ae1e4b02cb4d1916e | Recheck reworded requirement | medium | medium | 1 | 7 | 14 | 3.786 | 1.386 | 195.960 | 40.131 | 40.131 | 0 | 15.975 | 30.601 | 0:00:38 |
| test-implementer | 3 | a1f3df5bced81dd74 | Cost tests for audit finding | large | medium | 1 | 12 | 24 | 12.560 | 1.694 | 831.941 | 105.861 | 105.861 | 0 | 16.540 | 89.323 | 0:10:50 |
| implementer | 2 | abee36c0a1fe5f736 | Repair quadratic cost | large | medium | 1 | 7 | 14 | 6.703 | 1.222 | 301.456 | 68.037 | 68.037 | 0 | 16.558 | 57.323 | 0:04:53 |
| spec-checker | 3 | a5c71d247c11ffb92 | Spec check of repair | medium | medium | 1 | 6 | 12 | 2.947 | 715 | 177.034 | 58.874 | 58.874 | 0 | 15.962 | 42.914 | 0:00:18 |
| cleaner | 2 | af6695c6b1f24a39e | Clean the repair | medium | low | 2 | 6 | 12 | 2.300 | 260 | 140.365 | 35.505 | 35.505 | 0 | 16.444 | 19.063 | 0:02:32 |
| auditor | 2 | aceb8d21cc3eb99e8 | Audit the repair | large | high | 1 | 11 | 22 | 21.325 | 6.235 | 795.315 | 242.076 | 242.076 | 0 | 16.123 | 113.425 | 0:12:58 |
| validator | 1 | a54d86de75d4fd978 | Full test run | small | low | 2 | 13 | 26 | 5.231 | 825 | 302.152 | 103.207 | 103.207 | 0 | 16.060 | 21.763 | 0:17:39 |
| issue-manager | 1 | a21130793626243ff | Extend #1160 with exceptions | medium | medium | 1 | 5 | 10 | 6.496 | 2.987 | 117.662 | 43.434 | 43.434 | 0 | 15.925 | 27.511 | 0:00:43 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 221 | 437 | 347.067 | 93.133 | 28.513.111 | 3.449.814 | 2.933.061 | 516.753 |
| medium | 45 | 90 | 40.564 | 19.608 | 2.013.428 | 399.653 | 399.653 | 0 |
| small | 13 | 26 | 5.231 | 825 | 302.152 | 103.207 | 103.207 | 0 |
| **Total** | 279 | 553 | 392.862 | 113.566 | 30.828.691 | 3.952.674 | 3.435.921 | 516.753 |

## Time

Spawn durations are in the `Duration` column above. From the timing log, all spawns of a role together:

- spec-author: test runs ArchitectureTests 4 full (527 s).
- test-implementer: test runs Analyzer.Test 14 focused, ArchitectureTests 5 full, Core.Test 4 focused, Formatter.Test 3 focused (1007 s).
- implementer: test runs Analyzer.Test 8 focused, Core.Test 2 focused, ArchitectureTests 2 full, Formatter.Test 3 focused (493 s).
- cleaner: 3 builds (104 s); test runs Core.Test 2 focused, Analyzer.Test 3 focused, ArchitectureTests 2 full, Formatter.Test 1 focused (225 s).
- spec-checker: test runs ArchitectureTests 1 full (119 s).
- auditor: 1 build (0 s); test runs Analyzer.Test 4 focused, Formatter.Test 4 focused (173 s).
- validator: 1 build (45 s); test runs Analyzer.Test 1 focused, Formatter.Test 1 focused, Analyzer.Test 1 full, Formatter.Test 1 full, Core.Test 1 full, Cli.Test 1 full, ArchitectureTests 1 full, Tooling.Test 1 full, Playground.Test 1 full, SelfHosting.Test 1 focused (1037 s).

## Decisions taken

Twelve. The ones worth the maintainer's eye: the check whether whitespace ends at a comment is one shared decision in `Reihitsu.Core` instead of a copy per rule; the issue's reason, that the formatter keeps that whitespace, was dropped because it holds on one side of the comment only; the RH6002 cost in long lists was fixed as an adjacent fix.

## Suggestions

- A shape question that lists the rules with a two-sided check should be derived from the code, not from the issue. Evidence: question 2 called RH6016 and RH6021 a complete list and missed RH6002, which cost two further question rounds.
- The implementer could check a new lookup inside an analyzer against the repository's linear-cost helpers. Evidence: `SyntaxTriviaUtilities.FindTrivia` names exactly the problem in its summary, and missing it cost a repair round of five spawns (about 31 minutes).
