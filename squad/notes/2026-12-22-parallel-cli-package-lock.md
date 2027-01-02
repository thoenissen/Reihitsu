# parallel-cli-package-lock

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2418 |
| Pull request | #2419 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None asked.

## Cost

No stops and no repair round. The audit passed with one documentation finding: a new README sentence claimed more than holds for `build.sh`. The spec author corrected it, and the text-only proof covered the correction, so no second audit ran. No role was spawned more than once.

The spec author and the skeptic did not run before the tests, as the tooling lane states.

The most expensive step was the validator: 53 minutes, because the background time limit stopped two full default runs during the Tooling project before the third completed. The first focused run of the test implementer took 614 s through a defect in its first test version.

`origin/main` moved twice. The first merge came before the validator. The second came after it and overlapped in two files in separate hunks; it got the lane-check and locked-package tests (228 passed) instead of a second full run.

## Usage

Session `e323b17a-6dc1-517a-bc10-4cbb31e8cfb2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 9 | 26 | 49 | 18.723 | 2.292 | 3.780.777 | 198.117 | 0 | 198.117 | 67.187 | 130.932 | 0:10:10 |
| test-implementer | 1 | ad34835f9e7730d80 | Tests for issue #2418 | large | medium | 1 | 15 | 30 | 24.168 | 9.255 | 924.971 | 188.597 | 188.597 | 0 | 15.626 | 93.224 | 0:19:18 |
| implementer | 1 | a546653b233de3292 | Implement issue #2418 | large | medium | 1 | 13 | 26 | 16.026 | 5.242 | 769.964 | 78.279 | 78.279 | 0 | 15.894 | 69.288 | 0:17:19 |
| cleaner | 1 | acccb21471147201b | Clean up #2418 changes | medium | low | 1 | 7 | 14 | 2.363 | 527 | 177.922 | 39.924 | 39.924 | 0 | 15.555 | 24.371 | 0:02:20 |
| spec-checker | 1 | ab4774bdd260214f9 | Spec check for #2418 | medium | medium | 1 | 6 | 12 | 4.039 | 1.313 | 197.580 | 65.107 | 65.107 | 0 | 15.103 | 50.006 | 0:00:56 |
| auditor | 1 | a08ea66d1945d9ec6 | Audit #2418 | large | high | 1 | 10 | 20 | 17.692 | 9.758 | 700.788 | 126.889 | 126.889 | 0 | 15.217 | 111.674 | 0:07:30 |
| spec-author | 1 | a35bc6b089c59d84c | Fix README finding #1 | large | medium | 1 | 5 | 10 | 3.658 | 698 | 123.072 | 39.871 | 39.871 | 0 | 15.626 | 24.247 | 0:02:40 |
| validator | 1 | a1e84a27205c87606 | Full validation of #2418 | small | low | 2 | 15 | 30 | 5.417 | 571 | 249.444 | 149.775 | 149.775 | 0 | 15.116 | 17.912 | 0:53:28 |
| issue-manager | 1 | a9555a8ab8f544a8d | File follow-up for #2418 | medium | medium | 1 | 6 | 12 | 3.367 | 509 | 155.651 | 42.387 | 42.387 | 0 | 15.014 | 27.375 | 0:00:26 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 69 | 135 | 80.267 | 27.245 | 6.299.572 | 631.753 | 433.636 | 198.117 |
| medium | 19 | 38 | 9.769 | 2.349 | 531.153 | 147.418 | 147.418 | 0 |
| small | 15 | 30 | 5.417 | 571 | 249.444 | 149.775 | 149.775 | 0 |
| **Total** | 103 | 203 | 95.453 | 30.165 | 7.080.169 | 928.946 | 730.829 | 198.117 |

## Time

Spawn durations from the `Duration` column above: test implementer 19:18, implementer 17:19, cleaner 2:20, spec checker 0:56, auditor 7:30, spec author 2:40, validator 53:28, issue manager 0:26.

Timing log:

| Role | Builds | Focused test runs | Full test runs |
|---|---|---|---|
| test implementer | – | 3 Tooling, 809 s | 1 Architecture, 95 s |
| implementer | 54, 409 s (nearly all of them parallel measurements) | 2 Tooling, 108 s | 2 Architecture, 218 s; 5 Cli, 53 s (parallel measurements) |
| cleaner | 1, 56 s | 1 Tooling, 58 s | – |
| auditor | 1, 45 s | 1 Tooling, 251 s | – |
| spec author | – | – | 1 Architecture, 133 s |
| validator | 1, 57 s | 1 SelfHosting (line-count rows), 71 s | Analyzer, Formatter, Core, Cli, and Architecture 3 times each, 1793 s; Tooling and Playground once each, 341 s |
| lead | – | 1 Tooling, 70 s | – |

## Decisions taken

4. Ones the maintainer may want to see: `build.sh` and `test.sh` count as scripts of the issue, so they no longer write the CLI package either; two remaining collisions, one of them the analyzer package's with the same mechanism, went to #2421 instead of into this run; the second merge of `origin/main` got focused tests instead of a new full run.

## Suggestions

- The validator lost about 30 minutes to two default runs that its background time limit stopped. Its role file could name the time limit to set for the background command, since the default run now takes about 17 minutes.
- An issue that names one of two projects with the same mechanism leaves the other to a follow-up. The intake check could look for the mechanism in sibling projects before the lane is claimed.
