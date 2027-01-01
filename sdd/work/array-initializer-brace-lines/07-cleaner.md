Role: cleaner
Commit: 6d01ed1
Verdict: clean

The prompt and the handovers carried no intended fix I had to ignore.

## Formatted
_None._ `scripts/format.sh` over the 14 changed C# files: `Formatted 0 of 14 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): exit 0, 0 Warning(s), 0 Error(s).
- `--project analyzer --filter "FullyQualifiedName~RH5310"`: 112 passed.
- `--project cost --filter "FullyQualifiedName~RH5310|FullyQualifiedName~WrappedListAnalysisCost"`: 16 passed.
- `--project formatter --filter "FullyQualifiedName~ArrayInitializerBrace"`: 79 passed.
- `--project architecture`: 375 passed.

## Follow-up candidates
_None._
