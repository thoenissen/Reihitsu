Role: test implementer
Commit: 75add35 (tests changed in the commit on top of it)
Verdict: tests written

Follow-up pass carrying out rows 12 and 13 of *Decisions taken* in `00-lead.md`. Both changes are in `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/LambdaOwnAttributeListLayoutTests.cs`; no production code touched.

## thoenissen/Reihitsu#1549

### Tests
_No change in this pass._ The changed tests belong to #2237's lambda-list matrix.

### Not covered, and why
_None new._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2237

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LambdaOwnAttributeListLayoutTests.LineBreakBehindTheListIsRemovedInEveryParent` (row 12) | FMT-BREAK-027, FMT-BREAK-062, FMT-BREAK-063 | `AssertRuleResult` (LF and CRLF, second pass) | green. Now asserts the new constant `ParentsLineBreakExpected`: identical to `ParentsExpected` except that `Func<int, int>[] c = [null, [A]⏎(int x) => x];` becomes `[⏎null,⏎[A] (int x) => x⏎]` (one element per line, the join made inside the element), as FMT-BREAK-063's second bullet states. The element and bracket columns follow the FMT-BREAK-063 example `int[] z = [⏎N(i),⏎0⏎]` (elements four columns right of `[`, `]` under `[`). The `FMT-BREAK-063` tag is new, since the expected value of that line is now derived from it; the summary no longer says "no list around the lambda counts it". |
| `LambdaOwnAttributeListLayoutTests.CommentOnTheLambdasLineKeepsTheListsAsWritten` (row 13) | FMT-STRUCT-029, FMT-BREAK-027 (unchanged) | `AssertRuleResult` | green, three rows. The row `[A] /** d */ [B] (int x) => x;` ("Delimited documentation comment between the lists") is removed and the summary no longer mentions a documentation comment. |

`ParentsExpected` is unchanged and still pins the one-line collection expression in the one-line parents test.

### Not covered, and why
- The documentation comment between a lambda's attribute lists: left untested per row 13 (no requirement decides it; same mechanism as the already registered follow-up candidate).

### Follow-up candidates
_None new._

## Whole run

### Release build fails on the branch head (finding for the lead, not mine to fix)
- `SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=… scripts/test.sh --project formatter --filter "FullyQualifiedName~LambdaOwnAttributeListLayoutTests"` (Release, the default) fails to build: `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs(152,25): error RH7103: Static elements must appear before instance elements`. The file was last changed by the implementer's commit 1964958 (`IsJoinedAttributeListGap`); my diff touches no production file. `06-implementer.md` records only a Debug build.
- I therefore ran the class in Debug: 17 passed, 0 failed.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/attribute-list-line-breaks/timing.log scripts/test.sh --project formatter --configuration Debug --filter "FullyQualifiedName~LambdaOwnAttributeListLayoutTests"
```

## Follow-up candidates
_None._
