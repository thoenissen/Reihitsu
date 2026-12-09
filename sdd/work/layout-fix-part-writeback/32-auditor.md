Role: auditor
Commit: 9a52835fda8c53118a11d26c9117234d7a44ffb2
Verdict: findings

My prompt carried facts only: the issue, slug, lane, branch, head, base, the previous audit, the handovers and decisions that form the repair, the one input class handover 29 names without a fixture, and that this is the run's last repair round. It held no intended fix, suspected cause, or hoped-for verdict.

## Scope
- **Head:** 9a52835fda8c53118a11d26c9117234d7a44ffb2, the checkout.
- **Base:** `origin/main` 179e7fbb35da28aa26518c56419a2a5f668d2c4b, the SHA in my prompt. `git merge-base --is-ancestor` confirms it is merged.
- **Audit kind:** repair delta against 64f3ba60 (audit 26). The repair is handovers 27–31 and `00-lead.md` decisions 30–34.
- **Diff matches the handovers.** `git diff --stat 64f3ba60 HEAD` shows:
  - production: `KeptParts.cs`, `KeptPartLayout.cs`, `LayoutModel.cs` (29);
  - spec: `pipeline.md` (27) and the change doc (27);
  - tests: the RH5101, RH5102, and RH5403 test classes (28);
  - handovers 26–31 and `00-lead.md`.
- **Scope did not grow.** The repair stays in `Reihitsu.Formatter/Pipeline/Core` and `Pipeline/Indentation`, and in FMT-PIPE-035 and the change doc. `scripts/lane-check.sh behavior-change`: confirmed.
- **How I checked:**
  - Fixtures are under `/tmp/au32/<dir>`, run with `scripts/apply-fix.sh` on the head build. LF and CRLF agree in every run, and every fix converged in 1 iteration.
  - The same fixtures also ran in a temporary worktree of 64f3ba60 (round 2), since removed.
  - `scripts/apply-fix.sh --diagnostics-only` ran over every RH5 and RH6 rule page ID, except the three reporting rules, to judge rarity.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 6 | closed | Every member #6 listed is now refused, as decision 31 decides, and the holding member keeps its code. Tests in 28: `?.` and `!.` are laid out as on `main`, and `.FirstOrDefault().⏎ToString()` is kept. `!?.`, which #6 did not run, is laid out the same way (`/tmp/au32/nfc`). The class recurs on a member #6 did not name: #8. |
