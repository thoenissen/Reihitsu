Role: test implementer
Commit: the commit that adds this handover
Verdict: tests written

Repair round 2 (CI repair). Root cause: the test is wrong, not production. The parameter-list input was about eight times larger than every other cost test's input, so a linear check had no margin against the 3 s budget when the suite runs in parallel under `dotnet-coverage` in the `sonarcloud` job.

## Root cause and measurements

`LongParameterListOfGenericTypesIsCheckedWithinBudget` used `ElementCount = 20000` parameters, each `List<List<Dictionary<int, string>>> pN`. That is 460,018 nodes and tokens in the member. `LongListPrecheckCostTests` checks about 90k.

Times of `ReihitsuFormatter.FindUnsupportedSyntax(member)` ("node") and `FormatSyntaxTree` of the document with the shape ("doc"), from a temporary probe test that has since been deleted:

| Setting | n=5000 node / doc | n=10000 | n=20000 | n=40000 |
|---|---|---|---|---|
| Branch, alone, warm | 104 / 263 ms | 77 / 87 ms | 186 / 440 ms | 359 / 811 ms |
| Branch, alone, under dotnet-coverage, warm | 63 / 244 ms | 83 / 102 ms | 202 / 401 ms | 482 / 873 ms |
| Branch, inside the full Formatter suite, `-m`, under dotnet-coverage (CI command), cold / warm | 973 / 946, 578 / 772 ms | 1711 / 2020, 1200 / 1608 ms | **3251** / 3668, 2280 / 1330 ms | 5109 / 6423, 2012 / 2591 ms |
| `main`, alone, warm (node only; main does not refuse) | 20 ms | 43 ms | 96 ms | 360 ms |

- The cost grows linearly with n. It is the same with and without coverage. Running inside the parallel suite (4 cores here, MSTest `Workers = 0`, method-level) makes it 10 to 15 times slower. That reproduces the CI failure: 3.25 s, against 3.13 s in CI.
- A quadratic walk would be one pass over all tokens of the parameter list from each parameter. Measured alone and warm, it takes 4.2 s at n=2500 (87.6M steps) and 15.4 s at n=5000 (350M steps). So n=5000 still tells a linear check from a quadratic one, by about 5 times the budget on a fast unloaded machine.
- Observation, not a finding: compared with `main`, the branch roughly doubles the node-level precheck time on this input (96 ms to 186 ms warm at n=20000). The new FMT-UNSUP-024 check does linear work for every descendant. This is a constant factor, not a change in how the cost grows.

## Repair

`tests/Reihitsu.Formatter.Test/Regression/Precheck/DeclarationTypePrecheckCostTests.cs`: the parameter list now has its own constant, `ParameterCount = 5000`, with a comment that explains the size. The tuple test keeps `ElementCount = 20000`. Nothing is skipped and no assertion or budget changed. The full Formatter suite, run with the CI command under dotnet-coverage, passes (9596/9596).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclarationTypePrecheckCostTests.LongParameterListOfGenericTypesIsCheckedWithinBudget` (resized) | FMT-UNSUP-024 | `ReihitsuFormatter.FindUnsupportedSyntax` / `FormatSyntaxTree` with a stopwatch | pass |

## Scenarios (bug fix)
Not applicable (CI repair).

## Not covered, and why
No new test. The other three tests in the class have inputs that are about ten times smaller and passed in CI. They were not changed.

## Commands
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationTypePrecheckCostTests"
CI-equivalent: dotnet-coverage collect "dotnet test tests/Reihitsu.Formatter.Test/Reihitsu.Formatter.Test.csproj --no-build --configuration Release -m --blame-hang-timeout 10min --blame-hang-dump-type none" -f xml -o cov.xml

## Follow-up candidates
- Optional: the FMT-UNSUP-024 check calls two type switches and `GetDeclaredType` on every descendant, which doubles the node-level precheck time on parameter-heavy input. A cheaper dispatch, for example only on nodes that own a type, could win that back. This is not needed for correctness or the budget.
