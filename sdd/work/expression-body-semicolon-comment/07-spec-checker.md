Role: spec checker
Commit: 5d5b5be
Verdict: consistent

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked
1. ok: clarifications and examples only, no production path, so no change doc is due and none is added.
2. ok: the changed statements of FMT-STRUCT-006, FMT-STRUCT-026, FMT-PIPE-013 and the SHARED-BODY-003 example agree with the tests and with FMT-DOC-001, FMT-DOC-003, and FMT-STRUCT-010; the examples equal the inputs and expected texts of the new tests. The accessor instance of the FMT-STRUCT-026 bullet was run through `scripts/format.sh`: the gap in front of the carried `// b` is kept.
3. ok: no ID added or retired; the ledger is unchanged.
4. ok: no spec header's owners change; architecture tests pass; `Uses` gains FMT-STRUCT-006 (pipeline), FMT-DOC-001 and FMT-DOC-003 (structural transforms), and the shared spec already lists FMT-STRUCT-006.
5. ok: no rule page under `documentation/rules/` is affected.
6. ok: the one output question has the maintainer's answer in `00-lead.md`; the later handovers raise none, and no follow-up candidate.
7. ok: no new requirement. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 367, Skipped: 0, Total: 367`.
8. ok: every test in the `Tests` table carries its listed tags; FMT-STRUCT-006, FMT-STRUCT-026, FMT-PIPE-013, and SHARED-BODY-003 are each tagged.
9. ok: the only folder under `sdd/work/` is this run's.

`scripts/lane-check.sh tests`: confirmed, the diff needs tests. The prompt named no intended fix or hoped-for verdict.
