# playground-aot

| | |
|---|---|
| Date | 2026-12-22 |
| Run | issue #2216 |
| Pull request | #2414 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Should the deployed Playground be built with AOT (profile-guided or full), given shorter Format times against a larger download? | No, keep today's build | yes |

## Cost

- One stop, no repair round, no role spawned twice. The run ended with a measurement, written in a comment on the issue, and no code or workflow change.
- Claimed as tooling, published as docs: the diff holds only this note. Skipped: spec author, skeptic, and test implementer (tooling lane, no tool test), and cleaner, spec checker, auditor, and validator, because nothing was left to write or check.
- Most expensive: the implementer's measurement pass (1:47:17), which published five builds, two of them slow (694 s and 1187 s), and ran five browser rounds over them.

## Usage

Session `a197a19a-67be-557d-b24b-12f53ac451f9`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 11 | 25 | 9.471 | 2.182 | 1.009.450 | 361.397 | 0 | 361.397 | 67.840 | 81.019 | 0:02:02 |
| implementer | 1 | aed94c89baf408f85 | Measure Playground AOT publish | large | medium | 1 | 20 | 40 | 27.993 | 7.227 | 914.106 | 552.474 | 552.474 | 0 | 16.159 | 89.895 | 1:47:17 |
| issue-manager | 1 | ad64bdad04d9588bc | Write AOT measurement into issue | medium | medium | 1 | 5 | 10 | 5.581 | 406 | 117.856 | 40.762 | 40.762 | 0 | 15.051 | 25.713 | 0:00:33 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 31 | 65 | 37.464 | 9.409 | 1.923.556 | 913.871 | 552.474 | 361.397 |
| medium | 5 | 10 | 5.581 | 406 | 117.856 | 40.762 | 40.762 | 0 |
| **Total** | 36 | 75 | 43.045 | 9.815 | 2.041.412 | 954.633 | 593.236 | 361.397 |

## Time

- Spawns: implementer 1:47:17, issue manager 0:00:33.
- The timing log holds no entry: no role ran `scripts/build.sh` or `scripts/test.sh`. The publishes ran `dotnet publish` directly, outside the repository.

## Decisions taken

Three: the tooling lane instead of behavior change, a measurement pass before any change, and the docs lane without further roles once nothing was changed.

## Suggestions

- The lanes have no path for an issue whose result may be a measurement alone. This run used the implementer for a pass without a change and recorded the skipped roles by hand; a stated measurement pass would remove both decisions.
