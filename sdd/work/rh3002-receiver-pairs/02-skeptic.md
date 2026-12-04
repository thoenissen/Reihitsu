Role: skeptic
Commit: c4f9d98
Verdict: output question

Prompt check: the prompt named the issue, the slug, the lane, and the files to read; it carried no intended fix, suspected cause, or hoped-for verdict. The issue's *Affected* paragraph (the pair-by-pair parse check as the cause) is a suspected cause and was not used.

Tools used for every result below. Fixtures were written under `/tmp/sk2075/` (deleted afterwards).
- `scripts/compile-fixture.sh <dir>`: does the input compile.
- `scripts/apply-fix.sh RH3002 <dir>`: one fix at a time, LF and CRLF.
- "Harness": the spec author's scratch harness copied unchanged from `/tmp/rh3002harness/diag.cs` and run as `dotnet run diag.cs -- <files>`. It runs the analyzer built from `src/` (at c4f9d98, so today's code) pass by pass. Each pass deletes the `(` and `)` of every reported pair in one rewrite, which is how Fix All works, and prints the compiler errors after the rewrite.

## Premise

**Real, but only through Fix All.** Caller: the RH3002 code fix's Fix All provider (`RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider.ApplyFixAllAsync`, which removes every reported pair in one `ReplaceNodes`), in the IDE for a document, project, or solution. The formatter and the CLI never remove these pairs: `rg` finds no RH3002 or `ParenthesizedExpression` logic in `src/Reihitsu.Formatter`, `src/Reihitsu.Cli`, or `src/Reihitsu.Core`.

Fixture `01-issue-int.cs`, the issue's input with `int a, int b`. The issue's own input declares `bool a, bool b`, and that fails with CS0019:
```csharp
class C
{
    void F(bool a, int x, int z, bool c)
    {
    }

    void M(int a, int b, string x, string z, int c, int d)
    {
        F(a < b, (x).Length, (z).Length, c > (d + 1));
    }
}
```
Harness: `pass 1: errors [] reported: (x)  (z)` → `F(a < b, x.Length, z.Length, c > (d + 1));` → `pass 2: errors [CS0118,CS0307]`.

Three statements in the issue are wrong:
- **"Observed by running `scripts/apply-fix.sh RH3002`."** That command applies one fix at a time. On both the `int` form and the issue's `bool` form (`09-issue-bool.cs`) it removes only `(x)`, giving `F(a < b, x.Length, (z).Length, c > (d + 1));`. It then reports `fixed (1 action(s), 1 iteration(s))`, 4 fixed and 0 invalid-result. The non-compiling output comes from Fix All alone.
- **The errors are CS0118 and CS0307**, not CS0246.
- **The issue's input does not compile** (CS0019).

Severity: Fix All writes code that does not compile. That breaks the safety rail of SHARED-FIX-003 and *Non-destructiveness still comes first*. The shape is rare: a `<` and a later `>` of one span, followed by `(`, `[`, `&`, or `^`, with redundant pairs between them. The issue's severity claim holds; its claimed scope (receivers only) is too narrow. Tuple elements fail the same way. `07-tuple.cs`, `G(a < b, ((a), (b)), c > (d + 1));` with `G(bool, (int, int), bool)` and `int` fields `a b c d`, gives in the harness `pass 1: reported: (a)  (b)` → `G(a < b, (a, b), c > (d + 1));` → `pass 2: errors [CS0246,CS0307]`. The spec diff already covers it.

## Mechanism and candidates

_N/A_ (behavior change). One finding about the spec diff follows, because it would ship a defect.

### Defect in the drafted RH3002-004: the exemption for inner pairs removes protection the pair still needs

The drafted sentence says: "The paragraph does not apply to a pair that stands inside another pair to which it applies: such a pair is decided by the other requirements". It takes away every protection of the second paragraph from an inner pair, including protection that comes from a different `<` and `>`. It also takes away the operand clause. But the outer pair only shields its contents from the operators it stands between. A `<` and `>` inside it can still join. Today's code keeps these inner pairs, so the drafted text turns today's correct output into a Fix All that does not compile.

Class matrix. Axis 1: where the inner pair's own `<` and `>` stand — (a) inside a bracket construct within the outer pair, so in another span, or (b) directly in the outer pair's content, so in the same span, because the parentheses of a parenthesized expression do not count. Axis 2: the inner pair's role towards those operators — (1) an operand or the start of one, or (2) between them.

