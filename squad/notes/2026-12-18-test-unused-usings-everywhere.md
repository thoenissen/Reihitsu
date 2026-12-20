# test-unused-usings-everywhere

| | |
|---|---|
| Date | 2026-12-18 |
| Run | issue #2327 |
| Pull request | #2328 |

## Questions to the maintainer

None. The prompt carried the maintainer's clarification that the rule is to be active everywhere, which put the `src/` projects in scope next to the test projects the issue named.

## Cost

No stops. Three repair rounds, all on the new build-configuration tests or texts:

- Round 1 (spec checker): the change doc counted diagnostics (233) as directives (251).
- Round 2 (audit 10): the tests claimed the rule cannot be switched off, but missed rulesets, `NoWarn`, analyzer switches, and the package targets file; plus a wrong sentence in `scripts/README.md`.
- Round 3 (audit 15): the widened tests still missed further channels (an unimported nested `Directory.Build.props`, `DiscoverEditorConfigFiles`, `generated_code`, response-file switches). The lead refused the class instead of enumerating further: the tests pin the owners and the listed channels and claim nothing more; the planted-directive build check is the behavioural proof.

The lane widened at the claim from the issue's `tooling` to `behavior-change`, because removing unused directives from `src/` is a production path next to tooling paths and needs a change doc. The implementer and the validator dominate wall-clock time through the full test runs; the 251 removals themselves were mechanical.

## Usage

Session `0530c83f-5636-5351-843b-388128e61b2c`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 16 | 77 | 153 | 34.673 | 6.726 | 11.837.155 | 181.789 | 0 | 181.789 | 67.900 | 151.600 | 0:14:40 |
| spec-author | 1 | a2f19dec50971b3fa | Spec author for issue 2327 | large | medium | 1 | 24 | 48 | 16.451 | 6.952 | 1.150.791 | 65.902 | 65.902 | 0 | 14.512 | 57.235 | 0:03:55 |
| skeptic | 1 | a4ef6f89973736b54 | Skeptic for issue 2327 | large | high | 1 | 37 | 74 | 37.484 | 22.338 | 2.327.629 | 99.832 | 99.832 | 0 | 14.065 | 85.769 | 0:07:25 |
| spec-author | 2 | a9c25891345396f10 | Amend change doc for 2327 | large | medium | 1 | 10 | 20 | 7.187 | 939 | 290.762 | 34.826 | 34.826 | 0 | 14.634 | 26.037 | 0:01:03 |
| test-implementer | 1 | a8a85ade589d5542b | Test implementer for 2327 | large | medium | 1 | 24 | 48 | 26.261 | 6.671 | 1.242.270 | 77.069 | 77.069 | 0 | 14.559 | 68.355 | 0:04:57 |
| implementer | 1 | a123156e2b35aec2b | Implementer for 2327 | large | medium | 1 | 43 | 86 | 19.381 | 3.294 | 1.744.481 | 223.973 | 223.973 | 0 | 14.549 | 48.927 | 0:37:36 |
| cleaner | 1 | a3aa4708ad4645662 | Cleaner for 2327 | medium | low | 1 | 5 | 10 | 1.452 | 50 | 75.379 | 21.331 | 21.331 | 0 | 14.507 | 6.826 | 0:01:19 |
| spec-checker | 1 | a4b6cb8726f2edad7 | Spec check for 2327 | medium | medium | 1 | 5 | 10 | 2.552 | 465 | 98.820 | 35.185 | 35.185 | 0 | 14.062 | 21.125 | 0:00:34 |
| spec-author | 3 | ae4dde76b6131af2b | Repair change doc count | large | medium | 1 | 9 | 18 | 5.078 | 627 | 216.412 | 27.806 | 27.806 | 0 | 14.443 | 19.208 | 0:00:42 |
| spec-checker | 2 | ac953384bfbbc636b | Re-check spec for 2327 | medium | medium | 1 | 5 | 10 | 1.701 | 0 | 88.673 | 18.391 | 18.391 | 0 | 14.111 | 10.726 | 0:00:11 |
| auditor | 1 | ae1638891d7a95f45 | Audit issue 2327 | large | high | 1 | 31 | 62 | 36.552 | 21.266 | 2.987.953 | 146.824 | 146.824 | 0 | 14.090 | 132.736 | 0:05:50 |
| spec-author | 4 | ab10f6f68f333cf3e | Repair scripts README text | large | medium | 1 | 7 | 14 | 2.764 | 247 | 162.059 | 34.140 | 34.140 | 0 | 14.427 | 19.715 | 0:00:40 |
| test-implementer | 2 | a2a0c2efdbabc5aa0 | Repair tests for 2327 | large | medium | 1 | 24 | 48 | 30.928 | 9.666 | 1.404.620 | 80.749 | 80.749 | 0 | 14.570 | 72.024 | 0:05:40 |
| cleaner | 2 | a1236ea65e6d030e5 | Cleaner repair round 2 | medium | low | 1 | 4 | 8 | 1.410 | 43 | 62.955 | 25.026 | 25.026 | 0 | 14.530 | 10.498 | 0:01:07 |
| spec-checker | 3 | af165737abd8c6c7f | Spec check repair round 2 | medium | medium | 1 | 5 | 10 | 2.105 | 178 | 94.884 | 33.681 | 33.681 | 0 | 14.112 | 19.571 | 0:00:15 |
| auditor | 2 | ace5fc499d8b138ad | Audit repair round 2 | large | high | 1 | 28 | 56 | 32.132 | 17.647 | 1.735.260 | 109.469 | 109.469 | 0 | 14.087 | 95.384 | 0:05:25 |
| test-implementer | 3 | a2c7badc3994f2cbe | Repair round 3 tests | large | medium | 1 | 18 | 36 | 16.023 | 3.396 | 939.154 | 75.971 | 75.971 | 0 | 14.563 | 61.410 | 0:03:02 |
| spec-checker | 4 | ace7a0793ffc64975 | Spec check repair round 3 | medium | medium | 1 | 6 | 12 | 2.346 | 146 | 114.421 | 30.673 | 30.673 | 0 | 14.143 | 16.532 | 0:00:17 |
| cleaner | 3 | a976832df3ae57053 | Cleaner repair round 3 | medium | low | 1 | 4 | 8 | 1.115 | 0 | 55.136 | 20.993 | 20.993 | 0 | 14.516 | 6.479 | 0:01:19 |
| auditor | 3 | aceafa52857a601d3 | Audit repair round 3 | large | high | 1 | 16 | 32 | 13.788 | 5.551 | 766.214 | 72.992 | 72.992 | 0 | 14.099 | 58.895 | 0:02:19 |
| validator | 1 | aa867c2d00721df36 | Validate issue 2327 | small | low | 1 | 13 | 26 | 4.672 | 557 | 401.727 | 89.032 | 89.032 | 0 | 14.052 | 33.545 | 0:17:22 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 348 | 695 | 278.702 | 105.320 | 26.804.760 | 1.231.342 | 1.049.553 | 181.789 |
| medium | 34 | 68 | 12.681 | 882 | 590.268 | 185.280 | 185.280 | 0 |
| small | 13 | 26 | 4.672 | 557 | 401.727 | 89.032 | 89.032 | 0 |
| **Total** | 395 | 789 | 296.055 | 106.759 | 27.796.755 | 1.505.654 | 1.323.865 | 181.789 |

