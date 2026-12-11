Role: skeptic
Commit: 7a0d7a7
Verdict: output question

The change is sound and should go ahead on the maintainer's batch-1 answers. One case inside the answered positions changes what the compiler calls when the pair goes, so it is an output question (below). The spec text needs two internal repairs (RH3002-014's follow, the `with(...)` sibling of RH3002-013). Five existing tests assert outputs the new spec changes. My prompt carried no intended fix, suspected cause, or hoped-for verdict.

All fixtures were under `/tmp/sk2076` and have been deleted. `compile-fixture` = `scripts/compile-fixture.sh`, `diag` = `scripts/apply-fix.sh --diagnostics-only RH3002`, both run at 7a0d7a7, where the analyzer equals `main`.

## Premise

- **Real, and reached.** The callers are the analyzer on any user document (IDE or build) and RH3002's own code fix and Fix All. The intake check (`00-lead.md`) and spec author 01 ran `diag`: none of the new positions is reported on `main`. The positions exist in compiling code. The spec author compiled every input and output form, and I recompiled the ones I use below.
- **The issue's claims, checked.** "Today's output: none reported" holds. Its example `(r) with { }` does not compile (it is a cast reading, as the lead found). The maintainer already replaced its "primary forms everywhere" proposal (1A) and its "`(a)++` stays" proposal (6B).
- **The parse check already applies to every new position.** The analyzer re-parses each candidate pair after removing it, together with the reported pairs inside it (`ParsesAsWrittenWithoutParentheses` → `Reihitsu.Core/RewriteParseUtilities.ParsesAsWritten`), whatever its position. A removal that changes the parse is therefore never reported. That is how `main` decides the `with(...)` receiver case below. A removal that keeps the parse but changes the meaning is not caught. That is the case of the output question.

## Mechanism and candidates

_N/A_ (behavior change). The dispatch that decides a position is two parent switches in `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`: `IsWholeExpressionPosition` and `IsOperandOrReceiverPosition`. The new parents, from the Roslyn syntax types, are:

- **Whole expression (RH3002-001):**
  - `UsingStatementSyntax.Expression`
  - `CheckedExpressionSyntax.Expression`
  - `FromClauseSyntax.Expression`
  - `JoinClauseSyntax.InExpression`, `LeftExpression`, `RightExpression`
  - `LetClauseSyntax.Expression`
  - `WhereClauseSyntax.Condition`
  - `OrderingSyntax.Expression`
  - `SelectClauseSyntax.Expression`
  - `GroupClauseSyntax.GroupExpression` and `ByExpression`
  - `ExpressionElementSyntax`
  - `SpreadElementSyntax`
  - `ArrayRankSpecifierSyntax.Sizes`, in `new` and `stackalloc`
  - `GotoStatementSyntax` of kind `GotoCaseStatement`
  - `AnonymousObjectMemberDeclaratorSyntax` with `NameEquals`
- **Operand (RH3002-002):**
  - `ConditionalExpressionSyntax.Condition` only
  - `PrefixUnaryExpressionSyntax` of kind `AddressOfExpression`, `PointerIndirectionExpression`, or `IndexExpression`
  - `PostfixUnaryExpressionSyntax` of kind `PostIncrement`, `PostDecrement`, or `SuppressNullableWarning`
  - `RangeExpressionSyntax.LeftOperand` and `RightOperand`
  - `SwitchExpressionSyntax.GoverningExpression`
  - `WithExpressionSyntax.Expression`
- **Same parents, other children, which stay out:**
  - `WhenTrue` and `WhenFalse` of `?:`
  - a `goto` label and `goto default`
  - the declaration form of `using`
  - the initializer of `with`
  - an anonymous member without a name, which does not compile (CS0746)

## Breaking inputs

**Failure classes that reach the change:**
- FC-006: meaning or compilation changes.
- FC-016 and FC-027: sibling shapes, parents, and nesting.
- FC-003: both sides of each boundary.
- FC-007 and FC-008: Fix All over several pairs and passes.
- FC-046: cost.
- FC-004, FC-019, and FC-021, through the *Both sides of a removed token* matrix. RH3002-008 and RH3002-009 are unchanged, so these cells hold through the shared fix.

