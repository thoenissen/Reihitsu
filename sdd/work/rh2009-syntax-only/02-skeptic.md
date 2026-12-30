Role: skeptic
Commit: f1230e4
Verdict: output question (two, below); otherwise proceed after the spec corrections under *Breaking inputs*, S1 to S4

Ran on this branch, whose `src/` and `tests/` equal `main`. Prompt and handovers carried no intended fix beyond the decided answers.

## Premise

Real, and reached: `dotnet build` and the Playground run the analyzer on ordinary code. `scripts/apply-fix.sh --diagnostics-only RH2009 <dir> --config <limit 3>`, LF and CRLF alike, on the change doc's first table (each body `if (_a) { while (COND) { } }`): `_a & _b` 4, `_a && _b & _c` 5, `_a && (_b | _c) && _a` 6, `(_a && _b) & (_b && _c)` 6, enum `(x & y) != 0` not reported. This matches the *Before* column.

The draft follows answers 1 to 4. Cases it lists that no answer names:

| Case | Settled by |
|---|---|
| `(_a && _b) & (_b && _c)`: 6 to 5 | the unchanged sentence of RH2009-003, "any other expression between two of them … starts a new tree". Answer 2 only shows a `&` as an operand of `&&`, which a reading that looks through the `&` would give too, so record it as a row under *Decisions taken* |
| `this.Save(n)` in a local function `Save`: 0 | answered pattern (decision 2); agreed |
| `(this)`, `this!`, `this?.`, and the two shapes in question 1 | nothing; question 1 |
| `[GeneratedCode]` on a `partial` member | nothing; question 2 |

"A total that changes for this reason gets lower, never higher" holds: a run of `&`, `|`, `^` always scored at least 1, and the operator behind it was already charged as a change of operator.

## Mechanism and candidates

_N/A._ (behavior change), except for the defect S1.

## Breaking inputs

### S1 — Marked properties, indexers, and events with accessor bodies have notes on `main` (defect)

`01-spec-author.md` says a marked property and event have no notes today, and the change doc says which marked code has notes "stays the same". For accessor bodies the first is wrong. PLAY-021 on `main` already demands no notes ("A marked property or field has no notes either"; no notes on code RH2009 does not judge because it is generated).

```csharp
using System.CodeDom.Compiler;

class C
{
    [GeneratedCode("tool", "1.0")]
    public int Marked
    {
        get
        {
            return _a ? 1 : 0;
        }
    }

    [GeneratedCode("tool", "1.0")]
    public int Arrow => _a ? 1 : 0;

    private bool _a;
}
```

`PlaygroundComplexityCounter.CountAsync` of `main` (Release build, called from a throwaway program with all .NET reference assemblies) gives `get: total 1` and `+1 ?:`; nothing for `Arrow`. Observed mechanism: for an accessor of a marked property, indexer, or event, the compiler runs RH2009's node action, so the page's callback gets a judgment, and then drops the diagnostic. The page shows what the callback gets.

The class, each cell with a complexity of 3 at limit 1, the page's counter against `--diagnostics-only`; the file compiles:

| Marked declaration | Notes on the page | RH2009 reports |
|---|---|---|
| property: `get`, `set`, block or arrow body | **yes** | no |
| indexer: `get` with a body | **yes** | no |
| event: `add`, `remove` | **yes** | no |
| local function inside such an accessor | **yes** | no |
| `partial` property, indexer, or event with accessor bodies, marked on either part (`partial` indexer and event: checked on the defining part) | **yes** | no |
| expression-bodied property or indexer; property or field initializer | no | no |
| the accessor itself; a method, and a local function in it; a type with one part, a nested type in it | no | no |
| a type with several parts | yes | yes (intended, PLAY-021) |

The five bold rows fail. Same result with and without .NET types, so the download does not matter. The unchanged requirement decides the output, so nothing visible is in question. The defect is not caused by the run, but the run changes this counter and restates this requirement. Recommendation: take it in as an adjacent fix with one test per bold row. Otherwise it is the follow-up candidate below. Either way the texts must stop claiming today's page is right here.

### S2 — PLAY-022 and change doc, section 5: the `partial` shape is stated by the wrong cause

The draft: "a `partial` method, property, or indexer", "where the parts write another .NET type in two ways … the page cannot match them". Checked with the analyzer's callback, once with the reference assemblies and once with source declarations of the attribute and the keyword types only. Every shape has the mark on the defining part alone.

