Role: cleaner
Commit: f8b2cd6
Verdict: clean

## Formatted
_None._ (`scripts/format.sh --force` over the 70 changed `.cs` files: formatted 0 of 70.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project analyzer`, filter `.RH550`, `.RH551`, `.RH552`, `.RH5530`, `.RH5531`, `TargetAttribute`: Passed 971, Failed 0.
- `scripts/test.sh --no-build --project core --filter "FullyQualifiedName~AttributeTargetUtilities"`: Passed 33, Failed 0.
- `scripts/test.sh --no-build --project formatter --filter "FullyQualifiedName~Attribute|FullyQualifiedName~Typevar"`: Passed 672, Failed 0.
- The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Follow-up candidates
_None._