## Time

Spawn durations (from `scripts/usage.sh`): lead 0:14:38; spec author 0:03:55, 0:01:03, 0:00:42, 0:00:40; skeptic 0:07:25; test implementer 0:04:57, 0:05:40, 0:03:02; implementer 0:37:36; cleaner 0:01:19, 0:01:07, 0:01:19; spec checker 0:00:34, 0:00:11, 0:00:15, 0:00:17; auditor 0:05:50, 0:05:25, 0:02:19; validator 0:17:22.

From the timing log:

- Full test runs: each of Analyzer, Formatter, Core, Cli, Architecture, Tooling, and Playground ran twice (implementer, validator). Focused runs: 50 on `Reihitsu.SelfHosting.Test`, most of them mutation checks of the new tests.
- Spec author: 2 builds, 85 s (a scratch-worktree measurement).
- Skeptic: 1 build, 43 s (failed on its own probe).
- Test implementer: 1 build, 39 s; 44 test runs, 155 s.
- Implementer: 3 builds, 80 s; 8 test runs, 877 s.
- Cleaner: 3 builds, 141 s; 3 test runs, 27 s.
- Auditor: 1 test run, 20 s (on a deliberately mutated tree).
- Validator: 1 build, 40 s; 8 test runs, 968 s.

## Decisions taken

14, all internal. The one the maintainer may want to see: decision #13, refusing to pin every MSBuild/Roslyn channel that can switch IDE0005 off; the file-reading tests pin the owners of the setting and a list of common channels, and claim nothing more.

## Suggestions

- A test that claims a build behavior (a diagnostic is reported, a setting cannot be switched off) by reading build files is an enumeration of a computed result (FC-044). The skeptic's recommendation to add such tests led to two repair rounds. The test implementer's role file could say up front that a build-configuration test pins owners and values, and that the behavioural proof is a recorded build with a planted violation.
- The lead ran the cleaner and the spec checker in parallel in round 3; the spec checker then could not read the cleaner's handover. Run them in order.
