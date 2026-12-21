Role: spec checker
Commit: 8b7ad3b
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Scope: repair round 1, `git diff 4412859 8b7ad3b -- sdd/specs sdd/changes`, against finding 1 of `10-spec-checker.md`.

## thoenissen/Reihitsu#2105

No finding.

## thoenissen/Reihitsu#2106

No finding. Finding 1 of `10-spec-checker.md` is resolved.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. Change doc: ok (the two edited places narrow a statement about unchanged behavior; no behavior or output is added)
2. Specs match the behavior: ok. In a detached worktree at 8b7ad3b, with `scripts/format.sh`: not refused are `typeof(int? /* c */)`, `sizeof(int? /* c */)`, `(int* /* c */)o`, and `</* c */ int>` in `new List<>`, `Array.Empty<>()`, a cast, an `is` type, a base list, and a constraint clause; refused with the reason the text names are `int? /* c */ P`, `new int? /* c */ [3]`, `List</* c */ int> P`, and `typeof(Dictionary</* c */ ,>)`. The two rows the new text cites exist in the table of FMT-UNSUP-017
3. IDs: ok (none added or changed)
4. Code owners: ok (no header touched)
5. User documentation: ok (none affected)
6. Open questions: ok (the repair raises none)
7. Coverage and consistency: ok (no new requirement). `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331"
8. Requirement tags: ok (no test changed)
9. Left behind: ok (only this run's `sdd/work/`)
