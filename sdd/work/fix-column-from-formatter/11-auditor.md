Role: auditor
Commit: 75bb4f0f4e3adeccf0d00471f1195fce7d265a3c
Verdict: findings

The prompt named the issue, the slug, the SHAs, and the handovers. It carried no intended fix, no suspected cause, and no hoped-for verdict.

## Scope

- Full audit of head `75bb4f0` (branch `claude/zen-babbage-95fo61`) against `origin/main` `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`.
- State checks:
  - The checkout is `75bb4f0`.
  - `git ls-remote origin refs/heads/main` gives `dc12bb4`, and `git merge-base --is-ancestor` confirms it is merged.
  - The diff matches `06-implementer.md`, `07-cleaner.md`, and `09-spec-author.md`: 27 production files, the test files that `05-test-implementer.md` lists, the specs, the change doc, and the RH5103 rule page.
- `scripts/lane-check.sh behavior-change`: `confirmed — claimed behavior-change, diff needs behavior-change`.
- Issue: thoenissen/Reihitsu#1684 (`agent-filed`).
- Accepted change doc: `sdd/changes/2026-12/moved-statement-column.md`.
- Maintainer answers and decisions: `00-lead.md`, Q1 to Q7 and decisions 1 to 13.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5011BreakStatementsShouldBeFollowedByABlankLineCodeFixProvider.cs`, `GetFixAllProvider`; `tests/Reihitsu.Analyzer.Test/Formatting/RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzerTests.cs` | FC-008, FC-017 | – | PR-introduced | No test pins the switch of RH5011's Fix All from `BatchFixer` to `DocumentOrderFixAllProvider`. Under SHARED-STMT-007 that switch is needed for SHARED-FIX-002, but reverting it leaves every RH5011 test green. Measured in a scratch worktree with the provider reverted to `WellKnownFixAllProviders.BatchFixer`: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Formatting.RH5011"` passed 75 of 75. Counterexample, run through `VerifyFixAllInOneIterationWithEndOfLine` with `"\n"`: `while (true) { {\|RH5011:break\|}; while (true) { {\|RH5011:break\|}; a++; } }` in a method body (outer `while` in column 8). Applying the single fixes in order, which `scripts/apply-fix.sh RH5011` also gives under LF and CRLF, puts the inner `while` in column 12 and `a++;` in column 16, because the first fix moves the line on which the inner block opens. `BatchFixer` puts `a++;` in column 12: the test fails with `-                a++; } }` / `+            a++; } }`. With HEAD's provider the same test passes. RH5002 (the statement base) and RH5103 each have a `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` test; RH5011 has none. | Add an RH5011 test of this shape, Fix All in one iteration equal to the single fixes in document order (SHARED-FIX-002, SHARED-STMT-007, RH5011-005), with LF and CRLF. |
| 2 | low | Unchanged tests whose summaries or names describe the deleted mechanism or the old Fix All. **RH5103 tests:** lines 186–191 (`SwitchSectionChainInsideObjectInitializerFixAllKeepsLabelRelativeIndentation`: "Under Roslyn's batch fix-all provider both actions are computed against the unmodified document … the anchor-derived fallback this test exercises"), 296, 361 ("computed against the unmodified document"), 486–494 (`VerifySplitStatementCompensatesWhenLineStartsWithAnotherSectionsLabel`), 551–557 (`…CompensatesWhenCommentPrecedesTheLabelOnItsLine`). **RH5029 tests:** lines 269–276, 334–340, 400, 641–648, 707, 836–842, 851–857 (`VerifyFixAllCompensatesBothDiagnosticsOnSharedLabelLineWithoutDoubleCompensation`: "Fix All computes each target's indentation against the unmodified document"). **RH5008 tests:** lines 441–448 ("the shared code-fix base's switch-label indentation compensation"). **RH3208 tests:** lines 2119–2125, 2197–2203, 2267–2273 ("moves to the column of the local function / of an earlier statement / of the section's statement that starts its own line"). | FC-031 | – | PR-introduced | These tests stay green, but their text describes a column that the run deleted: a line read from the preceding statement, "compensation" for a label, an "anchor line", and an "anchor-derived fallback". Some also state that Fix All computes each fix against the unmodified document, which is false since the providers became document-order. A reader who trusts the summary misjudges what the test guards. `05-test-implementer.md` listed them and they were not routed. The wording is in comments. The method names that repeat it are identifiers, but renaming them is optional. | Reword each summary to the invariant it now checks: one level below the line on which the list opens (SHARED-STMT-007), and Fix All in document order (SHARED-FIX-002). Renaming the methods is optional. The comment part is text-only. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Statement blank-line fix is offered (base `RegisterCodeFixesCoreAsync`) | Only `token.Parent?.FirstAncestorOrSelf<StatementSyntax>() != null`; the `CanInsertBlankLineBefore` refusal is deleted | Analyzer base `IsWithinStatementList` (parent is `Block` or `SwitchSection`) and the reported statement's first token | The analyzer reports only direct list members. The fix resolves the same statement, because the innermost statement holding a statement's first token is that statement. `GetMovedStatementIndentation` therefore always finds a `{` or `Labels[0]` | holds |
| RH3208 fix is offered (`CanRegisterCodeFix`) | `IsInsideSingleLineInterpolation(node)` only | RH3208-004 | unchanged; only the deleted column refusal is gone (SHARED-AFTERBRACE-002 as changed) | holds |
| Line on which the list opens (`GetMovedStatementIndentation`) | `Block.OpenBraceToken` line, or the first token of `SwitchSection.Labels[0]` (`case`/`default`); leading whitespace via `GetLeadingWhitespace`, plus `IndentSize` spaces | SHARED-STMT-007: the `{` line or the line of the section's first label, whitespace as written, then four spaces | Same span, same boundary. A line that starts with a comment, the tail of a comment, or the tail of a string counts by its first character, as Q5 = A answers | holds |
| RH5011: which column the moved token gets | `nextStatement.GetFirstToken() == nextToken && nextStatement.Parent is BlockSyntax or SwitchSectionSyntax` → SHARED-STMT-007, otherwise the `break` line's whitespace | `CanRegisterCodeFix` (any next token with a statement ancestor, whitespace-only gap on one line); RH5011-005 (statements only) | A statement of a list, including a labeled statement and a statement behind an embedded `break` (`if (x) break; a++;`), takes SHARED-STMT-007. A `case`/`default` label behind `break` takes the fallback. No spec states that output and no test pins it. It is decision 11 and a follow-up candidate in `00-lead.md`, so it is not re-raised here | holds; fallback side recorded as a follow-up |
| RH5103-005 (unchanged predicate, reworded reason) | `block.OpenBraceToken` line == line of the preceding statement's first token | Q2 = A, change doc *RH5103 keeps its refusal* | unchanged | holds |
| `InsertBlankLineBefore` move branch | `AreSeparatedByEndOfLine(previousToken, token)` is false (unchanged) | RH5030 `CanRegisterCodeFix` requires `AreSeparatedByEndOfLine`, so RH5030 never reaches the move branch (RH5030-003) | unchanged | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Column of a statement a fix moves to a line of its own (SHARED-STMT-007) | `rg -n "GetLeadingWhitespace\(\|IndentSize\|ComputeStatementIndentLevel\|HasAnchorScopeAncestor\|GetMovedStatementIndentation" src`, excluding `src/Reihitsu.Formatter`. One owner: `BlankLineCodeFixUtilities.GetMovedStatementIndentation`. Its callers are `InsertBlankLineBefore` (statement base, RH3208, RH5030), `RH5103…ApplyCodeFixAsync`, and `RH5011…ApplyCodeFixAsync`. The other hits belong to other decisions: attribute placement and shape, `TrailingCommaCodeFixHelper`, RH5402's brace line, RH8303's header, `TryGetMemberColumn` (members), `StatementBracesCodeFixProviderBase` (the embedded statement of a new brace block, not a list statement), using ordering, and region blank lines. `rg "ComputeAnchorDerivedIndentation\|IsWithinSwitchSectionLabelRegion\|CanInsertBlankLineBefore\|TryInsertBlankLineBefore\|TryGetListIndentation"` outside `sdd/work` and `sdd/changes` finds no code. Only the stale test comments of finding 2 remain | one owner |
| Column of a `case`/`default` label that RH5011 moves off the `break` line | `RH5011…ApplyCodeFixAsync`, fallback branch | one owner; unspecified, follow-up (decision 11) |
| Fix All in document order | `DocumentOrderFixAllProvider`, shared by 44 files. This run adds the statement base, RH5103, and RH5011 | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5002 `SpecExample…InsideObjectInitializer…` (LF, CRLF); `…FollowTheOpeningLineWhateverStartsIt` (LF, CRLF); `…KeepsTabOfOpeningLine…` (LF, CRLF); `MovedStatement…` boundary tests | SHARED-STMT-007 column for every shape of the opening line, the initializer refusal gone, tab + four spaces, raw and verbatim string tails | A different column, a withheld fix, or a different line ending | `VerifyEachCodeFixWithEndOfLine` / `VerifyCodeFixWithEndOfLine`: exact text, also through the raw single-fix path | adequate |
| RH5002 and RH5103 `FixAllFollowsOpeningLineThatAnEarlierFixOfTheSameApplicationMoves` | Fix All equals the single fixes in document order when an earlier fix moves the opening line (SHARED-FIX-002) | `a -= 2;` at 10 instead of 12 under a batch fixer | `VerifyFixAllInOneIterationWithEndOfLine` | adequate; RH5011 lacks the same test (finding 1) |
| RH5103 `SpecExampleMovedStatementsTakeColumnBelowTheLineOnWhichTheirListOpens`, `MovedStatementTakesColumnBelowTheLineOfASwitchWrittenOnOneLine` (LF, CRLF), `TabIndentedBlockChainFixAll…`, `SwitchSectionChainFollowsMisindentedLabelLine…` | RH5103-003 through SHARED-STMT-007, change doc items 5–9 and 12 | A column copied from the preceding line, or the depth | `Verify` (Roslyn harness: exact text, Fix All) / `VerifyCodeFixWithEndOfLine` | adequate |
| RH5011 `SpecExampleStatementMovedOffBreakBehindCaseLabel…` (LF, CRLF), `StatementMovedOffBreakOnTheLineOfTheBlocksOpeningBrace…`, `SameLineFixKeepsTabsOfOpeningBraceLine…` | RH5011-005 through SHARED-STMT-007 | Column of the `break` line | `VerifyCodeFixWithEndOfLine` / `Verify` | adequate for single fixes; the Fix All change is unguarded (finding 1) |
| RH5029 renamed initializer tests (`VerifyMovedStatementTakesColumnBelow…`) and `SpecExampleMovedStatementsBehindLabelContinuations…` | Fix offered inside initializers, at the column below the opening line | No fix, or the column of the preceding line or another statement | `Verify` / `VerifyEachCodeFixWithEndOfLine` | adequate |
| `RH3208ExpressionStyleLocalFunctionsMovedStatementColumnTests` (all) | SHARED-AFTERBRACE-002 with the SHARED-STMT-007 column; the converted block keeps `{` under `int` (FMT-PIPE-017) | A withheld fix or another column | `Verify`, one incremental and one Fix All iteration, exact text; base `BatchCodeFixTestsBase` with `GetFixAllScenario` | adequate |
| Unchanged legacy RH5029/RH5103/RH5008/RH3208 tests of finding 2 | The value each pins still holds under SHARED-STMT-007 | — | exact | the assertion is adequate; the summary is stale (finding 2) |

