# rh5104-comment-kinds

| | |
|---|---|
| Date | 2026-12-23 |
| Run | issue #1433 |
| Pull request | #2441 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1.1 | output question | RH5104 on a `///` behind code that documents the next member | A: not reported | yes |
| 1.2 | output question | RH5104 on documentation in front of its own member, on the same line | A: not reported | yes |
| 1.3 | output question | The fix for a `///` behind the last member, which would become documentation | A: reported, no fix | yes |
| 2.1 | output question | RH5104 on a comment next to an interpolated string that spans several lines | A: every comment outside the string is reported | yes |
| 2.2 | output question | RH5104 on a comment that starts with three stars | A: unchanged, reported and moved | yes |

## Cost

- Stops: two batches of output questions, one before the full spec draft and one after the skeptic.
- Repair rounds: two. Round 1 followed the spec check: one sentence of a requirement without a MUST. Round 2 followed the audit: a filter in the token walk that decided nothing. Neither changed an output, and no validator failure caused either.
- Spec author four times: shape questions, full draft, amendment after the second batch, round 1. Each spawn was fresh, because the answers reached a cold cache. Implementer, cleaner, spec checker, and auditor ran twice because of the repair rounds.
- Most expensive: the first audit and the skeptic, then the test implementer.
- The spec author's first question about interpolated strings showed an incomplete *Before*; the skeptic found it before the question was asked.
- `dotnet-install.sh` could not be downloaded in this environment (`builds.dotnet.microsoft.com` is not on its allowlist). The SDK was unpacked from the package feed on `packages.microsoft.com` instead, after checking the feed's signature and checksums.

## Usage

Session `01f44c85-aee1-590a-956e-4a04e586af07`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 49 | 95 | 32.404 | 2.732 | 8.533.274 | 343.174 | 0 | 343.174 | 70.824 | 166.442 | 0:14:53 |
| spec-author | 1 | af803a623b157441e | Spec author for #1433 | large | medium | 1 | 14 | 28 | 18.212 | 6.119 | 1.125.030 | 111.499 | 111.499 | 0 | 15.723 | 102.680 | 0:04:15 |
| spec-author | 2 | a187c318577f8d937 | Full spec draft for #1433 | large | medium | 1 | 13 | 26 | 27.714 | 10.522 | 1.204.132 | 140.948 | 140.948 | 0 | 15.830 | 132.022 | 0:07:51 |
| skeptic | 1 | a5cd48d085b42669d | Skeptic for #1433 | large | high | 1 | 17 | 34 | 42.790 | 21.440 | 1.999.005 | 185.253 | 185.253 | 0 | 15.357 | 176.340 | 0:07:15 |
| spec-author | 3 | ac3444e55a227a1a7 | Amend spec draft for #1433 | large | medium | 1 | 8 | 16 | 13.215 | 3.247 | 538.492 | 97.667 | 97.667 | 0 | 16.091 | 88.480 | 0:06:00 |
| test-implementer | 1 | adb97b8b2e3ff2602 | Tests for #1433 | large | medium | 1 | 17 | 34 | 38.402 | 11.121 | 2.065.005 | 181.680 | 181.680 | 0 | 15.963 | 172.623 | 0:12:52 |
| implementer | 1 | a0a6219247ad518d9 | Implement #1433 | large | medium | 1 | 13 | 26 | 24.996 | 10.495 | 1.127.955 | 134.414 | 134.414 | 0 | 15.891 | 125.426 | 0:08:23 |
| cleaner | 1 | a8e78bd97bb067591 | Clean up #1433 | medium | low | 1 | 6 | 12 | 2.170 | 98 | 148.255 | 27.345 | 27.345 | 0 | 15.847 | 18.403 | 0:02:33 |
| spec-checker | 1 | a7b9da9002c3e208b | Spec check for #1433 | medium | medium | 1 | 10 | 20 | 15.619 | 10.623 | 633.026 | 105.483 | 105.483 | 0 | 15.409 | 96.519 | 0:03:23 |
| spec-author | 4 | a59e7baedbff20d00 | Repair RH5104-009 wording | large | medium | 1 | 4 | 8 | 1.790 | 160 | 74.289 | 24.015 | 24.015 | 0 | 15.926 | 14.993 | 0:00:13 |
| spec-checker | 2 | acc33ee3788ec4a07 | Recheck RH5104-009 repair | medium | medium | 1 | 4 | 8 | 1.260 | 169 | 65.596 | 17.584 | 17.584 | 0 | 15.293 | 8.736 | 0:01:56 |
| auditor | 1 | a14999f9c4f09787c | Audit #1433 | large | high | 1 | 17 | 34 | 40.374 | 19.460 | 2.640.559 | 224.199 | 224.199 | 0 | 15.498 | 215.143 | 0:09:15 |
| implementer | 2 | a53d2dc178cb1ba90 | Repair audit finding 1 | large | medium | 1 | 6 | 12 | 4.818 | 806 | 177.506 | 40.303 | 40.303 | 0 | 15.958 | 31.248 | 0:04:15 |
| cleaner | 2 | a110d212a39a8943d | Clean up audit repair | medium | low | 1 | 6 | 12 | 1.926 | 168 | 130.840 | 32.781 | 32.781 | 0 | 15.852 | 16.931 | 0:02:25 |
| auditor | 2 | a41e28c1f5b6505c1 | Audit the repair | large | high | 1 | 6 | 12 | 7.486 | 1.947 | 195.237 | 52.027 | 52.027 | 0 | 15.461 | 43.008 | 0:01:27 |
| validator | 1 | a242c87861a82a5a8 | Validate #1433 | small | low | 1 | 13 | 26 | 4.211 | 674 | 259.812 | 51.461 | 51.461 | 0 | 15.351 | 12.611 | 0:20:48 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 164 | 325 | 252.201 | 88.049 | 19.680.484 | 1.535.179 | 1.192.005 | 343.174 |
| medium | 26 | 52 | 20.975 | 11.058 | 977.717 | 183.193 | 183.193 | 0 |
| small | 13 | 26 | 4.211 | 674 | 259.812 | 51.461 | 51.461 | 0 |
| **Total** | 203 | 403 | 277.387 | 99.781 | 20.918.013 | 1.769.833 | 1.426.659 | 343.174 |

