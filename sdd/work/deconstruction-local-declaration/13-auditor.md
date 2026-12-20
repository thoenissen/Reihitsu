Role: auditor
Commit: 06d4eafd727070e8ed9fb09c1620fb635dec00ca
Verdict: pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Scope

Full audit of thoenissen/Reihitsu#1095 (`agent-filed`), lane behavior change.

- Head: `06d4eaf` (checked out, clean tree).
- Base: `origin/main` = `82ad10a2c30e1a1603e41304ae30065b9e929774`. It matches the prompt and is an ancestor of the head (merged as `091144b`). The merge brought in no path of this diff.
- Diff against the base:
  - 4 production files: `BlankLineSpacingPolicy`, `BlankLineStatementSpacingRewriter`, and the RH5029 and RH5021 analyzers.
  - 7 test files.
  - Specs, the change doc, and two rule pages.
  - `sdd/work/`.

  This matches `05`–`08` and `11`.
- `scripts/lane-check.sh behavior-change --base 82ad10a --head 06d4eaf`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

Reads: `00-lead.md` through `12-spec-checker.md`, the change doc, and the spec and documentation diff. Counterparts I opened outside the diff:

- `StatementShouldBePrecededByABlankLineAnalyzerBase{TStatement}` and `StatementShouldBePrecededByABlankLineCodeFixProviderBase`;
- the RH5029 and RH5021 code-fix providers;
- `LineBreakBlockRewriter.EnsureStatementsStartOnSeparateLines`;
- `JoinedGapUtilities`, the RH5020, RH5030, and RH5011 analyzers, and `FormatterTestsBase.AssertBlankLinesAbove`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

Checks 1 to 12, as they came out:

1. **Against the specs.** Every requirement holds in the code:
   - SHARED-BLANK-009 is `IsLocalDeclaration`. It checks for a simple assignment, the left side, an element directly or nested, an expression statement, and a label, and each qualifier is an explicit condition.
   - RH5029-001/002, RH5021-001/002, FMT-BLANK-002, and FMT-BREAK-006 read that one predicate.
   - The issue's input, its "also observed" shapes (`var b = a; var (c, d) = t;`, and `M(…)` behind a deconstruction), and the maintainer answers (batch 1 Q1 B and Q2 B, batch 2 Q1 A, Q2 A, and Q3 A) are all implemented and tested.
2. **Failure classes.** I walked the whole catalog; see *Failure classes dismissed*.
3. **Classes, not instances.** I confirmed no defect, so no class needed enumerating.
4. **Guard scope.** See the table below.
5. **Policy ownership.** See the table below.
6. **Assertion adequacy.** See the table below.
7. **Code quality.**
   - The walk uses an explicit stack, so its cost is linear and it has no call depth.
   - RH5029 tests `IsLocalDeclaration` first, so its new `ExpressionStatement` registration costs only a kind switch per non-assignment statement.
   - The changed `yield` clause `previousStatement is not YieldStatementSyntax` is equivalent to the old kind test, because `YieldStatementSyntax` covers both `yield` kinds.
   - The public signature change of `RequiresBlankLineForStatementKind` has no caller outside the diff (`rg` over the whole repository).
8. **Comments.** The summaries of `BlankLineSpacingPolicy` (the class, `IsLocalDeclaration`, `RequiresBlankLineForStatementKind`, and `HoldsDeclarationExpression`) and the remarks and parameters of `BlankLineStatementSpacingRewriter.ApplyStatementSpacing` describe the new code. The added lines hold no `TODO`, no commented-out code, and no tracker number.
9. **Scope.** Every changed path is in the run's scope, and the lane check confirms it.
10. **Visible output is decided.** Every expected value that is new or changed is decided:
    - Diagnostics and formatter output on the deconstruction forms: batch 1 Q1 B and Q2 B, decision row 2 (an answered pattern, recorded in the change doc), and the examples of SHARED-BLANK-009, FMT-BLANK-002, RH5029-001, and RH5021-001/002.
    - The empty-statement and comment-tail cases: batch 2 Q1 A and the FMT-BREAK-006 example.
    - The labeled deconstruction: batch 2 Q2 A.
    - Fix outputs: unchanged SHARED-STMT-004, as for a local declaration statement in the same place, which the change doc states.
    - `out var` and pattern-variable statements: output unchanged from `main` (decision row 1).
    - `DeclarationTypeNameJoinTests.DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation` (`N(out int x);` followed by a blank line, then `(int c, int d) = t;`): FMT-BLANK-002 with SHARED-BLANK-009 gives exactly this one output.
    - The FMT-BREAK-056 and FMT-SPACE-024 examples: updated in the spec, and the change doc lists them.
    - The rule pages: batch 2 Q3 A, and the sentence is the one the change doc quotes.
