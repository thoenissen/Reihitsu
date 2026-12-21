Role: auditor
Commit: d09c1ae971fd05c415945ce54fb6b60eb7aab68b
Verdict: pass, text cleanup (#2250: pass; #2232: pass, text cleanup, finding #4)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer's chat lines that came with the spawn were background only, and I did not act on them. I worked from `00-lead.md` (decisions 13 to 23), `11-auditor.md`, the handovers 12 to 25, RH3208-003, RH5403-003, FMT-PIPE-041, the change doc, and the repair diff.

Tools: fixtures under `/tmp/aud26/`, outside the repository. I used `scripts/apply-fix.sh` (RH5403, RH3208, LF and CRLF), `scripts/apply-fix.sh --diagnostics-only RH5403`, and `scripts/format.sh` (two passes, LF and CRLF compared). I made one focused `scripts/test.sh` run, which is recorded in the timing log.

## Scope

- **State.** Head `d09c1ae`, which is the checkout, with a clean worktree. `git ls-remote origin refs/heads/main` gives `68909056217c7ca8fcef54dbb8f45344cadbcd68`, which is an ancestor of the head (merged).
- **Repair delta against `c8698b6`.** `git diff c8698b6 HEAD` touches 159 files. Most of them are `main`'s own work from the merges of `47a8afc` and `6890905`. I audited `main`'s work only where it meets the run's code.
- **The run's own repair changes:**
  - production (6 files):
    - `SyntaxTokenPositionUtilities.cs`: new `HasCommentInFrontOfLabelAnchor`, plus the summary of `GetFirstLabelOnLine`;
    - the RH3208 and RH5403 providers: the new guard;
    - `LineBreakContainedBlockRewriter` and `LineBreakPhase`: the constructor (decision 15);
    - `BracePlacer.cs`: reverted, and now byte-identical to `origin/main`;
    - FMT-BREAK-073/074 renumbering in comments.
  - tests: RH3208, RH5403 (label and analyzer test files), `ContainedBlockRewriterTests`, and the retags of decision 23;
  - specs: RH3208-003, RH5403-003, FMT-PIPE-041, the requirement-ID ledger, and the change doc.
- The diff is what handovers 12 to 25 describe. The scope did not grow beyond the label fixes, the constructor, and the renumbering, so this is a delta audit, not a full one.
- `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.

### Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | RH3208 and RH5403 both call the one Core check `HasCommentInFrontOfLabelAnchor`. I traced every member that #1 listed:<br>• `L: /* a` ⏎ `b */ int F()` is withheld (`NoFixIsOfferedForALocalFunctionBehindAMultiLineCommentThatBeginsBehindTheColon`).<br>• `A: /* x` ⏎ `y */ B: int F()` is withheld (`…BehindAFurtherLabel…`).<br>• RH5403 `L: /* a` ⏎ `b */ if` is withheld (`NoFixIsOfferedForAnIfBehindAMultiLineCommentThatBeginsBehindTheLabelsColon`).<br>• The holding members stay fixed: `L: /* a */ int F()`, `/** */` on the colon's line, `case 1:`, `c++;`, and a label on its own line.<br>• RH3208-003, FMT-PIPE-041, the change doc's *What* sentence, and decision 11 were all corrected. |
| 2 | closed | `RH5403StatementMustNotBeOnSingleLineAnalyzerTests.FixOfAnElseIfWithADocumentationCommentBetweenElseAndIfPutsTheBracesUnderTheElse` (FMT-PIPE-036, LF and CRLF, documentation comments parsed) pins columns 8 and 12. |
| 3 | closed | `LineBreakContainedBlockRewriter(TokenGapNormalizer, BracePlacer, CancellationToken)` takes the same arguments as its siblings. `LineBreakPhase.CreateRewriters` passes `gapNormalizer`. `BracePlacer.cs` equals `origin/main` (`git diff --quiet origin/main HEAD -- …BracePlacer.cs`). |

The earlier hints are also resolved:
- The RH3208 test summary now says "the first label on its line".
- The summary of `GetFirstLabelOnLine` says that it returns the labeled statement.

## thoenissen/Reihitsu#2250

### Findings

_None._ The repair touches this issue only through the constructor (decision 15) and the FMT-BREAK-073/074 renumbering (decision 23).

### Checked

- **The merged `main` meets the run's line breaks.** `main` took FMT-BREAK-070 to 072 and token-alone joins, which include `yield`, `goto`, and `await` heads, `..`, and declaration `;`. I probed `/tmp/aud26/fmt/a.cs` and `/tmp/aud26/fmt2/a.cs`. Each was formatted twice under LF and CRLF, was stable, and gave the same output under both endings. The probes:
  - `while (a) yield` ⏎ `return 1;`
  - `do yield` ⏎ `break; while (a);`
  - `foreach (… in xs[1` ⏎ `..2]) …`
  - `for (;;) goto` ⏎ `L;`
  - `while (a) await` ⏎ `foreach …`
  - `lock (this) await` ⏎ `using (d) …`
  - `while (a) goto` ⏎ `case 2;` inside a switch section
  - `lock (o) ;`
  - nested `using`
  - `while (a) if (a) { … }`
  - `do a = false; /* d */ while (a);`

  In every probe, `main` joins its gap and the embedded statement then starts its own line, one level deeper (FMT-BREAK-073/074). The switch section is braced, with `break;` behind the block (FMT-SWITCH-003).
- **Focused run on the merged head.** `scripts/test.sh --no-install --configuration Debug --project formatter --filter "…ReihitsuFormatterDetachedRootTests|…ContainedBlockRewriterTests|…EmbeddedStatementLineBreakTests"` gave `Passed! - Failed: 0, Passed: 77`. `23-test-implementer.md` covers the other classes of the run on this head.

## thoenissen/Reihitsu#2232

### Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `sdd/specs/formatter/pipeline.md`, FMT-PIPE-041, the sentence on `FormatNodeInDocumentWithContextAsync`: "It is withheld when a comment stands directly in front of the first label on the local function's line, or begins on a label's colon line and ends on the local function's line in front of it (RH3208-003)". The same looser restatement is in the intro sentences of `sdd/specs/analyzer/RH3208.md` and `sdd/specs/analyzer/RH5403.md` ("a comment in front of the label or the local function / the statement on its line") and in the *What* paragraph of `sdd/changes/2026-12/embedded-statement-lines.md` | FC-015 (one rule stated in more than one place) | – | PR-introduced | **The restatements do not say "directly in front of the anchor", so read literally they withhold inputs that RH3208-003 and RH5403-003 offer.**<br>• In `L: /* a */ int F() => 1;`, a comment begins on `L`'s colon line and ends on `F`'s line, in front of `F`. FMT-PIPE-041's second alternative therefore withholds it.<br>• In `A: /* x */ B: int F() => 1;`, the comment does the same in front of `F`.<br>• RH3208-003 offers both, and `FixLaysOutTheBlockFromTheLabelBehindACommentOnTheLineOfTheColon` and `FixLaysOutTheBlockFromTheFirstLabelBehindACommentBetweenTwoLabels` pin them as fixed.<br>• The intros' "in front of … the statement on its line" likewise covers `K: /* k */ if`, which RH5403-003 offers.<br>• The code (`HasCommentInFrontOfLabelAnchor`) and the two owning requirements agree with each other. Only the paraphrases drift.<br>This is text only: no compiled behavior, diagnostic, or rule metadata can change. | In FMT-PIPE-041, state the second alternative as RH3208-003 does: when no label's colon stands on the local function's line, a comment directly in front of the local function that begins on a label's colon line. Or replace the paraphrase with "withheld for the class RH3208-003 states". In the three summaries, say "directly in front of the first label or, below the label's colon line, of the statement", or drop the condition and point to the requirement. |

### Checked

- **Guard against the specs.** `HasCommentInFrontOfLabelAnchor` follows RH3208-003 and RH5403-003 clause by clause:
  - "the statement of a labeled statement" is the check `statement.Parent is LabeledStatementSyntax`;
  - the anchor is `GetFirstLabelOnLine(statement)?.Identifier`, or else the statement's first token;
  - "the gap directly in front of the anchor" is the previous token's trailing trivia plus the anchor's leading trivia;
  - "ends on the anchor's line" compares the line of `trivia.Span.End`;
  - "the anchor is a label, or the comment begins on a label's colon line" is `firstLabel != null || BeginsOnALabelColonLine`.
- **Probes on the head** (`/tmp/aud26/r5403*`, `/tmp/aud26/r3208*`, `apply-fix.sh`, LF and CRLF). Every probe matched the spec, and every probe in the withheld class reported its diagnostic with no fix offered.

  The fix was withheld for:
  - `A:` ⏎ `/* x */ B: if` and `… B: int F()` (the anchor is `B`);
  - `L: /* a */ /* b` ⏎ `c */ if`;
  - `/** a */ L: if`;
  - `/* a */ L: if (a)` ⏎ `{` … `}` ⏎ `else { c--; }` (the `else` block's statement is the labeled `if`);
  - `L: /* a` ⏎ `b */ [System.Obsolete] int F()` (the anchor is `[`);
  - `c++; /* x */ L: if` and `case 1: /* x */ L: if`. These are over-refusals that the spec states ("whatever stands in front of the comment").

  The fix was offered for:
  - `L:` ⏎ `/* a */ int F()` and `L:` ⏎ `/* a` ⏎ `b */ int F()`: column 8, as formatting writes it. `15-test-implementer.md` asked whether both fixes reach one check. `rg HasCommentInFrontOfLabelAnchor` shows that they do;
  - `/** a */` ⏎ `L: if`, `L: /** a` ⏎ `b */` ⏎ `if`, `L:` ⏎ `/** a */ if`, and the RH3208 analogues. Here a `/** */` ends the line in front of the anchor, so the span of the documentation trivia does not reach the anchor's line;
  - a statement with no label behind a multi-line comment: column 8.
- **`else if`.** For `/* a */ L: if (a) { c++; } else if (b) { c++; }`, the outer `if`'s block is withheld. The inner `if`'s block is fixed on the FMT-PIPE-036 path, as RH5403-003 states.
- **FC-043.** The guard and `ApplyCodeFixAsync` take the same statement, `block.Parent?.FirstAncestorOrSelf<StatementSyntax>()`. RH3208 guards the reported node, and the formatter's input is its first label on the line. The refusal reads the same anchor that `GetFormattingInput` uses.
- **A labeled block.** `L: { c++; }` and `/* a */ L: { c++; }` are not reported by RH5403 (`--diagnostics-only`: no diagnostic), so the guard's `Parent is LabeledStatementSyntax` start condition misses no reported case.
- **Fix All.** `DocumentOrderFixAllProvider` calls `RegisterCodeFixesAsync` per diagnostic, so a withheld statement stays reported. `FixAllLeavesTheStatementBehindAMultiLineCommentThatEndsOnTheLabelsLineAndFixesItsNeighbour` pins this for RH5403. RH3208 shares the provider.

## Whole run

### Findings

_None_ beyond #4.

### Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Statement behind a label (`HasCommentInFrontOfLabelAnchor`) | `statement.Parent is LabeledStatementSyntax` | RH3208-003 and RH5403-003 "directly or through further labeled statements"; FMT-PIPE-041 "the statement of a labeled statement" | Equal. `BeginsOnALabelColonLine` walks every enclosing labeled statement | holds |
| Anchor | `GetFirstLabelOnLine(statement)?.Identifier ?? statement.GetFirstToken()` | The anchor that both fixes lay out from: `ComputeDepthAnchorColumn` (formatter) and `GetFirstLabelOnLineOrSelf` (RH3208), both through `GetFirstLabelOnLine` | One owner. The refusal reads the same anchor as the layout | holds |
| Comment in front of the anchor | Previous token's trailing trivia plus the anchor's leading trivia; `/* */` and `/** */` kinds only; end line equal to the anchor's line | The specs' "the gap directly in front of the anchor … ends on the anchor's line" (decisions 20 and 21) | Equal. `//` and `///` end their line, so they cannot end in front of a token on it. A directive or disabled text also ends its line. Both sides are pinned: directly in front (`/* a */ L:`) is withheld, a token between (`/* x */ c++; L:`) is offered. On the end-line boundary: a comment ending on a line of its own is offered, one ending on the anchor's line is withheld | holds |
| Begins on a colon line (anchor is the statement) | Comment start line against the colon line of each enclosing label | Specs: "the comment begins on the line of the colon of a label in front of the statement" | Equal. Both sides are pinned: `L: /* a` ⏎ `b */ if` is withheld, `L:` ⏎ `/* a */ if` is offered | holds |
| Over-refusals | `/* a */ L: int F()`, `/* a` ⏎ `b */ L: int F()`, `L: /** a` ⏎ `b */ int F()`, `c++; /* x */ L: if` | The specs state them as deliberate (decisions 17 and 19; "whatever stands in front of the comment") | As specified | holds |
| FMT-PIPE-041's restatement of the RH3208 class | — | RH3208-003 | Differs in text only | finding #4 |

### Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Withholding behind a label with a comment in front of the anchor | `rg "HasCommentInFrontOfLabelAnchor\|BeginsOnALabelColonLine" src` finds one owner, `SyntaxTokenPositionUtilities` (Core). It has two readers: the RH3208 provider's `CanRegisterCodeFix` and the RH5403 provider's `RegisterCodeFixesCoreAsync`. No private copy exists | One owner in code. The spec text has drifted restatements (finding #4) |
| First label on the line | `GetFirstLabelOnLine` (Core), read by `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn`, `RH3208…GetFirstLabelOnLineOrSelf`, and `HasCommentInFrontOfLabelAnchor` | One owner |
| `/* */` or `/** */` kind test | Inline in `HasCommentInFrontOfLabelAnchor` and in the existing `IsBehindMultiLineCommentTail` (same file). `SyntaxTriviaUtilities.IsCommentTrivia` would also match `//` and `///` (`16-implementer.md`) | Not a policy copy: a two-kind test with the same meaning in one file. No defect |
| Embedded-statement owners | Unchanged since the first audit (F6 cleanup) | Unchanged |

### Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH3208 `NoFixIsOffered…` (7 tests × LF/CRLF) | The diagnostic is reported and no action is offered for each cell of the withheld class | An action is offered, or the diagnostic disappears | `VerifyNoCodeFixIsOffered` | adequate |
| RH3208 `FixLaysOutTheBlockFromTheLabelBelowAMultiLineCommentThatEndsOnALineOfItsOwn`, `…FromTheFirstLabelBehindACommentBetweenTwoLabels` | The fix on the offered side gives exact output, and formatting it changes nothing (SHARED-FIX-007) | A wrong column, or formatting moves the block | `VerifyCodeFixWithEndOfLine` + `AssertFormattingChangesNothing` | adequate |
| RH3208 `FixLaysOutTheBlockFromTheLocalFunctionBelowAMultiLineCommentThatEndsOnALineOfItsOwn`, `FixLaysOutTheBlockFromTheLabelBehindACommentAndAStatement` | Exact output on the offered side | A wrong column | `VerifyCodeFixWithEndOfLine` | adequate. The first has no formatting assertion, but its column 8 is the formatter's (probe in `12-spec-author.md`). The second's label moves under formatting by design (`20-test-implementer.md`) |
| RH5403 `NoFixIsOffered…` (5 × LF/CRLF) | As for RH3208 | As above | `VerifyNoCodeFixIsOffered` | adequate |
| RH5403 positive neighbours (4, with `AssertFormattingChangesNothing`) and `FixOfAnIfBehindALabelBehindACommentAndAStatementPutsTheBracesUnderTheLabel` | Exact output; parity with the formatter where the label stays | A wrong column, or formatting moves the braces | as above | adequate |
| RH5403 `FixAllLeavesTheStatementBehindAMultiLineCommentThatEndsOnTheLabelsLineAndFixesItsNeighbour` | Fix All fixes the neighbour and leaves the withheld diagnostic, which is marked in the expected source | The withheld `while` gets rewritten, or the neighbour is not fixed | `Verify` with `MarkupMode.Allow` on fixed and batch states | adequate |
| `FixOfAnElseIfWithADocumentationCommentBetweenElseAndIfPutsTheBracesUnderTheElse` | FMT-PIPE-036 columns 8/12 with a `/** */` leading the `if` | Columns 0/3 (the `main` value) | `VerifyCodeFixWithEndOfLine`, documentation comments parsed | adequate |
| `ContainedBlockRewriterTests` (constructor only) and the decision-23 retags | No assertion changed | — | — | adequate |

### Failure classes dismissed

Repair delta only. Every class the first audit dismissed for the run's formatter code stays dismissed: the formatter's behavior did not change in the repair. The constructor change is structural, and the renumbering touches comments only.

- **FC-001, FC-002, FC-003:** see the guard-scope table. Every qualifier ("directly", "ends on the anchor's line", "label or colon line") is an explicit condition, and each is pinned on both sides.
- **FC-004, FC-005, FC-019 to FC-021:** the repair adds a refusal, not an edit. Withholding drops no trivia.
- **FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045:** no rewrite, rename, or type read was added.
- **FC-007, FC-008, FC-009:** a withheld fix is not registered, and Fix All re-registers per diagnostic. The offered cells converge in one iteration (`apply-fix.sh`: 1 iteration).
- **FC-010 to FC-012:** no formatter phase changed in the repair. The merged-`main` probes were stable under LF and CRLF.
- **FC-013, FC-014:** no new rule. The withheld class exists so that the fixes do not disagree with formatting (SHARED-FIX-007).
- **FC-015, FC-016:** one Core owner, read by both fixes; finding #4 is the text side. The `else if` sibling is outside the class by spec, and F8 is in the lead's register.
- **FC-017:** see the assertion table.
- **FC-027:** parents of the labeled statement are covered by the specs' tests: method block, switch section, and nested labels. A lambda block reaches the same check.
- **FC-028:** the guard runs on the document tree in both fixes. No formatter entry point changed.
- **FC-030, FC-032:** no new formatting scope. The validator re-gathers project results.
- **FC-031:** the summaries of `HasCommentInFrontOfLabelAnchor`, `GetFirstLabelOnLine`, the RH3208 `CanRegisterCodeFix` remarks, the constructor parameters, and the renumbered rewriter comments all describe the code. Finding #4 concerns spec text, not code comments.
- **FC-033 to FC-035:** the expected values come from the specs and decisions 5, 17, 19, and 20, run under LF and CRLF.
- **FC-037:** not text-only.
- **FC-038 to FC-043:** no shape declared, and the precheck is unchanged by the run. Escalation 10 stays the lead's. For FC-040, the guard matches `/* */` and `/** */` in both documentation modes, and the tests run with documentation parsed. FC-043 is checked under #2232.
- **FC-044:** the refusal is a cheap trivia-position check on the cause. It models no column.
- **FC-046:** `GetFirstLabelOnLine` is linear in the labels of one line. The trivia scan covers one gap and runs once per code-fix registration.

Matrices:
- *Trivia in a gap* (the anchor's gap): none, `/* */`, `/** */`, and two comments. A directive or a `//` ends the line, so it is outside the class. On one line, on a line of its own, and spanning lines.
- *What stands in front of an anchor token*: nothing, a comment, a token, a token then a comment, a comment then a token, `case`, and a further label.

### Architecture findings

_None._ The repair refused the class by its cause in one shared Core check (decisions 18 and 19), as `findings.md`, *Refuse by the cause, not by the cells*, asks. No finding of this audit repeats #1, #2, or #3.

### Hints

- `SyntaxTokenPositionUtilities.HasCommentInFrontOfLabelAnchor` and `GetFirstLabelOnLine` are public Core members without a direct test in `tests/Reihitsu.Core.Test/SyntaxTokenPositionUtilitiesTests.cs`. The RH3208 and RH5403 analyzer tests cover them indirectly, cell by cell.
- The RH3208 cell `L:` ⏎ `/* a */ int F() => 1;` (offered, column 8, the formatter's column) has no RH3208 test. RH5403's `FixOfAnIfBehindACommentBelowALabelOnALineOfItsOwnIsOffered` covers the shared condition through the same check.

### Follow-up candidates

_None_ new. F6 (cleanup) and F8 (`register`) stay as `00-lead.md` lists them.
