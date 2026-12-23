Role: auditor
Commit: df80f08b427bc8032b6ddd5d648284fe22e54268
Verdict: findings

## Scope
Full audit of `git diff origin/main...HEAD`. Head `df80f08`, clean checkout; `origin/main` is `2ad336e` by `git ls-remote` and is the merge base. `scripts/lane-check.sh behavior-change`: "LANE CHECK: confirmed". The prompt carried no intended fix and no hoped-for verdict.

The times below are single runs of throwaway programs outside the repository, against the Release build of the branch; they show the growth, not exact values. In the table of finding 1, the column `main` is a rewrite of the predicate and the pairing of `main` in that program, not the build of `main`. The times of whole analyzers (below that table, in finding 2, and under *Hints*) come from the Release builds of the branch and of `origin/main`; the worktree of `main` they used is removed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Core/RegionDirectiveUtilities.cs`: `StandsBetweenDeclarations` (`ancestor.GetFirstToken() == token` per ancestor), `GetTypeRegions` (`GetTopLevelStatementRange(syntaxRoot)` and `GetRegionPairs(syntaxRoot, …)` per type) | FC-046 | – | PR-introduced | Three inputs that compile-time analysis took in linear time on `main` now take quadratic time. Members and times are under *Finding 1*. | Decide "the token is the ancestor's first token" without walking down from each ancestor, such as by comparing the start of the full spans. Read what concerns the whole file once per file, not once per type. Add the three inputs to the cost tests. |
| 2 | medium | `tests/Reihitsu.Analyzer.Test/Formatting/RegionDirectivePlacementCostTests.cs`; `00-lead.md`, decision 15 | FC-046, FC-017 | – | PR-introduced | No test guards that RH7310 pairs a file once. Decision 15 accepted that because no cost test could measure the rule. The run has since made RH7310 a syntax-tree action, which `AnalysisCostVerifier` measures, so the reason no longer holds. A return to one pairing per `#region` passes every test. | A cost test for RH7310 on many members with one empty region each. On `main` that input grows by a factor of 28 from 500 to 4000 members, above the verifier's bound of 20 at a growth factor of 8; on the branch it grows linearly. |
| 3 | low | `tests/Reihitsu.Analyzer.Test/Formatting/RH7310EmptyRegionsShouldBeRemovedAnalyzerTests.cs:605`, summary and name of `RegionsWithContentOrInsideExecutableCodeAreNotReported` | FC-031 | – | PR-introduced | The diff adds an empty region in a parameter list and one in a type's header to this test, but the summary still says "a region inside executable code". A header holds no executable code, and RH7310-002 now says "inside an element". | Say "inside an element" in the summary and the name. |
| 4 | low | `src/Reihitsu.Core/RegionDirectiveUtilities.cs`, `IsWithinElementBody` | – (naming) | – | PR-introduced | The method now also returns true for a header, a parameter list, and a top-level statement, none of which is an element's body. Its name no longer says what it decides. Its only production caller is `GetDirectivesInsideElements` in the same class. | Rename it to what it decides, with its Core test. |

### Finding 1 — members
Axes: what grows (expression depth, list length, region nesting) and which helper reads it.

| Input | Helper | `main` | Branch | Verdict |
|---|---|---|---|---|
| A `#region` directly in front of a left-nested expression, `int a =`, `#region A`, `1+1+…`, `#endregion`, `;` | `GetDirectivesInsideElements` | 1 ms at 4000 operands, 3 ms at 16000 | 303 ms, 2801 ms | fails |
| The same with a call chain `x.M().M()…` in a method body, a place `main` reports too | `GetDirectivesInsideElements` | 1 ms at 4000 calls, 6 ms at 16000 | 778 ms, 11522 ms | fails |
| Both inputs | `GetTypeRegions` | not run separately; the old loop reads the ancestors once | 176 ms and 2919 ms; 752 ms and 11663 ms | fails |
| Many types, each with a region that starts between its members and ends behind it: `class C {`, `#region A`, `int a; }`, `#endregion` | `GetTypeRegions` over all types | 1 ms at 500 types, 7 ms at 4000 | 384 ms, 19446 ms | fails: the whole file is paired once per type |
| Many types at the top level of a file, each with one complete region | `GetTypeRegions` over all types | 10 ms at 4000 types, 43 ms at 16000 | 342 ms, 2052 ms | fails: the file's members are walked once per type |
| The same types inside one namespace | `GetTypeRegions` over all types | 29 ms at 16000 | 90 ms | holds |
| Many members with regions, many top-level statements, deeply nested regions behind one member, many skipped regions of RH7304 | RH7303 and RH7304 analyzers | – | pinned by `RegionDirectivePlacementCostTests` | holds |

