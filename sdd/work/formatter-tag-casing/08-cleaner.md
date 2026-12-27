Role: cleaner
Commit: 769b9f6
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the 17 C# files of `git diff --name-only origin/main...HEAD -- '*.cs'`: `Formatted 0 of 17 file(s).`

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`

| Command (`scripts/test.sh`) | Result |
|---|---|
| `--project core --filter "FullyQualifiedName~DocumentationCommentUtilitiesTests"` | 107 passed, 0 failed |
| `--project formatter --filter "FullyQualifiedName~DocumentationComment\|FullyQualifiedName~DocumentationElement\|FullyQualifiedName~DocumentationAdjacent\|FullyQualifiedName~DocumentationCode\|FullyQualifiedName~DocumentationInline\|FullyQualifiedName~DocumentationSummary\|FullyQualifiedName~DocCommentElement"` | 2184 passed, 0 failed |
| `--project analyzer --filter "(FullyQualifiedName~RH8205\|FullyQualifiedName~RH8305\|FullyQualifiedName~RH8307)&TestCategory!=Cost"` | 258 passed, 0 failed |

## Follow-up candidates
_None._
