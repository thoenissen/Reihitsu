Role: test implementer
Commit: (this commit; see `git log -1` on branch `claude/lucid-bohr-fns4ou`)
Verdict: tests written

Follow-up to `06-implementer.md`, section *Public signature change breaks one existing test call*: `BlankLineSpacingPolicy.RequiresBlankLineForStatementKind` now takes the previous `StatementSyntax` instead of its `SyntaxKind`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| private helper `RequiresBlankLineForStatementKind(string, string, bool)` in `tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs` (line 636) | none (call adaptation only) | n/a | unchanged: the call now passes `statements[0]` instead of `statements[0].Kind()` |

No test was added or removed, and no expected value or requirement tag changed. A search of `tests/` and `src/` for `RequiresBlankLineForStatementKind(` (excluding `bin/` and `obj/`) finds no other test caller: the five test methods at lines 296, 315, 333, 349, and 365 call the private helper, and the production callers (`BlankLineStatementSpacingRewriter`, RH5021, RH5029, `BlankLineSpacingPolicy.RequiresBlankLineBetweenStatements`) already pass the statement. The `Microsoft.CodeAnalysis.CSharp` using is still needed by the file.

## Scenarios (bug fix)
_Not applicable: call adaptation only._

## Not covered, and why
_None._

## Commands
- `scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.BlankLineSpacingPolicyTests"`: Passed 126, Failed 0.

## Follow-up candidates
_None._
