Role: auditor
Commit: 99b2ec6
Verdict: #2115: findings; #2119: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01–10, the accepted change doc `sdd/changes/2026-12/keyword-spacing-where-checked.md`, the spec diff, and the code.

## Scope

Head 99b2ec6 is checked out. `origin/main` is 47eb0e4913d9aa164765a7d071d97a008a88779e and is an ancestor of the head (merged). This is a full audit. The diff matches the handovers. It has two new `ISpacingRule` types and `SpacingPolicy` order, 71 production lines in 3 files, and the spec and change doc edits from handovers 02, 04, and 08. It has the tests from handovers 05 and 07. `scripts/lane-check.sh behavior-change` says: `confirmed — claimed behavior-change, diff needs behavior-change`.

I probed with fixtures under `/tmp/aud/` (deleted afterwards). Each was compiled with `scripts/compile-fixture.sh` and formatted twice with `scripts/format.sh`. The second pass was stable for every fixture:
- `k1.cs` holds 30 keyword-before-`@` pairs outside the test corpus: `this@A`, `fixed int@buf`, `int@y`, `(int@a, int@b) = t`, `out var@w`, `out int@w2`, `is int@i`, `is @A@d`, `else@M2()`, `do@M2()`, `foreach (var@z …)`, `from/join/on/equals/select@u`, `using var@st`, `throw@ex()`, `ref@p`, `int@n =>` arm, `static@v =>`, `delegate(int@v)`, `(int@v) =>`, `and@A`, `yield return@v`, and `await@t`. Every pair came out with one space and nothing else changed in the gap.
- `c1.cs` holds `checked` operator variants: an interface `static abstract` conversion `checked int` and operator `checked/`, explicit-interface implementations `I<C>.operator checked int` / `checked/`, `checked@Q`, a wrapped `checked*(C a,⏎ C b)`, and `checked/* x */(long, long)`. Each became `checked /`, `checked @Q`, `checked *` (wrapped parameter re-aligned one column right), and `checked/* x */ (long, long)`. `checked int` stayed. It compiles.

