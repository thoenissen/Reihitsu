Role: cleaner
Commit: d55243895b269ea50ead6ce23cf5e698fb6cba58
Verdict: clean

The prompt carried no suspected cause or hoped-for verdict. The commit holds the only change of this step: the ID in two documentation comments of `src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs`, SHARED-DOC-020 to SHARED-DOC-022.

## Formatted
_None._ (`scripts/format.sh` over the 7 C# files that differ from `main` (e810b121): "Formatted 0 of 7 file(s).")

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Documentation"`: Passed 1846, Failed 0, Skipped 0.
- `scripts/test.sh --no-build --project architecture`: Passed 367, Failed 0, Skipped 0.

## Follow-up candidates
_None._
