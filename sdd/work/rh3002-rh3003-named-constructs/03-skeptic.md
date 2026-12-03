Role: skeptic
Commit: 1cad152
Verdict: output question

One issue, thoenissen/Reihitsu#1278. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Read against `00-lead.md` (batch 1 answers 1A–4A), `01-spec-author.md`, `02-spec-author.md`, and the spec diff of 931c010. The change should go ahead. It brings two new output questions and three spec corrections, all listed below.

## Premise

**Real, for both rules.** The analyzer is the caller, through every build and the IDE, and the code fix of each rule follows it. Any user code reaches these cases.

- **RH3002.** The decision is `parenthesizedExpression.Parent switch` in `IsUnnecessary` (`src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, lines 607–622).
  - It handles these parents: a pair, `return`, `throw` statement, throw expression, equals-value clause, arrow clause, `ArgumentSyntax`, assignment, the receiver of member access, invocation, and element access, and `await`. Every other parent gives `_ => false`.
  - None of the issue's parents is listed: `AttributeArgumentSyntax`, `if`/`while`, lambda, switch-expression arm, binary expression. The receiver content list (`IsSafeChainExpression`, lines 430–439) has no `typeof`.
  - The existing test `RedundantParenthesesOutsideTheListedPositionsAreNotReported` (`RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests.cs`, about line 2018) pins all seven issue instances as not reported on `main`.
- **RH3003.** `ShouldSkip` (`RH3003UseStringEmptyForEmptyStringsAnalyzer.cs`, lines 47–53) skips every literal that has a `CasePatternSwitchLabelSyntax` ancestor. That includes the label's `when` clause. Reproduced with `/tmp/skp/rh3003/a.cs`:
  ```csharp
  using System.Linq;

  class C
  {
      void M(string s, string[] xs)
      {
          switch (s)
          {
              case var x when x == "":
                  break;
              case "y" when s.Equals(""):
                  break;
              case var z when xs.Any(i => i == ""):
                  break;
              case var w when (w switch { "" => true, _ => false }):
                  break;
              case "" when s is "":
                  break;
          }
      }
  }
  ```
  - `scripts/compile-fixture.sh`: compiles.
  - `scripts/apply-fix.sh RH3003`: `no-diagnostic` under LF and CRLF.
  - Pinned today by `EmptyLiteralInCaseLabelWhenClauseIsNotReported` (`RH3003UseStringEmptyForEmptyStringsAnalyzerTests.cs:537`).
- **Spec wrong instead?** No.
  - RH3002 defines its subject as parentheses "that change neither the meaning nor the parsing".
  - RH3003-002's `Why:` exempts only positions that need a constant, and a `when` clause needs none.
  - Batch 1 decided the scope.

**Conflicts checked:**

- **Formatter:** not involved. `rg ParenthesizedExpressionSyntax src/Reihitsu.Formatter` finds nothing, so no phase writes or removes such a pair. RH3002 is no layout rule, so neither SHARED-DIAG-010/FC-013 nor FC-014 applies; it is not a new rule either.
- **RH3001:** its fix keeps the operand's own pair (RH3001-004), so `!(c)` becomes `(c) == false`. RH3002 now reports that pair as an operand.
  - Leaving another rule's diagnostic behind is a non-goal of `sdd/specs/shared/code-fixes.md` (line 15).
  - SHARED-FIX-004 holds, because RH3002's fix writes `c == false` and does not restore `!(c)`. The change doc records this.
  - RH3001-004's `Why:` ("The operand's own parentheses group what the negation applied to") now reads against RH3002 for primary operands. It is a tension between the two specs, not a defect (see *Follow-up candidates*).
- **RH3006:** the pairs its fix writes hold binary content, which RH3002-002 never reports, so its non-goal stays true. For `((a && b)) || c`, only the inner pair is reported, so the two fixes do not undo each other.
- **Spec diff defect (931c010):** the negative example of RH3002-001 was deleted:
  ```csharp
  int Fail(bool c) => throw (c ? new Exception() : new InvalidOperationException());
  ```
  It is at line 68 of `931c010^:sdd/specs/analyzer/RH3002.md` and is gone now. Its trailing "is not reported." now belongs to the interpolation block. The requirement text still states the throw-operand exception, and a test pins the behavior (`RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzerTests.cs:1942`). Restore the example.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug. The candidates are derived from the dispatch under *Breaking inputs*.

## Breaking inputs

Failure classes that reach the change: FC-006 (a defect, below), FC-002, FC-003, FC-016/FC-027, FC-004/FC-019/FC-020/FC-021, FC-007/FC-008, and FC-033 (LF and CRLF).

Matrices that apply:
- *Parents of the handled node*: the handled node is `ParenthesizedExpressionSyntax`.
- *Both sides of a removed token* and *Trivia in a gap*: the RH3002 fix removes `(` and `)`.

*Documentation-comment ownership*, *Tokens that touch once elastic trivia is removed*, and *Picking the last element* do not apply. Neither fix builds nodes beyond a `Space` or `string.Empty`, and the existing mechanism tests named below cover the touch cases.

### Defect: a pair that changes the type of a negated literal (FC-006)

`-(2147483648)` is `long`, and `-2147483648` is `int`: C#'s special case for this literal applies only to the token directly behind a unary minus. RH3002-002 as drafted reports a literal operand of prefix `-`, so the fix would change the meaning of the code, and in one cell it would write code that does not compile (SHARED-FIX-003). Evidence comes from `scripts/compile-fixture.sh` on fixtures under `/tmp/skp/neg`, `/tmp/skp/neg2`, `/tmp/skp/neg3`, `/tmp/skp/cand`, and `/tmp/skp/bin`.

| Member | Without the pair | Result |
|---|---|---|
| `-(2147483648)` | `int i = -2147483648;` compiles. `int i = -(2147483648);` gives CS0266, long to int. `N(-(2147483648))` picks `N(long)`, `N(-2147483648)` picks `N(int)`; both compile. | **fails**: the type changes |
| `-(0x80000000)` | `int i = -0x80000000;` compiles. `int i = -(0x80000000);` gives CS0266. | **fails** |
| `-(0b1000…0)` (32 bits), `-(2_147_483_648)` | `int i = -…;` compiles for both | **fails** |
| `-(2147483648U)`, `-(2147483648u)`, `-(2147483648L)` | `int i = -2147483648U;` (and `u`, `L`) gives CS0266, so the value stays `long` | holds |
| `-(2147483648UL)`, `-(9223372036854775808)`, `-(0x8000000000000000)` | The input itself does not compile (CS0023, `-` on `ulong`) | no compiling input |
| `-((2147483648))` | Today only the inner pair is reported, giving `-(2147483648)`, which is correct. With the change, the outer pair is reported too. | **fails** like row 1 |
| `-(-(2147483648))` | Compiles today (`long`). Removing the inner pair gives `-(-2147483648)`, which is CS0220 ("overflows at compile time"). | **fails**: no longer compiles |
| `a - (2147483648)` (binary) | `int r = a - 2147483648;` gives CS0266. The value is `long` with or without the pair. | holds: the special case is unary only |
| `+(2147483648)` | `long t = +(2147483648);` compiles. There is no special case for `+`. | holds |

Fixture shape: each line quoted in the table is the only statement in `class C { void M() { … } }` (`void M(int a)` for the binary rows), in a file of its own. `N` is declared as in output question 1.

The cause the failing members share: the pair is the operand of a unary `-`, and its content, through pairs, is a numeric literal with no `U`/`L` suffix whose value is 2147483648. The class is rare. Its outcome is output question 1.

### Candidate inputs

The candidates are derived from the `Parent` dispatch and the Roslyn syntax types. For each, the table names the existing test that pins it or says "none found".

**RH3002-001: new whole-expression parents**

| Cell | Expected | Pinned by |
|---|---|---|
| `AttributeArgumentSyntax`: positional `[A((1))]`, named `[A(X = (2))]`, colon-named `[A(x: (1))]` | reported | none found. On `main`, `/tmp/skp/cand/a-positions.cs` reports none of them. |
| `if`, `while`, `do … while` condition | reported | none found (the characterization test above flips) |
| `for` condition only: `for ((i) = 0; (c); (i)++)` | `(c)` added; `(i) = 0` stays reported (assignment, today); `(i)++` stays unreported (postfix operand) | none found (FC-002). On `main`, only `(i) = 0` is fixed. |
| `switch` statement, `lock`, `yield return` | reported | none found |
| `foreach (var x in (xs))`, deconstruction `foreach (var (a, b) in (ps))`, `await foreach (var x in (xs))` | reported. All three are "a `foreach` statement"; the deconstruction form is a different syntax type. | none found. Not reported on `main` (same fixture). |
| Lambdas: simple `x => (x)`, parenthesized `() => (a)`, `async x => (x)` | reported | none found |
| Switch-expression arm `_ => (a)`; `when (c)` in an arm and in a `case` label; `catch … when ((c))` | reported | none found |
| Interpolation `$"{(a)}"`, branches `c ? (a) : (a)`, initializer element `{ (a) }` | not reported | none found as a MUST NOT test |
| Multi-line content in a new position: `if ((a &&` on one line, `b))` on the next | reported; the line break stays inside | none found |

**RH3002-002: operand and receiver parents**

| Cell | Expected | Pinned by |
|---|---|---|
| Binary operator families, each pair as left and as right operand: `+ - * / %`, `<< >> >>>`, `< > <= >=`, `== !=`, `& \| ^ && \|\|`, `??` | reported | none found |
| `is`/`as` left operand: `BinaryExpression` (`(o) is string`, `(o) as string`) and `IsPatternExpression` (`(o) is null`, `(o) is string t`, `(o) is not null`) | reported (pending batch 2, question 2) | none found |
| Prefix `! - + ~ ++ --` | reported | none found |
| Prefix `& * ^`, e.g. `xs[^(a)]` | unspecified | n/a |
| Conditional access `(s)?.Length`, `(xs)?[0]` | reported (pending batch 2, question 3) | none found |
| Content boundary in each operand position, both sides (FC-003). Primary: name, generic name, literal (including the `default` literal), `this`, `base`, invocation, member access, element access, `new C()`, `new()`, anonymous object, interpolated string (regular, verbatim, raw), `typeof`, `default(T)`, `sizeof`, `checked`, `unchecked`, a kept pair. Not primary: binary, unary, conditional, cast, `switch`, `?.`, postfix `!`/`++`/`--`, `new int[1]`, `new[] { 1 }`, lambda, query, `await`, `with`, range. | primary reported, the rest not | `ParenthesesAroundNonPrimaryReceiversAreNotReported` pins the receiver side only |
| Generic reading, where the parse check must refuse: `a < (b) > (c)`, `F(a < (b), c > (d))` | not reported | none found for operands |
| Words that touch once the pair is gone: `(o)is string`, `(o)as string`, `case 1 when(c):`, `foreach (var x in(xs))`, `yield return(a);`, `x =>(x)`, `return!(c);` | fix separates words; parse unchanged | mechanism pinned by `ReturnWithoutSpaceBeforeParentheses*` and `FixSeparatesTheKeywordAndKeepsTheCommentsAroundTheParentheses`; the new neighbours (`is`, `as`, `when`, `in`) are not |
| Nesting (FC-007/FC-008): `!((c))`, `a + ((b))` (both pairs reported; Fix All gives `!c` and `a + b`); `a * (((int)o))`, `a * ((a + b))` (RH3002-006 example) | as the spec states | none found |
| Same text twice (FC-026): `(a) + (a)` under Fix All | both pairs removed | none found |
| Depth: `(a) + a + a + …` with 20000 operands, the pair at the deep end | reported, no AD0001. The stack guard at analyzer line 650 returns true. | `ParenthesesAtDeepEndOfBinaryChainAreReported` pins an *argument* pair, not an operand |
| Directive condition: `#if !(DEBUG)`, `#if (DEBUG) && (TRACE)`, `#elif` | output question 2 | `ParenthesesInIfCondition…ReportedOnce` pins `#if ((A))` (inner pair only; unchanged) |
| `-(2147483648)` class | output question 1 | none |

Fixture `/tmp/skp/cand/a-positions.cs` (compiles), quoted because its result is stated above:
```csharp
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

[AttributeUsage(AttributeTargets.All)]
class AAttribute : Attribute
{
    public AAttribute(int x)
    {
    }

    public int X { get; set; }
}

class C
{
    [A((1), X = (2))]
    void N()
    {
    }

    [A(x: (1))]
    void O()
    {
    }

    async Task M(bool c, (int, int)[] ps, IAsyncEnumerable<int> xs)
    {
        int i;

        for ((i) = 0; (c); (i)++)
        {
        }

        foreach (var (a, b) in (ps))
        {
        }

        await foreach (var x in (xs))
        {
        }
    }
}
```
`apply-fix.sh RH3002`: `fixed` in one iteration under LF and CRLF. The only change is `for ((i) = 0;` to `for (i = 0;`.

**Trivia (*Both sides of a removed token* × *Trivia in a gap*).** `CreateReplacement` and `IsFixable` do not depend on the parent. Every cell is pinned for the existing positions by:
- `VerifyCommentInsideTheParenthesesWithholdsTheCodeFix`
- `CommentAfterTheOpeningParenthesisIsReportedWithoutACodeFix`
- `VerifyCommentBeforeTheParenthesesIsOfferedACodeFix`
- `FixSeparatesTheKeywordAndKeepsTheCommentsAroundTheParentheses`
- `CommentBetweenKeywordAndParenthesesAddsNoSpace`
- `VerifyDocumentationCommentedParenthesesAreNotOfferedACodeFix`
- `DirectiveBetweenThrowAndParenthesesIsKept`
- the RH3002-010 directive tests (`#if`, `#else`, `#elif`, `#if false`, CRLF)

I did not confirm a `#pragma` cell. The space check reads the trivia of the neighbouring tokens, so cover one operator neighbour (`a + /* c */(b)`, `!/* c */(c)`) and one keyword neighbour (`when /* c */(c)`).

**RH3003 (a `case` label's `when` clause).**
- `x == ""`, `s.Equals("")`, and `xs.Any(i => i == "")` are reported.
- Not reported: the arm pattern inside the `when`, `(w switch { "" => …})`, and `case "" when s is "":` (a pattern and a constant pattern).
- The touch case `when""== x` is pinned by the mechanism test `FixOfLiteralDirectlyInFrontOfSwitchSeparatesTheReplacementFromTheKeyword`.

**Existing tests whose expected values change.** The test implementer updates these; the implementer may not.
- `RedundantParenthesesOutsideTheListedPositionsAreNotReported` (RH3002, about line 2018): all instances become reported (1A, 2A, 3A).
- `NestedParenthesesAroundInterpolatedStringReceiverAddNoSpace` (RH3002, about line 1548): the outer pair of `(($"x{_i}")).Length` becomes reported too (3A), so the fixed text becomes `$"x{_i}".Length`.
- `EmptyLiteralInCaseLabelWhenClauseIsNotReported` (RH3003, line 537): becomes reported (4A).

A grep of the RH3002 test files for the new shapes found no other test that changes. The grep cannot be exhaustive for multi-line inputs, so run the whole RH3002 class once the implementation exists.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH3002 analyzer | Must change: new parents and content kinds, plus the outcome of output questions 1 and 2 |
| RH3002 code fix and Fix All | Must stay. Removal does not depend on the parent. It changes only if output question 1 is answered B (fix withheld). |
| RH3003 analyzer | Must change: `ShouldSkip` exempts the label's pattern only, not its `when` clause |
| RH3003 code fix | Must stay |
| RH3001 analyzer and fix | Must stay (see *Premise*) |
| Formatter, CLI | Not involved. Neither fix calls `ReihitsuFormatter`. |
| `Reihitsu.Core` | Not involved. `rg` finds no helper that lists primary expressions or handles the negative-literal case. |
| Specs and change doc | Must change, mostly done. Still needed: restore the throw example, add the answers to questions 1 and 2, and the *Internal choices* below. |
| Rule pages | Must stay (agree with Decision 3) |
| Analyzer tests | Must change: the new cells, and the three existing tests above |
| Self-hosting scan (`Reihitsu.SelfHosting.Test`) | May fail. CI's `dotnet test` of the solution runs the source-built analyzers over the repository; the default `scripts/test.sh` run excludes it, and the build uses `binaries/` and is unaffected. A rough `rg` of `src/` found no `!(name)`, `x => (name)`, or `(name) is/as/??` shapes, but the search is not exhaustive. Run `scripts/test.sh --project selfhosting --filter "Name~RH3002\|Name~RH3003"` after the implementer. |

## Refuse option

- **The whole issue.** Refusing means leaving both rules as they are, at no cost, but batch 1 already decided the scope, so this option is closed.
  - The requested change: RH3002 gets about 15 parent arms or a set of whole-expression parents, four operand and receiver parents, and seven content kinds. That is roughly 40–70 production lines, with no new type and no new mechanism; the parse check and the fix stay.
  - RH3003 needs one guard of a few lines.
- **`-(2147483648)` (rare).** Refuse by a cheap check on the cause: the pair is a unary-minus operand whose content, through pairs, is a numeric literal of value 2147483648. A wider check, "any numeric literal under unary `-`", would also refuse `-(1)`, which is a visible change to a commoner shape, so I do not recommend it. Withholding only the fix would leave a diagnostic that asks the user to remove a pair that changes the type.
- **Directive conditions.** Refuse with a cheap check: no operand position inside structured trivia. This is option B of question 2.
- **Declaring a shape unsupported.** Not an option. No formatter phase is involved, and neither code fix calls the formatter.
- **Narrower.** Only the issue's seven instances. Batch 1 rejected this (1A–3A).

## Output questions

**1 · RH3002 · Statement must not use unnecessary parentheses — a negated number at the edge of `int`**

Input:
```csharp
class C
{
    static string N(int x) => "int";
    static string N(long x) => "long";

    void M()
    {
        var v = -(2147483648);
        var h = -(0x80000000);
        var n = N(-(2147483648));
        var d = -(-(2147483648));
        var k = -(1);
    }
}
```

Before (`main`): not reported. Compiles; `scripts/apply-fix.sh RH3002 /tmp/skp/oq` gives `no-diagnostic` under LF and CRLF.

After, A (recommended). The pair around `-(1)` is reported. The pairs around 2147483648 and `0x80000000` are not reported, because without them the number becomes an `int` instead of a `long`:
```csharp
class C
{
    static string N(int x) => "int";
    static string N(long x) => "long";

    void M()
    {
        var v = -(2147483648);
        var h = -(0x80000000);
        var n = N(-(2147483648));
        var d = -(-(2147483648));
        var k = -{|RH3002:(1)|};
    }
}
```

After, B. Every pair is reported, but no fix is offered for the four around 2147483648 and `0x80000000`. `-(1)` is fixed to `-1`.
```csharp
        var v = -{|RH3002:(2147483648)|};
        var h = -{|RH3002:(0x80000000)|};
        var n = N(-{|RH3002:(2147483648)|});
        var d = -(-{|RH3002:(2147483648)|});
        var k = -{|RH3002:(1)|};
```

Why A: these parentheses change the type of the number, so they are not unnecessary. A diagnostic that asks for their removal would be wrong. The draft spec as written would also fix `d` into `-(-2147483648)`, which does not compile.

**2 · RH3002 · Statement must not use unnecessary parentheses — parentheses in a `#if` condition**

Input:
```csharp
#if !(DEBUG)
#endif
#if (DEBUG) && (TRACE)
#endif
#if ((DEBUG))
#endif
#if (DEBUG)
#endif
class C
{
}
```

Before (`main`): only the inner pair of `((DEBUG))` is reported, and no fix is offered. `apply-fix.sh RH3002` gives `no-fix-offered` for this file. In separate files, each holding one directive with its `#endif` followed by `class C { }`, it gives `no-fix-offered` for `#if ((DEBUG))` and `no-diagnostic` for `#if !(DEBUG)` and for `#if (DEBUG) && (TRACE)` (`/tmp/skp/dir`).

After, A (recommended). Operands in a directive's condition are reported as in code, with no fix offered, as for `((DEBUG))` today. The directive's own condition `#if (DEBUG)` stays unreported.
```csharp
#if !{|RH3002:(DEBUG)|}
#endif
#if {|RH3002:(DEBUG)|} && {|RH3002:(TRACE)|}
#endif
#if ({|RH3002:(DEBUG)|})
#endif
#if (DEBUG)
#endif
class C
{
}
```

After, B. Nothing new is reported inside a directive's condition. Only the inner pair of `((DEBUG))` stays reported, as today.

Why A: the pair is as redundant in a `#if` line as in code, and the rule already reports `#if ((DEBUG))` there.

## Internal choices

- **Add a coverage sentence to RH3002-001** for the whole-expression positions it neither reports nor forbids, mirroring RH3002-002's sentence. The positions: `using ((d))`, `checked((a))` and `unchecked((a))`, query clauses, collection-expression elements, array sizes, `goto case`, the value of an anonymous-object member, and a directive's own condition. Recommended. The alternative is to leave it implicit in the enumerated list. That changes no output, but "complete list" then reads as if those positions were decided.
- **Restore the deleted throw-expression example** of RH3002-001 (see *Premise*). Recommended.
- **Make the named attribute arguments explicit** in RH3002-001 (`[A(X = (2))]`, `[A(x: (1))]`) or show one in its example, and state that the `foreach` position includes the deconstruction form and `await foreach`. The text already covers both, so this is a clarification, but the deconstruction form is a different syntax type that an implementation can miss. Recommended.

## Issue goals

- "the specs and rule pages are updated": agree with dropping the rule-page part (Decision 3). Both pages describe the rule in terms that cover the new cases, so nothing a user reads changes.
- "Each input behaves as stated": the issue's instances are a subset of the 1A–4A scope, so the goal stays.
- "Blocked by #1161": that issue is closed, so the blocker has no effect.

## Architecture findings

_None._ RH3001's fix keeps an operand pair that RH3002 now reports. Two rules judge the same pair differently, but the fixes converge and a leftover diagnostic of another rule is outside `shared/code-fixes.md`. No component predicts or copies another's decision.

## Follow-up candidates

1. **RH3002 · Statement must not use unnecessary parentheses — other positions where the code around delimits the expression** (outside the issue's instances; output-question form).

   Input (compiles; `/tmp/skp/fu`):
   ```csharp
   using System;
   using System.Linq;

   class C
   {
       void M(bool c, int a, int[] xs, IDisposable d)
       {
           using ((d))
           {
           }

           var k = checked((a));
           var q = from x in (xs) where (c) select (x);
           int[] e = [(a)];
           var r = new int[(a)];
           var o = new { A = (a) };
           var t = (c) ? 1 : 2;
           a = (a)++;
       }
   }
   ```

   Before (`main`): not reported (`apply-fix.sh RH3002`: `no-diagnostic`, LF and CRLF).

   After, A (recommended):
   - Reported, each fixed by removing the pair: the `using` resource, the content of `checked`/`unchecked`, the expression of a query clause, a collection-expression element, an array size, the value of an anonymous-object member, and the condition of `?:` when it is a primary expression.
   - `(a)++` (postfix operand) stays unreported, like the receivers' postfix rule.

   After, B: none reported.

   Why A: the same redundant pair as in the positions batch 1 added. `(c) ? 1 : 2` is the most commonly written of these.

   Merge this with the spec author's candidate (prefix `& * ^`, range, `switch`, `with`) into one follow-up.
2. **RH3002 fix inside a directive condition.** Only if question 2 is answered A. Today no fix is offered there (`#if ((DEBUG))`). A diagnostic without a fix is a supported end state, so this is low priority.
3. **RH3001-004's `Why:`** ("The operand's own parentheses group what the negation applied to") now contradicts RH3002 for primary operands. No change recommended: the two fixes converge on `c == false`. Noted only.
