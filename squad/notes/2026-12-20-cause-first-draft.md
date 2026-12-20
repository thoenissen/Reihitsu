# cause-first-draft

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2343 |
| Pull request | #2348 |

## Questions to the maintainer

_None._

## Cost

No stops and no repair rounds. The audit passed with one text finding: an ambiguous attachment of "by its cause" in spec-author step 6. The implementer was continued once to reword it. A text-only proof against the audited commit replaced a second audit. Tooling lane: the run spawned the implementer, spec checker, auditor and validator. It skipped the spec author and skeptic (the lane runs neither), the test implementer (prose role files; no test pins their wording), and the cleaner (no C# or build file changed). The full default test run was the most expensive step: the validator took about 17 minutes of wall-clock time for a Markdown-only diff.

## Usage

Session `80390aa5-9589-571e-9c89-8b2fc36c37fc`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 4 | 27 | 58 | 7.606 | 1.177 | 2.892.807 | 93.103 | 0 | 93.103 | 68.769 | 60.891 | 0:08:37 |
| implementer | 1 | a1bc8db122a058346 | Implement issue 2343 | large | medium | 2 | 12 | 26 | 6.085 | 740 | 341.946 | 40.680 | 40.680 | 0 | 15.364 | 25.318 | 0:05:07 |
| spec-checker | 1 | a3129ca83001f3063 | Spec check issue 2343 | medium | medium | 1 | 5 | 10 | 1.652 | 57 | 82.295 | 24.577 | 24.577 | 0 | 14.861 | 9.718 | 0:00:11 |
| auditor | 1 | ad54d3fb95159c277 | Audit issue 2343 | large | high | 1 | 16 | 32 | 12.058 | 5.901 | 633.054 | 72.601 | 72.601 | 0 | 14.925 | 57.678 | 0:01:50 |
| validator | 1 | ac2d8c6f118c669e2 | Validate issue 2343 | small | low | 1 | 10 | 20 | 3.028 | 317 | 151.016 | 53.142 | 53.142 | 0 | 14.839 | 8.721 | 0:16:40 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 55 | 116 | 25.749 | 7.818 | 3.867.807 | 206.384 | 113.281 | 93.103 |
| medium | 5 | 10 | 1.652 | 57 | 82.295 | 24.577 | 24.577 | 0 |
| small | 10 | 20 | 3.028 | 317 | 151.016 | 53.142 | 53.142 | 0 |
| **Total** | 70 | 146 | 30.429 | 8.192 | 4.101.118 | 284.103 | 191.000 | 93.103 |

## Time

Spawn durations from `scripts/usage.sh`: lead 0:08:37; implementer 0:05:07 (two prompts: the change and the repair); spec checker 0:00:11; auditor 0:01:50; validator 0:16:40. `sdd/work/cause-first-draft/timing.log` was never written, so build and test counts per role come from the handovers. The implementer made two focused architecture-test runs. The lead made one Release build before the audit (about 1 minute). The validator made one Release build and one full default test run.

## Decisions taken

One: the implementer, not the spec author, repairs the audit's wording finding, because the implementer owns role-file text in the tooling lane.

## Suggestions

- In a tooling-lane run that changes only Markdown, the default test set adds about 16 minutes and checks nothing beyond the architecture tests (link and reference checks) that the implementer had already run. One option is to limit the validator to the architecture and tooling projects when the diff has no C# or build file.
- The auditor noted that in the bug-fix lane the skeptic's premise check may run before any spec-author clarification. The new skeptic question 12, which checks a draft for a list of shapes, would then never see that spec text. Worth checking when the effect of issue #2343 is measured.
- None of the roles wrote the timing log. The role prompts could name the `REIHITSU_TIMING_LOG` prefix explicitly.
