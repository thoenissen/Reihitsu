Role: implementer
Commit: 3f0a711
Verdict: #2250: test disputed; #2232: test disputed

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md`, `03-skeptic.md`, `04-spec-author.md`, `05-test-implementer.md`, the change doc, and `git diff origin/main -- sdd/specs`.

All handed-over tests pass except four, which I believe assert something the spec does not say. They are listed under `Disputed tests or scope`. One is an existing formatter test that contradicts FMT-BREAK-070. Three are new RH5403 label tests: the fix gives the expected output, but the tests use a helper whose extra checks do not hold for these inputs. I changed no test.

## thoenissen/Reihitsu#2250

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs` | New `GetEmbeddedStatement` (the seven owners). `TryGetContainedBlock` now uses it for those owners. In `Visit`, an owner whose embedded statement is not a block gets a line break in front of that statement's first token, through `TokenGapNormalizer.NormalizeGapBeforeToken`. That method adds nothing when the gap already holds a line break, also one inside a comment. `NormalizeDoStatement` does the same for an unbraced body, then places the `while` with `NormalizeGapBeforeOwnedToken`. The old "hands-off" summary is replaced. | FMT-BREAK-070, FMT-BREAK-071 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` | New `GapNormalizer` property. The rewriter reads the shared normalizer through it, so its constructor stays unchanged. `ContainedBlockRewriterTests` constructs the rewriter directly. | — |

The work was placed in the rewriter that already owns the bodies of these seven statements and the `do`'s `while`. No parallel path was added. The indentation was not touched: FMT-INDENT-004 already puts the moved statement one level deeper, also behind a label.

### Policy owners
- `rg -n "\.Statement is (not )?BlockSyntax|Statement is BlockSyntax" src/Reihitsu.Formatter` gave two places. One is `LineBreakContainedBlockRewriter`, which I extended. The other is `NormalizeIfStatement`, the `if` and `else` side, which the spec leaves alone.
- The gap and line-break test is `TokenGapNormalizer.NormalizeGapBeforeToken` / `TokenGapAnalysis` (Core). I reused it and wrote no copy.

### Disputed tests or scope
- **`LabelColonSpacingTests.SemicolonThatDoesNotFollowALabelsColonGetsNoSpace`** (`tests/Reihitsu.Formatter.Test/Regression/Spacing/LabelColonSpacingTests.cs:816`, tagged FMT-SPACE-004).
  - Input: `while (x > 0) ;`. Expected output: `while (x > 0);`.
  - FMT-BREAK-070 ("an empty statement (`;`) … The empty statement is not left as written here") and its example `while (a) ;` → `while (a)` ⏎ `    ;` (maintainer answer Q3 A) require `while (x > 0)` ⏎ `            ;`, which is what the formatter now writes.
  - Its expected value pins the old output. This test was not on the test implementer's list, because their scan excluded `while (…);` shapes.
  - Fix for the test implementer: change the expected `while (x > 0);` to the split form, or change the input to a shape that does not hold an embedded statement.

