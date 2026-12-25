Role: implementer
Commit: 0661eab2b5fcbb7a44bebb9e8ebd186e42382b97
Verdict: test disputed

All 55 handed-over failing test cases pass, and so does every other test I ran except two `DataRow`s of one existing test that pin the output of `main` (*Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | `FindCodeStartLineIndex` (the directive run), `StartsWhatStandsBelow`, and `FindSeparationPoints` are replaced by `IsRestoringDirective`, `IsCommentOrIf`, and `FindLinesMissingBlankLine`, which reads the gap once and carries along whether a comment stands above; `EndsWhatStandsAbove` follows the new definition | FMT-BLANK-026 |
| same | `EnsureBlankLineAtLastSeparationPoint` is now `EnsureBlankLinesBehindUsingBlock` (every point behind the last active `#endif`), `EnsureBlankLineAtFirstSeparationPoint` is now `EnsureBlankLinesBehindNamespaceHead` (every point down to the `#if` of the first whole group); `EnsureBlankLinesAtSeparationPoints` keeps its name | FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-026 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineMemberSpacingRewriter.cs` | the two renamed calls, and the summaries and comment that spoke of a single blank line | FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024 |

## Policy owners
- Where the blank line goes in such a gap: `rg -n "separation point|directive run|FMT-BLANK-026" src` — `BlankLineEditor` only; `BlankLineMemberSpacingRewriter` and `BlankLineBreakSpacingRewriter` call it.
- Which directive restores: `rg -n "RestoreKeyword|IsRestor|DisableOrRestore" src -g '*.cs'` — `BlankLineEditor.IsRestoringDirective`, and `src/Reihitsu.Core/OrderingMoveSafety.cs`, which decides something else: whether two given directives form a `disable`/`restore` pair around a moved member.
- Active, conditional, region directive, and comment: the existing `SyntaxTriviaUtilities` predicates, reused.

## Production diff size
` 2 files changed, 164 insertions(+), 102 deletions(-)`; no new type, no new public member.

## Deleted special cases
_N/A._ No shape is declared unsupported.

## Tests run
All in Debug.

- Before the change, the handed-over classes: formatter 51 failed, 160 passed (without the cost test); analyzer 4 failed, 97 passed. As `05-test-implementer.md` says.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine|FullyQualifiedName~HeaderElementLineStartTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~SpecExample"`: 1850 passed, 2 failed (below).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine"`: 497 passed.
- `BlankLinePhaseDirectiveGapCostTests`, alone: 1 passed.
- `scripts/test.sh --project architecture`: 368 passed.
- The analyzer, cost, and architecture runs precede a rewording of one XML summary in `BlankLineEditor.cs`; the formatter run follows it.

## Disputed tests or scope
`DeclarationClosingBraceSemicolonRemovalTests.LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` (`tests/Reihitsu.Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.cs`, lines 1280 to 1285), the rows *class behind a warning directive* and *class behind a pragma directive*:

- Input: `class C { int _x; }` over several lines, then `#warning w` or `#pragma warning disable CS0169`, then `; class D` with its body.
- The rows assert that the directive stands directly below the `}` of `C`, with no blank line. That is the output of `main`.
- FMT-BLANK-026 asks for a blank line there: both are switching directives directly above the second of two members. The change doc shows the same gap (*Behind a semicolon the formatter removes*), and the test implementer changed its sibling `PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` for this reason, but not these rows.
- The formatter now writes `}`, a blank line, the directive, `class D`. The expected strings differ from that in this one blank line only.

No output question: answers 1B and 3A decide it. A search of the escaped strings in `tests/` for a directive line behind `}` or `;` showed no other row with such a gap in front of a member. Strings built from templates are not covered by it; the validator's default run is the proof.

Scope: unchanged, two production files.

Cost, not measured: a gap with thousands of alternating restoring and switching directives gets one insertion into the trivia list per blank line, as gaps with several separation points did before.

## Architecture findings
_None._

## Follow-up candidates
_None._