Through the analyzers, the first input at 16000 operands takes RH7303 4630 ms, RH7304 3861 ms, and RH7310 3859 ms on the branch; on `main`, RH7303 takes 8 ms and RH7304 10 ms. `GetTypeRegions` is called by every rule that reads a type's regions, so each of them pays the cost again. The parser reads each input of the first two rows without a diagnostic. The caller is any build or editor that runs the analyzers.

The formatter's precheck reads the same helper. Its private copy on `main` had the same loop, so the formatter is no slower than before; repairing the helper improves it as well.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A directive stands between declarations (`StandsBetweenDeclarations`) | The token behind the directive and those ancestors it begins | `PrecheckPhase`, which reads the same helper | Same kinds as the deleted private copy. The enum comma and top-level statements are decided at the callers, as SHARED-TYPEREGION-005 and FMT-UNSUP-023 state | ok, apart from finding 1 |
| `#endregion` directly behind the element (`StandsDirectlyBehindElement`) | The token in front of the `#endregion`'s token, over one enum comma, against the innermost element's end | SHARED-TYPEREGION-007 | Run: enum member on both sides of the comma, block and expression body, file-scoped namespace up to the end of the file | ok |
| Pair among top-level statements (`IsAmongTopLevelStatements`) | First token of the first statement to last token of the last one | The same check in `GetTypeRegions` | One helper; both boundaries are strict and tested on both sides | ok |
| Pair left out as a whole (`GetTypeRegions`) | Both directives of each pair of the type; the whole file for a `#region` the type does not close | SHARED-TYPEREGION-006 | An unclosed `#region` still nests what follows it; one closed behind the type does not | ok, apart from finding 1 |
| RH7304 skips a pair | First inside position at or behind the `#region` | `GetDirectivesInsideElements` | The sorted search gives the answer of the old scan | ok |
| RH7303 fix withheld for a comment | Directive lines directly around the `#endregion`, the line above and the line below | RH7310 fix, `WouldRemovalLeaveCommentAboveCode` | One shared check. Fix All and the offer read the same list of removable regions | ok |
| RH7309 fix withheld | Text between two consecutive blocks | `ContainsUnbalancedRegionDirectives`; inside a block, pairs nest, so none is unbalanced there | Run: a pair wholly between blocks keeps the fix, a lone `#region` withholds it | ok |
| Line break at the end of the file | Last kept line, only when the lines behind it are removed | FMT-CLEAN-005 to -007 | Agrees for code, a comment, and a directive; a directive behind the region keeps its end | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Place of a region directive | `RegionDirectiveUtilities` only; readers: RH7303, RH7304, RH7310, the RH7303 fix, `GetTypeRegions`, `PrecheckPhase`. The private copy is deleted | one owner |
| Regions of a type | `RegionDirectiveUtilities.GetTypeRegions`; every rule and fix found by `rg "GetTopLevelRegions\|GetTypeRegions" src` reads it | one owner |
| Lines removed with a region, and the comment check | `RegionDirectiveBlankLineUtilities`; readers: the RH7303 and RH7310 fixes | one owner |
| Unbalanced region directives in a span | `SyntaxTriviaUtilities.ContainsUnbalancedRegionDirectives`; readers: `OrderingMoveSafety`, the RH7309 fix | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH7303 *Placement* and *TopLevel* rows | Reported places, exact text after the fix | A missing or extra diagnostic, or any changed character | `Verify` and an exact comparison after one fix, LF and CRLF | strong |
| RH7303 "without a fix" rows | Which directive is reported, and that no fix is offered | An offered fix | `VerifyNoCodeFixIsOffered` | strong |
| RH7303-006 and RH7310-005 rows | Withheld on one side, offered on the other | A fix offered for a comment that would move | Both sides tested, comment forms included | strong |
| Fix All rows of RH7303 and RH7310 | One application equals the single fixes | A second iteration or a differing text | `Verify` with one Fix All iteration | strong |
| RH7309 region-directive tests | No block moves across a lone directive | An offered fix | 10 rows, LF and CRLF; 3 opposite cases | strong |
| Type-rule tests (RH7110, RH7305, RH7305A, RH7308, RH7311, RH7401) | A crossing pair is left out as a pair | A changed diagnostic | `Verify` | strong |
| `RegionDirectivePlacementCostTests` | Linear time along list length and region nesting | A ratio above 20 at 8 times the size | `AnalysisCostVerifier` | The bound catches a quadratic path at these sizes: `08-implementer.md` reports a failure from a quadratic driver. Expression depth, many types, and RH7310 are missing (findings 1, 2) |