| The parts differ in the spelling of | Notes without the types |
|---|---|
| a method parameter: `List<int>` / `System.Collections.Generic.List<int>`; `DateTime` / `global::System.DateTime`; `ref DateTime` / `ref System.DateTime`; the second of two parameters | yes, new |
| a method parameter with C# syntax of its own: `int?` / `Nullable<int>`; `(int, int)` / `ValueTuple<int, int>` | yes, new |
| an indexer parameter (expression body) | yes, new |
| a **constructor** parameter: `partial K(System.TimeSpan v)` / `partial K(TimeSpan v)` | yes, new; **missing from the draft** |
| a method's return type; a property's type; a constraint | **no, as today; the draft says yes** |
| an alias: `System.DateTime` / `D` with `using D = System.DateTime;` | **no, as today; the draft says yes** |
| a keyword type: `System.Int32` / `int` | no, as today |

The fixture for most rows; it compiles. With the types nothing is judged; without them `K`, `Global`, `Second`, `Null`, and the indexer are:

```csharp
using System;
using System.CodeDom.Compiler;
using D = System.DateTime;

partial class K
{
    [GeneratedCode("t", "1")] public partial K(System.TimeSpan v);
    [GeneratedCode("t", "1")] public partial int Global(global::System.DateTime v);
    [GeneratedCode("t", "1")] public partial int Second(int a, System.TimeSpan b);
    [GeneratedCode("t", "1")] public partial int Null(int? v);
    [GeneratedCode("t", "1")] public partial int this[System.TimeSpan i] { get; }
    [GeneratedCode("t", "1")] public partial int Alias(System.DateTime v);
    [GeneratedCode("t", "1")] public partial System.DateTime Return(int v);
    [GeneratedCode("t", "1")] public partial System.DateTime Type { get; }
    public partial int Body(System.DateTime v);
}

partial class K
{
    public partial K(TimeSpan v) { }
    public partial int Global(DateTime v) { return 1; }
    public partial int Second(int a, TimeSpan b) { return 1; }
    public partial int Null(Nullable<int> v) { return 1; }
    public partial int this[TimeSpan i] => 1;
    public partial int Alias(D v) { return 1; }
    public partial DateTime Return(int v) { return default; }
    public partial DateTime Type => default;
    [GeneratedCode("t", "1")] public partial int Body(DateTime v) { return 1; }
}
```

The shared cause: the compiler matches the two parts by their parameter types, and the page cannot see that two spellings of a parameter's .NET type are one type. So the class is every `partial` member with parameters. A property is not a member of it, and only a parameter's type counts. A restatement by that cause changes no output of the draft.

### S3 — RH2009-003: what does not change the receiver or the name is a list

"A `this` in parentheses, before a `!`, or in front of `?.`" lists shapes. The cause: parentheses, `!`, and `?.` change neither which name is called nor on what. The list leaves out parentheses around the called name, `(this.M)(n)`, which compiles and scores the point today (question 1). `M!(n)` and `(M!)(n)` do not compile (CS8598), and `(M)(n)` is a cast to the parser; none of them needs a rule.

### S4 — Smaller wording gaps, no output changes

- "own name" does not say that `@Save`, `Save`, and `\u0053ave` are one name. `void @Verbatim(int n)` calling `Verbatim(n - 1)`, and `Escaped` calling `\u0045scaped(n - 1)`, have the point today; comparing written texts would lose it.
- RH2009-008, "as the build's preprocessor symbols leave it": a `#define` at the top of the file is outside the declaration and not the build's. "As the preprocessor symbols in effect leave it" covers both.
- PLAY-022 and the guide state preprocessor symbols from one side: "code that `#if NET` holds counts as absent". The page also counts code that a project excludes (`#else`, `#if !NET`). Cause: the page reads every `#if` with no symbol but those the code defines.
- PLAY-022, "in three places", is a closed count. A project can also switch the rule off or suppress it, and the page still shows the red note. Drop the count, or limit it to totals and judged members.

### Failure classes

FC-001/FC-002 (the receiver "is `this`", "explicit interface"), FC-003 (both sides of each receiver row), FC-016 (S1, S2), FC-023 (S4), FC-024 (`partial`, explicit implementations), FC-027, FC-031 (summaries in the walker, the counter, and `Home.razor.cs` speak of `bool`, symbols, and the download), FC-034, FC-046. No code fix and no formatter phase is touched, so the trivia, rewrite, stability, and unsupported-shape classes do not reach it.

