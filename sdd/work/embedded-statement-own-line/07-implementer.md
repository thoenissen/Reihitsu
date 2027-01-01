Role: implementer
Commit: 55ebe3c9
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer.cs` | New rule | RH5120-001, -002, -003, -007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider.cs` | New fix through the layout-only mode; `IsInsideCodeReportedForOneLine` is the one owner of the condition RH5120-008 and RH5121-007 share | RH5120-004, -005, -006, -008 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5121ElseMustStartOnItsOwnLineAnalyzer.cs` | New rule | RH5121-001, -002, -006 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5121ElseMustStartOnItsOwnLineCodeFixProvider.cs` | New fix, a text change of the gap in front of the `else` | RH5121-003, -004, -005, -007 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5403StatementMustNotBeOnSingleLineAnalyzer.cs` | Reports an empty block; the decision moved into `IsReported` | RH5403-001 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5405BracesMustNotBeOmittedAnalyzer.cs`, `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer.cs` | The decision moved into `IsReported`, which the RH5120-008 check reads; what they report is unchanged | RH5120-008 |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | `GetEmbeddedStatement`, the one list of the seven owners | decision 1 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs` | Read that owner; the copies are gone | decision 1 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `Data/FormattingContext.cs` | `FormattingContext.AddsBraces`, off when the target's embedded statement is a part | FMT-PIPE-045 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/StructuralTransformPhase.cs`, `Pipeline/SwitchCaseBraces/SwitchCaseBracePhase.cs` | The two transforms that add braces inside a statement and the switch-case braces are left out when it is off | FMT-PIPE-045 |
| `AnalyzerResources.resx`, `CodeFixResources.resx`, `CodeFixResources.cs` | Texts of the two rules. Fix titles, which no document prescribes: *Move embedded statement to a new line*, *Move else to a new line* (modelled on RH5119) | RH5120, RH5121 |
| `Reihitsu.sln`, `.editorconfig` | The two rule pages; the two severities, as for RH5119 | RH5120, RH5121 |
| `sdd/formatter-architecture.md` | Names `AddsBraces` in the rows of the two phases, and the new owner of the list | FMT-PIPE-045 |
| `squad/deferred/embedded-statement-owner-list-copies.md` | Deleted | decision 1 |

## Policy owners
- **The seven owners of an embedded statement:** `rg -n "LockStatementSyntax" src -g '*.cs'`. Owner: `SyntaxNodeUtilities.GetEmbeddedStatement`. `StatementBlockParentPolicy` (Analyzer) still lists the seven plus `if` and `else` as the parents SHARED-BLOCK-001 names; it is not one of the two copies of decision 1, and I left it. The other hits decide something else about single statement kinds.
- **What RH5403, RH5405, and RH5417 report:** the `IsReported` method of each analyzer; the fixes read it.
- **The column of a label and a comment in front of it:** `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` and `HasCommentInFrontOfLabelAnchor`, reused.
- **Whether a part keeps its lines:** the formatter; the RH5120 fix holds no condition of its own.

## Production diff size
18 files changed, 636 insertions(+), 100 deletions(-) under `src/`. New types: the four of the two rules. New public member: `SyntaxNodeUtilities.GetEmbeddedStatement` (Core).

## Deleted special cases
_N/A._

## Tests run
The analyzer project did not compile before the change, so I did not see its tests fail; I built the production types first and did not rerun the three failing formatter tests before the change either. `06-test-implementer.md` records both states. All runs below are on the committed code, in Release:

- `--project analyzer` with the classes of RH5120, RH5121, RH5204, RH5402 to RH5406, RH5417, the rule orders, and the resource, metadata, and rule-page tests: 1640 passed, 0 failed
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 16 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~EmbeddedStatementRuleCost"`: 5 passed, 0 failed
- `--project formatter` with the layout-only mode, structural transforms, switch-case braces, line breaks, and indentation: 5557 passed, 0 failed
- `--project architecture`: 375 passed, 0 failed
- `scripts/format.sh` on the changed C# files: nothing left to format

I also ran `apply-fix.sh` on two fixtures outside the test suite (an `else while` chain, `do` with `if … else`, a `switch` on one line, nested `else`, a `switch` section on one line), under LF and CRLF; the results agree with the specs as I read them.

## Disputed tests or scope
- New public member in `Reihitsu.Core` with consumers in all three assemblies, as decision 1 asks.
- `RH5405` and `RH5417` analyzers are touched, which no handover names, so that RH5120-008 reads their decision instead of copying it.

## Architecture findings
_None._

## Follow-up candidates
_None._

The prompt carried no intended fix, cause, or hoped-for verdict.
