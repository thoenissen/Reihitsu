Role: spec checker
Commit: e8cb0ff9
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

Repair round 1 (13c34be6..HEAD): two spec sentences (SHARED-FIX-010 second bullet plus FMT-PIPE-029 in its Uses line, FMT-UNSUP-007 closing paragraph) and form-only source changes.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. ok. No intended behavior changes in the repair; the change doc stands.
2. ok. SHARED-FIX-010 and FMT-UNSUP-007 now say a context fix asks about the context, and asks target and context together only where the field split splits the target. That matches RH7101 (pair form) and RH5111, RH3208, fluent chains (single form with the context). The `FindUnsupportedSyntax(SyntaxNode)` doc comment agrees. Format intact.
3. ok. No ID added, removed, or renumbered in the repair.
4. ok. Owners unchanged; FMT-PIPE-029 added to SHARED-FIX Uses exists.
5. ok. No rule page touched.
6. ok. No open output questions.
7. ok. `scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 302, Skipped: 0, Total: 302.
8. ok. No tests changed in the repair.
9. ok. Only this run's sdd/work directory exists.
