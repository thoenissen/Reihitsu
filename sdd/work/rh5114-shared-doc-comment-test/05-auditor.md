Role: auditor
Commit: b1b5275901db336cacd3c5a77288c6a116981c5b
Verdict: pass

## Scope

Full audit of head b1b5275 against `origin/main` 1cff47b. The checkout is b1b5275 with a clean tree. `git ls-remote origin refs/heads/main` gives 1cff47b, and 1cff47b is an ancestor of HEAD, so main is merged. The diff matches the handovers: one production file, `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider.cs` (+1/−2, line 94), plus the five `sdd/work/` handovers. No test, spec, change doc, rule page, or resource changes. `scripts/lane-check.sh bug-fix` → `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Checks:

1. **Against the specs.** The issue (thoenissen/Reihitsu#1582) has three goals, and all hold:
   - The inline two-kind pair is gone. `rg "SingleLineDocumentationCommentTrivia|MultiLineDocumentationCommentTrivia"` over the provider finds nothing.
   - The guard calls `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` (`src/Reihitsu.Core/SyntaxTriviaUtilities.cs:82-86`).
   - The RH5114 tests are unchanged.

   The old lambda and the helper test the same two kinds with `||` over side-effect-free `IsKind`, so they agree on every trivia. SHARED-FIX-003 behavior and RH5114 are unchanged. The issue's stale `Organization/` path is decision 1 in `00-lead.md`.
2. **Failure classes.** All classes were walked; the dismissals are below. The *Documentation-comment ownership* matrix does not strictly apply, because a using directive is not a declaration. I traced its cells anyway:
   - `/** */` leading the moved directive, parsed: pinned by `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective`.
   - `///` on the previous line: it ends its line, so `StartsOnLineOfPreviousDirective` returns false before line 94. Pinned by `NoDiagnosticWhenSingleLineDocumentationCommentEndsThePreviousLine`.
   - Documentation mode not parsed: both predicates key on the same kinds, so neither can differ from the other.
   - Positions between attributes or modifiers: none exist on a using directive.
3. **Classes, not instances.** No defect was confirmed.
4. **Guard scope.** See the table below.
5. **Policy ownership.** See the table below.
6. **Assertion adequacy.** The diff adds or changes no test. The existing test that pins the guard is in the table below.
7. **Code quality.** The method-group call binds to `Enumerable.Any<SyntaxTrivia>(Func<SyntaxTrivia,bool>)`. `Microsoft.CodeAnalysis.CSharp` is still used (`SyntaxKind.WhitespaceTrivia` at line 65, `SyntaxFactory` at line 52), and `Reihitsu.Core` was already imported. The cleaner's Release build reports 0 warnings.
8. **Comments.** The `GetEditablePreviousDirective` summary (lines 68-73) still describes the guard: "when a documentation comment leads the moved directive". There is no TODO, no commented-out code, and no tracker number.
9. **Scope.** There is no edit outside the provider line. The follow-up candidate `SyntaxIndentationUtilities.cs:396-400` was correctly left alone (decision 2).
10. **Visible output.** No test expected value and no rule page changed, so this check is N/A.
11. **Cost of special cases.** No guard, condition, or spec clause was added, so this check is N/A.
12. **Structure.** The run removes a private copy of a shared decision and adds none.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Withhold the RH5114 fix when a documentation comment leads the moved directive (`GetEditablePreviousDirective`, line 94) | `directive.GetLeadingTrivia()`, every trivia (unchanged from main) | Before: inline `IsKind(MultiLine…) \|\| IsKind(SingleLine…)` lambda. Now: `SyntaxTriviaUtilities.IsDocumentationCommentTrivia` | Same span; same two kinds; `\|\|` over pure calls is commutative, so the result is identical for every trivia, in every documentation mode | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Trivia is a `///` or `/** */` documentation comment" (two-kind test) | `rg -n "(Single\|Multi)LineDocumentationCommentTrivia" src`: the one owner is `Reihitsu.Core/SyntaxTriviaUtilities.IsDocumentationCommentTrivia`. The provider now calls it (15 `IsDocumentationCommentTrivia` references under `src/`). Every other match tests one kind, or a different set of kinds for a different decision: `SyntaxTokenPositionUtilities.cs:103`, `SyntaxNodeUtilities.cs:407`, `FormattingTextAnalysisUtilities.cs:95`, `RawStringLineUtilities.cs:67`, `ReihitsuFormatterHelpers.cs:342`, and `RH5204…Analyzer.cs:127` are multi-line-only sets; `RH5203…CodeFixProvider.cs:85` is a line-start test; `TriviaFreeCommentRemover.EndsWithOwnLineBreak` mixes in region directives. Two pre-existing four-kind comment tests restate `IsCommentTrivia` (see *Follow-up candidates*), not this two-kind policy | one owner; holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixIsNotOfferedWhenDocumentationCommentLeadsTheMovedDirective` (existing, unchanged) | When a `/** */` comment leads the moved directive, the fix leaves the text unchanged | A guard that no longer matches `MultiLineDocumentationCommentTrivia` lets the fix move `/** core */ using System.Linq;` to a new line, so the fixed text differs from the input | `Verify(testData, testData, diagnostic)`, with exact text equality | adequate for this change. The diff changes no test, and the predicate is identical by construction |
| `NoDiagnosticWhenSingleLineDocumentationCommentEndsThePreviousLine` (existing, unchanged) | A `///` comment ending the previous directive's line gives no diagnostic | A diagnostic is reported | `Verify(testData, …)` | adequate. The cell does not reach line 94 |

