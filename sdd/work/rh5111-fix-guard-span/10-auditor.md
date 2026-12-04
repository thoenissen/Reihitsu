Role: auditor
Commit: 6b9acac44ccc00320dfcdd5559e0a846f8f4998e
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- **Head:** 6b9acac. `git rev-parse HEAD` matches it.
- **Base:** `origin/main` 293d967. `git rev-parse origin/main` after a fetch is 293d967, and `git merge-base --is-ancestor` confirms it is merged.
- **Type:** full audit, the run's first.
- **Diff:** matches handovers 02 to 09:
  - one production file: `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs`;
  - three test files: the new `RH5111AssignmentsMustHaveProperLineBreaksFixGuardTests.cs`, plus changes to `...AnalyzerTests.cs` and `...ConditionalAccessTests.cs`;
  - `sdd/specs/analyzer/RH5111.md` and `sdd/changes/2026-12/rh5111-fix-guard-span.md`;
  - `sdd/work/`.
- **Lane:** `scripts/lane-check.sh behavior-change` reports `confirmed`.
- **Issue:** thoenissen/Reihitsu#2050, read with `gh api`, read-only.
  - "RH5111-005 states the narrower guard" is met.
  - "a test covers the example" is met by `FixGuard.VerifyCommentInsideAnInitializerThatIsTheValueDoesNotWithholdTheFix`, which is the issue's input verbatim, and by the combined spec example.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.ContainsJoinBlockingTrivia` | FC-015 | – | PR-introduced | See *Finding 1* below. | Replace the two calls with `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(equalsToken), equalsToken)`. That is the same call, with the same navigation, as the formatter's guard. |

### Finding 1

The new guard restates the definition of the gap. It calls `ContainsUnjoinableTrivia(equalsToken.GetPreviousToken().TrailingTrivia) || ContainsUnjoinableTrivia(equalsToken.LeadingTrivia)`, which is the body of `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(anchor, moved)` in Reihitsu.Core. That helper is the one owner of the gap's definition.

The guard must agree exactly with the formatter's refusal to join this gap. If it does not, the fix is offered and then leaves the `=` where it is (FC-009/FC-007). The formatter decides the gap with:
- `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(op), op)` in `LineBreakAssignmentRewriter.NormalizeOperatorPlacement`, for an assignment, a declarator, a property, and an enum member;
- the same call in `ListElementInteriorJoinRewriter.CanJoin`, for a parameter default.

The fix uses a second copy of the composition and also a different previous-token navigation. Roslyn's `GetPreviousToken()` skips a zero-width token that carries trivia; `SyntaxTokenNavigationUtilities.GetPreviousToken` does not. Parity holds today for every supported input:
- the trivia kinds come from the same `ContainsUnjoinableTrivia`;
- a zero-width token in front of one of the five `=` occurs only in an error tree, and SHARED-FIX-011 withholds the fix there.

