Role: auditor
Commit: d40b0e2f280492ad68dc170c4901a136f72cebe1
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head: d40b0e2f280492ad68dc170c4901a136f72cebe1. The checkout is at this commit and the tree is clean.
- Base: `origin/main` 6c62eb8a0dea9f18f2c62f8620058457f95d0642, the SHA in the prompt, and an ancestor of the head.
- Repair delta against 5f24d1afdd83c82b29e40b11226dbe248b6c2595 (audit `11-auditor.md`).
- The repair diff matches handovers 12–16:
  - spec: FMT-STRUCT-031 bullets, `Why:`, `Uses`, two examples; the change doc's *What* bullet;
  - production: the Core owner `IsSemicolonBehindClosingBrace`, the transform's end-of-file branch deleted, its `//` branch reworked, comment-only edits in RH5110 and RH5404;
  - tests: Core, RH5110, formatter.
- The scope did not grow: no surface outside the first audit's was touched, and the spec change is the repair of findings #1 and #3.
- `scripts/lane-check.sh behavior-change`: confirmed.

Evidence:
- 24 whole-document fixtures, LF and CRLF, formatted with `scripts/format.sh --force`, then formatted a second time: 0 files changed. Each fixture was compared with the same input written without the `;`.
- A temporary probe test ran in a throwaway worktree, since removed. It ran `AssertRuleResult`, so the FMT-PIPE-021 round-trip and phase stability were checked. Cases: `///` behind an own-line `;` that follows `// c` or `#endif`, and the `/* g */` cell of #4. All 4 passed.
- Fixtures are in `/tmp/claude-0/-home-user-Reihitsu/2083b5e5-aa85-5b57-a0a9-847b7d27495f/scratchpad/a17/` (`in/`, `p1/`, `p2/`, `e/`, `sx/`).

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | The end-of-file directive branch and `RemoveEndingLineBreak` are deleted. `rg EndOfFileToken src/Reihitsu.Formatter/Pipeline/StructuralTransforms` finds nothing, so `CleanupPhase` is the only owner. The members #1 listed are `#endif` with and without disabled text, `#pragma`, `#nullable`, and whitespace behind the `;`. Each is a row of `SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup`, with and without a final line break. The three tests #1 named now expect `#endif⏎`. |
| 2 | closed | `HasMeaningfulTriviaInFrontOfSemicolon` now calls the single Core owner `IsSemicolonBehindClosingBrace`, which requires a present `}`. The transform's private copy is gone.<br>Members without a body:<br>• the Core test covers class, struct, interface, record, and record struct, plus disabled text;<br>• the RH5110 tests cover class, nested class, record with a directive, and disabled text;<br>• union holds by construction, because the check is on the brace and not on the kind.<br>`HasMeaningfulBodyTrivia` keeps its behavior: its only caller is `CanConvertSafely`, which runs behind `ShouldReport`, and `ShouldReport` already requires braces. |
| 3 | closed | The bullet is restated (*A line that ends at a line break*). The cells #3 asked for are tested in the spec example and `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon`: `// c⏎; class D`, `// d⏎; /* e */ class C`, `#pragma …⏎; // f`, and `#warning w⏎; class D`. `///` is tested in all three documentation modes. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | high | Locations:<br>• the new FMT-STRUCT-031 block example (`sdd/specs/formatter/structural-transforms.md`, class `E`: `/* g */⏎; class E` → `/* g */ class E`);<br>• its test `DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective`;<br>• the path in `BuildRemainingTrivia` for a block comment nearest in front of the `;`. | Check 10, FC-021 | – (see Hints) | undecided output | The repair adds an expected value that no maintainer answer covers: a block comment on a line of its own, with code behind the `;` on the `;`'s line. That code is joined onto the comment's line. The output also differs from what `00-lead.md` records for answer 10: the output of the same code without the `;`. The change doc's *Decisions* do not show this case. Its shown outputs (answer 9: `}⏎    /* c */ ;` → `}⏎⏎    /* c */`) have nothing behind the `;`.<br>Failing members, each LF and CRLF, stable on a second pass (with `;` → head output; oracle = the same code without the `;`):<br>• `}⏎/* g */⏎; class E` → `}⏎/* g */ class E`; oracle `}⏎⏎/* g */⏎class E`. Pinned by the test.<br>• `}⏎/* g */⏎; // h` → `}⏎⏎/* g */ // h`; oracle `/* g */⏎// h`.<br>• `}⏎/* a⏎   b */⏎; class E` → `   b */ class E`; oracle keeps `class E` on its own line.<br>• `}⏎/** g */⏎; class E` → `/** g */ class E`; oracle `/** g */⏎class E`.<br>• the answer-10 shape: `class C⏎{⏎}⏎/* g */⏎; class E` → `class C;⏎/* g */ class E`; oracle `class C;⏎⏎/* g */⏎class E`.<br>• the same inside a namespace: `/* g */ class E;`; oracle `⏎/* g */⏎class E;`.<br>Members that hold (equal to the oracle):<br>• `} /* g */⏎; class E` (comment behind the brace) → `} /* g */⏎class E`;<br>• `/* c */ ;` on the `;`'s line (answer 9);<br>• an own-line block comment with nothing behind the `;`;<br>• `//`, `///`, a directive, or disabled text in front (the new line-ending rule).<br>Behavior is unchanged from 5f24d1a. It is pinned here for the first time. | The lead asks it as an output question. Options:<br>(A) keep `/* g */ class E`, as FMT-STRUCT-031 now states;<br>(B) the output of the same code without the `;`: `⏎/* g */⏎class E`, the comment keeping its own line as it does for `//`.<br>The owners then re-derive the spec example, the test, and the code from the answer. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Keep the line break behind a `//` comment nearest in front of the `;` (new `SingleLineCommentTrivia` branch) | The brace's trailing trivia plus the `;`'s leading trivia, from the last non-whitespace trivia to the first `EndOfLineTrivia` behind it | `SyntaxTriviaUtilities.EndsWithLineBreak` (Core) for `///` under Parse or Diagnose, directives, and disabled text, which carry their line break inside the trivia | Together they cover every trivia that runs to the end of its line. `///` under None is `SingleLineCommentTrivia` and takes the `//` branch. `/* */` and `/** */` are in neither, as the spec states (#4 is about their output, not this split). Tested in all three documentation modes | ok |
| Drop whitespace and the line break behind the `;` when the trivia in front ends its line | The `;`'s trailing trivia up to the first non-whitespace trivia | The lexer, whose trailing trivia ends at the first line break; `CleanupPhase` for whitespace at the end of the file (FMT-CLEAN-005) | Agree. Whitespace at the end of the file is left to cleanup: the `#nullable …⏎;   ` and `// c⏎;   ` rows. This closes the FMT-PIPE-021 round-trip failure that `13-test-implementer.md` observed (rows 3 and 4) | ok |
| The declaration's own `;` behind its closing brace (`IsSemicolonBehindClosingBrace`, Core) | The token's kind, not missing, the parent's `SemicolonToken` identity, and a present `}` | `ShouldReport`'s brace check in front of `HasMeaningfulBodyTrivia`; the RH5404 analyzer's `SemicolonToken.IsKind` skip, which is a different decision (reporting) | Agree. Inside `CanConvertSafely` the new brace condition is always true, so SHARED-EMPTY-005 is unchanged | ok |
| The file's final line break | — (branch deleted) | `CleanupPhase` (FMT-CLEAN-005/-006/-007) | One owner | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The declaration's own `;` behind its closing brace | `rg -n "IsSemicolonBehindClosingBrace\|IsPresentCloseBrace" src` finds 8 lines: the declaration and its use in `EmptyTypeDeclarationSemicolonAnalysisUtilities`, plus 2 calls in `DeclarationClosingBraceSemicolonRemovalTransform`. `rg "SemicolonToken\.(IsKind\|IsMissing\|LeadingTrivia)\|\.SemicolonToken ==" src` finds only other decisions: accessors, using declarations, and RH5404's reporting skip | one owner |
| A gap between the brace and the `;` holds trivia | `HasMeaningfulTriviaInFrontOfSemicolon`, used by `HasMeaningfulBodyTrivia`, RH5110, and RH5404 | one owner |
| The file's final line break | `CleanupPhase`. `rg EndOfFileToken src/Reihitsu.Formatter/Pipeline/StructuralTransforms` finds nothing | one owner |
| A trivia runs to the end of its line | `SyntaxTriviaUtilities.EndsWithLineBreak` and `EndsLine` (Core). The transform adds only the `//` case, whose line break is a sibling trivia, which neither helper covers by design | one owner per case |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective` | The spec example, exact output | Code joined onto a `//` or directive line; a lost blank line; a CRLF drift | `AssertRuleResult` (LF/CRLF, second pass, phase stability, FMT-PIPE-021 round trip) | Adequate. Class `E`'s expected value is #4 |
| `ClassBehindTheSemicolonFollowsALineCommentOnTheNextLineInsideANamespace` | The same cell one level deeper | Wrong indentation or a join | `AssertRuleResult` | adequate |
| `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` (9 rows) | Exactly one line break behind `//` or a directive; blank lines behind the `;`'s line kept | A join; an extra or missing blank line; a round-trip failure (rows 3 and 4 failed on it before the fix) | `AssertRuleResult` | Adequate. Rows 1 and 2 (a blank line in front of the `;` goes) are covered by answer 4 |
| `ClassBehindTheSemicolonFollowsASingleLineDocumentationCommentOnTheNextLine` (None / Parse / Diagnose) | `///` keeps its line in every mode (FC-040) | Class joined onto the `///` line | `AssertRuleResult` with parse options | adequate |
| `SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup` (8 rows) | The same output with and without a final line break (FMT-CLEAN-005/-007) | `#endif` without a line break; a trailing line break behind a comment | `AssertRuleResult`. The input carries the final line break or not, as given, under both line endings | adequate (FC-003: both sides of the final line break) |
| `SemicolonOfDeclarationWithoutBodyStaysBehindACommentOrDirective` (3 rows) | The transform leaves the `;` of a declaration without braces alone | The `;` removed or the trivia moved | `AssertRuleResult(input)` (stable) | adequate |
| Two changed values in `EmptyTypeDeclarationTrailingSemicolonTests` and class `D` of `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` | The directive keeps its line break at the end of the file | `#endif` without a line break | `AssertRuleResult` | adequate; FMT-CLEAN-007 demands the value |
| Core `HasMeaningfulTriviaInFrontOfSemicolon…ReturnsTrue…` (7) and `…ReturnsFalse…` (10) | Both sides of the brace condition and of the gap condition | A declaration without a body matched; a braced gap missed | Direct call, LF and CRLF | adequate (FC-003) |
| RH5110 `VerifyFixIsOffered…WithoutBraces…` (4) | The fix is offered and equals the formatter's output, as on `main` (RH5110-003) | No fix offered; a different layout | `VerifyCodeFixWithEndOfLine` (iterative, Fix All, LF and CRLF) | adequate |

