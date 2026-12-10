Role: auditor
Commit: 8c98448601e85dc0f7205707cd6662122cf48541
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `8c98448601e85dc0f7205707cd6662122cf48541` is checked out, and the working tree is clean. `git ls-remote origin refs/heads/main` and `origin/main` both give `725726300134da0351f5ffe60769816387b2b7c8`. That commit is an ancestor of the head, merged as 3227e11. The merged main commit changes only the RH5114 provider and a run note, and neither touches a path RH5109 reaches.

The diff against the base matches handovers 01 to 08. It changes one production file (the RH5109 provider), the RH5109 analyzer tests, a new cost test, two layout-only formatter tests, RH5109.md, one phrase of pipeline.md (FMT-PIPE-035), the change doc, and the rule page. `scripts/lane-check.sh behavior-change` gives `confirmed`.

Fixtures were under `/tmp/aud5109/`. They were run with `scripts/apply-fix.sh RH5109`, under LF and CRLF, and with `scripts/format.sh` for comparison.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `documentation/rules/RH5109.md`, *How to fix it*; the same text in change doc `sdd/changes/2026-12/rh5109-fix-follows-formatter.md`, *What* (rule-page bullet) and *Visible output changes* 11 | – (check 10) | – | undecided output | **The page's condition misstates when the fix gives one line.** The page says: "When the parameters wrap only inside a single parameter, for example between its type and its name, the code fix removes that line break and keeps the list on one line instead." The real condition (RH5109-003) is different: once the formatter's joins are made, every parameter starts on one line and none spans lines. The two disagree in both directions; each case below was measured with `apply-fix.sh`, `fixed` under LF and CRLF.<br>(a) **Wrap inside one parameter, but the fix gives one parameter per line and keeps the line break.** This happens when the formatter does not join the break. Examples: `void N(int a, int b = 1 +⏎ 2, int c = 0)`, which is the spec's own RH5109-003 example `N`, and `void Str(int a, string b = @"x⏎y", int c = 0)`.<br>(b) **Wrap inside two parameters, and the fix still gives one line.** `void Two(int a = -⏎ 1, int b = 0, int c = -⏎ 1)` becomes `void Two(int a = -1, int b = 0, int c = -1)`.<br>**Why this is undecided.** Decision 6 records the new sentence as covered by answer 1A. The answer's reason fixes the behavior, not one text, and this text does not describe that behavior, so no answer decides it.<br>This finding reaches no compiled behavior, diagnostic, or rule metadata. | Ask the maintainer an output question on the page text, with a sentence that states the real condition. For example: "The code fix puts each parameter on its own line. When the only line breaks inside the parameters are ones formatting removes, for example between a parameter's type and its name, the code fix removes them and keeps the list on one line instead." The other option is to leave the page unchanged in this run, which the skeptic first proposed as a follow-up. Either way, align the change doc's *What* bullet and its case 11 with the outcome. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| **Comment or directive withholds the fix (RH5109-004).** Guard: `SyntaxNodeUtilities.LeadingAndInteriorContainsCommentOrDirective(parameterList)` | From `FullSpan.Start` to `Span.End` of the list: the leading trivia of `(`, every gap and every parameter's interior, and the leading trivia of `)`. Not the trailing trivia of `)`. | **Formatter counterpart:** `ReihitsuFormatter.FormatNodeInDocumentAsync` with the list as target. It rewrites every gap inside the target. It restores the trailing trivia of the last token unconditionally. It restores the leading trivia of `(` only where `(` does not start a line, and it keeps the whitespace in front of the target (FMT-PIPE-017). The trailing trivia of the token in front of `(` is outside the target.<br>**Rule counterparts:** the same predicate is used by RH5101 and RH5102. | Agrees. `void M // c⏎ (int a, int b,⏎ int c)`: the fix keeps the comment and the column of `(` (`/tmp/aud5109/c`). The new gaps inside a parameter are pinned by `VerifyCommentOrDirectiveInAGapTheFixWouldJoinInsideAParameterWithholdsTheFix`. | holds |
| **Tab withholding (SHARED-FIX-013).** Guard: `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart(root, text, GetParts(list))` | Each multi-line parameter span, from its line start when the parameter starts a line. Single-line parameters are skipped. | **Lines the layout-only mode moves.** The later lines of a multi-line part move by its shift (FMT-PIPE-035), and `HoldsTabInFrontOfMovingLine` classifies the lines that keep their column. A one-line part that starts a line, and the line of `)`, are laid out by the phases after the tab replacement (FMT-TAB-001). | Agrees. Both sides are pinned: the tab in front of a later line, in front of a one-line part, and between two tokens. The helper is shared with RH5101, RH5102, and RH53xx. | holds |
| **Unsupported shape withholds the fix (SHARED-FIX-010).** Guard: `ReihitsuFormatter.FindUnsupportedSyntax(parameterList)` | The parameter list node. | **Formatter counterpart:** the precheck inside `FormatNodeInDocumentAsync`, with the same node as target (FC-043). | Agrees, by the same node. `FixIsOfferedWhenTheMemberBodyHoldsADeclarationTheFormatterRefuses` pins locality. | holds |
| **Syntax error withholds the fix (SHARED-FIX-011).** Guard: `FormatsThroughFormatter => true`, which turns on `ReihitsuCodeFixProviderBase` line 130 | The whole syntax tree (`HasSyntaxErrors`). | **Formatter counterpart:** `FormatNodeInDocumentAsync` returns no output when `HasSyntaxErrors(syntaxTree)`. | Agrees: both read the same tree-wide predicate. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Layout of a wrapped parameter list (one line or one per line, the alignment) | The formatter's list rewriter and indentation phase. The fix's private text rebuild, the second owner on `main`, is deleted. `rg "ParameterListSyntax" src/Reihitsu.Analyzer.CodeFixes` finds RH5107 and RH5419 besides RH5109, and neither lays out a whole parameter list. | one owner |
| Parts of a parameter list | `GetParts` in the RH5109 provider only. `rg "Parameters\.Select\(.*\.Span\)" src` finds one hit. | one owner |
| Layout around parts and tab withholding | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` and `HoldsTabInFrontOfALineOfAPart`, used from 14 files under `src`. RH5109 reuses them with no private copy. | one owner |
| Fix All in document order | `src/Reihitsu.Analyzer.CodeFixes/Core/DocumentOrderFixAllProvider.cs`, reused as RH5102 uses it. | one owner |
| Syntax-error withholding | `ReihitsuCodeFixProviderBase.FormatsThroughFormatter` | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixPutsListsWrappedOnlyInsideAParameterOnOneLine` | The fix result is exactly the one-line list. It equals `Format(input)`, and formatting it changes nothing. | The wrap is kept, or the list is split. | `VerifyEachCodeFixWithEndOfLine` (exact text, iterative fix, Fix All), `Format`, `AssertFormattingChangesNothing`; LF and CRLF | adequate |
| `FixMakesFurtherJoinsInsideAParameterAndKeepsBothAttributeLists`, `FixJoinsALineBreakBehind…`, `FixJoinsAWrappedTypeArgumentList…`, `FixLaysOutTheCaseTypeListOfAUnion` | Each join is made, and the list goes onto one line. `[A] [B]` is kept. | A break is kept, or `[A, B]` is written. | Exact text, and formatter equality where the doc allows it; LF and CRLF | adequate |
| `FixKeepsTheCodeOfEachParameterAndMovesAParameterThatSpansLinesAsOnePiece`, `…ToTheRightAsOnePiece`, `…HangsFromAJoinedToken`, the two boundary tests, the two raw-string tests, the verbatim test | The later lines move by the shift, or by the anchor's shift. Code is kept. The boundary is tested at exactly the column of `void` and one column past it (FC-003). | A line keeps its column, or code is reformatted. | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine`; LF and CRLF | adequate |
| `FixKeepsABlankLineBehindTheCommaOfAParameter` / `FixRemovesABlankLineInAGapItJoinsInsideAParameter` | The blank line between parts is kept, and a blank line in a joined gap is removed. | The opposite of either. | Exact text; LF and CRLF | adequate |
| `NoFixIsOfferedInAFileWithASyntaxError` | The fix is offered without the error, and withheld with it, while the diagnostic stays. | A fix is offered with the error. | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` (checks both sides) | adequate |
| The three tab tests | Withheld before a moving later line. Offered for a tab in front of a one-line part, and for a tab between tokens. | Offered or withheld on the wrong side. | `VerifyNoCodeFixIsOffered` (diagnostic required by markup) / exact text | adequate |
| `VerifyCommentOrDirectiveInAGapTheFixWouldJoinInsideAParameterWithholdsTheFix` | Six trivia rows in a joined gap. Each is reported, and no fix is offered. | A fix is offered. | `VerifyNoCodeFixIsOffered`; LF only, which is sufficient for a trivia-kind guard | adequate |
| `FixAllLaysOutALambdaParameterListOnALineTheFixOfAnEarlierListMoves` | One Fix All iteration equals the single fixes applied in sequence (SHARED-FIX-002). | The lambda's parameters stay in column 30, which `BatchFixer` produced on `main`. | `VerifyFixAllInOneIterationWithEndOfLine`; LF and CRLF | adequate |
| `FixLaysOutTheParameterListOfEveryKindOfDeclaration`, `…LocalFunctionALambdaAndAnAnonymousMethod`, `FixKeepsAnOpeningParenthesisThatStartsALineOnItsLine` | Only the list changes. Tokens behind `)` stay, and `(` keeps its column. | Whole-member formatting leaks in. | Exact text; LF and CRLF | adequate |
| `ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters` | Cost grows linearly over 400 to 3200 parameters, and the result is exactly one per line. | A cost ratio above 20, where a quadratic cost gives about 64. | Ratio harness, with parsing and compilation done before measuring | adequate |
| `ParameterListWrappedOnlyInsideAParameterGoesOntoOneLine`, `ParameterListWithAParameterThatStillSpansLinesGetsOneParameterPerLine` | FMT-PIPE-035 shape bullet for a parameter-list target. | A wrong shape, or a second pass that changes the result. | Exact first pass and second pass; LF and CRLF | adequate |

## Failure classes dismissed
- **FC-001, FC-002, FC-005, FC-019, FC-020, FC-021:** traced under *Guard scope*. The guard covers comments, directives, and disabled text in every gap, and the new gaps inside a parameter are pinned.
- **FC-003:** both sides are pinned for the boundary column, the tab, and the shape (one line or one per line).
- **FC-004:** no trivia is moved. Any comment or directive in the list withholds the fix, and the trailing trivia of `)` and of the token in front of `(` stay (fixture `/tmp/aud5109/c`).
- **FC-006, FC-023, FC-024, FC-025, FC-036, FC-045:** the fix rewrites only whitespace in a parameter list. It renames nothing and reads no types. Fix results compiled (`apply-fix.sh` reports no `invalid-result`).
- **FC-007:** every new fix test runs the verifier's iterative check. Every `apply-fix.sh` run gave `fixed` with no `not-converged`.
- **FC-008:** traced by the Fix All test, which now uses `DocumentOrderFixAllProvider`.
- **FC-009:** the registration guards mirror the formatter's refusals: syntax error, unsupported shape, and trivia. A reported list always changes, because it is split or joined.
- **FC-010, FC-011, FC-012:** no formatter phase changes, and the layout-only tests check a second pass.
- **FC-013, FC-014:** the analyzer is unchanged. The fix results match `format.sh` for a leading-comma list (`/tmp/aud5109/d`) and for the issue's `K.⏎V` (`/tmp/aud5109/g`). Where they differ — a kept part's code, or `[A] [B]` — RH5109-003 decides it.
- **FC-015, FC-016:** see *Policy ownership*. Every parent is checked: the fix results of method, constructor, operator, delegate, local function, lambda (static, attributed, with a return type, async, as an argument), anonymous method, record, record struct, primary constructor, and union.
- **FC-017, FC-033, FC-035:** the tests were written before the change and failed on it (35 failing results in 05). The assertions check exact text under LF and CRLF.
- **FC-018:** no rename.
- **FC-022:** the raw-string and verbatim tests are pinned. `apply-fix.sh` keeps `y"` in column 0 for a verbatim default.
- **FC-026, FC-029:** no token re-resolution, and no key/value layout.
- **FC-027:** a nested parameter list inside a parameter does not compile (CS1736). Multi-line forms are covered.
- **FC-028:** only `FormatNodeInDocumentAsync` is used.
- **FC-030:** only the list is formatted. `VerifyFixDoesNotReformatMemberBody` pins it, and so does `P(...) { }` kept on one line in `/tmp/aud5109/d`.
- **FC-031:** the provider summaries, the guard comment, and the changed test summaries describe the new code.
- **FC-032:** the build and test results come from b87a868. The merge after it touches only RH5114.
- **FC-034:** the issue's P and Q, and its other shapes (`int⏎a`, `a =⏎1`, `nameof(K⏎)`, `K.⏎V`), are tested or measured as written.
- **FC-037:** not a text-only claim.
- **FC-038 to FC-042:** the run declares no shape. `FindUnsupportedSyntax` is the precheck itself, not a duplicate guard. FC-043 is under *Guard scope*.
- **FC-044:** no guard models a computed result. The tab guard is the shared cheap check.
- **FC-046:** the list length is covered by the cost test. A default value nested in 400 parentheses runs in about 5 s for the whole `apply-fix.sh` run, LF and CRLF, with no stack failure (`/tmp/aud5109/f`). The cost of Fix All per document is that of `DocumentOrderFixAllProvider` and of `FormatNodeInDocumentAsync`, which RH5102 already uses. Each fix does work proportional to the document, as the old text fix also did through `DetectEndOfLine`, so the mechanism adds no new quadratic path.

## Architecture findings
_None._ The change removes the second owner of the parameter-list layout: the fix's text rebuild. It adds no prediction.

## Hints
- The new cost test copies about 250 lines of the ratio-measuring harness from `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests`. `TargetAttributePlacementCodeFixProviderBaseCostTests` has the same pattern. This follows the existing precedent, and it is test-only.
- The RH5102 rule-page follow-up in `00-lead.md` should not copy the RH5109 sentence of finding #1. The same misstatement would hold for argument lists, where `M(x, x +⏎ 2, 3)` is wrapped only inside one argument and still gets one argument per line.

## Follow-up candidates
- Extract the cost-ratio measuring harness shared by the three `*CostTests` classes in `tests/Reihitsu.Analyzer.Test` into one test base. Structural cause: one measurement policy (cheapest sample, processor and wall-clock ratio, round limits) is stated in three test classes.