11. **Cost of special cases.** `HoldsDeclarationExpression` serves common code: the skeptic counted about 567 deconstruction declarations in `src/` and `tests/`. Its nested walk is a cheap syntactic check over nodes the tree provides. A plain descendant search would count `(_arr[M(out var x)], f) = t;`, which SHARED-BLANK-009 excludes, so the walk is not oversized. No shape is declared unsupported (FC-042 does not reach).
12. **Structure.** The skeptic's FC-015 architecture finding (decision row 5) is resolved: one predicate, four readers. Nothing new turned up.

**Evidence from my own runs.** Fixtures were in `/tmp/aud`, outside the repository.

- **Fixture.** `fmt/Shapes.cs` compiles (`scripts/compile-fixture.sh`). It places deconstruction declarations in:
  - a property getter, an iterator with `yield`, a lambda block, a local function, an `unchecked` block, and a `lock` block;
  - a multi-line form, after an `if` block, and behind a `//` comment on its own line and an end-of-line `//`;
  - between a `#pragma` pair, in two switch sections, behind a label, and next to empty statements.
- **Formatter.** `scripts/format.sh` changed the file. A second pass printed `Formatted 0 of 1 file(s)`, so the output is idempotent. Every blank line in the output matches SHARED-BLANK-009 and FMT-BLANK-002. The pragma-adjacent statements get none, by SHARED-STMT-003 and FMT-BLANK-006, as local declaration statements do.
- **Parity.** `scripts/apply-fix.sh --diagnostics-only` for RH5029 and RH5021 on the formatted output gave `0 diagnostic(s), 2 no-diagnostic` for each rule, under LF and CRLF (FC-013).
- **Code fixes on the original.**
  - `scripts/apply-fix.sh RH5021`: `2 fixed`, 7 iterations.
  - `scripts/apply-fix.sh RH5029 --max-iterations 40`: `2 fixed`, 13 iterations, 0 invalid results, 0 line-ending drift. The default 10 iterations were too few for its 13 diagnostics.
