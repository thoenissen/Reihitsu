Role: test implementer
Commit: 2268a02
Verdict: tests written

This pass follows `00-lead.md` Decision 18 and writes the two RH3004-013 tests that `21-spec-author.md` (08bb914) asked for. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The expected values come from the new RH3004-013 example "Code whose target type does not bind, or is not a delegate type" in `sdd/specs/analyzer/RH3004.md`. Both tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, placed after `SpecExampleOperandOfAnAmbiguousUserDefinedOperatorKeepsTheFixAndTheError`, the neighbouring pre-existing-error example.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleAnonymousMethodWhoseTargetTypeDoesNotBindIsReportedWithoutACodeFix (`Func<int, int> a = delegate…` without `using System;`, `{\|CS0246:Func<int, int>\|}` marked) | RH3004-013 | `VerifyNoCodeFixIsOffered` | pass |
| SpecExampleAnonymousMethodWhoseTargetTypeIsNotADelegateTypeIsReportedWithoutACodeFix (`int b = delegate…`, CS1660 marked on the `delegate` keyword, which is where the compiler reports it, the same span as RH3004) | RH3004-013 | `VerifyNoCodeFixIsOffered` | pass |

Both tests pass on the head (7209a15 + tests). I copied the test file into a temporary worktree at 27b891c, the commit before the shared binding check (`20-implementer.md`), and ran both tests there. Both failed on their assertion, "No code fix may be offered for the diagnostic at …", and not on compilation or markup. The worktree has been removed.

## Scenarios (bug fix)
_Not a bug-fix reproduction; architecture route._

## Not covered, and why
- **The near side** (`using System;`, fix offered): RH3004-003's tests cover it (`21-spec-author.md`), and `RuleDocumentationExampleTests` covers the rule page example, which now has `using System;`.
- **CRLF, trivia, and formatter parity**: the requirement decides only whether a fix is offered, and no fix output is involved.
- **Both lines in one fixture**: one test per line, as the spec author asked, so each compiler error is pinned on its own.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests.SpecExampleAnonymousMethodWhoseTargetType"
scripts/test.sh --project analyzer
```

Full analyzer project, Debug, on the head with these tests: `Passed! - Failed: 0, Passed: 14419, Total: 14419`.

## Follow-up candidates
_None._
