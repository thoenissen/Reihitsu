Role: auditor
Commit: cffd441e0263e434df066c6bf7d7c8b87cb9cda1
Verdict: #2103: pass, text cleanup; #2104: findings; #2108: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## Scope

Full audit of the whole diff `9d2887a4c4f863071ac494aba78564f4571a0fbb..cffd441e0263e434df066c6bf7d7c8b87cb9cda1`. State verified: the checkout is `cffd441`; `git ls-remote origin refs/heads/main` and `origin/main` are `9d2887a`, which is an ancestor of HEAD (merged). The diff is what the handovers describe: 9 production files under `src/Reihitsu.Formatter` (362+/164-), the change doc, the specs, `documentation/rules/RH5113.md`, `sdd/formatter-architecture.md`, and the tests that 05/09/13 list. `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

Fixtures were written under `/tmp/aud/` and run with `scripts/format.sh` (twice each), `scripts/trace.sh` (phase boundaries, FMT-PIPE-027), and `scripts/apply-fix.sh --diagnostics-only`. One mutation run used a copy of HEAD made with `git archive` into `/tmp/aud/wt` (outside the repository), timed into the run's `timing.log` with `SQUAD_ROLE=auditor`.

## thoenissen/Reihitsu#2103

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs`, summary of `DirectiveHeadKeyword` | FC-031 | – | PR-introduced | The `<c>global using</c>` element is split over three documentation lines (`<c>` / `/// global` / `/// using` / `/// </c>`), unlike the other `<c>` pairs in the same sentence; the rendered text gets line breaks inside the code span. Comment only, reaches no compiled behavior. | Write `<c>global using</c>` on one line. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Gaps of a `yield`'s, a `goto`'s head and its label or value (`GetKeywordGapBehind`: `YieldKeyword`, `GotoKeyword` → `StatementHeadKeyword` or `GotoTarget` by `CaseOrDefaultKeyword`, `CaseKeyword` of a `GotoStatementSyntax` → `GotoTarget`) | the trailing trivia of the keyword and the leading trivia of the next token | `ContinuationJoinRewriter.IsJoinedGap` (joins unconditionally); `PrecheckPhase.FindTriviaInJoinedGap` (comment, directive, disabled text) with `GetJoinedGapReason` | Same `GetGap` call on both sides; `goto default`'s `default`→`;` stays the statement `;` gap | holds |
| Gaps of a directive's head (`ExternKeyword`/`AliasKeyword` of `ExternAliasDirectiveSyntax`; `GetUsingDirectiveHeadGap`: `global`, `using`, `static`, `unsafe`, last keyword and alias) | as above; a token of the directive that is no head keyword (its `;`) gives `None` | same two readers | Agree; probed `global using static`, `using unsafe P`, `using global::System`, `using static global::System.Math` | holds |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which gaps of a head are joined and refused | `JoinedGapUtilities.GetKeywordGapBehind`/`GetUsingDirectiveHeadGap` (one statement); readers `ContinuationJoinRewriter`, `PrecheckPhase.JoinedGap`. `LineBreakAssignmentRewriter.NormalizeUsingAlias` (the alias's `=`, FMT-BREAK-016) and `MemberLineStartRewriter` (line starts, FMT-BREAK-064) decide other gaps | one owner |
| Refusal reason texts | `PrecheckPhase` constants; literal copies in `FormatterTestsBase` and `CliTokenAloneGapEndToEndTests` pin the visible text on purpose | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HeadKeywordJoinTests` (8) | exact joined output, also across a blank line, in every listed place; `else⏎if` kept | any other text, a second pass or a phase alone changing it, LF/CRLF difference | `AssertRuleResult` (exact, LF+CRLF, second pass, each phase alone) | adequate |
| `UnsupportedTokenAloneGapCommentTests` gap × 6 comments × 3 directives, documentation comments × 3 modes, `#if X` both builds, locality, closure | refusal with the reason and the exact span, input unchanged | a supported result, another reason or span | `AssertUnsupportedFor`, `FindUnsupportedSyntax` | adequate |
| `CliTokenAloneGapEndToEndTests` | exit code 2, exact message with line and column, file unchanged; neighbours `--check` clean | another message, exit code, or a changed file | `Program.Main` | adequate |
| `UsingDirectiveCommentTextTests`, `UsingDirectiveHeaderDirectiveTests`, `CaseKeywordSpacingTests` (converted) | refusal per answers 9A/16A; FMT-SPACE-033 example | as above | `AssertUnsupportedFor`, `AssertRuleResult` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2104

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/PatternLineStartUtilities.cs` `KeepsOpeningDelimiterOnItsLine` (`node.Parent is SlicePatternSyntax`), read by `LineBreakInitializerRewriter.VisitRecursivePattern`; against `ContinuationJoinRewriter.IsJoinedGap` (`JoinedGap.SpreadOrSlice`, joined unconditionally) | FC-010, FC-012, FC-002, FC-016 | – | PR-introduced | FMT-PIPE-027 is broken: the line-break phase run alone on the formatter's output changes it. When a slice's pattern is an `and`/`or` pattern whose leftmost operand is a multi-line property pattern without a type, the slice exception does not apply (the property pattern's parent is the binary pattern), so the initializer rewriter moves the `{` to its own line, and the slice join then takes it back with the minimal separator; the line-break phase writes `..{`, and the spacing phase writes `.. {` again. Counterexample — the formatter's own output (stable over two passes, LF and CRLF): `var a = o is [⏎    1,⏎    .. {⏎           Length: 2⏎       }⏎       or null⏎];` — `scripts/trace.sh` on it: `== Pass 1: LineBreakPhase ==` `-  .. {` `+  ..{`, then `== Pass 1: HorizontalSpacingPhase ==` `-  ..{` `+  .. {`, "Stable after pass 1 (2 phase changes observed)". Enumerated (`/tmp/aud/s1`, `s6`, `s8`, LF and CRLF): **fail** — `.. {…} or null`, `.. {…} and not null`, `.. {…} or {…}`, each behind `is`, in a `case` label's list pattern, and in a switch-expression arm. **Hold** — the property pattern as the slice's pattern itself (`.. {`, spec example, trace clean); a parenthesized pattern, itself or as the left operand of `or` (`..(`: the separator the join writes equals the spacing phase's, so the text does not change); `.. not⏎{` (the brace keeps its own line, FMT-BREAK-041, as the spec states); positional, list, and typed patterns (first token no such delimiter). No test pins any of the failing cells, and an `AssertRuleResult` test of one would fail on its per-phase check. The spec has the same gap: FMT-BREAK-022's new exception reads "except in the pattern of a slice pattern", which does not say whether it reaches the left operand of `and`/`or`, while FMT-BREAK-072 says the slice's pattern "joins whatever its first token is"; the case-label exception states its reach through combinators explicitly. The current visible output (`.. {` joined) is the one answer 12B's reason gives (a `..` alone on its line is the shape removed); the lead records it as the answered pattern. | Decide the slice exception by the cause FMT-BREAK-072 names — the delimiter is the first token of the slice's pattern: walk from the pattern up through `BinaryPatternSyntax` parents while it is their left operand and test for a `SlicePatternSyntax` parent (not through `not`, whose operand's brace keeps its line), a cheap syntactic check; have FMT-BREAK-022's exception state that reach (spec author); pin `or`/`and` cells behind `is`, in a `case` label, and in a switch arm with `AssertRuleResult`, next to the `not` boundary. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A range's `..` gaps (`GetPunctuationGapBehind`: `DotDotToken` of `RangeExpressionSyntax { RightOperand: not null }`; `GetGapInFrontOf`: `{ LeftOperand: not null }`) | the trivia between the operand's last/first token and the `..` | `ContinuationJoinRewriter` (unconditional); `ListElementInteriorJoinRewriter.IsOwnedGap` (cedes every `GetGap` gap, so the postfix-operator exemption no longer decides it); precheck | Agree. The missing side of `1..` and `..2` falls to the statement `;` gap or no gap, as FMT-BREAK-071 and FMT-UNSUP-017's row state | holds |
| A spread's or a slice's `..` (`SpreadElementSyntax`, `SlicePatternSyntax { Pattern: not null }`) | the trivia behind the `..` | `ContinuationJoinRewriter` joins unconditionally; `LineBreakInitializerRewriter` reads `KeepsOpeningDelimiterOnItsLine` (direct parent only) | **Disagree** for a binary pattern behind the slice | finding #1 |
| `KeepsOpeningDelimiterOnItsLine` vs `IsIntroducedByCaseLabel` | slice: the pattern's direct parent; case label: up through `and`/`or`/`not` | `StartsOwnLine` (is/`not` gaps), `LineBreakInitializerRewriter` (both delimiters) | The `not` difference is intended by the spec; the `and`/`or` left operand is not stated and fails | finding #1 |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| FMT-BREAK-022's exceptions (which wrapped pattern delimiter keeps its line) | `PatternLineStartUtilities` (`IsIntroducedByCaseLabel`, `KeepsOpeningDelimiterOnItsLine`, `StartsOwnLine`); readers `LineBreakInitializerRewriter`, `ContinuationJoinRewriter` (is/`not` gaps), `BinaryOperatorLineBreakRewriter` line 265 (chain construct, `IsIntroducedByCaseLabel`, a different decision), `ReihitsuFormatterHelpers` line 174 (root fact) | one statement, but the slice join decides the same brace without reading it — finding #1 |
| Joined gaps next to `..` | `JoinedGapUtilities`; `ListElementInteriorJoinRewriter` cedes via `GetGap`; `HorizontalSpacing` FMT-SPACE-040 unchanged | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RangeOperandJoinTests` (spec example, every place, inner line break kept, one line kept) | tight join on both sides, minimal separator at touching dots | another text, a phase alone changing it | `AssertRuleResult`, `AssertLineBreakIsKept` | adequate |
| `ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorIsJoined` | `i++..`, `i--..`, `i!..` | kept line break | `AssertRuleResult` | adequate |
| `SpreadAndSliceJoinTests` (spec examples, whatever follows, one line kept) | join behind `..`; `.. {`, `..(` for a direct pattern | as above | `AssertRuleResult` | adequate for the cells it holds; the `and`/`or` cells are missing (#1) |
| `RangeOperatorSpacingTests`, `RangeOperatorJoinTests`, `Unsupported{BinaryOperator,LinkDotName,LinkOperator}CommentTests` (converted rows) | refusal with the range's or spread's reason | a supported result | `AssertUnsupportedFor` | adequate |
| `RH5305…VerifyFixJoinsTheOperatorOfASpreadElementAndItsExpression`, `…VerifyNoFixIsOfferedForACommentBehindTheOperatorOfASpreadElement` | fix result as the change doc shows, LF and CRLF; fix withheld | another result, a fix offered | `VerifyCodeFixWithEndOfLine`, `VerifyNoCodeFixIsOffered` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
Finding #1 has a structural cause (`squad/findings.md`, *Architecture findings*, two components own the same decision): whether the opening brace of a slice's pattern starts its own line is decided by `LineBreakInitializerRewriter` through `PatternLineStartUtilities.KeepsOpeningDelimiterOnItsLine` (direct parent of the pattern) and by `ContinuationJoinRewriter` for `JoinedGap.SpreadOrSlice` (always joins; unlike the `is` and `not` gaps it does not read `StartsOwnLine`). The input above shows them disagreeing inside one phase. The lead decides between the narrow fix suggested in #1 and making the slice join read the same predicate.

### Hints
- `ListElementInteriorJoinRewriter.IsOwnedGap`'s inline comment lists the gaps `ContinuationJoinRewriter` joins as "FMT-BREAK-041, FMT-BREAK-048 to FMT-BREAK-054, FMT-BREAK-056, and FMT-BREAK-057"; FMT-BREAK-066/067 were already missing on `main`, and FMT-BREAK-070 to FMT-BREAK-072 are missing now. The code reads `GetGap` and is right; the class remarks say "among them". Pre-existing in kind, not a finding.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2108

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | medium | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/DeclarationSemicolonLineBreakRewriter.cs` `SelectJoinableGaps`, branch `or JoinedGap.ExpressionBodySemicolon`; tests | FC-003, FC-025, FC-017 | – | new mechanism | FMT-BREAK-009's bullet "the `;` … of a method, a constructor, a finalizer, an operator, or a conversion operator whose expression body the formatter keeps" is new behavior without a test. Mutation in a copy of HEAD (`/tmp/aud/wt`): with `or JoinedGap.ExpressionBodySemicolon` removed, `scripts/test.sh --project formatter` passes 11733/11733, `--project analyzer` 17057/17057, `--project cli` 652 (1 skipped). The behavior holds today: `async MyTask M()⏎    => await Task.Delay(1)⏎    ;` (alias task type, FMT-STRUCT-025) gives `async MyTask M() => await Task.Delay(1);`, stable. The skeptic listed this cell (03, FC-025) and 05/09 do not cover it. | Add `AssertRuleResult` tests for a kept expression body with its `;` on a line of its own — an `async` method of an unknown task type (FMT-STRUCT-025), and an operator or a constructor kept the same way where one exists — joined, and the boundary with a directive in front of such a `;` (supported, `;` kept below it). |
| 3 | low | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs`, class summary (lines 17–18, re-wrapped by the diff) | FC-031 | – | PR-introduced | The summary still says the gap in front of the `;` of an expression body is one "which the precheck refuses as well and no requirement joins"; FMT-BREAK-009 now joins it where the formatter keeps the body, `DeclarationSemicolonLineBreakRewriter` reads `JoinedGap.ExpressionBodySemicolon`, and that enum member's own summary says so. Comment only, reaches no compiled behavior. | "…which the precheck refuses as well and FMT-BREAK-009 joins where the formatter keeps the expression body". |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which `;` is a joined gap (`GetSemicolonGap`: statements incl. `LocalFunctionStatementSyntax { Body: null }`; `BaseMethodDeclarationSyntax { ExpressionBody: not null }` → `ExpressionBodySemicolon`; directives, file-scoped namespace, fields, event fields, delegates, properties, indexers, bodiless methods, accessors, `TypeDeclarationSyntax` without `{` → `DeclarationSemicolon`) | the trivia between the previous token and the `;`; `GetGapBehind(previousToken)` is asked first — traced every previous-token kind a listed `;` can follow (identifier, `)`, `>`, `]`, `}`, `class`/`struct` of a constraint, `get`/`set`), none yields a gap that shadows the `;` | `DeclarationSemicolonLineBreakRewriter.SelectJoinableGaps` (joins `DeclarationSemicolon` and `ExpressionBodySemicolon`, refuses across a directive or disabled text with `WouldJoinAcrossUnjoinableTrivia`); `ContinuationJoinRewriter` (statement `;`, same refusal); precheck `FindTriviaInJoinedGap` (comment only for the three `;` gaps); FMT-UNSUP-004 first for a field and an event field (probed: `event System.Action E /* e */;` gives FMT-UNSUP-004's reason) | Agree: a comment is refused, a directive stops the join (probed `int _a⏎#if DEBUG⏎= 1⏎#endif⏎;` and `int P => 1⏎#if DEBUG⏎+ 1⏎#endif⏎;`: supported, `;` kept below) | holds; the `ExpressionBodySemicolon` branch is untested (#2) |
| The `;` behind a type's, an enum's, or a namespace's `}` | `TypeDeclarationSyntax` with `OpenBraceToken` none only | `DeclarationClosingBraceSemicolonRemovalTransform` (FMT-STRUCT-031) | Agree | holds |
| The accessor's `;` (FMT-BREAK-009 vs FMT-BREAK-024) | `AccessorListLayout.CollapseAccessorTokensToSingleLine` no longer joins it | `DeclarationSemicolonLineBreakRewriter` at rewriter 46 runs before every layout caller (51, 53, 61 in `LineBreakPhase.CreateRewriters`); no rewriter between them writes a line break in front of an accessor's `;` | Agree | holds |
| Node-level facts | `AttributeTargetFormattingRewriter.StandsInOneLineProperty` / `RootConstruct.OneLineProperty` captured before the join | no caller formats an accessor or an accessor list as its target (`rg`: RH5417 formats the member, RH5408 the property) | — | not reached (`sdd/policy.md`, *Supported inputs*) |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which `;` that ends a statement, a declaration, or a directive is a joined gap (decision 3) | `JoinedGapUtilities.GetSemicolonGap` (the one statement); readers `DeclarationSemicolonLineBreakRewriter`, `ContinuationJoinRewriter`, `PrecheckPhase`. `rg -n SemicolonToken src/Reihitsu.Formatter/Pipeline/LineBreaks`: `MemberLineStartRewriter` (line start behind a header `;`, another decision). `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer` and its fix keep their own subset (field, event field, delegate, property with an initializer): a rule's reported scope under P11, pre-existing, already the lead's follow-up candidate | one owner in the formatter |
| Comment guards next to a getter's `;` | `GetOnlyMemberExpressionBodyRewriteUtilities.HasLayoutOnlySeams` (`IsLayoutOnly(getter.SemicolonToken.LeadingTrivia)`) still serves directives and the RH3209/RH3210 analyzer path; `UsingDirectiveOrderingSafety` (a `#` line in a comment inside a directive) still serves the using fixes that run the using phase alone (FMT-PIPE-030) | kept, not FC-042 |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `DeclarationSemicolonJoinTests` (spec example, directive keeps `;` below, whatever stands in front, attributed accessor on one line, local function) | exact joined output | another text, a phase alone changing it | `AssertRuleResult` | adequate for its cells; no kept method expression body (#2) |
| `UnsupportedTokenAloneGapCommentTests` declaration matrix (30 kinds × 6 comments; `/** */`, `///` × 3 modes; directives supported with the `;` below them) | refusal with reason and span, or support with the line check | as above | `AssertUnsupportedFor`, `AssertSupported` + line check | adequate |
| `RH5401…`/`RH5419…VerifySpecificationExample…JoinsTheExpressionsLine`, `RH5110…VerifySpecificationExampleOfASemicolonOnALineOfItsOwnBehindTheLastClause` | fix offered, exact result, LF and CRLF | another result, no fix | `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine` | adequate |
| `RH5408`, `RH5110`, `RH3209`, `RH3210`, `RH5401`, `RH5419` no-fix tests | fix withheld for a comment in front of the `;` (answers 8A, 11A, 15A, decision 10) | a fix offered | `VerifyNoCodeFixIsOffered` | adequate |
| Converted refusals (`StrandedDocumentation*`, `TrailingDocumentationCommentPreservationTests`, `DeclarationClosingBraceSemicolonRemovalTests`, `GetOnlyMemberExpressionBodyTests`, `LineBreakRequirementTests`, `DocumentationCommentRequirementTests`) | refusal with reason and span | supported output | `AssertUnsupportedFor` | adequate |
| `RH6003…VerifyDocumentationCommentBeforeSemicolonStaysAnalyzerClean` (moved to a `for` header's condition `;`), `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace`, `AccessorListAccessorLineBreakTests.CommentInsideFollowingAccessorIsPreserved` | the exemption still covered at a supported place; FMT-SPACE-014's new example; FMT-BREAK-025 | a refusal or another output | `VerifyFormatter`, `AssertRuleResult` | adequate |

### Failure classes dismissed
See *Whole run*.

### Architecture findings
_None._ Decision 3's structure is carried out: one statement in `GetSemicolonGap`, read by both joins and the precheck.

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

### Visible output is decided (check 10)

Every changed expected value in a test of a visible surface follows a recorded answer or an unchanged requirement: refusals and their reasons (3A, 6A, 8A, 9A, 10A, 11A, 15A, 16A; decisions 7, 10), joins (1A, 2A, 4A, 5A, 7A, 9A, 12B, 13A, 17A; decisions 4–6), the fix results of RH5305, RH5401, RH5419, RH5110 and the withheld fixes (change doc), the RH5113 page sentence (14A), and the rewritten spec examples of FMT-SPACE-014, FMT-SPACE-033, and FMT-SPACE-001 (unchanged requirement statements). No undecided output. The output finding #1 keeps (`.. {` behind a slice for a binary pattern) follows 12B's reason; the lead records it as an answered pattern.

### Other checks

- Check 1: each issue's shape (`yield⏎return`, `yield⏎break`; `1⏎..⏎2`; `using System⏎;`, `abstract void M()⏎;`, `record R(int X)⏎;`) is a spec example with a test; the comment/directive item of #2108's "Done when" is covered; the stale `line-breaks.md` path is decision 8. Every skeptic input class was traced or probed; the uncovered ones are #1 and #2.
- Check 9: no edit outside the run's scope (lane check above).
- Check 11: no production code serves only a rare class where a refusal would do; `GetUsingDirectiveHeadGap`, `KeepsOpeningDelimiterOnItsLine`, and the widened `GetSemicolonGap` serve answered outputs. No guard survives only for a newly declared shape (see the FC-042 line below).
- Analyzer parity: `scripts/apply-fix.sh --diagnostics-only` for RH5305, RH5306, RH5113, RH5110, RH6003, RH5401, RH5419, RH5009, RH5019 on the formatter's output of `/tmp/aud/s1/a.cs`, `/tmp/aud/s8/e.cs`, `/tmp/aud/s5/m.cs` (all new joins combined): 0 diagnostics under LF and CRLF.
- Broad fixture `/tmp/aud/s5/m.cs` (every new join, LF and CRLF copies): formatted once, a second run changes nothing, the CRLF output equals the LF output, and `scripts/trace.sh` shows no phase change on the output. A file with common shapes (conditional using blocks, trailing comments behind `;`, `[.. xs]`, `xs[1..^1]`) is not refused (`/tmp/aud/s9/u.cs`).

### Failure classes dismissed

- FC-001 — every new gap's span is the trailing trivia of the token in front and the leading trivia of the token behind, identical in the joins and the precheck (`GetGap`).
- FC-004, FC-005, FC-019, FC-020, FC-021 — comments are refused in every new gap; directives are refused in the head and `..` gaps and supported in front of a `;`, where both joins refuse across them (`WouldJoinAcrossUnjoinableTrivia`); the matrices cover `/* */`, `/** */`, `///` in three modes, end-of-line `//`, `#pragma`, `#nullable`, `#if false` text, `#if X` in both builds; probed `/tmp/aud/s2/g3.cs`.
- FC-006, FC-022, FC-023 — joins write the minimal separator; probed `goto case -2`, `goto case (3)`, `goto case +4`, `goto @L`, `goto case "y"`, `goto case $"z"`, `using global::System` (`/tmp/aud/s3/h.cs`, stable); tests cover `1.. .5`, `.. ..5`.
- FC-007, FC-008, FC-009, FC-030 — no code fix changed; the fixes whose results change are pinned with LF and CRLF results and converge in their verifiers.
- FC-011 — no loop added.
- FC-013, FC-014 — see the analyzer parity line; no new rule.
- FC-015 — one owner per policy (tables above).
- FC-018, FC-036 — no rename.
- FC-024, FC-027, FC-039 — partial method, interface member, nested namespace, local function, accessor, operator, lambda, interpolation, switch arm, element access, collection element are tested; the precheck walks every token of its input.
- FC-026 — one batch join per rewriter (`JoinGaps`); several joins on one line are in `m.cs`.
- FC-028, FC-041 — node-level: `NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` and the entry-point tests; the two root-fact divergences (`OneLineProperty` for an accessor root, a detached slice pattern for `KeepsOpeningDelimiterOnItsLine`) are reached by no caller (RH5417 formats the member, RH5306 the list pattern, RH3006 does not format).
- FC-029 — not involved.
- FC-032 — the validator runs the default set; my mutation runs used a copy and are not evidence for HEAD.
- FC-033, FC-034 — tests parse LF and CRLF through `FormatSyntaxTree`, the CLI tests run `Program.Main` on files; the issues' own shapes are tested.
- FC-035 — expected joins come from spec examples; layout beyond the join was taken from unchanged behavior (05), and the 12B columns from the spec.
- FC-037 — full audit; no text-only claim.
- FC-038 — probed the get-only, accessor, and empty-type conversions with comments next to the new `;` (`/tmp/aud/s2/f1.cs`, `f2.cs`): every output formats again without a refusal; closure tests pin them.
- FC-040 — documentation-mode rows in every matrix.
- FC-042 — kept guards serve directives or other paths (#2108 policy table); the change doc's *Deleted: None* holds.
- FC-043 — the fixes ask `FindUnsupportedSyntax` on the node they format (RH5110 line 218, RH5306 line 108, RH5417 line 156), unchanged.
- FC-044, FC-045 — no computed result modelled, no type read.
- FC-046 — `DeclarationSemicolonLineBreakRewriter` walks the root's tokens once and asks `GetGap` only for a `;`; formatter path, linear.
- FC-002, FC-003, FC-010, FC-012, FC-016, FC-017, FC-025, FC-031 — not dismissed: findings #1–#4.

### Runs

- `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=…/timing.log scripts/test.sh --configuration Debug --project formatter` in `/tmp/aud/wt` (HEAD with the `ExpressionBodySemicolon` branch removed): Passed 11733, Failed 0.
- Same, `--project analyzer`: Passed 17057, Failed 0; `--project cli`: Passed 652, Skipped 1, Failed 0.
- No run on the repository tree itself; the cleaner's Release build and the roles' focused results are taken as given.

### Memory

Nothing new worth remembering.