| 7 | closed | r3 holds: `y}z")}}b` moves with the raw string, and `FixMovesALineInAHoleOfAnInterpolatedStringNestedInARawStringArgumentWithTheRawString` pins it. That test also falsifies the `GetEnclosingInterpolatedString` change, because a kept `y` line now gets raw shift 0 and would stay in column 2. The column-0 comment line in a raw hole keeps column 0 (decision 33). `LayoutModel.GetRawStringShift` returns 0 for a line `KeptPartLayout` keeps, so that line has one owner. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 8 | high | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` `MarkJoinedGaps` (`previousDistance > 1 \|\| nextDistance > 1` decides before the single-token move); `sdd/specs/formatter/pipeline.md` FMT-PIPE-035 *Joins inside a part* | FC-001, FC-002, FC-003, FC-016 | #6 (and #1) | PR-introduced (by this repair, against FMT-PIPE-035 *Joins inside a part*: "the rule moves the line break, which MUST stay", with the examples `b +⏎a` and `a ?⏎b :⏎c`; change doc *What*: "A line break the formatter moves across one token, such as one behind a binary operator, stays") | **What happens.** A rewriter that moves two line breaks in one pass removes one gap with a single-token move on one side. On the other side lies the next moved line break, across the run of tokens between them. When that run has two or more tokens, `MarkJoinedGaps` measures distance ≥ 2 on that side and calls `MarkFailed` before it checks the single-token move on the first side. The part is then laid out as on `main`, and the blank line in front of the next statement is inserted (decision 34). Round 2 (64f3ba60) kept these parts as written. FMT-PIPE-035 states both outcomes for such a gap: the move clause and the new "two or more tokens" clause both match.<br><br>**Counterexample** (RH5403, `/tmp/au32/cond/b.cs`), inside `if (a) { c++; } else {…}`:<br>`var r = s.Length +⏎    s.Length +⏎    c;⏎return  r;`<br>Head gives `var r = s.Length⏎+ s.Length⏎+ c;`, with each `+` aligned under `s`, then a blank line and `return  r;`. Round 2 kept the statement as written.<br><br>**Failing members** (axis: the rule that moves × the length of the token run up to the next moved line break; head against 64f3ba60, LF and CRLF):<ul><li>binary operator (FMT-BREAK-017): `b.cs` above;</li><li>pattern combinator: `o is int or⏎System.String or⏎long` → `o is int⏎or System.String⏎or long` (`/tmp/au32/cond2/f.cs`);</li><li>leading comma (FMT-BREAK-012): `F(s.Length⏎, s.Length⏎, c)` → `F(s.Length,⏎s.Length,⏎c)` (`/tmp/au32/cond/d.cs`);</li><li>conditional (FMT-BREAK-018): `a ?⏎s.Length :⏎c` → `a⏎? s.Length⏎: c` in RH5403 (`/tmp/au32/cond/a.cs`), and in RH5101 `F(⏎a ?⏎s.Length :⏎c,⏎1+2)` → `F(a⏎? s.Length⏎: c,⏎1+2)` (`/tmp/au32/r5101`). RH5308 reports this input, so this member alone is rare by definition.</li></ul>**Members that hold** (equal to round 2):<ul><li>single-token runs: `a ?⏎b :⏎c` (`c.cs`), `o is int or⏎string or⏎long` (`e.cs`);</li><li>a multi-token run with no further move behind it: `a ?⏎c :⏎s.Length` (`cond2/h.cs`);</li><li>the `.` test of 28;</li><li>a trailing-dot chain that the chain rule joins completely (`cond2/g.cs`).</li></ul>**Rarity.** No RH5 or RH6 rule reports the binary, comma, or combinator expressions: the sweep over every rule page ID found diagnostics only on the surrounding `if`/`return` lines. A wrapped expression with trailing operators and a member access between two of them is common code.<br><br>**Tests.** No test covers a run of two or more tokens between two moved line breaks. Every move test of rounds 2 and 3 uses single-token operands. | Decide the outcome per removed line break, with the single-token move first. A single-token move on either side makes it a move, as in round 2. Only a removed line break with no single-token move on either side, and a line break gained two or more tokens away, refuses the part. That still refuses `?.`, `!.`, and `!?.`, whose only gained line break lies two or three tokens away, and it still reads only the rewriter's result. The spec author states that precedence in *Joins inside a part*. The test implementer adds the binary member (`b.cs`) and the comma or the combinator member.<br><br>For the lead: on these members the head writes `main`'s layout of the part, not damaged code. |
| 9 | low | `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` `PlaceCommentLines`, `<param name="keepsColumn">` | FC-031 | – | PR-introduced | The doc says a line keeps its column "as a line that starts in a hole of an interpolated string other than a raw string does". After decision 32, a line in a hole of a non-raw string that stands in a raw string's hole does not keep its column, and `PlacePart` now passes `false` for it. The doc describes the classification from before the repair. Comment only; it cannot reach compiled behavior. | Reword it to "outside every raw string literal of the part", as the class summary now says. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Join, move, or refuse for a removed line break inside a part (`MarkJoinedGaps` with `GetDistanceToAddedLineBreak`) | From the removed gap outward on each side to the nearest gap of the same part that held or holds a line break, before and after one rewriter. Distance 1 means a move and distance ≥ 2 a refusal; either side's ≥ 2 wins | The rewriters' moves: `BinaryOperatorLineBreakRewriter`, the comma in `LineBreakListRewriter`, `TernaryLineBreakRewriter`, and pattern combinators (one token each), and `ChainLineBreakRewriter` (`.` one token; `?.`, `!.`, `!?.` two or three). These rewriters move several line breaks of one construct in a single pass | Differs: one pass moves the next line break across a multi-token operand, which the guard reads as a multi-token move of this one | finding #8 |
| Whether a later line in a hole keeps its column (`GetEnclosingInterpolatedString`) | Parents from the line's first token up to the part's span: the innermost raw interpolated string if any, otherwise the innermost interpolated string | `RawStringLineShifts`/`RawStringLineUtilities.MovesLine`: every line of a raw hole moves except nested non-raw literal text and comment interiors | Agree. The column-0 comment line, which `MovesLine` would move, is kept through `SetKeepingWhitespace` → `GetRawStringShift` = 0 (decision 33) | ok |
| Raw shift of a line that keeps its whitespace (`LayoutModel.GetRawStringShift`) | Lines in `_linesKeepingWhitespace`, set only by `KeptPartLayout` | `IndentationRewriter.Apply` → `RawStringLineShifts.MoveLines` → `GetColumnAfterRawStringShift`; `LayoutComputer` (lines 228, 458); `RecordRawStringLinesLeftOfTarget` skips lines with a layout | Agree. Every reader goes through `GetRawStringShift`, and whole-document formatting never fills the set | ok |
| A whitespace-only raw content line toward *cannot keep* (decision 30) | `GetColumnAfterRawStringShift(line, leading whitespace length) < RootLineStartColumn`; an empty line has length 0 and `MovesLine` false | FMT-PIPE-035 *A part that cannot keep its lines* as amended | Agree. The 11-space and 10-space tests pin both sides of the boundary | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Join, move, or refuse of a removed line break inside a part | `rg -n "MarkJoinedGaps\|GetDistanceToAddedLineBreak\|MarkFailed" src`: `KeptParts` decides; `KeptPartLayout` calls `MarkFailed` only for *cannot keep its lines* | One owner. Its precedence is wrong for #8 |
| Which interpolated string decides for a line in a part | `rg -n "GetEnclosingInterpolatedString\|IsRawString\(" src`: `KeptPartLayout` only; `RawStringLineShifts` keeps its own walk (`IsNestedInRawStringHole`, `MovesLine`) | Two walks that now classify the same: enclosing raw wins, and nested non-raw text and comments are excepted. The column-0 comment line is decided by `KeptPartLayout` and obeyed through `GetRawStringShift` |
| Column of a later line inside a part | `KeptPartLayout` decides; `LayoutModel.SetKeepingWhitespace`/`KeepsWhitespace`/`GetRawStringShift` store and obey; `IndentationRewriter.WriteLineStart` obeys | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5403 `…ConditionalAccessLinkMoves…`, `…NullForgivingLinkMoves…` | A two-token link move refuses the part; the next statement keeps its code; the fallback's blank line appears | The link collapses (round 2), or `return  r;` gets formatted | `VerifyCodeFixWithEndOfLine` (exact text, LF/CRLF, re-analysis) | Adequate for the members it names. The axis "token run between two moved line breaks" is untested (#8) |
| RH5403 `FixKeepsTheLineBreakBehindTheDotOfAChainLinkInAStatement` | A one-token `.` move is kept | Laid out as on `main` | same | adequate |
| RH5403 `FixKeepsAColumnZeroCommentLineInAHoleOfARawStringInAStatementThatMoves` | A column-0 comment in a raw hole keeps column 0, and the rest moves +4 | `// c` in column 4 (round 2) | `Verify` with `MarkupMode.None`, span, and fixed state, then `ApplyCodeFixAsync` exact text | adequate |
| RH5101 `FixMovesALineInAHoleOfAnInterpolatedStringNestedInARawStringArgumentWithTheRawString` | A non-raw hole line in a raw hole moves with the raw string | `y` stays in column 2 | same | Adequate. With the `LayoutModel` change, reverting `GetEnclosingInterpolatedString` fails it |
| RH5102 whitespace-only 11 / 10 spaces, empty line | Both sides of decision 30's boundary, and an empty line not counted | Off-by-one, or an empty line counted | `VerifyCodeFixWithEndOfLine` + `ExpandWhitespaceMarkers` | adequate |

