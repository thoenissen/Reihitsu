Role: test implementer
Commit: 0ea9e4e (tests written on 35f7b81 with the spec author's 1ee4bae in the tree, then rechecked against 1ee4bae and decision 19; see the commit that adds this file)
Verdict: #2250: tests written; #2232: tests written

This is repair round 1, the third test pass. My prompt named decision 18 and gave decisions 13 and 17 as background. It carried no suspected cause and no hoped-for verdict. The maintainer's chat lines that came with the spawn were background only.

I worked from these sources:
- `00-lead.md`, decisions 13 and 17 to 19;
- `13-test-implementer.md`;
- RH3208-003, RH5403-003, and FMT-PIPE-041 as the spec author wrote them in 1ee4bae (`14-spec-author.md`).

Decision 19 accepts the spec's wider cause. The fix is withheld when a comment ends on the anchor's line, in front of the anchor, and either the anchor is a label or the comment begins on a label's colon line. That includes a single-line `/* a */ L:`. The tests follow the spec, not decision 18's narrower wording "spans lines". I touched no file under `sdd/` except this handover.

## thoenissen/Reihitsu#2250

No test in this pass. Decision 18 concerns the label fixes of #2232. The build state from `13-test-implementer.md` still holds: `ContainedBlockRewriterTests` calls the 3-argument `LineBreakContainedBlockRewriter` constructor, which the implementer has not written yet. So the analyzer, formatter, and architecture test projects do not compile on this head (CS1729). To run the tests below, I put the old call back temporarily, then restored the 3-argument call. The committed file is unchanged.

## thoenissen/Reihitsu#2232

### Tests
Every test runs under LF and CRLF through `DataRow`.

**RH3208, in `tests/Reihitsu.Analyzer.Test/Formatting/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests.cs`:**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForALocalFunctionBehindALabelBehindAMultiLineCommentThatEndsOnTheLabelsLine` (`/* a` ⏎ `b */ L: int F()`, example `P`) | RH3208-003 | `VerifyNoCodeFixIsOffered` | **fails**: one action is offered |
| `NoFixIsOfferedForALocalFunctionBehindALabelBehindAMultiLineDocumentationCommentThatEndsOnTheLabelsLine` (`/** a` ⏎ `b */ L:`, "whatever its kind") | RH3208-003 | same | **fails** the same way |
| `NoFixIsOfferedForALocalFunctionBehindALabelBehindACommentOnTheLabelsLine` (`/* a */ L: int F()`, example `O`) | RH3208-003 | same | **fails** the same way |
| `FixLaysOutTheBlockFromTheLabelBelowAMultiLineCommentThatEndsOnALineOfItsOwn` (`/* a` ⏎ `b */` ⏎ `L: int F()`, block at column 8) | RH3208-003 | `VerifyCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | pass |
| `FixLaysOutTheBlockFromTheFirstLabelBehindACommentBetweenTwoLabels` (`A: /* x */ B: int F()`, the positive pair, block at column 8) | RH3208-003 | same | pass |
| Existing from 13: the four `NoFixIsOffered…BeginsBehindTheColon` tests | RH3208-003 | `VerifyNoCodeFixIsOffered` | **fail** (one action), unchanged |

**RH5403, in `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLabelTests.cs`:**

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NoFixIsOfferedForAnIfBehindAMultiLineCommentThatBeginsBehindTheLabelsColon` (`L: /* a` ⏎ `b */ if`, example `O`). It **replaces** `FixOfAnIfBehindAMultiLineCommentBehindALabelPutsTheBracesUnderTheIf`, which asserted braces at column 16 (under the `if`) | FMT-PIPE-041, RH5403-003 | `VerifyNoCodeFixIsOffered` | **fails**: one action is offered |
| `NoFixIsOfferedForAnIfBehindAFurtherLabelBehindAMultiLineCommentThatBeginsBehindTheColon` (`A: /* x` ⏎ `y */ B: if`; the anchor is `B`) | FMT-PIPE-041, RH5403-003 | same | **fails** the same way |
| `NoFixIsOfferedForAnIfBehindALabelBehindAMultiLineCommentThatEndsOnTheLabelsLine` (`/* a` ⏎ `b */ L: if`, example `N`) | FMT-PIPE-041, RH5403-003 | same | **fails** the same way |
| `NoFixIsOfferedForAnIfBehindALabelBehindAMultiLineDocumentationCommentThatEndsOnTheLabelsLine` (`/** a` ⏎ `b */ L: if`) | FMT-PIPE-041, RH5403-003 | same | **fails** the same way |
| `NoFixIsOfferedForAnIfBehindALabelBehindACommentOnTheLabelsLine` (`/* a */ L: if`, example `M`) | FMT-PIPE-041, RH5403-003 | same | **fails** the same way |
| `FixOfAnIfBehindALabelBelowAMultiLineCommentThatEndsOnALineOfItsOwnPutsTheBracesUnderTheLabel` (`/* a` ⏎ `b */` ⏎ `L: if`, column 8) | FMT-PIPE-041, RH5403-003 | `VerifyCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | pass |
| `FixOfAnIfBelowAMultiLineCommentThatEndsOnALineOfItsOwnBehindALabelPutsTheBracesUnderTheIf` (`L: /* a` ⏎ `b */` ⏎ `if`, column 8) | FMT-PIPE-041, RH5403-003 | same | pass |
| `FixOfAnIfBehindACommentBetweenTwoLabelsPutsTheBracesUnderTheFirstLabel` (`A: /* x */ B: if`, the positive pair, column 8) | FMT-PIPE-041, RH5403-003 | same | pass |
| `FixOfAnIfBehindACommentBelowALabelOnALineOfItsOwnIsOffered` (`L:` ⏎ `/* a */ if`, column 8; the label is at column 8, as formatting writes it) | RH5403-003 | same | pass |
| `FixAllLeavesTheStatementBehindAMultiLineCommentThatEndsOnTheLabelsLineAndFixesItsNeighbour` (`/* a` ⏎ `b */ W: while (a) { … }` stays reported; `K: if` beside it is fixed) | FMT-PIPE-041, RH5403-003 | `Verify` with `FixedState`/`BatchFixedState.MarkupHandling = MarkupMode.Allow` | **fails**: the `while` is still fixed, with braces at column 16 |
| Existing, unchanged: `FixOfAnIfBehindALabelAndACommentPutsTheBracesUnderTheLabel` (`K: /* k */ if`, a comment behind the anchor on one line) | FMT-PIPE-041 | `VerifyCodeFixWithEndOfLine` | pass. This is the colon-side neighbour |

On the RH3208 side, the colon-side neighbours are pinned by existing tests: `FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon` (`L: /* a */ int F()`) and `FixLaysOutTheBlockFromTheLocalFunctionBelowAMultiLineCommentThatEndsOnALineOfItsOwn`. Both pass and are unchanged.

### Not covered, and why
- **RH3208 `L: /* a` ⏎ `b */ /* c */ int F()`**: already pinned by `NoFixIsOfferedForALocalFunctionBehindAFurtherCommentBehindAMultiLineCommentThatBeginsBehindTheColon`, from 13.
- **RH3208 `L:` ⏎ `/* a */ int F()`**: no new test. The class's check of where the comment begins versus a label's colon line is shared by both fixes, per decision 4 and the specs' single class. RH5403's `FixOfAnIfBehindACommentBelowALabelOnALineOfItsOwnIsOffered` covers that side of the condition.
  - Caveat: the implementer has not written the guard yet, so I cannot prove the shared call site with an `rg`.
  - The auditor should check that both fixes reach one check. If they do not, this cell needs an RH3208 test.
  - Probe on 0ea9e4e: the RH3208 fix writes column 8 here.
- **No-label `/* a` ⏎ `b */ if`**: outside the path, because the statement has no label. RH5403's existing tests cover statements without labels.
- **The `else if` exclusion** (`14-spec-author.md`: "the `if` of an `else if` … not such a statement"): no test asserts its output. See the finding below.
- **Failure classes**: the cause is trivia in a token gap, so there is one comment case per side, in `/* */` and `/** */` kinds. A directive in that gap moves the statement to its own line, so it is not this class.
  - Line endings: covered by `DataRow` on every test.
  - Fix All: one co-occurrence test, for RH5403. For RH3208, the withheld local function is a declaration with a single body; no separate Fix All cell is needed, and the existing RH3208 Fix All tests are unchanged.
  - The other catalog classes (naming, formatter phase idempotency) do not apply: no formatter phase changes, and the refusal lives in the fixes.

### Finding for the lead (not pinned)

`else /* a` ⏎ `   b */ if (b) { c++; }` (an `else if` behind a comment that spans lines from the `else`):
- The RH5403 fix writes the braces at column 16 (`scripts/apply-fix.sh RH5403 /tmp/ti15/r5403`, fixture `l_elseif.cs`, LF and CRLF).
- `scripts/format.sh` on that output moves them to column 8 (`/tmp/ti15/fmt/l.cs`). So it breaks SHARED-FIX-007.
- This is the FMT-PIPE-036 path, which decision 18 and the spec leave out of this class, so I assert no value.
- It is the same shape of cause on the `else` line, and it neighbours the auditor's finding 2 and F2.
- I did not check `main`.

## Whole run

### Commands
```shell
export PATH=/root/.dotnet:$PATH
P="SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log"
env $P scripts/test.sh --no-install --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"
env $P scripts/test.sh --no-install --configuration Debug --project architecture
```

Results with the old constructor call restored temporarily:
- **analyzer**: 307 tests, 281 passed, 26 failed. All 26 failures are the ones expected:
  - 12 `NoFixIsOffered…` tests × 2 endings: 7 RH3208 (4 from 13, 3 new) and 5 RH5403. Each fails with `No code fix may be offered … actual count: 1`.
  - The RH5403 Fix All test × 2 endings. It fails because the withheld `while` is still fixed at column 16.
  - Every other RH3208 and RH5403 test passes, including the new positive neighbours with their formatting checks.
- **architecture**: one run, with the spec author's edits still uncommitted in the worktree, failed only `UsesListsExactlyTheReferencedRequirements`. The cause was the `Uses` rows of that in-flight edit, and 1ee4bae added them (`14-spec-author.md` reports 331 passed). I did not rerun it after 1ee4bae.

With the committed 3-argument constructor call, these projects do not compile until the implementer adds the constructor (see #2250). `scripts/format.sh` over both test files: `Formatted 0 of 2 file(s)`.

### Follow-up candidates
_None._ The `else if` cell above is a finding for this run, not a follow-up.
