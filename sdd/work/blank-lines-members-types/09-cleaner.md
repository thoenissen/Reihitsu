Role: cleaner
Commit: c10db01c
Verdict: behavior finding

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh --force` over the 118 changed C# files: "Formatted 0 of 118 file(s)".

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
Not a warning: three existing tests in `tests/Reihitsu.Formatter.Test/Unit/BlankLines/BlankLinePhaseDocumentationCommentTests.cs` fail (Release and Debug), each with output one character longer than expected (an extra line break):
- `InsertsNoLineBreakInFrontOfSingleLineDocumentationBehindField`
- `InsertsNoLineBreakInFrontOfDelimitedDocumentationEndingFieldLine`
- `StructuralTransformThenBlankLine`
That file was not touched by the test implementer, so the implementer's new member subphase very likely changes their output (blank line between field and documented member). Left as is; for the implementer/lead to decide whether the code or the tests/spec are wrong.

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine"`: Failed 3, Passed 995, Total 998 (same in Debug).

## Follow-up candidates
_None._
