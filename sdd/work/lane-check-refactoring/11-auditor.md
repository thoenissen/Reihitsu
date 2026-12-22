Role: auditor
Commit: 5138d4609604d6b7df5ec3b180f3aac361148e83
Verdict: findings

Issue: thoenissen/Reihitsu#2416, after repair round 2. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope
Repair delta against `b801ac4e098caa087527c7cf16916a5dc451105b`. Head `5138d4609604d6b7df5ec3b180f3aac361148e83`, base `cbf45cd74522003103ca1dd8b9a46cebffa2b6fe`: `git ls-remote` returns the base for `main`, and it is the merge base. Outside `sdd/work/`, the delta is the five files handovers 07 and 08 name. The scope did not grow, and no spec changed.

Previous finding #1: **closed**. Its failing members (tooling alone, with a test, with text) now give `confirmed — claimed bug-fix, diff needs only tooling`; tooling with a change doc passes too, by decision 5. The summary of `Covers` no longer defines covering by the roles a lane runs, and `scripts/README.md` and `squad/lanes.md` state the new order.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `LaneClassifierTests.CoversFollowsTheWideningOrders`, for the new clause in `LaneClassifier.Covers` | FC-003, FC-017 | – | PR-introduced: the test of the changed condition | No test fails when the new clause also lets a `tests` or a `docs` claim cover a tooling diff. The code itself is correct. Detail below | Add the rows `Lane.Tests, Lane.Tooling, false` and `Lane.Docs, Lane.Tooling, false` |

**Finding 2, evidence.** The repair adds `required == Lane.Tooling && claimed == Lane.BugFix`. In a temporary worktree, since removed, I replaced its second half, one mutation at a time, and ran `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~LaneC"`:

- `claimed is (Lane.Tests or Lane.BugFix)`, the form the wording clause two lines above uses: 212 passed, 0 failed.
- `claimed is (Lane.Docs or Lane.BugFix)`: 212 passed, 0 failed.

With the first mutation, a `tests` run that changes a script is confirmed and runs neither the implementer nor the auditor. `00-lead.md`, *Required result*, asks that every pair other than bug fix over tooling is unchanged.

Members, by claimed lane, for a diff that needs `tooling`:

| Claim | Code (executed) | Pinned by a test |
|---|---|---|
| `docs` | mismatch, correct | no |
| `tests` | mismatch, correct | no |
| `wording` | mismatch, correct | yes, row `Wording, Tooling` |
| `bug-fix` | covered, correct | yes, row and command test |
| `behavior-change` | covered with a change doc, correct | yes, row `BehaviorChange, Tooling` |
| `tooling` | confirmed, correct | yes, command tests |

Both rows were missing before the run too; the gap matters now because the repair changes the condition that decides them.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Claim against required lane, `Covers` | The two lanes | Paths the bug-fix lane admits, `TryGetRequiredLane` | Yes: a bug-fix claim now covers tooling with and without production. With a change doc and production it is still rejected (needs `behavior-change`), and wording + tooling without a change doc is still no lane; all executed | ok |
| Change-doc precondition, `LaneCheckCommand.Decide` | Added or deleted change doc | `Covers` | Unchanged: a `behavior-change` claim on tooling without a change doc is still a mismatch (executed) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which claim covers which lane | Code: `LaneClassifier.Covers` alone. Prose: `scripts/README.md`, *The lane check*, and `squad/lanes.md`, last paragraph; `squad/lead.md` and `squad/several-issues.md` point to `lanes.md` or state no order | One code owner; both prose statements agree with it |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CoversFollowsTheWideningOrders`, changed row | Bug fix covers tooling | `false` | direct call | ok for the row; the other side of the condition is finding 2 |
| `ExecuteConfirmsABugFixClaimForToolingWithoutProduction`, 4 rows | Exit 0 and the "needs only tooling" verdict | Another exit code or verdict | `Run` | ok; the second row is the shape of finding 1 |

## Failure classes dismissed
- FC-001, FC-002: the clause reads both lanes, and its span agrees with the lanes as above.
- FC-015: one code owner, as above.
- FC-016: every member of finding 1 is repaired; the reverse pair and wording next to tooling stay as decided.
- FC-031: the summaries of `Covers` and of both tests describe the new code.
- FC-032: the cleaner's build and focused tests ran after `8e259954`, the last compiled change.
- FC-033, FC-034: the new command test uses the reported shape, a test project file with a test.
- FC-035: expected values come from decision 5, and the rows were red before the change.
- FC-037: no comment-only proof is claimed for the repair.
- FC-046: a constant comparison, not on the analyzer path.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-045, and the class matrices: no syntax tree, trivia, rewrite, code fix, formatter phase, or unsupported shape is touched.

Other checks: 9, every edit is within decision 5; 10, no test of a visible surface changes; 11, no code within the scope of *Special cases do not grow the source*.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