FC-013 and FC-014 do not apply: RH3002 is not a layout rule, and no formatter phase removes or adds parentheses.

**Defect classes found.** Each class is enumerated and every member settled.

1. **A removal that keeps the parse but changes the query translation (semantic; the parse check does not catch it).**
   - Axis: the clause whose expression is the range variable itself.
   - `select (x)`: fails. With another clause in front, `x` alone is a degenerate select and the compiler drops the `Select` call; `(x)` keeps it.
     - Q1 `from x in q where x > 0 select x` compiles against a source whose `Where` returns a type without `Select`.
     - Q2, the same query with `select (x)`, gives CS1936 "'Select' not found".
     - S2 `return (from x in q where x > 0 select (x)).Count;` compiles (`Select` returns a type with `Count`). S2After `... select x).Count` gives CS1061 (`W` has no `Count`).
   - `group (x) by k`: fails. `group x by k` calls `GroupBy(k)`, and `group (x) by k` calls `GroupBy(k, x => x)`.
     - Q3 `from x in q group x by x % 2` compiles against a single-argument `GroupBy`, and Q4 `group (x) by` gives CS1501.
     - G2 `return from x in q group (x) by x % 2;` compiles against a `GroupBy` with two parameters only. G2After `group x by` gives CS7036.
   - Holds: every other query position (`from`/`join` `in`, `let`, `where`, `orderby`, `on`/`equals`, `by`, and `select`/`group` of any other content) has no identity special case in the language's translation.
   - Holds as written: `from x in xs select (x)` with no other clause. `Select` is called either way.
   - With `System.Linq` the results are the same either way. The break needs a custom query pattern. This is the **output question** below.
2. **Removal turns an element into a `with(...)` element (parse; the spec does not name it).** At the language version the tooling uses, an element starting `with (` is a collection-expression `with` element. This holds even when a method named `with` is in scope:
   - W3 `List<int> b = [with(5)];` compiles with no method `with`.
   - W5 `int[] e = [with(5)];` gives CS9355 with a method `with` in scope.
   - W4 `[1, with(5)]` gives CS9354.

   `[(with(5))]` compiles and calls the method: a list holding 5. `[with(5)]` is an empty list with capacity 5. Axis: the pair whose `(` is the element's first token, around primary content starting `with (`:
   - the element itself (RH3002-001, new): fails;
   - a receiver `[(with(5)).ToString()]` (existing position): fails;
   - a left binary operand `[(with(5)) + 1]` (existing): fails;
   - a postfix operand, a `?:` condition, a left range operand, and the expression in front of `switch`/`with` (all new): same token cause, fail.

   On `main`, `diag` over
   ```csharp
   static int with(int x) => x;
   void M(bool c)
   {
       List<string> a = [(with(5)).ToString()];
       List<int> b = [(with(5)) + 1];
       List<string> d = [(c).ToString()];
   }
   ```
   reports only `(c)` at (11,27)-(11,30), LF and CRLF. So the parse check keeps the `with` pairs, and RH3002-002 as written says to report them. That is a pre-existing gap between spec and code, which the new positions widen. The output stays as on `main` (not reported). Rare: it takes a lowercase method or delegate named `with`.
3. **RH3002-014's text against its own example (wording; same output).**
   - The text follows the content "as RH3002-005 follows it". RH3002-005's follow stops at a conditional and at an assignment as terminal kinds, and it does not enter a lambda body.
   - Example `q3 = ... select (c ? xs : from b in ys select b) into g ...` is kept, which the text does not give.
   - Members whose removal lets the inner query take the `into`. Each "before" form compiles (I0, L0), and the after forms are:
     - conditional false branch (I3): CS0411;
     - assignment right side `select (q = from b in ys select b) into g` (I5): CS0411;
     - `??` right operand (I8): CS0411;
     - concatenation `"x" + from …` (L10): CS1061;
     - lambda body `select (f = x => from b in ys select b) into g select g` (L9): compiles with another meaning, because the continuation moves into the lambda.
   - Unreachable members: a cast in front of `from`, `(IEnumerable<int>)from …`, does not parse (CS1073, CS0119); `await`, `throw`, a prefix operator, a range, or a pattern in front of a query does not compile.
   - The parse check keeps all of these. The output equals `main` (not reported).
