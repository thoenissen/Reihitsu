Role: implementer
Commit: (this commit; see `git log -1`)
Verdict: test disputed

I worked from `00-lead.md`, `03-skeptic.md`, `04-spec-author.md` and its amendment, `05-test-implementer.md`, `05b-test-implementer.md`, the change doc `sdd/changes/2026-12/moved-strings-and-comments.md`, and the spec diff against `origin/main`. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore.

Baseline at c74b479, `--filter "FullyQualifiedName~RH7004|FullyQualifiedName~RH3004"`: 526 cases, 158 failed. That matches `05-test-implementer.md`.

Every handed-over test passes now. Five pre-existing RH3004 cases fail, and I dispute them below. They assert what the amended spec no longer says. I changed no test.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/RawStringLiteralUtilities.cs` | Takes over `IsMultiLineRawStringLiteral`, `StartsInsideNestedText`, and `IsNonRawStringText` from the formatter's `RawStringLineUtilities`, unchanged. The fixes and the formatter now share one predicate for "a line starts inside non-raw string text or a delimited comment" (decision 6, FC-015). | SHARED-FIX-007, FMT-PIPE-035 |
| `src/Reihitsu.Formatter/.../RawStringLineUtilities.cs` | Keeps only `MovesLine`, which calls the Core predicate. | FMT-PIPE-035 (unchanged behavior) |
| `src/Reihitsu.Formatter/.../KeptPartLayout.cs`, `RawStringLineShifts.cs`, `CommentIndentationContributor.cs`; `src/Reihitsu.Analyzer.CodeFixes/.../RH5202...CodeFixProvider.cs` | Call sites renamed to `RawStringLiteralUtilities.*`. | — |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | New public `MovesWithWrappedCode`, the per-line classification for wrapped code. A line inside non-raw string text or a comment keeps its column. A line inside a raw literal (holes at any depth included) follows the line of the innermost literal's opening quotes, which is classified recursively. A line in a hole or at the closing quote of a non-raw interpolated string, outside every raw literal, keeps its column. Every other line follows the old moved-code rule. Disabled text gives `null`. | SHARED-FIX-007, RH7004-008, RH3004-006 |
| (same file) | New public `TryShiftWrappedLines` and `HoldsTabInFrontOfWrappedMovingLine`. They are opt-in variants for RH7004 and RH3004 only. The existing `TryShiftMovedLines` and `HoldsTabInFrontOfMovingLine` delegate to the same private loop with the old classification, so the ordering fixes and SHARED-FIX-013 keep their output (decision 6). In the wrapped mode, a whitespace-only raw content line moves and loses at most its own whitespace on a left shift. A whitespace-only line in a raw literal's hole is written empty. | SHARED-FIX-007, RH7004-007, RH3004-006 |
| (same file) | `KeepsItsColumn` and `StartsInsideContent` look trivia up through `SyntaxTriviaUtilities.FindTrivia`. The behavior is the same. | FC-046 |
| `src/Reihitsu.Core/SyntaxTriviaUtilities.cs` | New public `FindTrivia(root, position)`. It finds the trivia through `FindToken`. Roslyn's `SyntaxNode.FindTrivia` scans every child of each node on its path, which made the per-line classification quadratic in the number of statements of a block. A probe showed 1.4 ms vs 56 ms for 150 vs 1200 groups, and the cost tests failed at a ratio of 22–35 against a bound of 20. | FC-046 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004...CodeFixProvider.cs` | Uses the wrapped shift and the wrapped tab check. Summary updated. | RH7004-007, RH7004-008 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004...CodeFixProvider.cs` | Block body: uses the wrapped shift, the wrapped tab check, and `MovesWithWrappedCode` for the leftmost-line columns and for the measured line of a block without statements. `WithholdsFixForLines` now withholds only in three cases: a carrier with a `#` line (both paths); on the block-body path, a carrier overlapping the parameter list; and a first statement whose line (not the brace line) does not move, i.e. one behind a spanning comment's `*/`. Summaries updated. | RH3004-006, RH3004-007, RH3004-008 |
| `src/Reihitsu.Core/SyntaxNodeUtilities.cs` | Summary of `GetStringsAndCommentsSpanningLines` no longer names RH7004-007 as a withholding consumer (FC-031). | — |

