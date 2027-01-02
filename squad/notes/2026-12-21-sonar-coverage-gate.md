# sonar-coverage-gate

| | |
|---|---|
| Date | 2026-12-21 |
| Run | issue #2381 |
| Pull request | #2386 |

## Questions to the maintainer

None.

## Cost

- No stops. Tooling lane: implementer, spec checker, auditor, validator; spec author and skeptic not in the lane; test implementer skipped (a workflow has no tests); cleaner skipped at first (no C# or build file).
- One repair round: the auditor passed with one comment finding (two wrong statements in the XML comment of the new `dotnet-coverage` settings file). `scripts/verify-text-only.sh` does not cover XML, so the comment-only fix could not be proven text-only and ran as a full repair round (cleaner, spec checker, auditor on the repair). No validator failure caused it.
- Most expensive: the implementer (23 minutes, mostly local `dotnet-coverage` runs of the test loop to find the cause) and the first auditor, which re-ran the coverage collection to confirm it.

## Usage

Session `65d45fa5-a4b7-58a9-8baa-6f801e60acea`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 4 | 32 | 66 | 11.689 | 1.836 | 3.671.931 | 112.409 | 0 | 112.409 | 63.139 | 80.764 | 0:10:25 |
| implementer | 1 | a80a48b84e85cb17d | Implementer for #2381 | large | medium | 1 | 30 | 60 | 17.128 | 5.464 | 1.225.982 | 112.274 | 112.274 | 0 | 15.679 | 47.921 | 0:22:55 |
| spec-checker | 1 | a2ddae9a07a88cdcb | Spec checker for #2381 | medium | medium | 1 | 4 | 8 | 1.274 | 66 | 65.440 | 16.826 | 16.826 | 0 | 14.973 | 8.299 | 0:00:08 |
| auditor | 1 | a6bb55583f8d187f1 | Auditor for #2381 | large | high | 1 | 32 | 64 | 25.516 | 13.189 | 2.139.989 | 97.267 | 97.267 | 0 | 15.038 | 88.672 | 0:06:09 |
| cleaner | 1 | a2861e63dbed2f512 | Cleaner repair for #2381 | medium | low | 1 | 4 | 8 | 1.585 | 0 | 60.230 | 23.159 | 23.159 | 0 | 15.550 | 7.611 | 0:00:09 |
| spec-checker | 2 | a83a5249d21634c0e | Spec checker repair #2381 | medium | medium | 1 | 4 | 8 | 1.470 | 100 | 63.174 | 25.329 | 25.329 | 0 | 15.047 | 10.284 | 0:00:10 |
| auditor | 2 | a61bed416e0938c17 | Auditor repair #2381 | large | high | 1 | 6 | 12 | 4.064 | 461 | 131.085 | 25.689 | 25.689 | 0 | 15.159 | 16.973 | 0:00:46 |
| validator | 1 | a3c7797293aa67cb4 | Validator for #2381 | small | low | 1 | 10 | 20 | 4.125 | 633 | 199.249 | 39.734 | 39.734 | 0 | 14.946 | 13.154 | 0:11:14 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 100 | 202 | 58.397 | 20.950 | 7.168.987 | 347.639 | 235.230 | 112.409 |
| medium | 12 | 24 | 4.329 | 166 | 188.844 | 65.314 | 65.314 | 0 |
| small | 10 | 20 | 4.125 | 633 | 199.249 | 39.734 | 39.734 | 0 |
| **Total** | 122 | 246 | 66.851 | 21.749 | 7.557.080 | 452.687 | 340.278 | 112.409 |

## Time

- Spawn durations: implementer 0:22:55, spec checker 0:00:08, auditor 0:06:09, cleaner 0:00:09, spec checker (repair) 0:00:10, auditor (repair) 0:00:46, validator 0:11:14; lead 0:10:25.
- Timing log: implementer — 1 build (114 s), 1 focused run of `Reihitsu.ArchitectureTests` (43 s); validator — 1 build (42 s), 1 full run of each of the seven default projects (608 s in total). The implementer's and the auditor's `dotnet-coverage` runs call `dotnet test` directly, as the workflow does, so they are not in the log.

## Decisions taken

Three: test implementer skipped, cleaner skipped for the first pass, and the comment-only audit finding run as a repair round because the text-only proof does not cover XML. The auditor's hint that the scanner may also analyze the Debug builds `dotnet run` makes was not turned into a follow-up: it is unverified and the PR's `sonarcloud` job shows the gate result.

## Suggestions

- A comment-only change to a non-C# configuration file (XML, YAML) cannot be proven text-only today, so a one-sentence comment fix costs a full repair round. Extending `verify-text-only.sh` to XML comments, or letting the lead accept a comment-only diff of such a file by inspection, would have saved three spawns.
