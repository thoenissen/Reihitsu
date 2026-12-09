Role: test implementer
Commit: 09bdde2
Verdict: tests written

Repair round 1, for `00-lead.md` decisions 9 and 10 (auditor findings #1 and #2) against RH3004-012 as `11-spec-author.md` (e296c5a) widened it. The prompt carried no intended fix, suspected cause, or hoped-for verdict. All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix (changed: the input is now the spec block verbatim, members `a` direct, `b` `( )`, `c` `!` right, `e` `( ! )`, `f` `!` left with `operator -`) | RH3004-012 (FC-002, FC-016) | `VerifyNoCodeFixIsOffered` (checks every reported diagnostic) | fail: actions offered (`b`, `c`, `e`, `f`) |
| SpecExampleCastBetweenTheOperandAndAUserDefinedOperatorKeepsTheFix (new: `d + (Func<int>)delegate…` → `d + (Func<int>)(() => 1)`) | RH3004-012 (FC-003, the cast stops the walk) | `Verify` | pass |
| OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix (new: `(…)!`, `((…))`, `((…)!)`) | RH3004-012 ("in any order and any number") | `VerifyNoCodeFixIsOffered` | fail: actions offered |
| OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix (new: `p + (delegate…)` → `p + (() => 1)`, `p + delegate…!` → `p + (() => 2)!`, `delegate…! + p` → `(() => 3)! + p`) | RH3004-012 (FC-003: the walk reaches a binary expression whose operator is built in) | `Verify` (iterative and Fix All) | pass |
| OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix (new: `operator +(D, F1)` and `operator +(D, F2)`, CS9342 marked on `+`) | RH3004-012 (candidate sentence; finding #2's gap) | `VerifyNoCodeFixIsOffered` | pass |

Candidate-branch evidence: in a throwaway worktree of 09bdde2 (removed), with the `CandidateSymbols` check of `IsOperandOfUserDefinedOperatorAsync` disabled (`|| (false && …)`), `OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix` fails with "Expected collection to be empty". So the test pins the branch. The production code in this checkout was not touched.

Whole class on 09bdde2: 38 tests, 36 pass, and the two withholding tests above fail on the assertion that no action is offered, not on compilation or markup.

## Scenarios (bug fix)
_Not a bug-fix reproduction; repair round._

## Not covered, and why
- **`!` applied twice** (`(…!)!`): CS8715, a duplicate null-suppression operator, does not compile. `((…)!)` covers "`!` between two pairs" instead.
- **Cast inside parentheses inside a user-defined operand** (`d + ((Func<int>)delegate…)`): the walk starts at the anonymous method's parent, the cast, and stops there, the same step as the spec's cast example. One test is enough.
- **CRLF and layout**: the clause decides only whether a fix is offered. The fixed outputs are single-line expression bodies on paths the existing CRLF tests already cover.
- **A parenthesized or `!` operand whose walk ends at a non-binary parent** (an assignment value): pinned by `ParenthesizedBinaryAndNullForgivingOperandsGetNoAddedPair` (`(…)!` as a value) and `SpecExampleNullForgivingOperandKeepsTheBangOnTheLambda`.
- **Semantic model `null` branch**: not reachable through the test verifier, which always provides a compilation.
- **Conditional branch or argument inside a user-defined operand**: outside the walk by the spec author's choice. It is already a follow-up candidate in `00-lead.md`, so no test decides it.
- **Fix All**: the withholding tests run through `VerifyNoCodeFixIsOffered`, which offers no action for any diagnostic. The built-in test runs `Verify`'s batch path over three diagnostics.
- Other failure classes: unchanged from `04-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"
```

## Follow-up candidates
_None._
