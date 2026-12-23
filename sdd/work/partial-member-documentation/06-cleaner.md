Role: cleaner
Commit: fcb5b438a93d1540856a72df049dcdac3ff8b252
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the four changed C# files: 0 of 4 formatted.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| CS0419 ambiguous cref `TryGetParts` | `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs`, remarks of `GetReportedPart` | The cref names the `ISymbol` overload's parameter list |
| IDE0005 unnecessary using | `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.cs` | Removed `using System.Threading;` |
| IDE0005 unnecessary using | same file | Removed `using Microsoft.CodeAnalysis.CSharp;` |

## Unresolved
_None._

## Checks
- First `scripts/build.sh` on 6f342f10253c52d1817537288b57ee508109ea91: 3 errors (the warnings above). After the change: `Build succeeded. 0 Warning(s) 0 Error(s)`.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PartialMember|FullyQualifiedName~RH8203|FullyQualifiedName~XmlDocumentationExpanderTests"`: `Passed!  - Failed: 0, Passed: 121, Skipped: 0, Total: 121`.

## Follow-up candidates
_None._