## Failure classes dismissed

- **FC-001, FC-002:** see *Guard scope*. Every qualifier ("of a block or of a switch section", "first label", "the line on which") is an explicit condition: the `Parent is BlockSyntax or SwitchSectionSyntax` switch and `Labels[0]`.
- **FC-003:** both sides are pinned for each boundary:
  - initializer and no initializer;
  - `{` and label on the depth and off it;
  - spaces, a tab, and a tab plus spaces;
  - several labels, with the first on the depth and a later one off it;
  - `} else {` and a plain owner line.

  The fallback side of RH5011's new predicate (a label) is the follow-up of decision 11.
- **FC-004, FC-005, FC-019, FC-020, FC-021, and the trivia matrices:** the run changes only the indentation string, not which gap is rebuilt or how. The inputs it newly offers inside initializers go through the same gap code as outside them, which the existing SHARED-STMT-004/006, RH5103-004, RH5011-006/007, and SHARED-AFTERBRACE-002 tests pin. A directive in the gap stops the report (`IsPrecededByDirective`) or the fix (RH5103-004). The opening line is only read.
- **FC-006, FC-022:** the fix writes whitespace only. A copied run that is the tail of a verbatim or raw string is still whitespace; the raw-string and verbatim cells are tested. Not reachable in practice: `char.IsWhiteSpace` also accepts U+001C–U+001F, which C# does not take as whitespace. Only a string content line that starts with such a control character and ends on a lambda's `{` line can carry one. The RH5103 fix and the initializer path on `main` already copied lines the same way.
- **FC-007:** each fix silences its own diagnostic in one application (`Verify`). The maintainer accepted, under Q3 = A, that RH5204 reports the moved line where the opening line starts with code of another nesting level.
- **FC-009:** every registered action now always changes the text: `InsertBlankLineBefore` always inserts a line break, and RH5103 and RH5011 always replace the gap.
- **FC-010 to FC-014, FC-028, FC-038 to FC-043:** no formatter phase, entry point, or unsupported shape changes. SHARED-FIX-007 names SHARED-STMT-007 as a departure.
- **FC-015, FC-016:** one owner (*Policy ownership*).
- **FC-018, FC-023, FC-024, FC-025, FC-029, FC-036, FC-045:** no rename, no identifier, member-kind, or type decision.
- **FC-026:** Fix All maps the spans of later diagnostics through each change, and the RH5002/RH5103 Fix All tests run two diagnostics on adjacent lines.
- **FC-027, parents matrix:** the column code has no branch per owner kind, because every block reads its `{`. Tested owners:
  - method;
  - `if` and `} else {`;
  - lambda;
  - switch section, with `case`, pattern-with-`when`, and `default` labels;
  - object initializer, anonymous object, collection initializer, and `with` initializer;
  - a label in front of an owner.
