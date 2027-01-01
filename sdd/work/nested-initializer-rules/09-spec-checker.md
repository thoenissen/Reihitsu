Role: spec checker
Commit: 8276132
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in the prompt. The two issues share one change doc and one diff, so the checks of the whole tree are under `Whole run`.

## thoenissen/Reihitsu#1271

### Findings

_None._

### Checked

1. ok — `sdd/changes/2027-01/nested-initializer-layout.md` is required and present, `Accepted`, has `Visible output changes`, and has no task list or plan. Entries 1 to 10 follow answers 1A to 9A, decisions 5, 6, 13, 14, and (entries 8 and 9) unchanged requirements with the same answers; the rule-page text (entry 10) states answers 1A and 2A.
2. ok — RH5301-001 to -005, RH5303-001 and -002, RH5304-001 and -002, SHARED-INIT-001 and -002 state what the analyzers, the fix, and the Fix All do (the Fix All is SHARED-FIX-002, unchanged). FMT-BREAK-021 changes its reason only. The other specs that name these rules or SHARED-INIT-001 (RH5122, RH7304, `shared/code-fixes.md`) are not contradicted.
3. ok — RH5301-005 is the next free number, at its sorted position; no ledger line removed. `origin/main` is still 909710e6.
4. ok — no owner added, renamed, or removed; `SpecConsistencyTests` is part of the architecture run below.
5. ok — `documentation/rules/RH5301.md` matches the spec, names no formatter, keeps the footer; its new `cs` block gets no RH5301 or RH5111 diagnostic (LF and CRLF). Its `Correction` block is unchanged. The RH5303 and RH5304 pages stay true.
6. ok — no output question open; 03 and 04 raise none outside the answered batches, and no handover names a follow-up candidate.
7. ok — see `Whole run`.
8. ok — the `[Requirement]` tags of the added test methods match the `Tests` table of 05 (07 changes none). RH5301-001 to -005, RH5303-002 and -004, RH5304-001 and -002, SHARED-INIT-001 and -002, and SHARED-FIX-002 are each tagged on an added test.
9. ok — see `Whole run`.

## thoenissen/Reihitsu#2052

### Findings

_None._

### Checked

1 to 9 as for #1271: the three shapes of the issue (empty, member, and index initializer) are in the same change doc, requirements (RH5301-001 to -005), and tests. The dropped preferred layout and new rule are under `Alternatives considered`.

## Whole run

- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375, Duration: 1 m 8 s - Reihitsu.ArchitectureTests.dll (net11.0)`
- `sdd/work/` holds only `nested-initializer-rules`.
- Spec and change-doc examples against the built analyzers: all 100 `csharp` blocks of RH5301, RH5303, RH5304, `shared/initializer-layout.md`, and the change doc, markup removed, through `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, and RH5304, LF and CRLF. Marked and reported spans are equal except in three blocks, each as its text says: the SHARED-INIT-003 block for C# 10 (run with the default language version), and the two `Before` blocks of change-doc entry 8.
- Change-doc fix results: `scripts/apply-fix.sh` for the three IDs over the change-doc blocks. Every fixed result that has an `after` block in the change doc equals it; the block of entry 6 that says the fix is withheld gets `no-fix-offered`. RH5111 reports both assignments of the entry 2 block.
