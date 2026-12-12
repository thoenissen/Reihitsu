Role: auditor
Commit: 930cb25e32666bdf8d6b5c3a45dec84ff92a6c5c
Verdict: pass, text cleanup

My prompt carried no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing to set aside.

## Scope

- Full audit of thoenissen/Reihitsu#2122 on branch `claude/fervent-planck-7urr8j`.
- Head: 930cb25. `git rev-parse HEAD` equals `origin/claude/fervent-planck-7urr8j`, and the working tree is clean.
- Base: `origin/main` = 851157abd4efb6b8e61bf103c5501f864025b0b1, the SHA in my prompt. `git merge-base --is-ancestor` confirms it is merged (merge d2ae17b).
- The diff against the base matches the handovers:
  - production: the eight files listed in 08-implementer.md;
  - specs and change doc: 02, 04, 06, 11, and 13;
  - tests: 07-test-implementer.md.
  - Nothing else changed.
- Lane: `scripts/lane-check.sh behavior-change` printed `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- Re-run after the merge. A merge-time interaction with main's new tests could flip a test, so I ran these on 930cb25:
  - formatter: main's changed test classes (`LongExpressionLayoutTests`, `OneLineClassBodyMembersFullPipelineTests`, `EnumMemberLineStartTests`, `DeclarationClosingBraceSemicolonRemovalTests`) plus the two new precheck classes. Passed 418, Failed 0.
  - analyzer: main's changed rules plus RH3202, RH5110, RH5111, and RH5419. Passed 1765, Failed 0.
- CLI probe. Fixtures in `/tmp/aud2122/{a,b}`, run through `scripts/format.sh` twice. Inputs:
  - a `/** */` comment behind the attribute list of a method, a parameter, a lambda with a return type, and a local function;
  - a comment behind a lambda's attribute list in front of its return type;
  - bare line breaks in the type–name, operator-keyword, and `(` gaps;
  - neighbours that are not declared.

  Result: not refused, formatted, and the second pass gave `Formatted 0 of 1`. The FC-038 cells hold. The extra blank lines around an off-position `/** */` are the existing follow-up candidate in 00-lead.md.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `sdd/formatter-architecture.md`, `PrecheckPhase` row, closing clause: "the gaps of the eleventh are stated once in `JoinedGapUtilities.GetGap`, which the line-break phase's joins read as well" | FC-031 (documentation describes the old structure) | – | PR-introduced | The run added two gaps to the eleventh shape's list: between an indexer's `this` and its `[`, and in front of a parameter list's `(`. Their join is `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine`. It does not read `GetGap`. It reaches these gaps through the owner visits in `LineBreakListRewriter` and `DeclarationBraceLineBreakRewriter.NormalizeDeclaration`. The `JoinedGap` comments of `IndexerParameterList` and `ParameterListOpenParen` say this correctly; the architecture sentence now claims the opposite. The join lost its own refusal in this run, so it is safe only while the precheck's owner set covers every owner the join visits (*Policy ownership*). A reader who trusts the sentence would expect the join to follow `GetGap` and could add an owner to the visits only. Text only: compiled behavior is unchanged. | Say that these two gaps are joined by the parameter-list layout, which finds them through its owner visits, and that the precheck's owner set (`GetParameterListOpenParenGap` and the indexer arm of `GetGapInFrontOf`) has to cover every owner it visits. |

`pass, text cleanup`: finding 1 is a sentence in `sdd/formatter-architecture.md`, a Markdown file outside `sdd/specs/`. It reaches no compiled behavior, no diagnostic, no rule metadata, and no requirement text.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Refuse trivia between a declaration's type and its name (FMT-UNSUP-017, `JoinedGap.DeclarationTypeName`) | `PrecheckPhase.FindTriviaInJoinedGap`: trailing trivia of the type's last token plus leading trivia of the next token, for every pair of non-empty adjacent tokens of `node.DescendantTokens()` where `GetGap` returns the gap | `ContinuationJoinRewriter.SelectJoinableGaps` / `IsJoinedGap`: same token walk (`root.DescendantTokens()`, empty spans skipped, `GetGap`). It now joins unconditionally because the `WouldJoinAcrossUnjoinableTrivia` refusal was deleted | Same pairs. Same trivia classes: `IsCommentTrivia` plus `IsDirectiveOrDisabledTextTrivia` on both sides, as in `SyntaxTriviaUtilities.ContainsUnjoinableTrivia`. A gap whose front token lies outside the root is neither checked nor joined | holds |
| Refuse trivia behind a declaration head's keyword (`DeclarationHeadKeyword`) | As above | As above | Same | holds |
| Refuse trivia in front of a parameter list's `(` (`ParameterListOpenParen`) | `GetParameterListOpenParenGap`: `(` of a `ParameterListSyntax` whose parent is a `BaseMethodDeclarationSyntax`, `DelegateDeclarationSyntax`, `LocalFunctionStatementSyntax`, `AnonymousMethodExpressionSyntax`, `TypeDeclarationSyntax`, or a `ParenthesizedLambdaExpressionSyntax` with a `ReturnType`. Span: front token's trailing trivia plus `(`'s leading trivia | `CollapseOwnedOpenParenToDeclarationLine`, guard deleted. Callers: the visits of anonymous method, class, extension block, interface, struct, record, union, operator, and lambda (only with `ReturnType`), plus `NormalizeDeclaration` for constructor, method, conversion operator, destructor, indexer, local function, and delegate. Previous token: `GetPreviousToken((`), which always lies inside the owner | Every caller's owner is in the precheck's set, which is matched by base type, so the set is a superset. Same token pair and trivia classes | holds |
| Refuse trivia between `this` and `[` (`IndexerParameterList`) | `GetGapInFrontOf`: `[` of a `BracketedParameterListSyntax` whose parent is an `IndexerDeclarationSyntax` | `NormalizeDeclaration`'s indexer branch → `CollapseOwnedOpenParenToDeclarationLine` | Same pair. `GetGapBehind(this)` returns `None` (`this` is no modifier and ends no declared type), so the `[` arm decides | holds |
| Keep the refusal for an input that holds the parameter list without its front token (*Checked and kept*) | `CollapseOpenParenToDeclarationLine` keeps `WouldJoinAcrossUnjoinableTrivia` | Precheck: a gap whose front token is outside the input is not checked (FMT-UNSUP-003) | The kept guard covers exactly the inputs the precheck does not see. Pinned by `NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` and by RH5109's kept-fix test | holds |
| Refuse trivia inside a declaration's type (FMT-UNSUP-024) | `FindTriviaInsideDeclarationType`, called for each node of `DescendantNodesAndSelf`. Owners: `ParameterSyntax.Type`, a lambda's `ReturnType`, a conversion operator's `Type`, otherwise `GetDeclaredType`, plus the explicit interface `Name` of a property, indexer, event, method, operator, or conversion operator. Span: leading trivia of every type token except the first, and trailing trivia of every token except the last | Boundaries with FMT-UNSUP-017: the trailing trivia of the type's last token is the type–name gap or the `(` gap, and the leading trivia of its first token is the modifier gap or lies outside every gap. No phase guard was removed: the list guards serve the same lists in undeclared types | Spans meet without overlap or hole. Where several shapes start at one trivia, the order in `AddLastCandidates` (… 022, 024, 023) gives FMT-UNSUP-024's precedence as specified | holds |
| `ListElementInteriorJoinRewriter.IsOwnedGap`: a parameter list's `(` belongs to another owner | Old private check: any `ParameterListSyntax` parent except a lambda without a return type. New: `GetGap(...) is not (None or ParameterModifier)` | `GetParameterListOpenParenGap` | `ParameterListSyntax` parents in Roslyn 5.12 are base-method declarations, delegate, local function, anonymous method, parenthesized lambda, and type declarations. Both predicates select the same set | holds, no behavior change |
| `GetDeclarationOfTypeEndingWith` now reads `GetDeclaredType` | Ancestor walk while the span end equals the token's end | Old inline switch | Every arm is the same, including the `catch` identifier condition | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which declarations' types stand in front of what they declare (FMT-BREAK-056) | `JoinedGapUtilities.GetDeclaredType` only. Its readers are `GetDeclarationOfTypeEndingWith` (`GetGap`, `DeclaredNameSpacingRule.IsMemberType`) and `PrecheckPhase.FindTriviaInsideDeclarationType`. `rg "DeclarationPatternSyntax declarationPattern => declarationPattern.Type"` finds no other copy. `DeclaredNameSpacingRule.IsDeclaredName` has a switch over declarators of its own, but it decides a different and wider set (FMT-SPACE-021 includes parameters and tuple elements), and this diff does not change it | one owner (the diff removed a copy) |
| Which parameter-list `(` gaps belong to the owner's join (refused by the precheck, joined by the parameter-list layout) | `JoinedGapUtilities.GetParameterListOpenParenGap`, read by the precheck and `ListElementInteriorJoinRewriter`; the owner visits of `LineBreakListRewriter` and `DeclarationBraceLineBreakRewriter`, the join's dispatch; `Reihitsu.Analyzer/Core/ParameterListParentPolicy` (RH5105's coverage, a separate analyzer decision); `LambdaReturnTypeSpacingRule` (spacing only) | Two statements of the owner set remain: the precheck's set and the join's dispatch. The dispatch is unavoidable, since a rewriter visits each node kind. Parity is proven: the precheck matches by base type (`BaseMethodDeclarationSyntax`, `TypeDeclarationSyntax`), which covers every concrete kind the join visits. `ParenthesisGapOf…IsUnsupported` pins each current owner. `ListElementInteriorJoinRewriter`'s private copy is gone. Holds; the documentation of this split is finding 1 |
| Which trivia a join must not cross / the precheck refuses in a joined gap | `SyntaxTriviaUtilities.ContainsUnjoinableTrivia` (behind `WouldJoinAcrossUnjoinableTrivia`) and `PrecheckPhase.FindFirstUnsupportedOperatorTrivia`. Both are `IsCommentTrivia` plus `IsDirectiveOrDisabledTextTrivia` | identical predicates; holds |
| The reason texts | `PrecheckPhase` constants (five new); mirrored as test constants in `FormatterTestsBase` (the test's expected values) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `UnsupportedDeclarationHeadCommentTests` (all methods) | Each of the four new FMT-UNSUP-017 gaps refuses for every trivia kind, every line form, every owner and declaration kind, every nesting, and every documentation mode, with the exact reason and location. The other side and the precedence keep their reasons | Formatted output, a different reason, a different location, or a CRLF-only difference | `AssertUnsupportedFor`: output equals input, reason, location equals the shape's span, and the location's tree, under LF and CRLF. `AssertSupported`: not refused, plus a second-pass stability check | adequate |
| `UnsupportedDeclarationTypeCommentTests` (all methods) | Same for FMT-UNSUP-024: owner kinds, nested types, the boundary at the first and last token, and types outside declarations not refused | As above | As above | adequate |
| `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` / `…NodeThatHoldsOnlyTheTypeDoesNotHoldTheShape` | FMT-UNSUP-003 locality | A node holding one token of the gap, or only the type, is refused | `FindUnsupportedSyntax` and `FormatNode` on the part, and a reason asserted on the owner | adequate |
| `…OutputOfTheFormatterIsNotUnsupported` (both classes) | FMT-UNSUP-005 / FC-038 closure, including the doc-comment move behind an attribute list | The second pass refuses or changes the output | format, then reformat, under LF and CRLF | adequate |
| `DeclarationTypePrecheckCostTests` | FC-046: linear cost of the FMT-UNSUP-024 walk | A quadratic walk exceeds 3 s at 20,000 tuple elements or parameters, or 400 generic levels | Stopwatch around `FindUnsupportedSyntax` and `FormatSyntaxTree` only (parse excluded), with the reason, location, and unchanged output asserted | adequate. The nested-lambda cell is small because the precheck's existing cost is quadratic; that is recorded as a follow-up in 00-lead.md |
| `CliDeclarationHeadCommentEndToEndTests` | The CLI leaves the file unchanged, prints one exact error line with reason and position, and exits 2; the neighbours exit 0 unchanged | Another message, position, exit code, or a changed file | `Program.Main`; `AreSequenceEqual` on the error lines; file text compared | adequate |
| New no-fix tests: RH3202, RH5110, RH5111, RH5419, RH7101, RH2001, RH5109 | SHARED-FIX-010 for the new shapes; the diagnostic stays | A fix is offered | `VerifyNoCodeFixIsOffered`, with LF and CRLF where the source has line breaks | adequate |
| Flipped join tests (`DeclarationTypeNameJoinTests`, `DeclarationHeadKeywordJoinTests`, `IndexerParameterListJoinTests`, `LambdaReturnTypeJoinTests`, `CommentJoinTests`, `DirectiveJoinTests`, `LineBreakRewriterTests`, `UnionDeclarationLayoutTests`, `CheckedOperatorSpacingTests`, …) | The deleted refusals are unreachable: the input is refused before the join. The bare gap is still joined | The input is formatted, or a bare gap is not joined | `AssertUnsupportedFor` / `AssertRuleResult` (exact output, idempotency, phase stability) | adequate |
| Re-vehicled tests (`ContinuationLineIndentationTests`, `HorizontalSpacingTests`, `PrefixKeywordSpacingTests`, `ListAndHeaderAlignmentTests`, `FirstCommentBehindOpeningTokenTests`, `WrappedDeclarationAccessorListLayoutTests`, …) | The unchanged requirement still holds on an input that is not declared | Different output | `AssertRuleResult` | adequate. Expected values come from code without this change (07). The specs' re-vehicled examples match |

## Failure classes dismissed
- FC-006, FC-022, FC-023, FC-024, FC-025, FC-026, FC-029, FC-036, FC-045: no rewrite, literal handling, rename, or type reading changed. The change adds refusals and removes guards that only refused.
- FC-007, FC-008, FC-009, FC-018, FC-030: no code-fix code changed. Fixes are withheld through their existing `FindUnsupportedSyntax` calls (SHARED-FIX-010); tests cover RH2001, RH3202, RH5110, RH5111, RH5419, and RH7101.
- FC-010, FC-011, FC-012: no phase logic was added. The two deleted refusals can no longer be reached: the precheck refuses every input whose owner holds the gap, and the guard kept for list-only inputs still refuses. Second passes are pinned (`OutputOfTheFormatterIsNotUnsupported`) and were probed on the CLI.
- FC-013, FC-014: no rule added or changed. A refused file is not formatted, so no formatter output is flagged.
- FC-020, FC-021: covered for every declared place (`#if`/`#endif`, `#if false` disabled text, `#pragma`, `#region`, `//` at end of line, own line, one line).
- FC-027 / FC-039: nesting covered (`GapIsCheckedWhereverTheDeclarationStands`, `TypeIsCheckedWhereverItsDeclarationStands`: in a lambda in a field initializer, in an argument, in a nested lambda, in a nested type).
- FC-028 / FC-041: `NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` and the node-part tests. Both walks use the input's own tokens only.
- FC-032: I re-ran the merged head's affected classes (*Scope*) instead of relying on results from before the merge.
- FC-033, FC-034, FC-035: the CLI and every fix example use the change doc's own inputs under LF and CRLF. 07 states that no expected value came from the prototype.
- FC-037: no text-only claim is made for a C# file.
- FC-038: traced through `DocumentationCommentFormattingPhase` (moves a `/** */` in front of the type's first token, outside FMT-UNSUP-024), the field split (FMT-UNSUP-004 and FMT-UNSUP-010 already refuse every comment and directive it could carry into a new head), the attribute-list merge (refused across a comment), and the line-break joins (each refuses across trivia, so none carries a comment into a declared gap). The CLI probe confirmed it.
- FC-040: documentation modes Parse, None, and Diagnose covered for every gap and for the type's inside.
- FC-042: the two refusals the change doc lists are deleted, and none is left that serves only these places. Kept and still serving other inputs: `CollapseOpenParenToDeclarationLine` (list-only input), `AccessorListLayout` (the gap in front of `{`), `ListElementInteriorJoinRewriter.CanJoin` and the FMT-INDENT-015/034 list layout (types in expressions, base types, constraints), RH5419's measurement (wrapped lists and expressions), and RH2001-007. Spec text: FMT-BREAK-045/056/057/058 and the examples are deleted; no remaining spec or rule-page example states a kept comment in a declared place (scanned `sdd/specs` and `documentation/rules` code blocks).
- FC-043: no fix changed which node it asks about.
- FC-044: no computed result is modelled; the checks are syntactic.
- FC-046: `FindTriviaInsideDeclarationType` runs once per node in the existing walk. Owners' types do not nest: function-pointer parameters are `FunctionPointerParameterSyntax`, not `ParameterSyntax`. So each type token is visited once; linear, pinned by the cost tests.
- FC-001, FC-002, FC-003, FC-005, FC-015, FC-016, FC-017, FC-019, FC-031: checked above (*Guard scope*, *Policy ownership*, *Assertion adequacy*, finding 1).
- FC-004: no edit moves trivia.
- Class matrices: *Trivia in a gap* — every cell is covered for the four gaps and the inside of the type. *Documentation-comment ownership* — the change moves no declaration; the FC-038 doc-comment cell holds. The other matrices do not apply (no token removal, no fix, no type reading, no anchor column, no ordering move, no tab width).

## Architecture findings
_None._ The split of the parameter-list owner set between the precheck and the join's dispatch has proven parity; its documentation is finding 1.

## Hints
- Unrelated and pre-existing: the `ListElementInteriorJoinRewriter` class remarks and the inline comment in `IsOwnedGap` list `ContinuationJoinRewriter`'s gaps as "FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056" and omit FMT-BREAK-057, which it also joins. This is a documentation gap only; the code reads `GetGap` and covers FMT-BREAK-057.

## Follow-up candidates
_None new._ The three candidates in 00-lead.md stand.