## Failure classes dismissed
- FC-001, FC-002, FC-003: the guard's span and kinds are unchanged, so no boundary moved.
- FC-005, FC-019, FC-020, FC-021: directives and other comments are not tested by this predicate before or after the change, and the edit itself (`ApplyCodeFixAsync`) is unchanged.
- FC-004: the rewrite is unchanged.
- FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045: no rewrite, semantics, or type reading changed.
- FC-007, FC-008, FC-009, FC-018, FC-030: the fix registration, Fix All (`BatchFixer`), and the rewrite are unchanged, and the guard result is identical.
- FC-010 to FC-014, FC-028, FC-038 to FC-043: no formatter phase, precheck, or `ReihitsuFormatter` call is involved. The fix uses `sourceText.Replace`.
- FC-015, FC-016: this change resolves FC-015 for the two-kind policy. FC-016 siblings are checked under *Policy ownership*.
- FC-040: both predicates key on the same `SyntaxKind`s, so the documentation mode cannot make them disagree.
- FC-044: no computed result is modelled.
- FC-046: the cost is the same linear scan of one directive's leading trivia.
- FC-017, FC-033, FC-034, FC-035: the diff adds no test (decision 3, coverage-first).
- FC-031: the summary still matches (check 8).
- FC-032: the cleaner's build and the implementer's analyzer run (14577 passed) were taken at c72b5a0. Every later commit only adds `sdd/work/` handovers, so the results still hold.
- FC-037: the change is not claimed as text-only. `verify-text-only.sh` reports it as compiled, which is correct.

## Architecture findings
_None._ This run is itself the structural fix: it removes a private copy beside the `Reihitsu.Core` helper.

## Hints
_None._

## Follow-up candidates
- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs:396-400` restates `SyntaxTriviaUtilities.IsCommentTrivia` inline as four kinds. It is already recorded in `00-lead.md`. Structural cause: a private copy of a shared helper (FC-015).
- `src/Reihitsu.Tooling/TriviaFreeCommentRemover.cs:59-65` (`IsComment`) is a second private copy of the same four-kind comment test, written as an `is … or …` pattern. `Reihitsu.Tooling` reaches `Reihitsu.Core` through its `Reihitsu.Analyzer` reference. This is pre-existing and unrelated to the run. Structural cause: the same as above (FC-015). It could be folded into the same follow-up as the previous item.
