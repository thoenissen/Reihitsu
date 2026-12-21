Role: implementer
Commit: 0817f63 (changes on top of it; see the commit that adds this file)
Verdict: tests pass

Repair round 1. My prompt named the changes: decisions 13, 15, 16, and 18/19 in `00-lead.md`, with the specs as of 1ee4bae. It carried no suspected cause and no hoped-for verdict. The maintainer's chat lines that came with the spawn were background only. I worked from `00-lead.md`, `11-auditor.md`, `06-implementer.md`, the handovers 12 to 15, and RH3208-003, RH5403-003, and FMT-PIPE-041.

## thoenissen/Reihitsu#2250

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs` | The constructor now takes `(TokenGapNormalizer gapNormalizer, BracePlacer bracePlacer, CancellationToken)`, in the same order as `LineBreakBlockRewriter`. It no longer reads the normalizer through the brace placer. Param docs updated. | — (decision 15, audit finding 3) |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | `CreateRewriters` passes `gapNormalizer` to that constructor. | — |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Utilities/BracePlacer.cs` | Restored to `origin/main`: the `GapNormalizer` property is gone and the private `_gapNormalizer` field is back. This file no longer appears in the run's diff. | — |

### Tests run
- `ContainedBlockRewriterTests` now compiles against the committed 3-argument call and passes. It is part of the formatter run under *Whole run*.

## thoenissen/Reihitsu#2232

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxTokenPositionUtilities.cs` | New public `HasCommentInFrontOfLabelAnchor(StatementSyntax)`. It is the one check that both fixes call. It returns false unless the statement's parent is a `LabeledStatementSyntax`. The anchor is the identifier of `GetFirstLabelOnLine(statement)`, or the statement's first token when that is null. The check looks at the trivia in the gap directly in front of the anchor: the previous token's trailing trivia and the anchor's leading trivia. It returns true for a `/* */` or `/** */` comment there that ends on the anchor's line, if either the anchor is a label or the comment begins on the colon line of one of the labels around the statement. It uses two new private helpers, `BeginsOnALabelColonLine` and `GetLineOfPosition`. Decision 16: the summary of `GetFirstLabelOnLine` now starts by saying that it returns the labeled statement whose label is the first one on the line. I kept the name because `sdd/formatter-architecture.md` names it, and that file is not mine. | RH3208-003, RH5403-003, FMT-PIPE-041 (decision 19) |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider.cs` | `CanRegisterCodeFix` now also requires `HasCommentInFrontOfLabelAnchor(node) == false`. The remarks name the RH3208-003 refusal. | RH3208-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5403StatementMustNotBeOnSingleLineCodeFixProvider.cs` | The registration guard also requires `HasCommentInFrontOfLabelAnchor(statement) == false`, next to `FindUnsupportedSyntax`. The statement is the one the fix formats. For an `else if` that statement is the outer `if`, or the inner `if`, whose parent is an `ElseClauseSyntax` and not a label, so the FMT-PIPE-036 path is outside the check, as RH5403-003 states. `DocumentOrderFixAllProvider` registers each fix again, so Fix All leaves a withheld statement reported. | RH5403-003 |

### A reading the spec checker should confirm
RH5403-003 and RH3208-003 say "a comment ends on the anchor's line in front of the anchor". I read "in front of" as "in the gap directly in front of the anchor", with no token in between.

- Under this reading, `/* x */ c++; L: if (a) { c++; }` stays fixed. The braces go under `L`, as decision 5 gives for `c++; J: if`. I checked this with an `apply-fix.sh` probe: column 21, LF and CRLF.
- Whole-document formatting then gives `L:` its own line, because a token stands in front of it. That is the moved-first-token exception of SHARED-FIX-007.
- The cause the spec's *Why* names — a label kept on its line behind a comment — does not apply when a token stands between the comment and the label.
- The literal alternative would scan the whole line in front of the anchor. It would also withhold this case.

## Whole run

### Policy owners
- Rule: the first label on a statement's line. Search: `rg "GetFirstLabelOnLine" src --type cs`. Owner: `SyntaxTokenPositionUtilities.GetFirstLabelOnLine`. Readers: `ReihitsuFormatterHelpers.ComputeDepthAnchorColumn`, the RH3208 provider, and now `HasCommentInFrontOfLabelAnchor`. I wrote no copy.
- Rule: the label-anchor comment refusal. Search: `rg "HasCommentInFrontOfLabelAnchor|LabeledStatementSyntax" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core --type cs`. Owner: one check in Core. Readers: the RH3208 provider (`CanRegisterCodeFix`) and the RH5403 provider (`RegisterCodeFixesCoreAsync`). No other provider has a private copy of it.
- Rule: comment kinds. The check matches `SyntaxKind.MultiLineCommentTrivia` and `SyntaxKind.MultiLineDocumentationCommentTrivia` directly. `SyntaxTriviaUtilities.IsCommentTrivia` would also match `//` and `///` trivia. A `///` trivia's span can end at the start of the next line, which would wrongly count as "ends on the anchor's line".

### Production diff size
- Whole run, worktree against `origin/main` (`git diff --shortstat origin/main -- src`): 9 files changed, 217 insertions(+), 69 deletions(-).
- This round: 6 files changed, 98 insertions(+), 27 deletions(-). That includes the revert of `BracePlacer.cs`, which accounts for 34 lines.
- No new type. There is one new public Core member, `SyntaxTokenPositionUtilities.HasCommentInFrontOfLabelAnchor`.

### Deleted special cases
_N/A._ The run declares no shape unsupported.

### Tests run
All runs used `export PATH=/root/.dotnet:$PATH` and the prefix `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=…/timing.log`.

- `scripts/build.sh --no-install --configuration Debug`: 0 warnings, 0 errors. The first build raised RH7110 (member order) on the new private helpers. I moved them to the end of the region.
- `scripts/test.sh --no-install --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLine"`: `Passed! - Failed: 0, Passed: 307, Total: 307`. This includes the 26 runs that `15-test-implementer.md` expected to fail.
- `scripts/test.sh --no-install --configuration Debug --project formatter --filter "…ContainedBlockRewriterTests|…EmbeddedStatementLineBreakTests|…ChainedContinuationKeywordTests|…LabelColonSpacingTests|…ReihitsuFormatterDetachedRootTests|…BracePlacerTests|…LineBreakBlockRewriterTests"`: `Passed! - Failed: 0, Passed: 113, Total: 113`.
- `scripts/test.sh --no-install --configuration Debug --project core --filter "FullyQualifiedName~SyntaxTokenPositionUtilities"`: `Passed! - Failed: 0, Passed: 8, Total: 8`.
- `scripts/test.sh --no-install --project architecture`, which uses the Release build: `Passed! - Failed: 0, Passed: 331, Total: 331`.
- `scripts/format.sh` over the 6 changed source files: `Formatted 0 of 6 file(s)`.

### Disputed tests or scope
- **New public Core member** `HasCommentInFrontOfLabelAnchor`. It is shared by two consumers, as decision 19 asks: one check that both fixes reach. It has no direct test in `Reihitsu.Core.Test`. The analyzer tests cover it indirectly.
- **The reading of "in front of the anchor"** (see #2232). It needs the spec checker's confirmation.

### Architecture findings
_None._

### Follow-up candidates
_None._
