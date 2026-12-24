Role: cleaner
Commit: 075c1a3 (base; this handover is the commit on top of it)
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was handed to me.

## Formatted
_None._ `scripts/format.sh --force` over the 4 `.cs` files the run changed since f70b560 (`CognitiveComplexityWalker.cs`, `PlaygroundComplexityCounter.cs`, `PlaygroundUnknownNames.cs`, `ComplexityUnknownTypeTests.cs`): "Formatted 0 of 4 file(s)." `PlaygroundUnknownTypes.cs` is deleted. The C# files that arrived only with the merge of `origin/main` (075c1a3) were not formatted; the build covers them.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project playground --no-build`: 514 passed, 0 failed.
- `scripts/test.sh --project analyzer --no-build --filter "FullyQualifiedName~RH2009"`: 213 passed, 0 failed.
- `scripts/test.sh --project architecture --no-build`: 368 passed, 0 failed.

## Follow-up candidates
_None._
