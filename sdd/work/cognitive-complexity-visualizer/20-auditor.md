Role: auditor
Commit: e9b7ab3429070b539ff0e8ea96c2fca0cbab7781
Verdict: findings

## Scope

Full audit of e9b7ab3 against `origin/main` a957f4a (`git ls-remote` gives the same SHA; it is merged). `scripts/lane-check.sh behavior-change`: confirmed. No intended fix, suspected cause, or hoped-for verdict was handed to me; the two open points of the prompt are answered below.

Run, all outside the repository and removed: 137 codes counted by `PlaygroundComplexityCounter`, each once as written and once with the unknown types declared behind it, so "the total differs" is measured and not derived; the page published in Release and driven in headless Chromium; RH2009 alone, built from `main` and from this head, timed over long and deep code.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `PlaygroundUnknownNames.GetUndeclaredType` (line 353, comment and condition); test row `var` of `ComplexityUnknownTypeTests.ValuesThatAreNotOfOneUndeclaredTypeShowTheLine`. Owners: test implementer, then implementer | FC-002, FC-003 | – | same requirement (PLAY-024) | The line about unknown types is missing although the total differs. Where the compiler cannot infer the type of a `var` variable, it gives the variable an error type that is *named* `var`. The method takes every error type with a name for an undeclared type of the code, so two such variables count as values of the same undeclared type `var`, and the operator is excused as one on enum flags. `bool M(Order order) { var (a, b) = order.State; return a & b; }` shows `M: total 0` and no line (counter and browser); with `Order.State` declared as `(bool, bool)`, RH2009 counts 1. PLAY-024 excuses only values of a type the code names; `07-spec-author.md` lists a `var` variable of an unknown value as showing the line. Members below | Do not take the error type the compiler names `var` for an undeclared type, correct the comment ("a type without a name"), and pin the failing members |

Members of the class of #1: how a variable without a written type gets it, times both operands or one.

