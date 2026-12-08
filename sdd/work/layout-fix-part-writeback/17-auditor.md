Role: auditor
Commit: fe223722a3a52a56db4d512433763c78fc44d4d3
Verdict: findings

My prompt carried only facts: the issue, slug, lane, branch, head, base, and the files to read. It held no intended fix, suspected cause, or hoped-for verdict, so there was nothing to set aside.

## Scope

This is a full audit of thoenissen/Reihitsu#1774.

- **Head:** fe223722a3a52a56db4d512433763c78fc44d4d3, the checkout I audited.
- **Base:** `origin/main` 69c6a114c90ab85efd7d69e16247f6c6fb7b4732, confirmed with `git ls-remote` and with `git merge-base --is-ancestor`, so it is merged.
- **Diff:** matches what handovers 08, 10, 12, and 13 describe:
  - `src` changes 61 files, among them the new types `KeptParts`, `KeptPart`, `KeptPartSkippingRewriter`, `KeptPartLayout`, and `ConstructPartsCodeFixUtilities`;
  - anchors are recorded by 17 contributors;
  - the eleven providers changed;
  - the formatter test edits are crefs only, apart from the new `ReihitsuFormatterLayoutOnlyModeTests`.
- **Lane check:** `scripts/lane-check.sh behavior-change` confirmed it.

