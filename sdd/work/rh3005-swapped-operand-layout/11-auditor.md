Role: auditor
Commit: 6468f71897557f5c8ae57f35675e90691fc58c9c
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from thoenissen/Reihitsu#2253, `00-lead.md`, handovers 01 to 10, `sdd/specs/analyzer/RH3005.md`, FMT-PIPE-017, FMT-PIPE-035, SHARED-FIX-007/010/011/013, and the diff.

## Scope

- Head `6468f71` (checked out, clean tree). Base `origin/main` = `dc12bb47fd8f7da771dcc70b43f6e20be6e02db9`, as in the prompt. It is an ancestor of the head, so it is merged.
- Full audit (first audit of the run).
- The diff matches the handovers. Production: the RH3005 code fix, plus a doc comment in `SyntaxIndentationUtilities.TryShiftWrappedLines`. Spec: RH3005-009 and RH3005-010, and the ledger. Tests: two new test classes. The rest is `sdd/work/`.
- `scripts/lane-check.sh bug-fix`: `confirmed`.
- Fixtures are under `/tmp/aud3005/` (`a`, `b`, `d`, `e`, `fmt`). Every fixture compiles (`scripts/compile-fixture.sh`). The results below come from `scripts/apply-fix.sh RH3005`, and they are identical under LF and CRLF.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3005UseReadableConditionsCodeFixProvider.TryMoveOperands` / `TryMoveOperand` (the RH3005-010 guard and the left operand's column); RH3005-010 text | FC-001, FC-002, FC-044, FC-015 | – | new mechanism | The guard is meant to keep RH3005 out of the other mode of FMT-PIPE-035 (*A part that cannot keep its lines*), as RH3005-010's *Why* and decisions 10 and 11 assume. It misses two cases:<br>• lines that hang from a token a join moves (FMT-PIPE-035 says "by the shift **or by the previous bullet**"), because it measures every later line by the first-token shift;<br>• the left operand's first-token column, which it computes from the right operand's text *before* the formatter's joins.<br>So the left operand still reaches the other mode behind a kept right operand, and lands where FMT-PIPE-035 (*Where a part starts*) does not put it. This is decision 9's class (a), still reachable.<br>**g1** (`/tmp/aud3005/e`): `var b = (Max⏎         + Two) < Get(x,⏎          _a⏎                                        );`. The fix writes `var b = Get(x,⏎        _a) > (Max⏎                           + Two);`. `Max` stands in column 15, but `+ Two` stands in column 27, which is 12 columns right of the operand it continues. Column 27 is where `Max` would stand if the right operand were formatted.<br>**f4** (`/tmp/aud3005/b`), a cast join in the left operand: `(long)⏎(Max⏎  + Two) < Get( x,⏎_a )`. The fix writes `_a ) > (long)(Max` with `+ Two` in column 34, while `Max` is in 35.<br>**f6** (`/tmp/aud3005/d`), a prefix-operator join (`-⏎(Max…`): `+ Two` lands in column 29, while `Max` is in 30.<br>Formatting the f4 result puts `+ Two` back under `Max`.<br>Members that hold:<br>• a left operand in the other mode behind a canonical multi-line right operand (f7);<br>• a left operand in the other mode behind a one-line right operand with non-canonical spacing (f8);<br>• a right operand in the other mode through a hanging line (f1) or a case-3 line break `?.⏎ToString()` (f3), each with a kept left operand behind it in f3. Both give the formatter's own layout. SHARED-FIX-007 holds there, but RH3005-009's "keeps its offset to that token" clause is not what is written, and RH3005-010 does not withhold.<br>The class is rare: every failing member needs a right operand that spans lines and is not in the formatter's layout (RH5203 reports g1's input), plus a later line of the left operand that ends up left of the statement. | Refuse this class: withhold the fix for it with a cheap check on its cause, not on these cells. The cause is a left operand that the formatter lays out in its other mode behind a kept right operand, because a join moves a token that the guard's measure depends on. The fix cannot read that from the formatter's result (`FormattingResult` does not expose it). Per `findings.md` (FC-044), refuse the class, and do not model the joins. Align RH3005-010's text with the refusal. |
| 2 | low | `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, summary of `MovesWithWrappedCode` | FC-031 | – | PR-introduced | RH3005 now calls `MovesWithWrappedCode` directly, both in the RH3005-010 check and through `TryShiftWrappedLines`. Its summary still scopes it to "the statements the RH7004 fix wraps … or the block the RH3004 fix keeps". The diff updated the summary of `TryShiftWrappedLines` for the same reason, but not this one. This is a comment only and reaches no compiled behavior. | Name the RH3005 operand in the summary, as the diff did for `TryShiftWrappedLines`. |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3005-010: an operand cannot keep its lines | The later lines of each operand, measured on the document **before** formatting. Each line that `MovesWithWrappedCode == true` marks is moved by the first-token shift. The left operand's first-token column comes from the right operand's pre-format last line. | `KeptParts` / `KeptPartLayout` (FMT-PIPE-035, *A part that cannot keep its lines*), measured **after** the line-break phase's joins. A hanging line moves by its joined anchor. The left part's shift is measured from where the right part ends after its joins. Case-3 line breaks also count. | They disagree whenever a join moves a token the measure depends on. | Finding #1 |
| RH3005-010: boundary (column of the comparison line's indentation) | `whitespaceLength + shift < indentation`. The indentation is the leading whitespace of the comparison's line, a tab counting as one column. | FMT-PIPE-035: "starts in exactly that column keeps its code". FMT-PIPE-017/018: whitespace in front of the target, a tab counting as one column. | Agree. Both sides are tested: columns 7 and 8, columns -1 and 0, and the `&&` continuation line at 11 and 12. | Holds |
| RH3005-010: which lines count | `MovesWithWrappedCode == true`. A line that is empty, or whitespace-only and starting in trivia, is skipped. A whitespace-only raw content line, which starts inside a token, counts. | Core `TryAppendShiftedLine` (same blank-line expression) and FMT-PIPE-035 (*The later lines of a part*) | They agree on the cells tested in 05 and 07, including the nested non-raw hole (05). | Holds (the expression is duplicated; see *Policy ownership*) |
| SHARED-FIX-013 tab withholding | `HoldsTabInFrontOfALineOfAPart` over both operands: `KeepsItsColumn`-based moving lines. | The pre-shift classifies lines with `MovesWithWrappedCode`. | The tab guard withholds a superset: a tab in front of a verbatim text line also withholds the fix. That is the safe side, and it is the shared helper's policy. | Holds |
| SHARED-FIX-010 | `FindUnsupportedSyntax` on the swap built **without** the moved later lines, with the comparison's trivia. | The formatter receives the swap **with** moved lines. | They differ only in the whitespace on later lines. Every declared shape is a comment, directive, or disabled text, and RH3005-006 already withholds those inside the comparison. | Holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether a part can keep its lines (FMT-PIPE-035) | `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` and `Pipeline/Indentation/Utilities/KeptPartLayout.cs` (the formatter), and `RH3005UseReadableConditionsCodeFixProvider.TryMoveOperand` / `TryMoveOperands` (the RH3005-010 restatement) | Two owners, and parity is not proven. They diverge (finding #1, *Architecture findings*). |
| Which later lines of moved code move | `SyntaxIndentationUtilities.MovesWithWrappedCode` / `TryShiftWrappedLines` (Core) and `KeptPartLayout` (formatter) | Already recorded as decision 7. Its candidate cell holds (05). Nothing new here. |
| A blank line of code is written empty | Core `TryAppendShiftedLine` (`root.FindToken(line.Start).Span.Contains(line.Start) == false`) and the same expression in `TryMoveOperand` | One expression, copied. The implementer named it (08). Both copies state the same condition today, so this is no separate finding. The decision on #1 may remove the copy. |
| Construct/parts layout and tab withholding | `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` / `HoldsTabInFrontOfALineOfAPart` | Reused, with one owner. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| Layout class, "fmt" tests (A01 and A03 to J01, B01, B02, C01, C02, C04, D01, E01, G01, F03, the nested-hole cell) | The fix's output equals the formatter's own layout, in one application, under LF and CRLF | Any column or byte of the fix result differs, or whole-document formatting changes the expected text | `VerifyCodeFixLaysOutAsFormatter`: `AssertFormattingChangesNothing` on the expected value, then an exact byte comparison and re-analysis | Adequate. The expected values are checked against the formatter independently of the fix (FC-035). |
| F01, F02, B03, `var  b7`, H01, the tab-between-tokens test | An operand keeps its code, and the code outside the comparison is kept | Any byte differs | `VerifyCodeFixWithEndOfLine` (exact, LF and CRLF) | Adequate |
| I01, D02, the spec examples (Fix All) | Fix All equals the single fixes applied in order, in one iteration | A different result or more iterations | `VerifyFixAllInOneIterationWithEndOfLine` | Adequate |
| The RH3005-010 withheld tests (11 tests) | The diagnostic is reported and no action is registered | Any action is registered for any diagnostic | `VerifyNoCodeFixIsOffered` (every fixable diagnostic) | Adequate |
| The RH3005-010 kept-side boundary tests (plain) | A later line that lands exactly on the indentation is kept and moved by the shift | Any byte differs | `VerifyCodeFixWithEndOfLine` | Adequate. I checked the left-operand boundary test's expected columns by hand: `Max` at 14, `+ Two` at 8. |
| Syntax-error tests (SHARED-FIX-011) | No fix is offered in a document with a syntax error | An action is registered | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | Adequate |
| Missing | A left operand laid out in the other mode behind a kept right operand, through a join (finding #1) | — | — | Not covered. It is part of finding #1. |

## Failure classes dismissed

- FC-003: the RH3005-010 boundary is tested on both sides, at the indentation column and at column 0. G01 covers a shift to the right.
- FC-004, FC-005, FC-019, FC-020, FC-021: RH3005-006 withholds the fix for every comment and directive inside the comparison (`InteriorContainsCommentOrDirective`, unchanged). The pre-shift changes only the whitespace in front of later lines. The comparison's outer trivia is kept by `WithTriviaFrom` and FMT-PIPE-017. New tests cover a comment and a directive inside a multi-line operand.
- FC-006: the fix builds the same tokens. The operator gap is one space, so `> -(Max` and `> (long)` keep their separator. `SyntaxFactory.ParseExpression` re-parses the operand outside its context. The only context-dependent parse I could find is a C# 14 `field` keyword in an accessor, which becomes an identifier. That changes the node kind only, not the text, and the formatter writes the same text.
- FC-007, FC-009: the constant moves to the right, so the result is not reported again. Every offered action swaps the operands.
- FC-008: Fix All goes through `DocumentOrderFixAllProvider`, and I01 and D02 cover it.
- FC-013, FC-014: the analyzer is unchanged. Operand order is no formatter decision.
- FC-016: the other operand is covered (B01, D01). The same SHARED-FIX-007 class in other fixes is already a follow-up candidate in `00-lead.md`.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. A01 is the reported shape.
- FC-018, FC-036: no rename.
- FC-022: raw, verbatim, and interpolated strings are covered (A09 to A11, J01, B02, B03, the nested hole, whitespace-only raw lines).
- FC-023 to FC-025, FC-045: no declaration or type reading changed.
- FC-026: the swapped node is found again by annotation, not by position. D02 covers nesting.
- FC-027: the comparison's first token keeps its column (FMT-PIPE-017), so the parent is no axis. The covered parents are an equals-value clause, a `return`, an `&&` continuation, and an argument.
- FC-028: the fix uses only `FormatNodeInDocumentAsync`.
- FC-030: the target is the comparison only, covered by the `var  b7` test.
- FC-010, FC-011, FC-012: the formatter is unchanged.
- FC-038 to FC-043: no shape is declared. FC-043 is under *Guard scope* (SHARED-FIX-010).
- FC-046: registration does one line walk over each operand (`MovesWithWrappedCode` walks the ancestors per line, and recurses only per raw string that holds the line), one re-parse of each operand, and one shift. The existing `ParsesAsWritten` already replaces a node and re-parses the whole root for each diagnostic, so the new cost per diagnostic is at most linear in the document and grows no faster than the existing check.
- FC-031, FC-032, FC-037: FC-031 is finding #2. No stale project results are used. No text-only claim is made.
- Matrices:
  - *Both sides of a removed token* and *Trivia in a gap* (operator gap): withheld by RH3005-006, as above.
  - *Parents of the handled node*: as FC-027.
  - *Tokens that touch*: as FC-006.
  - *Tab width*: H01 counts the tab in front of the target as one column, consistently with FMT-PIPE-017. Moving lines with a tab are withheld (H02).
  - The documentation-comment, last-element, converted-type, anchor-token, and ordering matrices do not apply.

## Architecture findings

**Components:**
- RH3005's `TryMoveOperand` / `TryMoveOperands`, which implement RH3005-010;
- the formatter's layout-only mode, `KeptParts` / `KeptPartLayout` (FMT-PIPE-035, *A part that cannot keep its lines* and *Where a part starts*).

**Shared decision:** whether an operand can keep its lines, and so whether the formatter lays it out in its other mode, and where the left operand starts.

**How they decide it:**
- RH3005 restates the decision on the document before formatting. It shifts every later line by the first-token shift, and it predicts the left operand's column from the right operand's text before any join.
- The formatter decides it after the line-break phase's joins.

**Inputs that show them disagreeing:** g1, f4, and f6 (finding #1), where the left operand lands in a column FMT-PIPE-035 (*Where a part starts*) does not give it. The formatter's misplacement of a non-part behind a kept part is the one test implementer 05 observed. Decision 10 dropped it as unreachable once RH3005-010 was in place, but g1, f4, and f6 still reach it through RH3005.

This is the structure decision 7 recorded, carried one step further: the fix both pre-shifts the lines and pre-decides the fallback, which in both cases is the formatter's decision. `findings.md` says to refuse a rare class first. Whether to change the structure (the formatter's misplacement; the layout-only mode taking a part's written first-token column, decision 7's follow-up) is the lead's decision.

## Hints

- RH3005-010's *Why* says the fix never lays an operand out "in another way". f1 and f3 show that it still does for a right operand: through a hanging line, or a case-3 line break. The output there is the formatter's own layout, so SHARED-FIX-007 holds. Whatever refusal #1 chooses decides whether these stay offered, and the spec text should match that choice.
- `ApplyCodeFixAsync` keeps two `false` paths that cannot be reached, as 08 states (`TryMoveOperands == false`, and the annotation lookup). They are harmless, and they are not reported.

## Follow-up candidates

- The formatter's layout-only mode lays out the target tokens of a part in the other mode, standing behind a kept part on that part's last line, in the column that whole-document formatting would give them. FMT-PIPE-035 (*Where a part starts*) requires that they follow the kept part instead (g1: `+ Two` in column 27 instead of 15). The structural cause: the other mode measures from the layout the formatted part would have, not from the part as kept. This is a candidate only if the lead does not take it into the run under finding #1. Test implementer 05 proposed a formatter-level test through `FormatNodeInDocumentAsync` in layout-only mode.
