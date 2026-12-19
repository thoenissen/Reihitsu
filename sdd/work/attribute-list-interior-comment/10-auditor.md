Role: auditor
Commit: e04dba8324f1e0753366b667a0b5fabe2522f773
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. `02`, `03`, and `04` name the two removed conditions from a scratch copy. I did not use that copy. I audited the tree at the head SHA.

## Scope

- Full audit of head e04dba8 against base `origin/main` 17c411a928221f8671cfaf880009af6f83cd2f82.
- State checks:
  - `git rev-parse HEAD` gives e04dba8.
  - `git ls-remote origin refs/heads/main` gives 17c411a.
  - `git merge-base --is-ancestor 17c411a HEAD` holds.
  - The working tree is clean.
  - `git diff 17c411a..HEAD -- src` is the two files `07-implementer.md` names: 2 files, removals only, plus comments.
- `scripts/lane-check.sh behavior-change` says: `confirmed — claimed behavior-change, diff needs behavior-change`.
- I made no `scripts/build.sh` or `scripts/test.sh` run, so the timing log has no entry of mine. I trust the cleaner's Release build and the focused runs of roles 05 and 07.
- Fixtures are in `/tmp/au2063/`, outside the repository. All of them compile (`scripts/compile-fixture.sh`).

**Open check from `00-lead.md` (change doc, section 6): confirmed by a run.** Input `/tmp/au2063/orig/Su.cs` is `[A /* c */, B] struct S;` and `[A /* c */, B] union U(int, string);`.
- `apply-fix.sh --diagnostics-only RH5507`: 2 diagnostics on the input, 0 on the `format.sh` output.
- `--diagnostics-only RH5508`: 2 diagnostics on the input, 2 on the output.
- `apply-fix.sh RH5508` on the output: `no-fix-offered`, under LF and CRLF.
- The `format.sh` output is `[A /* c */, B]⏎struct S;` and `[A /* c */, B]⏎union U(int, string);`, as section 6 states.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/AttributeListInteriorTriviaPlacementTests.cs`, `AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` | FC-017 (and FC-020 for the cell it is meant to cover) | – | same requirement | **What the test checks:** only that some output line, trimmed, equals `] int a)`, plus `AssertSecondPassIsStable`.<br>**What it misses:** `FormatterPass` does not check that trivia is kept. The test stays green if the join drops or moves `#if DEBUG`, the disabled text `, B`, or `#endif`. FMT-BREAK-069 requires that this trivia "stays between the same two tokens".<br>**Why it matters:** it is the only formatter test of the joining direction (`CollapseTokenToSameLine`) with a directive between the brackets. The declaration direction with a directive is pinned exactly (`O` in the first example; `M2`, `M4`, and `M5` in `DirectivesAndDisabledTextBetweenTheBracketsDoNotChangeThePlacement`).<br>**Today's output:** green and correct. `format.sh` on the same input (`/tmp/au2063/orig/Par.cs`, `M3`) gives `    void M3([A⏎#if DEBUG⏎        , B⏎#endif⏎             ] int a)`, unchanged on a second pass. | Assert the exact output with `AssertRuleResult`. The `]` column is the one the run's other parameter cases already pin: one column right of the `[`, as in `P` of `RH5523…FormatterTests.VerifyFormatterJoinsAParameterOntoTheLineOfAListWithACommentBetweenItsBrackets`. At the least, also assert the `#if DEBUG`, `, B`, and `#endif` lines in place. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Formatter: whether to place a list (`AttributeTargetFormattingRewriter.TryApplyPlacementToList`) | **Inspects:** the token behind the list (`TryGetTokenAfterAttributeList`), and the line of the list's `]` (`GetLineSpan().EndLinePosition`) against the line of that token. Nothing between the brackets any more.<br>**Gap trivia:** decided by the helpers. `MoveTokenToNewLine` prepends a line break to the token. `CollapseTokenToSameLine` refuses unjoinable trivia in `]`'s trailing trivia and the token's leading trivia. | Analyzer `TargetAttributePlacementAnalyzerBase.OnAttributeList`: the same `]` line against the next token's line, and `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(CloseBracketToken, tokenAfter)` on the gap | Both decide on the line of the `]`, and neither reads the interior. A list that interior trivia keeps over several lines is judged by the `]` line on both sides. Checked on `/tmp/au2063/in` (P3, P4, M3, M4, M5, M6, lambda, S, U): the formatter's output is clean for all 15 placement rules, LF and CRLF, and a second pass changes nothing. | holds |
| Fix: whether to offer the placement fix (`TryGetFixableAttributeList`) | `]` trailing trivia plus `tokenAfter` leading trivia, through `WouldJoinAcrossUnjoinableTrivia` | **Analyzer:** `isBlockedByGapTrivia`, the same call on the same tokens.<br>**Rewrite:** `PlaceAttributeListAsync` replaces exactly `]`'s trailing trivia and `tokenAfter`'s leading trivia. | The guard span equals the rewrite span and the analyzer's span. Interior trivia lies in `]`'s leading trivia or earlier, which the rewrite never touches (FC-001 dismissed). | holds |
| Interior guards kept for list shape (`AttributeListShapeUtilities.cs:102`, `TargetAttributeListShapeCodeFixProviderBase.cs:87,242`, `AttributeTargetUtilities.cs:210` group form) | `InteriorContainsCommentOrDirective(attributeList)` | FMT-STRUCT-028, SHARED-ATTR-019, SHARED-ATTR-020 | These rewrite the inside of the list, so the interior span is the right span. They are unchanged. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Placement of an attribute list (separate line or joined) | **Formatter:** `AttributeTargetFormattingRewriter.TryApplyPlacementToList`, the only call site (`rg -n TryApplyPlacementToList src/Reihitsu.Formatter`). The mode comes from `AttributeTargetFormattingShared.ResolvePlacementMode`.<br>**Analyzer:** `TargetAttributePlacementAnalyzerBase.OnAttributeList`.<br>**Fix:** `TargetAttributePlacementCodeFixProviderBase.TryGetFixableAttributeList` / `PlaceAttributeListAsync`, the only placement fix base. | These owners existed before the run and are defined by SHARED-DIAG-010 and SHARED-ATTR-004. The diff removes the one asymmetric condition (the interior skip, present in the formatter and the fix but not in the analyzer). No new owner. |
| "Comment or directive between two tokens of a node" | `SyntaxNodeUtilities.InteriorContainsCommentOrDirective` in `Reihitsu.Core`, the only definition. The callers are listed by `rg -n "InteriorContainsCommentOrDirective" src`. | One owner. |
| Blank line, directive, or own-line comment between brackets (RH5401-004, RH5419-004) | `AttributeListCodeFixUtilities.HoldsBlankLineDirectiveDisabledTextOrOwnLineCommentBetweenBrackets` | A different policy: it protects the blank-line comparison and is untouched. Its reason does not rest on the removed placement skip. `apply-fix.sh RH5401` on `/tmp/au2063/fb` still withholds the fix for `V` (a directive between the brackets) and fixes `U` (a `//` comment with code in front of it). Holds. |
| Formatter-based fixes RH5412–RH5416 and RH5418 (`00-lead.md` row 11) | All six derive from `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`. They override only `DiagnosticId`, `Analyzer`, `CodeFixTitle`, `DeclarationKind`, and `MinimumLanguageVersion`. | One call site. One test for RH5412 is adequate. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `AttributeListInteriorTriviaPlacementTests`: every `AssertRuleResult` test (spec examples 1–3, target colon, accessor, directive-only field, type parameter / indexer, the three documentation-comment tests over their documentation modes, directives and disabled text, two lists, further owners, block comment behind `]`) | Exact output from FMT-BREAK-069, FMT-BREAK-027, and FMT-BREAK-064, under LF and CRLF, with a stable second pass and no phase changing the output when run alone | Any changed byte, a second pass that differs, or a phase that is not a fixed point | `AssertRuleResult` | adequate |
| `AParametersListWithADirectiveBetweenItsBracketsIsJoinedOntoTheParametersLine` | Join of the parameter onto the `]` line, with the directive and disabled text between the brackets kept | A lost or moved `#if`, `, B`, or `#endif` | `FormatWithPipeline` with a single-line predicate, plus `AssertSecondPassIsStable` | weak (finding 1) |
| `TriviaBehindAParametersListWithACommentBetweenItsBracketsKeepsTheLineBreak` (block, line, directive) | The line break behind gap trivia is kept (FC-001, FC-019) | A join across the comment or directive | `AssertLineBreakIsKept`, which checks the line pair under LF and CRLF, plus stability | adequate for its invariant |
| `AFieldWithACommentBetweenItsListsBracketsIsRefused`, `AnEventFieldWithACommentBetweenItsListsBracketsIsRefused` | FMT-UNSUP-004 still refuses the input | The input is formatted | `AssertUnsupported` with the shape text | adequate |
| 15 `RH55xx…VerifyCodeFixKeepsACommentBetweenTheListsBrackets`, `RH5505…VerifyCodeFixKeepsADirectiveBetweenTheListsBrackets`, `RH5513…InsideTheArgumentList`, `RH5527…BehindTheTargetsColon` | Fix offered, exact result, comment kept | No fix, a different result, or more than one iteration | `VerifyCodeFixWithEndOfLine` (iterative verifier, LF and CRLF) | adequate |
| `RH5513/RH5523 SpecificationExample…`, `RH5513…VerifyFixAllPlacesTwoListsWith…` | Single fixes and Fix All in one iteration (FC-007, FC-008) | Fix All needs a second iteration, or a different result | `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `RH5513…VerifyCodeFixKeepsADelimitedDocumentationCommentBetweenTheListsBrackets` | FC-040 under `DocumentationMode` Parse and None | The fix is withheld or the comment moves in one mode | `Verify` with a parse-options transform | adequate |
| `RH5513…VerifyACommentBehindAListWithACommentBetweenItsBracketsKeepsTheListUnreported`, seven `NoFixIsOfferedWhen…MissingItsClosingBrace` | No diagnostic, or no fix (SHARED-ATTR-005, SHARED-ATTR-012) | A diagnostic or a fix appears | `Verify`, `VerifyNoCodeFixIsOfferedWhileAnEnclosingBraceIsMissing` | adequate |
| 5 analyzer-side `…FormatterTests` (RH5501, RH5503, RH5513, RH5523, RH5530) | Formatter output is exact, and the rule is clean on it (FC-013) | A diagnostic on the output, or a different output | `VerifyFormatter(source, fixed[, diagnostics])` | adequate |
| RH5401 (2), RH5419, RH5408, RH5412, RH5111, `UnionDeclarationStructuralTests` (changed expected values) | Exact result of a formatter-based fix or of the formatter | Any changed byte | `VerifyCodeFixWithEndOfLine`, `Verify`, `AssertRuleResult` | adequate |

## Visible output is decided (check 10)

- **Placement fixes offered:** answer A and row 2 (rare shape).
- **Formatter placement:** answer A.
- **RH5401, RH5419, RH5408, RH5412, and RH5111 results:** rows 6 and 10, the answered pattern.
- **Union / struct result:** row 10.
- **File attribute lists:** the unchanged FMT-BREAK-064 and row 8.
- **`RH5513…DocumentationCommentInFrontOfList`:** retagged only; its expected value is unchanged.
- **Rule pages:** none changed. `rg` over `documentation/rules/RH55*.md` finds no page that states the withheld fix.
- Nothing undecided.

## Failure classes dismissed

- **FC-002:** "between its brackets" is the span of the removed predicate (`InteriorContainsCommentOrDirective`). No qualifier is left to encode, because the decision no longer reads the interior.
- **FC-003:** both sides of the boundary are pinned: a comment in front of `[` or behind `]` (`Q`, `R`, block comment behind `]`, the three gap cells) and a comment between the brackets.
- **FC-004, FC-005, FC-019, FC-020, FC-021:** the rewrite touches only `]`'s trailing trivia and the next token's leading trivia, in the formatter and in the fix. Interior comments, directives (`#pragma`, `#if false`, `#if !DEBUG … #else`), and disabled text are checked by exact tests in the declaration direction. In the joining direction only weakly (finding 1). My fixtures P3, P4, M3, and M4 keep every trivia piece.
- **FC-006, FC-022–FC-026, FC-029, FC-036, FC-045:** no tokens, literals, names, or types are rewritten.
- **FC-007, FC-008, FC-009:**
  - `apply-fix.sh RH5513` on `/tmp/au2063/sep` (two members sharing a line, a `//` interior, a directive interior): `fixed`, 3 iterations, 0 not-converged, LF and CRLF.
  - RH5523, RH5530, and RH5507 on `/tmp/au2063/orig`: `fixed`, converged.
  - The fix is offered only where the analyzer reports and the gap guard allows it, so it always changes the document.
