Role: cleaner
Commit: 16c618b
Verdict: clean

## Formatted
_None._ (0 of the 7 changed C# files changed by the format command)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| S3267 | `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer.cs` line 239, `PushElements` | the `if` inside the `foreach` moved into a `Where` on the enumerated list; same elements, same order, one pass |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `--project analyzer --filter "FullyQualifiedName~RH8205|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 98 passed, 0 failed
- `--project cost --filter "FullyQualifiedName~RH8205"`: 10 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed

## Follow-up candidates
_None._
