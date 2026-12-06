Role: spec checker
Commit: f1011dd
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#2115

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| — | — | — | None. | — |

### Checked
1. ok: change doc exists, no task list, has `Visible output changes`, `Accepted`; the maintainer's answers (Q1 A, batch 2 A) are in its `Decisions`.
2. ok: FMT-SPACE-031 states the behavior with `Why:` and examples; FMT-SPACE-002's rule order, the FMT-SPACE-021 `var` pattern bullet, FMT-BREAK-041 text in line-breaks.md, and `Uses` are updated.
3. ok: FMT-SPACE-031 is next free and sorted in `requirement-ids.txt`.
4. ok: `VerbatimIdentifierKeywordSpacingRule` is in the spec header and `sdd/specs/README.md`, identical lists; architecture tests pass.
5. ok: no rule page affected.
6. ok: both batches answered in `00-lead.md`; the `case` literal question is under `Follow-up candidates`.
7. ok: `scripts/test.sh --project architecture` gave `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. FMT-SPACE-031 has tagged tests (`VerbatimIdentifierKeywordSpacingTests`, `ConstraintClauseWhereJoinTests`, RH5110 test).
8. ok: new tests carry the tags the `05-test-implementer.md` table names.
9. ok: only this run's `sdd/work/` directory exists (the lead deletes it before publishing).

## thoenissen/Reihitsu#2119

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| — | — | — | None. | — |

### Checked
1. ok: same change doc; Q2 A recorded. The RH3205/RH3206 bullet was corrected to SHARED-BODY-003 (08-spec-author).
2. ok: FMT-SPACE-032 has `Why:` and examples; FMT-SPACE-002 order, the FMT-SPACE-031/032 cross-reference at line 1303, and `Uses` (FMT-BREAK-057) are updated.
3. ok: FMT-SPACE-032 is next free and sorted.
4. ok: `CheckedOperatorSpacingRule` is in the spec header and `sdd/specs/README.md`.
5. ok: no rule page affected.
6. ok: Q2 answered; no open question.
7. ok: architecture result as above. FMT-SPACE-032 is covered by `CheckedOperatorSpacingTests` and `DeclarationHeadKeywordJoinTests`.
8. ok: the corrected RH3205/RH3206 tests no longer carry FMT-SPACE-032, matching 07's table; `CheckedOperatorSpacingTests` carries the tags.
9. ok: as above.