## Policy owners
- `rg -n "StartsInsideNestedText|IsNonRawStringText|IsMultiLineRawStringLiteral" src --glob '*.cs'`: the one definition is now in `Reihitsu.Core/RawStringLiteralUtilities.cs`. Consumers are `RawStringLineUtilities.MovesLine`, `RawStringLineShifts`, `KeptPartLayout`, `CommentIndentationContributor`, the RH5202 fix, and `SyntaxIndentationUtilities.MovesWithWrappedCode`.
- `rg -n "TryShiftMovedLines|TryShiftWrappedLines|HoldsTabInFrontOf(Wrapped)?MovingLine|KeepsItsColumn\b|MovesWithWrappedCode" src --glob '*.cs'`:
  - Old mode: `OrderingMoveSafety` and `ConstructPartsCodeFixUtilities`.
  - Wrapped mode: RH7004 and RH3004 only.
  - `KeepsItsColumn`: also `KeptPartLayout`, unchanged.
- `rg -n "GetStringsAndCommentsSpanningLines" src --glob '*.cs'`: the old shift mode, RH3004 (`#` line and parameter list), and RH7501.
- `KeptPartLayout.GetEnclosingInterpolatedString` and `IsRawString` still decide "raw wins over a non-raw hole" for the formatter. `MovesWithWrappedCode` walks the same ancestors for the fixes. These are two statements of one sub-rule, kept because `KeptPartLayout` works on tokens of a part inside the layout model, not on lines. See *Disputed tests or scope*, item 5.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (after this commit): 11 files changed, 426 insertions(+), 180 deletions(-). No new type. New public members:
- `SyntaxIndentationUtilities.MovesWithWrappedCode`
- `SyntaxIndentationUtilities.TryShiftWrappedLines`
- `SyntaxIndentationUtilities.HoldsTabInFrontOfWrappedMovingLine`
- `RawStringLiteralUtilities.IsMultiLineRawStringLiteral` (moved from the formatter)
- `RawStringLiteralUtilities.StartsInsideNestedText` (moved from the formatter)
- `SyntaxTriviaUtilities.FindTrivia`

## Deleted special cases
_N/A._ No shape is declared unsupported (batch 2, 2B and 3B).

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH7004|FullyQualifiedName~RH3004|FullyQualifiedName~RH5102|FullyQualifiedName~RH710"` → `Failed: 5, Passed: 1675, Total: 1680`. The five failures are the disputed tests below. The RH5102 guard (05b) and the RH710x ordering must-stay tests pass.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~CodeFixCostTests"`, three times → `Passed: 4` each run.
- `scripts/test.sh --configuration Debug --project analyzer` → `Failed: 5, Passed: 15026, Total: 15031`. The same five.
- `--project formatter` → `Passed: 9152`. `--project core` → `Passed: 1006`. `--project cli` → `Passed: 482, Skipped: 1`. `--project architecture` → `Passed: 282`.
- `scripts/build.sh --configuration Debug`: one new warning, RH2009, cognitive complexity 22 of `SyntaxIndentationUtilities.TryAppendShiftedLine`. It is left to the cleaner.

## Disputed tests or scope
1. **Disputed test:** `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests.FixWithheldForAStringWhoseLineHoldsHashBehindOtherText` and its `…WithCarriageReturnLineFeed` twin.
   - What the test asserts: no fix for a block body holding `Console.WriteLine(` / `@"a` / `b #c");`.
   - What the spec says: RH3004-008, *Line start*: "a line holding `#` behind other text, such as `b #c`, is not" a `#` line, and "on the block-body path, a carrier without a `#` line withholds the fix only where the second condition names it" (parameter list, first statement behind `*/`). Neither condition holds here, so the fix is offered.
   - Why they disagree: the test is pre-existing and was not flipped in 05.
   - Output now (`scripts/apply-fix.sh RH3004`, LF and CRLF: `fixed`): the block moves +11, and `b #c");` keeps column 0.
