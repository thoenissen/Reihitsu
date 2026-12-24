Role: cleaner
Commit: 8ef1fbd
Verdict: clean

## Formatted
_None._ The format command ran over the 10 changed C# files of `origin/main...HEAD` (`origin/main` at 487bdf7), after the merge 8ef1fbd.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh <10 files>`: `Formatted 0 of 10 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8107Void|FullyQualifiedName~RH8202Value|FullyQualifiedName~DirectDocumentationSyntaxChecker|FullyQualifiedName~RH8106"`: 145 passed, 0 failed.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationElementRemovalRules"`: 4 passed, 0 failed.

## Follow-up candidates
_None._
