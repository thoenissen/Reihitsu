Role: test implementer
Commit: 8c45141
Verdict: #2115: tests written; #2119: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-SPACE-031, FMT-SPACE-032, and the accepted change doc. Every new test that asserts a changed output fails at 8c45141, and each one fails only because a space is missing behind the keyword. I checked this mechanically: a diff of each failure's expected text against the actual text shows only inserted single spaces at the pairs the rules decide. For the two anchored tests, the diff also shows the wrapped line's one extra column. Every test that asserts an unchanged output passes at 8c45141.

## thoenissen/Reihitsu#2115

### Tests

All tests in `tests/Reihitsu.Formatter.Test/Regression/Spacing/VerbatimIdentifierKeywordSpacingTests.cs` (new) use `AssertRuleResult`, unless the Helper column says otherwise. `AssertRuleResult` checks LF and CRLF, a second pass, and phase stability.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleKeywordsInFrontOfAVerbatimIdentifierGetOneSpace` | FMT-SPACE-031 (example 1) | `AssertRuleResult` | fail |
| `SpecExampleJoinedWhereGetsTheSpace` | FMT-SPACE-031, FMT-BREAK-037 (example 2); FC-012, FC-027 | `AssertRuleResult` | fail |
| `SpecExampleVarPatternGetsTheSpace` | FMT-SPACE-031 (`var` pattern example; skeptic row 14) | `AssertRuleResult` | fail |
| `SpecExampleKeywordFollowedByItsOwnParenthesisKeepsItsGap` | FMT-SPACE-031 (example 4; FC-003 other side) | `AssertRuleResult` (unchanged) | pass |
| `TypeDeclarationKeywordsGetOneSpace` (file-scoped `namespace`, `struct`, `interface` with variance `in`/`out`, `enum`, `record`, `record struct`, `record class`, `delegate`) | FMT-SPACE-031; FC-016 | `AssertRuleResult` | fail |
| `MemberKeywordInFrontOfAVerbatimIdentifierGetsOneSpace`, 11 rows (`public`, `static`, `readonly`, `const`, `event`, `required`, `public@int`, `public` in front of a return type, `async`, method `where`, delegate `where`) | FMT-SPACE-031; FC-016, FC-023 | `AssertRuleResult` | fail |
| `StatementKeywordsGetOneSpace` (local `const`, `ref`, `ref readonly`, `scoped`, `case … when`, `goto case`, `goto`, switch-arm `when`) | FMT-SPACE-031; FC-016, FC-027 | `AssertRuleResult` | fail |
| `ExternAliasAndUsingStaticGetOneSpace` | FMT-SPACE-031 | `AssertRuleResult` | fail |
| `WhereOfAnExtensionBlockGetsOneSpace` | FMT-SPACE-031; FC-016 | `AssertRuleResult` | fail |
| `KeywordAnEarlierRuleSpacesKeepsOneSpace`, 5 rows (`is`, `as`, `not`, `and`, `or`) | FMT-SPACE-031 (*An earlier rule first*) | `AssertRuleResult` | pass |
| `UsingDirectiveKeywordsAnEarlierRuleSpacesKeepOneSpace` (`global using@`, `using@`) | FMT-SPACE-031 (*An earlier rule first*) | `AssertRuleResult` | pass |
| `IdentifierTokenAndPunctuationInFrontOfAVerbatimIdentifierKeepTheirGaps` (`(@x)`, `new @T[0]`, `nameof(@x)`) | FMT-SPACE-031 (keyword-token condition, other side) | `AssertRuleResult` (unchanged) | pass |
| `VerbatimStringLiteralBehindAKeywordKeepsItsGap` (`case@"y":`) | FMT-SPACE-031 (identifier condition, other side) | `AssertRuleResult` (unchanged) | pass |
| `JoinedModifierAndDeclarationHeadKeywordsGetTheSpace` (`public⏎@T`, `event⏎@Action`, `delegate⏎@T`) | FMT-SPACE-031, FMT-BREAK-041, FMT-BREAK-057; FC-012 | `AssertRuleResult` | fail |
| `BlockCommentBehindTheKeywordKeepsItsPlaceAndTheIdentifierGetsTheSpace`, 2 rows | FMT-SPACE-031, FMT-SPACE-013; FC-019, FC-021 | `AssertRuleResult` | fail |
| `EndOfLineCommentBehindTheKeywordKeepsTheLineBreak` | FMT-SPACE-031 (one-line condition, other side); FC-021 | `AssertLineBreakIsKept` | pass |
| `DirectiveBehindTheKeywordKeepsTheLineBreak` | FMT-SPACE-031; FC-019, FC-020 | `AssertLineBreakIsKept` | pass |
| `WrappedConstraintsFollowTheSpacedFirstConstraint` | FMT-SPACE-031, FMT-INDENT-032 (skeptic row 11) | `AssertRuleResult` | fail |
| `FormatNodeOnADetachedNodeWritesTheSpace`, 3 rows (constraint clause, `goto`, `var` pattern) | FMT-SPACE-031; FC-028 | `ReihitsuFormatter.FormatNode`, LF and CRLF | fail |
| `ConstraintClauseWhereJoinTests.VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (**changed**: `where@V` → `where @V`; `<summary>` updated; tag FMT-SPACE-002 replaced by FMT-SPACE-031) | FMT-BREAK-037, FMT-BREAK-031, FMT-SPACE-031; FC-031, FC-032 | `AssertRuleResult` | fail |
| `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter` (change doc's RH5110 example) | RH5110-003, FMT-SPACE-031; FC-028, FC-032 | `Verify` on `BatchCodeFixTestsBase` | fail |

### Not covered, and why

- Skeptic row 9, `where /** b */@U`: the documentation-comment phase moves the comment onto its own line. That leaves a line break in the gap, which FMT-SPACE-031 does not decide. No requirement decides the column or the space behind the relocated comment, and the lead dropped the observation (decision 3). No test was written.
- Not every reserved keyword has its own row (for example `else@x()`, `do@x()`, `yield return@x`, `throw@e`). The rule is stated by token kind, not by a list, so it is fair to sample one keyword per construct family: namespace and type declarations, member modifiers, constraint clauses, local declarations, jump statements, case labels and guards, patterns, and directives. `return`, `await`, `new`, and `throw` are already spaced by the earlier rules (FMT-SPACE-012, FMT-SPACE-024). `return@x` is in example 1, and `PrefixKeywordSpacingTests` pins `await@u`.
- Already pinned: `static@x`, `async@y`, `ref@x`, `out@y`, `in@z`, `await@u`, and `not@o` in lambdas and arguments (`PrefixKeywordSpacingTests`); the query keywords (`QueryKeywordSpacingTests`); the declaration `var@z = 1;` → `var @z = 1;` (FMT-SPACE-021), pinned inside `SpecExampleVarPatternGetsTheSpace` here; and RH2005's fix of `static public@int` (`RH2005…VerifyFixRemovesAOneLinePublicWithVerbatimTypeBehindPublic`). No new test was added for these.
- A `#pragma` and disabled text (`#if false`) in the gap: the `#if`/`#endif` test covers the directive arm. Every directive ends its line, so the gap holds a line break and the phase does not decide it (*Whitespace in a gap that contains a line break* is out of the spec's scope).
- Matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element* do not apply: no token is removed, no declaration moves, no fix builds a node, and nothing is picked by position.
- FC-013 and FC-014: no analyzer reports either gap (skeptic, *Surfaces*). FC-038 to FC-043: no shape is declared unsupported. FC-006/007/008/009/018/030/036: no code fix changes. Its results change only through the formatter, and `Verify` re-analyzes in one pass. FC-011: no loop.
- `StructuralTransformSeparatorTests` line 840 (`return@a;`) and RH3002's fix test (`return@a;`) assert outputs outside the spacing phase: the structural transform alone, and a fix that does not format. FMT-SPACE-012 already decides `return@x` anyway. Both are left unchanged.

## thoenissen/Reihitsu#2119

### Tests

All tests in `tests/Reihitsu.Formatter.Test/Regression/Spacing/CheckedOperatorSpacingTests.cs` (new) use `AssertRuleResult` (LF and CRLF, second pass, phase stability), unless the Helper column says otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCheckedOfEveryOperatorHeadGetsOneSpace` | FMT-SPACE-032 (example 1, including `checked(a + 1)` unchanged) | `AssertRuleResult` | fail |
| `SpecExampleJoinedCheckedGetsTheSpace` | FMT-SPACE-032, FMT-BREAK-057 (example 2); FC-012, FC-027 | `AssertRuleResult` | fail |
| `CheckedInFrontOfAnOperatorTokenGetsOneSpace`, 7 rows (`*`, `/`, static `++`/`--`, instance `++`/`--`, `-=`) | FMT-SPACE-032 (*Whatever follows*); FC-016 | `AssertRuleResult` | fail |
| `CheckedOfAConversionInFrontOfAWordGetsOneSpace` (`checked   int` → `checked int`; `checked@Q` → `checked @Q`) | FMT-SPACE-032, FMT-SPACE-031 | `AssertRuleResult` | fail |
| `CheckedOfAnOperatorHeadInEveryParentGetsOneSpace` (bodyless static abstract interface operator, explicit implementation `I<C>.operator checked+`, struct, extension block) | FMT-SPACE-032; FC-016, FC-024 | `AssertRuleResult` | fail |
| `CheckedOutsideAnOperatorHeadKeepsItsGap` (`checked(…)`, `unchecked(…)`, the checked statement, `cref="operator checked+(C, C)"`) | FMT-SPACE-032 (operator-head condition, other side) | `AssertRuleResult` (unchanged) | pass |
| `CommentBehindCheckedKeepsItsPlaceAndTheOperatorTokenGetsTheSpace`, 3 rows (`/* c */` direct, `/* c */` between runs, `/** d */`) | FMT-SPACE-032, FMT-SPACE-013, FMT-SPACE-014; FC-019, FC-021 | `AssertRuleResult` | 2 rows fail; the run row passes (it only collapses today) |
| `EndOfLineCommentBehindCheckedKeepsTheLineBreak` | FMT-SPACE-032; FC-021 | `AssertLineBreakIsKept` | pass |
| `DirectiveBehindCheckedKeepsTheLineBreak` | FMT-SPACE-032; FC-019, FC-020 | `AssertLineBreakIsKept` | pass |
| `WrappedParameterFollowsTheSpacedFirstParameter` | FMT-SPACE-032, FMT-INDENT-012 (skeptic row 7) | `AssertRuleResult` | fail |
| `FormatNodeOnADetachedOperatorHeadWritesTheSpace` (operator and tuple conversion) | FMT-SPACE-032; FC-028 | `ReihitsuFormatter.FormatNode`, LF and CRLF, exact text | fail |
| `DeclarationHeadKeywordJoinTests.CheckedOperatorKeywordsJoinTheTokensBehindThem` (**changed**: `checked-(` → `checked -(`; `<summary>` updated; tag FMT-SPACE-032 added) | FMT-BREAK-057, FMT-BREAK-031, FMT-SPACE-032; FC-031, FC-032 | `AssertRuleResult` | fail |
| `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixSpacesTheCheckedOfTheOperatorHead` | FMT-SPACE-032; FC-028, FC-032 | `Verify` on `BatchCodeFixTestsBase` | fail |
| `RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzerTests.VerifyFixSpacesTheCheckedInFrontOfATupleType` | FMT-SPACE-032; FC-028, FC-032 | `Verify` on `BatchCodeFixTestsBase` | fail |

### Not covered, and why

- Already pinned: `RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyFormatterTests` already holds `operator checked ++` as formatter output and must stay green. `RH4116`, `RH2004`, and `RH8034` fixtures already write `operator checked +` / `checked -` spaced. Those are analyzer inputs, which this change leaves unaffected.
- A `#pragma` and disabled text in the gap: the `#if`/`#endif` test covers the directive arm. The reason is the same as under #2115.
- The cref `checked`: pinned unchanged in `CheckedOutsideAnOperatorHeadKeepsItsGap`. No requirement decides documentation-comment text, and the phase does not visit it (`02-spec-author.md`, *Internal choices*).
- Matrices and failure classes that do not apply: as under #2115.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~VerbatimIdentifierKeywordSpacingTests|FullyQualifiedName~CheckedOperatorSpacingTests|FullyQualifiedName~ConstraintClauseWhereJoinTests|FullyQualifiedName~DeclarationHeadKeywordJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixSpacesTheWhereInFrontOfAVerbatimTypeParameter|FullyQualifiedName~VerifyFixSpacesTheCheckedOfTheOperatorHead|FullyQualifiedName~VerifyFixSpacesTheCheckedInFrontOfATupleType"
scripts/test.sh --project architecture
```

At 8c45141 with these tests: formatter filter 42 failed and 54 passed; analyzer filter 3 failed; architecture 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now passes, because FMT-SPACE-031 and FMT-SPACE-032 have tagged tests.

## Follow-up candidates

_None._
