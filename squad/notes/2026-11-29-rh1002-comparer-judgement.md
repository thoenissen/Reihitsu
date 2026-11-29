# rh1002-comparer-judgement

| | |
|---|---|
| Date | 2026-11-29 |
| Run | issues #1290, #1295, #1296, #1297 |
| Pull request | #2018 |

## Questions to the maintainer

| # | Kind | Question in one line | Answer | As recommended |
|---|---|---|---|---|
| 1 | 8 | The issues' lanes differ (#1297 bug fix, the rest behavior change): one run or split? | A — one run, behavior-change lane | yes |
| 2 | output question | RH1002 also reports the seven sibling factory/join methods the issue does not name (complete list for .NET 11)? | A | yes |
| 3 | output question | RH1001 reports a collection expression converted to `HashSet<S>` on its `[`? | A | yes |
| 4 | output question | RH1002 counts a comparer only when passed to the key-comparer parameter (a value comparer of the key type does not exempt)? | A | yes |
| 5 | output question | `default(T)` is a null comparer for `class`, `class?`, and class-type constraints? | A | yes |
| 6 | output question | RH1001 looks through `Nullable<T>` and tuples at every nesting level? | A | yes |
| 7 | output question (shape) | Do anonymous types and records holding such a struct get looked through too? | A — no, only `Nullable<T>` and tuples; follow-up filed | yes |
| 8 | output question | `default(TU)` with `TU : TR`, `TR : class` — not reported, since the compiler does not know TU to be a reference type? | A | yes |

## Cost

