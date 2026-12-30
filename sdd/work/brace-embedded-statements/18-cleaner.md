Role: cleaner
Commit: 07a29c5
Verdict: clean

Repair round 1.

## Formatted
_None._ (8 C# files passed in one call, 0 changed.) The three `Reihitsu.Tooling` files changed since 47922b6 come from `main` (801420c), not from this run, and were not passed.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~EmbeddedStatement|FullyQualifiedName~StructuralTransformSeparator"`: 144 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"`: 282 passed, 0 failed.

## Follow-up candidates
_None._
