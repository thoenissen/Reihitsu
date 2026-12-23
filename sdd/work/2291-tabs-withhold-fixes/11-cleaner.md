Role: cleaner
Commit: 30d0a80
Verdict: clean

My prompt carried no intended fix, cause, or verdict.

## Formatted
_None._ One `scripts/format.sh` run with `--force` over the 128 `.cs` files of `git diff --name-only origin/main` (2ad336e): "Formatted 0 of 128 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh` (Release): "Build succeeded. 0 Warning(s) 0 Error(s)".
- `scripts/test.sh --project analyzer --filter <the changed test classes, without the cost class>`: 5,385 passed, 0 failed.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~LayoutOnlyMode|FullyQualifiedName~KeptPart|FullyQualifiedName~RawString"`: 218 passed, 0 failed.
- `scripts/test.sh --project core`: 1,126 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~ReportedTabCheckCostTests"`: 2 passed, 0 failed.

## Not covered
While this pass ran, another agent left uncommitted edits in the tree to `tests/Reihitsu.Analyzer.Test/Naming/RH4103MethodNameCasingAnalyzerTests.cs` and `RH4107ProtectedFieldCasingAnalyzerTests.cs` (and to the change doc; `13-spec-author.md` is untracked). The verdict is for 30d0a80 and does not cover those edits; they were not staged.

## Follow-up candidates
_None._
