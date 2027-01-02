# three-star-comment-verdict

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #1661 |
| Pull request | #2488 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | RH5034: does a `/***` comment count as documentation or as an ordinary comment? | Ordinary comment | yes |
| 2 | output question | RH3201: is an empty comment next to a `/***` comment a paragraph break? | Yes, not reported | yes |
| 3 | output question | RH7501: does a `/***` comment at the `break` withhold the fix? | No | yes |
| 4 | output question | RH5412 to RH5416, RH5418: does a `/***` comment next to the semicolon withhold the fix? | No | yes |

## Cost

- One stop for the maintainer: one batch of four output questions.
- Behavior-change lane, although the issue proposed docs: the text definition was also implemented in `Reihitsu.Core`. No role of the lane was skipped.
- One repair round, from the spec checker: two requirement IDs were missing in the change doc's header row. The cleaner and the spec checker did not run again for that one row.
- The spec author ran four times: the shape question, the full draft, the amendment after the skeptic, and the header row. Each was a fresh agent, because the earlier one was large with a cold cache, or the follow-up was another area.
- The run was most expensive in the skeptic, which compared `main` with a scratch build over every token gap for 20 rules and ran three full test projects.
- No repair round was caused by a validator failure.

## Usage

Session `9d47a8cb-0c91-52cf-9588-562f9579d57d`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 35 | 66 | 26.640 | 2.646 | 6.334.111 | 193.899 | 0 | 193.899 | 70.757 | 168.959 | 0:07:05 |
| spec-author | 1 | a5b8031e6dd0baf85 | Spec author for issue 1661 | large | medium | 1 | 9 | 18 | 13.253 | 4.218 | 674.158 | 143.233 | 143.233 | 0 | 15.632 | 127.603 | 0:04:19 |
| spec-author | 2 | acfae41f99636f170 | Spec author full draft | large | medium | 1 | 11 | 22 | 24.596 | 8.293 | 1.040.399 | 157.118 | 157.118 | 0 | 15.718 | 148.304 | 0:11:29 |
| skeptic | 1 | ae2d052ae8b94d78d | Skeptic for issue 1661 | large | high | 1 | 21 | 42 | 35.730 | 13.014 | 2.300.498 | 551.346 | 551.346 | 0 | 15.213 | 179.666 | 0:30:32 |
| spec-author | 3 | a52395f3722f8e482 | Spec author amendment | large | medium | 1 | 10 | 20 | 18.412 | 7.311 | 794.897 | 122.584 | 122.584 | 0 | 15.880 | 113.608 | 0:07:19 |
| test-implementer | 1 | a852a8b457cc26815 | Test implementer for issue 1661 | large | medium | 1 | 15 | 30 | 37.647 | 8.768 | 2.010.454 | 215.058 | 215.058 | 0 | 15.735 | 206.229 | 0:11:05 |
| implementer | 1 | a2264a913385a53c5 | Implementer for issue 1661 | large | medium | 1 | 9 | 18 | 10.782 | 2.861 | 635.756 | 107.961 | 107.961 | 0 | 15.650 | 99.214 | 0:07:06 |
| cleaner | 1 | a0c8643b91bbf6e73 | Cleaner for issue 1661 | medium | low | 1 | 7 | 14 | 2.344 | 178 | 174.122 | 35.783 | 35.783 | 0 | 15.602 | 20.183 | 0:02:45 |
| spec-checker | 1 | a0a7ae901b8d14f58 | Spec checker for issue 1661 | medium | medium | 1 | 8 | 16 | 11.666 | 7.685 | 480.161 | 113.270 | 113.270 | 0 | 15.193 | 98.079 | 0:03:31 |
| spec-author | 4 | ada72badefeb915da | Fix change doc header row | large | medium | 1 | 5 | 10 | 2.263 | 207 | 115.387 | 29.055 | 29.055 | 0 | 15.628 | 20.331 | 0:02:26 |
| auditor | 1 | ac1bbeda997f04525 | Full audit for issue 1661 | large | high | 1 | 11 | 22 | 21.533 | 11.228 | 1.229.091 | 213.757 | 213.757 | 0 | 15.218 | 204.981 | 0:04:33 |
| validator | 1 | a78c1584a00723190 | Validator for issue 1661 | small | low | 1 | 12 | 24 | 4.856 | 624 | 249.722 | 97.070 | 97.070 | 0 | 15.156 | 20.726 | 0:22:16 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 126 | 248 | 190.856 | 58.546 | 15.134.751 | 1.734.011 | 1.540.112 | 193.899 |
| medium | 15 | 30 | 14.010 | 7.863 | 654.283 | 149.053 | 149.053 | 0 |
| small | 12 | 24 | 4.856 | 624 | 249.722 | 97.070 | 97.070 | 0 |
| **Total** | 153 | 302 | 209.722 | 67.033 | 16.038.756 | 1.980.134 | 1.786.235 | 193.899 |

