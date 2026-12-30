Role: cleaner
Commit: 9d000c8ce7d6d8fa7ef031c4e7fa5af3aa92bef8
Verdict: clean

## Formatted
- `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineMemberSpacingRewriter.cs`: one comparison in `AreOfOneFieldGroup` wrapped onto two lines. The other seven changed C# files were left unchanged.

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh` (after formatting): Build succeeded, 0 Warning(s), 0 Error(s).
- formatter (`FieldGroup`, `DeclaredNameSpacingTests`, `FieldDeclarationSplitTests`, `BlankLines`): Failed 0, Passed 911, Total 911.
- analyzer (RH5404 and RH7101 classes): Failed 0, Passed 290, Total 290.
- playground (`ComplexityTotalTests`, `ComplexityKeyboardTests`): Failed 0, Passed 30, Total 30.

## Follow-up candidates
_None._
