Role: spec checker
Commit: debcf5ce
Verdict: findings

The prompt carried no intended fix, cause, or hoped-for verdict.

## thoenissen/Reihitsu#2357

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/opening-bracket-spacing.md`, header `Affected requirements` | FMT-INDENT-031 is missing: the diff changes two example outputs of it (`delegate (int a)` to `delegate(int a)`), and the header lists FMT-BREAK-039 for a change of wording only. | spec author |

### Checked
1. Change doc: finding 1. Required and present, `Accepted`, has `Visible output changes`, no task list; answers recorded in `Decisions` (the comment case follows the attribute-list answer through unchanged FMT-SPACE-013).
2. Specs match the diff: ok. `int a [3];` without `fixed` also becomes tight in the rule; it is a syntax error, so no requirement is owed.
3. IDs: ok (FMT-SPACE-043, next free number, sorted in the ledger).
4. Code owners: ok (`OpeningBracketSpacingRule`, header and index).
5. User documentation: ok, no rule page is affected.
6. Open questions: ok; both candidates (positional pattern; RH6006 and RH6007) are under `Follow-up candidates` in `00-lead.md`, none in a spec.
7. Coverage and consistency: ok, see *Whole run*.
8. Test tags: ok.

## thoenissen/Reihitsu#2358

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 2 | 1, 2 | `sdd/changes/2026-12/spread-slice-spacing.md`, header `Affected requirements` | FMT-UNSUP-017 is missing: the diff changes an example output of it (`/* c1 */ ..xs` to `/* c1 */ .. xs`). | spec author |

### Checked
1. Change doc: finding 2. Required and present, `Accepted`, has `Visible output changes`, no task list; every listed change has its answer in `Decisions`.
2. Specs match the diff: ok.
3. IDs: ok (FMT-SPACE-044).
4. Code owners: ok (`SpreadAndSliceSpacingRule`, header and index).
5. User documentation: ok, no rule page is affected.
6. Open questions: ok; the candidate (no rule reports a tight spread or slice) is under `Follow-up candidates`, not in a spec.
7. Coverage and consistency: ok, see *Whole run*.
8. Test tags: ok.

## Whole run

- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   331, Skipped:     0, Total:   331`.
- `scripts/lane-check.sh behavior-change`: confirmed.
- Stale examples: every C# block of `sdd/specs/` and `documentation/` was formatted with the CLI of `origin/main` and of this branch; the only blocks stable before and changed now are new inputs of FMT-SPACE-043 and 044. Blocks with syntax errors or unsupported shapes are not covered by that comparison.
- Change-doc examples outside the code-fix sections give their stated outputs on this branch.
- Check 9: ok, `sdd/work/` holds this run's folder only.
