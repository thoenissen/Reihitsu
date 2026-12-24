Role: implementer
Commit: f403255
Verdict: tests pass

The prompt carried no suspected cause or hoped-for verdict; the shared owner is row 4 of *Decisions taken*. Before the change, 77 of 261 `~RH5308` tests failed, as handed over.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | New `GetNestedConditional` (branch to nested conditional; moved from the formatter) and `GetOuterConditional` (its inverse, one step up; a conditional in the condition is not nested) | FMT-BREAK-018, RH5308-001 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5308…Analyzer.cs` | Skips every nested conditional, in parentheses or not, and reaches it from the outermost one; one in parentheses takes its columns from its own condition (`GetOperatorColumn`) | RH5308-001, -002, -003, -008 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5308…CodeFixProvider.cs` | Formats the outermost conditional through parentheses; the parts of a nested conditional in parentheses are its own condition and branches; `IsParenthesizedBranchInJoinedConstruct` deleted | RH5308-004, -005, -007 (retired) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/TernaryLineBreakRewriter.cs` | Private `GetNestedConditional` deleted; `HasNestedConditional` and `BreakNestedConditional` use the shared owner, the latter rebuilding the parentheses from the inside out at constant cost per pair | FMT-BREAK-018, output unchanged |

## Policy owners

`rg -n "is ParenthesizedExpressionSyntax|is ConditionalExpressionSyntax" src -g '*.cs'`:

- What a nested conditional is: `SyntaxNodeUtilities.GetNestedConditional` and `GetOuterConditional` only. `BreakNestedConditional` still walks up the parentheses, only to rebuild them around the conditional the owner found.
- `ConditionalExpressionContributor` (formatter) reads the direct parent and the direct branches. That is another decision: which conditional continues the stair of the one around it, which one in parentheses does not (FMT-INDENT-020). Unchanged.
- `CognitiveComplexityWalker` takes the parentheses from the `false` branch to continue a chain for its score. That is another policy. Unchanged.

## Production diff size

4 files changed, 107 insertions(+), 97 deletions(-). No new type; two new public members in `Reihitsu.Core`.

## Deleted special cases

_N/A._ No shape is declared unsupported. The guard of the retired RH5308-007 is deleted.

## Tests run

All with `scripts/test.sh --configuration Debug`; none failed or was skipped.

| Project | Filter | Passed |
|---|---|---|
| analyzer | `~RH5308` | 261 |
| analyzer | `~Reihitsu.Analyzer.Test.SelfHosting` (the diff touches a rule page) | 16 |
| cost | `~RH5308`, `~Conditional`, `~Ternary` | 4 (Analyzer), 5 (Formatter) |
| formatter | `~ParenthesizedNestedConditionalLayoutTests`, `~ConditionalExpression`, `~UnsupportedConditionalOperatorCommentTests` | 107 |
| formatter | `~NestedConditionalListLayoutTests`, `~TupleLayoutTests`, `~ForHeaderStackedConstructTests`, `~LineBreakRequirementTests` | 343 |
| core | `~SyntaxNodeUtilitiesTests` | 119 |
| architecture | none | 367 |

## Disputed tests or scope

No test is disputed. Scope: the two new public members in `Reihitsu.Core` are what row 4 asks for. No test in `Reihitsu.Core.Test` calls them directly; the RH5308 and formatter tests cover them through their callers.

## Architecture findings

_None._ The finding of `03-skeptic.md` is resolved by row 4.

## Follow-up candidates

_None._
