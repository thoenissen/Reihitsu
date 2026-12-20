Role: auditor
Commit: cae54cf101afe6e9aeece3a179af245324732eb3
Verdict: pass, text cleanup

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head `cae54cf` against `origin/main` `82ad10a2c30e1a1603e41304ae30065b9e929774`.

State check:
- the checkout is `cae54cf`;
- `git ls-remote origin refs/heads/main` gives `82ad10a`, and `git merge-base --is-ancestor` confirms it is merged;
- the working tree was clean;
- the diff is what the handovers describe:
  - production: `TokenSeparationUtilities.cs` (code and XML docs) and `LineBreakTriviaUtilities.cs` (XML doc only);
  - specs: FMT-BREAK-031, FMT-SPACE-040, and RH3002-008;
  - four test files;
  - `sdd/work/`.
- The `origin/main` merge (`9d540ce..cae54cf`) touches only tooling and tooling tests. None of it reaches Core, the formatter's line-break or spacing phases, RH3002, or the test helpers.

`scripts/lane-check.sh bug-fix` gives `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `src/Reihitsu.Core/TokenSeparationUtilities.cs`, the class summary (lines 10–13) and the opening of the `WouldMergeIntoOneToken(string, string)` summary (lines 32–35) | FC-031 | – | PR-introduced | The diff rewrote the class summary's first sentence but kept "The C# lexer decides it, so … share one exact answer". The string overload's summary still opens with "The C# lexer decides this: the texts merge when the lexer reads their concatenation as other tokens". Both statements now hold for only part of the decision. Two `..` lex identically together and apart (probe below), so their answer comes from the new token-kind clause, which encodes the parser's composition of touching dots. The method summary says so further down, and the run's decision 7 corrected the same lexer/parser confusion in the specs and test texts. Confined to XML documentation comments: it cannot reach compiled behavior, diagnostics, or rule metadata. | Say that the lexer's tokens decide it, together with the parser's composition of touching dot tokens. Or drop "The C# lexer decides it" from the class summary and let the method summary carry the cause. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| New clause in `WouldMergeIntoOneToken(string, string)`: two texts need a space when the last lexed element of the left text and the first of the right are both `DotToken` | The last element of `Lex(left)` and the first element of `Lex(right)`. These are token texts, so no trivia is at either edge, and the clause cannot fire across whitespace. `Count > 0` guards missing tokens with empty text | `RangeOperatorSpacingRule.TouchesWithADot` (formatter, private): textual `EndsWith(".")` / `StartsWith(".")`, only when one side is a range `..`. `TriviaFreeMinifier.IsLexedApart` (tooling): token count and texts only | **`TouchesWithADot`:** agrees on every parse-valid pair. The only dot-touching pairs that parse are `..`+`..` and `..`+`.5`. Both answer "keep apart" in both owners: the shared one by the new clause, or by the lexer difference for `.5`. A probe of `.`+`.`, `.`+`..`, `..`+`.`, `1.`+`..`, `?`+`.`, `..`+`'.'`, `..`+`"."`, `@"a."`+`..`, `..`+`...` shows the clause fires only where a dot token touches a dot token; none of those pairs is adjacent in parse-valid code. **`IsLexedApart`:** disagrees (`..`+`..`), which is follow-up 1 of `01-skeptic.md` (decision 4) | holds |
| The join separator, `LineBreakTriviaUtilities.CreateJoinSeparator` (code unchanged) | The two tokens of a gap with no trivia: FMT-BREAK-001 refuses a comment or directive first | RH3002 `CreateReplacement`, both sides. It asks the predicate only when both trivia lists are empty | Same predicate and the same no-trivia precondition | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Whether two tokens written together read back as themselves | `rg -n "ParseTokens\(\|EndsWith\(\"\.\"\|StartsWith\(\"\.\"\|IsLexedApart\|TouchesWithADot" src` finds the following. **Shared owner:** `Reihitsu.Core.TokenSeparationUtilities.WouldMergeIntoOneToken`. **Its callers:** `LineBreakTriviaUtilities.CreateJoinSeparator`, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement` (lines 88 and 99), and `ExpressionBodyToBlockConverter` line 100. **Private copies:** `RangeOperatorSpacingRule.TouchesWithADot` and `Reihitsu.Tooling.TriviaFreeMinifier.IsLexedApart`. `ExcludedCodeUtilities` line 119 lexes trivia text for another purpose and is not an owner | More than one owner, already routed by the lead. `TouchesWithADot` has the same answer on every parse-valid input, so it is a cleanup for the deferred register (decision 5). `IsLexedApart` diverges and is a tooling follow-up (decision 4). The diff does not add a third owner. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TokenSeparationUtilitiesTests.WouldMergeReturnsTrueForTwoRangeOperators` | `..`+`..` needs a space | Returns false (as on `main`) | `Assert.IsTrue` on the direct call | adequate |
| `…WouldMergeReturnsTrueForTheOperatorTokensOfARangeInsideARange` | The token overload answers for the tokens the parser builds | Returns false; a fixture with a parse error is ruled out by its second assert | direct call on parsed tokens | adequate |
| `…WouldMergeReturnsTrueForRangeOperatorInFrontOfRealLiteralWithoutIntegerPart` / `…ReturnsFalseForRangeOperatorInFrontOfTokenWithoutDot` (`5`, `x`, `^`) | The right-hand boundary of the dot clause (FC-003) | An over-wide clause returns true for `5`/`x`/`^` | direct call | adequate. The left-hand non-dot boundary (`x`+`..`) has no test of its own, but the clause needs both sides and the existing join and RH3002 tests exercise it |
| `LineBreakTriviaUtilitiesTests.JoinGapsWritesSpaceBetweenTwoRangeOperators` (LF, CRLF), `…RangeOperatorAndRealLiteral…`, `…NoSpaceBetweenRangeOperatorAndIntegerLiteral` | The phase-alone separator is exact | Any other text in `ToFullString()` | `Assert.AreEqual` on the full text | adequate |
| `RangeOperatorJoinTests.WrapBetweenTwoRangeOperatorsIsJoinedWithASpace` (the issue's input) and `…InEachParent` (3 rows), `…RangeOperatorAndRealLiteral…` | Exact pipeline output, idempotent, every phase stable and parsing (FMT-PIPE-021) | Output differs, a second pass changes it, or a phase's output does not parse | `AssertRuleResult`: exact text under LF and CRLF, a second pass, `PhaseStabilityCheck` | adequate (FC-017, FC-033, FC-034) |
| `RangeOperatorJoinTests.BlockComment…`, `EndOfLineComment…`, `Directive…KeepsTheLineBreak(s)` | The join is refused across trivia (FMT-BREAK-001), and the kept line aligns with the element's first token (FMT-INDENT-013) | A join across the comment or directive, or another column | `AssertRuleResult` | adequate as characterization tests; the output is unchanged from `main` |
| `RH3002…SpreadOfRangeTests.FixSeparatesTheRangeFromTheSpreadOperator` (LF, CRLF), `…InEachPosition` (6 rows), `…RealLiteral…`, `…KeepsTheGap…` (2 rows), `…KeepsADirective…` (LF, CRLF) | Exact fix result. The diagnostic stays at `(..5)` | Fix text differs, the diagnostic disappears or moves, or the fixed state gains a compiler error | `VerifyCodeFixWithEndOfLine` / `Verify` (the code-fix testing framework compares the compiler diagnostics of both states and iterates the fix) | adequate |
| `…SpreadOfRangeTests.FixAllCorrectsEveryDiagnostic` (inherited, scenario with 2 diagnostics) | Fix All corrects both pairs in one document (FC-008) | Either pair stays glued or stays unfixed | `BatchCodeFixTestsBase` | adequate |

## Visible output decided (check 10)

- **Formatter outputs.** `a[1.. ..2]`, `a[.. ..]`, `a[1.. ..]`, `a?[1.. ..2]`, `N(1.. ..2)`, and `a[1.. .5]` are decided as follows. FMT-BREAK-015 (unchanged) joins the wrap inside the element. FMT-PIPE-021 (unchanged) forbids `....`. FMT-BREAK-031 writes one space there. FMT-SPACE-040's own examples give `a[1 .. ..2]` → `a[1.. ..2]` and `a[1 .. .5]` → `a[1.. .5]`.
- **Characterization outputs.** These are decided by FMT-BREAK-001 (the join is refused) and FMT-INDENT-013 (the kept line goes to column 18, the element's first token). They are unchanged from `main`.
- **RH3002 results.** `[.. ..5]`, `[1, .. ..5]`, `return [.. ..5];`, `[.. ..]`, `[.. .5]`, and the kept trivia are decided by RH3002-008 together with SHARED-FIX-003. The `.5` case and the kept-trivia cases also follow from RH3002-008's unclarified statement.
- **RH3002 diagnostics.** The positions are unchanged from `main`; the skeptic checked them with `--diagnostics-only`.
- No rule page changes. Nothing is undecided.

## Further evidence

- **Probe.** I ran a temporary console project in `/tmp/audit-rdj/probe` that compiles the head's `TokenSeparationUtilities.cs` against Microsoft.CodeAnalysis.CSharp 5.13.0, then deleted it. It shows:
  - `ParseTokens("..")` gives two `DotToken`s and `"...."` gives four, with no diagnostic on any token, so the lexer alone cannot see the case;
  - `"...5"` gives three dots and `5`, which is why `..`+`.5` already merged on `main`;
  - the predicate's answers are as listed under *Guard scope*.
- **Parents (FC-027).** `scripts/format.sh`, run twice on a fixture in `/tmp/audit-rdj/fx` and since deleted, covered the wrap `1 ..⏎..2` in these places: a tuple element, an array-initializer element, a collection-expression element, a switch-expression arm, a lambda body, an interpolation hole, a named argument, an argument with a wrap on both sides (`1⏎..⏎..2`), `a[^1 ..⏎..^2]`, `a[(1) ..⏎..2]`, and a dictionary-initializer index.
  - Every joined gap reads `.. ..`: `(1.. ..2, 3)`, `N(r: 1.. ..2)`, `N(1.. ..2)`, `a[^1.. ..^2]`, `a[(1).. ..2]`, and `[1.. ..2] = 1`.
  - Every gap that is not joined keeps its line break.
  - The second pass gave `Formatted 0 of 1 file(s)`.
  - No `....` appeared anywhere.
- **FC-016, siblings of RH3002.** No other code fix removes a token that can stand between two `..`. `rg` finds no cast-removal or `checked`-removal fix. `ExpressionBodyToBlockConverter`'s left token is always `return`, so the clause cannot fire there.
- **FC-013 / FC-007.** No analyzer rule reports range-operator spacing: `rg` over `src/Reihitsu.Analyzer/Rules` finds `RangeExpression` and `DotDotToken` only in RH3002 files. So `[.. ..5]` raises no other RH diagnostic in the fixed span.
- **No existing expected value changes.** The clause fires only for dot-touching pairs, and in parse-valid input only `..`+`..` reaches it. Today's output for that pair does not parse. This confirms the skeptic's *Internal choices* item 2 by tracing; the validator's default run checks it mechanically.

## Failure classes dismissed

- FC-001, FC-002: the qualifier "touching" is an explicit condition: the last lexed element and the first lexed element.
- FC-003: both sides are covered (`..`+`5`/`x`/`^` false; `..`+`..` and `..`+`.5` true).
- FC-004, FC-005, FC-019, FC-020, FC-021: the predicate is consulted only for a gap without trivia. FMT-BREAK-001 refuses the join across trivia, and RH3002 requires empty trivia on both sides. Block-comment, end-of-line-comment, and `#if` cells are pinned on both surfaces. A `/** */` comment and `#pragma` reach the same refusal.
- FC-006: the fixed state compiles; the test framework checks it.
- FC-007, FC-008: the Fix All scenario is pinned, and no other RH rule reports in the span.
- FC-009: the action changes the document in every pinned case.
- FC-010, FC-011, FC-012: `AssertRuleResult` checks the second pass and every phase, and my fixture was idempotent. The diff adds no loop.
- FC-013, FC-014: no layout rule covers this gap.
- FC-015: see *Policy ownership* (already routed).
- FC-016: see *Further evidence*.
- FC-017: see *Assertion adequacy*.
- FC-018, FC-036: no rename.
- FC-022: literals that contain dots lex as literal tokens; the probe checked `'.'` and `"."`.
- FC-023, FC-024, FC-025, FC-026, FC-029, FC-045: not a construct, member kind, identifier form, repeated-token re-resolution, key/value layout, or type read that the two-token decision touches.
- FC-027: see *Further evidence*.
- FC-028: the join is one `LineBreakPhase` code path for every entry point. The input does not compile, so no code fix formats it.
- FC-030: no code fix changes the node it formats.
- FC-031: Finding 1.
- FC-032: the merged `main` changes no path the tests or the change reach. The validator runs the default set on the head.
- FC-033, FC-034, FC-035: CRLF is covered, the issue's exact input is the reproduction, and the expected values come from the spec examples.
- FC-037: not text-only.
- FC-038 to FC-043: no unsupported shape is declared and the precheck does not change.
- FC-044: the clause is a cheap token-kind check on the cause the cells share (touching dot tokens), not a case-by-case model of the parser.
- FC-046: the cost is unchanged: one `Lex` per side and one of the concatenation, as before. No walk over nodes is added.

## Architecture findings

_None_ beyond those the skeptic reported and the lead routed (decisions 4 and 5).

## Hints

- `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement` is outside the diff, but the change alters what it does. Its XML summary still gives the cause as "the neighboring tokens would otherwise be read as one token". It now also separates touching dots, as RH3002-008 states since this run. The inaccuracy is older than the run (another pair, a comment start); the run widens it.
- The name `WouldMergeIntoOneToken` describes less of the decision than before: `....` does not merge into one token. Its summaries say "would not read back as", which is accurate. A rename is a cleanup, not a defect.

## Follow-up candidates

_None_ beyond those in `01-skeptic.md`, which `00-lead.md` routes.
