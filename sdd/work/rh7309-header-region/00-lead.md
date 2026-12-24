# Run rh7309-header-region

- Issue: thoenissen/Reihitsu#2469 (`agent-filed`: its goals are proposals)
- Branch: `claude/nifty-carson-dw0gws`; PR: thoenissen/Reihitsu#2473 (draft)
- Base: `origin/main` 9d4b0ff

## Intake check

`scripts/apply-fix.sh RH7309` on the issue's input, on 9d4b0ff: `fixed` with LF and CRLF, 0 `invalid-result`. One diagnostic is reported, on `#region Fields`. The fix swaps the blocks `B` and `Fields`; the `#region IFoo` in the header and the `{` stay in place. The defect the issue reports no longer shows.

What decides it: SHARED-TYPEREGION-006 names RH7309 in its list of rules that must not count a pair that starts in the header and ends in the body. The accepted change doc `sdd/changes/2026-12/rh7303-regions-inside-elements.md` records this as a maintainer decision ("A region that starts in the header of a type and ends in its body still counts for the rules that read its name"). That is option B of the issue's open question, so the question is answered and not asked again.

Existing tests, all in `RH7309RegionsShouldFollowCategoryOrderRegionDirectiveTests` (22 passed on 9d4b0ff):

- `RegionBehindAnInterfaceRegionThatStartsInTheHeaderIsNotReported`: such a pair is not counted; nothing reported, no fix involved.
- `RegionsOnBothSidesOfTheEndOfARegionThatStartsInTheHeaderAreCompared`, and the header row of `NoCodeFixWhenTheBlocksWouldMoveAcrossARegionDirectiveWhosePartnerStandsElsewhere`: the pair ends between two blocks; no fix.
- `GetFixAllScenario`: the pair starts in the header and ends behind the type; the fix swaps the blocks.

None of them applies the fix to the issue's shape: a pair that starts in the header and ends in the body in front of the blocks that are swapped.

## Lane

`tests`: the requested behavior already holds and no test pins the fix's result for this shape.

Runs: skeptic, test implementer, cleaner, spec checker, validator.
Skipped: spec author (the run adds no spec; the requirement already states the behavior), implementer and auditor (not in the lane).

## Maintainer answers

None in this run.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | The issue's required output (option A: fix withheld, `Fields` and `B` reported) differs from `main` | Keep `main`'s output | The accepted change doc decided option B for RH7309 by name | A recorded maintainer answer decides it | – |
| 2 | Skeptic | Close the issue without a run (escalation 4)? | No; tests lane, `Closes #2469` | No test pins that the fix is offered for this shape or what it writes (skeptic's mutation: 0 of 175 tests fail when it is withheld); "Done when" is met by the tests | No output changes | – |
| 3 | Skeptic | Tests to add | The two the skeptic names: the region ends in front of the first block, and behind the last block | Every other position is pinned or impossible | RH7309-004 demands both outputs | – |

## Follow-up candidates

None.

## State

Last step: test implementer (tests written, 788e0f5). Next: cleaner, spec checker, validator.