Four stops: escalation 8 before the claim, the shape batch after the first spec-author draft (questions 2–6, with 5 and 6 raised from the spec author's internal choices as neighbours), the skeptic's shape question (7), and one question raised by the implementer (8) that overturned a lead decision on a constraint chain and was routed back through spec author, test implementer, and implementer. No repair rounds; the audit passed with one comment finding, fixed text-only and proven by `verify-text-only.sh`. The spec author ran four times: the shape question, a fresh agent for the full draft (the first had grown to 128k with a cold cache), the skeptic amendment, and answer 8. The expensive spawns were the full draft, the skeptic, the test implementer, and the auditor (each above 200k context growth), driven by four issues over two rules with many input classes (wrapping forms, `throw`, nested key types, collection-expression parents, 14 more methods, query clauses). A Release-only analyzer error (S3358) introduced by the implementer surfaced at the test implementer's Release run, not the implementer's Debug runs.

## Usage

Session `f9f19e5a-0516-53ff-8974-5cc4bfc090c2`. Responses counted once per message id. Models are named by tier (large, medium, small), as `.claude/agents/README.md` assigns them. Prices are not applied; compute a cost from the tokens and the tier.

| Agent | Spawn | Agent ID | Description | Tier | Effort | Prompts | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h | First context | Context growth |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| lead (main session) | 1 | - | - | large | medium | 17 | 75 | 188 | 39.100 | 6.493 | 9.887.929 | 424.370 | 0 | 424.370 | 53.355 | 134.679 |
| spec-author | 1 | a911352dfc05610bd | Spec author for RH1001/RH1002 run | large | medium | 1 | 31 | 62 | 32.050 | 16.949 | 2.816.033 | 136.108 | 136.108 | 0 | 14.460 | 127.964 |
| spec-author | 2 | ab4442a46211210da | Spec author full draft | large | medium | 1 | 57 | 114 | 98.251 | 47.011 | 8.078.189 | 224.837 | 224.837 | 0 | 14.704 | 217.092 |
| skeptic | 1 | ada52540f0140e4ac | Skeptic for RH1001/RH1002 run | large | high | 1 | 45 | 90 | 78.935 | 46.828 | 5.878.080 | 222.216 | 222.216 | 0 | 14.016 | 214.699 |
| spec-author | 3 | a3c3ca61f57f2648b | Spec author amendment after skeptic | large | medium | 1 | 13 | 26 | 10.408 | 2.685 | 495.140 | 53.406 | 53.406 | 0 | 14.655 | 38.753 |
| test-implementer | 1 | a329fed07fb7a3d1f | Test implementer for RH1001/RH1002 | large | medium | 1 | 65 | 130 | 78.284 | 19.377 | 9.452.482 | 231.236 | 231.236 | 0 | 14.529 | 216.709 |
| implementer | 1 | a46551014336336be | Implementer for RH1001/RH1002 | large | medium | 1 | 50 | 100 | 61.633 | 26.082 | 5.668.212 | 364.771 | 364.771 | 0 | 14.555 | 176.766 |
| spec-author | 4 | a60a922a5a966d544 | Spec author: route answer 4 | large | medium | 1 | 12 | 24 | 9.682 | 1.762 | 403.821 | 50.795 | 50.795 | 0 | 14.719 | 36.078 |
| test-implementer | 2 | a0c9239425cb3f2e8 | Test implementer: answer 4 | large | medium | 1 | 14 | 28 | 9.661 | 1.363 | 600.410 | 56.007 | 56.007 | 0 | 14.491 | 47.832 |
| implementer | 2 | a0dd6d68cfc644368 | Implementer: answer 4 | large | medium | 1 | 8 | 16 | 4.692 | 972 | 208.819 | 31.431 | 31.431 | 0 | 14.470 | 23.277 |
| cleaner | 1 | a4c6db77696391558 | Cleaner for RH1001/RH1002 run | medium | low | 1 | 6 | 12 | 2.201 | 0 | 101.243 | 23.460 | 23.460 | 0 | 13.848 | 9.614 |
| spec-checker | 1 | a9dc2bd0e494beb3b | Spec checker for RH1001/RH1002 run | medium | medium | 1 | 12 | 24 | 6.311 | 1.278 | 489.410 | 73.968 | 73.968 | 0 | 13.476 | 60.494 |
| auditor | 1 | a027bb6da8b4a253c | Auditor for RH1001/RH1002 run | large | high | 1 | 52 | 104 | 67.146 | 43.374 | 8.340.385 | 262.243 | 262.243 | 0 | 14.075 | 248.170 |
| cleaner | 2 | a5236d62c0cc30f2e | Cleaner: comment findings | medium | low | 1 | 5 | 10 | 2.246 | 0 | 87.574 | 27.393 | 27.393 | 0 | 14.025 | 13.370 |
| validator | 1 | a5e05a315dc938ae7 | Validator for RH1001/RH1002 run | small | low | 1 | 17 | 34 | 6.232 | 1.042 | 300.097 | 70.854 | 70.854 | 0 | 13.464 | 14.670 |
| issue-manager | 1 | ac9cf64cb4a867ede | Issue manager for follow-ups | medium | medium | 1 | 8 | 16 | 8.839 | 671 | 329.190 | 67.519 | 67.519 | 0 | 17.575 | 49.946 |

| Tier | Responses | Input | Output | of which thinking | Cache read | Cache write | Cache write 5m | Cache write 1h |
|---|---|---|---|---|---|---|---|---|
| large | 422 | 882 | 489.842 | 212.896 | 51.829.500 | 2.057.420 | 1.633.050 | 424.370 |
| medium | 31 | 62 | 19.597 | 1.949 | 1.007.417 | 192.340 | 192.340 | 0 |
| small | 17 | 34 | 6.232 | 1.042 | 300.097 | 70.854 | 70.854 | 0 |
| **Total** | 470 | 978 | 515.671 | 215.887 | 53.137.014 | 2.320.614 | 1.896.244 | 424.370 |

## Decisions taken

Nine. Worth the maintainer's eye: decision 5 (the transparency rule of SHARED-DIAG-005 given one owner in `EqualityComparerArgumentUtilities` instead of four copies, about 90 lines, no new type); decision 2 (a constraint chain through a `class` type parameter counts as a reference type), which the implementer showed to be wrong for C# and the maintainer overturned with question 8; decision 9 (dropping the `using static` generic-factory location as a rare input class).

## Suggestions

- A lead decision that reads a maintainer answer onto a case it did not name (decision 2) should be asked instead; the playbook already says "a case the answer does not name is a new question", and this run shows the cost of reading it as an internal choice: three extra spawns.
- The implementer builds in Debug only, so a Release-only analyzer error reached the next role. A Release build check at the end of the implementer's stage would catch it one role earlier.