2. **Disputed test:** `FixWithheldForADelimitedCommentThatSpansLinesWithCarriageReturnLineFeed`.
   - What the test asserts: no fix for `Console.WriteLine(1);` followed by `/* first` / `second */`.
   - What the spec says: RH3004-008, *Place*: only a comment behind whose `*/` the first statement starts counts. This comment follows the first statement.
   - Why they disagree: 05 flipped its LF twin (`FixMovesTheFirstLineOfADelimitedCommentThatSpansLinesAndKeepsItsLaterLineInItsColumn`) but not this one.
   - Output now: `fixed`, with the later comment line kept in its column.
3. **Disputed test (wrong helper):** `SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix` (LF, CRLF).
   - The source marks two RH3004 diagnostics but calls `VerifyCodeFixWithEndOfLine`.
   - Its `Verify` part passes. Its final `Assert.AreEqual(fixed, ApplyCodeFixAsync(plain))` applies one fix only, so the second delegate is still unfixed in the compared text.
   - `VerifyEachCodeFixWithEndOfLine` is the helper for several marked diagnostics. The expected text itself agrees with what the fix produces.
4. **Spec gap, a visible output in question (RH3004 block body):** a raw string literal opened by a first statement on the opening brace's line.
   - Input (fixture `/tmp/impl/a/t.cs`):
     ```csharp
     Func<string> f = delegate () { var t = """
                                        a
                                        """;
     return t;
     };
     ```
     The raw lines are at column 43 and `return t;` is at column 4.
   - What RH3004-006 does: the first line moves by its own shift (−10), and the later lines move by the shift that puts their leftmost line in the statement column (+25). The raw lines count as moving lines, so they go to column 68 while their opening quotes go to column 37. The value is kept, but the literal is no longer aligned, and RH5202 would report it.
   - Why this is in question: SHARED-FIX-007 says the raw lines MUST move exactly as the opening line (−10), but RH3004-006's leftmost-line paragraph moves them with the other later lines. The two requirements disagree here.
   - Making them follow the first line needs a second shift in `TryShiftWrappedLines`, or a split call in RH3004. It also needs a decision for the case where that shift would cross column 0.
   - No handed-over test covers the shape, and I did not build either option. It is rare. Options for the lead: withhold the block-body fix when a raw literal opened on the brace line spans later lines; or move those lines by the first line's shift and exclude them from the leftmost line. Either way, the spec author states it.
5. **Scope (escalation 9 check, decision 6):**
   - Sharing the classification, the move of the formatter's predicates into Core, is net about 0 lines, and no new type was added.
   - The production diff still grows by about 246 net lines, about half of it XML documentation. The causes:
     - the opt-in wrapped variants and the per-line classifier;
     - splitting the shift loop into a per-line writer;
     - the token-based trivia lookup the cost tests needed.
   - New public members on shared helpers with other consumers: see *Production diff size*.
   - `KeepsItsColumn`, `StartsInsideContent`, and `StartsInsideNestedText` now use `SyntaxTriviaUtilities.FindTrivia`. Their behavior is the same, and the formatter, core, and cli suites are green. These helpers are also used by the formatter and the SHARED-FIX-013 and ordering fixes, so this widens the change's reach in performance only.
   - The "raw wins over a non-raw hole" sub-rule is walked both in `KeptPartLayout` (token-based, inside the layout model) and in `MovesWithWrappedCode` (line-based). Merging them would restructure the formatter phase, so I left both.

## Architecture findings
_None._ The duplicated "innermost raw literal decides" walk (scope item 5) has caused no defect: both agree on every case the tests reach.

## Follow-up candidates
- `SyntaxNode.FindTrivia` is still called per line elsewhere: `RawStringLineShifts` line 522, `ContinuationLineContributor`, `UsingDirectiveOrderingUtilities`, `SyntaxTriviaUtilities.IsInsideCommentOrDisabledText`, and `RH5104`. Each is quadratic in the number of children of the node around the line, as measured above. They could switch to `SyntaxTriviaUtilities.FindTrivia`.
