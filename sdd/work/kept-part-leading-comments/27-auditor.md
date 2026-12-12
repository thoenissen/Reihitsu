Role: auditor
Commit: ff22f36b135101840b0384a60fc353fdc9eefdf1
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

This is a repair-round delta audit against `c8c9d3ac482ad8ef60143ca2094a465f538aa3ba`, the previous audit, whose base was `dc12bb47`. It also covers the merge of `origin/main` (merge commit `f2741da`) and how this run's change interacts with what `main` brought in.

State checks:
- Head `ff22f36`, branch `claude/determined-planck-f2dywb`, clean tree.
- `origin/main` is `851157abd4efb6b8e61bf103c5501f864025b0b1`, which matches `git ls-remote origin refs/heads/main`, and it is merged (`git merge-base --is-ancestor`).
- `scripts/lane-check.sh behavior-change` confirmed the lane.

The diff matches handovers 10 through 26:
- Repair round 1: the `///` refusal by cause, now `SyntaxIndentationUtilities.LinesAboveStayWithPart` with `MarkersLineUp`. `KeptLinesAbove.SplitLines` now calls `SyntaxTriviaUtilities.EndsLine`. `KeptParts.ToValues` and `KeptParts.Matches` are range-aware. `IsDocumentationLine` moved to Core.
- Merge: RH3005 passes `keepsLinesAboveParts: true`. The RH5404 spec and test conflicts were resolved.
- Rows 20 to 22: the tab guard takes `(construct, getParts)` and asks the shared predicate. The RH3005 and RH5308 tests and the row-22 tests were added.

Scope did not grow beyond what rows 11 to 22 record.

