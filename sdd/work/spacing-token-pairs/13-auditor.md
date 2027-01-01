Role: auditor
Commit: 6178926a55c5a9167051ec39eeae2b589561268e
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `6178926a`, `origin/main` `d50842aa` (confirmed with `git ls-remote`, and it is the merge base, so it is merged). The diff is what the handovers describe: 85 files, production code unchanged since `d7144ad`. `33f461e`, added on top while this audit ran, holds `12-spec-checker.md` only.

Evidence gathered by execution, all outside the repository, with a throwaway harness on the Release assemblies of the head and of `d50842aa`. Its corpus is every source text in the string literals of the test projects and `src/`; it changes same-line gaps at random (removes, doubles) and keeps an input only when it parses to the same tokens.

| Check | Inputs | Result |
|---|---|---|
| Formatter output analyzed with all RH6001 to RH6027 rules, newest C# | 2,319 test sources, 218 `src/` files | no diagnostic |
| The same as C# 10 | 3,073 | RH6002 once, RH6009 once, one unstable second pass; the formatter of `main` gives the same three |
| Formatter of the head against that of `main`, newest C# | 4,643 | no difference |
| The same as C# 10 | 4,585 | 10 files differ, every one only in `{x` becoming `{ x` in a non-verbatim interpolation |
| One Fix All per spacing rule, repeated until stable, on sources without comments and tabs | 2,352 | tokens unchanged, every rule silent after one application, no cycle; only RH6018 withholds, in front of a directive |
| The same with comments and tabs | 766 | no comment lost, no token changed, no cycle |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.cs`, `GetSpanBehindPreviousToken`; `RH6006...AnalyzerTests.ParenthesisThatStartsItsLineIsNotReported`, `RH6007...AnalyzerTests.BracketThatStartsItsLineIsNotReported` | FC-003, FC-017 | – | new mechanism | The method exists for one case that `GetSpan` gets wrong: a bracket that starts its line behind a form feed and spaces. No test holds that case. With both analyzers calling `GetSpan(sourceText, token)` instead, every test matching `RH6006`, `RH6007`, or `Shared.Spacing` still passes (262 passed, 0 failed), although `M` + line break + `\f            (a);` is then reported, against RH6006-004, and `return a` + line break + `\f            [0];` against RH6007-004. The code of the head is right: neither is reported, under LF and CRLF | One row with a form feed in front of the indentation in each of the two tests |
| 2 | medium | `RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider.GetFixAllProvider` | FC-046 | – | PR-introduced | The change from `BatchFixer` to `DocumentOrderFixAllProvider` makes RH6009's Fix All slower for the input it already had, and its time grows faster. Document scope, one list of N lines `new int[]{ 1, 2 },`, one diagnostic each, Release, head against `main`: 250 lines 2.9 s / 0.8 s, 500 lines 5.5 s / 1.3 s, 1,000 lines 20.1 s / 3.4 s. Two warm runs of the head gave 1.3 s for 250 lines and 20.4 s for 1,000, a factor of 16 for four times the input; 4,000 lines did not finish in about 3.5 minutes. RH6009 now also reports `{1, 2 }`, a usual row of a table, so more files hold many of these diagnostics. What speaks for the change: with `BatchFixer` the two Fix All tests on adjacent braces fail (4 of 80 RH6009 tests), so SHARED-FIX-002 needs more than the batch; RH6016 and more than 50 other fixes use the same provider; and the deferred entry `fix-all-cost-many-constructs-per-document.md` keeps the provider's cost as a rare shape | Lead's choice. Either accept it on the grounds of that deferred entry, and record the decision and a sighting there with these numbers; or let RH6009's Fix All write all missing spaces in one edit, since each is a function of the starting text alone, with the shared gap written once. The second must stay small; if it needs more than that, accept |
| 3 | low | `src/Reihitsu.Core/AdjacentTokenSpacingUtilities.cs`, `DetermineMissingOpeningBraceSpaces`, `nextToken != default` | – | – | PR-introduced | Dead condition: a default token starts at 0 and `openBrace.Span.End` is at least 1, so the next condition is already false for it | Delete the condition |
| 4 | low | `tests/Reihitsu.Formatter.Test/Regression/Spacing/InitializerBraceSpacingTests.cs` | – | – | PR-introduced | The rule was renamed to `OpeningBraceSpacingRule` because it no longer concerns initializers only, and the class now tests every opening brace, but it keeps the old name. `08-spec-author.md` left the question open and nobody decided it | Rename the class and file to `OpeningBraceSpacingTests` |

Classes of the findings:

- **1.** Axis: what stands between the line break and the bracket. Spaces, a tab, a directive, and a comment on its own line: held and tested. A form feed or another whitespace character that is no space or tab, followed by spaces: held, not tested, for the parenthesis and the bracket. RH6026 and RH6027 decide the line by the trivia and by the line number and have no such extra case.
- **2.** Fix All of RH6006, RH6007, RH6026, and RH6027 stays on `BatchFixer`; RH6016 used the document-order provider before.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH6006: the `(` belongs to what it follows | Kind and parent of the `(` | Formatter: `ArgumentListSpacingRule`, `KeywordParenthesisSpacingRule`, `OpeningBracketSpacingRule`, `KeywordSpacingRule`, over the same Core predicates | Yes; `__makeref`, `__reftype`, `__refvalue` left out by RH6006-006. All parents of `ArgumentListSyntax` and `ParameterListSyntax` enumerated; only the lambda's is out | holds |
| RH6007: the `[` belongs to what it follows | Kind and parent of the `[` | The same rules | Yes; `new[]` and `?[` are RH6022's and RH6016's. All parents of `BracketedArgumentListSyntax` enumerated | holds |
| RH6006, RH6007: run in front of the bracket | Spaces and tabs in front, the character before them, and the line-break trivia between the two tokens | Fix: the whole gap between the two tokens (`RemoveWhitespaceRunCodeFixProviderBase`) | Yes; a comment in the gap always touches the run, so it is never reported | holds; its form-feed case is finding 1 |
| RH6009: a side of the brace lacks a space | The character in front; the start of the next token | Fix: the same method. Formatter: `SingleSpaceSpacingRule`, `OpeningBraceSpacingRule`, `AccessorListSpacingRule` | Yes; `}` and `;` excepted in both. In front of a `{` behind a `(`, see *Hints* | holds |
| RH6016: symbol | Kind and parent | `TightTokenUtilities`, as the formatter | Yes; the kind-only dot test is gone. Every parent a code dot can have is listed there | holds |
| RH6026: gap in front of the keyword | The whole whitespace run, the line-break trivia, a touching comment | Fix: the same run. Formatter: FMT-SPACE-020, -025, -039 | Yes | holds |
| RH6027: a side with a bound and without a dot | `LeftOperand`, `RightOperand`, text of the neighbour, same-line gap | Fix: the same method. Formatter: `RangeOperatorSpacingRule`, same dot predicate | Yes; a side without a bound is left to its neighbour's rule (RH6027-002) | holds |
| RH6001: `when` | Kind `WhenKeyword`, which only the three clauses carry; a method named `when` is an identifier | `WhenConditionSpacingRule` | Yes | holds |
| Formatter: space behind every `{` but an interpolation's | Kind and `IsInterpolationBrace` | RH6009 uses the same predicate | Yes | holds |
| `TryGetAdjacentGapRemoval`: guarded and replaced span | The reported gaps and the operator itself | RH6016's and RH6027's side decisions | Yes; the operator holds no trivia, so the wider span guards nothing more | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which bracket or symbol is tight | `TightTokenUtilities`, `AttachedPartGapUtilities`; read by RH6006, RH6007, RH6016, the formatter, `CommentTouchUtilities` | one owner |
| A dot next to a range's `..` | `TightTokenUtilities.TouchesRangeOperatorWithDot` | one owner; the private copy is gone |
| Which side of a `{` lacks a space | `AdjacentTokenSpacingUtilities.DetermineMissingOpeningBraceSpaces`, for the analyzer and the fix | one owner; the formatter decides by rule order, parity shown by the runs above |
| One space in front of a token | `AdjacentTokenSpacingUtilities.IsSpacedInFront`, which `DetermineLineBreakTolerantSpacing` now calls | one owner |
| Removing the gap next to a token | `TryGetAdjacentGapRemoval` | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SpecExample...` tests of RH6001, RH6006, RH6007, RH6009, RH6016, RH6026, RH6027 | Exactly the marked diagnostics | Any extra, missing, or shifted one | Verify | adequate |
| `...IsReportedAndDeleted`, `...IsReportedAndFixed` data rows | Each construct reported once, exact fixed text | Missing construct, other text, second iteration | Verify with fix | adequate |
| Fix All tests | All gaps in one application, LF and CRLF | A second iteration or other text; the switch back to `BatchFixer` fails 4 of them | `VerifyFixAllInOneIterationWithEndOfLine`, `NumberOfFixAllIterations = 1`, the batch base | adequate |
| `ParenthesisThatStartsItsLineIsNotReported`, `BracketThatStartsItsLineIsNotReported` | A bracket at the start of its line is silent | The mutation of finding 1 | Verify | finding 1 |
| `FixesOfTwoAdjacentBracesLeaveOneSpaceInEitherOrder` | One space in the shared gap in both orders | Two spaces or none | Exact text | adequate |
| `SpacingRulesTogetherTests` | One report per gap, no fix undoes another | A second rule on a gap, a cycle | All spacing rules and fixes at once | adequate |
| `SpacingNextToCommentsTests` additions | A gap with a comment is silent, the other side is not | A report | Unchanged, runs all spacing rules | adequate |
| Cost tests | Linear growth, one report at the end | Ratio above 20; an analyzer that does not run | `AnalysisCostVerifier` | adequate for the analysis; they do not measure a fix (finding 2) |
| Formatter tests of the 7 rules | Output is silent and stable | A diagnostic, a second change | `VerifyFormatter`; `FormatterPass` twice for C# 10 | adequate |
| `InitializerBraceSpacingTests` additions, 16 updated values in `NonVerbatimInterpolationLineBreakTests`, the RH3202 test | Exact output, stable second pass, LF and CRLF | Other text | `AssertRuleResult`, `AssertResult`, Verify | adequate |
| `RuleSeverityTests` rows | Both rules are warnings in `.editorconfig` | Missing entry | Unchanged | adequate |

Visible output is decided (check 10). The expected values follow the three batches of answers, the specs written from them, and rows 4, 5, and 8 of *Decisions taken*. The seven rule pages match the third batch. Expected C# 11 output is unchanged from `main`.

## Failure classes dismissed

- FC-001, FC-002, FC-005, FC-015, FC-016, FC-044 — see the tables; no guard models a later result.
- FC-004, FC-019, FC-020, FC-021 — gaps with a comment or a directive are not reported or stay untouched; 766 mixed sources lost no comment.
- FC-006, FC-022, FC-023 — only whitespace between two tokens changes; the token sequence was compared on 3,118 sources, raw, verbatim, and interpolated strings among them.
- FC-007, FC-008, FC-009, FC-012, FC-026 — one application per rule silenced it, with no cycle between the spacing rules; the one shape that does cycle is a hint.
- FC-010, FC-011, FC-013, FC-014 — formatter runs above; each new rule has its formatter rules.
- FC-018, FC-036 — no rename.
- FC-024, FC-025, FC-029, FC-045 — no member kind, key/value layout, or type is read.
- FC-027 — nested, chained, and one-line and multi-line forms are in the tests and the corpus.
- FC-028 — the changed formatter rule reads the brace and its parent only.
- FC-030 — every fix edits one gap of its token.
- FC-031 — changed summaries and comments read against the code; they describe it.
- FC-032, FC-033, FC-034, FC-035 — results were gathered on the final code; expected values come from the specs.
- FC-037 — no text-only claim is made.
- FC-038 to FC-043 — no shape is declared unsupported.
- FC-046, analysis side — the new lookups go by position; the cost tests cover lists and nesting. The fix side is finding 2.
- Matrices of removed tokens, built tokens, last elements, documentation ownership, converted types, anchor columns, ordering, and tab width — the change does none of these. Trivia in a gap and parents of the handled node: covered in the tables and runs.

Checks 9 and 11: no edit outside the run's scope, and no special case that serves a rare class only. The moved RH6016 code is what RH6027 shares. No `TODO`, no tracker number.

## Architecture findings

_None._ Decisions 6 and 7 are carried out.

## Hints

- **`o is ({A: 1})`, existing before the change.** RH6009 asks for a space in front of a `{` behind a `(`, and RH6006 forbids it, so their fixes undo each other (SHARED-FIX-004), as on `main`. The change widens neither side. The deferred entry `rh6009-brace-behind-parenthesis-in-pattern.md` records the disagreement with the formatter but not the one with RH6006.

## Follow-up candidates

- **The formatter needs two passes for a documentation comment behind the last closing brace in front of `#endregion`**, existing on `main` as well. `#region r`, a class whose last line is `} /** */`, then `#endregion // r`, already formatted once, gets a blank line in front of `#endregion` on the next pass (FMT-PIPE-004). No user code is damaged; no corpus hit.