## thoenissen/Reihitsu#2232

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | New `GetFirstLabelOnLine(StatementSyntax)`. It walks outward through labeled statements while each colon stands on the line of its statement's first token, and returns the outermost one, or `null`. | FMT-PIPE-041, RH3208-003 (decision 4: the one owner) |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider.cs` | Its private walk (`GetLineStartingLabel`, a `while` over `IsFirstOnLine`) is replaced by `GetFirstLabelOnLineOrSelf`, which calls the Core owner. It still formats through `FormatNodeInDocumentWithContextAsync` with that label as context, as FMT-PIPE-017's RH3208 examples describe. Summaries are updated. | RH3208-003 |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs` | `ComputeElseIfLine` (bool) becomes `ComputeDepthAnchorColumn` (int?). It returns the line-start column for the `if` of an `else if` on its `else`'s line, and the first label's column (from the Core owner) for a statement on its label's line. | FMT-PIPE-024 (depth anchor), FMT-PIPE-036, FMT-PIPE-041 |
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | `RootElseIfLine` (bool) becomes `RootDepthAnchorColumn` (int?). Constructor parameter, copy, and docs are updated. | FMT-PIPE-024 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | `FormatNodeInDocumentAsync` passes the depth anchor. Comment updated. | FMT-PIPE-041 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` | `ShiftToRootFirstTokenColumn` shifts the lines after the first token's line by `anchor − placed column of the first token's line`. Before, it measured the first token itself. That is the same value unless a documentation comment that leads the root stands in front of the token on its line (`K: /** k */ if`). In that case, measuring the token put the braces 9 columns left of the label (test `TargetBehindALabelAndADocumentationCommentGetsItsBracesUnderTheLabel`). For FMT-PIPE-036 the two values agree, because nothing of the root stands in front of the `if`. | FMT-PIPE-017, FMT-PIPE-041 |

The label structure (decision 4) is about 25 lines in Core plus the rewiring above. That is far below escalation 9's bound, and it adds no new type. RH3208 and the RH5403 path (FMT-PIPE-041) now take the first label on the line from one function.

One RH3208 difference in principle: the old walk also went through a label whose statement stood behind the closing line of a multi-line comment that started behind the colon (`L: /* a` ⏎ `b */ int F() => 1;`). The shared owner does not count such a label, as FMT-PIPE-041's colon-line condition states. RH3208-003 now refers to that rule. No test covers that shape, and its output changes only there.

### Policy owners
- `rg -n "is LabeledStatementSyntax|LabeledStatementSyntax labeled" src`:
  - `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` is the new owner.
  - `RH3208…CodeFixProvider.GetListElement` finds the outermost label of any line, for list membership. That is a different question.
  - `LabelColonSpacingUtilities` decides colon spacing.
  - `LineBreakContainedBlockRewriter.TryGetContainedBlock` finds a labeled block.
  - `SwitchCaseBraceRewriter:349` unwraps labels for the switch section.
  - `RH5110…Analyzer:67` handles a declaration behind a label's colon, on the analyzer path.
  - None of these decides the first label on the line, so none is a copy.
- `rg -n "ElseIfLine|else-if-line" src`: no hits are left.

### Disputed tests or scope
All three are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLabelTests.cs`. Each fails under LF and CRLF.

- **`FixOfAnIfBehindALabelPutsTheBracesUnderTheLabel`**
  - The fix result matches `fixedData`: `VerifyCodeFixWithEndOfLine` passes.
  - The added `AssertFormattingChangesNothing(fixedData)` fails. Whole-document formatting inserts a blank line between `a--;` and `goto L;`, because FMT-BLANK-001 puts a blank line before a `goto` that is not the first statement of its block.
  - The fix's layout-only mode keeps the statements as parts and does not add that blank line, as on `main`.
  - So the assertion claims something no spec gives: FMT-PIPE-041 decides columns, not blank lines.
  - Fix for the test implementer: drop the assertion, or use a body without a jump statement, such as `a--; a++;`.
- **`FixOfStatementsBehindLabelsPutsTheBracesUnderTheFirstLabel`** and **`FixOfAnIfWithAnElseIfBehindALabelPutsEveryBraceUnderTheLabel`**
  - Both use `VerifyFixAllInOneIterationWithEndOfLine`. Its markup verification passes, so the Fix All result equals `fixedData`.
  - Its second half then applies one single fix per marked diagnostic: 4 and 2 respectively. One fix of an `if` with an `else` / `else if` formats the whole `if` and lays out both blocks. This was already so on `main`: `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.FixOfAnElseIfWithItsOwnElsePutsTheTrailingElseUnderTheFirstElse` marks two diagnostics and uses the single-fix helper.
  - So the loop runs out of diagnostics: "The analyzer did not report a fixable diagnostic".
  - `scripts/apply-fix.sh RH5403` on both inputs (fixtures in `/tmp/impl-fx`) gives exactly each test's `fixedData`: one action for `c++; L: if … else if …`, and one action per `if` / `do` for the other.
  - Fix for the test implementer: use `VerifyCodeFixWithEndOfLine`, or the markup-only Fix All check (`Verify` with `NumberOfFixAllIterations = 1`), for sources where one target holds several diagnostics.

