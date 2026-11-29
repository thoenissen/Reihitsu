Role: skeptic
Commit: 9213480
Verdict: proceed

My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the issue itself. The issue's "option A" comment carries the agent footer, so it is agent text, not a maintainer answer (as `00-lead.md` records).

## Premise

The premise is real, and a caller reaches it: the RH3004 code fix, offered on the `delegate` keyword of any `static` anonymous method that has a parameter list and no guard withholding the fix. The code drops `static` because `CreateLambdaExpression` (`src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs:84-92`) puts only `async ` in front of the parameter-list text. That matches RH3004-003 as it stands today, so this is a behavior change, not a bug against an unchanged requirement. The lane is right.

Evidence: I ran `scripts/apply-fix.sh RH3004` on 9213480 over 15 input fixtures, each compiled with `scripts/compile-fixture.sh` (all 15 compile). The fix removed `static` in every case where it was offered, under LF and CRLF alike, with no line-ending drift. The issue's own input:

```csharp
        N(static delegate (int x) { return x + 1; });   // input
        N((int x) => x + 1);                            // today's fix
```

**Severity.** The output compiles and produces the same delegate, so the defect is only that a compiler-checked guarantee is silently lost. The input class is rare: `static` anonymous methods exist only since C# 9, where people write lambdas anyway. The label `bug` overstates it, but that changes nothing about the run.

## Mechanism and candidates

This is a behavior change, so there is no mechanism to state. The candidate set comes from Roslyn's `AnonymousMethodExpressionSyntax.Modifiers`. The parser accepts only `static` and `async` there, and a duplicate does not compile (`static static delegate` gives CS1004, checked with `compile-fixture.sh`). The shapes that compile are therefore:

- no modifier;
- `static`;
- `async`;
- `static async`;
- `async static`.

The formatter already treats `static` on lambdas and on anonymous methods. `LambdaAlignmentContributor` and RH5205 both take `async`, otherwise `(`, as a lambda's anchor (FMT-INDENT-028). The anonymous-method requirement (`sdd/specs/formatter/indentation.md:2643`) aligns a `static` anonymous method's block "past `static`", at `delegate`.

## Breaking inputs

**Failure classes that can reach the change:**

- **FC-006:** modifier order and the language-version gate.
  - `static async`, `async static`, and `static` lambdas compile in every parent listed below. Under C# 8 the input already fails with CS8400 (spec author), so the output needs no newer language version.
- **FC-016:** the sibling shapes are the five modifier shapes above. I searched `src/Reihitsu.Analyzer.CodeFixes` and the structural transforms for other code that rebuilds a lambda or an anonymous method from its parts. RH3004 is the only one. RH3106 rewrites the anonymous method node with `WithParameterList` and keeps its modifiers.
- **FC-027:** parents and nesting; see the matrix below.
- **FC-043:** the precheck question at registration has to be asked about the lambda as built, `static` included, not about a lambda without it.
- **FC-004, FC-019, FC-020, FC-021:** trivia in the gaps that now carry a kept modifier.
- **FC-008:** Fix All with a nested `static` anonymous method inside the block of an outer `static` one. The outer block moves by the width of `static ` as well.
- **FC-034:** the issue's "Done when" names its exact input, an argument `N(static delegate ...)`. The spec's new example `a` is an equals-value clause. The argument shape is change-doc entry 1 and should be tested as written.

**Matrix "Parents of the handled node."** For each cell, I compiled today's fix output with `static` added by hand (all compile) and ran `scripts/format.sh` twice. The expression-body lambdas came out unchanged on both passes. The block bodies moved right by the width of `static `, to align under `(` or under `async`; the formatter does this on the first pass and is stable on the second. Inputs:

