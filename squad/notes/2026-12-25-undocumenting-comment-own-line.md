# undocumenting-comment-own-line

| | |
|---|---|
| Date | 2026-12-25 |
| Run | issue #1077 |
| Pull request | #2486 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | output question | Does the blank line below a comment that documents nothing stay? | Yes, collapsed to one | yes |
| 2 | output question | Is the blank line above a `/** */` that shares its line with code decided as for `/* */`? | Yes | yes |
| 3 | output question | Does the text of an own-line `///` that documents nothing stay as written? | Yes | yes |
| 4 | output question | Which rule reports its missing blank line, RH5020 or RH8303? | RH5020 | yes |
| 5 | output question | Does RH3201 report an empty `///` or `/** */` that documents nothing? | Yes | yes |
| 6 | output question | Does RH8308 report such a comment? | No | yes |
| 7 | output question | Does RH5020 report a documenting comment in documentation mode `None`? | No | yes |
| 8 | output question | Does RH5020 report a later `///` line of a comment behind code? | No | yes |
| 9 | output question | Does RH5306 report a list pattern with such a comment inside? | No | yes |
| 10 | output question | Does the RH5203 fix move such a comment line with the argument? | Yes | yes |
| 11 | output question | Do the RH5030 and RH3208 fixes keep such a comment behind the brace? | Yes | yes |

## Cost

Two stops, both for output questions: 1 to 5 before the full draft, 6 to 11 before the tests. No repair round from the auditor or the validator; the first audit passed. The spec checker had three findings about wording only. No role was skipped.

Spawned more than once: the spec author seven times (shape questions, draft, second answers, one wording decision, two merges, spec-check findings), the test implementer three times and continued once, the implementer four times, the cleaner twice.

Where it got expensive:

