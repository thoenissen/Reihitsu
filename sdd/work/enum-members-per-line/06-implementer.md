Role: implementer
Commit: 29aca8e
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Every handed-over test passes except one data row, `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma` (CRLF), disputed below.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/MemberLineStartRewriter.cs` | New `VisitEnumDeclaration` and `EnsureEnumMembersStartOnSeparateLines`: commas that start a line move behind the member in front of them through the shared `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, then every member behind the first gets a line break in front of the first content of its line unless it already starts its line as SHARED-BLANK-008 counts it; all placements in one `TokenRewriter.RewriteTokens` walk (linear). Constructor takes the end-of-line sequence; class summary updated | FMT-BREAK-065, FMT-BREAK-038 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/TokenGapNormalizer.cs` | The token-level body of `EnsureTokenStartsLine` extracted to the new public `StartLineOfToken(SyntaxToken)`, which `EnsureTokenStartsLine` now calls; behavior of `EnsureTokenStartsLine` unchanged (it now skips `ReplaceToken` when nothing changes) | FMT-BREAK-065 (shared with FMT-BREAK-060) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | Passes `context.EndOfLine` to `MemberLineStartRewriter`; summary names enum member lists | — |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/LineBreakTriviaUtilities.cs` | Summary of `CollapseSeparatorsToPreviousElementLine` names base lists and enum members among its lists | FMT-BREAK-038 |

No new type. No code-fix code changed: RH5404 and RH5110 reach the new layout through `ReihitsuFormatter`.

## Policy owners
- Line start of an element, counted as SHARED-BLANK-008: `rg -n "EnsureTokenStartsLine|StartLineOfToken" src` — `TokenGapNormalizer.EnsureTokenStartsLine` (used by `LineBreakBlockRewriter` and `LineBreakInitializerRewriter.VisitSwitchExpression`) and the extracted `TokenGapNormalizer.StartLineOfToken`, reused for enum members; no private copy written. `MemberLineStartRewriter.EnsureElementsStartOnSeparateLines` (type members, header directives) still uses `TokenGapUtilities.HasLineBreakBetween`, which counts a line break inside a comment; left unchanged (follow-up candidate 1 of `00-lead.md`).
- Comma-first moves: `rg -n "CollapseSeparatorsToPreviousElementLine\(" src` — the one owner `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, called by `LineBreakListRewriter` (argument, attribute argument, parameter, bracketed parameter, base lists), `LineBreakInitializerRewriter` (initializers, collection expressions, patterns, switch expressions), and now `MemberLineStartRewriter` for enums.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` after this commit: 4 files changed, 90 insertions(+), 9 deletions(-). No new type; one new public member on the internal `TokenGapNormalizer` (`StartLineOfToken`) and one new constructor parameter on the internal `MemberLineStartRewriter`.

The enum's comma-first move (FMT-BREAK-038) is done in `MemberLineStartRewriter`, which is a code owner of `line-breaks-declarations.md` (FMT-BREAK-065), not of `line-breaks-lists-expressions.md` (FMT-BREAK-038). The switch-expression precedent does both steps in one visit of one rewriter; owners are listed per spec file, so no index or owner row needed a change.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~EnumMemberLineStartTests|FullyQualifiedName~OneLineClassBodyMembersFullPipelineTests.PutsEachEnumMemberOnItsOwnLine|FullyQualifiedName~LongExpressionLayoutTests.EnumMembersWithCommentAndBlankLinesAreNormalized|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests.SemicolonsBehindOneLineBodiesAreRemoved|FullyQualifiedName~LongExpressionCostTests.EnumMembers"` — Passed: 41, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests|FullyQualifiedName~RH5517"` — Failed: 1, Passed: 464 (the disputed CRLF row).
- `scripts/test.sh --configuration Debug --project formatter` — Passed: 9334, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer` — Failed: 1, Passed: 15755 (the same disputed row only).
- `scripts/test.sh --configuration Debug --project architecture` — Passed: 295, Failed: 0.
- `scripts/test.sh --configuration Debug --project cli` — Passed: 482, Skipped: 1, Failed: 0.
- `scripts/test.sh --configuration Debug --project core` — Passed: 1013, Failed: 0.
- `scripts/format.sh` on the four changed files: formatted 0 of 4.

## Disputed tests or scope
- **Test:** `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.VerifyFixPutsEachEnumMemberOnItsOwnLineAndKeepsTheCommentBehindTheComma`, data row `CRLF` (the `LF` row passes).
  - **What it asserts:** the input `enum {|RH5404:E|} { A, /* c */ B, C } // tail` — one line, no line break at all — is fixed to a result whose line breaks are `\r\n` when `endOfLine` is `"\r\n"`. `VerifyCodeFixWithEndOfLine` only rewrites line breaks already in the texts, so the CRLF row's input is byte-identical to the LF row's.
  - **What the spec says:** FMT-PIPE-007 (`sdd/specs/formatter/pipeline.md`, line 262): the formatter "fall[s] back to `Environment.NewLine` when the input contains no line break at all"; RH8402's spec states the same for its fix. `LineEndingUtilities.DetectEndOfLine` implements it.
  - **Why they disagree:** with no line break in the input, the fix writes `Environment.NewLine` — `\n` on Linux, so the CRLF row fails here (observed: every `<CR><LF>` of the expected text is `<LF>`), and `\r\n` on Windows, where the LF row would fail instead. No production change can satisfy both rows on one machine without breaking FMT-PIPE-007. Comparable RH5404 tests give their input a line break (a `using System;` line or an enclosing class), which makes the detected line ending follow the data row. Routing: test implementer (the input needs a line break, e.g. a leading line, to pin the line ending); no visible output is in question.

## Architecture findings
_None._

## Follow-up candidates
- `LineBreakInitializerRewriter.VisitSwitchExpression` places every arm with its own `EnsureTokenStartsLine` call, each a `ReplaceToken` over the whole switch expression, so its cost grows with the square of the number of arms; the enum path places all members in one walk with `StartLineOfToken`, which the switch path could reuse. Not measured; outside this run's scope.
