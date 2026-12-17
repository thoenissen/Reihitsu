Role: validator
Commit: bd642cf1416a0988bc5b60264e7e91c5d76f4285
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | failed | Analyzer 16715 passed, 0 failed, 0 skipped; Formatter 10279 passed, 0 failed; Core 1007 passed, 0 failed; Cli 509 passed, 0 failed, 1 skipped; ArchitectureTests 301 passed, 1 failed (302 total) |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

## Failures
- `Reihitsu.ArchitectureTests.Formatter.PhaseOwnershipDocumentationTests.EveryGuardNameInOwnershipMapResolves` (tests/Reihitsu.ArchitectureTests/Formatter/PhaseOwnershipDocumentationTests.cs:127)

Assertion output, verbatim:
```
Assertion failed. Expected collection to be empty.
Every name in the guard column of the phase ownership map must resolve:
  `PrecheckPhase`: `ref` resolves to no declaration in Reihitsu.Formatter or a project it references, and to no SyntaxKind member
  `PrecheckPhase`: `scoped` resolves to no declaration in Reihitsu.Formatter or a project it references, and to no SyntaxKind member

expected count: 0
actual count:   2

Assert.IsEmpty(findings)
```

## Log
/tmp/validator-logs/test.log (default run, full output)
/tmp/validator-logs/build.log (build)
/tmp/validator-logs/linecount.log (line-count rows)
