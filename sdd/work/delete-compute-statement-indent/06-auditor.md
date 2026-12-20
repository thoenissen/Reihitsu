Role: auditor
Commit: c8c240675a8b12874bc1bbd2e1662ec71769c63c
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head c8c240675a8b12874bc1bbd2e1662ec71769c63c against base 4826d7111d5b0b5dadae3fdf9a47dfe631497335 (`origin/main`, from the prompt; `git rev-parse origin/main` gives the same SHA, and `git merge-base --is-ancestor` confirms the branch contains it). The checkout is at the head SHA and the working tree is clean. The diff matches the handovers: `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` (the method is deleted and two crefs are retargeted), `tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs` (two tests are renamed and retargeted), and `sdd/work/` handovers. `scripts/lane-check.sh bug-fix` prints `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`. I ran no build or test. I relied on the cleaner's Release build (0 warnings, `TreatWarningsAsErrors`) and on the focused Core run (15 passed), because no finding depended on re-running them.

Check 1 against thoenissen/Reihitsu#2288:
- Delete `ComputeStatementIndentLevel`: done. `rg --hidden --no-ignore "ComputeStatementIndentLevel"` outside `sdd/work/`, `.git`, `bin`, and `obj` finds nothing.
- Delete its two tests: adjusted by lead decision 3. The issue is `agent-filed` and the tests are internal. The tests are kept and now call `ComputeIndentLevel` with the same inputs and expected values. They are the only direct callers of `ComputeIndentLevel` in `tests` (`rg` confirms this). This meets the "no remaining test lost an assertion" goal more strictly than deleting them would. The PR should state this difference. The issue's purpose is still met.
- Search `src` and `tests`: done, see the first item.
- Build and Core, analyzer, and architecture tests pass: the build and the Core and architecture runs are reported green. The validator's default run covers the analyzer tests.
- Decision 4 (stale crefs): both are retargeted. I checked every claim the new doc text makes against the code:
  - `GetIndentingScopeRange`'s summary does state why initializers and anonymous objects are omitted.
  - `ComputeBaseIndentLevel` does recognize both kinds, through `IsIndentingAncestor` → `TryGetEnclosingBraces`, which includes the `InitializerExpressionSyntax` and `AnonymousObjectCreationExpressionSyntax` arms.
  - The `HasAnchorScopeAncestor` sentence holds for `ComputeIndentLevel`, which is the same model the deleted pass-through returned.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| _None._ | | | | | | | |

## Guard scope
_N/A — the diff adds or changes no predicate, guard, or exemption; it deletes a method whose body was `return ComputeIndentLevel(statement);`._

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Full-tree indent level of a node (layout model) | `SyntaxIndentationUtilities.ComputeIndentLevel` (`src/Reihitsu.Core/SyntaxIndentationUtilities.cs:63`); callers `ReihitsuFormatter.cs:141`, `:575`, `:883`. The second name `ComputeStatementIndentLevel` is removed | One owner; the diff removes a duplicate name, it adds none |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests.ComputeIndentLevelCountsInlineExplicitSwitchSectionBlock` | A `break` in a block that follows `case 1:` on the same line gets level 5 (namespace-less type 1, method block 2, switch 3, section 4, block 5) | `ComputeIndentLevel` returns anything other than 5 | `CoreSyntaxTestHelper.GetSingleNode`, exact `Assert.AreEqual` | Adequate; input and expected value are unchanged from `main`, so FC-035 cannot apply |
| `Reihitsu.Core.Test.SyntaxIndentationUtilitiesTests.ComputeIndentLevelCountsUnbracedEmbeddedAncestor` | An unbraced `if` embedded in a `while` adds one level: the `break` gets 4 | Any other value | Same | Adequate; unchanged input and expected value |

Both test summaries still describe what the tests verify (FC-031 holds for the tests).

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-005, FC-044: no guard or predicate is added or changed.
- FC-004, FC-019, FC-020, FC-021, and the matrices *Both sides of a removed token*, *Trivia in a gap*, *Documentation-comment ownership*, *A directive in the span an ordering fix moves*: no rewrite of user code changes.
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-027, FC-029, FC-045, and the matrices *Parents of the handled node*, *Tokens that touch*, *Picking the last element*, *Converted type and declared type*: no rule, code fix, or formatter rewrite changes.
- FC-007, FC-008, FC-009, FC-018, FC-030, FC-043: no code fix changes. The last code-fix callers were removed before this run, and `rg` finds none.
- FC-010, FC-011, FC-012, FC-013, FC-014, the matrices *What stands in front of an anchor token* and *Tab width across formatter phases*: no formatter phase or analyzer changes. The formatter's three `ComputeIndentLevel` calls are untouched.
- FC-015, FC-016: the deletion removes a second name for one decision. No private copy remains (see *Policy ownership*).
- FC-028: `FormatNode` (`:141`) and `FormatNodeInDocumentAsync` (`:575`, `:883`) both still use `ComputeIndentLevel`, and their parity is unchanged.
- FC-036: the deleted member and the renamed test methods are reached by no `nameof`, reflection, serialization, or generator. `rg` finds no reference outside the run's handovers, and Core is not a public API (`sdd/policy.md`, *Supported inputs*).
- FC-038 to FC-042: no unsupported shape is declared and no precheck changes. FC-042: the deleted method served no declared shape.
- FC-046: no new walk. `ComputeIndentLevel` is unchanged.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. Both inputs and expected values are byte-identical to `main`, and there is no reproduction because there is no misbehavior.
- FC-031: checked. Both retargeted summaries describe the current code (see *Scope*). The deleted summary's contrast with `ComputeBaseIndentLevel` now sits in `ComputeIndentLevel`'s summary.
- FC-032: no project result from before the change is reused. The cleaner built Release after the implementer's commit.
- FC-037: not claimed text-only. The diff deletes compiled code, so it got a full audit.

## Architecture findings
_None._

## Hints
_None._

## Follow-up candidates
_None._
