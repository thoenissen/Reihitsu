Role: test implementer
Commit: 486bd32
Verdict: tests written

Repair round 1, decisions 23–26. My prompt named the change wanted (the test side of decisions 23–26) and carried no suspected cause or hoped-for verdict. I worked from `00-lead.md`, `13-auditor.md`, `14-spec-author.md`, my earlier `08-test-implementer.md`, and RH5110-003 and RH5417-003 as amended in eeebd57. Expected values come from the spec examples. Where a test has no spec example, the value is one the spec states and I measured on HEAD with `scripts/apply-fix.sh` (fixtures under `/tmp/ti15`, LF and CRLF identical). Production code is untouched.

## Tests

"Fails now" means the test fails on HEAD's `src` (c5471ca) for the difference named, as read in the failure message.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5110…CodeAroundTheClausesTests.VerifyNoFixIsOfferedForCodeInFrontOfTheClauseWithATabInFrontOfALine` (spec example, `class C<T,⏎→U>`; LF, CRLF) | RH5110-003 / FC-016 | `VerifyNoCodeFixIsOffered` | **fails now**: one action offered (decision 23 not built) |
| `RH5110…CodeAroundTheClausesTests.VerifyNoFixIsOfferedForABodyWithATabInFrontOfAMember` (spec example, `{⏎→T _x;⏎}`; LF, CRLF) | RH5110-003 / FC-016 | `VerifyNoCodeFixIsOffered` | **fails now**: one action offered |
| `RH5110…CodeAroundTheClausesTests.VerifyNoFixIsOfferedForAMethodBodyWithATabInFrontOfAStatement` (the auditor's column-4 cell: the method's statement indented with one tab; LF, CRLF) | RH5110-003 / FC-016 | `VerifyNoCodeFixIsOffered` | **fails now**: one action offered |
| `RH5110…CodeAroundTheClausesTests.VerifySpecificationExampleOfATabInFrontOfAPragmaLineIsKept` (other side: a line that keeps its column; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now; must still pass |
| `RH5110…CodeAroundTheClausesTests.VerifyATabBetweenTwoTokensWithholdsNothingAndIsKept` (other side: `class G<T,→U>` on one line and `T→_x;` in the body; both tabs kept; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now; must still pass |
| `RH5110…CodeAroundTheClausesTests.VerifyATabInFrontOfACommentLineAboveTheDeclarationWithholdsNothingAndIsKept` (other side: a line above the code, `→// c` above the class; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now; must still pass |
| `RH5110…CodeAroundTheClausesTests.VerifySpecificationExampleOfAnExpressionBodyThatCannotKeepItsLinesIsLaidOut` (`2);` in column 8 becomes a block; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now (decision 24 keeps the current output) |
| `RH5110…CodeAroundTheClausesTests.VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause` (`2);` in column 38 moves to column 31, the expression body stays; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now |
| `RH5110…CodeAroundTheClausesTests.VerifyAHeaderLineWrittenLeftOfTheDeclarationsLineIsLaidOutAndTheBodyKeepsItsCode` (`int b)` in column 0 is aligned under `int a`; the body keeps `int  x  =  a;`; LF, CRLF) | RH5110-003 | `VerifyCodeFixWithEndOfLine` | passes now |
| `RH5417…SignatureTests.VerifySpecificationExampleOfAPropertyInitializerBehindTheAccessorListIsKept` (`} }  =  5;` becomes `} =  5;`; two diagnostics, one fix; LF, CRLF) | RH5417-003 | `VerifyCodeFixWithEndOfLine` | **fails now**: the output is `} = 5;` (decision 25 not built) |
| **Deleted**: `ReihitsuFormatterLayoutOnlyModeKeptLineBreaksTests.ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak`, with its only helper `FormatParameterListOfM` (decision 26) | — | — | — |

Run results on 486bd32 (Debug):
- RH5110 `CodeAroundTheClausesTests` and RH5417 `SignatureTests`: 8 failed, 104 passed. The 8 failures are the three tab-withholding tests and the RH5417 initializer test, each under LF and CRLF. All fail for the reasons named above.
- Formatter `ReihitsuFormatterLayoutOnlyMode*`: 10 of 10 passed. FMT-PIPE-038 stays covered by the six remaining tagged tests.
- Architecture: 302 of 302 passed.

## Scenarios (bug fix)

_N/A — behavior change._

## Not covered, and why

- **Existing tests whose expectation changes: none.** `grep` over the RH5110 tests finds no tab in any input. The RH5417 tests hold no property initializer behind an accessor list (no `} =`). This confirms the spec author's check.
- **One test per tab-check arm, not one per SHARED-FIX-013 line class.** Decision 23 adds one call to the shared `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`. The line classes inside it (comment line, directive line, blank line, between tokens) are already covered through its other callers (RH5403, RH5404, RH5417, RH530x). The RH5110 tests cover the condition the call adds: a tab in each part (header, body) and at both target columns (0 and 4). On the other side they cover a directive line, a tab between tokens, and a line above the code, which is the `keepsLinesAboveParts: false` argument. No test covers a blank line holding a tab, because the shared helper owns that arm.
- **A tab in front of a comment line between the last clause and `{`.** This line is in the gap the formatter lays out, so the spec makes it withhold nothing. I measured `class F<T> where T : class⏎→// c⏎{`. The fix gives `where T : class⏎⏎// c⏎{`: the comment goes to column 0 with a blank line in front of it. `scripts/format.sh` gives the same output on the whole document. I did not pin it, because the value is the formatter's gap layout for an odd shape, and the line-above side of the condition is already pinned by the comment-above-the-declaration test. See *Follow-up candidates*.
- **RH5110 fallback, more shapes.** The auditor named two more shapes: the fluent chain body and a local function. Both reach the same FMT-PIPE-035 fallback through the same body part. The two spec-example tests pin both sides of that boundary, and the header-left test pins the "as written" arm.
- **RH5417 initializer, more shapes.** The other side, a property without an initializer, is pinned by `VerifySingleLineBlockAccessorsAreFixedOntoSeparateLines` and the accessor tests. An initializer that spans lines is a rare shape, and no requirement example covers it.
- **Failure classes.**
  - FC-016 is covered above.
  - FC-003: both sides of every new condition are covered.
  - FC-018/036: not reachable (no rename).
  - FC-013/014: not reachable (no analyzer change).
  - FC-038–043: not reachable (no shape newly declared unsupported; decision 23 is a withholding, not a refusal).
  - FC-007/008: one fix converges (`Verify` iterations).
  - Fix All for RH5110 and RH5417 is unchanged and stays pinned by the existing `GetFixAllScenario` overrides.

## Commands

```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineSignatureTests"
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ReihitsuFormatterLayoutOnlyMode"
scripts/test.sh --configuration Debug --project architecture
```

`scripts/format.sh` was run over the three changed test files; it changed nothing.

## Follow-up candidates

- Whole-document formatting, and the RH5110 fix through its gap layout, put a blank line in front of a comment line that stands between a type's last constraint clause and its `{`: `class F<T> where T : class⏎    // c⏎{` becomes `class F<T>⏎    where T : class⏎⏎// c⏎{`, with the comment in column 0. It does not damage user code: the comment is kept and the result compiles. No corpus hit. → `register`.
