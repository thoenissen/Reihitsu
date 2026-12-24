Role: spec checker
Commit: 6404cc4
Verdict: #1097: consistent; #1098: consistent

The diff checked is `git diff origin/main...HEAD` (merge base 2ad336e). The prompt held no intended fix, suspected cause, or hoped-for verdict.

## thoenissen/Reihitsu#1097

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

### Checked

1. Change doc: ok. `sdd/changes/2026-12/comment-anchor-and-construct-delimiters.md` is `Accepted`, has `Visible output changes` (sections 1 to 3 and 7) and the answers under `Decisions`, and no plan.
2. Specs match the diff: ok. SHARED-COMMENT-007 and -009 and RH5049-001 against `IsBinaryOperator`, `IsTypeTestOrConversion`, `IsAnchoredLink`, `GetLinkOperator`, and the RH5049 analyzer; FMT-UNSUP-011 is a clarification.
3. IDs: ok. No ID is added, removed, or renumbered.
4. Code owners: ok (`SpecConsistencyTests` in the run under 7).
5. User documentation: ok. The sentence added to `documentation/rules/RH5049.md` matches RH5049-001 and answer 1A. No region rule's page names a changed position.
6. Open questions: ok. All are answered; the two follow-up candidates are in `00-lead.md`.
7. Coverage and consistency: ok, see *Whole run*.
8. Tags: ok. SHARED-COMMENT-007, SHARED-COMMENT-009, and RH5049-001 are tagged on added tests, and the renamed tests carry their tags. FMT-UNSUP-011, which the spec author lists as clarified only with its existing tests, gets no new tag; those tests already carry it, so this is no finding.
9. See *Whole run*.

## thoenissen/Reihitsu#1098

### Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

### Checked

1. Change doc: ok, the same doc (sections 4 to 6, `Decisions`).
2. Specs match the diff: ok. SHARED-COMMENT-006 against `ConstructDelimiterUtilities.StandsBetweenDelimiters` and `IsOwnedByNestedConstruct`; FMT-BREAK-015 and -046 against `ListElementInteriorJoinRewriter`; FMT-PIPE-024 against `LiesInListElement`; FMT-INDENT-013 against `IsOwningConstruct`, which dropped the switch section of the former list without effect, because the switch statement around it holds the same tokens. Every `csharp` and `cs` block under `sdd/specs/` and `documentation/rules/` was formatted with `scripts/format.sh` of `origin/main` and of HEAD: four blocks differ, all inputs of new examples of this run (FMT-BREAK-015 twice, FMT-BREAK-046, FMT-PIPE-024), and each HEAD result equals the block that follows it.
3. IDs: ok, none added.
4. Code owners: ok. `ConstructDelimiterUtilities` is in the header of `shared/comment-placement.md` and in the index; `indentation.md` and `line-breaks-lists-expressions.md` list SHARED-COMMENT-006 under `Uses`.
5. User documentation: ok. No rule page changes for this issue, and none states the old boundary; `sdd/formatter-architecture.md` names the new join.
6. Open questions: ok. All are answered.
7. Coverage and consistency: ok.
8. Tags: ok. SHARED-COMMENT-006, FMT-BREAK-015, -046, -063, FMT-PIPE-024, and FMT-INDENT-013 are tagged on added tests.
9. See *Whole run*.

## Whole run

- `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367` (Release, 0 build warnings).
- Check 9: ok. `sdd/work/` holds only this run's folder.
- The lane stays behavior-change.
