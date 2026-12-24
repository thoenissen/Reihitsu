Role: cleaner
Commit: 3fe6905
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the 5 files of `git diff --name-only 7705e2b HEAD -- '*.cs'`: "Formatted 0 of 5 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): "Build succeeded. 0 Warning(s) 0 Error(s)".
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110|FullyQualifiedName~RH5404"`: 921 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests|FullyQualifiedName~DeclarationClosingBraceSemicolon"`: 150 passed, 0 failed.
- `scripts/test.sh --project core --filter "FullyQualifiedName~EmptyTypeDeclarationSemicolon"`: 30 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.

## Follow-up candidates
_None._