- **Left sides that do not compile.** `((var b, var c)) = t;` fails with CS0131 and CS8185, and `(x: var b, y: var c) = t;` fails with CS8187. No caller reaches either, so the predicate's treatment of them does not matter.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Statement is a local declaration (SHARED-BLANK-009) | `BlankLineSpacingPolicy.IsLocalDeclaration`. It reads the statement's own node: its kind; for an expression statement, the assignment kind and its `Left`; and inside `Left` only the `ArgumentSyntax.Expression` of tuple expressions, at any nesting | RH5029 `IsRelevant`, RH5021 `IsRelevant`, `BlankLineStatementSpacingRewriter`, and `LineBreakBlockRewriter`, all through the same method. There is no private copy | Identical span. The analyzers and the formatter apply it to the same pair (statement, previous sibling in a block or switch section) | ok |
| Previous statement is a local declaration (the RH5021 side and FMT-BLANK-002) | `IsLocalDeclaration(previousStatement)` inside `RequiresBlankLineForStatementKind` | Analyzers: the previous sibling found by `GetPreviousStatement` (block or switch section, by `IndexOf`). Formatter: `newStatements[i - 1]` | The same sibling in both. The formatter's possibly updated node differs only in trivia, which the predicate does not read | ok |
| RH5029 node registration (`LocalDeclarationStatement`, `ExpressionStatement`) | Syntax kinds that reach `IsRelevant` | `IsLocalDeclaration` accepts exactly these two kinds | It agrees today; see *Hints* | ok |
| Assignment exemption of RH5021-002 | `expressionStatement.Expression is AssignmentExpressionSyntax`, reached only when the statement is not a local declaration | The same branch serves the formatter | Unchanged; the deconstructing assignment without a declaration stays exempt | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which statements count as local declarations for the blank-line rules | `rg -n "LocalDeclarationStatement" src` finds one owner, `src/Reihitsu.Core/BlankLineSpacingPolicy.cs:87` (`IsLocalDeclaration`), plus RH5029's registration kind. The other hits decide other things: `JoinedGapUtilities` (semicolon and keyword gaps), `PrecheckPhase`, `SwitchCaseBraceRewriter` (scoping names), RH5041 (declarator comments), RH7004 and its fix (`using` conversion), and RH3003 (`const`). `rg "RequiresBlankLineForStatementKind\|RequiresBlankLineBetweenStatements\|IsLocalDeclaration"` over the repository finds only the policy, its Core tests, RH5029, RH5021, `BlankLineStatementSpacingRewriter`, and `LineBreakBlockRewriter` | one owner |
| Statement of the rule in the specs | SHARED-BLANK-009 alone. FMT-BLANK-002, RH5029-001, and RH5021-001/002 reference it (repaired in round 1). The rule pages carry one user-facing sentence, which the maintainer decided (Q3 A) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BlankLineSpacingPolicyTests` — 7 new data-driven methods (left-side shapes in both slots, runs, labels, switch section, deep nesting at 2000, a 5000-element tuple) | `RequiresBlankLineBetweenStatements` gives the SHARED-BLANK-009 result for each shape in front of and behind an expression statement | A wrong boolean for any row. Each body is asserted to parse without errors | Direct call and `Assert.AreEqual`; exact | adequate |
| `RH5029…DeconstructionTests` (15, including the inherited Fix All) | Exact diagnostic locations (the first token: `var` or `(`), exact fix output, convergence, Fix All in one iteration, LF and CRLF on the spec example | A missing or extra diagnostic, a wrong location, a different fixed text, or extra iterations | `Verify`, `VerifyFixAllInOneIterationWithEndOfLine`, and the batch base with `GetFixAllScenario` | adequate |
| `RH5021…DeconstructionTests` (14, including Fix All) | The same for RH5021, including the exemption and the decision not to check a deconstruction declaration | As above | As above | adequate |
| `RH5029/RH5021…FormatterTests.VerifyFormatterInserts…DeconstructionDeclaration` | The formatter output equals the expected text, the analyzer reports the input and not the output, under LF and CRLF | An output difference or a diagnostic on the output (FC-013) | `VerifyFormatter(source, fixed, expected)` | adequate |
| `DeconstructionDeclarationBlankLineTests` (12) | The exact formatter output, LF and CRLF, a second pass, and phase stability (`AssertRuleResult`); blank-line presence above named lines and a second pass (`AssertBlankLinesAbove`, two tests) | A different output text, or a blank-line state other than expected | `AssertRuleResult`, `AssertBlankLinesAbove` | adequate. `AssertBlankLinesAbove` asserts exactly the blank-line property the requirement guarantees; see *Hints* on the switch-section test |
| `DeclarationTypeNameJoinTests` (2 changed), `HorizontalSpacingRequirementTests` (1 changed) | The exact output after the change | A different output text | `AssertRuleResult` | adequate |

## Failure classes dismissed
- **FC-001, FC-002.** No narrowed guard. Every qualifier of SHARED-BLANK-009 is an explicit condition, and the tests pin each one: simple assignment (`a += …`), left side (`(a, f) = (N(out var y), 1)`), as an element (`(_arr[N(out var x)], f)`), nested, and labeled.
- **FC-003.** Both sides are tested for each qualifier, in both slots.
- **FC-004, FC-005, FC-019–FC-021.** The change moves, joins, or removes no token. It changes only which statements the existing blank-line and line-break insertions apply to. These cells are covered for deconstructions:
  - the comment in front of the statement on its line, on its own line, and at the end of a line;
  - `#pragma` with a comment;
  - `#if` with disabled text;
  - a multi-line comment tail.
- **FC-006, FC-022–FC-025, FC-029, FC-036, FC-045.** No rewrite is built, and no literal, identifier rename, member kind, or type read is involved. `_` as an element is a discard identifier, not a declaration, which the spec and the tests pin.
- **FC-007, FC-008.** Convergence and Fix All are tested. My `apply-fix.sh` runs converged.
- **FC-009, FC-018, FC-030.** The fix providers are unchanged. The inserted blank line always changes the document, and the fixes do not call the formatter.
- **FC-010, FC-011, FC-012.** LF and CRLF and a second pass are in every formatter test, and my probe was idempotent. No loop was added. Both phases read one predicate, so they cannot undo each other.
- **FC-013.** The parity tests and my probe give analyzer-clean formatter output.
- **FC-014.** No new rule.
- **FC-015, FC-016.** One owner. The second consumer (the line-break phase) is covered by the FMT-BREAK-006 example and the empty-statement pin.
- **FC-017.** See *Assertion adequacy*.
- **FC-026.** Picks no element by position.
- **FC-027.** The *Parents of the handled node* cells are covered:
  - block, switch section, label, embedded `if`, top-level, and a lambda in an object initializer by the tests;
  - getter, iterator, lambda block, local function, `unchecked`, and `lock` by my probe;
  - the nested tuple and the multi-line form by the tests.
- **FC-028.** The policy reads only a statement and its sibling, the same for every entry point, and no fix formats through it.
- **FC-031, FC-037.** See checks 8 and 1. The change is not text-only.
- **FC-032.** The cleaner's Release build and focused tests ran after the last compiled change (`a096b38`, `0243bae`). The commits after it change Markdown only, plus a tooling-only merge.
- **FC-033, FC-034, FC-035.** The tests run both line endings. The spec examples hold the issue's shape (`a++; var (b, c) = t; var d = b + c; M(d, …);`). The expected values come from the spec examples and the change doc (`05-test-implementer.md`), and they failed before the implementation.
- **FC-038–FC-043.** No unsupported shape is declared or touched.
- **FC-044.** The decision is syntactic by spec. It models no compiler result.
- **FC-046.** `HoldsDeclarationExpression` is linear, with an explicit stack. The Core tests at nesting depth 2000 and at 5000 elements pass. RH5029's new `ExpressionStatement` registration calls `GetPreviousStatement` only for local declarations, as before.

## Architecture findings
_None._ The skeptic's FC-015 finding is resolved by this diff (decision row 5): `BlankLineSpacingPolicy.IsLocalDeclaration` is the one decision, read by RH5029, RH5021, `BlankLineStatementSpacingRewriter`, and `LineBreakBlockRewriter`.

## Hints
- RH5029's node registration (`SyntaxKind.LocalDeclarationStatement, SyntaxKind.ExpressionStatement`) is a prefilter that restates which syntax kinds `IsLocalDeclaration` can accept. It agrees today. If the policy ever counts a third statement kind, RH5029 would silently fail to report it until the registration is updated.
- `DeconstructionDeclarationBlankLineTests.DeconstructionDeclarationsInASwitchSectionAreSeparated` runs through the switch-brace phase, which braces the section before the blank-line phase runs. Its statements are therefore judged as a block's statements, not a switch section's. The `SwitchSectionSyntax` parent of the shared predicate is covered by the Core test `RequiresBlankLineBetweenStatementsSeparatesDeconstructionDeclarationInSwitchSection` and the RH5029/RH5021 switch-section analyzer tests. This is not a gap in the requirement's coverage.

## Follow-up candidates
_None._
