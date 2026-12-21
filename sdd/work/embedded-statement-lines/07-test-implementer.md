Role: test implementer
Commit: a3e9aa6 (tests written on it; see the commit that adds this file)
Verdict: #2250: tests written; #2232: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict; the maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md` (decisions 9, 10, 11), `05-test-implementer.md`, `06-implementer.md`, FMT-PIPE-041 (`sdd/specs/formatter/pipeline.md`), RH3208-003, and FMT-BREAK-070. Every expected value comes from a requirement's sentence or example; none from running the patched code. The test mechanics of decision 10 were changed; no asserted fix output was changed.

## thoenissen/Reihitsu#2250

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LabelColonSpacingTests.SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` (decision 9) | FMT-SPACE-004, FMT-BREAK-070 (tag added: the loop's empty body now is FMT-BREAK-070's `while (a) ;` example) | `AssertRuleResult` | pass. Expected `while (x > 0);` became `while (x > 0)` ⏎ `;` one level deeper (Q3 A). The input stays, so the test still holds the empty statement behind a non-colon token (`M(x); ;`) next to the loop's empty body |

### Not covered, and why
Nothing new: the earlier matrix (05) stands. Decision 9 only corrects a stale expected value.

## thoenissen/Reihitsu#2232

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403StatementMustNotBeOnSingleLineLabelTests.FixOfAnIfBehindALabelPutsTheBracesUnderTheLabel` (decision 10) | FMT-PIPE-036, FMT-PIPE-041, RH5403-003, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | pass. The body `a--; goto L;` became `a--; M(a);`, so the formatter-parity check (SHARED-FIX-007) no longer trips over FMT-BLANK-001's blank line before a `goto`; the asserted columns are unchanged |
| `…FixOfStatementsBehindLabelsPutsTheBracesUnderTheFirstLabel` (decision 10) | FMT-PIPE-041, RH5403-003 | new private `VerifyFixAllAndSingleFixesWithEndOfLine(…, 3)` | pass. Four diagnostics in three targets: Fix All in one iteration plus the framework's incremental check (`Verify` with `NumberOfFixAllIterations = 1`), then three raw single fixes compared with the expected text, line endings included |
| `…FixOfAnIfWithAnElseIfBehindALabelPutsEveryBraceUnderTheLabel` (decision 10) | FMT-PIPE-041 | `VerifyCodeFixWithEndOfLine` | pass. One fix lays out the whole `if`/`else if` chain, as on `main` (precedent: `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.FixOfAnElseIfWithItsOwnElsePutsTheTrailingElseUnderTheFirstElse`); Fix All stays covered by the test above and `FixAllCorrectsEveryDiagnostic` |
| `RH3208…AnalyzerTests.FixLaysOutTheBlockFromTheLocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon` (decision 11) | RH3208-003, FMT-PIPE-041 (colon-line condition) | `VerifyCodeFixWithEndOfLine` | pass. `L: /* a` ⏎ `b */ int F() => 1;` gets its braces under `int` (column 16), not under `L` (column 8). Watched fail on 3f0a711 (before the implementation) on exactly that difference: braces at column 8 |
| `RH3208…AnalyzerTests.FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon` | RH3208-003, FMT-PIPE-041 (other side of the colon-line condition, FC-003) | `VerifyCodeFixWithEndOfLine` | pass, also on 3f0a711: `L: /* a */ int F() => 1;` keeps braces under `L` |

All analyzer tests run LF and CRLF through `DataRow`.

### Not covered, and why
- RH3208 with a directive or `//` between colon and local function: the local function then starts its own line, the side pinned by `VerifyLocalFunctionBelowOutdentedLabelIsIndentedFromOwnColumn`.

## Whole run

### Commands
```shell
export PATH=/root/.dotnet:$PATH
P="SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log"
env $P scripts/test.sh --no-install --configuration Debug --project formatter --filter "FullyQualifiedName~LabelColonSpacingTests"
env $P scripts/test.sh --no-install --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineLabelTests|FullyQualifiedName~RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests"
env $P scripts/test.sh --no-install --configuration Debug --project architecture
```
Results on a3e9aa6 plus these tests: formatter 18/18 passed; analyzer 98/98 passed; architecture 331/331 passed. `scripts/format.sh` over the three test files: `Formatted 0 of 3 file(s)`.

**Finding for the lead:** the default (Release) configuration does not build on a3e9aa6: `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs(19,5): error IDE0032: Use auto property` — the implementer's new `GapNormalizer` property with its backing field. The implementer ran Debug only, so did I after that failure. Production code, not mine to change; the validator's default run will fail on it.

### Follow-up candidates
_None._
