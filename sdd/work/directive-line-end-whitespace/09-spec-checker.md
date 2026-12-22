Role: spec checker
Commit: 5b6550a6bd74efe41733ebc890df9271efae9a6d
Verdict: consistent

Repair round 1, repair only (`git diff 7b6d54cb HEAD` outside `sdd/work/`), for thoenissen/Reihitsu#960 and #1579 together. No intended fix or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._ Finding 1 of 07 is resolved: the `cleanup.md` non-goal agrees with FMT-CLEAN-011, FMT-TAB-002, and FMT-PIPE-019, and the `TabReplacement` row of `formatter-architecture.md` agrees with FMT-PIPE-019.

Note, not a finding: FMT-TAB-003 ("only the whitespace of the code ... and the whitespace between directive tokens ... are changed") is read as being about replacement, which is all that spec covers; removal at the end of a directive line is excepted in FMT-CLEAN-004 and FMT-PIPE-002.

## Checked
1. Change doc: no intended behavior changed by the repair: ok.
2. Specs against the diff: ok.
3. IDs: none added or changed: ok.
4. Code owners and index: unchanged; `SpecConsistencyTests` ran in the architecture project: ok.
5. User documentation: untouched: ok.
6. Output questions: none new: ok.
7. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 367, Skipped: 0, Total: 367`: ok.
8. No test changed: ok.
9. No `sdd/work/` besides this run's (checked in 07; the repair adds none): ok.