| Cell | Input | Existing test |
|---|---|---|
| argument | `N(static delegate (int x) { return x + 1; });` | none found |
| equals-value | `Func<int, int> a = static delegate (int x) { return x + 1; };` | none found (spec example `a`) |
| return | `return static delegate (int x) { return x + 1; };` | none found |
| arrow clause | `Func<int, int> M() => static delegate (int x) { return x + 1; };` | none found |
| assignment | `f = static delegate (int x) { return x + 1; };` | none found |
| conditional, both branches | `b ? static delegate (int x) { return x + 1; } : null` and `b ? null : static delegate ...` | none found |
| switch-expression arm | `0 => static delegate (int x) { return x + 1; },` | none found |
| array initializer, collection expression, object initializer | `new Func<int, int>[] { static delegate ... }`, `[static delegate ...]`, `new H { F = static delegate ... }` | none found |
| `yield return` | `yield return static delegate (int x) { return x + 1; };` | none found |
| parenthesized inside a cast | `((Func<int, int>)(static delegate (int x) { return x + 1; }))(1)` | none found |
| nested, expression path | `static delegate () { return static delegate (int x) { return x + 1; }; }` (today: `() => (int x) => x + 1`, after 4 iterations) | none found |
| nested, block path | `static delegate () { Func<int, int> h = static delegate (int x) { return x + 1; }; }` on lines of its own | none found |
| multi-line form | `N(static delegate (int x)` with the block on the following lines | none found |

A cast or binary operand directly is already withheld (RH3004-005), whatever the modifiers.

**Matrix "Both sides of a removed token" and "Trivia in a gap."** The fix removes `delegate` and keeps `static` (and `async`). I checked the gaps with `apply-fix.sh RH3004`, under LF and CRLF:

| Gap | Trivia | Today |
|---|---|---|
| between `static` and `delegate` | `/* c */` on one line | no fix offered (RH3004-004) |
| between `static` and `delegate` | `// c` at end of line | no fix offered |
| between `static` and `delegate` | `#if DEBUG` / `#else` / `#endif` with disabled text | no fix offered |
| between `static` and `async` | `/* c */` | no fix offered |
| between `async` and `static` | `/* c */` | no fix offered |
| between `static async` and `delegate` | `/* c */` | no fix offered |
| between `static` and `delegate` | line break only, or three spaces | fixed: joined to one space on one line |
| in front of `static` (leading trivia) | `/* lead */` inside an argument | fixed: comment kept in front of the lambda |

The cases where the fix is withheld stay withheld under the change, because RH3004-004 covers everything from the anonymous method's first token through its parameter list. They pin that guard; the test implementer covers at least `static /* c */ delegate` and one of the `static`/`async` gaps. A line break between `static` and `delegate` is joined to one space. The formatter does the same: `static` on one line with `(int x) => x + 1` on the next becomes one line with `scripts/format.sh`, and so does `async` with `static () =>` on the next line. This is consistent with RH3004-006 and SHARED-FIX-007, and nothing in the spec needs to change for it. A `/** */` comment between the modifiers is the same trivia class as `/* */` for RH3004-004. I did not run it.

**Matrix "Tokens that touch once elastic trivia is removed."** The pairs are `static async`, `async static`, and `static (`. Both tokens of each pair are written by the fix. Each cell holds when the result compiles and keeps the separating space. Existing test: none found.

**Matrices "Documentation-comment ownership" and "Picking the last element."** Not applicable. Documentation-comment ownership concerns declarations, and no anonymous method is a declaration. No element of a list is picked by position. The boundary is one modifier versus two, which the cells above already cover.

**RH3004-011 with `static`.** This is the spec's new example (`/* first` … `second */`, column 53). The spec author checked it. Existing test: none found for `static`. The `async` sibling is pinned by the existing RH3004-011 tests.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH3004UseLambdaSyntaxAnalyzer` | Must stay. It reports `static delegate` today: 4 diagnostics on the spec example, and every fixture above was reported |
| Code fix `RH3004UseLambdaSyntaxCodeFixProvider` | Must change (the text of the lambda it builds) |
| Fix All (`DocumentOrderFixAllProvider`) | Must stay. It is covered by the nested cells above |
| Formatter | Not involved. FMT-INDENT-028 and the anonymous-method alignment requirement already handle `static`, pinned by `tests/Reihitsu.Formatter.Test/Regression/Indentation/LambdaModifierAnchorTests.cs` |
| RH5205 (lambda brace alignment) | Must stay. `apply-fix.sh RH5205` on the formatted `static` and `static async` / `async static` block outputs: no diagnostic (LF and CRLF) |
| `Reihitsu.Core` | Not involved |
| Rule page `documentation/rules/RH3004.md` | Must stay. It mentions neither `async` nor `static` |
| Code-fix resources | Must stay (title only) |
| Spec `RH3004.md`, change doc | Changed by the spec author; see Internal choices |

