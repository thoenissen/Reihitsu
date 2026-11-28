Role: auditor
Commit: 020093cd3d7df9dbcb21f6e7df16d5aae8bf543b
Verdict: findings

My prompt named the issue, slug, branch, head, and base. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head `020093c` against base `origin/main` `76f71662c3194a9a296e19559af0f51d665ac617`. `git ls-remote origin refs/heads/main` returns that SHA, and it is an ancestor of HEAD (merged in `244dd86`). The production diff (7 files) matches 04/07-implementer.md: `StatementBracesCodeFixProviderBase`, `ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair`, the registrations in `ExpressionBodyToBlockCodeFixProviderBase{TNode}`, RH3202, and RH3203, the RH7310 provider, and `ControlFlowBraceTransform.CanWrap`. `SyntaxTriviaUtilities.cs` is identical to main. The spec diff matches 02/05-spec-author.md.

Fixtures were run with `scripts/apply-fix.sh` under the session scratchpad, outside the repository.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7310EmptyRegionsShouldBeRemovedCodeFixProvider.cs` `WouldLeaveCommentAboveCode`; `sdd/specs/analyzer/RH7310.md` RH7310-005 (keep-fix sentence and *Why*) | FC-001, FC-003 | – | PR-introduced | The guard reads the source line directly below `#endregion`. What ends up below the comment is decided by `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines`, which also removes the blank lines in front of a closing brace (body edge). Input `int _a;` ⏎ blank ⏎ `// The methods follow` ⏎ `#region Methods` ⏎ `#endregion` ⏎ blank ⏎ `}`: fix offered (LF, CRLF), and the output is `int _a;` ⏎ blank ⏎ `// The methods follow` ⏎ `}`. That is exactly the result decision 9 withholds when `}` directly follows `#endregion` (`NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly`). One output gets two answers depending on a blank line the fix removes anyway. RH7310-005's *Why* ("that blank line stays between the comment and the code below it after the removal") is false for this member. Members: blank line(s) then the `}` of a type, **fails** (fixture f1); two blank lines then the `}` of a namespace, **fails** (f4); `}` directly below, holds (withheld, f2); blank then code, holds (blank kept, f3); `#endregion` on the last line, holds (nothing follows). The doubled-blank and opening-brace edges cannot occur: the comment line directly above `#region` ends the run of blank and removed lines. No test covers the blank-then-`}` side of the boundary. | Give one answer for this one output. Either decide the guard on the removal's own result (the line below the comment in the text `RemoveDirectiveLines` produces, or refuse when the nearest non-blank line below `#endregion` starts with `}`), with an amended RH7310-005 and a test for blank-then-`}`. Or reverse decision 9, so a comment above a closing brace keeps the fix, and flip the `…ClosingBraceFollowsTheEndRegionDirectly` test. Both withhold or offer the fix for a rare class. |
| 2 | low | `src/Reihitsu.Analyzer.CodeFixes/Core/ExpressionBodyCodeFixUtilities.cs` `BracesWouldSplitDirectivePair`, the `semicolonToken.IsKind(SyntaxKind.None) \|\| semicolonToken.IsMissing ? expressionBody.Span.End` fallback | – | – | PR-introduced | Dead branch. The method only runs for a `BaseMethodDeclarationSyntax` or `LocalFunctionStatementSyntax` that has an expression body, so the semicolon token exists. A missing one is a syntax error, and `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` refuses syntax-error documents before registration for every provider with `FormatsThroughFormatter` (the base, RH3202, and RH3203 all set it). | Use `semicolonToken.Span.End` directly and drop the fallback. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Statement braces split a directive pair (RH5405–RH5407) | `SplitsDirectivePair(root, firstToken.SpanStart, lastToken.Span.End)` | The real insertion points: `CreateOpeningChangeBelowHeader` (behind the header's line break) or `CreateOpeningChangeOnHeaderLine` (the header gap), and `CreateClosingChange` (behind the trailing line break, or in front of the next token on the line) | Agree. No directive can start between a used position and the real one: the earlier gap check refuses directives in the header's trailing trivia and the first token's leading trivia, and trailing trivia holds no directive. Checked: partner in the header (`#pragma` disable inside the condition, restore inside the body) is withheld; `disable 612` / `restore CS0612` is withheld | ok |
| Same decision for conditional groups, formatter side | `ControlFlowBraceTransform.CanWrap`: leading and trailing trivia, plus `ContainsUnbalancedConditionalDirectives(statement, statement.Span)` | `SplitsDirectivePair` in the fix (P11 counterpart) | Agree for conditional groups: a group that ends behind the body, starts in front of it, lies wholly inside it, or crosses only the header. Pragma, `#nullable`, and region pairs differ by design (FMT-STRUCT-003 scope, FMT-UNSUP-023, decisions 8 and 10). `GetTokenBehindIfStatement` calls `CanWrap` on the original tree, and `WrapWithBraces` calls it on the visited node. The inner braces add no directive, so both calls give the same answer | ok |
| Expression-body braces split a directive pair (RH3202–RH3208) | `SplitsDirectivePair(root, expression.SpanStart, semicolon.Span.End)` | Formatter conversion: braces in place of `=>` and `;`. `FindUnsupportedSyntax` (FMT-UNSUP-012/013) for directives in front of the expression. `BlocksRewrite` for conditional and region directives | Agree. A directive in the `;`'s leading trivia counts as inside and is withheld (fixture checked) | ok |
| RH7310: comment above the region would stand with the following code | Source line directly below `#endregion` | `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines` (the blank lines it removes at a body edge) | **Disagree** at a closing brace behind blank lines | finding #1 |
| RH7310: comment starts the line directly above `#region` | `StartsLineDirectlyBelowComment`: leading trivia of the directive's token | SHARED-FIX-003, *Comments and directives in place* (a comment that starts its line stands with the next line when no blank line lies between) | Agree. `//`, `/* */`, `///` (Parse and None alike) are handled. A comment behind code (trailing trivia), a blank line between, and a directive line between are all excluded | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Inserted braces split a directive pair (fixes) | `SyntaxTriviaUtilities.SplitsDirectivePair` / `DirectivePairSplitScan`. Callers: RH7004, `StatementBracesCodeFixProviderBase`, and `ExpressionBodyCodeFixUtilities.BracesWouldSplitDirectivePair` (used by the base, RH3202, and RH3203). `ContainsDirectiveWithPartnerOutside` is gone | one owner, ok |
| Bracing a body with an unbalanced conditional group (formatter) | `ControlFlowBraceTransform.CanWrap`, via the shared `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives` (also used by `ExpressionBodyRewriteUtilities`, `GetOnlyMemberExpressionBodyRewriteUtilities`, `OrderingMoveSafety`, RH7309) | a separate surface. The scope difference is justified (FMT-STRUCT-003, decision 10). Parity for conditional groups traced above. ok |
| Comment directly above a directive line | RH7310 private `StartsLineDirectlyBelowComment`. RH7309 `HasCommentAbove` allows blank lines between and decides whether a moved block keeps its heading comment | different decisions, ok |
| Fix-side refusal on top of `BlocksRewrite` | `BlocksRewrite` unchanged (report and formatter). The SHARED-BODY-005 check lives only in `ExpressionBodyCodeFixUtilities` | ok |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH3202–RH3208, RH5406, RH5407 `NoFixIsOffered…` (split pairs, conditional, region, `#line`, nested, `…NamesNoWarning`) | Diagnostic reported, no action | Any action registered, or the diagnostic is missing or moved | `VerifyNoCodeFixIsOffered` (exact markup; no action for any diagnostic). Each failed before the guard existed (03/06), so it exercises the new guard and not another refusal | ok |
| RH3202, RH5406 `FixIsOffered…` (lone disable, pair outside, pair inside, other kind, CS0219, CS0168) | Fix offered with exact output | Withheld, or different text | `Verify` (exact text, iterations, Fix All). Expected values confirmed on unpatched main (06) | ok |
| RH3202, RH5406, RH7310 `FixAll…` | Fix All fixes the plain member and leaves the split one reported | The split member is fixed, or the remaining diagnostic is missing | `Verify` with `MarkupMode.Allow` for FixedState and BatchFixedState | ok |
| `DirectivePreservationTests.ControlFlowBraceInsertion…` (5) | Body left as written / braced around a whole group | Braces inserted, or a second pass or phase change | `AssertRuleResult` (LF, CRLF, phase stability, second pass; `X` defined in one variant) | ok |
| RH7310 `NoFixIsOffered…` (3) / `FixIsOffered…` (3) | RH7310-005 both sides | — | `VerifyNoCodeFixIsOffered` / `Verify` | The boundary "blank line, then `}`" is untested (FC-003): part of finding #1 |
| RH7203 `CommentDirectlyAboveTheFirstDirectiveStaysAtTheTopAsTheHeaderOfTheBlock` | Output of answer 1B | Different reorder output | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | ok |

Visible output (check 10): every expected value the diff adds is covered. Withheld fixes and the formatter leaving the `if` as written are covered by the unchanged SHARED-FIX-003, FMT-PIPE-003, and FMT-STRUCT-024 and by answer 2A. The RH7203 header is answer 1B. The fix-kept outputs equal main's output (SHARED-BODY-003, SHARED-BRACE-002, RH7310-004 unchanged; the CS0219 and CS0168 inputs return to main under decision 10). No rule page changed.

## Failure classes dismissed
- FC-002: the qualifiers "inside the body", "between two of its tokens", "through the `;`", and "directly above / no blank line" are explicit in the positions and trivia walks traced above.
- FC-004, FC-020, FC-021: the run only withholds or leaves constructs as written. The fixes it keeps move no directive (traced above, fixtures).
- FC-005: one pairing owner now covers every directive kind (conditional, region, pragma warning, nullable, line, pragma checksum).
- FC-006, FC-022–FC-024, FC-036, FC-018: no rewrite logic, literal, identifier, or rename changed.
- FC-007, FC-008, FC-009: kept fixes are unchanged one-pass text edits or formatter conversions. Fix All uses BatchFixer over independent per-diagnostic positions. Registration and application call the same `TryCreateChanges` and the same guard.
- FC-010–FC-012: the formatter change only refuses, and the tests run stability and second-pass checks.
- FC-013, FC-014: no diagnostic changed. The analyzer still reports withheld members (SHARED-FIX-003).
- FC-015, FC-016: see *Policy ownership*. Sibling brace-adding fixes: rg over the code-fix providers for brace creation finds only RH7004 (already pairs) and the two bases changed here.
- FC-019: comment inputs are covered by existing SHARED-BRACE-002 tests and by the RH7310 comment tests.
- FC-025: the six kinds the rules cover (method, constructor, operator, conversion operator, finalizer, local function) all reach `BracesWouldSplitDirectivePair` through its `BaseMethodDeclarationSyntax` / `LocalFunctionStatementSyntax` arms. Properties and indexers are not these rules' members.
- FC-026, FC-027: nested `if` covered (`…SplitInsideANestedIf`). For `else`, `else if`, and the `if` body in front of `else`, the guard is position-based and independent of the anchor.
- FC-028, FC-041: `CanWrap` inspects the statement's own span, so detached and in-document nodes get the same answer.
- FC-029: no paired layout involved.
- FC-030: unchanged fix scope.
- FC-031: every changed summary and inline comment describes the new code (`CanWrap`, the `TryCreateChanges` comment, the three registration comments, the new methods).
- FC-032: the implementer's full-project runs postdate the last compiled change. The validator runs after the merge of main.
- FC-033–FC-035: reproductions use the real code-fix and whole-document paths under LF and CRLF. Expected values come from specs or unpatched main.
- FC-037: no text-only claim.
- FC-038–FC-040, FC-042, FC-043: no shape declared. The new formatter guard also serves positions no FMT-UNSUP requirement declares (for example `#if` behind `(` or `,`), so it is not FC-042. `FindUnsupportedSyntax` calls are unchanged.
- FC-044: no `#if` evaluation. The formatter check is textual balance; pragma pairing reuses the existing Core owner by warning code (decision 10) and models no build configuration.

## Architecture findings
Finding #1 is a prediction of another component's result. `RH7310EmptyRegionsShouldBeRemovedCodeFixProvider.WouldLeaveCommentAboveCode` reads the source line below `#endregion` as a stand-in for the line the removal leaves below the comment. `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines`, which the same provider's `ApplyCodeFixAsync` calls, decides that line differently at a body edge, because it removes the blank lines in front of a closing brace. The input that shows it is fixture f1 in finding #1.

## Hints
- `SyntaxTriviaUtilities.SplitsDirectivePair` (pre-existing) walks every trivia of the document on each call. The run adds calls on registration and application for RH3202–RH3208 and RH5405–RH5407, so Fix All costs O(document × diagnostics). A `root.ContainsDirectives` early exit would make it free for documents without directives. This is not a correctness issue.
- `DirectivePairSplitScan.SplitsSettingPair` pairs a `#pragma warning disable X` with a later `disable X`, not only with a `restore`. This is pre-existing and refuses more than necessary for a rare input.
- The RH7310 provider gained a UTF-8 BOM, which matches `.editorconfig` (`charset = utf-8-bom`) and most source files.

## Follow-up candidates
_None._
