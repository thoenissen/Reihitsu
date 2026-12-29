Role: implementer
Commit: b13de78
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer.cs` | Compares the line on which the predecessor ends; a compilation-unit action checks the top-level statements through the same loop | RH5103-001, RH5103-002 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider.cs` | `GetPreviousStatement` also knows the top-level statements; the reported node is looked up as the innermost one, because a `GlobalStatementSyntax` has the span of its statement | RH5103-003, RH5103-004 |

Not changed: `BlankLineCodeFixUtilities.GetMovedStatementIndentation` already gives a top-level statement no indentation; the check of the block's brace line (RH5103-005) already reads the line on which the predecessor starts.

## Policy owners
- Predecessor in the list, empty statements skipped: `rg -n "EmptyStatementSyntax" src -g '*.cs'` and `rg -n "GetPreviousStatement" src -g '*.cs'`. The RH5103 analyzer (`AnalyzeStatements`) and the RH5103 fix (`GetPreviousStatement`) each hold it, as before this run. RH5019, RH5021, and RH5029 have a `GetPreviousStatement` of their own, which does not skip empty statements and is another policy.
- Column of a moved statement: `rg -n "GetMovedStatementIndentation" src -g '*.cs'`: one owner, `BlankLineCodeFixUtilities`, reused.

## Production diff size
 2 files changed, 42 insertions(+), 22 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
All in Debug.
- Before the change, `--project analyzer --filter "FullyQualifiedName~RH5103"`: 54 failed, 167 passed, as handed over. The cost test was not run before the change.
- `--project analyzer --filter "FullyQualifiedName~RH5103|FullyQualifiedName~RH5104|FullyQualifiedName~RH5011"`: 708 passed
- `--project cost --filter "FullyQualifiedName~RH5103"`: 1 passed
- `--project architecture`: 368 passed
- `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 0 failed, 16 passed

## Disputed tests or scope
_None._

## Architecture findings
_None_ that causes a defect. Cleanup candidate, older than this run: the RH5103 analyzer and its fix each walk the lists and skip empty statements to find the predecessor. The change adds the top-level list to both; the tests show no input on which they disagree.

## Follow-up candidates
_None._
