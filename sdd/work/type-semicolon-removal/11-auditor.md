Role: auditor
Commit: 5f24d1afdd83c82b29e40b11226dbe248b6c2595
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: 5f24d1afdd83c82b29e40b11226dbe248b6c2595. The checkout is at this commit and the tree is clean.
- Base: `origin/main` 6c62eb8a0dea9f18f2c62f8620058457f95d0642, the same as `git ls-remote`, and an ancestor of the head.
- Full audit.
- The diff matches the handovers 01–10:
  - production: the new `DeclarationClosingBraceSemicolonRemovalTransform`, the phase order, `CreateSemicolonToken`, the Core predicate `HasMeaningfulTriviaInFrontOfSemicolon`, and the RH5110 and RH5404 withholding;
  - specs and change doc;
  - tests.
- `scripts/lane-check.sh behavior-change`: confirmed.

Evidence:
- Whole-document fixtures, LF and CRLF, formatted with `scripts/format.sh --force`. 24 pairs compare the input with the same input written without the `;`. Another 20 put content in front of an own-line `;` with code or a comment behind it. Second passes changed 0 files. `scripts/compile-fixture.sh` compiled all 20 of the second set.
- `scripts/apply-fix.sh` for RH5110, RH5404, and RH7101.
- Fixtures are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/aud/`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `DeclarationClosingBraceSemicolonRemovalTransform.BuildRemainingTrivia`, the `else if (firstBehindIndex < 0 && lastContent.GetStructure() is DirectiveTriviaSyntax … EndOfFileToken)` branch and `RemoveEndingLineBreak`. Pinned by `EmptyTypeDeclarationTrailingSemicolonTests.DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`, `…DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`, and `DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` (class `D`) | FC-015, FC-012 | – | PR-introduced | When a directive stands directly in front of a `;` that ends the file, the transform removes the line break that ends the directive. This breaks two unchanged requirements:<br>• FMT-CLEAN-005: a file without a final line break must give the same output as the same file with one.<br>• FMT-CLEAN-007: a file ending in a directive keeps the line break that ends it.<br>Counterexample (`scripts/format.sh`):<br>• `class A⏎{⏎}⏎#if X⏎#endif⏎;` with no final line break gives `…#endif` with no line break.<br>• The same file with a final line break (`…;⏎`) gives `…#endif⏎`.<br>• The code without the `;` (`…#endif⏎`) gives `…#endif⏎`, which is main's output. Answer 10 in `00-lead.md` says the output equals main's output for the same code without the `;`.<br>Failing members: the last trivia in front of the `;` is any directive (`#endif` closing a group with or without disabled text, `#pragma`, `#nullable`), and the `;` ends the file with nothing or only whitespace behind it.<br>Members that hold: a `;` followed by a line break; a `//`, `/* */`, or `///` comment in front. The three tests pin the failing output. | Delete the branch and `RemoveEndingLineBreak`. The general path already keeps `#endif⏎`, which is stable and matches the case with a final line break. FMT-STRUCT-031 then says that a directive keeps the line break that ends its line. The three tests expect the directive's final line break. FMT-CLEAN-007 already demands that output, so nothing reaches the maintainer. |
| 2 | medium | `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` (Core), used by the RH5110 fix | FC-002, FC-001, FC-015 | – | PR-introduced | The predicate checks only `SemicolonToken.IsKind(SemicolonToken)`. It lacks the qualifier "behind its closing brace", which RH5110-005 states and which the transform's `IsSemicolonBehindClosingBrace` checks (`IsPresentCloseBrace`).<br>Effect: a declaration without a body (no braces) is withheld when a comment, directive, or disabled text stands in its `;`'s leading trivia.<br>`scripts/apply-fix.sh RH5110`, no fix offered under LF and CRLF:<br>• `class C<T> where T : class⏎// c⏎;`<br>• `record R<T>(T A) where T : class⏎#if X⏎#endif⏎;`<br>`class C<T> where T : class⏎;` is fixed. The formatter formats the first two inputs (no unsupported shape), so on main the fix was offered there. RH5110-003 is not met.<br>Failing members: every declaration without a body that can carry a constraint clause (class, struct, interface, record, record struct, union), with a `//` or `/* */` comment on its own line, a directive, or disabled text in front of the `;`.<br>Members that hold: braced declarations with trivia in the gap (correctly withheld); braced declarations with only whitespace in the gap; a declaration without a body and no such trivia.<br>RH5404 is not reached: its analyzer skips a type declaration that has a `;`, and an enum always has braces. | Add the present-closing-brace condition to the Core predicate. Better, give "the declaration's own `;` behind its closing brace" one owner in Core, which the transform also uses. Add an RH5110 test of the case without a body (the other side, FC-003), and a Core test of the predicate on both sides. |
| 3 | medium | FMT-STRUCT-031, the *What goes with it* bullet (`sdd/specs/formatter/structural-transforms.md`, same text in the change doc's *What*); `BuildRemainingTrivia`'s `SingleLineCommentTrivia` branch; the FMT-STRUCT-031 tests | FC-002, FC-003, FC-017 | – | same requirement | The bullet says two things:<br>• the line break that ends a directive's line or a single-line comment goes with the semicolon;<br>• what stood behind the semicolon on its line follows that comment or directive.<br>Read literally, that gives:<br>• `}⏎// c⏎; class D { … }` → `// c class D …`. Class `D` is commented out, which breaks FMT-PIPE-003.<br>• `#warning w⏎; class D` → `#warning w class D`, which changes the warning text.<br>• `#pragma warning disable CS0169⏎; // c` → `#pragma … // c`.<br>The code does the safe thing and keeps the line. Outputs: `// c⏎class D`, `#warning w⏎class D`, `#pragma …⏎// c`. All 20 fixtures g1–g20 compile and are stable. So the spec text and the code disagree for this whole class:<br>• in front of the `;`: a `//` comment, a `///` comment, a directive, or disabled text;<br>• behind the `;` on its line: code, a `/* */` comment, or a `//` comment.<br>No test has content behind an own-line `;` that follows a comment or directive. The branch that keeps a `//` comment's line break, the only thing between this input and a meaning change, is tested only at end of file (`CommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`). | Spec author: restate the bullet. A comment's or directive's line break stays when code or a comment stood behind the semicolon on its line; a directive keeps its line (answer 9: directives keep their lines). Test implementer: add tests for `// c⏎; class D`, `// c⏎; /* d */ class D`, and a directive followed by `; // c`. Their outputs follow from FMT-PIPE-003 and answer 9. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Withhold RH5110 or RH5404 when trivia lies in front of the formatted declaration's own `;` | `CloseBraceToken.TrailingTrivia` and `SemicolonToken.LeadingTrivia` of the formatted declaration, plus `SemicolonToken` present | The transform's pending trivia, which is not empty only when that same gap holds non-whitespace trivia (`BuildRemainingTrivia` / `CountTrailingTrivia`), and `IsSemicolonBehindClosingBrace`, which also requires a present `}` | The gap span agrees, and the predicate covers every input that leaves pending trivia. The qualifier "behind its closing brace" is missing | finding #2 |
| Is this the `;` behind a declaration's closing brace | `token.Parent` is a `BaseTypeDeclarationSyntax` or `NamespaceDeclarationSyntax`, the token is its `SemicolonToken`, and its `CloseBraceToken` is present and not missing | RH5404 analyzer skip (a `TypeDeclarationSyntax` with a `;`), a different decision; the Core predicate (#2) | Agrees with FMT-STRUCT-031's kinds and conditions | ok |
| Keep a `//` comment's line break when code or a comment follows the `;` | The last non-whitespace trivia in front of the `;`, and the first non-whitespace trivia behind it | The lexer rule that `//` runs to the end of its line | Code agrees; the spec text does not | finding #3 |
| A `;` that ends the file takes a directive's line break along | The last content is a directive, the next token is `EndOfFileToken`, and nothing is behind the `;` | FMT-CLEAN-005 (final line break independent of the input), FMT-CLEAN-007 (a directive keeps its line break) in `CleanupPhase` | Disagrees | finding #1 |
| Trailing versus leading split of the remaining trivia | Trivia kinds up to the first `EndOfLineTrivia` | Roslyn lexer's trailing-trivia rule (documentation comments and directives never trail) | Agrees; documentation mode is carried by the kinds (`/** */` as `MultiLineCommentTrivia` under None) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The declaration's own `;` behind its closing brace | `DeclarationClosingBraceSemicolonRemovalTransform.IsSemicolonBehindClosingBrace` (private, checks the brace); `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` (`SemicolonToken.IsKind` only). `rg "SemicolonToken" src/Reihitsu.Formatter` finds no other owner (`EmptyTypeDeclarationSemicolonTransform.CreateSemicolonToken` builds a token) | two owners that drift: finding #2 |
| A gap between the brace and the `;` holds trivia | `HasMeaningfulTriviaInFrontOfSemicolon`, called by `HasMeaningfulBodyTrivia` (SHARED-EMPTY-005), RH5110, and RH5404 | one owner |
| The file's final line break | `CleanupPhase` (FMT-CLEAN-005/007); `BuildRemainingTrivia`'s end-of-file directive branch | two owners that disagree: finding #1 |
| Trailing versus leading trivia as a parse gives it | `DeclarationClosingBraceSemicolonRemovalTransform.CountTrailingTrivia` only. `rg "static .*(Split\|Trailing).*\(.*Trivia"` finds no equivalent helper (`UsingTrailingTriviaBuilder`, `BlockWrapTriviaUtilities` decide other things) | one owner |
| Write-back of a node-level target whose last token was removed | `ReihitsuFormatter.WriteBackTrailingTrivia`, unchanged from main (the run's special case was deleted) | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationClosingBraceSemicolonRemovalTests` (32 tests) | Exact output of FMT-STRUCT-031 per cell, stable on a second pass and per phase | Any `;` left in place, a moved comment, a blank-line difference, or a CRLF drift | `AssertRuleResult`: LF and CRLF, second pass, `PhaseStabilityCheck` | adequate, apart from the cells of #3 that are missing and the end-of-file directive values that #1 calls wrong |
| `EmptyTypeDeclarationTrailingSemicolonTests` (changed) | Empty types with trivia in the gap convert; exact output | Braces kept, `;` kept, or trivia lost | `AssertRuleResult` (stronger than the removed whitespace-stripped helper) | adequate. Two expected values pin #1 |
| `StructuralTransformRequirementTests.EmptyTypeBodyWithCommentOrDirectiveInsideKeepsItsBraces`, `CommentBetweenClosingBraceAndSemicolonDoesNotKeepTheBraces` | FMT-STRUCT-018 examples | Braces converted, or `Behind` kept | `AssertRuleResult` | adequate |
| `ReihitsuFormatterNodeClosingBraceSemicolonTests` (4) | Node-level result equals whole-document formatting where FMT-STRUCT-031 decides it | Kept `;`, lost comment or blank line, second-pass change | `FormatNodeInDocumentAsync` twice plus `FormatNode`, LF and CRLF | adequate (FC-028) |
| RH5110 offered side (`VerifyFixRemoves…`, `VerifySpecificationExampleOfComment…IsFixed`) | Fix output equals formatter output; converges; Fix All | Kept `;` or a different layout | `VerifyCodeFixWithEndOfLine` (iterative, Fix All, one pass, LF and CRLF) | adequate |
| RH5110-005 and RH5404-004 withheld side (`Verify…ReportedWithoutCodeFix`, `VerifyNoCodeFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon`) | Reported, no action registered | Any registered action | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate for the braced side. The case without a body is missing (#2) |
| RH5404 offered side and `VerifyFixAllRemovesTheSemicolonBehindOneLineEnums` | Fix output; Fix All on two enums | Kept `;`; Fix All divergence | `VerifyCodeFixWithEndOfLine` / `Verify` | adequate |
| `RH5412…FormatterTests.VerifyFormatterFixesEmptyClassWithCommentBetweenClosingBraceAndSemicolon` | Formatter output clears RH5412 (FC-013) | Diagnostic remaining after formatting | `VerifyFormatter` | adequate |

## Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020, FC-021: traced. The 24-pair oracle (output with `;` = output without it) holds for every trivia kind on each side of the removed token: `//`, `/* */` including multi-line, `/** */`, `///`, `#if`/`#endif`, `#pragma`, `#nullable`, `#if false` with disabled text, and `#if !X`/`#else`. It holds on the line of the `;` and on a line of its own. The two cells where it differs are #3 (code safe, spec text wrong) and #1. `#region` in the gap is refused by FMT-UNSUP-023 on the input.
- FC-006, FC-022–FC-025, FC-029, FC-036: the change removes a token that declares nothing. No literal, identifier, expression body, modifier, or key/value layout is rewritten.
- FC-007, FC-008, FC-009: `apply-fix.sh` RH5404 (q1–q4) and RH7101 (s1, s2) converge in one iteration. Fix All goes through `RegisterCodeFixesAsync`, so the withholding holds there.
- FC-010, FC-033: every fixture ran under LF and CRLF, and second passes changed 0 of 48 and 0 of 20 files.
- FC-011: the rewriter is single-pass with no loop.
- FC-012: blank-line and line-break phases after the transform give the semicolon-free output in every fixture.
- FC-013, FC-014: no rule reports the formatter's new output. RH5030 covers statements only; RH5020 is satisfied by the kept blank line. A rule that reports the `;` is already a follow-up candidate.
- FC-016, FC-027: all callers of the node-level entry points in `Reihitsu.Analyzer.CodeFixes` were checked. Only RH5110 and RH5404 format a node whose last token can be such a `;`. The empty-type fixes convert before formatting. `FormatNodeInDocumentWithContextAsync` (RH7101, chains, RH5111, RH3208) writes back only its target, and RH7101 next to a removed `;` was checked (s1, s2). Parents checked: compilation unit, block and file-scoped namespace, nested type, top-level statements, an `#if` group. A `;` behind a nested type inside the target is removed (FC-030, accepted by the change doc).
- FC-026: identity-based token checks; two `};` on one line are tested.
- FC-028: node-level tests; the class undecided at node level is withheld at every caller (decision 7). A direct `FormatNode` call on such a node drops the pending trivia, which no caller reaches (decision 11).
- FC-031: the summaries of `StructuralTransformPhase`, `EmptyTypeDeclarationSemicolonTransform.CreateSemicolonToken`, the transform, and the RH5110 and RH5404 comments describe the new code.
- FC-032, FC-035: the expected values are semicolon-free formatter outputs from a scratch run, not taken from patched code (04).
- FC-034: the tests reproduce the issue's own shapes (own-line `;`, comment in the gap).
- FC-037: no comment-only proof was claimed.
- FC-038: no fixture output was refused on the second pass.
- FC-039–FC-043: no shape is declared unsupported.
- FC-040: documentation-mode rows are tested. The withholding predicate is true in every mode, because the trivia sits in the brace's trailing or the `;`'s leading trivia either way.
- FC-044: `CountTrailingTrivia` mirrors the lexer's trailing rule only through trivia kinds, which the parser already assigns by documentation mode. It is not a model of a computed result.

## Architecture findings
- #1: the structural transform decides the file's final line break for one shape, a decision that `CleanupPhase` owns under FMT-CLEAN-005/007. Two components own one decision. Deleting the branch removes the second owner.
- #2: "the declaration's own `;` behind its closing brace" is stated twice, in the transform's private `IsSemicolonBehindClosingBrace` and in the Core predicate, and the two have already drifted. Input: `class C<T> where T : class⏎// c⏎;` (RH5110 withheld, transform does not touch the `;`).

## Hints
- `apply-fix.sh RH5404` on `enum E { A }   ;   // c` writes `}   // c`, and on `enum E { A, B }; /** c */` writes `} /** c */`. The `;`'s document trailing trivia is written back verbatim (FMT-PIPE-010). Main gave `};   // c` and `}; /** c */`, so this is not new.
- `}⏎;// c` formats to `}// c`, with no space in front of the comment. The semicolon-free input formats the same, so this is pre-existing formatter behavior. I did not check whether a spacing rule reports it.
- The new public Core member `HasMeaningfulTriviaInFrontOfSemicolon` has no direct test in `Reihitsu.Core.Test`; its consumers' tests cover it. Finding #2's suggested change adds one.

## Follow-up candidates
_None._ The candidates already in `00-lead.md` stand.
