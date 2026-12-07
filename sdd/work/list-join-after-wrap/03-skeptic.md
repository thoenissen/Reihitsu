Role: skeptic
Commit: b9d106d
Verdict: #2060: proceed; #2061: proceed narrower (tests only; four of its six inputs are already pinned)

The prompt carried no intended fix or verdict. Both issue bodies carry a `Cause` section (rewriter order) that is a suspected cause; I ignored it, and nothing below rests on it.

All fixtures below lived under `/tmp/skeptic-ljw/` (outside the repository, deleted afterwards). Every fixture compiled (`scripts/compile-fixture.sh`). "Today" means `scripts/format.sh` on the branch at b9d106d, which carries no production change (identical to `main` 1bdd5c1 for code). Every output was produced twice (second pass on the first pass's output); I name the cases where the second pass changed something. The LF fixtures were also converted to CRLF (`sed 's/$/\r/'`) and formatted: the outputs are identical after stripping `\r`.

## thoenissen/Reihitsu#2060

### Premise

Real, and reachable.

- **CLI and whole-document formatting.** `M(e.⏎B, y)`, `M(e⏎.B, y)`, `M(e?⏎.B ?? 0, y)`, `M(x = e.⏎B, y)`, `M(x =⏎e⏎.B, y)` all give `M(…,⏎  y)` today, stable on a second pass, under LF and CRLF. The parameter list `void P(int a = K⏎.V, int b = 0)` and the attribute `[A(K.⏎V, 1)]` keep one element per line too. This confirms 01-spec-author.
- **Code fixes.** The change doc's five fix rows (RH5101, RH5111, RH5308, RH5305, RH3202) reach the case through `ReihitsuFormatter`. I did not re-run them.
- **RH5112's fix disagrees with the formatter today.** I ran `scripts/apply-fix.sh RH5112` on a fixture holding `void P(int a = K⏎.V, int b = 0)` and `M(e⏎.B, y)`. It was fixed under LF and CRLF, and it writes `void P(int a = K.V, int b = 0)` and `M(e.B, y)`, which are the A layouts. So the change also removes a difference between a code-fix result and the formatter.
- **RH5102, RH5109, RH5201.** On the same fixture, each gives `no-diagnostic` under both endings.

The issue's broader claim, "every other join inside an argument returns the list to one line", is not true in general. The FMT-BREAK-027 join behind a parameter's attribute list keeps its list wrapped (see *Follow-up candidates* 1). The issue's own input class is unaffected by this.

Severity:
- **Argument, parameter, and attribute lists.** Layout only and stable. It touches no user code.
- **The FMT-BREAK-014 holders.** These are worse: one CLI run leaves output that a second run changes (FMT-PIPE-004), for every holder and every join gap (*Breaking inputs*, group 3).

### Mechanism and candidates

This is a behavior change, so there is no bug mechanism. For the FMT-BREAK-014 idempotency part, which is a bug against unchanged requirements, the mechanism is: *an index list is judged on its elements before this phase joins the member access inside an element, so a list whose elements and separators are only split by such a join is joined on the next pass.*

I derived the candidate set from the dispatch code, not from the issue:

- **List kinds:** the `LineBreakListRewriter` visitors.
  - `VisitArgumentList`: every `ArgumentListSyntax` owner, namely `InvocationExpressionSyntax`, `ObjectCreationExpressionSyntax`, `ImplicitObjectCreationExpressionSyntax`, `ConstructorInitializerSyntax` (`base`/`this`), and `PrimaryConstructorBaseTypeSyntax`.
  - `VisitAttributeArgumentList`.
  - `VisitParameterList`: method, constructor, local function, delegate, parenthesized lambda (default values, C# 12), and the primary constructors of class, struct, and record.
  - `VisitBracketedParameterList`: the indexer, FMT-BREAK-058. It already counts the chain joins (`IsMultiLineAfterLaterIndexerParameterJoins`), and `int this[int a = K⏎.V, int b = 0]` gives one line today.
  - `VisitBracketedArgumentList`: the FMT-BREAK-014 holders `ElementAccessExpressionSyntax`, `ElementBindingExpressionSyntax` (`e?[…]`), and `ImplicitElementAccessSyntax` (`new E { [a, b] = 1 }`).
  - Type-argument, type-parameter, and function-pointer lists cannot hold a member access.
- **Join gaps:** the joins of `ChainLineBreakRewriter.NormalizeChain`.
  - the gap behind a link's dot (`HasLineBreak(link.DotToken, nameToken)`);
  - the inner gaps of a link operator (`CloseInnerGaps`);
  - the gap in front of the first link of a wrapped chain (`ApplyWrappedLayout`, `linkIndex == 0`).

  These are exactly the three gaps FMT-BREAK-061 names, so its list is complete.
- **Other rewriters that run after `LineBreakListRewriter` in the same pass.** I checked each for joins inside a list element:
  - `AttributeTargetFormattingRewriter` joins `[A]⏎int a` (FMT-BREAK-027). That is outside the run; see *Follow-up candidates* 1.
  - `BinaryOperatorLineBreakRewriter` and `TernaryLineBreakRewriter(false)` do not join. All six inputs in `/tmp/skeptic-ljw/in4/h.cs` (`M(c ?⏎1 : 2, y)`, `M(c ? 1 :⏎2, y)`, `M(c⏎? 1 : 2, y)`, `M(c ? 1⏎: 2, y)`, `M(a +⏎b, y)`, `M(a⏎+ b, y)`) stay wrapped and keep the list wrapped today.
  - The remaining rewriters act only inside block bodies, which already span lines.

So within the run, the chain joins are the whole class.

### Breaking inputs

Failure classes that reach the change:
- **FC-001, FC-003:** the boundary of "remaining line break".
- **FC-010, FC-017:** idempotency, a second pass, and CRLF.
- **FC-016, FC-027:** owners, nesting, and position in the element.
- **FC-004, FC-019, FC-020, FC-021:** trivia in the joined gaps.
- **FC-028:** node-level formatting through the code fixes.
- **FC-013:** checked. RH5102, RH5109, and RH5201 report nothing, and RH5112's fix already writes the A layout.

Matrices that apply: *Trivia in a gap* and *Parents of the handled node*. *Both sides of a removed token* does not apply, because no token is removed or replaced; only line breaks go.

I searched for tests that pin these inputs (`rg -U` over `tests/` for a split member access in front of a comma, after `(`, `[`, or `,`). The only hits are the FMT-BREAK-022 collection example (`[e.⏎B, y]`) and an unrelated constraint clause. So every row below is **none found** unless it names a test. The expected outputs follow from FMT-BREAK-061 with answers 1A and 2A, or from an unchanged requirement where a row says so.

Shared declarations for the statement-level inputs:
- `class E { public int B; public E F; public E G() => this; public int H() => 0; public int this[int a, int b] => a; }`
- `class K { public const int V = 1; }`
- `class A : System.Attribute { public A(int a, int b = 0) { } public int P { get; set; } }`
- `void M(int a, int b)`, plus overloads taking `int[]`, `string`, `IEnumerable<int>`, and `Func<int, int>` as the first parameter
- `int Id(int a)` and `int Two(int a, int b)`
- the method parameters `E e, int y, bool c, int[] arr, List<E> s`

**1 · Owners.** Each line is the whole statement or declaration. Today it gives `<owner>(<first>,⏎<aligned> <rest>)`; the expected output is one line.

| Input | Today (first line / second line) | Expected |
|---|---|---|
| `: base(e.⏎B, y)` on a constructor | `: base(e.B,` / `y)` | `: base(e.B, y)` |
| `: this(e⏎.B, 1)` | `: this(e.B,` / `1)` | `: this(e.B, 1)` |
| `class P(E e) : Base(e.⏎B, 1) { }` | `class P(E e) : Base(e.B,` / `1);` | `… : Base(e.B, 1);` |
| `D d = new(e.⏎B, y);` | `new(e.B,` / `y);` | `new(e.B, y);` |
| `record R(int a = K⏎.V, int b = 0);` | `record R(int a = K.V,` / `int b = 0);` | one line |
| `delegate void Dl(int a = K⏎.V, int b = 0);` | wrapped | one line |
| `Func<int, int, int> f = (int a = K⏎.V, int b = 0) => a;` | `(int a = K.V,` / `int b = 0) => a;` | one line |
| local function `void L(int a = K⏎.V, int b = 0) { }` | wrapped | one line |
| `[A(K.⏎V, b: 1)]`, `[A(K.⏎V, P = 1)]` | `[A(K.V,` / `b: 1)]` | `[A(K.V, b: 1)]`, `[A(K.V, P = 1)]` |
| `M(a: e.⏎B, b: y);` | `M(a: e.B,` / `b: y);` | `M(a: e.B, b: y);` |
| `int this[int a = K⏎.V, int b = 0] => a;` | already one line (FMT-BREAK-058) | unchanged |

**2 · Gap and chain shape.** `/tmp/skeptic-ljw/in/a_chain.cs`:

```csharp
        M(e
            .F.G().H(), y);
        M(e
            .F.H(), y);
        M(e
            .G().H(), y);
        M(e.
            F.G().H(), y);
        M(e
            .F
            .B, y);
        M(e
            .F.B, y);
        M(e!
            .B, y);
        M(e
            !.B, y);
        M(e.
            B, e
            .B);
```

Today:

```csharp
        M(e.F.G()
             .H(),
          y);
        M(e.F.H(),
          y);
        M(e.G()
           .H(),
          y);
        M(e.F.G().H(),
          y);
        M(e.F
           .B,
          y);
        M(e.F.B,
          y);
        M(e!.B,
          y);
        M(e!.B,
          y);
        M(e.B,
          e.B);
```

Expected after the change:
- `M(e.F.H(), y);`, `M(e.F.G().H(), y);`, `M(e.F.B, y);`, `M(e!.B, y);` (both), and `M(e.B, e.B);`. The last one has both arguments split.
- **Must stay as today:** the first, third, and fifth statements.
  - In the first and third, the user's only line break, in front of the first link, is joined. But the chain layout *writes* a new one in front of the later link `.H()` (SHARED-CHAIN-005). The element then spans lines, and FMT-BREAK-013 keeps the list wrapped.
  - In the fifth, the user's line break in front of the later link `.B` stays (SHARED-CHAIN-002). The element spans lines, and FMT-BREAK-013 keeps the list wrapped.

  An implementation that judges the element only on the joins it removes gets the first and third wrong. These are the FC-001 inputs. See *Internal choices* 1.

Further cells, `/tmp/skeptic-ljw/in3/g.cs`:

| Input | Today | Expected |
|---|---|---|
| A blank line in the gap: `M(e.⏎⏎B, y)`, `M(e⏎⏎.B, y)` | `M(e.B,⏎  y)` | `M(e.B, y)` |
| A later link's operator split: `M(e.F?⏎.B ?? 0, y)` | `M(e.F⏎   ?.B ?? 0,⏎  y)` | unchanged (other side) |

**3 · FMT-BREAK-014 holders: not idempotent today, under LF and CRLF.** The first pass writes the first form and the second pass writes the second:

| Input | Pass 1 | Pass 2 |
|---|---|---|
| `var j = e[e.⏎B,⏎y];` | `e[e.B,⏎y]` | `e[e.B, y]` |
| `var k = e?[e.⏎B,⏎y];` | `e?[e.B,⏎y]` | `e?[e.B, y]` |
| `var l = e[e⏎.B,⏎y];` | `e[e.B,⏎y]` | `e[e.B, y]` |
| `var e2 = new E { [e.⏎B,⏎y] = 1 };` | `[e.B,⏎    y] = 1` | `[e.B, y] = 1` |

The required one-pass output is the second-pass form: FMT-BREAK-014 and FMT-PIPE-004, both unchanged. The assignment siblings already pass in one pass: `this[x⏎+= 1,⏎y]` is pinned by `AssignmentInsideArgumentListTests.SpecExampleEveryArgumentListOwnerIsJudgedOnceTheJoinIsMade`, and `new E { [x⏎+= 1,⏎y] = 1 }` gives `[x += 1, y] = 1` in one pass today.

**4 · Position in the element and nesting.** `/tmp/skeptic-ljw/in/c_inner.cs` and `/tmp/skeptic-ljw/in2/e_sib.cs`. Today each gives `<element>,⏎  y)`.

| Input | Expected | Assignment sibling today (FMT-BREAK-047/059) |
|---|---|---|
| `M($"{e.⏎B}", y)` | `M($"{e.B}", y)` | — |
| `M(arr[e.⏎B], y)` | `M(arr[e.B], y)` | — |
| `M((e.⏎B), y)` | `M((e.B), y)` | — |
| `M(new[] { e.⏎B }, y)` | `M(new[] { e.B }, y)` | `M(new[] { x⏎+= 1 }, y)` → `M(new[] { x += 1 }, y)` |
| `M(from a in s select a.⏎B, y)` | `M(from a in s select a.B, y)` | `M(from a in s select Id(a.B⏎), y)` → one line |
| `M(Id(e.⏎B⏎), y)` (FMT-BREAK-059 and 061 together) | `M(Id(e.B), y)` | — |
| `M(Two(e.⏎B, y), y)` (nested list with two elements) | `M(Two(e.B, y), y)` | `M(Two(x⏎+= 1, y), y)` → `M(Two(x += 1, y), y)` |

`M(Two(e.⏎B, y), y)` is wrapped at both levels today: `M(Two(e.B,⏎      y),⏎  y)`.

Other side, unchanged:
- `M(new[] { e.B,⏎y }, y)` (the initializer spans lines) gives `M(new[]⏎  {⏎      e.B,⏎      y⏎  },⏎  y)`.
- `M(e.⏎B⏎, y)` (a comma that starts a line separates the elements, FMT-BREAK-012) gives `M(e.B,⏎  y)`.
- `M([e.⏎B, y], y)` (FMT-BREAK-022, maintainer answer B on #2061) is shown in FMT-BREAK-061's third example.

**5 · Trivia in a gap.** `/tmp/skeptic-ljw/in/d_trivia.cs` and `/tmp/skeptic-ljw/in6/k.cs`, all stable today.

| Input | Today | Expected |
|---|---|---|
| `M(e.⏎B, /* c */ y)` | `M(e.B, /* c */⏎  y)` | `M(e.B, /* c */ y)`, like the sibling `M(x⏎+= 1, /* c */ y)` → `M(x += 1, /* c */ y)` today |
| `M(e.⏎B, y); // c` | `M(e.B,⏎  y); // c` | `M(e.B, y); // c` |
| `M(e.⏎B, // c⏎y)` | `M(e.B, // c⏎  y)` | unchanged: the comment ends the line between the elements |
| `M(e⏎/* c */ .B, y)` | `M(e⏎  /* c */ .B,⏎  y)` | unchanged (SHARED-CHAIN-004) |
| `M(e /* c */⏎.B, y)` | `M(e /* c */⏎  .B,⏎  y)` | unchanged (SHARED-CHAIN-004) |
| `M(e⏎/** c */ .B, y)` | `M(e⏎⏎  /** c */ .B,⏎  y)`; a blank line is inserted, see *Follow-up candidates* 2 | list unchanged |
| `M(e⏎#pragma warning disable CS0168⏎.B, y);` | the directive keeps the link off the root line; the list stays one per line | unchanged |

FMT-BREAK-014 holders (`e[e.⏎B, <trivia>⏎y]`), all stable in one pass today:
- `/* c */` behind the comma gives `e[e.B, /* c */⏎y]`;
- `// c` behind the comma gives `e[e.B, // c⏎y]`;
- `#pragma` between the elements: the list stays apart;
- `/* c */ y` on the same line as the comma gives `e[e.B, /* c */ y]`.

All of these must stay as they are, because FMT-BREAK-014's comment and directive check keeps the list apart. A gap behind a dot or inside a link operator cannot hold trivia, because the precheck refuses it (FMT-UNSUP-015, FMT-UNSUP-016).

**6 · Node-level formatting (FC-028).** These are the change doc's code-fix rows (`scripts/apply-fix.sh RH5101|RH5111|RH5308|RH5305|RH3202`), one fixture each, under LF and CRLF. I found no existing code-fix test that pins the old `M(e.B,⏎y)` result. The test implementer re-checks this once the implementation exists: a fix test whose expected value flips must be updated, and the change doc covers it.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `Reihitsu.Formatter` line-break phase (`LineBreakListRewriter`'s judgment of element lines for argument, attribute-argument, parameter, and index lists) | Must change |
| `ChainLineBreakRewriter`, `FluentChain` (`Reihitsu.Core`) | Must stay: the chain layout's own decisions do not change, and RH5112 and RH5201 share `FluentChain` |
| Other formatter phases | Not involved |
| Analyzers RH5101, RH5102, RH5109, RH5112, RH5201 | Not involved: no diagnostic changes; checked as stated under *Premise* |
| Code fixes that format through `ReihitsuFormatter` (RH5101, RH5111, RH5308, RH5305, RH3202, and any other whose node holds such a list) | Results change by delegation; no fix code changes |
| Fix All | Not involved |
| Rule pages | Not involved |
| CLI | Not involved; its output changes through the formatter |
| Spec, change doc | Changed (bc45283); see *Internal choices* |
| Tests | Formatter regression tests must be added (*Breaking inputs*); existing fix tests flip only if one pins the old result, and I found none |

### Refuse option

- **Leave the construct as written (option B).** This keeps today's output. The maintainer rejected it (answers 1A and 2A). It would cost no production lines, but it would leave the FMT-BREAK-014 non-idempotency in place. That part is a bug against unchanged requirements, so B was never an option for the index lists.
- **Declaring a shape unsupported is not an option.** No shape in this change costs a special case or a refusal:
  - a comment or directive in front of the first link is refused by the general FMT-BREAK-001 and SHARED-CHAIN-004 check;
  - a comment behind a dot or inside a link operator is already declared (FMT-UNSUP-015, FMT-UNSUP-016).

  The input class itself, a split member access in an element of a list with several elements, is code people commonly write.
- **Existing helper.** `LineBreakListRewriter.IsMultiLineAfterLaterIndexerParameterJoins` already judges an element after `ChainLineBreakRewriter`'s joins, for indexer parameter lists only (FMT-BREAK-058). It decides the same question for one list kind. I name it as the existing decision; how it is reused is not mine to say.
- **Narrower option.** None that meets 1A and 2A.

### Output questions

_None._ Every visible output in *Breaking inputs* is covered by answer 1A or 2A (one line once no line break remains), or demanded by unchanged requirements:
- FMT-BREAK-013 for the chain-layout line break;
- FMT-BREAK-014 and FMT-PIPE-004 for the index lists, all four holders and gaps of group 3.

The latter extends decision 4 beyond `e[e.⏎B,⏎y]`, on the same grounds.

### Internal choices

1. **FMT-BREAK-061, third bullet.** It says a line break the join leaves inside the element remains "in two cases": a later link that keeps its line, and a comment in front of the first link. There is a third: a line break the chain layout *writes* in front of a later link of a wrapped chain (SHARED-CHAIN-005). `M(e⏎.G().H(), y)` becomes `M(e.G()⏎   .H(),⏎  y)`, today and afterwards.
   - The sentence "laid out on the lines its elements have once those joins are made" can be read as counting only the removed line breaks. That reading gives `M(e.G()⏎.H(), y)`, which FMT-BREAK-013 forbids, so only one output is consistent.
   - Recommendation: state that the line breaks the chain layout writes count, as FMT-BREAK-022's second bullet does for its constructs, and add `M(e⏎.G().H(), y)` to the third example. This is spec wording only; the output is fixed by FMT-BREAK-013.
2. **"Every other join … already leaves its list on one line"** is false as a general statement. The sentence appears in FMT-BREAK-061's `Why:` and in the change doc's *What*. The FMT-BREAK-027 join behind a parameter's attribute list keeps its list wrapped:
   - `void P([A]⏎int a, int b)` becomes `void P([A] int a,⏎       int b)`;
   - `M(([A]⏎int a) => a, y)` becomes `M(([A] int a) => a,⏎  y)`.

   The code does this on purpose (the remark at `HasElementSplitSignal`), and FMT-BREAK-012's enumeration does not count that join. Recommendation: name the joins the sentence means instead of "every other". No visible change.
3. **The change doc's element-access section** lists only `e[e.⏎B,⏎y]`. Recommendation: list the class from group 3, meaning every FMT-BREAK-014 holder and every join gap. No visible change.
4. **FMT-BREAK-061's examples.**
   - They show a call, an object creation, method parameters, and an attribute. FMT-BREAK-047, its model, has an example for every `ArgumentListSyntax` owner. Recommendation: let the tests cover group 1; an owners example in the spec is optional.
   - The list of positions in the element omits an array initializer and a query clause, which FMT-BREAK-059 names for its own join. Group 4 shows both become one line. Recommendation: name them, or leave them to the "wherever" sentence; either way no output changes.

### Issue goals

#2060 is `agent-filed`.
- "Chosen output is a requirement in the spec": met (FMT-BREAK-061).
- "Covered by regression tests for each input above under both line endings": keep. `AssertRuleResult` runs LF, CRLF, and a second pass.

The scope grew to parameter lists and attribute argument lists by answer 2A. That was the maintainer's decision, so it is not a dropped goal. Nothing to drop.

### Architecture findings

**One decision, three judgments, many statements.** The decision is whether an element of a list spans lines once the line-break phase is done. `LineBreakListRewriter` makes it before `ChainLineBreakRewriter` and `AttributeTargetFormattingRewriter` run in the same pass, and it does so three different ways:
- **Argument, attribute-argument, and parameter lists:** `HasElementSplitSignal`. An element counts if it spans lines as written, or after attribute formatting.
- **Index lists:** `CanSafelyCollapseBracketedArguments` → `IsMultiLineAfterAttributeFormatting`. An element counts if it spans lines as written and still spans them after attribute formatting.
- **Indexer parameter lists:** `IsMultiLineAfterLaterIndexerParameterJoins`. An element counts if it spans lines after attribute formatting and after the chain joins.

Only the third counts the chain joins. Group 3 and #2060's input are the members where the three disagree.

In the spec, the same rule, "judged once … joined", is restated per join:
- on `main`: FMT-BREAK-012, 014, 018, 039, 040, 041, 046, 047, 053, 056, 058, and 059;
- on the branch: FMT-BREAK-061 as well.

The enumerations have already drifted:
- FMT-BREAK-012's names the joins of FMT-BREAK-015, 016 (via 047), and 059, but not those of 039 to 056, which the code applies and which state their own effect;
- FMT-BREAK-014's omits FMT-BREAK-015.

Structural causes (`findings.md`): one decision owned in several places, and one rule stated in more than one place. It is a defect of the run's issue, so it is the run's finding.

Class members, enumerated:
- the joins made after the list decision are the three chain gaps and the FMT-BREAK-027 parameter-attribute join;
- the chain gaps are in the run;
- the attribute join is counted as a wrap on purpose for FMT-BREAK-012 lists.

So a single shared judgment would change that case's visible output, which is outside the run (*Follow-up candidates* 1). The lead decides how to proceed.

Question 10 does not apply: no node-level entry point and no code fix changes.

### Follow-up candidates

1. **Output question, outside the run (same class): a parameter's attribute list joined inside a list element.**

   Input (`/tmp/skeptic-ljw/in5/i.cs`, `j.cs`, compiled):

   ```csharp
   using System;

   class A : Attribute
   {
   }

   class C
   {
       void P([A]
           int a, int b)
       {
       }

       void M(Func<int, int> f, int b)
       {
       }

       void N(int y)
       {
           M(([A]
               int a) => a, y);
       }
   }
   ```

   Before (`main`, stable):

   ```csharp
       void P([A] int a,
              int b)
       {
       }
   ```
   ```csharp
           M(([A] int a) => a,
             y);
   ```

   After, A (recommended):

   ```csharp
       void P([A] int a, int b)
       {
       }
   ```
   ```csharp
           M(([A] int a) => a, y);
   ```

   After, B: the output under Before, unchanged.

   Why A: the same list then gets one layout whichever join removed its only line break, as answer 1A decided for the member access and FMT-BREAK-058 already does for indexer parameters.

   Related pinned test: `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (FMT-STRUCT-029) asserts that a line break between *merged* lists (`([A]⏎[B] int x, int y) => x`) wraps both lists. The follow-up has to decide whether that case goes with this one.
2. **Out-of-scope find, likely rare.** A `/** */` comment on its own line in front of a chain's first link inside an argument gets a blank line inserted in front of it: `M(e⏎/** c */ .B, y)` becomes `M(e⏎⏎  /** c */ .B,⏎  y)`, stable. I did not check which spec decides it. A documentation comment inside an expression is a rare shape. Low value; the lead decides whether to file it.

## thoenissen/Reihitsu#2061

### Premise

The issue asked an output question. The maintainer answered B (recorded in the issue body), and FMT-BREAK-022's first bullet on `main` states it. Today's output equals the issue's Before (01-spec-author ran all six inputs twice), so nothing is left to change. It is reachable through the CLI and whole-document formatting.

The triage comment's condition ("if the two do not share one mechanism, move to 1.8.0") does not matter now: #2061 needs no production change, only coverage.

### Mechanism and candidates
_N/A._ No change.

### Breaking inputs

Coverage check for the issue's six inputs. Each pinned test uses `AssertRuleResult`, which covers LF, CRLF, and a second pass.

| Input | Pinned by |
|---|---|
| `int[] a = [x⏎+= 1, y]` | `LineBreakRequirementTests.SpecExampleCollectionWrappedOnlyAtAJoinedGapKeepsOneElementPerLine` (`int[] d = [x⏎+= 1, y]`) |
| `int[] c = [Id(out⏎var z), y]` | same test (`[Ov(out⏎var z), y]`) |
| `object[] o = [new⏎E(), y]` | `LineBreakRequirementTests.CollectionWrappedOnlyAtFurtherJoinedGapsKeepsOneElementPerLine` (`D[] n = [new⏎D(), null]`) |
| `int[] d = [x.⏎GetHashCode(), y]` | The gap behind the dot is pinned by `[e.⏎B, y]` in the first test. The variant with an invocation behind the name: none found. It is the same gap with an attached argument list on the name's line; the test implementer decides whether it is a cell of its own |
| `var b = new[] { x⏎+= 1, y }` (the comparison input, FMT-BREAK-046) | None found. `ArrayInitializerBraceLineTests.SpecExampleBracesAreDecidedOnTheLinesTheOtherRulesLeave` pins the cast join `new[] { (int)⏎y }`, not the assignment join |
| `M([x⏎+= 1, y], y)` | `AssignmentInsideArgumentListTests.SpecExampleRemainingLineBreakKeepsListOneArgumentPerLine` |

FMT-BREAK-061's third example adds `M([e.⏎B, y], y)` as the other side of the new requirement.

### Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter | Must stay (answer B) |
| Spec FMT-BREAK-022 | Must stay; it already states B |
| Tests | Add only the inputs no test pins (above) |
| Analyzers, code fixes, rule pages, CLI | Not involved |

### Refuse option
_None._ Answer B is itself the refusal of the requested change, and it is already today's behavior.

### Output questions
_None._ Answered (B).

### Internal choices
_None._

### Issue goals

#2061 is `agent-filed`. Its title and recommendation A are superseded by the maintainer's answer B. "Chosen output is a requirement in the spec" is met by FMT-BREAK-022. "Regression tests for each input under both line endings" holds for four inputs, and two need a test, or a judgment that an existing test covers the cell (table above). The PR closes the issue as answered B. No visible output is in question.

### Architecture findings
_None._ The construct is judged on the lines as written by decision; FMT-BREAK-022 states this once.

### Follow-up candidates
_None._

## Whole run

No build or test run beyond `scripts/compile-fixture.sh`, `scripts/format.sh`, and `scripts/apply-fix.sh` on the fixtures named above. No repository file other than this handover was changed.
