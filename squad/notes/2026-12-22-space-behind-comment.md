# space-behind-comment

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issues #2040, #1556 |
| Pull request | #2445 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | The space between a comment behind an opening bracket and the token behind the comment | A, always one space | Yes |
| 2 | output question | Which places that covers | A, every `(` and `[`, the `<` of type lists, and `->` | Yes |

## Cost

- Stops: one question batch, before the spec draft.
- Repair rounds: one, for a spec-checker finding: FMT-SPACE-002's rule order did not place the new requirement FMT-SPACE-045. Markdown only, so the cleaner was not run again. No validator failure.
- Skipped: the issue manager, because the run has no follow-up candidate.
- Spawned more than once: spec author three times, fresh for the amendment after the skeptic because the first had grown large, and fresh for the repair round; spec checker twice for the repair round.
- Most expensive: the skeptic, the first spec author, and the test implementer. The skeptic's trial of the change in a throwaway copy, with whole Analyzer, Formatter, and CLI runs, found 72 affected tests, most of which the spec author's list missed.
- The SDK could not be installed by `scripts/prepare.sh`: the session's network refuses `builds.dotnet.microsoft.com`. The lead took SDK 11.0.101 from the layers of Microsoft's own image on `mcr.microsoft.com`, checked by their digests.
- The validator ran the seven projects of the default run in two groups at the same time, the Analyzer project alone and the other six in a row, because the maintainer asked for slow suites to be split. No failure came from the concurrency. The Tooling project started only after the Analyzer project had almost finished and took 398 seconds, so the second group was the longer one.

## Usage

Session `02615f92-4e1c-5a3b-b701-3e99ba45b192`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 14 | 46 | 89 | 27.701 | 2.980 | 7.476.556 | 182.469 | 0 | 182.469 | 70.835 | 150.787 | 0:09:19 |
| spec-author | 1 | a720c9ad2f931a1ad | Spec author: space behind comment | large | medium | 2 | 25 | 52 | 42.576 | 13.305 | 2.912.217 | 314.961 | 314.961 | 0 | 15.743 | 184.305 | 0:12:13 |
| skeptic | 1 | a136f201f5bbfc2bb | Skeptic: space behind comment | large | high | 1 | 30 | 60 | 47.872 | 16.254 | 4.976.909 | 251.397 | 251.397 | 0 | 15.269 | 242.572 | 0:18:02 |
| spec-author | 2 | a24ab247de32107c3 | Spec author: amend change doc | large | medium | 1 | 6 | 12 | 6.173 | 1.062 | 250.482 | 64.860 | 64.860 | 0 | 15.930 | 55.834 | 0:05:35 |
| test-implementer | 1 | ac8c6dfbd94729482 | Test implementer: space behind comment | large | medium | 1 | 19 | 38 | 35.765 | 7.390 | 2.208.622 | 177.411 | 177.411 | 0 | 15.793 | 167.462 | 0:08:45 |
| implementer | 1 | a6e92f08508b1f9f8 | Implementer: space behind comment | large | medium | 1 | 10 | 20 | 8.607 | 1.806 | 518.494 | 79.156 | 79.156 | 0 | 15.740 | 70.319 | 0:05:26 |
| cleaner | 1 | a239ddea6be11ef06 | Cleaner: space behind comment | medium | low | 1 | 8 | 16 | 2.583 | 622 | 191.349 | 32.606 | 32.606 | 0 | 15.722 | 16.886 | 0:01:52 |
| spec-checker | 1 | a78b5967879569f96 | Spec checker: space behind comment | medium | medium | 1 | 9 | 18 | 9.246 | 4.178 | 471.392 | 105.900 | 105.900 | 0 | 15.251 | 90.651 | 0:02:58 |
| spec-author | 3 | ab4cf696d6bcfbc4e | Spec author: repair round 1 | large | medium | 1 | 7 | 14 | 4.649 | 736 | 250.238 | 52.070 | 52.070 | 0 | 15.818 | 42.096 | 0:02:52 |
| spec-checker | 2 | a580c77b42db31219 | Spec checker: after repair round 1 | medium | medium | 1 | 7 | 14 | 4.522 | 1.689 | 217.194 | 47.284 | 47.284 | 0 | 15.318 | 38.411 | 0:02:43 |
| auditor | 1 | a14f16e95202d314f | Auditor: space behind comment | large | high | 1 | 15 | 30 | 25.366 | 9.055 | 1.926.225 | 208.833 | 208.833 | 0 | 15.359 | 193.476 | 0:05:26 |
| validator | 1 | a7f7d1aa009e05656 | Validator: space behind comment | small | low | 1 | 11 | 22 | 4.459 | 528 | 257.153 | 63.581 | 63.581 | 0 | 15.439 | 19.648 | 0:16:16 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 158 | 315 | 198.709 | 52.588 | 20.519.743 | 1.331.157 | 1.148.688 | 182.469 |
| medium | 24 | 48 | 16.351 | 6.489 | 879.935 | 185.790 | 185.790 | 0 |
| small | 11 | 22 | 4.459 | 528 | 257.153 | 63.581 | 63.581 | 0 |
| **Total** | 193 | 385 | 219.519 | 59.605 | 21.656.831 | 1.580.528 | 1.398.059 | 182.469 |

## Time

Durations per spawn, from the table above: lead (main session) 0:09:19; spec-author 0:12:13 + 0:05:35 + 0:02:52; skeptic 0:18:02; test-implementer 0:08:45; implementer 0:05:26; cleaner 0:01:52; spec-checker 0:02:58 + 0:02:43; auditor 0:05:26; validator 0:16:16.

From the timing log:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| cleaner | 1 (51) | – | Analyzer 1, Cli 1, Formatter 1 | 63 |
| implementer | 2 (81) | Architecture 1 | Analyzer 2, Cli 2, Formatter 2 | 247 |
| lead | 1 (58) | – | – | – |
| skeptic | – | Analyzer 2, Cli 2, Formatter 2 | – | 840 |
| spec author | – | Architecture 3 | – | 345 |
| spec checker | – | Architecture 2 | – | 238 |
| test implementer | – | Architecture 1 | Formatter 5, Analyzer 2, Cli 1 | 213 |
| validator | 1 (52) | Analyzer, Architecture, Cli, Core, Formatter, Playground, Tooling 1 each | SelfHosting 1 | 1422 |

The sums count runs that overlap in full. The auditor ran neither script.

## Decisions taken

Ten. Worth the maintainer's look: `b[/* c */ ..2]` gets the space as a case the answers cover, although a range's `..` otherwise takes none in front of it. Question 2 called `->` the only place besides the brackets with the loss; the alignment comma of an interpolation has it too and keeps today's output.

## Suggestions

- The spec author's list of affected tests came from a text search and missed most of them. Where a change is as small as one rule's decision, a trial in a throwaway copy, as the skeptic did, finds the list at once.
- `scripts/prepare.sh` could fall back to an allowed official source of the SDK, or the environment's network could allow `builds.dotnet.microsoft.com`, so a run does not depend on the lead finding one.
- `squad/roles/validator.md` forbids splitting the default run. Two groups worked here; when that becomes the rule, the Tooling project belongs next to the shorter group.
