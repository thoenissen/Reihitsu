Role: implementer
Commit: 159cbbc
Verdict: test disputed

28 of the 29 `SwitchSectionBlockBehindCommentTests` and the RH3202 test pass. One row, `Tabs around the comment`, is disputed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakBlockRewriter.cs` | `EnsureLabelsAndFirstStatementStartOnSeparateLines` places the opening brace of a section's block with `EnsureTokenStartsLine`, as it does any other first statement. It names the brace, not the statement's first token, so `[X] {` keeps its output | FMT-BREAK-103, FMT-BREAK-008 |
| same | `VisitBlock` leaves that brace to the section, and `VisitSwitchSection` no longer calls `NormalizeContainedBlock`: the block's visit already places the first content and the closing brace. Each of the two calls inserted the blank line above `/** a */ {`. | FMT-BREAK-103, FMT-BREAK-030 |

## Policy owners
`rg -n "EnsureTokenStartsLine|StartLineOfToken|HasLineBreakBetween" src/Reihitsu.Formatter`: where a line starts outside a comment's text is owned by `TokenGapNormalizer.StartLineOfToken`, through `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`; it is reused. No new helper or copy.

## Production diff size
`1 file changed, 24 insertions(+), 23 deletions(-)`; no new type.

## Deleted special cases
_N/A._

## Tests run
Debug, `scripts/test.sh`:
- formatter, before the change, `SwitchSectionBlockBehindCommentTests`: 13 failed, 16 passed, as handed over
- formatter, `Switch|BlockSt|ContainedBlock|Brace|LineBreaks|LineBreakPhase|Comment` (all new tests included): 1 failed (the disputed row), 10740 passed
- analyzer, `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests`: 158 passed
- architecture: 368 passed

`scripts/format.sh --force` against `main`, LF:
- 161 files (23 gaps between colon and block, 7 block bodies; 7 files are refused as unsupported): in the first run only the 7 files with the gap ` /* a⏎b */ ` differ, by the brace's line break. In a second run one file changes that `main` leaves unchanged, see *Disputed tests or scope*, 2.
- 76 files (19 constructs in front of a block, 4 block bodies): only `; {` around a switch differs, the same case.

## Disputed tests or scope

1. **Test row `SBC.BraceStartsTheLineBelowTheCommentsOfTheLabelsLine`, `Tabs around the comment`.** For `case 1:<tab>/* a⏎b */<tab>{` it expects one space between the colon and the comment. The formatter writes four, and the specs ask for four:
   - FMT-TAB-001: a tab in the code's whitespace becomes four spaces.
   - FMT-SPACE-001: a gap with a line break is left unchanged, "including the whitespace between a token and a comment that ends the line". The line break in front of the brace makes this such a gap.
   - Existing output agrees: `case 1:<tab>/* a⏎b */<tab>A();` and `case 1:<tab>/* a */ {` also keep four spaces.
   - The brace itself is where the row expects it. The row's expected gap should be `"    /* a\n                b */"`.
2. **A side effect outside FMT-BREAK-103, for the lead to decide.** A block behind an empty statement on its line, when the block holds a switch whose section has a block:
   - Input: `; {⏎switch (y)⏎{⏎case 1:⏎{⏎A();⏎}⏎break;⏎}⏎}`. `main` keeps `; {`; now the `{` starts its own line.
   - `main` already moves the `{` of `; { A(); }` and of `; { if (x == 1) { A(); } }`, the latter only in the second run. It kept the switch case only because `NormalizeContainedBlock` rebuilt the section on every visit, which cut the outer block off from the `;`.
   - When the content of the block changes in the first run, the `{` now moves in the second run, so that input is no longer stable after one run. `main` has the same instability with an `if` in place of the switch.
   - Specs: FMT-BREAK-002 asks for the brace on its own line; FMT-BREAK-006 leaves a statement next to an empty statement as written. The two disagree here.
   - No code is damaged; no corpus hit in `src/` (`thoenissen/Scruffy` not searched). Restoring `main`'s output would mean rebuilding the section on purpose; I did not add that.

## Architecture findings
**The opening brace of a block is placed by two owners, and one of them works only when nothing inside the block changed.** `LineBreakBlockRewriter.VisitBlock` places the brace from the token in front of the block, which it cannot reach once a descendant was rebuilt; `LineBreakContainedBlockRewriter`, `NormalizeBodyBraces`, and others place it again from the owner. A block without such an owner, behind `;`, therefore depends on its content: `; { A(); }` moves in the first run, `; { if (x == 1) { A(); } }` in the second. For a section's block this change leaves one owner. For the other blocks the structure is unchanged; item 2 above is where this change exposes it.

## Follow-up candidates
- **Cause of the blank line above `/** a */ {` behind an `if`, `while`, or `switch` header** (the candidate in `05-test-implementer.md`): `TokenLocator.TryGetPreviousToken` returns the last token inside the `/** */` comment as the previous token, so `TokenGapNormalizer.PlaceTokenOnOwnLine` does not see the line break in front of the comment and inserts another. No code is damaged, no corpus hit named. Not fixed here, because the helper serves every brace and the fix changes their output.
- **`; { if (x == 1) { A(); } }` needs two runs on `main`** (architecture finding above). No code is damaged, no corpus hit in `src/`: `register`.