## Visible output is decided
- The `?.`/`!.` tests and change-doc entry 15 are decided by decision 31 (refuse a rare class, laid out as on `main`) and decision 34. `!?.` follows them, and nothing pins it.
- The raw-string tests and entry 16 are decided by decisions 30, 32, and 33, which follow answer 1A and SHARED-FIX-007.
- The class handover 29 names (one rewriter joins a line break in a part and writes one two or more tokens away) is decided by decision 31 and is rare. Its members measured as on `main`:
  - `l⏎.Where(…).Select(…)⏎.FirstOrDefault()` (`/tmp/au32/join/a.cs`), which RH5112 reports;
  - `F(⏎1, 2,⏎3)` (`join/b.cs`), which RH5101 and RH5102 report.
  The array-initializer and leading-`?` members (`join/c.cs`, `d.cs`) do not trigger the refusal.
  No test pins this class; the `?.` tests reach the same branch. Not a finding.
- #8's members are not decided outputs: the change doc and FMT-PIPE-035 decide the opposite, the kept move.

## Failure classes dismissed
- **FC-004, FC-005, FC-019–FC-021:** the fallback runs the existing other-mode layout. Trivia in the gap is unchanged by the repair, and audit 26's evidence is byte-identical.
- **FC-006, FC-022:** a raw string's value is unchanged. Hole lines hold code, and nested verbatim text keeps its column (`MovesLine` is unchanged). A directive cannot stand in a hole (CS1003, 27).
- **FC-007, FC-009–FC-011:** every fixture converged in 1 iteration. The fallback loop in `FormatAroundPartsAsync` removes at least one part per rerun.
- **FC-008, FC-028, FC-041:** the repair does not touch them.
- **FC-012:** parts are still put back after each rewriter. `MarkFailed` only adds to a set.
- **FC-013, FC-014:** no new rule. Fallback outputs equal the formatter's.
- **FC-015:** see *Policy ownership*.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-023–FC-027, FC-029, FC-030, FC-036, FC-045:** no rename, identifier, type reading, or fix target is touched.
- **FC-031:** besides #9, the summaries of `KeepAfterLineBreakRewriter`, `MarkJoinedGaps`, `GetDistanceToAddedLineBreak`, the `KeptPartLayout` class, `GetEnclosingInterpolatedString`, `GetLineAnchor`, `GetRawStringShift`, and `SetKeepingWhitespace` describe the new code. No `TODO` and no tracker number.
- **FC-032:** every fixture ran on the head build.
- **FC-033–FC-035:** expected values come from 27 and the spec. My fixtures are new shapes. LF and CRLF ran.
- **FC-037:** no comment-only claim.
- **FC-038–FC-043:** no shape is declared.
- **FC-044:** the refusal reads the rewriter's result, not token kinds. #8 is a precedence error in that reading, not a model.
- **FC-046:** each removed gap scans only the no-break gaps up to the nearest break gap on each side, and each such run is crossed at most twice, so the scan is linear in the part's gaps.

## Architecture findings
- **A″ (#8, repeats #6 and #1).**
  - **The decision:** whether a line break the line-break phase removes inside a part is a join, a move, or a refusal.
  - **The components:** `KeptParts.MarkJoinedGaps` and the rewriters that move several line breaks of one construct in a single pass (`BinaryOperatorLineBreakRewriter`, `LineBreakListRewriter`, `TernaryLineBreakRewriter`, the pattern-combinator moves).
  - **The input:** `s.Length +⏎s.Length +⏎c` inside an RH5403 statement.
  - Unlike #6, the refusal now covers code people commonly write, so refusing the whole class is not available without asking (`sdd/policy.md`, *Code-fix coverage*, last bullet).

## Hints
_None._

## Follow-up candidates
_None._
