Role: test implementer
Commit: 4ea6be9 (tests written on this head; see the commit that adds this file)
Verdict: #2250: no test in this pass; #2232: tests written

Repair round 1, decision 21's test part (spec checker 18, finding 1). My prompt said the tests "should pass on the current code"; I treated that as an expectation to check, not a verdict to reach. Expected values come from decision 5 (braces under the first label of the line, as the existing `c++; J: if` and `c++; K: int G()` tests pin) and decision 20/21's reading of RH5403-003 and RH3208-003 (a comment counts only in the gap directly in front of the anchor). I touched no file under `sdd/` except this handover; the spec author's parallel edits are not staged.

## thoenissen/Reihitsu#2250

No test. Decision 21 concerns only the label fixes of #2232.

## thoenissen/Reihitsu#2232

### Tests
Both run under LF and CRLF through `DataRow`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403StatementMustNotBeOnSingleLineLabelTests.FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel` (`/* x */ c++; L: if (a) { c++; }`, braces at column 21, under `L`) | RH5403-003 | `VerifyCodeFixWithEndOfLine` | pass (observed) |
| `RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests.FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement` (`/* x */ c++; L: int F() => 1;`, block at column 21, under `L`) | RH3208-003 | `VerifyCodeFixWithEndOfLine` | pass (observed) |

Each test sits on the offered side of the refusal condition; the withheld side directly in front of the anchor (`/* a */ L: if`, `/* a */ L: int F()`) is already pinned by `NoFixIsOfferedForAnIfBehindALabelBehindACommentOnTheLabelsLine` and `NoFixIsOfferedForALocalFunctionBehindALabelBehindACommentOnTheLabelsLine` (15).

## Not covered, and why
- **No `AssertFormattingChangesNothing`**: with a token in front of the label, whole-document formatting moves `L:` to a line of its own, so the fix's output is not formatter-stable by design; that is the case the specs' cause excludes. The existing `c++; J: if` / `c++; K: int G()` tests carry no formatting assertion for the same reason.
- **Fix All**: the existing `FixOfAnIfBehindACaseLabelOrAStatementAndALabelPutsTheBracesUnderTheLabel` and `FixLaysOutTheBlockFromTheFirstLabelBehindACaseLabelOrAnotherStatement` cover co-occurrence in the token-in-front shape; the comment ahead of the token adds no new co-occurrence path.
- **Other failure classes**: unchanged from `15-test-implementer.md`; this pass adds one cell per fix.

## Commands
```shell
export PATH=/root/.dotnet:$PATH
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log scripts/test.sh --no-install --configuration Debug --project analyzer --filter "FullyQualifiedName~FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel|FullyQualifiedName~FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log scripts/test.sh --no-install --configuration Debug --project architecture
```

Results: analyzer `Passed: 4, Failed: 0`; architecture `Passed: 331, Failed: 0` (run before the spec author's parallel edit landed). `scripts/format.sh` over both test files: `Formatted 0 of 2 file(s)`.

## Follow-up candidates
_None._