4. **The cast-reading pair of two pairs, now in new positions (decided by RH3002-002 and RH3002-004; no change doc entry).**
   - `((_t)._v) with { P = 1 }` and `((_t)._s)!.Length`: removing the outer pair leaves `(_t)._v with` / `(_t)._s!`, which parse as written. Removing the inner pair leaves the cast reading `(_t._v) with`.
   - Under RH3002-004 ("the pair that keeps the parser's reading stays, the other is reported"), pass 1 reports the outer pair and pass 2 the inner one. The fixes end in `_t._v with { P = 1 }` and `_t._s!.Length`.
   - Every stage compiles (Chain, ChainAfter1, ChainAfter2).
   - `diag` on `main`: Chain has no diagnostic on lines 9 and 14 (only line 19's inner pair of `((this._s))!` is reported). ChainAfter1 reports `(_t)` at (9,16)-(9,20) and (14,16)-(14,20).

**Cost (FC-046), pre-existing, now reachable through new list shapes.** `diag` over one statement `M((a), (a), …)` with N reported argument pairs took 10.4 s for N = 1 001 and 471.8 s for N = 8 001 (LF and CRLF, including start-up). Eight times the pairs took about 45 times as long. The new positions give the same shape in a collection expression, `[(a), (a), …]`, and in an anonymous object or a query.

**Candidate inputs for the test implementer** (coverage per `coverage-first.md`):

| Input | Existing test that pins it |
|---|---|
| Every new parent above, reported, with the fix result (both spec example blocks) | none found |
| The same-parent boundaries: `c ? (a) : (a)`, `{ (a) }`, `$"{(a)}"`, `case (1):`, `ref (a)` (unspecified, not asserted) | RH3002-001 negative example tests exist for interpolation, branches, and initializer elements |
| Primary versus other content in each operator position (`(a > 0) ?`, `^(a + 1)`, `(a + 1)..`, `(^1)..`, `(a + b) switch`, `(r!) with`, `(s?.Length)!`) | none found for the new positions |
| `((r)) with { }`, `((s))!.Length`, `((_s))!` stay | `ParenthesesAroundWithExpressionReceiverAreNotReported`, `ParenthesesAroundSuppressedReceiverAreNotReported`, `ParenthesesAroundSuppressedIdentifierAreNotReported`; they must still pass |
| `(((_s)))!.Length` reports only the innermost pair; `(((_i, _i)))!` and `(((_i), _i))!` stay | `TripleParenthesesAroundSuppressedReceiverKeepTwoPairs`, `ParenthesesAroundTupleOfNamesBeforeSuppressionAreNotReported`, `InnerParenthesesInsideSuppressedTupleAreNotReported`; they must still pass |
| Class 4: `((_t)._v) with`, `((_t)._s)!` | `InnerParenthesesInsideWithExpressionReceiverChainAreNotReported`, `InnerParenthesesInsideSuppressedReceiverChainAreNotReported`: **expected values change** (outer pair, then inner; two Fix All iterations) |
| `((this._s))!.Length` reports both pairs, giving `this._s!.Length` | `NestedParenthesesAroundThisMemberBeforeSuppressionAreReportedAndFixed`: **changes** (today one diagnostic, fixed `(this._s)!.Length`) |
| `from x in ((_seq)) select x` reports both pairs, giving `from x in _seq select x` | `NestedParenthesesBeforeQueryKeywordAreReportedAndFixed` (ReceiverTests): **changes** |
| `((_i)) switch { … }` reports both pairs, giving `_i switch` | `NestedParenthesesBeforeSwitchExpressionAreReportedAndFixed`: **changes** |
| Nested pairs in a new position: `checked(((a)))`; `((a + b)) switch` keeps the outer pair (RH3002-006) | none found |
| RH3002-013 and RH3002-014 examples; class 2 (`with(...)` element and its receiver/operand siblings); class 3 members q3, q5, q8, and the lambda (stay) | none found; `with(...)` needs a test compilation at a language version with collection-expression arguments |
| Class 1 after the answer: `select (x)` with a `where` in front, `group (x) by k`, and their neighbours `select (x + 1)`, `select (x.P)` (reported either way) | none found |
| Token joins of the fix in the new positions: `select(x)into g`, `where(c)select`, `goto case(2)`, `(a)switch`, `orderby(x)descending`, `on(x)equals(y)` | `ThrowExpressionWithoutSpaceAfterParenthesesKeepsTheTokensSeparate` pins the shared spacing for `(exception)into`; at least one new-position cell for a keyword on each side |
| A comment or directive inside a pair in a new position (fix withheld, RH3002-009) | the RH3002-009 and RH3002-010 tests pin the shared rule; one new-position cell |
| Cost cells: many reported pairs in one collection expression; deep nesting of a new position (`checked((checked((…))))`, `[([([(a)])])]`, nested `from … in (from … in (…))`) | `RH3002…AnalysisCostTests` covers argument lists, initializers, tuples, and lambdas, not these shapes |
| `&(a)`, `*(p)`, and `&(N)` with a method group `N` (function pointer) | none; needs unsafe allowed; `&(N)` not settled (compile-fixture cannot enable `/unsafe`) |
| Query contextual keywords after an `is`/`as` type in a new position: `where (o is int?) select`, `orderby (o is string) descending` | none; settled as holding: the unparenthesized forms compile (N1, N2, N3, P1), and `orderby o is string descending descending` fails (D1), so `descending` is read as the direction, not as a designation |

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH3002…Analyzer` | must change (new parents) |
| Code fix and Fix All | must stay (RH3002-008, RH3002-009); class 4 converges in two Fix All iterations |
| `Reihitsu.Core` (`RewriteParseUtilities`) | must stay; it already decides classes 2 and 3 and the RH3002-013 and RH3002-014 shapes |
| Formatter, CLI | not involved |
| Rule page `documentation/rules/RH3002.md` | must stay (it describes the rule generally) |
| Spec `RH3002.md` and the change doc | must change further: RH3002-014 follow wording, class 2, and class 4 added to *Visible output changes*; the output question's answer |
| Existing RH3002 tests | the five named above change; the rest stay |
| Self-hosting scan | must stay green; the RH3002 row may find pairs in new positions in the repository's own source (not checked: the analyzer is not built yet) |

## Refuse option

- **Refusing the issue:** leave every new position unreported. The maintainer's answers 1A to 6B reject this.
- **Cost of the requested change:** new parent cases in the two position switches, small (no new type, no new mechanism). Classes 2 and 3 and the RH3002-013 and RH3002-014 shapes cost no new decision: the existing parse check already refuses them, as the `with(...)` receiver run on `main` shows. Stating them again as guards would make a second owner of a decision the parse check already owns.
- **Refusing class 1** (the output question, option B): keep a pair whose content, through the pairs inside it, is a bare name, as the expression of `select` or the grouped element of `group`. This is a cheap syntactic check on the cause. It also keeps cases that are not degenerate, such as `select (y)` with an outer `y`, or a query with no other clause. Modelling exactly when the compiler drops the identity call would be FC-044. `select (x)` is seldom written.
- **Declaring a shape unsupported:** not an option. No formatter phase or formatting code fix is involved, so no special case would be deleted.
- **Other simpler options:** _None._

## Output questions

**1 · RH3002 · Statement must not use unnecessary parentheses — the range variable alone in `select` or `group`** (shape)

Input:
```csharp
using System.Linq;

class C
{
    void M(int[] xs)
    {
        var a = from x in xs where x > 0 select (x);
        var b = from x in xs group (x) by x % 2;
        var c = from x in xs where x > 0 select (x + 1);
    }
}
```

Before (`main`): not reported.

After, A: all three pairs are reported, and the fix gives:
```csharp
        var a = from x in xs where x > 0 select x;
        var b = from x in xs group x by x % 2;
        var c = from x in xs where x > 0 select x + 1;
```

After, B (recommended): `(x)` in `a` and `b` stays. `(x + 1)` in `c` is reported, and the fix gives:
```csharp
        var a = from x in xs where x > 0 select (x);
        var b = from x in xs group (x) by x % 2;
        var c = from x in xs where x > 0 select x + 1;
```

Both sides of the boundary under B: `select (x.Name)` and `select (x + 1)` are reported. `select (x)` with no clause in front, and `select (y)` for any other bare name, also stay. The list "a bare name in `select`, the grouped element of `group`" is complete.

Why B: without the pair the compiler skips the `Select` call or calls a different `GroupBy`, so for a query source with its own query methods the fixed code means something else or no longer compiles. `System.Linq` gives the same results either way.

## Internal choices

- **Class 2** (`with(...)`): extend RH3002-013 by its cause. A pair stays when its removal would make a collection-expression element start with `..` (today's rule) or with `with` followed by `(`. This covers the element itself and every receiver or operand pair whose `(` is the element's first token. Recommended as a case the answered pattern covers: decision 1's reason (a pair whose removal changes meaning is not redundant) gives exactly one output, which equals `main`. Alternative: add a "collection-expression `with` element" reading to RH3002-004's list of readings. That works too, but RH3002-013 already holds the element-kind cause.
- **Class 3:** reword RH3002-014's follow to go through a conditional's false branch, an assignment's right side, and a lambda's expression body as well, besides what RH3002-005 follows. Wording only. The example q3 and the requirement's `Why` already give this output.
- **Class 4:** add the two receiver-chain cases (`with` and `!`) to the change doc's *Visible output changes*, with their two-pass result. The output follows from answers 5A and 6B and the unchanged RH3002-004. Recommended, so that the auditor finds the changed expected values decided.
- **Language version:** class 2 depends on the language version (`[with(5)]` is an invocation before collection-expression arguments). The parse check re-parses with the tree's own options, so it follows the user's version. A token-drawn spec sentence keeps the pair at every version, which over-keeps only at old versions and changes nothing compared with `main`.

## Issue goals

- "Report around the same primary forms in every position": already changed by answer 1A (the delimited positions take any content). Visible, decided.
- "`(a)++` stays unreported": already changed by answer 6B. Visible, decided.
- "Each position needs the same parse-safety check as the existing ones": a prescribed solution that already holds, because the parse check runs for every pair whatever its position. Drop as a goal. Not visible.
- "A fix inside a directive condition is out of scope": drop. None of the new positions can occur in a directive's condition, which has only names, `true`, `false`, `!`, `&&`, `||`, `==`, `!=`, and parentheses. Not visible.
- The issue's example `(r) with { }` is stale: it does not compile.

## Architecture findings

_None._ The guards and the parse check deciding parse safety side by side is the existing, documented design of the analyzer. Here the parse check already makes the new decisions (classes 2 and 3), so nothing new is duplicated unless a guard restates them (see *Refuse option*).

## Follow-up candidates

- **FC-046 on `main`:** analysis time of RH3002 grows about 45-fold for 8 times as many reported pairs in one statement (`M((a), …)`: 1 001 pairs 10.4 s, 8 001 pairs 471.8 s, `diag` LF and CRLF). It is out of scope only if the lead does not take it in as an adjacent fix; the run's new positions make the same shape reachable in collection expressions.
- **Spec gap on `main`, RH3002-002:** a receiver or operand pair whose removal makes a collection element start with `with (` is required to be reported but is kept by the code (`[(with(5)).ToString()]`). It is closed by the class-2 internal choice if the lead takes it; otherwise it is a follow-up.
