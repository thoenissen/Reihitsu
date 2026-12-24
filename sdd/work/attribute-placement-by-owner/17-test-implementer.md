Role: test implementer
Commit: 4eac5bc5
Verdict: tests written

Merge of `origin/main` (a957f4a0) into the branch. No test was added or changed, and no production code was edited by hand.

The one conflict was in `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`: both sides had added a helper at the same place. Both are kept unchanged: `VerifyFixAllInOneIterationWithEndOfLine` with `singleFixCount` (`main`) next to its overload, then `VerifyEachFixAllApplicationWithEndOfLine` (this branch). Against either parent, the file only gains lines.

## Tests

| Run on the merged tree | Result |
|---|---|
| `scripts/build.sh` (Release) | 0 warnings, 0 errors |
| RH55 classes | 1016 passed, 0 failed |
| RH8107 and RH8202 | 131 passed, 0 failed |
| Architecture tests | 368 passed, 0 failed |

## Not covered, and why

- **Other classes that use the older helpers of the file:** those helpers did not change; the validator's default run covers them.
- **Cost tests, among them `main`'s new `DocumentationElementRemovalRulesAnalysisCostTests`:** `--project analyzer` leaves them out, and they do not use the merged helpers.

## Commands

```shell
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~.RH55"
scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~.RH8107|FullyQualifiedName~.RH8202"
scripts/test.sh --no-build --project architecture
```

## Follow-up candidates

_None._