### Candidate inputs

Dispatch: `VisitInvocationExpression` (`InvocationExpressionSyntax.Expression`), `VisitBinaryExpression` (`BinaryExpressionSyntax`), `OnMember`. "Existing" names tests of `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests` unless stated. Points are for recursion.

| Input | After | Existing test |
|---|---|---|
| `M(n)`, `this.M(n)`, two calls, in a lambda, method group, inside a local function | 1, 1, 1, 1, 0, 0 | `OnlyAnInvocationOfTheMemberItselfIsRecursion` |
| `new C().M(n - 1)`; `M("text")` | 0; 1 | same test, values change |
| `new C().M(n - 1); M(n - 2)` | 1 | same test |
| `C.S(n)`; `G<T>(n)` | 0; 1 | `QualifiedAndGenericSelfCallsAreRecursion`, first value changes |
| `Left.Depth()`; same on another type | 0; 0 | `RecursionOnAnotherInstanceExample` changes; `SameNamedMemberOfAnotherTypeIsNotRecursion` |
| `Left?.M(n)`; `base.M(n)`; overload with another number of arguments; delegate parameter, local function named `M` | 0; 0; 1; 1; 1 | none found |
| `Save(n)` and `this.Save(n)` in `void IStore.Save(int n)`, also `static` | 0 | none found |
| `this.Visit(n)` in a local function `Visit`; `Walk(n)` in a `static` one | 0; 1 | none found; `RecursionOfLocalFunctionDoesNotCountTowardItsHolder` covers a direct call |
| `(this).M`, `this!.M`, `this?.M`, `(this.M)(n)`; other side `((C)this).M`, `(this as C).M` | question 1 | none found |
| `this?.Left?.M(n)`, `this?.Left.M(n)` (0) against `this?.M(n)?.ToString()` (1 under A) | the receiver nearest the name decides | none found |
| verbatim and escaped name | 1 | none found |
| extension method: `s.Ext()` 0, `ExtStatic(s)` 1; member of an `extension` block: `s.Block()` 0 (4 to 3), `BlockStatic(s)` 1 (3 to 4) | as shown | none found |
| unresolved name or argument; `dynamic` argument | 1 | none found |
| the first counting call is not the first call by the name, `Left.M(M(n))`; one, two, three calls | the token of the first counting call | `ComplexityNoteTests.RecursionStandsAtTheNameOfTheFirstCall` for one order only |
| parents of the call: statement, initializer, arrow body, argument, own argument `M(M(n))`, interpolation, `return`, receiver of a chain, `when`, query clause, switch arm | 1 | some by the tests above; the rest none found |
| `&`, `\|`, `^` on `bool`, `bool?`, integers, enums, a user-defined operator, undeclared operands | 0 | `LogicalOperatorSequencesAreCountedPerTree`, `SequencesOfLogicalOperatorsAndPatternCombinatorsExample`: the `bool` rows change; user-defined and undeclared: none found |
| `a && b & c`, `a && (b \| c) && a`, `(a && b) & (b && c)`, `a & (b && c)`, `a && (b & (c && d)) && e` | 1, 1, 2, 1, 2 sequences | none found |
| cost, long and deep end: `a & b & …`, `a && b && …`, `((((this)))).M()`, `this?.M().M()…` | linear, no stack exhaustion | `ComplexityNoteTests.LongAndDeepSequencesHaveOneNote` for logical sequences; the rest none found |
| S1's rows, S2's rows | above | S1: none found (`ComplexityJudgedCodeTests` marks methods, types, a local function); S2: none found |

The *After* values are derived from the draft and the answers, not run. Without the .NET types, whatever the page declares in their place is analyzed too: a constructor with a body in the declaration of `GeneratedCodeAttribute` got a judgment of its own, so the notes must hold only judgments of the pasted code (candidate input: every fixture, no extra row).

`base.VisitBinaryExpression` already recurses over `&` chains, and nothing in the change needs a deeper recursion.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH2009 analyzer, `CognitiveComplexityWalker`, `CognitiveComplexityJudgment` | must change |
| Which members are judged, nesting, RH2009-004, location, message, limit | must stay |
| Playground: counter, `Home`, unknown names, type download, project file | must change |
| Formatter, code fixes, Fix All, CLI | not involved |
| `Reihitsu.Core` | not involved; `StripNullable`, `GetInvokedName`, and `StripParentheses` belong to the walker, not to Core |
| Rule page, scoring guide | must change; the draft is right apart from S4 |
| Tests | must change; tests tagged PLAY-023 and PLAY-024 lose their requirement |

