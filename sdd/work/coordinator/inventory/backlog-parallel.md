# Backlog — what can run in parallel now

Read on `origin/main` 9d2887a4 (2026-12-21). Open issues of milestone 20 (`Backlog`): 11.

Runs in progress or about to start, whose files no new run may share:

- PR #2382 (#2103 #2104 #2108, formatter joins): `JoinedGap`, `JoinedGapUtilities`, `ContinuationJoinRewriter`, `DeclarationSemicolonLineBreakRewriter`, `LineBreakInitializerRewriter`, `AccessorListLayout`, `PatternLineStartUtilities`, `PrecheckPhase*`; specs `formatter/line-breaks*.md`, `indentation.md`, `horizontal-spacing.md`, `documentation-comments.md`, `structural-transforms.md`, `unsupported-syntax.md`, `shared/get-only-expression-bodies.md`, `shared/using-directive-ordering.md`, analyzer specs RH5110/5113/5401/5408/5419, `documentation/rules/RH5113.md`, `sdd/formatter-architecture.md`, many formatter/analyzer tests, `tests/Reihitsu.Formatter.Test/Helpers/FormatterTestsBase.cs`, one CLI end-to-end test.
- PR #2383 (#2250 #2232, embedded statement lines; still at spec/test stage): specs `line-breaks-statements.md`, `indentation.md`, `pipeline.md`, `switch-case-braces.md`, RH3208, RH5403; to come: `LineBreakBlockRewriter`, `BracePlacer`, `shared/statement-braces.md`, RH5204, RH5403 fix.
- #2371 (SonarCloud.yml Test step) — note: the issue is already **closed** (2026-12-21 20:25 UTC).
- #2389 (`scripts/trace/trace.cs`, `scripts/trace/Directory.Build.props`, maybe a shared props under `scripts/`, `scripts/README.md`, a new test in `tests/Reihitsu.Tooling.Test/Unit/`).

## Per issue

