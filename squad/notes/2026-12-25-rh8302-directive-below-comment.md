# rh8302-directive-below-comment

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #2447 |
| Pull request | #2489 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 10 | Whether to declare unsupported a `///` comment that documents nothing behind a `/* */` on its line, with a blank line and a directive or comment below it | A: no | Yes |

## Cost

- Stops: one, for escalation 10, which was not about the run's issue.
- Repair rounds: none.
- Roles spawned more than once: the spec author three times. The second spawn corrected a sentence the skeptic found false; the third added the reference to SHARED-WS-001, which the new base class of the code fix called for.
- Most expensive: the validator (0:19:16) and the auditor (0:13:00).

## Usage

Session `5ee480b4-7643-53e6-86d5-a57ed379a8b3`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 13 | 33 | 62 | 22.813 | 2.225 | 5.254.087 | 167.162 | 0 | 167.162 | 70.759 | 140.107 | 0:05:57 |
| spec-author | 1 | aad4f7b0b8be684ef | Spec clarification for RH8302 | large | medium | 1 | 11 | 22 | 16.083 | 4.494 | 879.502 | 122.507 | 122.507 | 0 | 15.732 | 113.679 | 0:05:59 |
| skeptic | 1 | a5bdd6e24297cecf3 | Premise check for RH8302 run | large | high | 1 | 11 | 22 | 28.662 | 12.199 | 1.025.117 | 177.280 | 177.280 | 0 | 15.195 | 162.087 | 0:07:03 |
| spec-author | 2 | af1d9a04659a072d4 | Correct RH8302-004 wording | large | medium | 1 | 6 | 12 | 3.585 | 540 | 204.981 | 58.098 | 58.098 | 0 | 15.680 | 49.322 | 0:03:22 |
| test-implementer | 1 | a15d2deffb65a28be | Reproduction and tests for RH8302 | large | medium | 1 | 12 | 24 | 19.223 | 4.033 | 1.024.614 | 127.310 | 127.310 | 0 | 15.701 | 117.453 | 0:05:34 |
| implementer | 1 | a8b1023511effd188 | Make the RH8302 tests pass | large | medium | 1 | 9 | 18 | 6.036 | 654 | 479.188 | 87.462 | 87.462 | 0 | 15.646 | 77.660 | 0:03:28 |
| cleaner | 1 | ae5efa08a37387527 | Format and warning-free Release build | medium | low | 1 | 5 | 10 | 1.707 | 200 | 97.514 | 30.158 | 30.158 | 0 | 15.687 | 14.473 | 0:01:27 |
| spec-author | 3 | a069da4d91f884927 | Name SHARED-WS in RH8302-004 | large | medium | 2 | 5 | 10 | 2.400 | 261 | 146.887 | 39.802 | 39.802 | 0 | 15.694 | 31.012 | 0:00:14 |
| spec-checker | 1 | a6ab392d00e513bcc | Check specs and tags for RH8302 | medium | medium | 1 | 7 | 14 | 6.999 | 3.698 | 296.518 | 82.488 | 82.488 | 0 | 15.133 | 67.357 | 0:02:47 |
| auditor | 1 | ab3d603874c2d4f8b | Full audit of the RH8302 fix | large | high | 1 | 13 | 26 | 26.002 | 10.059 | 1.258.169 | 339.844 | 339.844 | 0 | 15.232 | 165.683 | 0:13:00 |
| validator | 1 | ab810479f877b6e52 | Build and full default test run | small | low | 2 | 18 | 36 | 6.001 | 1.192 | 470.516 | 68.767 | 68.767 | 0 | 15.293 | 21.006 | 0:19:16 |
| issue-manager | 1 | ac7a8c71c0956b77c | File two follow-up issues | medium | medium | 1 | 9 | 18 | 5.957 | 1.450 | 352.075 | 68.674 | 68.674 | 0 | 15.093 | 53.583 | 0:00:46 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 100 | 196 | 124.804 | 34.465 | 10.272.545 | 1.119.465 | 952.303 | 167.162 |
| medium | 21 | 42 | 14.663 | 5.348 | 746.107 | 181.320 | 181.320 | 0 |
| small | 18 | 36 | 6.001 | 1.192 | 470.516 | 68.767 | 68.767 | 0 |
| **Total** | 139 | 274 | 145.468 | 41.005 | 11.489.168 | 1.369.552 | 1.202.390 | 167.162 |

## Time

Durations per spawn, from the table above: lead (main session) 0:05:57; spec-author 0:05:59 + 0:03:22 + 0:00:14; skeptic 0:07:03; test-implementer 0:05:34; implementer 0:03:28; cleaner 0:01:27; spec-checker 0:02:47; auditor 0:13:00; validator 0:19:16; issue-manager 0:00:46. The harness reported longer times for the two spawns with two prompts: 0:02:30 for the third spec-author spawn and 0:23:20 for the validator.

From the timing log:

| Role | Builds (s) | Full runs | Focused runs | Test time (s) |
|---|---|---|---|---|
| cleaner | 1 (58) | – | Analyzer 1 | 16 |
| implementer | – | Architecture 1 | Analyzer 2 | 211 |
| lead | 1 (62) | – | – | 0 |
| spec-author | – | Architecture 4 | – | 424 |
| spec-checker | – | Architecture 1 | – | 124 |
| test-implementer | – | Architecture 1 | Analyzer 3 | 182 |
| validator | 1 (140) | Analyzer 1, Architecture 1, Cli 1, Core 1, Formatter 1, Playground 1, Tooling 1 | SelfHosting 1 | 2007 |

The validator ran the test projects at the same time where the machine (4 cores, 15 GB) carried it: the eight test runs, 2007 s in sum, took about 1130 s.

## Decisions taken

Six, all internal. One shows in an output and is named in the pull request: the fix is withheld for the whole class of SHARED-BLANK-011, also where only a comment follows the blank lines and the result would compile.

## Suggestions

- The spec author's draft said the fix "is offered for every reported run except ...", a sentence copied from another rule's spec. It is false for every rule, because the shared requirements that withhold a fix apply without being listed. The phrase still stands in RH5023 to RH5028, RH6004, and the shared spec for blank lines around region directives; the spec author's role file could name it as one to avoid.
- `scripts/apply-fix.sh` needs several gigabytes for a sweep of a hundred fixtures, so a role should not run it next to other heavy commands. In this run the kernel killed one of the auditor's sweeps. #2493 tracks it.