- **FC-031:** the changed production methods and the class summary describe the new code: `GetMovedStatementIndentation`, `InsertBlankLineBefore`, the base `ApplyCodeFixAsync`, the RH3208 remarks, the RH5011 and RH5103 summaries, and `IsIndentingAncestor`. The stale text is in unchanged tests (finding 2).
- **FC-032:** `06-implementer.md` ran the full analyzer, core, and architecture projects after the last compiled change. The cleaner's change is text-only.
- **FC-033:** LF and CRLF DataRows exist for one initializer cell, the label, comment, and string cell, the tab cell, the RH5103 one-line switch, and the RH5011 example.
- **FC-034, FC-035:** `05-test-implementer.md` counted the expected values from the fixtures, not from a patch. The naive patch only listed affected tests, and one recount was taken from the fixture.
- **FC-037:** the cleaner used `scripts/verify-text-only.sh`.
- **FC-044:** the run deletes the model of the formatter's column. The new column is a rule the fix owns, read from one line.
- **FC-046:** `GetMovedStatementIndentation` reads one line. The document-order provider registers and applies one fix per diagnostic on the current document. That is the same O(diagnostics × document) as the batch fixer's per-fix computation, and many other providers already use it. A re-analysis pass runs only when a fix overlaps a later diagnostic's span, and the number of passes is bounded by the diagnostic count.

## Architecture findings

_None._ The two owners of the moved-statement column (`TryGetIndentation`/`TryGetListIndentation` and RH5103's `GetIndentation`) and RH5011's third rule are now one owner. No component predicts a formatter phase any more. The label column of RH5011 is a different decision and already a follow-up candidate.

## Hints

- `BlankLineCodeFixUtilities.InsertBlankLineBefore` keeps a `targetStatement == null ? string.Empty` branch. It cannot be reached from the move branch, because every caller passes a statement's first token, and `GetMovedStatementIndentation` already returns `string.Empty` for a statement outside a list. This is not a defect.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`. Its RH5011 label-column candidate covers the untested fallback side of the RH5011 predicate.