## thoenissen/Reihitsu#2115

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Formatter.Test/Regression/Spacing/VerbatimIdentifierKeywordSpacingTests.cs:5` | — (code quality) | – | PR-introduced | `using Microsoft.CodeAnalysis.CSharp.Syntax;` is unused. No type from that namespace appears in the file (`SyntaxKind.TypeParameterConstraintClause` etc. are enum members of `Microsoft.CodeAnalysis.CSharp`). Of the three files in `Regression/Spacing` that import the namespace, this is the only one that does not use it. The build stays warning-free because IDE0005 is not enforced. | Remove the using. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| FMT-SPACE-031: one space between a keyword token and a verbatim identifier (`VerbatimIdentifierKeywordSpacingRule.DesiredSpacesAfter`) | The token pair the phase hands every rule: `left.Kind()` through `SyntaxFacts.IsKeywordKind` (reserved and contextual keyword kinds), `right` is `IdentifierToken` and `IsVerbatimIdentifier()`. A gap with a line break is not decided by the phase. A comment in the gap is applied by FMT-SPACE-013/014. | `DeclaredNameSpacingRule` (FMT-SPACE-021) decides the identifier-token `var` of a declaration and of a declaration expression (`out var@w`, `(int@a, …)`), which my probe confirmed spaced. Earlier rules that return 0 (`NoSpaceSpacingRule`, `KeywordSpacingRule` lines 38/62/69) key on `;`, `(`, `[`, so none returns 0 for keyword + identifier. The minimal-separator decision of the joins (FMT-BREAK-031) is a different decision, the separator a join writes, and the spec routes its result here. | The spec's "keyword token" and "directly behind" are explicit conditions (FC-002). The `@` side and the no-`@` side are both tested, and so are keyword + own parenthesis and identifier-token `var`/`nameof` (FC-003). | holds |
| FMT-SPACE-032: one space behind the `checked` of an operator head (`CheckedOperatorSpacingRule`) | `left` is `CheckedKeyword` and `left.Parent` is `OperatorDeclarationSyntax`/`ConversionOperatorDeclarationSyntax` with identity against `.CheckedKeyword`. Any right token. | `JoinedGapUtilities.cs:182` classifies the same token (`CheckedKeyword` with the same two parent kinds) as `JoinedGap.DeclarationHeadKeyword` for the FMT-BREAK-057 join. Both read the same parent kinds, so the joined gap and the spaced gap are the same set of tokens. A cref `checked` is inside structured trivia, which `HorizontalSpacingRewriter` does not visit (pinned unchanged in `CheckedOutsideAnOperatorHeadKeepsItsGap`). | agree | holds (listed under #2115 for the shared table; see #2119) |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Spacing of keyword + verbatim identifier | `rg "IsKeywordKind\|IsVerbatimIdentifier\(\)\|StartsWith\(\"@\"" src` → `VerbatimIdentifierKeywordSpacingRule` (the owner). `PlaygroundHighlighter.cs:383` is highlighting only. `RH3001…CodeFixProvider.cs:157` `IsWord` decides whether RH3001's rewrite touches a word, not spacing. `CasingRenameSafetyUtilities` is rename safety. | one owner |
| Order of spacing rules | `SpacingPolicy._rules` and its `<summary>`, and FMT-SPACE-002's order list. All three name the two rules last, in the same order. | one owner, documented consistently |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `VerbatimIdentifierKeywordSpacingTests` changed-output tests (spec examples 1–3, type/member/statement keywords, extern alias/using static, extension `where`, joined heads, block comments, wrapped constraints) | exact output after one pass, LF and CRLF, second pass unchanged, every phase alone a no-op | any missing or extra space, a moved column, or instability | `AssertRuleResult` (exact text, both line endings, 2nd pass, `PhaseStabilityCheck`) | adequate. Handover 05 shows each failed before the rule only by the missing space (FC-035 excluded) |
| `…KeepTheirGaps`, `…KeepsItsGap`, `KeywordAnEarlierRuleSpaces…` | input unchanged / already-spaced output kept | a space inserted at `typeof(`, `(@x)`, `case@"y"`, or a lost earlier-rule space | `AssertRuleResult(input)` / exact expected | adequate |
| `EndOfLineCommentBehindTheKeywordKeepsTheLineBreak`, `DirectiveBehindTheKeywordKeepsTheLineBreak` | the line break behind `where` survives | `@T` joined onto the `where` / `#endif` line | `AssertLineBreakIsKept` + `AssertSecondPassIsStable` | adequate. No requirement decides the column there |
| `FormatNodeOnADetachedNodeWritesTheSpace` (3 rows) | `FormatNode` writes the same pair as the document | the tight pair in the node output | exact text, LF and CRLF, one pass | adequate for FC-028 parity. Convergence is held by the document tests |
| `ConstraintClauseWhereJoinTests.VerbatimTypeParameter…` (changed) | joined `where@V` gets the space | `where@V` | `AssertRuleResult` | adequate. Summary and tags updated (FC-031) |
| `RH5110…VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter` | the fix's formatted declaration carries `where @T` | `where@T` in the fixed text | `Verify` (batch base, re-analysis) | adequate (document-scoped entry point, FC-028) |

### Failure classes dismissed
- FC-004/005/019/020/021: the rule only writes spaces in a one-line gap. Comments keep their place (block-comment rows tested). A `//` comment or a directive keeps the line break (tested). Disabled text needs a directive, which ends the line.
- FC-006/007/008/009/018/030/036: no code fix changed. RH5110's result changes only through the formatter, inside the node it already formats. No analyzer reports either gap, so no fix gains or loses convergence.
- FC-010/011/012: the space is written by the last token-spacing owner. The second pass and phase stability are checked by every `AssertRuleResult` test and by my two probes. No loop is touched.
- FC-013/014: no analyzer reports `keyword@identifier` or `checked+`/`checked +`. I checked RH6001 (eleven keywords before `(`), RH6005 (`operator` only), RH6006 (behind `(` only), and RH6016–RH6024 (registered on expression node kinds, not on declaration tokens).
- FC-015/016: one owner each (tables above). Sibling keywords swept in `k1.cs`.
- FC-017/033/034/035: see *Assertion adequacy*. Fixtures are the issues' shapes, not cousins.
- FC-022: a verbatim string literal behind a keyword stays (`case@"y"`, tested). Literal text is never edited.
- FC-023: verbatim identifiers are the subject. A keyword-named one (`@int`) is tested. A unicode-escaped identifier has no `@` and is not matched.
- FC-024/025/026/027/029: FC-024 parents are covered for #2119 (interface, explicit implementation, extension). No member kinds are rewritten. No position re-resolution. Joined and multi-line forms are tested. No key/value layout.
- FC-028: `FormatNode` and `FormatNodeInDocumentAsync` (RH5110) are both tested.
- FC-031: both new summaries, the `SpacingPolicy` summary, and the two changed test summaries describe the new behavior.
- FC-032: the implementer ran the full formatter, analyzer, CLI, and architecture suites after the change. The validator re-runs the default set.
- FC-037: not a text-only change.
- FC-038–FC-043: no unsupported shape is declared or touched. The precheck is unchanged and no phase produces a declared shape from a space.
- FC-044: the rule reads token kinds the parser computed. It models nothing.
- Matrices: *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element* do not apply, because nothing is removed, moved, built, or picked. *Trivia in a gap* and *Parents of the handled node* are covered by the tests in handover 05 and by my probes. *Tab width* does not apply, because the phase sees no tabs (FMT-PIPE-019).

### Architecture findings
_None._

### Hints
- Check 10: every changed expected value is covered. The RH5110 fix, the `FormatNode` rows, and all formatter outputs fall under maintainer answers Q1 A and batch 2 A, recorded in `00-lead.md` and the change doc's `Decisions`. No rule page changed.
- Check 11: no special case. Each rule is one cheap token-kind check, and the spec decides that by principle.

### Follow-up candidates
_None_ beyond the lead's existing `case`-literal candidate.

## thoenissen/Reihitsu#2119

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| — | — | — | — | – | — | None. | — |

### Guard scope
See the FMT-SPACE-032 row under #2115. Its span is the `checked` token of an operator head, decided by parent kind. That agrees with the FMT-BREAK-057 classification in `JoinedGapUtilities.GetGap`. The identity check against `.CheckedKeyword` is redundant, because a `checked` whose parent is one of the two declarations is always that declaration's `CheckedKeyword`. It is harmless.

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Spaces behind an operator head's `checked` | `rg CheckedKeyword src` → `CheckedOperatorSpacingRule` (spacing) and `JoinedGapUtilities.cs:182` (whether the line-break phase joins the gap, not its spaces) | one owner per decision |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CheckedOperatorSpacingTests` changed-output tests (spec examples, 7 operator tokens, conversion words, every parent, comments, wrapped parameter) | exact output, LF and CRLF, second pass, phase stability | `checked+` kept, a wrong column on the wrapped line, instability | `AssertRuleResult` | adequate |
| `CheckedOutsideAnOperatorHeadKeepsItsGap` | `checked(…)`, `unchecked(…)`, the checked statement, and the cref stay | a space inserted there | `AssertRuleResult(input)` | adequate (other side of the parent condition, FC-003) |
| `EndOfLineCommentBehindCheckedKeepsTheLineBreak`, `DirectiveBehindCheckedKeepsTheLineBreak` | the line break kept | joined line | `AssertLineBreakIsKept` | adequate |
| `FormatNodeOnADetachedOperatorHeadWritesTheSpace` | node output equals document output | tight head | exact text, LF and CRLF | adequate |
| `DeclarationHeadKeywordJoinTests.CheckedOperatorKeywordsJoinTheTokensBehindThem` (changed) | joined `checked⏎-` gets the space | `checked-(` | `AssertRuleResult` | adequate. Summary updated |
| `RH3205…VerifyFixKeepsTheCheckedOfTheOperatorHeadAsWritten`, `RH3206…VerifyFixKeepsTheCheckedInFrontOfATupleTypeAsWritten` | the fix keeps the head as written (SHARED-BODY-003, unchanged requirement) | `checked +` / `checked (int, int)` in the fix result | `Verify` (batch base) | adequate. The expected value is demanded by unchanged SHARED-BODY-003 (check 10) |

### Failure classes dismissed
As under #2115. In addition:
- FC-024: parents are covered (class, struct, interface `static abstract`, explicit interface implementation, extension block), and I probed the explicit-interface conversion.
- FC-013: RH6017's existing formatter test already holds `operator checked ++` as output.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

- Lane check: confirmed `behavior-change`.
- Scope: every changed path is a formatter spacing rule, its spec and change doc, its tests, or the run's work files. No edit outside the run.
- Comments (check 8): no `TODO`, no tracker reference in added source or test lines (`git diff … | rg "TODO|#21xx|issue #|PR #"` is empty).
- Tests not re-run. I relied on handover 06 (full formatter, analyzer, CLI, and architecture suites green after the change, except the two disputed tests that were later corrected) and on handovers 07, 09, and 10. No finding turns on a test run.
