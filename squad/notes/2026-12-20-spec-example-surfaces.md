# spec-example-surfaces

| | |
|---|---|
| Date | 2026-12-20 |
| Run | issue #2300 |
| Pull request | #2365 |

## Questions to the maintainer

None.

## Cost

No stops, no repair rounds; every role spawned once. Tooling lane over Markdown only: implementer, spec checker, reduced audit, validator (build-free case). The lead's Release build before the auditor (section 6, step 3) was the one build of the run, on a diff no build reads.

## Usage

Session `88443cff-4a7a-5144-82b6-801a3986c97b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 3 | 25 | 51 | 8.445 | 960 | 2.652.452 | 131.653 | 0 | 131.653 | 66.418 | 65.307 | 0:07:58 |
| implementer | 1 | a09348ec7511e2c41 | Implement issue #2300 docs change | large | medium | 1 | 15 | 30 | 8.111 | 2.109 | 459.634 | 40.857 | 40.857 | 0 | 15.584 | 25.275 | 0:04:22 |
| spec-checker | 1 | a6ac916ad0367c661 | Spec check for issue #2300 | medium | medium | 1 | 5 | 10 | 1.963 | 145 | 95.330 | 30.785 | 30.785 | 0 | 15.065 | 15.722 | 0:00:15 |
| auditor-light | 1 | a2d2b3fde9db98bf5 | Reduced audit for issue #2300 | large | medium | 1 | 9 | 18 | 6.020 | 1.188 | 222.899 | 31.715 | 31.715 | 0 | 15.181 | 21.918 | 0:01:07 |
| validator | 1 | a4419586451186ad9 | Validate issue #2300 final tree | small | low | 1 | 5 | 10 | 2.308 | 208 | 79.809 | 23.896 | 23.896 | 0 | 15.024 | 8.874 | 0:02:07 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 49 | 99 | 22.576 | 4.257 | 3.334.985 | 204.225 | 72.572 | 131.653 |
| medium | 5 | 10 | 1.963 | 145 | 95.330 | 30.785 | 30.785 | 0 |
| small | 5 | 10 | 2.308 | 208 | 79.809 | 23.896 | 23.896 | 0 |
| **Total** | 59 | 119 | 26.847 | 4.610 | 3.510.124 | 258.906 | 127.253 | 131.653 |

## Time

Spawn durations (from `scripts/usage.sh`): lead 0:07:58, implementer 0:04:22, spec checker 0:00:15, auditor-light 0:01:07, validator 0:02:07.

Timing log: implementer — 1 full architecture test run (Debug), 181 s; lead — 1 Release build, 61 s; validator — 1 full architecture test run (Release), 116 s. No focused runs.

## Decisions taken

Three: the tooling lane; skipping the test implementer (no tested tool changes, no test reads `Example:` fences); accepting the implementer's naming of the non-C# input fences and tab-marker `text` blocks under the code sub-bullet, so existing specs conform as the issue's "Done when" asks.

## Suggestions

The section 6, step 3 Release build is mandatory even when the diff is build-free by the validator's own definition; for such a diff it costs a minute and checks nothing. The playbook could skip it in the build-free case.