## Refuse option

1. **B, keep dropping `static`.** No production change. It loses a compiler-checked guarantee the author wrote.
2. **Withhold the fix for a `static` anonymous method.** A guard of about one line, the same size as the requested change. It removes a fix that is safe today, and it is a visible change too.
3. **The requested change, A.** About three production lines in the one place that builds the lambda's text. It needs no new type and no new guard.

The input class is rare. Refusing saves nothing against A, so neither refusal is recommended.

Declaring a shape unsupported is not an option here. `static` is not a comment, directive, or layout shape that the precheck could check. No special case exists that it would delete. And no formatter phase or guard in the fix pays a cost for `static`.

An argument for A that the change doc does not state: the formatter already aligns the block of a `static` anonymous method at `delegate`, and under A the lambda's `(` lands in that same column. A block laid out by the formatter therefore keeps its column under A, and moves left by 7 columns under B. Checked with `scripts/format.sh`, then `apply-fix.sh RH3004` (today, B):

```csharp
        Action<int> b = static delegate (int x)
                               {
                                   Console.WriteLine(x);
                               };
```

Today's fix (B):

```csharp
        Action<int> b = (int x) =>
                        {
                            Console.WriteLine(x);
                        };
```

Under A, `static (int x) =>` puts the block at column 31, where it already stands (FMT-INDENT-028; see change-doc entry 2).

## Output questions

None of my own beyond what the change doc already lists. For the lead's batch:

- The question is change-doc entries 1–4, with the `async static` order sub-choice the spec author raised. I agree with keeping the order as written: no Reihitsu rule orders a lambda's modifiers (RH7105 judges member and type declarations only), and the formatter joins both orders without reordering them.
- To show both sides of the boundary in the question, give each order its own input (change-doc entry 3 already does).
- The order answer covers a closed list: the only compiling modifier shapes are the five listed under *Mechanism and candidates*.
- Optionally, add the formatter-laid-out block above as a fourth "before" for entry 2. It shows that A leaves such a block in place while B moves it.

## Internal choices

- **RH3004-006 wording.** "— `async`, or the opening parenthesis of the parameter list, also behind `static`" can be read as attaching "also behind `static`" to the parenthesis only. For `static async`, the anchor is `async` behind `static`. Example `c` and FMT-INDENT-028 decide this, so no output differs. I recommend "`async`, otherwise the opening parenthesis of the parameter list, wherever `static` stands", or leaving it. It is the lead's call.
- **Widening RH3004-003 in place** (spec author's decision 1): agreed. It is one decision, keeping the modifiers, with one reason.
- **Test shape:** cover the issue's exact argument input (FC-034) in addition to the spec example. A four-diagnostic spec example fits the Fix All scenario of `BatchCodeFixTestsBase`.

## Issue goals

The issue is `agent-filed`. I would drop no goal:

- "The maintainer has picked A or B" is served by the output-question batch.
- "RH3004-003 names it" is done; the spec author additionally aligned the wording of RH3004-006, -008, -009, and -011, with no behavior change in -008 and -009 (the span already started at `static`).
- "A code-fix test covers the input above" stays, using the argument shape exactly as written.

## Architecture findings

_None._ The anchor decision is made in two places, the formatter's `LambdaAlignmentContributor` and RH5205, which is the analyzer/formatter relation SHARED-DIAG-010 defines. The two agree on `static` lambdas (checked above), and the run does not change either one.

## Follow-up candidates

_None._