- **FC-010, FC-011, FC-012:**
  - A second `format.sh` pass on `/tmp/au2063/in` changes 0 of 3 files.
  - `ApplyPlacement` reports a change only on `ReferenceEquals` inequality. After a move, the `]` line differs from the token's line, so the loop ends.
  - FMT-BREAK-068's joins inside the brackets refuse across the comment (M4 keeps `/* c */⏎]`) and join where nothing is between (M5). Placement reads the `]` line either way, with no oscillation.
- **FC-013:** all 15 placement rules give 0 diagnostics on the formatted fixtures, LF and CRLF. On inputs the analyzer does not report, such as the one-line non-auto property `P1`, the formatter's layout is intended (P11).
- **FC-014, FC-018:** no new rule and no rename.
- **FC-015, FC-016:** see *Policy ownership*. Every owner reaches the one call site, and both modes are covered (declaration, parameter / type parameter / lambda, accessor pass, compilation unit).
- **FC-017:** see finding 1.
- **FC-027:** owners from `AttributeTargetUtilities.GetAttributeLists`. Multi-line lists (a `//` interior) and nested owners (local function, lambda in an initializer) are covered by the tests and by the skeptic's fixtures.
- **FC-028:** the node-level paths are reached through `FormatNodeInDocumentAsync` / `…WithContextAsync` in the RH5401, RH5419, RH5408, RH5412, and RH5111 fix tests. My `/tmp/au2063/fb` run, with `//` and directive interiors: RH5408, RH5412, and RH5111 `fixed`, converged. RH5401 withholds the directive case under RH5401-004, unchanged.
- **FC-030:** the placement fix rewrites only the gap.
- **FC-031:** both changed method comments (the `TryApplyPlacementToList` summary, the gap comment in `TryGetFixableAttributeList`) describe the new code. `rg` finds no other comment in `src` that states the removed skip.
- **FC-032:** no result gathered before 0244d4d is relied on. The diagnostics and fix runs above are on e04dba8.
- **FC-033, FC-034:** the issue's own input (`public int Value { [System.Obsolete /* c */] get; set; }`) is a test (`RH5530…FormatterTests`), under LF and CRLF.
- **FC-035:** per `05`, the expected values come from the spec text, not from the scratch copy. My runs on the head agree with them.
- **FC-037:** not a text-only change.
- **FC-038:** the placement writes only a line break or a space into a gap that holds no trivia. No FMT-UNSUP shape is produced; a second pass is never refused (fixtures above).
- **FC-039–FC-043:** no shape is declared and the precheck is unchanged. The FMT-UNSUP-004 cell (field or event field) is pinned as refused.
- **FC-040:** covered for Parse, Diagnose, and None.
- **FC-044:** no `#if` is modelled. Disabled text stays as written (M6).
- **FC-046:** the change removes a check and adds no walk.
- **Matrices that do not apply** (no new removal or picking): *Picking the last element*, *Converted type*, *Cost*, *Anchor token*, *Directive in an ordering move*, *Elastic trivia*, *Tab width*.

## Architecture findings
_None._ The formatter, the analyzer, and the fix decide placement on the same `]` line and the same gap, and the change removes the one asymmetric condition between them.

## Hints
_None._

## Follow-up candidates
_None new._ The two candidates in `00-lead.md` stand: the space lost behind `[/* c */`, and the unsplit `[A /* c */, B]`. Both are rare shapes with no corpus hit and no damage.
