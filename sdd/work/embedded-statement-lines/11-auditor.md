Role: auditor
Commit: c8698b680e17c5ce57e481e0450316e2f3e3464d
Verdict: findings (#2232: #1, #2; whole run: #3; #2250: none of its own)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only, and I did not act on them. I worked from `00-lead.md`, the handovers 03 to 10, the change doc `sdd/changes/2026-12/embedded-statement-lines.md`, the spec diff, and the diff against `origin/main`.

Tools: fixtures under `/tmp/aud/`, outside the repository. I used `scripts/format.sh` (two passes, LF and CRLF), `scripts/apply-fix.sh` (LF and CRLF), and `scripts/apply-fix.sh --diagnostics-only`. For the comparisons with `main`, I ran the same scripts in a temporary worktree of `9d2887a` (`/tmp/aud/mainwt`), which I removed afterwards. I ran no `build.sh` or `test.sh`, so nothing went into the timing log.

## Scope

- Head: `c8698b6`, which is the checkout. `origin/main`: `9d2887a4c4f863071ac494aba78564f4571a0fbb`; `git ls-remote` gives the same SHA, and it is an ancestor of the head (merged).
- Full audit of `git diff 9d2887a..c8698b6`: 37 files. Production: 8 files under `src/`, as `06-implementer.md` and `09-cleaner.md` describe. Tests: 9 files, as 05 and 07 describe. The rest is specs, the change doc, `sdd/formatter-architecture.md`, and `sdd/work/`.
- The diff is what the handovers describe.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

## thoenissen/Reihitsu#2250

### Findings

_None._ Finding #3 sits in this issue's code but cannot reach behavior; it is listed under `## Whole run`.

### Checked

- **Requirement coverage.** FMT-BREAK-070, FMT-BREAK-071, the FMT-INDENT-004 example, and the FMT-SWITCH-003 clarification hold in the code, for every example and every input class the skeptic listed. The issue's questions (a), (b), and (c) are answered (Q6, and (c) is moot), each with a requirement and tests. The analyzer result is stated (change doc, *No analyzer rule reports the new line breaks*).
- **Probes beyond the tests** (`/tmp/aud/f1`, `f2`, `f3`; each formatted twice under LF, and the LF and CRLF outputs compared after a CRLF run). Every probe was stable and gave the same output under both endings. The probes:
  - two `/* */` comments in gap A;
  - a `//` comment at the end of gap B;
  - `#pragma`, and `#if false` with disabled text, in gaps A and B;
  - `case 1: W: while (a) a = false; break;` next to `case 2: goto case 1;`, which braces the switch (Q10 A);
  - `if (a) while (b) c++; else while (b) c--;`, braced by FMT-STRUCT-001 and then split;
  - `if (a) /* c */ while (b) c++;` and `if (a) while (b) /* c */ c++;`;
  - `else /* e */ while (b) c--;`;
  - `lock (o) do c++; while (a);`;
  - `for (…) while (a) if (b) c++; else c--;`;
  - `while (a) { c++; } while (b) c--;`;
  - `do c++; while (a); c++;`;
  - an `if` body left unbraced by `#if DEBUG`, which is not touched.
- **Raw string literals as the embedded statement's first token, or in the header** (FC-022). `while (a) """…""".ToString();`, `do $"""…""".ToString(); while (a);`, and `foreach (var ch in """…""") c++;` each moved as a whole. The content lines kept their position relative to the closing quotes, so every literal's value is unchanged. The output was stable under LF and CRLF.
- **Interpolations.** `SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations` wraps every line-break rewriter, `LineBreakContainedBlockRewriter` included. FMT-BREAK-044 therefore holds without a guard of its own. `UsingStatementInInterpolationKeepsItsLineInCSharp10` pins it.

## thoenissen/Reihitsu#2232

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` `GetFirstLabelOnLine` (the colon-line condition), as RH3208 reads it through `RH3208…CodeFixProvider.GetFirstLabelOnLineOrSelf`. Also RH3208-003, FMT-PIPE-041's colon-line clause, the change doc's "its output does not change", decision 11, and `RH3208…AnalyzerTests.FixLaysOutTheBlockFromTheLocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon` | FC-013, FC-001 | – | PR-introduced | **The RH3208 fix regresses for a local function behind a multi-line comment that begins behind a label's colon.** Input: `goto L;` ⏎ `L: /* a` ⏎ `   b */ int F() => 1;` ⏎ `return F();` inside a method (block at column 8). On `main`, the fix wrote the braces and `return 1;` in columns 8 and 12. Those are the columns whole-document formatting writes, and RH5204 does not report them. On the head, it writes columns 16 and 20, under `int` (`apply-fix.sh RH3208`, LF and CRLF, `/tmp/aud/r3208h` against `/tmp/aud/r3208m` on `main`). `apply-fix.sh --diagnostics-only RH5204` reports three diagnostics on the head's result: (8,17), (9,21), and (10,17). `format.sh` moves the braces back to column 8. This breaks SHARED-FIX-007, which is unchanged: formatting the result changes the code the fix changed, while the first token `int` does not move, so the exception for a moved first token does not apply. Cause: the old RH3208 walk counted this label (`IsFirstOnLine(int) == false`). The shared owner of decision 4 does not count it, because the colon and `int` are on different lines. No maintainer answer decides the new column. Q5 C and Q11' give the reason that "the fix writes the layout whole-document formatting writes", which points to column 8. Decision 11 records the change only as "rare class, spec-decided", and the deciding text is RH3208-003 and FMT-PIPE-041, both changed in this run. The change doc says of RH3208 that "its output does not change", which is false for this input. **Class enumeration** (the label's statement against what stands between the colon and the statement's first token, for each consumer of `GetFirstLabelOnLine`): *RH3208* fails for a multi-line comment only. It holds for nothing, for `/* a */` (`FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon`), for `/** */` on the colon's line, behind `case 1:` and behind `c++;` (`FixLaysOutTheBlockFromTheFirstLabelBehindACaseLabelOrAnotherStatement`), and for a label on a line of its own. *RH5403*, input `L: /* a` ⏎ `b */ if (a) { c++; }`: braces under `if` (column 16) both on `main` and on the head (`/tmp/aud/r5403c`). RH5204 reports (8,17) and (10,17), and `format.sh` moves them to column 8. This is not a regression of this run. It mirrors the multi-line-comment cell of FMT-PIPE-036 (`else /* a` ⏎ `b */ if`), which the change doc `else-if-target-under-else.md` keeps under the keyword. FMT-PIPE-041 now states it, and `FixOfAnIfBehindAMultiLineCommentBehindALabelPutsTheBracesUnderTheIf` and `TargetBehindAMultiLineCommentBehindTheLabelGetsItsBracesUnderItsKeyword` pin it. The same multi-line comment in front of `B` in `A: /* x` ⏎ `y */ B: int F() => 1;` gives the same column under the old walk and under the new owner (under `B`). | Refuse this class for RH3208: withhold the fix when a comment that spans lines stands between a label's colon and the local function. This is a cheap trivia check, and a comment in the label gap is a rare class. Alternatively, the lead may restore `main`'s column. RH3208-003, the change doc sentence, decision 11, and the decision-11 test then follow the choice. |
| 2 | medium | `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` `ShiftToRootFirstTokenColumn` (`placedLineColumn` replaces `placedColumn` in the anchored branch); no test | FC-016, FC-003 | – | PR-introduced | **The new measure also changes the FMT-PIPE-036 path, which no test covers.** `06-implementer.md` states: "For FMT-PIPE-036 the two values agree, because nothing of the root stands in front of the `if`." That is false when a `/** */` comment stands between `else` and `if`. With documentation comments parsed, the comment ends the `else`'s trailing trivia and leads the `if`. Input: `if (a)` ⏎ `{` ⏎ `}` ⏎ `else /** d */ if (b) { c++; }` (column 8). On `main`, the RH5403 fix wrote `{` and `}` in column 0 and `c++;` in column 3. Each was nine columns left of the line start (`/tmp/aud/r36m`, run in the `main` worktree). On the head, they are in columns 8 and 12, which is what FMT-PIPE-036 states (`/tmp/aud/r36`, LF and CRLF). The behavior change is right, but no test pins it. Within the class "a documentation comment that leads the root on its first token's line": the label anchor is pinned (`TargetBehindALabelAndADocumentationCommentGetsItsBracesUnderTheLabel`); the `else if` anchor is not; and a target with no anchor still measures the token, unchanged. | Add one test tagged FMT-PIPE-036 for an `else /** d */ if (b) { … }` target, through `AssertFormatsTarget` or an RH5403 test, and record the behavior change in the change doc or the PR. |

### Checked

- **Requirement coverage.** FMT-PIPE-041 holds in the code for each example and for each cell of the anchor matrix that the tests list. These include the following:
  - `/* */` in front of the label;
  - `if (b) {` in front;
  - `Run(() => {` in front;
  - `case 1:` in front;
  - `c++;` in front;
  - `A: B:`;
  - `A:` ⏎ `B:`;
  - a tab in front of the label;
  - a `/** */` between the colon and the statement.
- **Further RH5403 probes** (`/tmp/aud/r5403`, LF and CRLF):
  - `A: K: /* x */ if … else if … else`, a labeled `if` inside a lambda block, and `U: lock (this) { … }` gave braces under the first label. RH5204 is clean on these, which are the label-at-line-start forms (`/tmp/aud/r5204`).
  - `L: if (a)` with an already laid-out block under `if` (the old fix's output) and `else { c--; }` on one line: one fix moved every brace under `L`, as whole-document formatting places them.
- **FMT-PIPE-041's reach.** It reaches RH5403 only. I checked every caller of `FormatNodeInDocumentAsync`:
  - The RH5403 fix is the one caller that passes a labeled statement's statement as target (through `ConstructPartsCodeFixUtilities`).
  - RH3208 uses the context entry point.
  - The other callers pass expressions, members, or chain nodes.
  - RH5405 offers no fix behind a label (`/tmp/aud/b5405`, `/tmp/aud/b5405b`), so the brace fixes do not disagree.
  - Change-doc item 5 is therefore complete.
- **Issue goals.** Point 1 is replaced by Q5 C. Point 2 is delivered by FMT-BREAK-070. "The three places agree" still holds for the `else if`. RH5204 has its result (Q13). The issue's purpose is met apart from finding #1.

## Whole run

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | low | `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` `GapNormalizer`; `LineBreakContainedBlockRewriter` constructor | – | – | PR-introduced | `BracePlacer` now exposes its collaborator only so that `LineBreakContainedBlockRewriter` can reach the gap normalizer without a constructor change. `06-implementer.md` names the reason: `ContainedBlockRewriterTests` constructs the rewriter directly. The sibling rewriters receive `(gapNormalizer, bracePlacer, …)` directly from `LineBreakPhase.CreateRewriters`: `LineBreakBlockRewriter`, `LineBreakInitializerRewriter`, and `ArrayInitializerBraceLineBreakRewriter`. This is coupling for a test's convenience, and it breaks the pattern of the siblings. It has no behavioral effect. | Pass the `TokenGapNormalizer` to the `LineBreakContainedBlockRewriter` constructor, as the siblings do, and drop the property. Update the one construction in the test. |

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Owner kinds of FMT-BREAK-070 (`LineBreakContainedBlockRewriter.GetEmbeddedStatement`) | The node's kind: `for`, `CommonForEach` (both `foreach` forms), `while`, `do`, `using`, `lock`, `fixed` | The spec's seven owners; Core's private `SyntaxIndentationUtilities.GetEmbeddedStatement` (FMT-INDENT-004), which adds `if`/`else` and excludes `else if` | The seven kinds are identical. The `if`/`else` difference is FMT-BREAK-070's non-goal | holds |
| "On the line on which the header ends" (FMT-BREAK-070): `PlaceTokenOnOwnLine` → `TokenGapUtilities.HasLineBreakBetween(previousToken, firstToken)` | From the token before the statement's first token (always `)` or `do`) to that token, with line breaks inside comments counted | Spec: "no line break, outside a comment or inside one" between the header's last token and the statement | Equal span. The multi-line comment side is pinned by `EmbeddedStatementOnlyMovesWhenItSharesTheLineOnWhichTheHeaderEnds` | holds |
| "On the line on which the embedded statement ends" (FMT-BREAK-071): `NormalizeGapBeforeOwnedToken(while)` | The body's last token to `while` | Spec gap B | Equal. A `/** */` leading `while` goes through `TryPlaceTokenBehindLeadingDocumentationComment`, which keeps it behind the body (`DocumentationCommentInFrontOfTheWhileOfADoStaysBehindTheBody`, both modes) | holds |
| "First label on the line" (`GetFirstLabelOnLine`): the colon's line equals the line of the labeled statement's first token, walked outward | The colon token against the statement's first token | The old RH3208 walk (`IsFirstOnLine(node.GetFirstToken()) == false`); whole-document layout (label at the depth column) | They differ for a statement behind a multi-line comment that begins behind the colon | **finding #1** |
| Depth anchor (`ComputeDepthAnchorColumn`) | The `else` line against the `if` line (unchanged); the label rule above | FMT-PIPE-024's table row | Agree. `ComputeDocumentLineStartColumn` is the function that fed `RootLineStartColumn` before | holds |
| Anchored shift (`ShiftToRootFirstTokenColumn`) | The placed column of the first token's line | The non-anchored path (placed column of the token); FMT-PIPE-017 | They differ by design when a `/** */` leads the root on that line. The `else if` member changed output without a test | **finding #2** |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| The first label on a statement's line | `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` (Core). Read by `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn` and by `RH3208…CodeFixProvider.GetFirstLabelOnLineOrSelf`/`GetFormattingInput`. Other `LabeledStatementSyntax` sites decide other questions: RH3208 `GetListElement` (list membership); `LabelColonSpacingUtilities`; `SwitchCaseBraceRewriter:139,349`; `RH5110…Analyzer:67`; `RH7004…:181`; `TryGetContainedBlock` | One owner. Decision 4 is carried out; the old private walk is gone (`rg GetLineStartingLabel`: no hit) |
| Which statements own an embedded statement | `LineBreakContainedBlockRewriter.GetEmbeddedStatement` (private, seven owners; it now also feeds `TryGetContainedBlock`, whose list was already a copy on `main`); `SyntaxIndentationUtilities.GetEmbeddedStatement` (Core, private, plus `if`/`else`) | Two owners with parity for the seven kinds, checked above; the difference is the spec's non-goal. Pass. Cleanup candidate below |
| The gap holds a line break | `TokenGapUtilities.HasLineBreakBetween` through `TokenGapNormalizer`, reused; no copy | One owner |
| The depth anchor | `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn` → `FormattingContext.RootDepthAnchorColumn` → `LayoutComputer`; `rg "ElseIfLine\|else-if-line"` over `src`, `sdd/specs`, `sdd/formatter-architecture.md`: no hit | One owner |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EmbeddedStatementLineBreakTests` (21 tests) | Exact output of FMT-BREAK-070/071 for each cell | Any column, line, or comment-position difference, a second-pass change, or an LF/CRLF difference | `AssertRuleResult`: exact text, LF and CRLF, second pass, `PhaseStabilityCheck` | adequate |
| `ChainedContinuationKeywordTests.UnbracedDoWhileBodyAndWhileStartTheirOwnLines`, the `G: lock` line and `SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` in `LabelColonSpacingTests` | Updated outputs (Q6, Q5 C, Q3 A) | As above | `AssertRuleResult` | adequate |
| `ReihitsuFormatterDetachedRootTests` (19 new) | Exact document text after a node-level format | A column off, a second-pass change, a difference between tab and space at the marker, or between LF and CRLF | `AssertFormatsTarget`: LF/CRLF × space/tab, two passes | adequate. `TargetBehindAMultiLineCommentBehindTheLabelGetsItsBracesUnderItsKeyword` pins the cell of finding #1 for RH5403 |
| `RH5403StatementMustNotBeOnSingleLineLabelTests` (8 plus Fix All) | Exact fix output; Fix All in one iteration; single fixes in sequence | Wrong column; a fix that needs a second iteration | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`, the private `VerifyFixAllAndSingleFixesWithEndOfLine` (raw text compared with line endings), and `AssertFormattingChangesNothing` in one test | adequate. Parity with the formatter (SHARED-FIX-007) is asserted only for `L: if`; the exact columns of the other tests equal the formatter's where the label starts its line |
| `RH3208…FixLaysOutTheBlockFromTheLocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon` | The fix output for the cell of decision 11 | — | `VerifyCodeFixWithEndOfLine` | **asserts the regression of finding #1** (column 16); it has to follow the fix chosen for #1 |
| `RH3208…FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon`, `…FromTheFirstLabelBehindACaseLabelOrAnotherStatement` | The fix's columns (20, 13, under `L`) | Wrong column | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine` | adequate |
| `RH5205…VerifyFixMovesTheEmbeddedStatementOfALoopInTheLambdaBlockOntoItsOwnLine` | Change-doc item 6 | The loop stays on one line | `VerifyCodeFixWithEndOfLine` (LF/CRLF) | adequate |
| `RH5204…VerifyFormatterKeepsEmbeddedStatementsOnTheirOwnLinesUnreported` | The new layout is formatter-stable and RH5204-clean | A formatter change or an RH5204 diagnostic | `VerifyFormatter(source)`, both endings | adequate |

### Failure classes dismissed

- FC-002: Every qualifier is an explicit condition:
  - "direct": `statement.Parent is LabeledStatementSyntax`;
  - "on the colon's line": the line comparison;
  - "first label": the outward walk;
  - "not a block": `as BlockSyntax` / `TryGetContainedBlock` before `GetEmbeddedStatement`;
  - "header's line": `HasLineBreakBetween`.
- FC-004, FC-019, FC-020, FC-021: The only edit is an inserted line break in front of the statement's first token or in front of `while`. The header's trailing comments stay behind it, because Roslyn's trailing trivia runs to the end of the line. A `/** */` that leads the token stays behind the body. A directive or a `//` puts a line break in the gap already. Probed in `/tmp/aud/f1` and `f2`, and pinned by tests for both gaps.
- FC-005: A directive always ends its line, so the gap already holds a line break and no guard is involved.
- FC-006: No token is rewritten, removed, or built.
- FC-007, FC-008, FC-009: RH5403 converges in one iteration (`apply-fix.sh`: 1 iteration), and Fix All is tested. RH3208 converges in one iteration. No action is offered that changes nothing.
- FC-010: Each probe was stable on a second pass and equal under CRLF. The tests run both endings.
- FC-011: No loop-until-stable was added.
- FC-012: The neighbours are the switch bracing (Q10 A, tested and probed), the blank lines (stable), and the documentation-comment phase, which runs before the line-break phase (tested in both modes).
- FC-014: No new rule.
- FC-017: See the table above.
- FC-018, FC-036: No rename.
- FC-023: A label's column comes from its identifier token, `@` included. No identifier text is read.
- FC-024, FC-025, FC-029, FC-045: These cannot reach a line break in front of an embedded statement or a label anchor.
- FC-026: Tokens are re-resolved through `TokenLocator.GetCurrentToken` on the visited node. Nested owners are tested (`do do`, `for for`, `lock lock`, `while while`).
- FC-027: Multi-line headers and statements, nesting, and every parent of the owner are tested: method, switch section, lambda, anonymous method, top level, and an interpolation from C# 11.
- FC-028: FMT-BREAK-070 lives in `LineBreakPhase`, which every entry point runs. FMT-PIPE-041 is an in-document fact by its spec, and no caller passes `FormatNode` a labeled statement's statement.
- FC-030, FC-032: The code fixes that format a lambda or a member change where the node holds a one-line loop, as change-doc item 6 states. The default run after this audit re-gathers project results; I trusted the roles' focused runs.
- FC-031: The summaries of `GetEmbeddedStatement`, `EnsureEmbeddedStatementStartsLine`, `NormalizeDoStatement`, the class summary, `GetFirstLabelOnLine`, `ComputeDepthAnchorColumn`, `RootDepthAnchorColumn` (property and parameter), `ShiftToRootFirstTokenColumn`, the comment in `ReihitsuFormatter.cs`, and RH3208's two summaries all describe the new code. One pre-existing test comment is noted under Hints.
- FC-033, FC-034: The harnesses keep both line endings and the reported shapes. The tests use the issues' own inputs: `while (b) if (x) { } else if (y)` and `L: if`.
- FC-035: The expected values come from spec examples and statements (05, 07). Finding #1's test value comes from the spec text that the finding questions, not from patched code.
- FC-037: The change is not text-only.
- FC-038: The new line break moves no comment into a gap that FMT-UNSUP-004…025 declares. It adds a line break and joins nothing, so FMT-UNSUP-017 does not apply.
- FC-039, FC-040 (precheck side), FC-041, FC-042: No shape is declared and the precheck is unchanged. FC-040 on the layout side is tested in both documentation modes.
- FC-043: RH3208's `GetFormattingInput` returns the node it formats (`GetFirstLabelOnLineOrSelf`), so the precheck and the formatted node agree.
- FC-044: The anchor reads a document column; it does not predict one that a phase writes.
- FC-046: No analyzer-path code changed. `GetFirstLabelOnLine` is linear in the labels of one line and runs once per code-fix format.

Matrices checked:
- *Trivia in a gap* (gaps A and B): all cells.
- *Parents of the handled node*: as for FC-027.
- *What stands in front of an anchor token*: nothing, another label, `/* */`, a statement, `case`, `{`, a lambda's `{`, and a tab. The `K:` and `J:` cells are reported by RH5204, as Q13 accepts.
- *Tab width*: the label tab test.
- *Documentation-comment ownership*: a `/** */` between the colon and the statement keeps its place, and the body moves.

### Architecture findings

_None._ Decision 4's single owner is built. Finding #1 is the old RH3208 decision for one member failing between the shared owner and whole-document layout. It is a rare class (a comment in the label gap) and is refused by its cause, not restructured.

### Hints

- `tests/Reihitsu.Analyzer.Test/Formatting/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests.cs:1905` (pre-existing summary of `NoFixIsOfferedForALabeledLocalFunctionWhoseBodyHoldsACommentTheFormatterRefuses`) still says "the label that starts its line". This is true for its input, but the code now speaks of the first label on the line.
- `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` is a new public Core member without a test in `Reihitsu.Core.Test/SyntaxTokenPositionUtilitiesTests.cs`. Formatter and analyzer tests cover it indirectly.
- `GetFirstLabelOnLine` returns the labeled statement, not the label; only its summary says so.

### Follow-up candidates

- **Cleanup (deferred register):** two private lists of embedded-statement owners, `SyntaxIndentationUtilities.GetEmbeddedStatement` (Core) and `LineBreakContainedBlockRewriter.GetEmbeddedStatement` (formatter). They agree on the seven owners, and Core adds `if`/`else`. There is no defect; this is a duplicate under `findings.md`, *Architecture findings*.
