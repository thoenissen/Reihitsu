Role: test implementer
Commit: c3db989
Verdict: tests written

Architecture route for auditor finding #4 (`17-auditor.md`; `00-lead.md` Decisions 15–17) against RH3004-013 as `18-spec-author.md` (62b5fee) wrote it. The prompt carried no intended fix, suspected cause, or hoped-for verdict. All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`. Expected values come from the RH3004-013 examples, not from any patched code.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix (was `SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix`; input is now example 1 verbatim, `a` to `l` and `d +=`) | RH3004-013 (FC-016, FC-044) | `VerifyNoCodeFixIsOffered` | fail: action offered |
| EachOperandOfAUserDefinedOperatorThatTheLambdaWouldRebindIsReportedWithoutACodeFix (new, 11 `DataRow`s, one per member of example 1) | RH3004-013 | `VerifyNoCodeFixIsOffered` | 7 rows fail (`checked`, `unchecked`, collection, tuple, switch arm, conditional, `+=`) with an action offered; `a`, `c`, `e`, `f` pass (today's walk already withholds them) |
| SpecExampleArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix (new, example 2 verbatim) | RH3004-013 | `VerifyNoCodeFixIsOffered` | fail: action offered |
| EachArgumentWhoseOverloadsTakeAnExpressionTreeIsReportedWithoutACodeFix (new, 3 `DataRow`s: `N`, `O`, `new P`) | RH3004-013 | `VerifyNoCodeFixIsOffered` | fail: action offered, each row |
| IndexerArgumentAndCollectionInitializerElementWhoseMembersTakeAnExpressionTreeAreReportedWithoutACodeFix (new: `this[Delegate]`/`this[Expression<…>]`, `Add(Delegate)`/`Add(Expression<…>)`) | RH3004-013 (normative sentence: indexer, `Add` method; FC-003) | `VerifyNoCodeFixIsOffered` | fail: action offered |
| IndexerArgumentCollectionInitializerElementAndConstructorArgumentThatBindAsBeforeKeepTheFix (new: the same members with only `Delegate`) | RH3004-013 (FC-003, other side) | `Verify` | pass |
| LeftOperandOfAUserDefinedOperatorThatTheLambdaBindsAsBeforeKeepsTheFix (was `LeftOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix`; **flipped**: `(() => 1) + d`) | RH3004-012, RH3004-013 | `Verify` | fail: no fix offered |
| SpecExampleCodeThatTheLambdaBindsAsBeforeKeepsTheFix (was `SpecExampleCastBetweenTheOperandAndAUserDefinedOperatorKeepsTheFix`; now example 3 verbatim: `e + …`, the cast, `Q(…)`) | RH3004-013 | `Verify` | fail: `e + …` keeps the anonymous method; cast and `Q` already match |
| OperandBehindParenthesesAndNullForgivingInAnyOrderAndNumberOfAUserDefinedOperatorIsReportedWithoutACodeFix (retagged from RH3004-012, summary reworded) | RH3004-013 | `VerifyNoCodeFixIsOffered` | pass |
| SpecExampleOperandOfAnAmbiguousUserDefinedOperatorKeepsTheFixAndTheError (was `OperandOfAnAmbiguousUserDefinedOperatorIsReportedWithoutACodeFix`; **flipped**: example 4, CS9342 marked in input and output, `MarkupMode.Allow` on fixed and batch-fixed state) | RH3004-013 | `Verify` | fail: no fix offered |
| SpecExampleFixAllRewritesOnlyTheAnonymousMethodsThatKeepTheBindingOneAfterAnother (new, example 5; remaining RH3004 marked, `MarkupMode.Allow`, one incremental and one Fix All iteration) | RH3004-013 (FC-008) | `Verify` (iterative and Fix All) | fail: today `T(() => 1, () => 2)` |
| FixAllRewritesBothAnonymousMethodsOfACallThatKeepsTheBindingTogether (new: `(Func, Func)`/`(Delegate, Delegate)` overloads → `T(() => 1, () => 2)`) | RH3004-013 (FC-003, other side of example 5) | `Verify` | pass |

Removed: `OperandOfAUserDefinedOperatorWithoutAnExpressionTreeCandidateIsReportedWithoutACodeFix` (`d + delegate…` with only `operator +(D, Delegate)`). Under RH3004-013 it flips to `d + (() => 1)`, which is exactly the `e + …` member of `SpecExampleCodeThatTheLambdaBindsAsBeforeKeepsTheFix` (coverage first).

Summaries reworded, no assertion change (FC-031, the user-defined-operator walk is gone): the class summary; `UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix` (still RH3004-012); `OperandBehindParenthesesOrNullForgivingOfTheBuiltInDelegateOperatorKeepsTheFix` (still RH3004-012).

Every failing test fails on its assertion: "No code fix may be offered for the diagnostic at …" for the withholding tests, and an iterative-output diff for the fix tests (`e + delegate…` and `d + delegate…` unchanged; `T(() => 1, () => 2)` for Fix All). None fails on compilation or markup. Whole class: 56 tests, 17 fail, 39 pass. All RH3004 tests: 280, the same 17 fail. Architecture: 282 pass, so `EveryRequirementOfAnEnforcedSpecIsCovered` now sees RH3004-013 covered.

Other test files: `rg` over `tests/` for `Expression<`, `operator `, and the RH3004-012 tag in the other four RH3004 test classes found no user-defined operator or expression-tree overload. Their conditional-branch inputs (`RH3004UseLambdaSyntaxAnalyzerTests.cs:1024`, `RH3004UseLambdaSyntaxModifierTests.cs:541-542`) have a delegate target type and are expected to keep their fix; they pass on this head. If the implementer's check withholds one, that is escalation 9 under Decision 15, not a test to change.

## Scenarios (bug fix)
_Not a bug-fix reproduction; architecture route._

## Not covered, and why
- **Inferred type argument** (named in the normative sentence): I know of no compiling input where an anonymous method and its lambda infer different type arguments without an overload taking an expression tree. Both have the same natural type, and a generic overload pair over `Func<T>`/`Expression<Func<T>>` is the `N` case again. The decision is one call into the shared binding check for every member kind, so the indexer, `Add`, constructor, invocation, and operator tests already exercise it.
- **Converted-type clause** (FC-045 matrix): the rule does not change which type it reads. The spec author knows of no input where an anonymous method and its lambda convert to different types without a member changing, and I found none either.
- **CRLF, comments, and directives in the gap** (FC-019 to FC-021): RH3004-013 decides only whether a fix is offered. The fixed outputs are single-line expression bodies on paths the existing CRLF and trivia tests in this class cover.
- **Cost** (FC-046): the change adds one speculative binding per diagnostic, not a walk over nodes or a recursion.
- **Formatter parity / idempotency**: no formatter phase changes.
- **The pair checked inside the RH3004-012 parentheses**: no input binds the lambda with the pair differently from the lambda without it. Example 1's `a`/`f` and example 3's `e + …` run the check on operands that get the pair.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"
scripts/test.sh --project architecture
```

## Follow-up candidates
_None._