Fixtures are under `/tmp/au1774/<dir>`. I ran them with `scripts/apply-fix.sh <RH####> <dir>` on the head. Where I compare with `main`, I ran the same fixture in a temporary worktree of 69c6a114. LF and CRLF agree in every run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` `MarkJoinedGaps`, `IsLineBreakMovingToken` | FC-016, FC-015, FC-044 | – | same requirement (FMT-PIPE-035, *Joins inside a part*) | **What happens.** The line-break phase moves the line break behind a conditional's `?` or `:` in front of that token (FMT-BREAK-018). FMT-BREAK-031 counts that move as a join, just like the binary-operator move. `IsLineBreakMovingToken` knows only commas, binary operators, and binary patterns. So the gap behind `?`/`:` is taken as joined, and the line break the phase wrote in front of `?`/`:` is removed again: a wrapped conditional inside a part collapses onto one line. That is neither `main`'s output nor the code as written.<br><br>**Expected.** FMT-PIPE-035 says "a line break that the phase moves into another gap of the part is kept where it is written", so the part should stay as written.<br><br>**Failing members (measured):**<ul><li>RH5403 statement `var r = a ?⏎b :⏎c;` → `var r = a ? b : c;` (`/tmp/au1774/r5403a`). `main` gives `a⏎? b⏎: c`.</li><li>RH5101 argument `a ?⏎1 :⏎2` → `a ? 1 : 2`.</li><li>RH5101 argument `a ?⏎1⏎: 2` → `a ? 1⏎: 2` (`/tmp/au1774/cond5101`).</li><li>RH5404 field `int _x = a ?⏎1 :⏎2;` → `int _x = a ? 1 : 2;` (`/tmp/au1774/cond5404`).</li><li>RH5308 parenthesized branch `(b ?⏎2 :⏎3)` → `(b ? 2 : 3)` (`/tmp/au1774/cond5308`).</li></ul>RH5102, RH5303–RH5305, and RH5417 parts take the same code path; I did not run them.<br><br>**Members that hold:**<ul><li>`b +⏎c`, kept as written.</li><li>`> 0 and⏎< 9`, kept.</li><li>`o is⏎string`, `i is⏎> 0`, and a chain with trailing dots: joined, as on `main` (`/tmp/au1774/mv5403`, `/tmp/au1774/r5403a`).</li></ul>**Rarity and tests.** RH5308 reports a conditional with a trailing `?` (`/tmp/au1774/diag5308`), so this is a rare class. No test covers it. | **Refuse the class by its cause, with a cheap check that reads the result:** treat a gap that loses its line break as a move whenever the neighbouring gap across one token gains one in the same rewriter, instead of keeping a list of token kinds. The narrow alternative is to add the conditional's `?` and `:` to the list.<br><br>The spec author names FMT-BREAK-018 in the bullet's list of moves. Add tests for the failing members. |
| 2 | high | `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs`, together with the indentation phase's own line rules (`RawStringLineShifts` and raw-string alignment under FMT-RAW-001/FMT-RAW-007, directive placement under FMT-INDENT-009, interpolation-hole lines) | FC-015, FC-022, FC-017 | – | same requirement (FMT-PIPE-035, *The later lines of a part*; SHARED-FIX-013; batch-1 answer: "a raw string moves with its first line") | **The class.** FMT-PIPE-035 fixes the column of every later line of a part. Three kinds of line are still placed by the indentation phase's own rule instead:<ul><li>**(a) Raw strings.** The content and closing-quote lines of a raw string whose closing quotes do not stand in the column of its opening quotes are realigned under the opening quotes, instead of moving by the part's shift.<ul><li>RH5403 statement `var s = """⏎    text⏎    """;` with shift 0: `text` and `"""` go from column 16 to 20. The spec keeps them at 16.</li><li>The same statement with shift +6: they go to 20, where the spec gives 16 (`/tmp/au1774/raw5403` a.cs and b.cs).</li><li>RH5101 raw interpolated argument moving by +10: its lines move by +9 (`/tmp/au1774/rawhole`).</li></ul>This is code people commonly write: a raw string in a statement of a reported block.</li><li>**(b) Directives.** A directive line (`#pragma`) written indented inside a part goes to column 0 (FMT-INDENT-009). The spec says it keeps its column, 14 in `/tmp/au1774/tabdir` b.cs.</li><li>**(c) Interpolation holes.** A line that starts at a hole of a multi-line non-raw interpolated string moves, where the spec says it keeps its column.<ul><li>`$@"a{⏎      x}b"`, shift +10: `x` goes from column 6 to 16.</li><li>`$"a{⏎x}b"`, shift +10: `x` goes from column 0 to 10 (`/tmp/au1774/quote` c.cs, `/tmp/au1774/hole` b.cs).</li><li>On a left shift, the moving hole line counts toward the "cannot keep its lines" check, so the whole argument is laid out as on `main` (`/tmp/au1774/hole` a.cs: `x` in column 12 instead of 6).</li></ul></li></ul>**Members that hold:**<ul><li>a raw string aligned under its opening quotes (`/tmp/au1774/raw5403` c.cs, and the existing RH5101 raw-string tests, both "passes on main");</li><li>a verbatim string line, and the closing quote of a verbatim interpolated string (`/tmp/au1774/quote` a.cs and b.cs);</li><li>disabled text, and a directive in column 0 (`/tmp/au1774/dir`);</li><li>an indented comment line, and an off-column comment line moved by the shift (`/tmp/au1774/cmt`).</li></ul>No test covers a failing member. The raw-string tests use aligned literals only, so they cannot fall the way (a) does (FC-017). | **One owner for the column of a later line of a part:** `KeptPartLayout` moves raw-string lines by the line's delta, keeps a directive line's written column, and keeps a hole line's column. A line that keeps its column is not counted toward the "cannot keep its lines" check.<br><br>If the lead prefers a refusal for (b) and (c), which are rare, the option is to lay out such a part as if it were no part. That is a visible output, so it goes to the lead. (a) follows a maintainer answer and needs the code change. Add tests for each failing member. |
| 3 | high | `KeptParts.Mark`, `KeptParts.RemoveMarks`, `KeptParts.Restore` (and the pipeline's per-phase calls) | FC-046 | – | PR-introduced | **What happens.** The RH5101 fix grows about quadratically with the number of parts.<br><br>**Measurements.** `apply-fix.sh` wall time for both arms, start-up included, on `M(⏎1+2, 1+2, …)` (`/tmp/au1774/cost<n>`):<ul><li>head: 2000 args 12.0 s, 8000 args 117.7 s, 16000 args 396.7 s;</li><li>`main`: 2000 args 6.8 s, 8000 args 10.2 s, 16000 args 11.9 s;</li><li>head with 8000 one-token args (`1`): 29.8 s.</li></ul>**Probable cause.** Each of these calls Roslyn's `ReplaceSyntax`/`ReplaceTokens` with one entry per part token (and per part node), and Roslyn's replacer checks every node it visits against every replaced span:<ul><li>`Mark` also walks `DescendantTokens(span)` and `DescendantNodes(span)` from the target once per part;</li><li>`RemoveMarks` replaces every marked node and token;</li><li>`Restore` replaces every part token that a phase respaced.</li></ul>The owner should confirm this with a profiler.<br><br>**Who reaches it.** Large collection initializers (RH5303/RH5305) and argument lists reach this through the IDE fix. | Mark, restore, and unmark in single linear passes: one rewriter keyed by annotation data or position, rather than replace calls carrying one entry per token. Check the growth against `main` at about 8000 parts. |
| 4 | medium | `tests/Reihitsu.Analyzer.Test/Formatting/RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.cs` `FixCompletesForALongListAndADeeplyNestedArgument` | FC-046, FC-017 | – | PR-introduced | The cost test has no time bound. At 2000 arguments the quadratic path of #3 costs about 2.5 s per application, so the test stays green whatever the cost grows to. | Make it a time-bounded test sized so that a quadratic path exceeds the bound by a wide margin, also on a loaded machine (the FC-046 matrix), and make sure parsing does not dominate the measured time. |
| 5 | low | `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` `HoldsTabInFrontOfALineOfAPart` against SHARED-FIX-013 *Withholding* | FC-001, FC-002 | – | same requirement | **Spec against code.** SHARED-FIX-013 withholds the fix for a tab "in the whitespace in front of one of its lines". The guard delegates to `HoldsTabInFrontOfMovingLine`, which skips lines that keep their column, and its summary says so.<br><br>**Evidence.** `\t#pragma warning disable CS0168` inside a moved RH5403 statement is offered (`/tmp/au1774/tabdir` a.cs). Today the tab is lost because the line goes to column 0 (#2b). Once #2b is repaired, the tab would be kept. | Align the two statements. The suggestion is that the spec author words *Withholding* as "in front of one of its lines that moves", since the code's reason holds: a line that does not move needs no tab width. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether a line break removed from a part's gap is a join or a move | One part's gap and its two neighbours, before and after each line-break rewriter (`MarkJoinedGaps`), through the token kinds in `IsLineBreakMovingToken` | The rewriters that move a line break across a token: `BinaryOperatorLineBreakRewriter` with `PatternLineStartUtilities.StartsOwnLine` (FMT-BREAK-017), the comma placement in `LineBreakListRewriter` (FMT-BREAK-012), `TernaryLineBreakRewriter` (FMT-BREAK-018) | They differ at the conditional's `?` and `:` | finding #1 |
| Withholding for a tab | Each multi-line part; from the start of its line when the part starts that line; lines that keep their column skipped | SHARED-FIX-013 *Withholding*; FMT-PIPE-035's statement of what callers pass | Narrower than the spec: lines that keep their column | finding #5 |
| A part that cannot keep its lines | Every line `KeptPartLayout.PlaceLine` places; `column < RootLineStartColumn` | FMT-PIPE-035 *cannot keep*: only moving lines count; a line exactly in that column keeps the code | The boundary agrees (RH5102 exact-column and one-left tests). Hole lines that should keep their column are counted | part of #2c |
| Blank lines kept between two parts | The adjacent pair whose last token's `GetNextToken()` is the next part's first token | FMT-PIPE-035 *Blank lines between parts*: no token of the target between them | agrees | ok |
| Rewriters that change tokens skip a part | The outermost nodes inside a part span, annotated in `Mark`. `KeptPartSkippingRewriter.Visit` skips them. Attribute-list split and merge and the field split check the post-visit node again | FMT-PIPE-035 *A part's code* | Agrees. All 16 structural transforms and `SwitchCaseBraceRewriter` derive from it, and the extra guards are needed because those three transforms post-process the visited node | ok |
| Joined token and anchor | `GetAnchorIndex`: an anchor among the part's tokens in front of the line; otherwise index 0 | FMT-PIPE-035 *line laid out from a token a join moves*; FMT-INDENT-030 | agrees (decision 18) | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tokens the line-break phase moves a line break across | `KeptParts.IsLineBreakMovingToken` (private list); `BinaryOperatorLineBreakRewriter`, `PatternLineStartUtilities.StartsOwnLine`, `LineBreakListRewriter`, `TernaryLineBreakRewriter` (the behavior) | Two owners, and they have drifted: finding #1, architecture A |
| The column of a later line of a part | `KeptPartLayout` (token-start lines); `RawStringLineShifts` and raw-string alignment; the directive indentation of FMT-INDENT-009; the hole-line handling in `LayoutModel` | Two owners per kind of line: finding #2, architecture B |
| Tab in front of a moving line | `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLine` (owner); used by `ConstructPartsCodeFixUtilities`, RH3004, RH7004 | one owner |
| A line that keeps its column | `SyntaxIndentationUtilities.KeepsItsColumn` (owner); used by `KeptPartLayout` and `TryShiftMovedLines` | One owner. The directive branch is overridden by FMT-INDENT-009 placement (#2b) |
| The anchor of a line | Recorded by the contributors in `TokenLayout.Anchor`; read by `KeptPartLayout` | one owner (decision 18) |
| A token's placed column | `LayoutComputer.GetAdjustedColumn`, read by `KeptPartLayout.GetDelta` | one owner |
| Initializer and statement parts | `ConstructPartsCodeFixUtilities.GetInitializerElementParts` (RH5303, RH5304); `GetStatementParts` (RH5403, RH5417) | one owner each |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ReihitsuFormatterLayoutOnlyModeTests` (2 tests) | FMT-PIPE-035 joined-token anchor: exact output | A different column of `"b"`, the lambda, or its block | Exact text under LF and CRLF, plus a second pass that must change nothing | adequate |
| New and changed RH5101–RH5417 fix tests (06, 10) | Exact fix result per rule spec | Any output change | `VerifyCodeFixWithEndOfLine` / `VerifyEachCodeFixWithEndOfLine` under LF and CRLF; outer tests add `TryApplyCodeFixAtAsync` plus a markup `Verify` | adequate for what they cover. Raw strings are covered only where aligned under their opening quotes, so #2a is not covered |
| RH5101 `FixCompletesForALongListAndADeeplyNestedArgument` | FC-046 cost | A quadratic path | No time bound; 2000 arguments | weak: finding #4 |
| Tab tests (RH5101, RH5102) | SHARED-FIX-013 withholding at both sides of the boundary | A fix offered or withheld wrongly | `VerifyNoCodeFixIsOffered` / `VerifyCodeFixWithEndOfLine` | adequate for code lines. Directive lines: #5 |
| Formatter test edits in 26 files | none (cref text only) | — | — | Confirmed cref-only: I filtered the diff for added or removed lines without `cref` and found none |

## Failure classes dismissed
- FC-003: both sides are tested for the cannot-keep boundary (exact column and one left) and for tabs (between tokens and in front of a line).
- FC-004, FC-005, FC-019, FC-020, FC-021 (gap trivia): I ran RH5404 members with `#if NEVER` / disabled text, `/* */`, `/** */`, an end-of-line `//`, and a `#pragma` pair in the gaps (`/tmp/au1774/gap5404`). Every comment, directive, and disabled text is kept, and no blank line is inserted. Directives inside a part, `#if`/`#elif`/`#else`/`#endif` (`/tmp/au1774/dir`), keep their text, and disabled lines keep their column. The one failure is the column of an indented directive, which is #2b.
- FC-006, FC-022: the closing quote of a verbatim interpolated string written in column 0 keeps its column, so the literal's value is unchanged (`/tmp/au1774/quote`). Raw strings keep their value under #2a, because only their indentation relative to the code changes.
- FC-007, FC-009: every fixture ran to `fixed (… 1 iteration(s))`. The shape and anchor defects the skeptic found (Defects 1 and 2) are covered by tests.
- FC-008: four providers moved to `DocumentOrderFixAllProvider`, and the existing `GetFixAllScenario` overrides pin nested constructs (decisions 3 and 21).
- FC-010, FC-011: the layout-only tests assert that a second pass changes nothing. The retry loop in `ReihitsuFormatter.FormatAroundPartsAsync` removes at least one part per round, so it ends. `LayoutComputer` sweeps compare columns only, and `TokenLayout` equality is not used.
- FC-012: the parts are put back after each phase and each line-break rewriter, so no phase undoes a kept part, apart from the line rules in #2.
- FC-013, FC-014: the fix keeps code that other rules may report; that is decided by SHARED-FIX-013 and the maintainer's answers. No new rule.
- FC-018, FC-036: no rename.
- FC-023, FC-024, FC-025: the parts are taken by span and token, not by name. Expression-bodied members inside a part are skipped by the structural transforms, as the spec requires.
- FC-026: `FixKeepsTheCodeOfArgumentsWithTheSameTokensButDifferentSpacing`. The parts are mapped by annotation, not by text.
- FC-027, FC-029: the parents are taken from each provider's `GetParts`. Nested constructs are covered by the outer tests.
- FC-028, FC-041: the layout-only mode exists only on the document entry point, and no detached counterpart was added.
- FC-030: the target is the reported construct (for RH5308, the outermost conditional, as before).
- FC-031: the summaries of `FormattingContext`, `FormattingPipeline.KeepParts`, `ReihitsuFormatter`, `LayoutModel`, `TokenLayout`, and `KeptPartLayout` describe the new code. No `TODO`, and no tracker number.
- FC-032: I relied on no project result gathered before a compiled change. Every fixture ran on the head build.
- FC-033, FC-034, FC-035: the expected values come from the spec (06, 10). The tests run LF and CRLF.
- FC-037: no comment-only claim.
- FC-038 to FC-043: no unsupported shape is declared or changed. SHARED-FIX-010 still withholds whole constructs, as recorded in the follow-up candidates.
- FC-040: the documentation comments in the gaps are formatted as on `main`.
- FC-044: dismissed for the anchor (decision 18 reads it), but it applies to #1, where the list of moving tokens predicts the line-break phase.
- FC-045: no type reading.

## Architecture findings
A. **The tokens the line-break phase moves a line break across.** `KeptParts.IsLineBreakMovingToken` keeps a private list of those tokens: binary operators, binary patterns, and commas. The behavior is owned by `BinaryOperatorLineBreakRewriter` / `PatternLineStartUtilities`, `LineBreakListRewriter`, and `TernaryLineBreakRewriter`.
- **Decision they share:** whether a removed line break inside a part is a join or a move.
- **Input that shows the disagreement:** `var r = a ?⏎b :⏎c;` in an RH5403 statement (#1).
- **Refusing by the cause:** read the result already at hand (a lost line break next to a gained one across one token is a move), not a list of token kinds. The class is rare, because RH5308 reports it.

B. **The column of a later line of a part.** `KeptPartLayout` decides it for the lines a token starts. The indentation phase still decides it, by its own rule, for:
- the lines of a raw string literal (`RawStringLineShifts`, FMT-RAW alignment);
- the line of a directive (FMT-INDENT-009);
- the line that starts at an interpolation hole.

FMT-PIPE-035 states one column for all of them. The disagreement shows on the inputs of #2: a raw string in a statement with shift 0, an indented `#pragma`, and `$"a{⏎x}b"`. Case (a) involves code people commonly write, so refusing it alone is not enough. The change stays inside `Reihitsu.Formatter/Pipeline/Indentation`, which this run already changes.

## Hints
- `ContinuationLineContributor.cs` gained a UTF-8 BOM in this run (`-using` → `+﻿using`). Its neighbours carry one, so this is likely the formatter's doing and harmless.
- `KeptParts.FromValues` rebuilds structured trivia inside a part with a standalone `SyntaxFactory.ParseLeadingTrivia`, one trivia at a time, so an `#else` or `#endif` is parsed without its `#if`. The text came out intact in every fixture (`/tmp/au1774/dir`), and the output is text, so I found no defect.
- A tab between two tokens of a part stays in the whitespace that every later phase sees (FMT-PIPE-019 does not hold inside a part). It changes no column the analyzers and the formatter count differently in any fixture I ran.

## Follow-up candidates
_None._ The run's three follow-up candidates in `00-lead.md` stand. I found no further defect outside the run.
