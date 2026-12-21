Role: test implementer
Commit: b8f8c6e (tests written on it, with the spec author's e0efbd2 and the lead's 7648b73 in the tree; see the commit that adds this file)
Verdict: #2250: tests written; #2232: tests written

Repair round 1. My prompt named decisions 13 to 16 and carried no suspected cause or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md` (decisions 13 to 17), `11-auditor.md`, `07-test-implementer.md`, and RH3208-003 and FMT-PIPE-041 as the spec author changed them in e0efbd2 (`12-spec-author.md`). Decision 17 gives the spec's narrower wording of decision 13's class precedence, so the tests follow RH3208-003: the class is a comment that begins on the colon's line and ends on the local function's line, in front of it. No test file under `sdd/` was touched.

## thoenissen/Reihitsu#2250

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ContainedBlockRewriterTests` (helper `ExecuteContainedBlockRewriter`, decision 15) | – | direct construction | **does not compile** until the implementer adds the parameter: the call is now `new LineBreakContainedBlockRewriter(gapNormalizer, bracePlacer, TestContext.CancellationToken)`, in the siblings' order (`LineBreakBlockRewriter(gapNormalizer, bracePlacer, cancellationToken)`). With the old call restored temporarily, its 2 tests pass. No asserted value changed |

Because `Reihitsu.Analyzer.Test` and `Reihitsu.ArchitectureTests` build the formatter test project, **every analyzer and architecture run fails to compile** (CS1729 at `ContainedBlockRewriterTests.cs(80,28)`) until the constructor changes. I ran the runs below with the old call restored temporarily, then put the new call back. The committed file holds the new call.

### Not covered, and why
Nothing else. Decision 15 changes the structure only and no output.

## thoenissen/Reihitsu#2232

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3208…AnalyzerTests.NoFixIsOfferedForALocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon` (decision 13; replaces `FixLaysOutTheBlockFromTheLocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon`, which asserted column 16) | RH3208-003 | `VerifyNoCodeFixIsOffered` (diagnostic reported, no action), LF and CRLF | **fails** until the implementer withholds the fix: `No code fix may be offered … actual count: 1` |
| `…NoFixIsOfferedForALocalFunctionBehindAFurtherLabelBehindAMultiLineCommentThatBeginsBehindTheColon` (`A: /* x` ⏎ `y */ B: int F()`, the RH3208-003 example `N`) | RH3208-003 | same | **fails** the same way |
| `…NoFixIsOfferedForALocalFunctionBehindAFurtherCommentBehindAMultiLineCommentThatBeginsBehindTheColon` (`L: /* a` ⏎ `b */ /* c */ int F()`, from the normative sentence) | RH3208-003 | same | **fails** the same way |
| `…NoFixIsOfferedForALocalFunctionBehindAMultiLineDocumentationCommentThatBeginsBehindTheColon` (`L: /** a` ⏎ `b */ int F()`, "whatever the comment's kind"; decision 17's accepted over-refusal; documentation comments parsed) | RH3208-003 | same | **fails** the same way |
| `…FixLaysOutTheBlockFromTheLocalFunctionBelowAMultiLineCommentThatEndsOnALineOfItsOwn` (the positive RH3208-003 example: the comment ends on its own line, the fix is offered, the block is at column 8) | RH3208-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `…FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon` (existing, unchanged: `L: /* a */ int F()`, the comment ends on the colon's line) | RH3208-003, FMT-PIPE-041 | `VerifyCodeFixWithEndOfLine` | pass; this is the neighbour on the other side of the cause, and it stays fixed |
| `…NoFixIsOfferedForALabeledLocalFunctionWhoseBodyHoldsACommentTheFormatterRefuses` (decision 16, summary only) | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | pass; the summary now says "the first label on its line" instead of "the label that starts its line" |
| `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.FixOfAnElseIfWithADocumentationCommentBetweenElseAndIfPutsTheBracesUnderTheElse` (decision 14; the auditor's `else /** d */ if (b) { c++; }`) | FMT-PIPE-036 | `VerifyCodeFixWithEndOfLine`, LF and CRLF, documentation comments parsed on both paths | pass on this head: braces at column 8, `c++;` at 12, as FMT-PIPE-036 states. It pins the behavior change. I did not run it on `main`; the auditor observed columns 0 and 3 there (`11-auditor.md`, finding 2) |

All new analyzer tests run under LF and CRLF through `DataRow`. The RH3208 tests that withhold the fix are tagged RH3208-003 only. FMT-PIPE-041 now only names the withheld fix and does not decide it.

### Not covered, and why
- **A comment that spans lines and ends in front of the label** (`/* a` ⏎ `   b */ L: int F() => 1;`). I wrote this test and then removed it, because the spec and SHARED-FIX-007 disagree about this case. This is a finding for the lead:
  - RH3208-003 says that "a comment in front of the first label … do[es] not withhold the fix; the block is then laid out as stated above". It is laid out from the first label on the line, `L`, which is column 16, and FMT-PIPE-041 says the same: "What stands in front of the first label on its line does not move them".
  - On this head, the RH3208 fix writes column 8 (braces) and column 12 (body). Whole-document formatting writes the same (`scripts/format.sh` on `/tmp/ti13/a.cs`, which was laid out at column 16, moves the block to column 8). So the fix's output meets SHARED-FIX-007, and the spec's literal value would break it.
  - The RH5403 fix behaves differently on the same shape. For `/* a` ⏎ `   b */ L: if (a) { c++; }`, it writes the braces at column 16 (`scripts/apply-fix.sh RH5403 /tmp/ti13/r5403`, LF and CRLF). Formatting would move them to column 8. So on this cell, RH3208 (through the context entry point) and RH5403 disagree, although FMT-PIPE-041 states that they agree.
  - I did not check `main`.
  - The cell needs a spec decision before a test can pin it. Options: refuse the class in both fixes (a comment that spans lines and ends on the label's line), or state column 8. I assert neither value.
- A label on a line of its own, followed by a comment that spans lines, in front of the local function: outside the class, because the comment does not begin on a colon's line. A comment in front of a local function that starts its own line is already covered by `VerifyLocalFunctionBelowOutdentedLabelIsIndentedFromOwnColumn` and the positive example above.
- `ContainedBlockRewriterTests`: no new test. The other rewriter tests construct theirs the same way.

## Whole run

### Commands
```shell
export PATH=/root/.dotnet:$PATH
P="SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log"
env $P scripts/test.sh --no-install --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"
env $P scripts/test.sh --no-install --configuration Debug --project formatter --filter "FullyQualifiedName~ContainedBlockRewriterTests"
env $P scripts/test.sh --no-install --configuration Debug --project architecture
```
Results on b8f8c6e plus e0efbd2 and these tests, with the old constructor call restored temporarily:
- analyzer: 279 tests, 271 passed, 8 failed. The 8 failures are the four RH3208 `NoFixIsOffered…BeginsBehindTheColon` tests, each under LF and CRLF, and each fails because one action is offered.
- formatter: `ContainedBlockRewriterTests` 2 out of 2 passed.
- architecture: 331 out of 331 passed. An earlier run failed 1 test while the spec author's edits were in flight; it passed on the rerun after e0efbd2, and `12-spec-author.md` reports a `Uses` row fix for the same check.

With the committed constructor call, all three fail to compile until the implementer's change. `scripts/format.sh` over the three test files: `Formatted 0 of 3 file(s)`.

### Follow-up candidates
_None._ The disagreement about a comment in front of the label is a finding for this run (see *Not covered*), not a follow-up.