| Cell | Fixture (statement) | Today (harness) | Drafted text | Each pair alone / both removed (`compile-fixture.sh`) |
|---|---|---|---|---|
| (a)(1) | `02`: `H(a < b, (K(p < (q), (r) > (s + 1))), c > (d + 1));` | `(q)`, `(r)` kept; outer pair reported | outer kept (between); `(q)`, `(r)` reported under RH3002-002 → **fails** | `02-q-only`, `02-r-only` compile; `02-both` gives CS0307, CS0246 |
| (a)(2) | `08`: `H(a < b, (K(a < b, (s).Length, (t).Length, c > (d + 1))), c > (d + 1));` | `(s)`, `(t)` reported → CS0246, CS0118, CS0307 (the issue's defect, nested) | still reported → **fails**: the drafted text does not fix the issue's own shape inside a pair between other operators | — |
| (b)(1) | `03`: `H(a < b, ((u) < (v) > (w ?? u)), c > (d + 1));` (class `T` with `operator <(T, T)` and `operator >(T, T)`, `H(bool, T, bool)`) | `(u)`, `(v)` kept; outer pair reported | `(u)`, `(v)` reported → **fails** | `03-u-only`, `03-v-only` compile; `03-both` gives CS0307, CS0118 |
| (b)(2) | — | — | — | no member: a comma at the level of a parenthesized expression's content needs a nested bracket, and that is cell (a) |
| the outer operators, role (1) | `13`: `M((G < A), ((s).Length > (7)));` | pass 1 reports `(G < A)`, `(7)`; `(s)` kept until pass 2 | `(s)` reported in pass 1; holds, because the outer pair stays, but it changes today's first pass | — |

Fixture `02-hole-nested-list.cs` (compiles):
```csharp
class C
{
    int a;
    int b;
    int c;
    int d;
    int p;
    int q;
    int r;
    int s;

    int K(bool x, bool y) => 0;

    void H(bool w, int x, bool z)
    {
    }

    void M()
    {
        H(a < b, (K(p < (q), (r) > (s + 1))), c > (d + 1));
    }
}
```
Fixture `03-hole-overloads.cs` (compiles):
```csharp
class T
{
    public static T operator <(T l, T r) => l;

    public static T operator >(T l, T r) => l;
}

class C
{
    int a;
    int b;
    int c;
    int d;

    void H(bool w, T x, bool z)
    {
    }

    void M(T u, T v, T w)
    {
        H(a < b, ((u) < (v) > (w ?? u)), c > (d + 1));
    }
}
```
Fixture `08-hole-nested-receivers.cs` (compiles): fields `int a, b, c, d`, `int K(bool w, int x, int y, bool z) => 0;`, `void H(bool w, int x, bool z)`, `void M(string s, string t)`, with the statement from the table. Harness: `pass 1: reported: (s)  (t)` → `pass 2: errors [CS0246,CS0118,CS0307]`.
Fixture `13-operand-inside-closing.cs` (compiles): `int G, A`, `void M(bool x, bool y)`, `void Run(string s)`, with the statement from the table. Harness: `pass 1: reported: (G < A)  (7)`, then `pass 2: reported: ((s).Length > 7)  (s)`, ending in `M(G < A, s.Length > 7);`.

Why the shield argument holds only partly: the outer pair stays, and its `(` stands between the outer `<` and `>`. So the outer operators cannot close a type argument list across it: a tuple-type scan stops at a lone parenthesized expression. `06-tuple-in-kept-pair.cs` confirms this: `G(a < b, (((a), (b))), c > (d + 1));` reports `(a)` and `(b)`, Fix All writes `G(a < b, ((a, b)), c > (d + 1));`, and pass 2 has no errors. The exemption is sound towards the operators the outer pair stands between, and only towards them.

## Breaking inputs

Failure classes that reach the change: **FC-016**, sibling shapes keep the hazard (the cells above; receivers only would leave tuples open). **FC-001**, a guard that inspects a smaller span than the decision it protects (the inner-pair exemption). **FC-002**, "between" and "inside" have to become explicit conditions. **FC-027**, nesting and other enclosing scopes. **FC-008**, Fix All. **FC-020**, a directive in the gap; see the directive case under *Internal choices*. The code fix does not change, so *Both sides of a removed token* and *Trivia in a gap* do not apply. RH3002-008 and RH3002-009 tests pin the fix.

Matrix *Parents of the handled node*, applied to where the pair stands between the operators:

| Candidate input | Expected per the spec diff (with the amendment under *Internal choices*) | Existing test |
|---|---|---|
| The issue's receivers, `F(a < b, (x).Length, (z).Length, c > (d + 1))` (`int` form, fixture 01) | not reported | none found |
| Tuple elements, `G(a < b, ((a), (b)), c > (d + 1))` | not reported | none found |
| Nested argument list, `H(a < b, K((a)), c > (d + 1))` | not reported under reading A; reported under B | none found |
| A whole middle argument: `M3((G < A), (C), (B > (7)))`, `(1)`, `((_t).B)` | per change doc | `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests`: `ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPairUntilTheLiteralIsFixed`, `ParenthesesAroundLiteralMiddleArgumentAreReportedAndFixed`, `ParenthesesAroundMiddleArgumentWithParenthesizedReceiverKeepTheClosingPairUntilTheLiteralIsFixed` — **update** |
| Named arguments, `M(x: (G < A), y: (B > (7)))` | `(B > (7))` moves to pass 2 | `...AmbiguousShapeTests.ParenthesesAroundNamedArgumentsJoiningIntoGenericInvocationAreReportedAndFixed` — **update**; the spec author did not list it |
| Named arguments for good, `M(x: (G < A), y: (B > (A + 1)))` | `(B > (A + 1))` never reported | none found |
| A pair inside an operand that it does not start: `F(a < 1 + (b), (c) > (d + 1))`, `F(a < b + (s).Length, (c) > (d + 1))`, `F(a < b, c + (d) > (d + 1))` | not reported, for good | `RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests`: `OperandNotStartingABinaryOperandOfLessThanIsReportedAndFixed`, `ReceiverNotStartingABinaryOperandOfLessThanIsReportedAndFixed` — **update**; the spec author did not list them; for the third, none found |
| A pair directly inside an operand pair, `F(a < ((b)), (c) > (d + 1))` | inner pair reported (unchanged) | `...TypeArgumentListJoinTests.PairInsideAKeptOperandOfLessThanIsReportedAndFixed` |
| Inner pairs of a kept pair, `((s).Length)` and `((a))` | reported | none found |
| The three cells under *Mechanism and candidates* (02, 03, 08), plus 13 | not reported (kept), as today; 08 not reported (fixed) | none found |
| A tuple inside a kept pair, `G(a < b, (((a), (b))), c > (d + 1))` | `(a)` and `(b)` reported; Fix All compiles | none found |
| A block-bodied lambda between the operators, `L(a < b, () => { return (x); }, c > (d + 1))` (fixture 05) | not reported under reading A (today reported); reported under B | none found |
| An interpolation, an element access argument, or a collection expression between the operators, for example `F(a < b, $"{(x)}".Length, …)` or `F(a < b, xs[(i)], …)` | as the block lambda | none found |
| A directive condition between the operators (fixture 04) | reported, as today (RH3002-011) | none found |
| Follower `^`, for example `H(u < v, (s).Length, (t).Length, w > ^1)` with `T` overloads taking `Index` | not reported | none found (the operand clause with `^` is pinned by the spec's `H(u < (v), (w) > ^1)` example) |
| Operators of different spans: `F(K(a < b), (x).Length, c > (d + 1))`, `<=`, `>>` | reported, as today | `...TypeArgumentListJoinTests` lines with `K(a < {|#0:(b)|})`, `a <=`, `>>`; `...TypeArgumentListSpanTests` collection and interpolation cases |
| Multi-line form of the issue's input, with a line break between the arguments | not reported | none found |
| Fix All over a document that mixes reported pairs and kept between-pairs (the `M3` line) | per change doc | the `M3` tests above, if they run Fix All |
| A long argument list or initializer with many pairs and a `<`/`>` span | not reported; no analyzer timeout | none found — the existing code computes the span's operator positions only for operand pairs; a check for "between" runs for every pair at every enclosing bracket level |

Fixtures for the rows that state today's output:
- `10-named.cs`: fields `int G, A, B`, `void M(bool x, bool y)`, and the two named lines. Harness: `pass 1: reported: (G < A)  (B > (7))  (7)  (G < A)  (B > (A + 1))` → `M(x: G < A, y: B > 7);`, `M(x: G < A, y: B > (A + 1));`, and pass 2 has no errors.
- `11-inside-operands.cs`: fields `int a, b, c, d`, `void F(bool x, bool y)`, and the lines `F(a < 1 + (b), (c) > (d + 1));` and `F(a < b, c + (d) > (d + 1));`. Harness: `pass 1: reported: (b)  (d)`, and the result compiles.
- `05-block-lambda.cs`: `using System;`, fields `int a, b, c, d, x`, `void L(bool w, Func<int> f, bool z)`, and the statement from the row. Harness: `pass 1: reported: (x)`.
- `04-directive.cs`: fields `int a, b, c, d`, `void H(bool w, int x, bool z)`, and this statement:
  ```csharp
          H(a < b,
  #if (X) && Y
            1,
  #else
            2,
  #endif
            c > (d + 1));
  ```
  Harness: `pass 1: reported: (X)`.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH3002 (`RH3002TypeArgumentListUtilities`, `RH3002OperatorSpanUtilities`, `IsUnnecessary`) | must change |
| Code fix, single and Fix All (`RH3002...CodeFixProvider`) | must stay (RH3002-008, RH3002-009 unchanged) |
| Formatter, CLI | not involved: neither removes these pairs |
| `Reihitsu.Core` | not involved: no helper decides operator spans; the shared owner is `RH3002OperatorSpanUtilities.GetJoiningOperatorPositions` in the analyzer |
| Rule page `documentation/rules/RH3002.md` | must stay: it mentions neither generic names nor type argument lists |
| Spec `sdd/specs/analyzer/RH3002.md` | must change again (see *Internal choices*) |
| Change doc | must change: the missing visible changes (see *Output questions*) |
| Tests | must change: new tests for the rows marked "none found", and the six tests marked **update** |

## Refuse option

- **No change**, leaving Fix All as it is for this rare shape. Not available: the result does not compile, and SHARED-FIX-003 and *Non-destructiveness still comes first* rule that out.
- **Withhold the fix for the class.** A single fix is safe; only Fix All combines removals. Withholding only Fix All for these diagnostics would need the provider to judge combinations, which is the machinery the change doc already rejects ("Have the parse check also remove the pairs already reported"). Withholding single fixes as well, while still reporting, gives a diagnostic nobody can act on. The change doc rejects that too, and I agree.
- **Declare the shape unsupported.** Not an option. RH3002's fix does not format through `ReihitsuFormatter` (`rg` finds no use), so SHARED-FIX-010 would not withhold it. The formatter has no special case here for a declaration to delete. A declared shape that deletes nothing is not declared (`sdd/policy.md`).
- **The requested change is itself the refusal by cause** (not reporting the class). Its cost is one positional condition in the analyzer on top of the existing `GetJoiningOperatorPositions`, plus the inner-pair exemption. That is a few dozen production lines and no new type. The class is rare.
- **Narrower: the issue's receivers only.** Rejected: tuple elements fail the same way (`07-tuple.cs`, CS0246/CS0307).

## Output questions

1. **Reading A or B** (raised by the spec author). Marked `shape`, because it decides whether a requirement keeps pairs by position as a principle or by construct. I agree with **A**. Two additions for the question as asked:
   - Under A, the kept pairs also include pairs in another statement between the operators. Input: `L(a < b, () => { return (x); }, c > (d + 1));`. Today `(x)` is reported and fixed to `return x;`. Under A it is not reported, for good. Under B it is reported, as today.
   - Interpolations, element access arguments, and collection expressions between the operators behave the same way under A.

   The change doc's *Visible output changes* should name these under A.

2. **Visible changes the drafted rule makes under both readings, which the change doc does not list.** The maintainer's answer must cover them, so the change doc must list them first:
   ```csharp
   // Named arguments (test ParenthesesAroundNamedArgumentsJoiningIntoGenericInvocationAreReportedAndFixed)
   M(x: (G < A), y: (B > (7)));      // today: pass 1 reports (G < A), (B > (7)), (7); after: (B > (7)) moves to pass 2; final M(x: G < A, y: B > 7) unchanged
   M(x: (G < A), y: (B > (A + 1)));  // today: both reported, final M(x: G < A, y: B > (A + 1)); after: final M(x: G < A, y: (B > (A + 1)))
   // A pair inside an operand that it does not start (tests OperandNotStarting..., ReceiverNotStarting...)
   F(a < 1 + (b), (c) > (d + 1));    // today: (b) reported, F(a < 1 + b, (c) > (d + 1)); after: not reported, input stays
   F(a < b + (s).Length, (c) > (d + 1)); // today: (s) reported; after: not reported, input stays
   F(a < b, c + (d) > (d + 1));      // today: (d) reported, F(a < b, c + d > (d + 1)); after: not reported, input stays
   ```
   In none of these can the pair become part of a type: the name `y:`, or the `+`, keeps the parser from reading a type argument list. They are kept because the rule does not read the tokens between the operators, as the requirement already accepts for `&&`, `=`, and `=>`. My recommendation is to accept them. The alternative is to exempt pairs that hold the `>` and non-leading operand pairs, which adds two special cases for shapes people seldom write.

## Internal choices

1. **Repair the inner-pair exemption** (required before tests; it changes no visible output against today). Recommendation: scope the exemption to the operators the outer pair stands between, and to the "between" condition only. Proposed wording: *a pair inside another pair whose `(` stands between the same `<` and `>` is not kept by that condition; the operand conditions, and every other `<` and `>`, still apply.*
   - This keeps the drafted examples `((s).Length)` and `((a))`, whose inner pair is reported.
   - It keeps today's outputs for cells 02, 03, and 13 (kept).
   - It fixes cell 08.
   - It keeps `PairInsideAKeptOperandOfLessThanIsReportedAndFixed`. That inner pair starts no operand, because the operand starts with the outer `(`.

   Alternatives:
   - (i) Exempt the inner pair from both conditions towards the same operators. Also safe, but `(s)` in cell 13 moves to pass 1, a visible change that is not needed.
   - (ii) No exemption: every pair between stays, nested ones included. Simpler, but `(s)` in `((s).Length)` and the inner pair of `((a))` stay for good behind `(d + 1)`. That changes the drafted examples, and it conflicts with RH3002-006, which has no "unless RH3002-004" and requires every pair but one of a nest to be reported (for example around a cast between the operators). Not recommended.

   Both (i) and (ii) differ visibly from the recommendation, so either would become an output question.

2. **Directive conditions.** The drafted "between" is positional, so `(X)` in `#if (X) && Y` between the operators (fixture 04) would fall under RH3002-004 ("MUST NOT be reported"). RH3002-011 says "MUST report" an operand pair of `&&` in a directive condition. The two requirements conflict. Today `(X)` is reported. Recommendation: say in RH3002-004 that a pair in a directive's condition is not between the operators and RH3002-011 decides it. This keeps today's output, and the code fix is never offered there anyway.

3. The spec author used `(E)` instead of `(C)` in the spec example. Fine: a member `C` in `class C` does not compile.

## Issue goals

- **"A Fix All test covers the input above"**: change it. The issue's input does not compile (CS0019). After the change nothing in it is reported, and `BatchCodeFixTestsBase.GetFixAllScenario` needs at least two corrected diagnostics, so no Fix All scenario can exist on that input. Replace the goal with an analyzer test on the `int` form that expects no diagnostic. If the test base calls for a Fix All scenario, use one that mixes reported and kept pairs, such as the `M3` line. No visible output changes.
- **"Neither pair is reported, and Fix All never writes a generic-looking invocation for this shape"**: keep it, read as the class (tuple elements and the nested cells included), not the receiver instance.
- **"Observed by running `scripts/apply-fix.sh`" and "CS0246, CS0118"**: stale statements (see *Premise*). They change no output.
- **"The `(C)` change is recorded in the spec's change doc"**: done. The change doc must also list the cases under *Output questions* 2.
- **"Lane: bug-fix"**: the lead already took behavior-change.

## Architecture findings

_None._ The inner-pair defect comes from the wording, not from structure. Fixing the wording ends it.

## Follow-up candidates

- **Overlap of the two paragraphs of RH3002-004.** Within a span whose `>` is followed by `(`, `[`, `&`, or `^`, the new "between" condition keeps every argument pair between the operators. That covers part of what `WouldJoinTypeArgumentListAcrossArguments` (the first paragraph's continuing and closing argument logic) decides. Both are refusals, and a pair is kept when either applies, so they cannot disagree into broken code; they only duplicate the decision for those arguments. A later change could narrow the first paragraph to the followers the second does not cover and delete the duplicated cases. That is out of this run's scope and changes no output.
