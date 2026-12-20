Role: implementer
Commit: a478484b0e9a6d83c76db51fc134668e329400ef
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The tests failed as 05-test-implementer.md states before any change: 76 of 260 in the formatter filter, with the Debug build. After the change, every handed-over test passes except one row of `InitializerBraceSpacingTests`. One existing test outside the handed-over filter now fails as well. Both tests assert outputs that the spec contradicts, so neither was changed (see *Disputed tests or scope* under the issues).

Design: every new requirement is one `ISpacingRule` class. The classes are appended to `SpacingPolicy._rules` behind `CheckedOperatorSpacingRule`, in FMT-SPACE-002's order (034, 035, 036, 037, 038, 039, 040, 041). The two extensions of existing requirements, FMT-SPACE-005 and FMT-SPACE-006, extend `NoSpaceSpacingRule`, which owns those requirements at their place in the order. Each rule is a cheap syntactic check: a token kind plus a parent node type. No guard, refusal, or trivia handling was added, because comments in the gaps are applied by the existing `TrailingWhitespaceWriter` path.

## thoenissen/Reihitsu#1440

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/ArgumentListSpacingRule.cs` (new) | 0 spaces in front of the `(` of an `ArgumentListSyntax` whose parent is an invocation, an object creation (`BaseObjectCreationExpressionSyntax`), a constructor initializer, or a `PrimaryConstructorBaseTypeSyntax`; and in front of the `[` of a `BracketedArgumentListSyntax` of an `ElementAccessExpressionSyntax` | FMT-SPACE-034 |
| `.../Rules/KeywordParenthesisSpacingRule.cs` (new) | 0 spaces between a keyword and a `(` that have the same parent, when that parent is a `typeof`, `default`, `sizeof`, `checked`/`unchecked` expression, `__makeref`, `__reftype`, or `__refvalue` | FMT-SPACE-035 |
| `.../Rules/AliasQualifierSpacingRule.cs` (new) | 0 spaces on both sides of a `::` whose parent is an `AliasQualifiedNameSyntax` | FMT-SPACE-036 |
| `.../Rules/NoSpaceSpacingRule.cs` | The angle-bracket checks include `FunctionPointerParameterListSyntax`. The member-access dot check includes `ExplicitInterfaceSpecifierSyntax`. Summaries are updated | FMT-SPACE-005, FMT-SPACE-006 |
| `.../Utilities/SpacingPolicy.cs` | The eight new rules are appended in order, and the order summary is extended | FMT-SPACE-002 |
| `sdd/specs/formatter/horizontal-spacing.md` (header), `sdd/specs/README.md` (FMT-SPACE row) | The eight new rule types are listed under *Code owners* | — |

### Disputed tests or scope
_None for this issue._

## thoenissen/Reihitsu#2179

### Changes
| File | What changed | Requirement |
|---|---|---|
| `.../Rules/InitializerBraceSpacingRule.cs` (new) | 1 space behind a `{` whose parent is an `InitializerExpressionSyntax` or a `PropertyPatternClauseSyntax` | FMT-SPACE-037 |
| `.../Rules/ModifierTupleTypeSpacingRule.cs` (new) | 1 space between a modifier (`JoinedGapUtilities.IsModifier`) and a `(` whose parent is a `TupleTypeSyntax` | FMT-SPACE-038 |
| `.../Rules/SwitchExpressionKeywordSpacingRule.cs` (new) | 1 space in front of a `switch` whose parent is a `SwitchExpressionSyntax` | FMT-SPACE-039 |
| `.../Rules/RangeOperatorSpacingRule.cs` (new) | 0 spaces on both sides of a `..` whose parent is a `RangeExpressionSyntax`. This rule comes after FMT-SPACE-039, so `r.End.. switch` keeps its space | FMT-SPACE-040 |

### Disputed tests or scope

**`InitializerBraceSpacingTests.TokenBehindTheOpeningBraceGetsOneSpace`, row "Implicitly typed stackalloc"** (FMT-SPACE-037):
- The row expects `stackalloc[] {1, 2}` to become `stackalloc[] { 1, 2 }`. The actual output is `stackalloc [] { 1, 2 }`.
- The `{` side of the row is met. The difference is the gap between `stackalloc` and `[`, which FMT-SPACE-024 decides as one space. Its spec example (horizontal-spacing.md, about lines 1408 → 1443) gives `stackalloc[] { 1 }` → `stackalloc [] { 1 }`. `PrefixKeywordSpacingRule` returns 1 for `ImplicitStackAllocArrayCreationExpressionSyntax.StackAllocKeyword`, which was already the behavior on `main`.
- The handover said this row fails today only at the new pair. Before the change, the actual output was `stackalloc [] {1, 2 }`, so the row was failing at two gaps, and one of them is FMT-SPACE-024's.
- The row's expected value contradicts FMT-SPACE-024. Route: test implementer, who either writes `stackalloc [] { 1, 2 }` or uses a different input.

## thoenissen/Reihitsu#2153

### Changes
| File | What changed | Requirement |
|---|---|---|
| `.../Rules/WhenConditionSpacingRule.cs` (new) | 1 space behind a `when` whose parent is a `WhenClauseSyntax` or a `CatchFilterClauseSyntax`. The rule is last in the order | FMT-SPACE-041 |
| `.../Rules/WhenSpacingRule.cs` | The summary now names `WhenConditionSpacingRule` as the owner of the gap behind `when` | FMT-SPACE-020 |

### Disputed tests or scope

**`VerbatimIdentifierKeywordSpacingTests.VerbatimStringLiteralBehindAKeywordKeepsItsGap`** (existing test, tagged FMT-SPACE-031; not in the test implementer's filter):
- The test asserts that `case string t when@"y" == t:` stays unchanged.
- FMT-SPACE-041 puts one space behind `when` "whatever that token is", a literal included, so the output is now `when @"y" == t`.
- FMT-SPACE-031's clause (horizontal-spacing.md, about line 1907) says only that a verbatim string literal is not FMT-SPACE-031's. It does not say that the gap is kept.
- The test asserts the pre-change behavior of a gap that FMT-SPACE-041 now decides. Route: test implementer. Either expect `when @"y"`, or move the boundary input to a keyword that no rule spaces.

## Whole run

### Policy owners
- Modifier detection: `rg -n "static bool IsModifier" src` found `JoinedGapUtilities.IsModifier` (`src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs`) and no other owner. It is reused by `ModifierTupleTypeSpacingRule`. It also covers the modifiers of parameters and lambdas, which FMT-SPACE-024 decides first with the same output, and local-declaration modifiers, which cannot stand in front of a tuple type.
- The angle-bracket and member-access-dot checks: `rg -n "TypeParameterListSyntax|QualifiedNameSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` found only `NoSpaceSpacingRule`, which was extended in place.
- `when` clause parents: `rg -n "CatchFilterClauseSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` found only `WhenSpacingRule`, which owns the other side (FMT-SPACE-020).
- Range and spread `..`, the alias `::`, initializer braces, and the switch-expression keyword: `rg -n "RangeExpressionSyntax|ColonColonToken|InitializerExpressionSyntax|SwitchExpressionSyntax" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` found no existing spacing owner before the change.

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 11 files changed, 316 insertions(+), 14 deletions(-).

There are eight new types, all `internal sealed` implementations of `ISpacingRule`: `ArgumentListSpacingRule`, `KeywordParenthesisSpacingRule`, `AliasQualifierSpacingRule`, `InitializerBraceSpacingRule`, `ModifierTupleTypeSpacingRule`, `SwitchExpressionKeywordSpacingRule`, `RangeOperatorSpacingRule`, `WhenConditionSpacingRule`. There is no new public member and no new dependency.

On scope: one type per requirement follows the phase's existing one-rule-per-requirement layout. The alternative was to fold the four no-space requirements into `NoSpaceSpacingRule` and FMT-SPACE-041 into `WhenSpacingRule`. That would have given them earlier places in the order than FMT-SPACE-002 states. The lead decides whether eight types is acceptable.

### Deleted special cases
_N/A._

### Tests run
```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --configuration Debug --project formatter --filter "<the test implementer's 16-class filter, 05-test-implementer.md>"
```
- Before the change: Failed 76, Passed 184, Total 260.
- After the change: Failed 1, Passed 259, Total 260. The failing case is the stackalloc row (disputed).

```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=... scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"
```
Passed 175 of 175.

```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=... scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Spacing"
```
Failed 2, Passed 614, Total 616. The failures are the two disputed tests above.

```shell
SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=... scripts/test.sh --configuration Debug --project architecture
```
Passed 311 of 311.

`scripts/format.sh --force` was run over the changed production files. It formatted `KeywordParenthesisSpacingRule.cs`, aligning the `or` patterns.

### Disputed tests or scope
The two disputed tests are listed under thoenissen/Reihitsu#2179 and thoenissen/Reihitsu#2153. The scope note on the eight new types is under *Production diff size*.

### Architecture findings
_None._

### Follow-up candidates
_None new._

Not a candidate, noted for the auditor: FMT-SPACE-040 can tighten a spread in front of a range, `[.. ..5]` → `[....5]`. The lexer still reads `..`, `..`, `5`, so the tokens are preserved. The output reads poorly, but it is what the spec states.
