Role: test implementer
Commit: (this commit)
Verdict: tests written

Repair round 1. The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` (decisions 11–14), `10-auditor.md` (finding #1, cases r2, r10, r11), `11-spec-author.md`, and RH5110-003 as committed in 187aa30.

All tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.cs`, next to the existing tab tests. Each one runs under LF and CRLF. `→` is a tab, expanded by `ExpandWhitespaceMarkers`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfATabOnTheFirstLineOfAnExpressionThatSpansLinesWithholdsTheFix`: the withheld example, verbatim (`M` = r10, `N` = r11, `O` = tab between `=>` and `Foo`) | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails: fix offered (first at `M`) |
| `VerifyNoFixIsOfferedForATabInFrontOfTheClauseOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines`: `int R<T>()→where T : class => Foo(1,⏎2);` (decision 14) | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails: fix offered |
| `VerifyNoFixIsOfferedForATabInsideACommentOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines`: `int M<T>() /*→*/ where … => Foo(1,⏎2);` | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails: fix offered |
| `VerifyNoFixIsOfferedForATabInsideALiteralOnTheLineOfTheFirstTokenOfAnExpressionThatSpansLines`: `[System.Obsolete("a→b")] int M<T>() where … => Foo(1,⏎2);` | RH5110-003 | `VerifyNoCodeFixIsOffered` | fails: fix offered |
| `VerifyNoFixIsOfferedForATabInFrontOfAnExpressionThatSpansLinesBehindALoneArrow`: `=>⏎→Foo(1,⏎2);` (auditor's r9) | RH5110-003 | `VerifyNoCodeFixIsOffered` | passes (withheld on head and `main`) |
| `VerifyNoFixIsOfferedForATabInFrontOfTheFirstTokenOfAHeaderThatSpansLines`: `→void P<T>(int a,⏎int b) where …` (the same condition for the code in front of the first clause) | RH5110-003 | `VerifyNoCodeFixIsOffered` | passes |
| `VerifySpecificationExampleOfATabAroundTheArrowOfAnExpressionOnOneLineIsLaidOut`: the offered example, verbatim (`P` = r1, `Q` = r2) | RH5110-003 | `VerifyEachCodeFixWithEndOfLine` | passes |
| `VerifyATabBehindTheFirstTokenOfAnExpressionThatSpansLinesWithholdsNothingAndIsKept`: `=> Foo(1,→2,⏎3);`. The tab stays, and `3);` keeps its offset of 4 to `Foo` (column 34 to 11). | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyATabBetweenTwoTokensOfALaterLineOfAnExpressionWithholdsNothingAndIsKept`: `=> Foo(1,⏎2,→3);`, and the tab stays | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyATabInFrontOfAClauseAboveAnExpressionThatSpansLinesWithholdsNothing`: `→where T : class` on a line above `=> Foo(1,⏎2);`. The fix is offered, and the gap in front of `where` is laid out. | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes |

The four failing tests fail for the right reason: `Assert.IsEmpty(actions)`, "No code fix may be offered for the diagnostic at …", under LF and CRLF (8 failures). The passing tests on the other side pin the boundary of the guard the implementer adds: tabs behind the first token, tabs on a later line between tokens, a tab on a line above, and code on one line (r1, r2). The guard must not withhold the fix for any of them.

## Scenarios (bug fix)
_Not applicable (behavior change, repair round)._

## Not covered, and why
- **Separate tests for `M`, `N`, `O`.** The verbatim example test holds all three, and it fails when the fix is offered for any one of them. Its message names the diagnostic span, so the implementer can tell which member failed.
- **r3 and r12** (a tab in front of a later line). These are the existing withholding, unchanged by this round. `VerifyNoFixIsOfferedForAMethodBodyWithATabInFrontOfAStatement` and the `U>` and `T _x;` tests pin that rule.
- **Later lines that do not move, with a tab on the first-token line.** An expression whose every later line keeps its column (a comment line in column 0, or a `#pragma` line) cannot end on such a line, so no input has this shape for an expression body. For a block body, the `#pragma` test already pins it.
- **Fix All.** The withheld cases offer nothing. The offered cases go through the existing `GetFixAllScenario` path, which is unchanged.
- **Formatter surface.** The change is the RH5110 fix's offer check only. The formatter replaces tabs as before (FMT-TAB-001), and this round changes no phase.
- **Failure classes.** FC-003 (both sides) is covered above. FC-001 and the *Tab width across formatter phases* matrix are the cause of the refusal, which these tests pin. The rest are as in `05-test-implementer.md`, because the round changes only when the fix is offered.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project architecture
```

Results on the current head (a959ffd plus these tests):
- RH5110 classes: 8 failed (the 4 tests above, LF and CRLF), 314 passed.
- Architecture: 331 passed.

No existing test asserts an output that this round changes. I searched the test projects for RH5110 tests with a tab, and only the tab tests in this class match. None of them is changed.

## Follow-up candidates

_None._
