Role: skeptic
Commit: 71c5ec9
Verdict: output question

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The verdict means: proceed with RH3004-012 for casts and binary operators, with three things settled first:

- one shape question about a sibling operand position the spec misses, the null-forgiving `!`;
- one defect the change would introduce, in user-defined operators, which the lead can settle by withholding the fix;
- one claim in RH3004-012's `Why:` that is false and must be corrected.

All fixtures below were run on 71c5ec9 in `/tmp/skp/*`, which is deleted after this handover. `apply-fix.sh` runs LF and CRLF, and both endings agree everywhere below.

## Premise

The premise is real, and a caller reaches it: the RH3004 code fix in the IDE, on user code that has an anonymous method as a cast or binary operand. The CLI does not reach it, because the formatter does not rewrite anonymous methods.

- Today `RH3004UseLambdaSyntaxCodeFixProvider.RegisterCodeFixesCoreAsync` withholds the fix through `IsOperandOfCastOrBinaryOperator`: `Parent is CastExpressionSyntax or BinaryExpressionSyntax` (provider lines 526–529, 570).
- The spec author's run confirmed `no-fix-offered`, and the intake check confirmed it on 2e9d7af.
- Issue goal 1 (`static`/`async`) already holds (`00-lead.md` decision #1).
- The issue's "Today" lines are stale. They show `(Func<int,int>)(int x) => x + 1`, `() => 1 + h` (CS0019), and `g + () => { }` as today's output. Since RH3004-005, no fix is offered there.

I checked the results of the change across language versions. `scripts/compile-fixture.sh /tmp/skp/lv --lang-version {7.3,9,10}` compiles both files in all three versions:

- original: `delegate () { return 1; } + p`, `p + delegate…`, `delegate () { } + q`, `q ?? delegate () { }`, `(Func<int, int>)delegate (int x) {…}`, `var c2 = delegate () { return 1; } + p`
- result: `(() => 1) + p`, `p + (() => 1)`, `(() => { }) + q`, `q ?? (() => { })`, `(Func<int, int>)((int x) => x + 1)`, `var c2 = (() => 1) + p`

## Mechanism and candidates

_N/A as a bug._ For this behavior change, the class is the set of parents where a lambda does not end where the anonymous method ended. An anonymous method is a primary expression. A lambda reaches as far right as it can, and it does not parse after a cast or an operator. So the defining type is the parent of `AnonymousMethodExpressionSyntax`, and the candidate set comes from every expression type that can hold an expression operand.

`scripts/compile-fixture.sh` on one file per parent (`/tmp/skp/parents`, `/tmp/skp/prefix`, `/tmp/skp/more`) gives:

| Parent of the anonymous method | Compiles with an anonymous method? | Lambda regroups? |
|---|---|---|
| `CastExpressionSyntax` | yes | yes (RH3004-012) |
| `BinaryExpressionSyntax`, left (`+`, `-`) / right (`+`, `-`, `??`) | yes | yes (RH3004-012) |
| `BinaryExpressionSyntax` `??` left, `==` | no — CS0019 | — |
| `BinaryExpressionSyntax` `is`/`as`, `IsPatternExpressionSyntax` | no — CS0837 | — |
| **`PostfixUnaryExpressionSyntax` `!` (null-forgiving)** | **yes** | **yes — not in RH3004-012** |
| `PostfixUnaryExpressionSyntax` `++`/`--`, `PrefixUnaryExpressionSyntax` `++`/`--` | no — CS1059 | — |
| `PrefixUnaryExpressionSyntax` `-` `+` `~` `!` | no — CS0023 | — |
| `PrefixUnaryExpressionSyntax` `^`, `RangeExpressionSyntax` either side | no — CS1660 | — |
| `MemberAccessExpressionSyntax`, `ConditionalAccessExpressionSyntax` | no — CS0023 | — |
| `InvocationExpressionSyntax` | no — CS0149 | — |
| `ElementAccessExpressionSyntax` | no — CS0021 | — |
| `SwitchExpressionSyntax` governing expression | no — CS8117 | — |
| `WithExpressionSyntax` | no — CS8857 | — |
| `AwaitExpressionSyntax` / `ThrowExpression`/statement | no — CS4001 / CS1660 | — |
| spread element `[.. x]` | no — CS0446 | — |
| `ConditionalExpressionSyntax` branches, `AssignmentExpressionSyntax` value, `ParenthesizedExpressionSyntax`, `ArgumentSyntax`, switch-expression arm, query `let`/`select … into` | yes | no — today's fix result compiles (`apply-fix.sh`, `/tmp/skp/other`) |

The null-forgiving `!` is the one compiling parent outside RH3004-012 where the lambda regroups. Today's fix there, `apply-fix.sh RH3004 /tmp/skp/bang`, reports `fixed` under LF and CRLF:

```csharp
#nullable enable
using System;

class C
{
    void M(string? s)
    {
        Func<string> f = delegate () { return s; }!;
        Action a = delegate () { }!;
    }
}
```

gives

```csharp
        Func<string> f = () => s!;
        Action a = () =>
                   {
                   }!;
```

With an expression body, the `!` moves from the operand into the body. A `dotnet build` with `<Nullable>enable</Nullable>` (`/tmp/skp/nullproj`) shows the effect:

- `delegate () { return s; }!` reports CS8603 (possible null reference return).
- `() => s!` reports nothing: the fix silences a real nullability warning.
- `(() => s)!` reports CS8603, like the original.

This is no SHARED-FIX-003 violation, because warnings are not among its conditions. But it falsifies the last sentence of RH3004-012's `Why:`: "Where the parent is not a cast or a binary expression, the lambda already ends where the anonymous method ended." The block-body variant builds without a warning either way. The case is rare: it needs C# 10 natural types and a `!` written behind an anonymous method. See Output questions 1.

## Breaking inputs

These failure classes reach the change:

| Class | Why it reaches the change |
|---|---|
| FC-006 | user-defined operators, overload selection, language versions |
| FC-016, FC-027 | parents, nesting, multi-line form |
| FC-004, FC-019, FC-021 | trivia around the added pair |
| FC-007 | a fix result still reported by another rule |
| FC-008 | Fix All with two operands in one expression, and nested operands |
| FC-009, FC-043 | the fix asks `FindUnsupportedSyntax` about a node other than the one the formatter receives |
| FC-030 | the fix formats more than the new code, such as the cast or the operator |
| FC-031 | the summary of `IsOperandOfCastOrBinaryOperator` and of the registration |
| FC-017 | CRLF |

These matrices apply: *Parents of the handled node*, *Trivia in a gap* (for the gaps on both sides of the operand), and *Tokens that touch once elastic trivia is removed* (the pair is punctuation, so no cell pastes tokens; one cell stays as a check).

### In-scope defect the change would introduce — user-defined operator with an expression-tree candidate

A lambda converts to `Expression<…>`, and an anonymous method does not. When a binary operator is user-defined and one candidate takes an expression tree, the rewrite changes the result of operator resolution.

A `dotnet run` of `/tmp/skp/runproj` with `operator +(D, Delegate)` and `operator +(D, Expression<Func<int>>)`:

```csharp
d + delegate () { return 1; }   // binds operator +(D, Delegate)       — prints "Delegate"
d + (() => 1)                   // binds operator +(D, Expression<…>) — prints "Expression"
```

That is a silent change at run time. With candidates `(E, Func<int>)` and `(E, Expression<Func<int>>)`, `d + (() => 1)` fails with CS9342, "Operator resolution is ambiguous" (`compile-fixture.sh /tmp/skp/ovl`, `OpCast.cs`). The original `d + delegate () { return 1; }` compiles.

Both outputs violate SHARED-FIX-003. Today RH3004-005 withholds the fix there, so this input is safe only because it is not fixed. The class:

| Axis | Members |
|---|---|
| Operator | user-defined binary operator with an expression-tree candidate (fails: rebinding or CS9342) |
| | built-in delegate `+`, `-`, `??` (holds: no expression-tree candidate) |
| | cast (holds: no overload resolution; `(Expression<Func<int>>)delegate () { return 1; }` does not compile, CS1946 (`compile-fixture.sh`), so no caller reaches it) |
| Outcome | another candidate at run time; ambiguity error |

Overloads of user-defined operators that take expression trees are rare. See Refuse option. The same cause in argument positions is older than this run (see Follow-up candidates).

### Candidate inputs

Each candidate lists the test that pins it, following `coverage-first.md`.

| # | Input (shape) | Expected | Existing test |
|---|---|---|---|
| 1 | cast operand, expression body; `static`; block body | spec RH3004-012 examples | `CastOperandIsReportedWithoutACodeFix` pins the old withholding; replace it |
| 2 | cast operand with `async` block body: `(Func<Task>)async delegate () { await Task.Yield(); }`, `(Func<Task<int>>)static async delegate () { return 1; }` | block under `async` (FMT-INDENT-028), inside the pair | none found |
| 3 | binary left/right/middle, `??` right, expression and block body | spec examples | the RH3004-005 tests at lines 735–877 pin withholding; replace them |
| 4 | operand and operator on separate lines, both ways: `delegate () { }⏎ + q` and `q⏎ + delegate () { Console.WriteLine(1); }` | pair closes behind `}`; the operator line stays | none found |
| 5 | multi-line anonymous method already spread over lines, as a right operand | lambda laid out as RH3004-006 | none found |
| 6 | Fix All: `q + delegate () { } + delegate () { }` | both get a pair | `FixAllLeavesABinaryOperandReported` pins the old result; rewrite it |
| 7 | nesting: an operand inside an operand's expression body, `(Func<Func<int>>)delegate () { return delegate () { return 1; } + p; }`; an operand inside an operand's block body, `delegate () { var x = delegate () { } + q; } + q` | every level gets its pair | none found |
| 8 | leading trivia: `/* c */`, `/** c */`, `#if`…`#endif` (with disabled text), `#pragma` between a cast's `)` or a binary operator and `delegate`, on the same line and on a line of its own | trivia stays in front of `(`, or the fix is withheld (SHARED-FIX-003/SHARED-FIX-010); whole-document formatting refuses the binary-right and cast cells (FMT-UNSUP-011, FMT-UNSUP-017), but the fix only keeps a shape the input already had | none found |
| 9 | trailing trivia: `/* c */` (spec), `/** c */`, end-of-line `// c` behind a left operand before a `+` on the next line | trivia stays behind `)` | none found except the spec's `/* c */` example |
| 10 | no trivia on either side: `q+delegate () { }`, `(Action)delegate () { }` | `q+(() =>`…, `(Action)(() =>`…; operator and cast spacing as written (FC-030) | none found |
| 11 | user-defined operator with an expression-tree candidate (above) | no fix (refuse option) | none found |
| 12 | other side: parenthesized operand, compound-assignment value, conditional branch | no pair | `ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed` and `ConditionalBranchIsFixed` pin it; retag them RH3004-003/RH3004-012 |
| 13 | other side: argument | no pair | many argument tests (`G({|RH3004:delegate|} …)`, lines 1619–1935) pin it |
| 14 | null-forgiving `!` operand | per Output questions 1 | none found |
| 15 | CRLF of items 1–7 | same output | `apply-fix.sh` showed parity on the parenthesized simulations |

For the parenthesized simulations, today's fix ran on the same anonymous methods with the parentheses written by hand and the trivia outside. `apply-fix.sh RH3004 /tmp/skp/sim` reports `fixed` for all, with no invalid-result. For items 2, 4, 6–9 it gives:

```csharp
        var a = (Func<Task>)(async () =>
                             {
                                 await Task.Yield();
                             });
        var b = (Func<Task<int>>)(static async () => 1);
        var e = (() =>
                 {
                 })
                + q;
        var f = q
                + (() =>
                   {
                       Console.WriteLine(1);
                   });
        var h = (() =>
                 {
                 }) // c
                + q;
        var i = q + (() =>
                     {
                     }) + (() =>
                           {
                           });
        Func<Func<int>> b = (Func<Func<int>>)(() => (() => 1) + p);
```

These are evidence that such outputs are reachable, not expected values (FC-035). The test implementer derives expected values from the spec. For these outputs together with the spec author's (`SimOut.cs` plus `/tmp/rh3004ex/out`):

- `scripts/format.sh` changes nothing except the final newline, and a second pass is stable.
- `apply-fix.sh --diagnostics-only` reports 0 diagnostics for RH3002, RH3006, RH3106, RH3107, RH5020, RH5035, RH5039, RH5101, RH5105, RH5106, RH5108, RH5109, RH5203, RH5205, RH5417, RH6001, RH6006. Those are every rule whose page mentions parentheses (FC-007, FC-013).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH3004UseLambdaSyntaxAnalyzer` | must stay — reporting is unchanged |
| Code fix `RH3004UseLambdaSyntaxCodeFixProvider` | must change — registration and rewrite; the summary of `IsOperandOfCastOrBinaryOperator` and of the guard (FC-031) |
| Fix All (`DocumentOrderFixAllProvider`) | must stay — provider unchanged; its result changes (item 6) |
| Formatter / `ReihitsuFormatter` entry points | not involved — whole-document output of every result above is unchanged; the fix reaches it through `FormatNodeInDocumentAsync` as before |
| `Reihitsu.Core` | not involved — no helper decides "a lambda needs parentheses here" (`rg` for parenthes/precedence helpers found only `GetOnlyMemberExpressionBodyRewriteUtilities.RequiresThrowExpressionParentheses`, an unrelated decision) |
| Rule doc `documentation/rules/RH3004.md` | must stay — it says nothing about operands |
| Spec `sdd/specs/analyzer/RH3004.md` | must change — the false sentence in RH3004-012's `Why:` (above); the user-defined-operator withholding once the lead decides it; the answer to Output questions 1 |
| Tests | must change — the 10 `RH3004-005` tags, `FixAllLeavesABinaryOperandReported` |

Question 10: the change adds no entry-point prediction. The block's column belongs to the indentation phase (FMT-INDENT-028). Today `MoveStatementsAsync` reads the formatted closing brace's column instead of computing it, and the spec requires no column measured from the added `(`. FC-043 risk: the fix asks `FindUnsupportedSyntax(CreateLambdaExpression(...))`, the lambda with the anonymous method's trivia. Whatever node the formatter receives after the change must get the same answer (item 8).

## Refuse option

- **Withhold, as today (RH3004-005, the issue's own alternative).** It costs 0 production lines. The requested change is also small: the existing parent check becomes a wrap, with no new type and no new mechanism, plus updates to the 10 tests. The input class is not rare in legacy code, for example `Invoke((Action)delegate () { … })` and `(EventHandler)delegate (object s, EventArgs e) { … }` casts. So refusing has a real cost, and the change is cheap. I recommend the change.
- **Withhold for the user-defined-operator member (item 11).** This is rare and puts nothing in question: today's output, no fix, stays. Refuse it by its cause, the operator being user-defined, rather than by the cells "`Delegate`/`Expression` overloads" (`findings.md`). A check that reads the operator symbol the compiler bound is reading a computed result. Modeling overload resolution is not (FC-044). The lead decides the shape of the check.
- **Narrower option: parenthesize only cast operands**, which are the common legacy form, and keep withholding binary operands. That would also avoid item 11 with no further check. But it keeps two outcomes for one cause, and it gives up the binary operands, which the rewrite handles safely.
- **Declare a shape unsupported: not an option.** The change deletes no special case. It removes a withholding and adds none to any phase, and a shape that deletes nothing is not declared (`sdd/policy.md`).

## Output questions

**1 · `shape` · RH3004 · Use lambda syntax — anonymous method followed by the null-forgiving `!`**

Input:
```csharp
#nullable enable
using System;

class C
{
    void M(string? s)
    {
        Func<string> f = delegate () { return s; }!;
        Action a = delegate () { }!;
    }
}
```

Before (`main`): the fix is offered and writes
```csharp
        Func<string> f = () => s!;
        Action a = () =>
                   {
                   }!;
```
The `!` moves from the delegate onto `s`, and the compiler's "possible null reference return" warning for `return s` disappears.

After, A (recommended) — the pair, as for a cast or binary operand:
```csharp
        Func<string> f = (() => s)!;
        Action a = (() =>
                    {
                    })!;
```

After, B — as today: `() => s!` and `() => { }!`.

After, C — no fix offered; both diagnostics stay.

Why A: the lambda then ends where the anonymous method ended, so the `!` keeps applying to the same expression and the warning stays. This is the same reason the cast and binary-operand cases rest on.

The neighbouring shapes on each side of the boundary:

- Inside: a cast or binary operand gets the pair. These are the spec's RH3004-012 examples.
- Outside: `b ? delegate () { return 1; } : p` gives `b ? () => 1 : p`, and `N(delegate () { })` gives `N(() => { … })`. Neither gets a pair.

The list of "pair" parents under A is complete as enumerated above: cast, binary operator, null-forgiving `!`. No other parent where an anonymous method compiles makes the lambda regroup.

The lead's note: C alone is a rare-class withholding the lead may decide. Whatever the answer, the false `Why:` sentence must go.

## Internal choices

- **Where the user-defined-operator refusal is stated:** as a withholding clause in RH3004-012, or as its own requirement. Both read the same. I recommend a clause in RH3004-012, because the clause belongs to the position RH3004-012 introduces.
- **Tags of the other-side tests** (`ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed`, `ConditionalBranchIsFixed`): retag them RH3004-012 alongside RH3004-003. They already pin the "no pair" side, so no new test is needed for those cells.

## Issue goals

- "The fix keeps `static` (and `async`)": already holds and is pinned. It is dropped by the lead (decision #1). No visible change.
- "Wrap the lambda in parentheses instead of withholding": keep it, narrowed by the user-defined-operator withholding (item 11). That withholding keeps today's output, so nothing visible is in question.
- The "Today:" outputs in the issue's example are stale (see Premise). The PR states it. No visible change.
- "RH3004-003 is widened accordingly": a prescribed solution. The spec author's retire-and-add of RH3004-012 serves the same purpose. This is internal.

## Architecture findings

_None._ The parent check has one owner, `IsOperandOfCastOrBinaryOperator`. The missed `!` parent is a gap in the enumeration by cells, not two components sharing a decision.

## Follow-up candidates

1. **RH3004's fix changes overload resolution in argument positions** (pre-existing, outside the run's issue, the same cause as item 11). The overload set `N(Func<int>)` + `N(Expression<Func<int>>)` gives `N(delegate () { return 1; })`, and the fix writes `N(() => 1)`:
   - `apply-fix.sh RH3004 /tmp/skp/ovl`, `Arg.cs`: `invalid-result` under LF and CRLF, a compile error the code did not have.
   - With `N(Delegate)` + `N(Expression<Func<int>>)`, the fix writes `N(() => 1)` and reports `fixed`. A `dotnet run` shows the call moves from the `Delegate` overload to the `Expression` overload: a run-time change.
   - This violates SHARED-FIX-003. The class is rare: overloads that differ only by delegate versus expression tree. Constructor and indexer arguments are likely members too, not run.
   - The issue to file: withhold the fix where a lambda's conversion to an expression tree changes the bound candidate, refused by reading the bound symbol rather than modeling it (FC-044).