`09-test-implementer.md` could not show that the corrected cost test catches a quadratic analyzer. That failure of the uncorrected input, 742 ms against 17 ms, shows that the bound does.

Visible output is decided: every changed expected value follows from batches 1 to 3, an unchanged requirement (changes 21 to 23), or a fix withheld for a rare input class (changes 18, 19). The rule page states what batch 1, 1A and 3A decided. Every item of the issue is addressed; its "top-level statements" are covered as 3A decided. No special case in the fixes or the formatter meets check 11: the comment check is a neighbour-line look, and the RH7309 refusal reuses an existing predicate. Scope: no edit outside the run.

## Failure classes dismissed
- FC-001, FC-002, FC-003 — traced under *Guard scope*; both sides are tested.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the fixes remove whole directive lines and join no code line. Run: `//`, `/* */`, and `///` comments, a `#pragma` behind the region, verbatim strings next to it, no comment, directive, or literal lost.
- FC-007, FC-008, FC-009 — Fix All and the single fixes share one list and one removal; the 9 fixtures that got a fix (8 for RH7303, 1 for RH7309) converged under LF and CRLF.
- FC-010, FC-011, FC-012, FC-013, FC-014, FC-028, FC-029, FC-038 to FC-043 — the precheck keeps its decision and no phase changed, so no formatter output changes. The end of the file agrees with FMT-CLEAN-005 to -007.
- FC-015, FC-016 — one owner each (*Policy ownership*).
- FC-006, FC-018, FC-022 to FC-027, FC-030, FC-036, FC-045 — the fixes build, rename, and format nothing and read no type; element kinds and headers are covered by 40 data rows.
- FC-032 to FC-035, FC-037 — the last focused runs follow the last compiled change; expected values come from the specs; the shape was not claimed as text only.
- FC-044 — the pairing and the compiled tokens are read from the tree, not modelled.
- Matrix *A directive in the span an ordering fix moves* — run for RH7102, RH7103, and RH7109 with regions that start in a member or a header: the fix is refused in every reported case.
- The remaining matrices do not apply: the change removes no token, builds no node, reads no converted type, and measures no column.

FC-017, FC-031, and FC-046 are findings 1 to 3.

## Architecture findings
_None._

## Hints
- RH7310 stays quadratic for many empty regions in one gap and for deeply nested empty regions (4746 ms and 2384 ms at 2000 regions on the branch, 8761 ms and 5628 ms on `main`): each pair scans all trivia of the one token that holds them. It is pre-existing, the run makes it faster, and the shape is rare.

## Follow-up candidates
_None._
