# switch-doc-mode

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #1564 |
| Pull request | #2435 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | #1564 (tests lane) and #2130 (docs lane) were named in one prompt: split, or one combined run? | Split; #1564 here, #2130 in a run of its own | yes |

## Cost

One stop (escalation 8, before the claim), no output-question batch, no repair round. The run ended as *Not reachable*: the skeptic showed that no caller formats with `DocumentationMode.None`. The spec author ran twice, the second time to revert the first draft; the first draft and its checks were the run's avoidable cost, because the tests lane runs the spec author before the skeptic checks reachability. The spec author did name a caller, a code fix on a document parsed with `None`, but only a scratch program built such a document.

## Usage

Session `15d45583-5fec-5c44-88dd-5ea0536bf12b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 7 | 21 | 42 | 16.162 | 2.068 | 3.008.605 | 157.624 | 0 | 157.624 | 70.305 | 125.644 | 0:03:10 |
| spec-author | 1 | ac85261565f6f55c3 | Spec author for #1564 | large | medium | 1 | 13 | 26 | 16.627 | 3.993 | 1.096.284 | 122.792 | 122.792 | 0 | 15.698 | 113.998 | 0:06:08 |
| skeptic | 1 | ac87003554886fc57 | Skeptic for #1564 | large | high | 1 | 20 | 40 | 34.926 | 16.738 | 2.544.506 | 204.472 | 204.472 | 0 | 15.268 | 195.648 | 0:05:05 |
| issue-manager | 1 | ab1d9a5a5be720ce6 | File follow-up for #1564 run | medium | medium | 1 | 7 | 14 | 4.336 | 1.431 | 219.080 | 43.126 | 43.126 | 0 | 15.222 | 33.287 | 0:00:32 |
| spec-author | 2 | ab08aa022816b529c | Revert spec diff for #1564 | large | medium | 2 | 5 | 10 | 1.426 | 39 | 101.793 | 24.863 | 24.863 | 0 | 15.822 | 15.945 | 0:00:09 |
| spec-checker | 1 | a19b3a00ea5ead064 | Spec check for #1564 | medium | medium | 1 | 4 | 8 | 1.734 | 552 | 81.454 | 31.204 | 31.204 | 0 | 15.279 | 21.308 | 0:00:11 |
| validator | 1 | a74df2714d2f8879d | Validate #1564 run | small | low | 1 | 5 | 10 | 2.287 | 389 | 84.748 | 16.513 | 16.513 | 0 | 15.214 | 7.763 | 0:01:56 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 59 | 118 | 69.141 | 22.838 | 6.751.188 | 509.751 | 352.127 | 157.624 |
| medium | 11 | 22 | 6.070 | 1.983 | 300.534 | 74.330 | 74.330 | 0 |
| small | 5 | 10 | 2.287 | 389 | 84.748 | 16.513 | 16.513 | 0 |
| **Total** | 75 | 150 | 77.498 | 25.210 | 7.136.470 | 600.594 | 442.970 | 157.624 |

## Time

Spawns: spec author 0:06:08 and 0:00:09, skeptic 0:05:05, issue manager 0:00:32, spec checker 0:00:11, validator 0:01:56; lead 0:03:10.

| Role | Builds | Build time | Full test runs | Focused test runs | Test time |
|---|---|---|---|---|---|
| spec-author | 1 | 143 s | 2 (architecture) | 0 | 161 s |
| validator | 0 | – | 1 (architecture) | 0 | 104 s |

The skeptic ran scratch programs and logged no build or test run.

## Decisions taken

Five. Worth seeing: the issue is not implemented, and its drafted spec text was reverted, because no caller reaches the case. The IDE and `MSBuildWorkspace` part of that evidence was read in the dotnet/roslyn source, not run; Rider and OmniSharp were not checked.

## Suggestions

- In the tests lane, check reachability before the spec author writes. The issue itself said that the parse options a code fix gets were "not established", and an intake check of that sentence would have saved the draft and its revert.