So no output is corrupted. The duplication is the risk: if the shared definition of the gap changes, the fix drifts from the formatter. The rest of the repository calls the helper for this decision, for example RH5105, RH5113 and RH5408 with the token in front.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Fix withheld for a comment, directive, or disabled text in the gap in front of the `=` (RH5111-005, paragraph 2) | The trailing trivia of `equalsToken.GetPreviousToken()` plus the leading trivia of the `=` or operator token, which `GetEqualsToken` takes per kind: `OperatorToken`, `Initializer.EqualsToken`, `Default.EqualsToken`, `EqualsValue.EqualsToken` | Formatter: `NormalizeOperatorPlacement` (assignment, declarator, property, enum member) and `ListElementInteriorJoinRewriter.CanJoin` (parameter default). Both call `WouldJoinAcrossUnjoinableTrivia(SyntaxTokenNavigationUtilities.GetPreviousToken(op), op)` over the same two lists. Analyzer: the target token it passes is the token in front of the `=` for every kind (`Identifier`, `AccessorList.CloseBraceToken`, `Left`'s last token). | Same span, same trivia classification, same boundary tokens. The previous-token navigation differs only for zero-width tokens, which occur only in error trees. | agrees; see #1 for the duplicated composition |
| Fix withheld for the same trivia in the gap behind the `=` | None in the fix (decision 2) | `FindUnsupportedSyntax(GetFormattingContextNode(node))`, FMT-UNSUP-020: the trailing trivia of the operator or `=` plus the leading trivia of the value's first token. Every context node holds the whole gap: the outermost chain node, `declarator.Parent.Parent`, the property, the parameter list, the enum. | Matches RH5111-005's wording and the formatter's `NormalizeAssignmentValuePlacement` and `NormalizeEqualsValuePlacement`, which state that this gap holds no such trivia | agrees |
| Every other position: no own guard | – | The precheck on the context node (SHARED-FIX-010; FMT-UNSUP-004, -009, -010, -023 seen in probes), then the formatter's layout | Probes p01, q01, q03, q05 and q06 are refused by the precheck. Probes p02, p05, p11, p13, p15, p18, q02, q07, r01, r02 and r03 are fixed in 1 iteration under LF and CRLF, with every comment, directive, and excluded line kept | agrees |
| `GetEqualsToken` returns `null` | – | `GetFormattingNode` only returns the five kinds, and the analyzer reports each only with its `=` | The `null` arm is unreachable for RH5111 diagnostics and serves as the switch's default arm | harmless |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which trivia blocks joining a gap: comment, documentation comment, directive, disabled text | `SyntaxTriviaUtilities.ContainsUnjoinableTrivia` and `WouldJoinAcrossUnjoinableTrivia` (Core); `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` delegates to it. Private copies outside the run: `ModifierOrderingUtilities.HoldsCommentOrDirective` and `ModifierOrderingCodeFixProviderBase`, both pre-existing and named in 06 | The fix reuses the classification; ok |
| The gap in front of an RH5111 `=` is the anchor's trailing trivia plus the `=`'s leading trivia | `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` (used by the formatter and by RH5101, RH5105, RH5106, RH5107, RH5108, RH5113, RH5408, RH5419); the fix's inlined composition in `ContainsJoinBlockingTrivia` | Two owners; finding #1 |
| The gap behind the `=` | FMT-UNSUP-020 in the precheck only. The fix's former whole-node guard (`InteriorContainsCommentOrDirective` / `ContainsCommentOrDirective`) is gone from this provider. Both helpers are still used by RH3002, RH3004, RH3005, RH3102, RH3104, RH5307, RH5408 and formatter phases, so neither is dead | One owner; ok (decision 2) |
| Which `=` each of the five kinds has | Analyzer `On*` methods (the token passed to `CheckAssignment`) and the fix's `GetEqualsToken` | Two parallel property reads of the only `=` each node holds; there is no policy to drift. ok |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| FixGuard offered cells: `VerifyCommentInsideAnInitializer…`, `…InALambda…`, `VerifyPragmaBetweenTypeAndName…` (local and field), `…SecondDeclarator…`, `VerifyExcludedCodeInFrontOfTheDeclarator…`, `…ForStatement…`, `…UsingStatement…`, the property, parameter and enum member attribute, accessor and value cells, and the conditional-access trio | The fix is offered, and one application gives the exact formatter layout with every comment, directive and excluded line kept | Fix withheld, a different text, a dropped trivia, or CRLF drift | `VerifyCodeFixWithEndOfLine`: verifier convergence plus an exact single-application result, run under LF and CRLF | adequate |
| `FixGuard.VerifyCommentsAndExcludedCodeOutsideTheGaps…` | Each of 4 diagnostics is fixed separately to the spec layout | Any fix withheld or different | `VerifyEachCodeFixWithEndOfLine` (exact text, line endings checked after each step) | adequate |
| Withheld cells in front of `=`: `…CommentInFrontOfTheEqualsSignOfAnAssignment…` (trailing side), `…MultiLineDocumentationComment…` (Parse and None), `…PragmaInFrontOfTheEqualsSign…` for a property, parameter and enum member (leading side), plus existing cells for the declarator and assignment | No action is registered for any reported diagnostic | An action is registered | `VerifyNoCodeFixIsOffered`: diagnostics checked by markup, then direct registration with zero actions asserted | adequate. Dropping either half of the guard fails a cell: the comment cells test the trailing side, the directive cells the leading side. Deleting the guard fails all of them, because the formatter would then be asked and the fix offered. |
| Withheld behind `=`: `…CommentBehindTheEqualsSignOfAProperty…`, `…OfAnEnumMember…`, and `VerifyCommentBetweenTypeAndName…` | Withheld through the precheck (SHARED-FIX-010) | An action is registered | `VerifyNoCodeFixIsOffered` | adequate. These cells pin the precheck path, not the own guard, as their tags state. |
| `AnalyzerTests.VerifyConditionalDirectiveInFrontOfTheEqualsSignWithholdsTheFixAndOneInsideTheValueDoesNot` | `value` stays reported with no fix; `other` is fixed to the spec layout | `value` fixed, or `other` withheld or different | `Verify` with `MarkupMode.Allow` on the fixed state plus `TryApplyCodeFixAtAsync` with an exact comparison, under LF and CRLF | adequate |
| `FixGuard.VerifyOuterFixIsOffered…NestedAssignmentWithACommentInFrontOfItsEqualsSign…` | The outer fix is offered, the inner one is withheld, and the outer one leaves the inner one as written | The inner one is fixed, or the outer one is withheld | `Verify` (1 incremental and 1 Fix All iteration) plus exact `ApplyCodeFixAsync` plus `GetCodeFixActionsAsync` returning empty | adequate |
| `FixGuard.VerifyOneFixOfAnAssignmentLaysOutANested…`, `GetFixAllScenario`, `VerifyFixAllOverANestedAssignmentWithoutAComment…` | Nested overlapping diagnostics converge in one Fix All application, with and without the comment (FC-008) | A second iteration is needed, or a text differs | `Verify` with `NumberOfFixAllIterations = 1` and exact text | adequate |

## Failure classes dismissed

- **FC-001:** traced in *Guard scope*. The region the guard no longer covers is decided by the precheck on a context node that holds it, and by the formatter's layout. 22 extra probe fixtures in `/tmp/aud5111/{p,q,r}` cover the target, value, declaration, accessor list, attribute, `;` side, `for`/`using`/`using var`/event field and lambda parameter, under LF and CRLF. None is fixed with a lost or moved comment, and none fails to converge.
- **FC-002:** the qualifier "in front of the `=`" became explicit: the two trivia lists of exactly that gap.
- **FC-003:** each kind has a withheld cell in the gap and an offered cell outside it (05, *Not covered*), and both sides of the gap (trailing and leading) are pinned.
- **FC-005:** `ContainsUnjoinableTrivia` covers directives and disabled text, not only comments. Directive cells exist per kind.
- **FC-016:** sibling guards. The other code fixes that use `InteriorContainsCommentOrDirective` (RH3104, RH3005) or `ContainsCommentOrDirective` (RH3004, RH3102) rewrite tokens themselves rather than only formatting, so their wide guard protects their own rewrite, not a formatter join. This is not the same hazard.
- **FC-044:** the guard reads trivia kinds only. It never evaluates `#if` or predicts a column.
- **FC-004, FC-019, FC-020, FC-021:** the fix joins only through the formatter, and the *Trivia in a gap* matrix for the gap in front is covered per 05: `/* */`, `/** */` in both modes, `#if` with and without disabled text, `#pragma`, `#region`, and end-of-line `//`. The gap behind is refused by the precheck.
- **FC-006, FC-022 to FC-026, FC-029, FC-036, FC-018:** no token is built, renamed, or re-resolved.
- **FC-007, FC-008, FC-009:** every offered test asserts one-pass convergence, and the Fix All cells cover nesting. FC-009 holds for the gap in front through the parity in *Guard scope*. #1 is the latent risk to it.
- **FC-010 to FC-014, FC-038, FC-039, FC-041, FC-042:** no formatter or precheck change, and no shape is declared (answer 3A). FC-042: the remaining own guard also serves directives and the property, parameter, enum member and assignment kinds, which no declared shape covers.
- **FC-028:** the fix's entry points are unchanged.
- **FC-043:** the node asked about is unchanged. It holds the formatted node for all five kinds (skeptic 03).
- **FC-031:** both XML summaries describe the new code. The analyzer comment at lines 126 and 127 ("the fix withholds itself") stays true.
- **FC-032:** no formatter change, so no project result is stale.
- **FC-033:** LF and CRLF are run separately, and the documentation modes are explicit.
- **FC-034:** the issue's input is the test.
- **FC-035:** expected values come from the spec, the change doc, and `format.sh` on b642483.
- **FC-037:** no text-only claim.
- **FC-040:** see *Hints*. Inside the gap, `/** */` is withheld in both modes and pinned.
- **FC-017:** see *Assertion adequacy*.
- **FC-015:** finding #1.

## Architecture findings

_None._ Finding #1 is a copy of one helper's body next to that helper, inside the run's own new code. It is fixed with one call and is not a structural cause.

## Hints

- **FC-040, outside the gaps, now verified in None mode.** Skeptic 03 left this unverified. This is the formatter's existing layout, not RH5111's, and lead decision 4 dropped it as a rare input class (a documentation comment inside an expression).
  - **What I ran:** `ReihitsuFormatter.FormatSyntaxTree` on `A[/** i */ 0]⏎= 1;` and `x =⏎F(/** j */ 1);`, from a scratch console app in `/tmp/aud5111/dm` that references the Release build.
  - **Parse mode** (the CLI's default `CSharpParseOptions`) gives `A[⏎  /** i */ 0] = 1;` and `x = F(⏎      /** j */ 1);`.
  - **None mode** gives `A[/** i */0] = 1;` and `x = F(/** j */1);`.
  - Each result is idempotent in its own mode, and no comment is lost.
  - **What changed:** the RH5111 fix now reaches this input. In an IDE project that parses with None, the fix result would differ from the CLI's. The lead may want to reconsider whether decision 4 still holds now that the mode dependency is confirmed. It is not a finding: nothing is dropped, it converges, and the class is rare.
- **Long summary lines.** The three changed summaries in `RH5111AssignmentsMustHaveProperLineBreaksConditionalAccessTests.cs` have one line each that is far longer than its neighbours ("…inside the target and outside the gaps around the `<c>=</c>`, does not withhold the"). This is cosmetic, and `scripts/format.sh` leaves it.

## Follow-up candidates

_None new._ The formatter follow-up in `00-lead.md` (decision 5) stands.
