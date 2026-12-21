Role: spec checker
Commit: see git log
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict; nothing to ignore.

## thoenissen/Reihitsu#1659

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
1. ok: no behavior changes, no change doc needed, none in the diff.
2. ok: no requirement text changed for #1659; the test pins FMT-SWITCH-004/006 as they stand.
3. ok: no ID added; `requirement-ids.txt` untouched.
4. ok: no spec header touched.
5. ok: no rule page affected.
6. ok: no output question open (lead decision 2); register candidate sits under the lead's Follow-up candidates.
7. ok: `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 331, Total: 331. No new requirement.
8. ok: `ReturnOnlyAndThrowOnlySectionsWithMultiLinePropertyPatternBraceTheSwitch` carries `[Requirement("FMT-SWITCH-004")]` and `[Requirement("FMT-SWITCH-006")]`, matching the Tests table; the spec author named no other examples for the tests.
9. ok: `sdd/work/` holds only this run's directory. `scripts/lane-check.sh tests`: confirmed.

## thoenissen/Reihitsu#1538

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

### Checked
1. ok: `Why:` text only; no change doc.
2. ok: FMT-STRUCT-003 and (adjacent) FMT-SWITCH-010 changed in `Why:` text only; statements and examples unchanged; the stale "rebuilds ... from its comments only" no longer appears in either (grep over `sdd/specs`); FMT-PIPE-013 cited exists.
3. ok: no ID change.
4. ok: owners unchanged, SpecConsistencyTests part of the architecture run (331 passed).
5. ok: no rule page.
6. ok: none open.
7. ok: no new requirement; architecture passed as above.
8. ok: no test tied to this issue.
9. ok.