## Refuse option

Leaving the semantic model in place is decided against (answer 1). The change is a net deletion and adds no type or mechanism. The local refusals left are question 1, B, and question 2, B; B in question 2 keeps the download, its project targets, and its messages for one rare shape. Declaring other .NET types in the page to narrow question 2 is not worth it: any such list leaves the next type out (FC-044). No unsupported shape is an option; the formatter is not involved.

## Output questions

**1 · RH2009 · Methods should not exceed the complexity limit — the member's own call, written in an unusual way**

Input, limit 3; each method has 3 without the point for recursion:
```csharp
class C
{
    private readonly bool _a;

    void A(int n) { if (_a) { while (_a) { (this).A(n - 1); } } }
    void B(int n) { if (_a) { while (_a) { this!.B(n - 1); } } }
    void D(int n) { if (_a) { while (_a) { this?.D(n - 1); } } }
    void E(int n) { if (_a) { while (_a) { (this.E)(n - 1); } } }
    void F(int n) { if (_a) { while (_a) { ((C)this).F(n - 1); } } }
}
```

| Call | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `this.A(n - 1)` (decided) | 4, reported | 4, reported | 4, reported |
| `(this).A(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `this!.B(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `this?.D(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `(this.E)(n - 1)` | 4, reported | 4, reported | 3, not reported |
| `((C)this).F(n - 1)`, `(this as C).F(n - 1)` | 4, reported | 3, not reported | 3, not reported |
| `Left?.D(n - 1)` (decided) | 4, reported | 3, not reported | 3, not reported |

The rows are complete.

Why A: parentheses, `!`, and `?.` do not change what is called, so the call is still `this.` and the member's own name; a cast makes another receiver.

This replaces question 1 of `01-spec-author.md`; the rows for `(this.E)` and the casts are new. Every *Before* value was run.

**2 · Playground · `[GeneratedCode]` on one part of a `partial` member, when the page no longer downloads the .NET types**

As question 2 of `01-spec-author.md`, same input and options, with this table so that both sides of the boundary are right (S2):

| `[GeneratedCode]` on the part without a body | Before (`main`) | After, A (recommended): no download | After, B: keep the download |
|---|---|---|---|
| both parts write each parameter's type alike | no notes | no notes | no notes |
| the parts write a parameter's .NET type in two ways, `List<int>` and `System.Collections.Generic.List<int>`: method, constructor, expression-bodied indexer | no notes | the notes of the part with the body | no notes |
| the parts differ only in how they write the return type | no notes | no notes | no notes |
| the part with the body is marked | no notes | no notes | no notes |
| First tick of the checkbox, for every visitor | `Loading .NET type information…`, about 3 MB | the notes at once | `Loading .NET type information…`, about 3 MB |

Why A: only a rare shape changes, while the download costs every visitor who ticks the checkbox. I agree with the recommendation.

(Not part of the question: property, indexer, and event accessors, which show notes today against PLAY-021; see S1.)

## Internal choices

- S1 as an adjacent fix or a deferred entry: adjacent fix recommended. The run edits that component and its spec, and an unchanged requirement decides the output.
- S2, S3, S4: restate by the causes named there. S3 waits for question 1.
- RH2009-008 as a requirement of its own: agreed.

## Issue goals

- "The count needs no semantic model": keep; answers 1 to 4 decide it.
- Question 1's price note, "totals can only go down or stay", holds for `&`, `|`, `^`.
- The issue's Files list is not complete (`Home.razor.cs`, `PlaygroundComplexity.cs`, `Program` services, tests); it binds nothing.
- Nothing to drop. No goal change alters visible output.

## Architecture findings

_None._ S1 is one component that reads the wrong signal of the compiler, not two that own one decision.

## Follow-up candidates

- Only if S1 is not taken in: Playground, `[GeneratedCode]` on a property, indexer, or event with accessor bodies shows the notes of the accessors, against PLAY-021. Damages no user code; no corpus hit in `src/` (Scruffy not searched), so it is a rare shape for the deferred register.

The fixtures and the two throwaway programs lay in `/tmp/sk`, outside the repository.