| Both operands declared by | Page | Project | Line | |
|---|---|---|---|---|
| `var (a, b) = order.State;` | 0 | 1 | missing | fails |
| `(var a, var b) = order.State;` | 0 | 1 | missing | fails |
| `foreach (var (a, b) in new[] { order.State })` | 1 | 2 | missing | fails |
| `order.TryGet("a", out var a); order.TryGet("b", out var b);` | 0 | 1 | missing | fails |
| the same `out var` in one condition, `… && … && a \| b` | 1 | 2 | missing | fails |
| two nested `foreach (var a in order.Rows)`, `a & b` | 3 | 4 | missing | fails |
| the same, `(a ^ b) == true` in an `if` | 6 | 7 | missing | fails |
| one `foreach (var a in order.Rows)`, `a & a` | 1 | 2 | missing | fails |
| `var a = order.IsPaid;`, also `?:`, a `switch` expression, `ref var`, a lambda, a method group | – | +1 | shown | holds |
| `order.IsPaid is var a` | – | +1 | shown | holds |
| a query variable, a lambda parameter, a member of an anonymous type, a tuple element | – | +1 | shown | holds |
| one operand `out var` or `foreach (var …)`, the other a `bool` | – | +1 | shown | holds |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| An operator can become the one of `bool` (`CanBeBoolean`, `IsUnboundBitwiseOperator`) | both operands, through parentheses and nested unbound operators | walker `IsLogicalOperator`, `CollectLogicalOperators` | same tree; the recount runs the walker itself | holds |
| An operator is on values of one undeclared type (`GetUndeclaredType`) | the error type's name, or the receiver's text | PLAY-024, first case | wider: also the name `var` | #1 |
| An operator is compared with a number (`IsPartOfNumericTest`) | parentheses, `~`, unbound `&`, `\|`, `^` upwards | PLAY-024, second case | same boundary; a cast, a call, an index, and a lambda end it | holds |
| A call can become recursion (`CanBeRecursion`, `CreateFittingCall`) | name, then a speculative binding | walker `IsRecursion`, `Normalize` | shares `IsSameMethod`; 55 shapes agree with the declared code; two more show the line where another declaration than mine would change the total, as PLAY-024 says | holds |
| A code has a member to score (`HasMemberToScore`) | the analyzer's own `HasJudgedPart` | RH2009 `OnMember`, `OnInitializer` | same helpers | holds |
| A line of notes starts (`CreateRows`) | line feeds only | `PlaygroundHighlighter.RenderLines` | same; CR and U+2028 inside a comment checked in the browser, offset 0 px | holds |
| The page skips a render while it counts (`Home.ShouldRender`) | count running, counted before, box ticked | `CountComplexity`, both handlers | every path that changes `_complexity` ends in a handler that renders again | holds |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What counts, with which increment, and which token it is for | `CognitiveComplexityWalker` | one owner |
| Which members are judged, by which initializer, the limit, the report | `RH2009…Analyzer`, `MemberBodyUtilities`, `CognitiveComplexityJudgment`, `ConfiguredLimitUtilities` | one owner; the page runs the analyzer |
| What is generated code | the compiler, and `PlaygroundFormatResult` for a marked file | one owner each |
| `bool` and `T?` | `StripNullable`, `IsBooleanOrNullableBoolean` in the walker | one owner in the changed code |
| The implicit usings | `PlaygroundComplexityCounter`; the test's `ComplexityReference` | the second is the test's expectation, right to be separate |
| The arrow keys of the margin | `PlaygroundComplexityMargin`, `index.html` | two places for two jobs (move, keep from scrolling); Blazor cannot do the second for single keys |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ComplexityUnknownTypeTests.ValuesThatAreNotOfOneUndeclaredTypeShowTheLine` | operands that are not of one named type show the line | the line is missing for two `var` variables | `AssertLineInPlainClass` | weaker: its `var` row has one `var` operand, of the kind that holds (#1) |
| the other tests of `ComplexityUnknownTypeTests` | PLAY-024, both sides of each boundary | a line too many or missing | total and exact line | adequate |
| `ComplexityCompilationTests` | the totals are RH2009's | another number than the real analyzer reports at limit 1 | `ComplexityReference` runs the analyzer without the page's callback | adequate |
| `ComplexityNoteTests`, `ComplexityTotalTests`, `ComplexityJudgedCodeTests` | text, line, order, name, colour | exact text of every note with its line of code | `GetNotes` | adequate |
| `ComplexityDownloadTests`, `ComplexityCheckboxTests` | one download, no gap between line and notes, output and notes together | a second request, a rendering with neither | `PlaygroundSite`, `OnMarkupUpdated` | adequate |
| `ComplexityKeyboardTests`, `ComplexityMarginTests` | one stop, the current line, the styles | another current line or tab order | `GetCurrentNotes`, `GetTabOrder` | adequate as far as a test without a browser goes; the rest was measured in `06` and `09` |
| the changed tests in `HomePageTests`, `MessageBoxTests`, `LayoutTests` | the button, the box, and the panes keep their order | the box elsewhere | `AssertBelowFormatButton`, `GetOutputPane` | adequate; no asserted text changed |

**The possible race in `ComplexityPage.Format` (`19-test-implementer.md`) reaches no test.** I read all 19 calls. Each one behind a tick formats a source whose output differs from the one shown, so `WaitForCount` cannot end on the old one. The calls with an output that may already be shown run before the first tick. `FormatAgain` serves the one test with an unchanged input, and its wait is sound: the page skips every rendering between the click and the end of the count.

**Expected visible values** (check 10): each comes from an example or a list of PLAY-016 to PLAY-025, or from an answer in `00-lead.md`. None is undecided.

## Failure classes dismissed

**FC-046, the cost of the changed counting** (left open by `05`): holds, no finding. RH2009 alone, compiled in full, milliseconds, best of 12:

| Code | `main` | head |
|---|---|---|
| 2000 / 4000 / 8000 `if` with a `while` | 22 / 46 / 93 | 22 / 42 / 90 |
| `a & a & …`, 300 / 600 / 1200 | 7 / 20 / 68 | 8 / 21 / 69 |
| `this.N(1).N(1)…`, another method, 300 / 600 / 1200 | 8 / 20 / 59 | 7 / 19 / 60 |
| `this.M(1).M(1)…`, the member itself, 300 / 600 / 1200 | 4 / 8 / 20 | 8 / 20 / 62 |
| the walker's own file | 17 | 16 |

Only the last chain costs more: the walk meets its last call first, so each call in front of it is now bound, where the old code stopped at the first one it met. The cost is exactly what both versions pay for a chain of another method, so no code reaches a new order of growth. 8000 self-calls as statements, 400 nested calls, 400 parentheses, and nested lambdas: as before. No recursion per nesting level was added to the analyzer.

- FC-001, FC-016, FC-023, FC-024, FC-027, FC-039, FC-044, FC-045 — traced; no defect beyond #1. The page reads the compiler's results and binds speculatively instead of modelling them.
- FC-015 — see *Policy ownership*.
- FC-017, FC-034, FC-035 — see *Assertion adequacy*; expected values come from the spec, not from the code.
- FC-031 — comments and summaries describe the new code, except the one named in #1.
- FC-032 — no code changed after the last test runs; the validator runs the set on this tree.
- FC-004 to FC-014, FC-018 to FC-022, FC-025, FC-026, FC-028 to FC-030, FC-033, FC-036, FC-038, FC-040 to FC-043 — nothing is formatted, rewritten, renamed, or declared unsupported.
- FC-037 — the change is not text-only.

Checks without a finding: 1 (every goal of the issue is met; the agreement with RH2009 has the condition of PLAY-022, decision 6), 7, 8, 9, 11 (outside its scope: neither a code fix nor the formatter), 12.

## Architecture findings

_None._

## Hints

- **`PlaygroundUnknownNames` grows faster than quadratically with the operators of one expression that do not bind** (`IsPartOfNumericTest` and `GetUndeclaredType` start again at each operator, and each operator copies the names below it). "Format" in Chromium, unticked and ticked: 50 undeclared flags joined by `|` 0.24 s and 0.47 s; 100: 0.40 s and 1.27 s; 200: 0.59 s and 6.4 s. 100 statements `x = (a & a) & o.X1;`: 0.47 s and 1.8 s, because each different unknown name counts the member again. FC-046 is about the analyzer path, which never runs this code, and nobody writes 200 flags in one expression, so it does not block.
- **`_order.IsPaid & _order.IsOpen` with `_order` from an undeclared base class or the other part of a partial type shows no line; `this._order.IsPaid & this._order.IsOpen` does.** RH2009 counts 1 for both in the project. `08-test-implementer.md` named the case as undecided, and no decision records it. The reason accepted for `Settings.Current.A & Settings.Current.B` (decision 11: the page cannot tell the forms apart) covers it, so the output stands; the lead should add the case to that decision, and it belongs in the final report on differing totals.

## Follow-up candidates

_None_ beyond the one in `00-lead.md`.
