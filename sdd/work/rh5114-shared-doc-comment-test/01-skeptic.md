Role: skeptic
Commit: 173f98a4a856a0294681fe11aeaac65bfafc74a0
Verdict: proceed

## Premise

Real, as a refactor; there is no behavior defect and the issue claims none.

- `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs:94-95` (the issue names the `Organization` folder; the file is under `Layout`) restates inline, in `GetEditablePreviousDirective`, the test `trivia.IsKind(MultiLineDocumentationCommentTrivia) || trivia.IsKind(SingleLineDocumentationCommentTrivia)` over `directive.GetLeadingTrivia()`.
- `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:82-86`, `IsDocumentationCommentTrivia`, is exactly `IsKind(SingleLineDocumentationCommentTrivia) || IsKind(MultiLineDocumentationCommentTrivia)`. The two tests are the same predicate over the same two kinds; only the operand order differs, and `||` over two side-effect-free `IsKind` calls is commutative. They agree on every trivia, so the replacement cannot change any output.
- The file already imports `Reihitsu.Core`. Other consumers of the helper exist: `RH8201InheritdocShouldBeUsedAnalyzer`, `RH8201InheritdocShouldBeUsedCodeFixProvider`, `RH7309RegionsShouldFollowCategoryOrderCodeFixProvider`, `CommentPositionUtilities`, and several formatter rewriters.
- Caller: the RH5114 code fix, through `RegisterCodeFixesCoreAsync` → `GetEditablePreviousDirective`, runs for every RH5114 diagnostic (IDE light bulb and Fix All through `WellKnownFixAllProviders.BatchFixer`). The CLI does not reach it, because the CLI formats through the formatter and never applies code fixes.
- Baseline: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests"` → `Passed! - Failed: 0, Passed: 32` on this commit.
- No regression is claimed, so I did not need a history check.

## Mechanism and candidates

There is no failure mechanism. The structural cause is a second statement of "what counts as a documentation comment" (SHARED-FIX-003 names one statement) in a private copy beside the shared `Reihitsu.Core` helper. The dispatch is a `SyntaxTrivia.Kind()` test over the moved directive's leading trivia. The candidates are the trivia kinds the guard returns true for, `SingleLineDocumentationCommentTrivia` and `MultiLineDocumentationCommentTrivia`, plus every other kind, for which both versions return false.

## Breaking inputs

Failure classes: FC-004 / FC-021 / FC-040 through the *Documentation-comment ownership* matrix. Strictly, that matrix applies only to a change that moves or rewrites a declaration, and a using directive is not one. I list its cells anyway because the guard concerns documentation comments. No other class reaches a pure predicate substitution. FC-009 does not apply because the guard's result does not change.

| Cell (comment × position × documentation mode) | Holds? | Existing test that pins it |
|---|---|---|
| `/** */` leading the moved directive, parsed | holds, fix withheld | `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` (`using System; /** core */ {\|#0:using System.Linq;\|}`, fixed text equals input) |
| `///` leading the moved directive, parsed | holds, no diagnostic. The comment ends the line, so `StartsOnLineOfPreviousDirective` is false and the code returns before line 94. The single-line kind in the guard cannot be reached | `NoDiagnosticWhenSingleLineDocumentationCommentEndsThePreviousLine` |
| either comment, not parsed (FC-040) | holds. The inline test and the helper test the same kinds, so the mode cannot make them disagree | none found. I am not asking for a new test, because the guard's result is identical by construction for every kind |
| positions between attribute lists or modifiers | N/A. A using directive has no attribute lists and no modifiers | — |

Candidate inputs for the test implementer: none new. Both reachable cells are pinned by the existing tests named above (`coverage-first.md`). No reproduction test is possible, because no behavior differs; the reproduction stage has nothing to reproduce.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH5114 code fix (`GetEditablePreviousDirective`) | Must change: the inline pair becomes the shared call |
| RH5114 analyzer | Not involved |
| `Reihitsu.Core` `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` | Must stay: consumed, not changed |
| Fix All | Not involved (same guard, same result) |
| Formatter / node-level entry points | Not involved. The fix rewrites text with `sourceText.Replace` and calls no `ReihitsuFormatter` entry point, so there is no phase prediction (question 10) |
| Spec `sdd/specs/analyzer/RH5114.md`, SHARED-FIX-003 | Must stay |
| Rule page | Not involved |
| Tests | Must stay: the 32 RH5114 analyzer tests, unchanged |

## Refuse option

The refuse option is no change. It costs nothing and leaves the private copy of the rule in place. The requested change is about two production lines and adds no type or mechanism, which is cheaper than any alternative. Withholding a fix or declaring a shape unsupported does not apply, because the change refuses nothing and handles no input class. No simpler option exists: the existing Core helper is the option the issue already names.

## Output questions

_None._

## Internal choices

- Lambda or method group: `directive.GetLeadingTrivia().Any(SyntaxTriviaUtilities.IsDocumentationCommentTrivia)` (method group, as `FieldDeclarationSplitTransform.cs:70` and `BlankLineTokenCleanupRewriter.cs:57` write it) or a static lambda wrapping the call. Neither changes visible output. I recommend the method group, matching the existing call sites.

## Issue goals

- "Done when: `rg "SingleLineDocumentationCommentTrivia|MultiLineDocumentationCommentTrivia"` finds no inline pair in that provider": keep it, scoped to the provider file as written. Run over the whole repository, the same pattern also matches many unrelated single-kind tests, so it is only a check on that one file. No visible output.
- The issue's file path (`Rules/Organization/...`) is stale; the file is under `Rules/Layout/`. Correct the path; nothing else changes. No visible output.
- "RH5114 tests pass unchanged": keep it. I found no new test to add (see *Breaking inputs*).

## Architecture findings

This is the run's own defect: "a shared helper and a private copy of it" (`findings.md`). The components are `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` and `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.GetEditablePreviousDirective` (lines 94-95), and the shared decision is whether a trivia is a documentation comment. The issue's change is the structural fix itself, and it stays inside the code fix. No other finding.

## Follow-up candidates

- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs:396-400` restates `SyntaxTriviaUtilities.IsCommentTrivia` inline: `SingleLineCommentTrivia || MultiLineCommentTrivia || SingleLineDocumentationCommentTrivia || MultiLineDocumentationCommentTrivia`. This is the same class of private copy, of the wider comment test, in a component the run does not change. No visible output. It could become a maintenance follow-up, or the lead could take it as an adjacent fix if it judges it in scope. It is outside the RH5114 provider, so it is not part of this issue.
- I checked the other inline uses of the two kinds that `rg` lists under `src/` (for example `RH5203...CodeFixProvider.cs:85`, `UsingTrailingTriviaBuilder.cs:186-191`, `FormattingTextAnalysisUtilities.cs:95`, `SyntaxNodeUtilities.cs:407`). None restates the two-kind documentation-comment test: each tests one kind, or a different set together with other kinds, so each is a different decision.

Note: the prompt carried no intended fix, suspected cause, or hoped-for verdict.
