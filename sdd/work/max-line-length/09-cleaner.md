Role: cleaner
Commit: see the commit that adds this file
Verdict: clean

The prompt carried no intended fix or verdict.

## Formatted
`tests/Reihitsu.ArchitectureTests/Analyzer/CodeFixMaximumLineLengthTests.cs` (after my edit); the other changed files needed no formatting.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| CS1574 (x73) | cref `FormatNodeInDocumentAsync(Document, SyntaxNode, CancellationToken)` in 26 Formatter test files | cref names the new signature with `, int` |
| MSTEST0049 | CodeFixMaximumLineLengthTests.cs:100 | `TestContext` property; token passed to `ParseText` |
| RH2009 (32 > 15) | CodeFixMaximumLineLengthTests.cs `FindCallsThatDoNotPassTheLargestLength` | per-name body extracted into `CheckName` |
| S3220 | CodeFixMaximumLineLengthTests.cs `IsBuildOutput` | separators held in a static array field |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- architecture: Passed 331, Failed 0. formatter `Unit.ReihitsuFormatter`: Passed 738, Failed 0.
- Not run: the four CLI tests from 07 with the stale `ArgAt` index are not in my scope (test assertions/mocks).

## Follow-up candidates
_None._
