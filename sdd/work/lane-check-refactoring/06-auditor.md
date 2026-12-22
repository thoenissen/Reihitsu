Role: auditor
Commit: b801ac4e098caa087527c7cf16916a5dc451105b
Verdict: findings

Issue: thoenissen/Reihitsu#2416. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Full audit. Head `b801ac4e098caa087527c7cf16916a5dc451105b`, base `cbf45cd74522003103ca1dd8b9a46cebffa2b6fe`: `git ls-remote` returns the base for `main`, and it is the merge base, so it is merged. The diff is what handovers 01 to 05 describe.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `LaneClassifier.Covers` (code, summary) with `squad/lead.md` section 3, `squad/lanes.md` last paragraph, `scripts/README.md` "The claim passes when …" | FC-001, FC-031 | – | PR-introduced: existing behavior the change newly exposes | The bug-fix lane now admits tooling next to production, but a `bug-fix` claim is rejected as soon as the same run's diff holds the tooling path without the production path. Detail below | Let `bug-fix` cover `tooling` in `Covers`, with its summary, the two prose statements, and the `CoversFollowsTheWideningOrders` row; or keep the behavior, correct the reason in the summary, and state in `lanes.md` what a bug-fix run does with this verdict |

**Finding 1, counterexample.** `lead.md`, section 3, now has the lead claim `bug-fix` for a refactoring "with or without tooling paths" and run the lane check after each writing role. The test implementer writes first. When its tests need a project reference, its diff is

```text
M	tests/Reihitsu.Cli.Test/Reihitsu.Cli.Test.csproj
A	tests/Reihitsu.Cli.Test/A.cs
```

and `lane-check.cs --lane bug-fix --text-only fail` prints `LANE CHECK: mismatch — claimed bug-fix, diff needs tooling`. The run is in the right lane, and the finished diff is confirmed once production joins. Before this change a bug-fix run that held a tooling path ended without a lane anyway, so the state led nowhere; now it is a step of a supported run.

No document resolves the verdict. `lead.md` says to widen as `lanes.md` describes; `lanes.md` has no step from bug fix to tooling, and the one lane wider than both, `behavior-change`, fails without a change doc. Relabelling to `tooling` needs a second relabelling when production arrives, and the tooling lane runs no skeptic.

The stated reason is also wrong. The summary of `Covers` defines covering as "a claimed lane runs every role the required lane runs" and concludes that bug fix and tooling do not cover each other. By the table in `lanes.md`, bug fix runs every role tooling runs, plus the skeptic; decision 1 of `00-lead.md` relies on exactly that. `00-lead.md` records coverage as unchanged but gives no reason for this pair.

Members, for a claim `bug-fix` on a diff without production (executed unless marked traced):

| Diff | Result | Member |
|---|---|---|
| tooling | needs `tooling`, exit 1 | fails |
| tooling + test | needs `tooling`, exit 1 | fails |
| tooling + text, or + change doc | needs `tooling` (traced) | text fails; with a change doc the claim is not a bug-fix run, holds |
| wording + tooling | no lane | holds: decided, decision 2 |
| test, text, or wording without tooling | covered (traced) | holds |

The final state can be such a diff too: a narrowing (`squad/repairs.md`) that returns the production part to `main` leaves the tooling part.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Lane of a diff with production, `TryGetRequiredLane` | Every category of the diff; unknown decides before, change doc picks the lane | `scripts/README.md` rules 1 and 2 | Yes, for production alone and next to each of tooling, wording, test, text, and change doc | ok |
| Lane of tooling without production, `TryGetToolingLane` | Reached only without production | `scripts/README.md` rule 3 | Yes | ok |
| Change-doc precondition of a `behavior-change` claim, `LaneCheckCommand.Decide` | Added or deleted change doc | `hasChangeDoc` in `TryGetRequiredLane` | Yes; both read `PathCategory.ChangeDoc`, and a modified doc is text for both | ok |
| Claim against required lane, `Covers` | The two lanes only | Paths the bug-fix lane admits | No: the lane admits tooling next to production, the claim does not cover tooling alone | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Lane for a set of categories | Code: `LaneClassifier.TryGetRequiredLane` alone; `lane-check.sh` and `lane-check.cs` only map exit codes. Prose: `scripts/README.md`, *The lane check*; summaries in `squad/lanes.md`, `squad/lead.md` section 3, `Lane.cs` | One owner; the summaries agree with it |
| Whether a change doc is required | `sdd/README.md`; `scripts/README.md` and `lanes.md` point to it | One owner; the three places the issue names now give the same answer |
| Which claim covers which lane | `LaneClassifier.Covers`; prose in `scripts/README.md` and `lanes.md` | Statements agree on the result; reason wrong, finding 1 |
| Who handles a no-lane verdict | `squad/lead.md` section 3; comments in `lane-check.sh`, `ExitCodes.NoLane`, `LaneCheckCommandTests` | Agree after decisions 3 and 4 |

The old answer remains only in `sdd/changes/` and `squad/notes/`, which are history.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TryGetRequiredLaneReturnsTheNarrowestAdmittingLane`, 5 new rows | Production + tooling without a change doc needs `bug-fix`, whatever else is there | `false`, or another lane | direct call, exact lane | ok; the change-doc side is pinned by existing rows |
| `TryGetRequiredLaneFindsNoLaneForAnUnknownPathNextToProductionAndTooling` | Unknown decides first | `true`, or another reason | direct call, reason text | ok |
| `ExecuteConfirmsTheBugFixLaneForProductionAndToolingWithoutChangeDoc` | Exit 0 and verdict; both paths classified as claimed | Another exit code, category, or verdict | `Run` | ok |
| `ExecuteRejectsAToolingClaimForProductionAndToolingWithoutChangeDoc` | Mismatch naming `bug-fix`, not no lane | Exit 0 or 3 | `Run` | ok |
| `ExecuteRejectsABehaviorChangeClaimForProductionAndToolingWithoutChangeDoc` | Change-doc precondition kept | Exit 0 or 3 | `Run` | ok |
| `ExecuteTreatsAModifiedChangeDocAsNoChangeDoc`, new row | Modified doc is text | `behavior-change` needed | `Run` | ok |
| `ExecuteReportsNoLaneWhenOnlyAModifiedChangeDocStandsNextToWordingAndTooling` | Decision 2 unchanged | Exit other than 3 | `Run` | ok |

Both removed tests asserted the old answer; their inputs are rows of the first test.

## Failure classes dismissed
- FC-002: the condition the change drops, "next to tooling", is gone in code and prose; no qualifier is left unimplemented.
- FC-003: both sides of the change-doc and the unknown-path conditions are tested, as above.
- FC-015: one code owner, as above.
- FC-016: the sibling, wording next to tooling, is deliberately unchanged (decision 2, on an accepted change doc).
- FC-017, FC-033, FC-034: assertions are exact; the tests use the issue's own shape, a production path next to a tooling path.
- FC-032: the cleaner's build and focused tests ran after the compiled change; the later commits change comments only.
- FC-035: expected values come from the table in `00-lead.md`, and the tests were red before the change.
- FC-037: `8d9caf4c` quotes a passing text-only proof. For `lane-check.sh`, which the tool cannot analyze, I read the diff: one `#` line.
- FC-046: a fixed number of scans over the categories, one fewer method than before; not on the analyzer path.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045, and the class matrices: no syntax tree, trivia, rewrite, code fix, formatter phase, or unsupported shape is touched.

Other checks: 10, no test of a visible surface changes; 11, no code within the scope of *Special cases do not grow the source*; 9, every edit is within the issue or decisions 3 and 4.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
