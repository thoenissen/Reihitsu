Role: test implementer
Commit: the commit that adds this file (production code equal to f403255)
Verdict: tests written

Direct tests for `GetNestedConditional` and `GetOuterConditional` (row 6 of *Decisions taken*). The prompt named the production commit and its two methods, but no suspected cause or hoped-for verdict. The expected values come from RH5308-001, FMT-BREAK-018, and the documentation comments of the two methods.

The methods exist, so every test passes: `~SyntaxNodeUtilitiesTests` 148 of 148 (119 before, 29 new cases), `--project architecture` 367 of 367.

To see the tests fail, five wrong versions of the methods were run in a disposable clone, never committed: taking away one pair of parentheses only (each method), accepting a piece of a branch (each method), and accepting the condition (`GetOuterConditional`). Each failed 2 to 6 of the 29 cases, in the test meant for it. `GetOuterConditionalGoesOneLevelUp` was not among the failing ones; no version that returns the outermost conditional was run.

## Tests

All are in `tests/Reihitsu.Core.Test/SyntaxNodeUtilitiesTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `GetNestedConditionalReturnsTheConditionalABranchConsistsOf` (4 rows, each as `true` and `false` branch: no, one, and two pairs of parentheses, and line breaks in the gaps) | FMT-BREAK-018, RH5308-001 | `Assert.AreSame` | pass |
| `GetNestedConditionalReturnsNullForABranchThatIsNoConditional` (8 rows, each as `true` and `false` branch: no conditional, operand, argument, cast, lambda, anonymous method) | FMT-BREAK-018, RH5308-001 | `Assert.IsNull` | pass |
| `GetOuterConditionalReturnsTheConditionalWithTheBranch` (6 rows: both branches, no, one, and two pairs) | FMT-BREAK-018, RH5308-001 | `Assert.AreSame` | pass |
| `GetOuterConditionalGoesOneLevelUp` (three levels) | RH5308-001 | `Assert.AreSame` | pass |
| `GetOuterConditionalReturnsNullForAnOutermostConditional` (10 rows: alone, in the condition, a piece of a branch) | FMT-BREAK-018, RH5308-001 | `Assert.IsNull` | pass |

## Scenarios (bug fix)

_N/A_ (behavior change).

## Not covered, and why

- A `null` argument: neither the documentation comments nor a requirement states a result for it.
- Line endings and trivia: both methods read node kinds and parents only, no token or trivia. Layout under LF and CRLF is pinned in `06-test-implementer.md` and the formatter tests it names.
- Cost of many pairs: `ConditionalInManyPairsOfParenthesesIsCheckedInLinearTime` covers it through the analyzer.

## Commands

```shell
scripts/test.sh --project core --filter "FullyQualifiedName~SyntaxNodeUtilitiesTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