## Time

Durations per spawn, from the table above: lead (main session) 0:14:53; spec-author 0:04:15 + 0:07:51 + 0:06:00 + 0:00:13; skeptic 0:07:15; test-implementer 0:12:52; implementer 0:08:23 + 0:04:15; cleaner 0:02:33 + 0:02:25; spec-checker 0:03:23 + 0:01:56; auditor 0:09:15 + 0:01:27; validator 0:20:48.

From the timing log. A focused `Formatter` run belongs to the `cost` project set, which spans the analyzer and the formatter tests:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| auditor | – | – | Analyzer 1 | 56 |
| cleaner | 2 (102) | Architecture 2 | Analyzer 4, Formatter 2 | 158 |
| implementer | – | Architecture 2 | Analyzer 8, Formatter 2 | 424 |
| lead | 1 (54) | – | – | 0 |
| spec-author | – | Architecture 2 | – | 228 |
| spec-checker | – | Architecture 1 | – | 101 |
| test-implementer | – | – | Analyzer 4, Formatter 1 | 140 |
| validator | 1 (47) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | SelfHosting 1 | 1077 |

## Decisions taken

13 decisions. Worth the maintainer's eye: 5 (the shared helper and the shared requirement keep counting `/***` as documentation by its text, and only RH5104 departs from it), 6 (the fix stays offered for a `///` behind the first top-level statement, whose text the compiler then writes to the documentation of `Program` although it warns about it), and 9 (the shared helper in `CommentPositionUtilities` was restructured for speed; the audit found its answers unchanged). Decisions 11 and 13 left out the cleaner after a change of one sentence and the spec checker after the removal of dead code.

## Suggestions

- `scripts/prepare.sh` could fall back to the Microsoft package feed when the installer's host is blocked. Without the manual step, this run would have stopped at the claim.
- A repair that only removes code without effect cost a cleaner and an audit spawn on top of the implementer. The auditor could name such a finding as one a proof closes, as it does for comments.