## Time

Spawn durations are in the `Duration` column above.

Timing log (count, summed seconds), per role. The runs of the spec author and the skeptic include runs against scratch clones:

| Role | Script / project | Scope | Runs | Seconds |
|---|---|---|---|---|
| spec-author | Analyzer.Test | focused | 2 | 154 |
| spec-author | ArchitectureTests | full | 3 | 376 |
| skeptic | Core.Test | full | 1 | 28 |
| skeptic | Formatter.Test | full | 1 | 128 |
| skeptic | Analyzer.Test | full | 1 | 448 |
| test-implementer | Core.Test | focused | 2 | 8 |
| test-implementer | Analyzer.Test | focused | 2 | 112 |
| test-implementer | ArchitectureTests | full | 1 | 70 |
| implementer | Core.Test | focused | 2 | 10 |
| implementer | Analyzer.Test | focused | 2 | 226 |
| implementer | Formatter.Test | focused | 1 | 11 |
| implementer | ArchitectureTests | full | 1 | 80 |
| cleaner | build.sh | - | 1 | 60 |
| cleaner | Core.Test | focused | 1 | 3 |
| cleaner | Analyzer.Test | focused | 1 | 78 |
| spec-checker | ArchitectureTests | full | 1 | 137 |
| lead | build.sh | - | 1 | 56 |
| auditor | Analyzer.Test | focused | 1 | 39 |
| validator | build.sh | - | 1 | 53 |
| validator | Analyzer.Test | full | 1 | 430 |
| validator | Formatter.Test | full | 1 | 102 |
| validator | Core.Test | full | 1 | 12 |
| validator | Cli.Test | full | 1 | 72 |
| validator | ArchitectureTests | full | 1 | 112 |
| validator | Tooling.Test | full | 1 | 386 |
| validator | Playground.Test | full | 1 | 48 |
| validator | SelfHosting.Test | focused | 1 | 101 |

Builds: 3 runs, 169 s. Test runs: 31, 3171 s in total.

## Decisions taken

10. The ones worth the maintainer's eye: the RH3201 fix is withheld where removing an empty comment would change which comments document a declaration (RH3201-009), which goes beyond the issue; and four changed outputs of RH5034 and RH3201 that were not shown in the questions were decided by the answers. The register entry `rh3201-fix-joins-detached-doc-comment.md` was kept with its new output instead of deleted, because the register deletes a rare shape only when it becomes an issue or the maintainer drops it.

## Suggestions

- The shape question said its four cases were the complete list of changed outputs, and four more turned up in the draft and in the skeptic's sweep. For a change of a shared definition, have the spec author sweep the short comment sequences in a scratch build before the questions are asked, so the batch shows every direction of the change.
- `squad/deferred/README.md` does not say what happens to a rare shape whose output a run has decided. Its entry can be neither deleted nor reviewed usefully.