## Whole run

### Production diff size
`git diff --shortstat 3f0a711 -- src` before the commit: `8 files changed, 147 insertions(+), 65 deletions(-)`. No new type. New members:
- `SyntaxTokenPositionUtilities.GetFirstLabelOnLine` (public, Core)
- `BracePlacer.GapNormalizer`
- `FormattingContext.RootDepthAnchorColumn`, replacing `RootElseIfLine`
- `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn`, replacing `ComputeElseIfLine`
- `LineBreakContainedBlockRewriter.GetEmbeddedStatement` and `EnsureEmbeddedStatementStartsLine`

### Deleted special cases
_N/A._

### Tests run
Every command was prefixed with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log` and run with `--no-install --configuration Debug`.

- **Baseline on 3f0a711:**
  - formatter filter of 05: `Failed: 33, Passed: 153`
  - analyzer filter of 05: `Failed: 17, Passed: 287`
- **Formatter**, the filter of 05 plus `ContainedBlockRewriterTests`: `Failed: 1, Passed: 187, Total: 188`. The one failure is `SemicolonThatDoesNotFollowALabelsColonGetsNoSpace` (disputed).
- **Formatter, neighbouring classes:**
  - Filter: `IdempotencyTests`, `BlankLineBeforeStatementFullPipelineTests`, `BlankLineBehindDirectiveBeforeTokenTests`, `BlankLineBeforeIfDirectiveAfterStatementTests`, `BlankLineBeforeStatementTests`, `CommentBeforeBraceBlankLineTests`, `BlankLineRequirementTests`, `LineBreakPhaseCommentTailStatementTests`, `IndentationTests`, `PipelineInvariantTests`, `BracePlacementTests`, `BracePlacerTests`, `BlockStatementHeadCommentTests`, `ContinuationLineIndentationTests`, `GluedCommentBlankLineTests`, `MultiLineGluedCommentBlankLineTests`, `PhaseLineBreakOwnershipTests`, `PhaseTreeRoundTrip`, `PostfixOperatorJoinTests`, `CompoundAssignmentLayoutTests`, `ForEachInSpacingTests`, `HorizontalSpacingTests`, `DisabledRegionLayoutTests`, `BuildConfigurationTests`, `LayoutComputerTests`, `SwitchCaseBrace*`
  - Result: `Passed: 695, Failed: 0`.
- **Analyzer:**
  - Filter: `RH5004`, `RH5103`, `RH5011`, `RH5405`, `RH5406`, `RH5407`, `RH3004`, `RH5111`, `RH5404`, `RH5417`, `RH3208`, `RH6003`, `RH5003`, `RH5403`, `RH5205`, `RH5204`
  - Result: `Failed: 6, Passed: 2155, Total: 2161`. The 6 failures are the three disputed RH5403 label tests under LF and CRLF.
- **`scripts/test.sh --project architecture`:** `Passed: 331, Failed: 0`.
- **Formatting:** `scripts/format.sh` over the 8 changed source files: `Formatted 0 of 8 file(s)`.

### Architecture findings
_None._ Decision 4's single owner is built, as described under #2232.

### Follow-up candidates
- **`sdd/formatter-architecture.md`, `LineBreakPhase` row.** It does not name the new decision: the line start of an unbraced embedded statement and of the `while` of a `do` (FMT-BREAK-070/071). This is documentation for the spec author or lead, and it does not touch code behavior.