- **`main` moved four commits during the run, mostly in the same specs, helpers, and phases** (#2488, #2489, #2490, #2491). Two merges had conflicts in specs, code, and tests at once. Each went through the spec author, the test implementer, and the implementer in turn: about 42 and 38 minutes of role time, and seven of the spawns with the second cleaner run.
- **The skeptic took an hour.** It ran the fixes of 134 rules against their twins. That sweep found the misplaced comments in the statement and brace fixes, which the draft did not name.
- Sessions of roles that run fixes side by side ran out of memory once (`scripts/apply-fix.sh`, four at a time).

## Usage

Session `fe0787ac-3322-56a9-9df5-6bfc7e75e75b`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth | Duration |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 26 | 82 | 158 | 73.238 | 7.794 | 14.577.300 | 404.638 | 0 | 404.638 | 70.757 | 211.377 | 0:19:46 |
| spec-author | 1 | ac8dbc4ff5c1b48b0 | Spec author for #1077 | large | medium | 1 | 19 | 38 | 28.440 | 7.624 | 2.191.796 | 706.839 | 706.839 | 0 | 15.872 | 197.129 | 0:34:06 |
| spec-author | 2 | a6a3bec18f555c0cb | Full spec draft for #1077 | large | medium | 1 | 50 | 100 | 92.168 | 31.889 | 10.809.976 | 482.347 | 482.347 | 0 | 16.025 | 113.698 | 0:19:18 |
| skeptic | 1 | ab31dc5ba724afc2d | Skeptic for #1077 draft | large | high | 1 | 46 | 92 | 66.703 | 27.046 | 7.979.035 | 2.053.763 | 2.053.763 | 0 | 15.364 | 129.378 | 1:02:56 |
| spec-author | 3 | aeb567c4642504427 | Spec author second pass #1077 | large | medium | 1 | 23 | 46 | 57.670 | 16.375 | 3.911.895 | 537.594 | 537.594 | 0 | 16.009 | 269.527 | 0:26:22 |
| test-implementer | 1 | a43fcd44add6c1189 | Test implementer for #1077 | large | medium | 3 | 73 | 148 | 120.116 | 25.320 | 13.496.326 | 1.167.690 | 1.167.690 | 0 | 15.988 | 138.342 | 0:39:49 |
| spec-author | 4 | aedec1f3c27cb8d40 | Spec wording for decision 13 | large | medium | 1 | 11 | 22 | 21.136 | 7.119 | 886.385 | 133.421 | 133.421 | 0 | 15.952 | 123.313 | 0:07:05 |
| implementer | 1 | a6deb757a13790b16 | Implementer for #1077 | large | medium | 1 | 61 | 122 | 105.019 | 38.886 | 11.637.748 | 1.436.609 | 1.436.609 | 0 | 15.927 | 290.874 | 0:45:58 |
| spec-author | 5 | ae52c98767252ac6b | Resolve spec merge conflicts | large | medium | 1 | 25 | 50 | 40.711 | 14.448 | 4.909.030 | 260.128 | 260.128 | 0 | 16.163 | 249.809 | 0:20:50 |
| test-implementer | 2 | a041957eeda21dc1c | Resolve test conflicts, fix two tests | large | medium | 2 | 16 | 32 | 29.715 | 7.614 | 1.878.711 | 180.504 | 180.504 | 0 | 15.951 | 170.397 | 0:08:27 |
| implementer | 2 | ad775bee6b1e709a0 | Resolve src conflicts, conclude merge | large | medium | 1 | 14 | 28 | 15.102 | 3.699 | 1.533.376 | 147.450 | 147.450 | 0 | 16.194 | 138.159 | 0:12:54 |
| cleaner | 1 | aacad7cce5c3d8afa | Cleaner for #1077 | medium | low | 1 | 8 | 16 | 2.745 | 332 | 231.401 | 34.601 | 34.601 | 0 | 15.762 | 25.744 | 0:03:35 |
| spec-author | 6 | a3050ec3029872664 | Resolve specs of second main merge | large | medium | 1 | 20 | 40 | 26.868 | 7.253 | 2.963.735 | 206.781 | 206.781 | 0 | 16.163 | 197.522 | 0:14:19 |
| test-implementer | 3 | a36274c1968651ffc | Resolve tests of second main merge | large | medium | 1 | 18 | 36 | 23.752 | 6.393 | 2.224.014 | 191.432 | 191.432 | 0 | 16.189 | 181.087 | 0:10:31 |
| implementer | 3 | ab384647309816d8f | Conclude second main merge | large | medium | 1 | 11 | 22 | 9.082 | 1.381 | 724.314 | 209.814 | 209.814 | 0 | 16.108 | 96.901 | 0:13:43 |
| cleaner | 2 | a56c90185d3856059 | Cleaner after second merge | medium | low | 1 | 6 | 12 | 2.468 | 262 | 132.839 | 31.926 | 31.926 | 0 | 15.778 | 16.150 | 0:04:26 |
| spec-checker | 1 | a3a7d04d44e257274 | Spec checker for #1077 | medium | medium | 2 | 19 | 38 | 23.649 | 13.618 | 3.646.825 | 294.867 | 294.867 | 0 | 15.389 | 279.480 | 0:04:48 |
| spec-author | 7 | a232b632b3ecc3f7e | Fix spec check findings 1, 2 | large | medium | 2 | 8 | 16 | 7.266 | 1.326 | 363.006 | 75.666 | 75.666 | 0 | 15.743 | 65.767 | 0:00:44 |
| implementer | 4 | ab68c0f5360ba55a0 | Fix spec check finding 3 | large | medium | 1 | 8 | 16 | 6.845 | 1.865 | 322.975 | 68.089 | 68.089 | 0 | 15.766 | 58.167 | 0:03:38 |
| auditor | 1 | ae464075c0389a302 | Full audit of #1077 | large | high | 1 | 58 | 116 | 73.288 | 24.592 | 11.644.084 | 608.044 | 608.044 | 0 | 15.439 | 240.267 | 0:33:21 |
| validator | 1 | a45d6515008a3f681 | Validate final tree of #1077 | small | low | 2 | 13 | 26 | 4.876 | 565 | 391.775 | 129.920 | 129.920 | 0 | 15.264 | 33.666 | 0:21:41 |
| issue-manager | 1 | a74a1019150825088 | File follow-up issue for #1077 | medium | medium | 1 | 8 | 16 | 4.726 | 1.349 | 272.562 | 56.678 | 56.678 | 0 | 15.169 | 41.511 | 0:00:34 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 543 | 1.082 | 797.119 | 230.624 | 92.053.706 | 8.870.809 | 8.466.171 | 404.638 |
| medium | 41 | 82 | 33.588 | 15.561 | 4.283.627 | 418.072 | 418.072 | 0 |
| small | 13 | 26 | 4.876 | 565 | 391.775 | 129.920 | 129.920 | 0 |
| **Total** | 597 | 1.190 | 835.583 | 246.750 | 96.729.108 | 9.418.801 | 9.014.163 | 404.638 |

## Time

Spawns: lead (main session) 0:19:46; spec-author 0:34:06, 0:19:18, 0:26:22, 0:07:05, 0:20:50, 0:14:19, 0:00:44; skeptic 1:02:56; test-implementer 0:39:49, 0:08:27, 0:10:31; implementer 0:45:58, 0:12:54, 0:13:43, 0:03:38; cleaner 0:03:35, 0:04:26; spec-checker 0:04:48; auditor 0:33:21; validator 0:21:41; issue-manager 0:00:34.

From the timing log. The implementer's complete project runs before the first merge, which its handover reports, are not in it.

| Role | Builds | Focused runs | Full runs | Build time | Test time |
|---|---|---|---|---|---|
| spec-author | 0 | Analyzer 1 | Architecture 7, Formatter 1, Core 1, Analyzer 1 | 0 s | 1576 s |
| test-implementer | 1 | Formatter 7, Analyzer 17, Core 2 | Architecture 4 | 69 s | 1710 s |
| implementer | 6 | 0 | Architecture 2, Core 2, Cli 2, Formatter 2, Analyzer 2 | 263 s | 1441 s |
| cleaner | 2 | Analyzer 2, Formatter 2, Core 2 | 0 | 131 s | 296 s |
| spec-checker | 0 | 0 | Architecture 1 | 0 s | 139 s |
| lead | 1 | 0 | 0 | 66 s | 0 s |
| auditor | 1 | 0 | 0 | 65 s | 0 s |
| validator | 1 | SelfHosting 1 | Analyzer 1, Formatter 1, Core 1, Cli 1, Architecture 1, Tooling 1, Playground 1 | 64 s | 1270 s |

## Decisions taken

18. The maintainer may want to see three: the fixes that stay withheld next to such a comment (RH3102, RH3103, RH5101, RH5102, RH5107 to RH5109, RH7004, and the ordering moves) are withheld only where documentation is parsed; Fix All of RH3201 needs a second run where the older of two detached comments is itself empty; and the comment in front of a local function keeps its text, although the example in the change doc of #2490 shows it laid out.

## Suggestions

- **Parallel runs on neighbouring surfaces cost more in merges than they save.** Four pull requests on documentation comments merged while this run was working. `coordinator.md` could keep issues that share a spec file in one batch, one after the other.
- **A merge conflict across specs, tests, and code has no procedure.** `lead.md`, section 6, says only that the owner resolves. This run left the merge open in the working tree and let the three owners resolve in turn, documents first, with the last one concluding the commit. The tests cannot be run by the second role that way, except in a copy. The playbook could state that order.
- **A change doc's example can decide a case by accident.** Entry 9 of #2490 showed a local function's comment laid out, and no question of that run named the case. The skeptic could check whether an example's positions are ones an open issue disputes.
- The cleaner and the spec checker ran side by side without a clash, as the auditor and the spec checker did in another run.