Evidence:
- `scripts/apply-fix.sh RH5404` ran over 10 fixtures in `/tmp/aud27/fx` and `/tmp/aud27/fx2`, on the head and on a throwaway worktree of `851157a` (now removed), LF and CRLF.
- The fixtures cover enum members under `main`'s FMT-BREAK-065 split: a comment above a member, a multi-line `/* */` ending on the member's line, a comma on its own line in front of a member with a comment above it, and misaligned `///` markers above an enum member. They also cover class members.
- Every fixture was fixed in one iteration.
- The head differs from `main` only where change doc answer 1A decides: a comment above a member moves by the member's shift. The misaligned-marker cells are byte-identical to `main`.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | **Change.** The class is refused by its cause, not by its cells. A part keeps its lines above only where every two consecutive `///` marker lines have their markers as the first text on the line, in one column (`MarkersLineUp`). The check reads the markers from the text, so it does not depend on the documentation mode (FC-040).<br>**Tests.** Cells (a) to (d) are tested parsed and not parsed. So are the `/* a */ ///` members of row 16 and the end-of-block-comment member. Tests also cover the aligned side (all markers in one column, also column 0), two comments with a `//` line or a blank line between them, and a refused part next to a kept one. Expected values were measured on `main` (`11`, `13`).<br>**Why nothing escapes.** With the precondition holding, the rewriter's alignment of later markers under the first marker gives the same column as moving every line by the part's shift. The first line's land-left check therefore covers the whole comment. No member of the class's axes escapes the refusal: marker column, column 0, text in front of a marker, documentation mode, land left, tab. The tab member is withheld where the lines stay and offered where they are refused; both sides are tested (`24`). |
| 2 | closed | `SplitLines` uses Core `SyntaxTriviaUtilities.EndsLine`, and the private copy is gone. `Record` and `TryRestore` both go through `SplitLines`, so they split alike. |
| 3 | closed | `KeptParts.ToValues(list, start, end)` and `KeptParts.Matches(list, start, end, values)` are the one pair. `KeptLinesAbove` and the snapshot and put-back of `KeptParts` call them. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | low | `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs`, the inline comment above the registration condition (around line 342) | FC-031 | – | PR-introduced | Commit f419610 inserted "; the lines above the comparison are its own leading trivia and stay as written, so a tab there withholds nothing (RH3005-009)" in front of ", and so does a swapped comparison the formatter refuses (SHARED-FIX-010), and so does an operand that cannot keep its lines (RH3005-010)". The two "and so does" clauses now attach to "withholds nothing". So the comment says that a refused swapped comparison and an operand that cannot keep its lines withhold nothing, which is the opposite of the code below it (`FindUnsupportedSyntax(...) == null`, `TryMoveOperands`). The inserted line is also 138 characters, past the width of the rest of the block. Text-only: the change is a `//` comment inside a method and cannot reach compiled behavior, diagnostics, or rule metadata. | Move the RH3005-009 sentence to after the RH3005-010 clause, or make it a sentence of its own, so that "and so does" again follows "withholds the fix". Optionally note there that no line above an operand reaches the guard for RH3005: the right operand's lines are withheld by RH3005-006, and the left operand's are the comparison's own. Rewrap the block. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Whether the lines above a part stay with it (FMT-PIPE-037, SHARED-FIX-013) | `SyntaxIndentationUtilities.LinesAboveStayWithPart(partFirstToken, targetFirstToken, text)`: the part's first token is not the target's first token, `TryGetLinesAbove`, then `MarkersLineUp` over the part's first-token leading trivia | `KeptParts.Mark` (target: the formatted node) and `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (construct: the node the provider registers on) call the same predicate | Agree for every caller (rg: 14 providers, the same construct in both calls, or for RH5404 and RH5417 the member-separated copy of the same declaration, whose members' leading trivia the separation does not touch). RH3005 is the exception: the guard reads the original comparison and the formatter reads the swapped one. In both, the excluded part is the operand at the front, and the other operand's lines above are refused by RH3005-006, so the decisions coincide. Only RH3005 and RH5308 have a construct that starts with a part's first token; the other first tokens are `(`, `[`, `{`, a keyword, or a modifier | holds |
| `///` markers line up (FMT-PIPE-037, *A `///` comment whose markers do not line up*) | `MarkersLineUp`: the `///` markers in the token's leading trivia, from `SingleLineCommentTrivia` that is a documentation line (not parsed) and from `DocumentationCommentExteriorTrivia` inside `SingleLineDocumentationCommentTrivia` (parsed). For two markers on consecutive line numbers, both must be first text and the column must match. A tab counts as one character | The indentation rewriter's `AlignContinuationExteriorMarkers` aligns later markers under the first inside one parsed trivia. The parsed trivia covers exactly the consecutive `///` lines (a `////` line, a blank line, or another line ends it), and `IsDocumentationLine` excludes `////` as the lexer does | Agree. Where the precondition holds, the rewriter's alignment equals the per-line shift. A tab-induced mismatch of character offset and visual column cannot reach the layout: a tab in front of a kept moving line withholds the fix (tested), and refused lines are laid out by the phases | holds |
| Tab withholding for a line above (SHARED-FIX-013) | `HoldsTabInFrontOfMovingLineAbove`, now asked only where `LinesAboveStayWithPart` holds | `KeptPartLayout.PlaceCommentLines` for kept lines | Agree for kept lines. The land-left refusal (`KeptParts.FailedLinesAbove`) depends on the columns the phases write and is not in the predicate, so the guard still withholds a tab there (see *Hints*) | holds |
| `SplitLines` line ends | `SyntaxTriviaUtilities.EndsLine` (an EOL, or a directive, disabled text, or `///` ending in a line terminator); a line counts as blank only when its terminator is `EndOfLineTrivia` and nothing else is on it | the same helper in the blank-line and line-break phases | one owner | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which lines above a part stay with it | `SyntaxIndentationUtilities.LinesAboveStayWithPart` (Core). Consumers: `KeptParts.Mark` and `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`. `MarkersLineUp`, `GetMarkers`, and `GetExteriorMarkers` are private to it. `TryGetLinesAbove` is also read by `HoldsTabInFrontOfMovingLineAbove` for the span only | one owner. Row 21's architecture finding is resolved |
| Whether a line is a `///` documentation line | `DocumentationCommentUtilities.IsDocumentationLine` (Core). `DocumentationAnalysisUtilities.IsDocumentationLine` delegates to it for its six analyzer callers. `DocCommentElementNormalizer` reads `DocumentationExterior` for normalization, which is a rewrite, not this decision | one owner |
| Whether a trivia ends its line | `SyntaxTriviaUtilities.EndsLine`/`EndsWithLineBreak`, now also used by `KeptLinesAbove.SplitLines` | one owner (#2 closed) |
| Recording and comparing kept trivia | `KeptParts.ToValues`/`KeptParts.Matches` | one owner (#3 closed) |
| `keepsLinesAboveParts` per caller | `true` twice in 12 providers (RH3005 included since the merge), `false` twice in RH5303 and RH5304 | consistent, still stated twice per provider (*Hints*) |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5404 `FixLaysOut…` refusal tests (cells (a) to (d), the `/* a */` and end-of-block members, refused next to kept) | Exact output equal to `main`'s, in all four rows (LF/CRLF × parsed/not parsed); one application clears RH5404 | A later marker left in another column; a kept line in a refused part; different output per documentation mode | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | adequate. Both sides of the condition are present (FC-003), and both modes (FC-040) |
| `FixMovesEveryLineOfADocumentationCommentThatSpansLinesWithTheMember` and `FixKeepsADocumentationCommentThatSpansLinesInColumnZero…` (aligned side, now both modes) | Aligned lines move by the shift, or keep column 0 | Lines laid out by the phases, or misplaced | same | adequate. This closes the weakness noted for #1 |
| `FixMovesTwoDocumentationComments…WithACommentLineBetween…` and `…WithABlankLineBetween…` | `///` comments separated by another line are not compared | Refusal triggered across the separator | same | adequate |
| `FixRemovesTheWhitespaceBehindABlockComment…` | Trailing whitespace behind `/* c */` goes, inside `// d` it stays | Either kept or removed wrongly | `VerifyCodeFixWithEndOfLine` with whitespace markers | adequate |
| Row-22 tests `FixIsOfferedForATab…MarkersDoNotLineUp` (first and later line) and `NoFixIsOfferedForATab…MarkersLineUp` | The guard follows the predicate on both sides | Withheld on the refused side (fails on f419610); offered on the kept side | `VerifyCodeFixWithEndOfLineAndDocumentationMode`, `VerifyNoCodeFixIsOffered(source, mode)` | adequate |
| `RH3005UseReadableConditionsLinesAboveComparisonTests` (8 tests) and the 4 new RH5308 tests | The construct's first-token trivia is kept as written, and a tab there withholds nothing. Lines above the right operand are withheld (RH3005-006). Fix All converges in one iteration | Fix withheld (fails before f419610); a line changed | `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyNoCodeFixIsOffered` | adequate. Expected values pass on `851157a` (`21`) |

## Failure classes dismissed
- FC-001, FC-002: the repaired guard inspects the same span as the formatter's decision, through the same predicate. The qualifiers "consecutive", "first text", "same column", and "other than the target's first token" are explicit conditions.
- FC-005: the predicate reads only `///` markers. Directives and disabled text reach the guard and the layout unchanged from audit 1.
- FC-006, FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045: no token is built, renamed, or rewritten by the repair, and no literal or type is read.
- FC-007, FC-008: every fixture converged in one iteration. The Fix All tests for RH3005 and RH5308 cover multiple constructs in one application, and Fix All is unchanged.
- FC-009: every offered action still rewrites the construct.
- FC-010 to FC-012, FC-028: whole-document formatting is untouched, because the public overload passes `false`. The rerun loop is unchanged.
- FC-013, FC-014: no rule, column, or analyzer change.
- FC-016: every caller of the guard was enumerated (`21`, and rg here). RH3005 and RH5308 are the only constructs that start with a part's first token.
- FC-019 to FC-021: fixtures with `//`, multi-line `/* */` ending on the part's line, a comma on its own line, and enum members under FMT-BREAK-065 hold. Disabled text and directives are unchanged from audit 1.
- FC-030: the fix formats only the reported construct.
- FC-032, FC-035: the expected values of the refused cells and the RH3005/RH5308 tests were measured on `main` worktrees, not on patched copies (`11`, `13`, `21`, `24`). My fixtures ran on the built head and on `851157a`.
- FC-033, FC-034: tests run LF and CRLF, both documentation modes where `///` is involved, through the code-fix path.
- FC-037: no text-only claim is made. Finding #4 is a `//` comment inside a method body.
- FC-038 to FC-043: no shape is declared, and the precheck is not touched. Escalation 10 was ruled out in row 12, because the shape deletes nothing.
- FC-044: the refusal reads marker columns from the text and models no phase output. The land-left check stays the formatter's, read after the phases run.
- FC-046: `MarkersLineUp` and `GetExteriorMarkers` are linear in the leading trivia and are called once per part. The guard now calls `TryGetLinesAbove` twice per part, still linear. The RH5404 cost test is unchanged and passes (`14`, `23`).
- Matrix *Documentation-comment ownership*: `///` above a member, both modes, both sides of the condition. `/** */` is unchanged from audit 1.
- Matrix *Parents of the handled node*: enum members (merge) and class members probed. RH3005 comparisons in an `if` condition and as an argument, and RH5308 outermost and nested conditionals, are tested.
- Matrix *Tab width*: a tab in front of the first line and a later line of a `///` comment, on both sides of the condition, and a tab in front of the target's own trivia (RH3005, RH5308) are tested. A tab inside kept lines with aligned offsets withholds the fix, so the one-column count of `MarkersLineUp` cannot reach a layout.
- Matrices *removed token*, *tokens that touch*, *picking the last element*, *converted type*, *anchor token*, *ordering-fix directives*: no token is removed or built, no element is picked by position, no type is read, no analyzer column is computed, and nothing is reordered.
- Merge interaction:
  - `main`'s FMT-BREAK-065 enum split, comma collapse (FMT-BREAK-038), and `TokenGapNormalizer.StartLineOfToken` only insert a line break in front of a member that does not start its line, and such a member has no lines above.
  - `main`'s `BlankLineCodeFixUtilities` and moved-statement-column changes do not touch the parts flow.
  - `main`'s deletions in `SyntaxIndentationUtilities` are not called by this run's code.
  - RH3005 was the only new caller of the parts utilities; the RH3005/RH5308 regression was repaired in rows 20 and 21.

## Architecture findings
_None._ Row 21's finding (the rule which lines above a part stay with it stated in `KeptParts.Mark` and in the tab guard) is resolved: one predicate in Core, two consumers.

## Hints
- `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` still withholds the fix for a tab in front of a moving line above a part that the formatter later refuses as land-left (`KeptParts.FailedLinesAbove`).
  - SHARED-FIX-013 phrases its tab clause "where the lines above the parts stay with them", and row 22 read that clause as "offer elsewhere".
  - The spec does not require offering, so this is conservative over-withholding for a rare class (tab plus land-left), as audit 1 noted. It is not a defect.
  - Recording it in the RH5404 spec as a deliberate gap would make it read as a decision.
- Each provider still states `keepsLinesAboveParts` twice, once to `FormatAroundPartsAsync` and once to `HoldsTabInFrontOfALineOfAPart`. All 14 agree.
- `DocumentationAnalysisUtilities.IsDocumentationLine` is now a one-line forwarder kept for its six analyzer callers. This is harmless.

## Follow-up candidates
_None._
