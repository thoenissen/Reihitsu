Role: test implementer
Commit: c9bb34d
Verdict: tests written

Repair round 2, decision 21 in 00-lead.md: pin answer 3A for auditor finding 1 (14-auditor.md). My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from answer 3A: a lambda's own `param:` or `typevar:` list followed by a line break is joined onto the lambda's line and the surrounding list returns to one line; a list with no target, with `return:`, or with `method:` keeps the output it has on `main`. The tests carry the IDs the auditor's finding names, FMT-BREAK-012 and FMT-BREAK-062. The spec author is writing the requirement text in parallel, so I did not read the amended wording. I did not touch `sdd/specs` or `sdd/changes`.

All tests are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParameterAttributeJoinInsideListTests.cs` and use `AssertRuleResult`. That helper checks LF and CRLF, asserts the exact first pass, then checks the second pass and phase stability.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| ParamTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head; fails on `main` f487f27 (`M([param: A] (int a) => a,⏎  y);`) |
| TypevarTargetedLambdaAttributeListJoinLeavesTheArgumentListOnOneLine | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head; fails on `main` (wrapped) |
| ParamTargetedAttributeListOfALambdaWithAnExplicitReturnTypeJoinLeavesTheArgumentListOnOneLine | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head; fails on `main` (wrapped) |
| ParamTargetedAttributeListOfALambdaInALaterArgumentJoinLeavesTheArgumentListOnOneLine (lambda as the last argument and as the middle argument) | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head; fails on `main` (`M(y,⏎  [param: A] (int a) => a);`) |
| UntargetedLambdaAttributeListKeepsTheLineBreakAndTheArgumentListWrapped (holding neighbour) | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head and `main` |
| ReturnTargetedLambdaAttributeListKeepsTheLineBreakAndTheArgumentListWrapped (holding neighbour) | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head and `main` |
| MethodTargetedLambdaAttributeListKeepsTheLineBreakAndTheArgumentListWrapped (holding neighbour) | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head and `main` |
| ParamTargetedAttributeListOfALambdaInAnIndexListJoinLeavesTheIndexListOnOneLine (holding neighbour, already one line on `main`) | FMT-BREAK-012, FMT-BREAK-062 | AssertRuleResult | passes on head and `main` |

Answer 3A requires no code change, and head 83a2a7a already produces every expected value. So I checked that each test fails for the right reason by running the new tests on a temporary `main` worktree (f487f27) with this test file copied in. Four tests failed there, each on the wrapped argument list and nothing else. The four holding neighbours passed. I then removed the worktree.

## Scenarios (bug fix)
_N/A (repair pass)._

## Not covered, and why
- An unknown target specifier (`[foo: A]⏎(int a) => a, y`): the auditor saw it hold (wrapped on both `main` and head). The compiler warns that the target is invalid (CS0658). It is a rare input class (`sdd/policy.md`, *Code-fix coverage*), and answer 3A names only `param:`/`typevar:` (joined) and plain/`return:`/`method:` (kept). I wrote no test for it.
- The lambda's own list with no line break behind it, where the formatter inserts one: `LambdaWithItsOwnAttributeListKeepsTheArgumentListWrapped` already pins that (`[X]` with no target).
- A line break the input writes between arguments behind the joined lambda (`M([param: A]⏎(int a) => a,⏎y)`): that line break is not a join. It stays under the existing FMT-BREAK-012 behavior, and the run does not change it. Probed on head: the list stays wrapped.
- CRLF: `AssertRuleResult` runs both line endings for every test.
- Comment or directive in the gap behind the lambda's own list: the placement is refused across a comment or directive (auditor's *Guard scope*, (a)), and the existing gap tests in this class cover the same guard for a parameter's list. The 3A class adds no new condition there.

## Commands
```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ParameterAttributeJoinInsideListTests"
```
On head 83a2a7a plus this commit: 42 passed, 0 failed. On `main` f487f27 with the file copied in, filtered to the eight new tests: 4 failed (the four 3A tests), 4 passed.

## Follow-up candidates
_None._
