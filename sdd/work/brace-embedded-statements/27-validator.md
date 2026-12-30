Role: validator
Commit: 330ffd1
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (formatter, CLI, analyzer and formatter tests, tooling tests) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | failed | Analyzer 25100/25100 passed; Formatter 15301 passed, 1 failed of 15302; Core 1236/1236; Cli 930 passed, 4 skipped, 0 failed; ArchitectureTests 368/368; Tooling 642/642; Playground 332/332 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

## Failures
Reihitsu.Formatter.Test: `Reihitsu.Formatter.Test.Regression.LineBreaks.CodeBehindEmptyStatementTests.EmptyStatementThatEndsAnotherStatementKeepsItsNeighborsAsAnyOtherStatement` (tests/Reihitsu.Formatter.Test/Regression/LineBreaks/CodeBehindEmptyStatementTests.cs:391; helper FormatterTestsBase.cs:667)

```
Assertion failed. Expected strings to be equal.
Strings have different lengths (expected: 208, actual: 238) and differ at 1 location(s). First difference at index 112.
Formatter output mismatch under LF line endings.

expected near: "...      i++;\n\n        while (b)\n        [[<space>]]   ;;\n        i++;\n\n        for (;;)\n..."
actual near:   "...        i++;\n\n        while (b)\n        [[{]]\n            ;\n        }\n\n        ;\n    ..."
difference:    mismatch marked with [[...]]

expected: "class C\n{\n    void M(int i, bool b)\n    {\n        goto y;\n        y: ;;\n        i++;\n\n        while (b)\n            ;;\n        i++;\n\n        for (;;)\n        {\n            ;\n            i++;\n        }\n    }\n}"
actual:   "class C\n{\n    void M(int i, bool b)\n    {\n        goto y;\n        y: ;;\n        i++;\n\n        while (b)\n        {\n            ;\n        }\n\n        ;\n        i++;\n\n        for (;;)\n        {\n            ;\n            i++;\n        }\n    }\n}"

Assert.AreEqual(normalizedExpected, actual)
```

Note: the test's expected output for `while (b) ;;` is not produced; the formatter wraps the empty statement in braces and splits the following `;`. Diagnosis is for the lead and the owning roles.

## Log
/tmp/val-test.log (default run, full output, with `EXIT=1`); /tmp/val-build.log (Release build); /tmp/val-linecount.log (line-count rows).