| Issue | Lane | Files on `origin/main` (verified) | Conflicts / links | Needs decision? | Obsolete? |
|---|---|---|---|---|---|
| #2220 Core: dead public static methods removed | bug-fix (production deletions, no change doc) | `src/Reihitsu.Core/LineEndingUtilities.cs` (`CountLineTerminators`), `SyntaxTriviaUtilities.cs` (`GetLineIndentationTrivia`, `HasCommentDirectlyAbove`), `RegionDirectiveBlankLineUtilities.cs` (`IsAdjacentToNonFormattableLine`), `SyntaxNodeUtilities.cs` (`SpanContainsComment`), `TokenGapAnalysis.cs` (`OfLeadingTrivia`); `tests/Reihitsu.Core.Test/SyntaxTriviaUtilitiesTests.cs`, `TokenGapAnalysisTests.cs`; optional new test in `tests/Reihitsu.ArchitectureTests/` | All six still exist with no production caller; the patches of #2382/#2383 add no caller. No shared file. #2203 only reads `IsCommentTrivia` (kept). The optional architecture test is repo-wide in effect: it can find further unused members (instance members, properties, types) and fail on a Core member another run adds — bounded only if the run limits itself to the six named members | no | no |
| #2206 cost-ratio harness exists once | tests | 10 `*CostTests.cs` in `tests/Reihitsu.Analyzer.Test` now (issue names 6): `Base/ChainedMemberFixCostTests`, `Base/TargetAttributePlacementCodeFixProviderBaseCostTests`, `Clarity/RH3002…AnalysisCostTests`, `Clarity/RH3004…CostTests`, `Formatting/ParameterListLayoutCodeFixCostTests`, `RH5101…`, `RH5107…`, `RH5109…`, `RH5404…`, `RH7004…`; plus a new shared base | No shared file with the in-flight runs. Triage: runs before #2209 | no | no (grew from 6 to 10 copies) |
| #2203 TriviaFreeCommentRemover uses `IsCommentTrivia` | tooling | `src/Reihitsu.Tooling/TriviaFreeCommentRemover.cs` (private `IsComment`, line 59); Core is reachable transitively (Tooling → Analyzer → Core), so no csproj change | Same project as #2187 but different file (`TriviaFreeCommand.cs`); no logical link (triage pairs it with #2202, closed). Reads `SyntaxTriviaUtilities.cs` that #2220 edits, without changing it | no | no |
| #2187 one owner for file selection (bin/obj, generated names) | behavior-change (production + tooling needs a change doc; no intended output change) | `src/Reihitsu.Cli/FormatCommandHandler.cs` (`IsInBuildOutputDirectory`), `src/Reihitsu.Cli/GeneratedFileUtilities.cs`, `src/Reihitsu.Tooling/TriviaFreeCommand.cs` (`SelectFiles`, own `IsInBuildOutputDirectory`, `_generatedFileSuffixes`), `tests/Reihitsu.ArchitectureTests/Helpers/BuildOutputDirectories.cs` (+ callers `PhaseOwnershipDocumentationTests.cs`, `MarkdownLinkTests.cs`), `tests/Reihitsu.ArchitectureTests/General/SelfReferentialTrackerReferenceTests.cs`; the owner: a new Core file, or `src/Reihitsu.Cli/Properties/AssemblyInfo.cs` + `Reihitsu.Tooling.csproj`; possibly the call site in `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs`; a new change doc | Triage: "pairs with #2015" (same one-owner question for CLI and Tooling). `PipelineTraceCommand.cs` is the trace command #2389 wraps, but #2389 names only `scripts/trace/*`, so no shared file. `scripts/README.md` already states the rule by reference ("the ones `reihitsu-format` formats"), so no edit there is expected | no | no |
| #2015 one `--lang-version` parser | behavior-change | `src/Reihitsu.Cli/Program.cs`, `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` (`TryParseLanguageVersion`), `src/Reihitsu.Tooling/CodeFixRunCommand.cs` (`TryParseLanguageVersion`, also used by `CompileFixtureCommand.cs`), CLI spec `--lang-version` requirement, a shared owner | Pairs with #2187 (triage). Shares `PipelineTraceCommand.cs` with #2187 if #2187 touches the call site | **yes** — the CLI's error text on an invalid value changes; the maintainer picks the wording | no |
| #2209 RH3002 cost linear in reported pairs | bug-fix (behavior-change if option 1/2) | `src/Reihitsu.Core/RewriteParseUtilities.cs` (stale "cost does not grow" claim, line 26), `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `RH3002TypeArgumentListUtilities.cs` (`IndexOf`, line 365), RH3002 cost tests, `sdd/specs/analyzer/RH3002.md` | After #2206 (shares the RH3002 cost test file); #2210 (its other predecessor) is closed. `ParsesAsWritten` is also called by the RH3001/RH3005/RH3101 fixes | **yes** — open choice 1/2/3; options 1 and 2 change diagnostics | no |
| #2254 fix output carries no elastic trivia | bug-fix | `sdd/specs/shared/code-fixes.md`, `src/Reihitsu.Core/AttributeTargetUtilities.cs` (`MergeAttributeListGroup`, `AttributeListMergeSeparators.Spaced`), `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs`, the code-fix test bases | A general check over every code fix: any fix may fail it, so the file set is **unknowable** — runs alone. Triage: after #2253 (closed) and "after the `code-fixes.md` runs" (open issues naming `code-fixes.md`: #1585 1.11.0, #1394 1.12.0) | no (outputs unchanged), but triage parked it for follow-up risk | no |
| #2216 Playground AOT | tooling | `.github/workflows/deploy-pages.yml`, `src/Reihitsu.Playground/Reihitsu.Playground.csproj` (no AOT/wasm-tools setting today) | none | **yes** — download size/load time vs Format time is the maintainer's trade (triage: "decided when it is taken out"); also needs headless Chromium + `wasm-tools` in the sandbox | no |
| #2074 FMT-BREAK-007 member behind `*/` | bug-fix | `MemberLineStartRewriter.cs` (still `TokenGapUtilities.HasLineBreakBetween`, line 123), `BlankLineCodeFixUtilities`, `SHARED-GETONLY-008` helpers, `sdd/specs/formatter/line-breaks.md`, `shared/comments.md`, RH7101 spec | `line-breaks.md` is in #2382; formatter line-break area of #2382/#2383. Linked to #1864 and #1572 (open, 1.10.0) — same SHARED-COMMENT-012 reading | **yes** — reading A/B of SHARED-COMMENT-012 for members | no |
| #1864 SHARED-COMMENT-012 token behind `*/` | bug-fix | `LineBreakTriviaUtilities.EndLineInFrontOf`, `ChainLineBreakRewriter`, list/operator/ternary/collection/`where` rewriters, specs `line-breaks*.md`, `shared/comments.md`, RH5203/5302/5308 | Shares `line-breaks-lists-expressions.md`/`line-breaks.md` with #2382; linked to #2074 and #1572 | **yes** — FMT-BREAK-037 output question; #1572 must be settled together | no |
| #1330 tests for interpolated-raw / UTF-8 lines | tests | `tests/Reihitsu.Core.Test/FormattingTextAnalysisUtilitiesTests.cs` | none | no | **partly done** (comment 2026-11-16: multi-line interpolated raw and single-line `u8` covered; remains multi-line UTF-8 raw and `///`/whitespace lines through `GetNonFormattableLineIndices`; "closing is acceptable") — intake may end in escalation 4 |

## Start now

Mutually file-disjoint, disjoint from #2382, #2383, #2371, #2389, no output decision, bounded file set; singletons (lanes differ, no shared mechanism between them):

```
/squad #2220
/squad #2206
/squad #2203
/squad #2187
/squad #1330
```

- #2220 stays bounded only as long as it removes the six named members; the optional architecture test widens it to a repository-wide sweep.
- #1330 is cheap but may end at the intake check with a close question.

## Waits

| Run | Waits for |
|---|---|
| `/squad #2209` | #2206 merged; the maintainer's choice of option 1/2/3 |
| `/squad #2015` | the maintainer's wording decision; after #2187 merged (same one-owner question, possibly `PipelineTraceCommand.cs`) — alternatively `/squad #2187 #2015` as one run if the wording is decided first |
| `/squad #2254` | runs alone (unknowable file set); triage: after the `code-fixes.md` runs |
| `/squad #2216` | the maintainer's go for the AOT trade-off |
| `/squad #1864 #2074` | the SHARED-COMMENT-012 decisions (#1572 together); after #2382 and #2383 merged |
