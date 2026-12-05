Role: implementer
Commit: 70cefaf
Verdict: #1927: tests pass; #1905, #1875, #1876: tests pass (nothing to do in this pass)

Lane: behavior change. Worklist from the lead: FMT-SPACE-029 (answer 15B), decision 12 (delete the comment carry in front of an expression body's `;`, keep the directive carry), and confirm the RH3209/RH3210 no-fix tests (decision 11). I worked from `00-lead.md`, `08-implementer.md`, `09-spec-author.md`, `10-test-implementer.md`, and the specs. My prompt carried no intended fix beyond the lead's recorded decisions, no suspected cause, and no hoped-for verdict.

## thoenissen/Reihitsu#1927

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/ForEachInSpacingRule.cs` (new) | `ISpacingRule` that returns 1 when the right token is the `InKeyword` of a `CommonForEachStatementSyntax` (`foreach` and `await foreach`), whatever the left token is; `null` otherwise. The query `in` (parent `FromClauseSyntax`/`JoinClauseSyntax`) is not matched | FMT-SPACE-029 |
| `src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Utilities/SpacingPolicy.cs` | Rule appended last to `_rules`; the order summary names it | FMT-SPACE-002 (rule order) |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Utilities/ExpressionBodyToBlockConverter.cs` | `ExtractSignificantTrivia` now keeps only directive and disabled-text trivia (`IsCommentTrivia` half of the predicate removed); summaries of `CreateBlock` (`semicolonToken` param), `CreateStatement`, and `ExtractSignificantTrivia` rewritten to the new code (FC-031) | FMT-STRUCT-006 (amended), FMT-STRUCT-007, FMT-UNSUP-017 |

RH3209/RH3210 (decision 11): no production change. The provider as it is withholds the fix; `DelimitedCommentInFrontOfTheReturnSemicolonOnTheExpressionsLineWithholdsFix` (both classes) and the changed `DelimitedCommentTrailingTheExpressionStaysBehindIt` pass.

### Policy owners
- Space in front of a `foreach`'s `in`: `rg -n "InKeyword" src/Reihitsu.Formatter/Pipeline/HorizontalSpacing` — only `PrefixKeywordSpacingRule` (lines 40–42), which owns the space *behind* `in` (FMT-SPACE-024) and decides the pair `in` + next token; it never sees `in` as the right token. No other owner of the left side; the new rule is the only one.
- Carry of the expression body `;`'s leading trivia: `rg -n "ExtractSignificantTrivia" src` — only `ExpressionBodyToBlockConverter`. `ControlFlowBraceTransform` has its own comment handling for a different gap (control-flow braces), not this one.

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 10 files changed, 442 insertions(+), 120 deletions(-). This pass: 3 files, 44 insertions, 14 deletions. New type: `ForEachInSpacingRule` (internal sealed, one more `ISpacingRule`).

### Deleted special cases
- `ExpressionBodyToBlockConverter.ExtractSignificantTrivia`: the `SyntaxTriviaUtilities.IsCommentTrivia(trivia)` arm of `hasSignificantTrivia` — fulfills the change doc's *Special cases, Deleted* entry "the carry of a comment from in front of an expression body's `;` to the created statement's `;`" (decision 12). The directive and disabled-text carry stays (answer 12B). No further special case found.

### Tests run
```shell
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ForEachInSpacingTests|FullyQualifiedName~ExpressionBodyDirectiveGuardTests|FullyQualifiedName~ContinuationJoinTests"
# Passed!  - Failed: 0, Passed: 87, Skipped: 0, Total: 87
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3209GetOnlyProperties|FullyQualifiedName~RH3210GetOnlyIndexers|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"
# Passed!  - Failed: 0, Passed: 199, Skipped: 0, Total: 199
```

### Disputed tests or scope
- Spec code owner (for the spec author; I did not edit specs): the new type `ForEachInSpacingRule` belongs in the `Code owners` row of `sdd/specs/formatter/horizontal-spacing.md` and wherever `sdd/specs/README.md` lists the spacing rule types, as `09-spec-author.md` (*Internal choices*) anticipated. `SpecConsistencyTests` pass without it (the architecture project passes 282/282), so nothing fails today.

### Architecture findings
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#1905

Nothing to do in this pass: the worklist touches no qualified-name requirement.

## thoenissen/Reihitsu#1875

Nothing to do in this pass: the worklist touches no postfix-operator requirement.

## thoenissen/Reihitsu#1876

Nothing to do in this pass: the worklist touches no array-rank or `stackalloc` requirement.

## Whole run

- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project formatter`: Passed, 0 failed, 8508 passed.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, 0 failed, 13865 passed.
- `scripts/test.sh --configuration Debug --project architecture`: Passed, 0 failed, 282 passed.
- The three changed source files were run through `scripts/format.sh`; `--check` reports nothing to format.
