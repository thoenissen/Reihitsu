Role: spec checker
Commit: 5d8b33ce3699f788bcf371a8eb4fa62612a414df
Verdict: consistent

Repair round 1: the diff since 7ac4d4d, on top of the full check in 09-spec-checker.md. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
_None._

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. Change doc: ok. Still `Accepted`; the added sentence and case add no visible output change (`origin/main` writes the same, see below).
2. Specs match the diff: ok. The new FMT-BLANK-026 sentence agrees with FMT-BLANK-011 and with what head and `origin/main` write; its example holds. The `BlankLineEditor` change is cost only: same lines, same range check, same insertion index.
3. IDs: ok. No new, retired, or moved ID; the ledger is unchanged.
4. Code owners: ok. No type added, renamed, or removed; architecture tests pass.
5. User documentation: ok. The repair touches no rule page and no shape of one.
6. Open questions: ok. 11 to 14 raise none; the one follow-up candidate (`register`) is under `Follow-up candidates` in `00-lead.md`.
7. Requirements covered and specs consistent: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No new requirement.
8. Test tags: ok. Both tests of the table in 12 that are new carry the listed tags, the changed cost test keeps FMT-BLANK-026, the three renamed tests keep theirs, and the new spec example is tagged FMT-BLANK-026.
9. Leftovers: ok. Only `sdd/work/pragma-blank-line-placement/`.

## How the examples were checked
- All 65 C# blocks of the 31 examples in the FMT-BLANK-026 section, formatted with the head CLI from a directory outside the repository: every output is a block its own example shows.
- The new example and four variants (`//`, `///`, `/* */` above the group; a `disable` between the using directive and the comment), formatted with the head and the `origin/main` CLI: same output. The first three get the blank line above the comment, the last gets none, as the new sentence says.
