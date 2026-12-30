Role: spec checker
Commit: da37eb3
Verdict: consistent

No prompt text pointed at an intended fix, a suspected cause, or a hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. ok — a change doc is required (FMT-SWITCH-010 changed) and present, `Accepted`, with `Visible output changes`, no task list. Its `Decisions` records the maintainer's principle of `brace-embedded-statements.md` ("What cannot be formatted safely is not formatted"), which covers the listed changes.
2. ok — the four conditions of FMT-SWITCH-010 match `CanDirectiveBreakBraces`; the move of the two checks into `BlockWrapTriviaUtilities` keeps the FMT-STRUCT-003 conditions; the FMT-SWITCH-011 and -014 sentences describe existing behavior. All seven input/before/after triples of the change doc were run with `scripts/format.sh`: before equals the output of an `origin/main` build (1facd33, built in a temporary worktree with analyzers off), after equals the output of this head.
3. ok — no ID added or retired; the ledger is unchanged.
4. ok — owners unchanged and `sdd/specs/README.md` matches; FMT-STRUCT-003 is in `Uses`; the names in the `sdd/formatter-architecture.md` row exist. `SpecConsistencyTests` is part of the run under 7.
5. ok — no rule page is affected; no rule reports section braces.
6. ok — both output questions of 01-spec-author are resolved as lead decisions 1 and 3 and recorded in the change doc's `Decisions`; neither the spec author nor the skeptic has a follow-up candidate.
7. ok — `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No new requirement; the changed FMT-SWITCH-010 has covering tests. Spec examples added under it appear verbatim in `SwitchSectionConditionalDirectiveTests`.
8. ok — the 33 tests of the `Tests` table and their `[Requirement]` attributes match exactly; FMT-SWITCH-010, the one requirement named under `Examples for the tests`, is tagged.
9. ok — `sdd/work/` holds this run's folder only.

Lane: `scripts/lane-check.sh behavior-change` confirms the claim.
