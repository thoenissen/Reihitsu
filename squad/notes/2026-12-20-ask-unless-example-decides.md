# ask-unless-example-decides

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2346 |
| Pull request | #2349 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|

None. The run changed only process files (tooling lane); nothing visible was in question.

## Cost

No stops. One repair round: the first audit found two medium findings in the new text (a rule stated twice with diverging conditions, and an intake rule wider than the problem) and a broken link. So the implementer, spec checker, and auditor were each spawned twice. The expensive part was the validator: 33 minutes for a Markdown-only diff, because it ran the full default test set, and its first run was stopped at the 10-minute background limit and run again.

## Usage

Session `35453177-2202-59d0-870f-3f173cc8e74b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 8 | 42 | 79 | 17.860 | 2.590 | 5.205.616 | 114.689 | 0 | 114.689 | 68.766 | 85.221 | 0:03:57 |
| implementer | 1 | aa289a8a609e20fb0 | Implement issue 2346 process change | large | medium | 1 | 17 | 34 | 17.040 | 9.237 | 904.732 | 85.071 | 85.071 | 0 | 15.570 | 76.405 | 0:03:24 |
| spec-checker | 1 | a16f58a23fde316e9 | Spec check for issue 2346 | medium | medium | 1 | 10 | 20 | 2.700 | 225 | 247.283 | 27.226 | 27.226 | 0 | 14.856 | 18.816 | 0:00:22 |
| auditor | 1 | ab138ba1832448711 | Audit issue 2346 change | large | high | 1 | 29 | 58 | 29.271 | 18.623 | 2.189.539 | 110.798 | 110.798 | 0 | 14.911 | 102.330 | 0:04:40 |
| implementer | 2 | a168b7428737621e4 | Repair round 1 for issue 2346 | large | medium | 1 | 11 | 22 | 7.561 | 2.062 | 357.487 | 40.376 | 40.376 | 0 | 15.495 | 31.785 | 0:01:15 |
| spec-checker | 2 | a9b0563afd7de2a05 | Spec check repair round 1 | medium | medium | 1 | 9 | 18 | 3.480 | 492 | 214.526 | 41.880 | 41.880 | 0 | 14.889 | 26.993 | 0:00:40 |
| auditor | 2 | ae8fb2d11dc7455a2 | Audit repair round 1 | large | high | 1 | 18 | 36 | 16.990 | 9.489 | 1.012.301 | 82.361 | 82.361 | 0 | 14.961 | 73.843 | 0:02:44 |
| validator | 1 | afe3da7d9398fa486 | Validate final tree 2346 | small | low | 1 | 13 | 26 | 3.774 | 384 | 243.719 | 102.069 | 102.069 | 0 | 14.813 | 16.790 | 0:33:07 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 117 | 229 | 88.722 | 42.001 | 9.669.675 | 433.295 | 318.606 | 114.689 |
| medium | 19 | 38 | 6.180 | 717 | 461.809 | 69.106 | 69.106 | 0 |
| small | 13 | 26 | 3.774 | 384 | 243.719 | 102.069 | 102.069 | 0 |
| **Total** | 149 | 293 | 98.676 | 43.102 | 10.375.203 | 604.470 | 489.781 | 114.689 |

## Time

Spawn durations: implementer 3:24 and 1:15 (repair), spec checker 0:22 and 0:40, auditor 4:40 and 2:44, validator 33:07; lead 3:38.

Timing log (validator only; no other role built or tested): one Release build, 46 s; one full run per test project — Analyzer 646 s, Formatter 94 s, Core 7 s, Cli 64 s, ArchitectureTests 80 s, Tooling 24 s, Playground 7 s; test runs summed 922 s. The log has no line for the validator's first, stopped test run. The lead's own pre-audit Release build (55 s) was not logged.

## Decisions taken

Six: the reading of "an unchanged requirement's example" (an example, or a statement that gives exactly one output); the three repairs of the first audit's findings; and accepting that a several-issue bug-fix batch where one issue names an output question now needs a split; and, after publishing, merging `main` (#2348, #2352), which changed `squad/lead.md`, `squad/roles/skeptic.md`, and `squad/roles/spec-author.md` in paragraphs this change does not touch and restates none of its rules, relying on CI instead of a second audit. The first is worth the maintainer's look, because the issue's wording could also be read as "examples only".

## Suggestions

- The validator ran the full default test set (about 15 minutes of tests) for a diff of Markdown process files only, and its first attempt hit the 10-minute background limit. A tooling-lane run whose diff changes no C# or build file could run the validator with only the tests that read process files (ArchitectureTests, Tooling), or skip it like the cleaner; the evidence is this run's 33-minute validator stage against 13 minutes for every other role together.