Check 10 for the other values the repair adds or changes:
- The `//`, `///`, and directive cells equal the output of the same code without the `;` (spec example oracle in `sx/`), and FMT-PIPE-003 forbids the join.
- Rows 1 and 2 drop a blank line in front of an own-line `;`, which answer 4 covers.
- The end-of-file values are FMT-CLEAN-005/-006/-007's.
- The RH5110 values without braces are RH5110-003's and `main`'s.
- Only #4 is undecided.

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-015: see *Guard scope* and *Policy ownership*. The brace qualifier is now an explicit condition, with both sides tested.
- FC-004, FC-005, FC-019, FC-020, FC-021: the matrix *Both sides of a removed token* was re-walked on the changed branch, using `//`, `///`, `/* */` (single and multi-line), `/** */`, `#if`/`#endif`, `#pragma`, `#nullable`, `#warning`, and disabled text in front. Behind the `;` it covered nothing, whitespace only, a line break, whitespace then a line break, code, a `/* */` comment, a `//` comment, and `///`. Each was tried on the `;`'s line and on a line of its own, at the end of the file, at top level, in a block-scoped namespace, and in a file-scoped namespace. No comment, directive, or disabled text is lost or reordered. The only cells that differ from the oracle are those of #4. `#region` in the gap is refused (FMT-UNSUP-023).
- FC-006, FC-022–FC-025, FC-029, FC-036: the repair rewrites no literal, identifier, member, or modifier.
- FC-007, FC-008, FC-009: RH5110 is now offered without braces. `VerifyCodeFixWithEndOfLine` checks iteration and Fix All. The withheld braced side is unchanged.
- FC-010, FC-033: every fixture ran under LF and CRLF. Second passes changed 0 of 48 files in `p1`, 0 of 12 in `e`.
- FC-011, FC-012: single-pass rewriter; no phase undoes the transform.
- FC-013, FC-014: no rule reports the new output.
- FC-016, FC-027: parents checked: compilation unit, block-scoped and file-scoped namespace. The nested target of RH5110 and RH5404 runs through the same transform.
- FC-017: see *Assertion adequacy*.
- FC-028: the changed branch is shared by every entry point. The node-level tests stand.
- FC-031: the transform's summary, its inline comment, the Core summaries, and the RH5110 and RH5404 comments describe the new code. One small wording point is under Hints.
- FC-032: the implementer's full project runs were made after the last compiled change (799a1ec). Later commits are text only.
- FC-034, FC-035: the expected values come from the spec and FMT-CLEAN, checked against `main` by the test implementer, not taken from patched code.
- FC-037: the RH5110 and RH5404 edits are comments, and nothing rests on that claim.
- FC-038–FC-043: no shape is declared unsupported.
- FC-040: the `///` test covers the three documentation modes. `/** */` under None is `MultiLineCommentTrivia` and falls under #4.
- FC-044: the new branch reads trivia kinds the parser assigns. It models no computed result.

## Architecture findings
_None._ #4 is an undecided output of one component and its spec. Spec and code agree, and no second owner exists.

## Hints
- #4 and #3 both concern the FMT-STRUCT-031 bullet on what follows the trivia nearest in front of the removed `;`. They are not marked as a repeat. #3 failed because the spec text and the code disagreed, and the literal text changed meaning. In #4 the spec and the code agree and no meaning changes; the output is undecided. The lead decides under `findings.md`.
- The transform's summary says that with "nothing but whitespace behind the semicolon on its line, that whitespace and the line break that ended the line go too". At the end of the file no line break follows, and the whitespace stays for `CleanupPhase` to remove. The output is right; the sentence holds only where a line break exists. This is wording only.
- A `///` comment behind an own-line `;` that follows `// c` or a directive moves from the `;`'s trailing trivia into the next declaration's leading trivia, and then documents that declaration. This equals the output without the `;` and follows answer 11. The temporary probe passed the FMT-PIPE-021 round trip for it.

## Follow-up candidates
_None._ The candidates in `00-lead.md` stand.
