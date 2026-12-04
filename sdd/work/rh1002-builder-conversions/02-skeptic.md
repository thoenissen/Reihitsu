Role: skeptic
Commit: 165fe9b
Verdict: output question

The prompt says option A is a proposal, not a maintainer answer. I reached that on my own: the decision comment on thoenissen/Reihitsu#2030 ends with the agent footer, so `sdd/policy.md` (*Issue intake*) treats it as agent text. The prompt carried no intended fix and no hoped-for verdict.

## Premise

The issue is real. The caller is the analyzer itself, which runs on user code in the build and the IDE; nothing else is involved. Every builder conversion is reported today, through every call form that can bind to the builder overloads.

Evidence: I wrote a temporary test in a detached worktree (`git worktree add --detach /tmp/skeptic-wt HEAD`, removed afterwards; the shared tree was not touched) and ran `scripts/test.sh --project analyzer --filter "FullyQualifiedName~SkepticProbeTests"`. It passed, `Passed: 1`, so today's output is exactly the 22 marked spans, no more and no fewer. Fixture (`Verify(source, Diagnostics(RH1002…DiagnosticId, MessageFormat, 22))` on `RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer`):

```csharp
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

struct S
{
}

struct E : System.IEquatable<E>
{
    public bool Equals(E other) => true;
    public override int GetHashCode() => 0;
}

class C
{
    ImmutableHashSet<S>.Builder _field;

    void M(IEqualityComparer<S> comparer, ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder, ImmutableHashSet<S> set, ImmutableHashSet<E>.Builder equatableBuilder, ImmutableDictionary<int, S>.Builder valueBuilder)
    {
        var builder = ImmutableHashSet.CreateBuilder(comparer);
        var a1 = builder.{|#0:ToImmutableHashSet|}();
        var a2 = ImmutableDictionary.CreateBuilder<S, int>(comparer).{|#1:ToImmutableDictionary|}();
        var a3 = ImmutableHashSet.{|#2:CreateBuilder<S>|}().{|#3:ToImmutableHashSet|}();
        var a4 = setBuilder.{|#4:ToImmutableHashSet|}();
        var a5 = ImmutableDictionary.{|#5:ToImmutableDictionary|}(mapBuilder);
        var a6 = ImmutableHashSet.{|#6:ToImmutableHashSet|}(setBuilder);
        var a7 = setBuilder?{|#7:.ToImmutableHashSet()|};
        var a8 = setBuilder.{|#8:ToImmutableHashSet<S>|}();
        var a9 = ImmutableHashSet.{|#9:ToImmutableHashSet|}(builder: setBuilder);
        var a10 = _field.{|#10:ToImmutableHashSet|}();
        var a11 = set.ToBuilder().{|#11:ToImmutableHashSet|}();
        var b1 = setBuilder.{|#12:ToImmutableHashSet|}(EqualityComparer<S>.Default);
        var b2 = mapBuilder.{|#13:ToImmutableDictionary|}(EqualityComparer<S>.Default);
        var b3 = setBuilder.ToImmutableHashSet(comparer);
        var b4 = mapBuilder.ToImmutableDictionary(comparer);
        var b5 = mapBuilder.{|#14:ToImmutableDictionary|}(kv => kv.Key, kv => kv.Value);
        var b6 = setBuilder.{|#15:ToFrozenSet|}();
        var b7 = setBuilder.{|#16:ToHashSet|}();
        IEnumerable<S> sequence = setBuilder;
        var b8 = sequence.{|#17:ToImmutableHashSet|}();
        var b9 = ((IEnumerable<S>)setBuilder).{|#18:ToImmutableHashSet|}();
        var b10 = mapBuilder.{|#19:ToImmutableDictionary|}((IEqualityComparer<S>)null);
        var c1 = setBuilder.ToImmutable();
        var c2 = equatableBuilder.ToImmutableHashSet();
        var c3 = valueBuilder.ToImmutableDictionary();
        var c4 = mapBuilder.{|#20:ToImmutableDictionary|}(kv => kv.Key, kv => kv.Value, EqualityComparer<S>.Default);
        var c5 = set.{|#21:ToImmutableHashSet|}();
    }
}
```

Why it is reported: `CheckIfDiagnosticShouldBeReported` (analyzer lines 134–157) accepts both builder overloads. Their containing type is relevant, their names are in `_relevantMethodNames`, they have no comparer parameter, and `GetEqualityComparisonType` returns their first type argument `S`.

Runtime evidence for the premise. I ran a .NET 11 file-based app with `dotnet run probe.cs` in `/tmp/skeptic-rt`, outside the repository and since deleted. It used a builder created with a counting custom comparer, filled with 100 elements:
- `sb.ToImmutableHashSet()`, `sb.ToImmutableHashSet<int>()`, `ImmutableHashSet.ToImmutableHashSet(sb)`, `ImmutableHashSet.ToImmutableHashSet(builder: sb)`, and `nb?.ToImmutableHashSet()` each return the same instance as `sb.ToImmutable()`: `True` ×5. The dictionary forms `mb.ToImmutableDictionary()`, `ImmutableDictionary.ToImmutableDictionary(mb)`, and `mb.ToImmutableDictionary<int, int>()` print `True` ×3.
- Converting a freshly filled builder of each kind printed `comparer calls: 0`. Both results kept the builder's comparer (`True`, `True`).
- `((IEnumerable<int>)sb).ToImmutableHashSet()` is **not** the same instance (`False`). It binds to the sequence overload and builds a new set with the default comparer.
- Reflection over the public static methods of `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, `FrozenDictionary`, and `Enumerable` finds exactly two methods that take a `Builder`: `ImmutableHashSet.ToImmutableHashSet[TSource](Builder)` and `ImmutableDictionary.ToImmutableDictionary[TKey,TValue](Builder)`. This confirms the spec author's sibling claim.

So the two builder overloads hash nothing. They return the builder's `ToImmutable()` result, and RH1002 has never reported `ToImmutable()`. RH1002-001's `Why:` ("these operations hash or compare the type many times") does not hold for them. Severity is a Warning that names an operation with no equality cost, so the report is justified as a behavior change. It is not a defect against an unchanged requirement: RH1002-001 as it stands demands today's output.

A related fact for the output question. A second temporary test used the same worktree, with `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer` on `void M(ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder, …)` plus `var builder = ImmutableHashSet.CreateBuilder<S>();` and its conversion. It failed `Verify(source)` with two RH1001 diagnostics, at `(10,29)` and `(10,72)`: the `S` in each parameter's `ImmutableHashSet<S>` and `ImmutableDictionary<S, …>`. RH1001 reports a builder received as a parameter or a field at its declared type, and that report does not depend on this change. A builder in a `var` local is not reported by RH1001.

## Mechanism and candidates

_N/A._ This is a behavior change, not a bug.

## Breaking inputs

The failure classes that reach the change:
- **FC-002.** The qualifier is "binds to the builder overload", not "the receiver is a builder". Cells b1, b2, b5, b8, b9, b10, and c4 above have a builder receiver, or a builder argument, and bind to sequence overloads.
- **FC-003.** Both sides of that boundary need tests.
- **FC-016.** Siblings: the set and the dictionary, and every call form.
- **FC-031.** The analyzer's XML summaries state its reporting conditions.

FC-013 and FC-014 do not apply: RH1002 has no code fix, and no formatter phase judges this construct.

Matrix *Parents of the handled node*. The rule handles `InvocationExpressionSyntax`. The new decision reads only the bound method symbol, so the parent kind does not reach it.
- Call-form axis, from the dispatch switch in `IsRelevantMethodName`: `MemberAccessExpressionSyntax` (extension call and static call), `MemberBindingExpressionSyntax` (`?.`), `IdentifierNameSyntax`, and `GenericNameSyntax`. The last two cannot bind to the builder overloads. I compiled `using static System.Collections.Immutable.ImmutableHashSet;` + `return ToImmutableHashSet(setBuilder);` with `scripts/compile-fixture.sh /tmp/skeptic-fx`, which printed `UsingStatic.cs(12,16): error CS0103: The name 'ToImmutableHashSet' does not exist in the current context`. Extension methods are not imported as simple names. The same file with `setBuilder.ToImmutableHashSet()` compiles.
- Nesting axis: a builder conversion inside another conversion, `setBuilder.ToImmutableHashSet().ToImmutableHashSet()`. The outer call binds to the sequence overload on `ImmutableHashSet<S>`, the case of c5.
- Form axis: a chain spanning two lines. The location is unaffected, but the cell is cheap.

Candidate inputs for the test implementer. I searched `RH1002…AnalyzerTests.cs` for `Builder`, `ToImmutableHashSet`, and `ToImmutableDictionary`; no existing test pins any builder conversion, so each cell below is "none found" unless stated. The outputs are those of option A. The output question decides them.

Not reported under A (all reported today):
1. Local builder created with a custom comparer, extension call (a1, the issue's input).
2. Chain `CreateBuilder<S, int>(comparer).ToImmutableDictionary()` (a2, the issue's input), on one line and split over two lines.
3. `CreateBuilder<S>().ToImmutableHashSet()`, and the dictionary counterpart: the creation stays reported and the conversion does not (a3). The creation alone is pinned by `VerifyEveryListedMethodIsReported`.
4. A parameter builder, extension call, for the set and the dictionary (a4).
5. Static calls `ImmutableHashSet.ToImmutableHashSet(setBuilder)` and `ImmutableDictionary.ToImmutableDictionary(mapBuilder)` (a5, a6). The spec example only has the dictionary form.
6. A static call with a named argument, `builder: setBuilder` (a9).
7. Null-conditional `setBuilder?.ToImmutableHashSet()` and `mapBuilder?.ToImmutableDictionary()` (a7).
8. Explicit type arguments, `setBuilder.ToImmutableHashSet<S>()` and `mapBuilder.ToImmutableDictionary<S, int>()` (a8).
9. A field receiver (a10), and `set.ToBuilder().ToImmutableHashSet()` (a11).

Still reported under every option:
10. A sequence overload on a builder with a comparer that is not custom: `EqualityComparer<S>.Default` (b1, b2) and `(IEqualityComparer<S>)null` (b10).
11. A selector overload on a dictionary builder, `ToImmutableDictionary(kv => kv.Key, kv => kv.Value)`, without a comparer and with a non-custom key comparer (b5, c4).
12. A builder seen as a sequence: a local typed `IEnumerable<S>`, and a cast (b8, b9). The runtime probe shows these rehash.
13. Other conversions of a builder: `ToFrozenSet()` and `ToHashSet()` (b6, b7).
14. An immutable collection rather than a builder, `set.ToImmutableHashSet()` (c5), including the nested cell above.

Not reported before and after:
15. A sequence overload on a builder with a custom comparer (b3, b4). Similar comparer calls are pinned by `VerifyComparerOverloadsAreExempt`, but not on a builder receiver.
16. A builder of a struct with equality members, and a dictionary builder whose struct is only the value (c2, c3).
17. `setBuilder.ToImmutable()` (c1). It is not in the name list, so it was never reported.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer `RH1002…Analyzer` | Must change under A. Under B, nothing changes beyond the spec. |
| Code fix | Not involved (RH1002 has none) |
| Fix All | Not involved |
| Formatter | Not involved |
| `Reihitsu.Core` | Not involved. `rg -i builder src/Reihitsu.Core src/Reihitsu.Analyzer/Base` finds no helper that recognizes these overloads. |
| RH1001 | Must stay. It keeps reporting builder-typed declarations, as the probe above shows. |
| Rule page `documentation/rules/RH1002.md` | Must stay (`create-rule-doc` keeps rule-specific exceptions off the page). See the follow-up candidate about the page's existing exception paragraphs. |
| Spec / change doc | Must change: see *Internal choices* 1–2 |
| Tests | Must change: new tests tagged RH1002-007 for the candidates above |

## Refuse option

Refusing means keeping today's output: every builder conversion stays reported, which is option B of the output question. It costs no production lines. The requested change is small: one extra condition on the bound method, with no new type and no new mechanism. The input class is not rare. Converting a builder with `ToImmutableHashSet()`/`ToImmutableDictionary()` is ordinary code.

Declaring a shape unsupported is not an option. This is an analyzer change; it touches no formatter phase and no code fix, so there is no shape for the precheck to refuse.

A narrower option is C of the output question: exempt only a conversion whose receiver visibly comes from `CreateBuilder` with a custom comparer, which is the literal scope of the issue's title ("a builder that keeps its own comparer"). Its costs:
- The analyzer must follow a local to its initializer.
- It cannot judge parameters, fields, or `ToBuilder()`.
- It keeps a second diagnostic for one cost when a builder is created without a comparer.

No existing helper makes this decision.

## Output questions

The visible changes the change doc lists are all in question. No maintainer answer covers them: the issue comment is agent text. The issue's own option A also covers only builders "that keep their own comparer", while the spec generalizes to every builder. I recommend asking one question.

````markdown
**1 · RH1002 · Types used for equality comparison must implement equality members — converting an immutable builder**

Input:
```csharp
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;

struct S
{
}

class C
{
    void M(IEqualityComparer<S> comparer, ImmutableHashSet<S>.Builder setBuilder, ImmutableDictionary<S, int>.Builder mapBuilder)
    {
        var builder = ImmutableHashSet.CreateBuilder(comparer);
        var set = builder.ToImmutableHashSet();
        var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
        var defaultSet = ImmutableHashSet.CreateBuilder<S>().ToImmutableHashSet();
        var fromParameter = setBuilder.ToImmutableHashSet();
        var fromStaticCall = ImmutableDictionary.ToImmutableDictionary(mapBuilder);

        // neighbours: the same names on a builder, but building a new collection
        var rehashed = setBuilder.ToImmutableHashSet(EqualityComparer<S>.Default);
        var frozen = setBuilder.ToFrozenSet();
        var direct = setBuilder.ToImmutable();
    }
}
```

Before (`main`):
```csharp
var set = builder.{|RH1002:ToImmutableHashSet|}();
var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).{|RH1002:ToImmutableDictionary|}();
var defaultSet = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}().{|RH1002:ToImmutableHashSet|}();
var fromParameter = setBuilder.{|RH1002:ToImmutableHashSet|}();
var fromStaticCall = ImmutableDictionary.{|RH1002:ToImmutableDictionary|}(mapBuilder);
var rehashed = setBuilder.{|RH1002:ToImmutableHashSet|}(EqualityComparer<S>.Default);
var frozen = setBuilder.{|RH1002:ToFrozenSet|}();
var direct = setBuilder.ToImmutable();
```

After, A (recommended) — no conversion of a builder into its own collection is reported, however the builder was made:
```csharp
var set = builder.ToImmutableHashSet();
var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
var defaultSet = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}().ToImmutableHashSet();
var fromParameter = setBuilder.ToImmutableHashSet();
var fromStaticCall = ImmutableDictionary.ToImmutableDictionary(mapBuilder);
var rehashed = setBuilder.{|RH1002:ToImmutableHashSet|}(EqualityComparer<S>.Default);
var frozen = setBuilder.{|RH1002:ToFrozenSet|}();
var direct = setBuilder.ToImmutable();
```

After, B — unchanged: every line stays as in *Before*.

After, C — only a builder visibly created with a custom comparer in the same method is exempt:
```csharp
var set = builder.ToImmutableHashSet();
var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
var defaultSet = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}().{|RH1002:ToImmutableHashSet|}();
var fromParameter = setBuilder.{|RH1002:ToImmutableHashSet|}();
var fromStaticCall = ImmutableDictionary.{|RH1002:ToImmutableDictionary|}(mapBuilder);
var rehashed = setBuilder.{|RH1002:ToImmutableHashSet|}(EqualityComparer<S>.Default);
var frozen = setBuilder.{|RH1002:ToFrozenSet|}();
var direct = setBuilder.ToImmutable();
```

In every option, RH1001 still reports `S` in the two parameter types `ImmutableHashSet<S>.Builder` and `ImmutableDictionary<S, int>.Builder`. The three neighbour lines are the same in every option, and the list of exempt calls in A is complete: `ToImmutableHashSet` and `ToImmutableDictionary` called with only the builder.

Why A: these two calls return the builder's own collection without hashing anything, exactly like `ToImmutable()`, which was never reported; the builder's comparer is already judged where it is created (RH1002) or declared (RH1001).
````

## Internal choices

1. **Narrow the wording of the RH1002-001 pointer and the RH1002-007 title.** "A call that converts an immutable builder is not reported" and "Conversions of an immutable builder are not reported" read wider than RH1002-007's normative text. `setBuilder.ToFrozenSet()`, `setBuilder.ToHashSet()`, and the sequence overloads on a builder are also conversions of a builder, and they stay reported. The normative text of RH1002-007 settles it, so the output is the same either way, but the title and the pointer invite the wrong reading. Recommendation: name the two builder overloads in both places, for example "A call that binds to the builder overload of `ToImmutableHashSet` or `ToImmutableDictionary` is not reported, as RH1002-007 states".
2. **The change doc misattributes the decision.** Its *Decisions* section says "The maintainer chose option A … (triage, 2026-11-29)", and *Alternatives considered* says "rejected by the maintainer's decision". No maintainer decision exists yet. The spec author's `Output questions: None` rests on the same misreading. Recommendation: rewrite both sections from the maintainer's answer to the question above, and keep `Status: Draft` until then. Under C, RH1002-007 and changes 2 and 3 of the change doc are rewritten. Under B, the change doc and RH1002-007 are withdrawn and the issue is closed with today's behavior.
3. **The `Why:` of RH1002-007 could carry the stronger fact.** The two overloads return the builder's `ToImmutable()` result: the same instance, zero comparer calls in the probe. RH1002 does not report `ToImmutable()`, so reporting the static conversion would be the only report on an operation that costs nothing. Recommendation: add it. It is wording only.
4. **Where RH1002-007 sits.** It comes between RH1002-004 and RH1002-005. This matches the order `sdd/README.md` prescribes (what is reported, what is not, where the diagnostic is). No change is needed.

## Issue goals

The issue is `agent-filed`.
- **Proposed solution, option A.** Keep it as the recommendation, but it is a proposal, so it is the output question above, not a decided goal. The issue's A is literally scoped to "a builder that keeps its own comparer". The spec's generalization to every builder (changes 2 and 3) is a visible difference, and option C of the question covers it.
- **"Done when: a test covers each converted builder form above."** Keep it, but it is too narrow for the boundary. The candidates in *Breaking inputs*, the still-reported neighbours included, are the ones that matter. Widening it changes no visible output.
- **"This touches requirement RH1002-001 … and needs a change doc."** Correct; no change.

## Architecture findings

_None._ The exemption is one decision with one owner, the RH1002 analyzer. RH1001 judges the declared type, a different construct, and does not decide this.

## Follow-up candidates

- **The RH1002 rule page breaks `create-rule-doc`'s rule against rule-specific exceptions.** This is a pre-existing inconsistency outside this run. `documentation/rules/RH1002.md` carries two exception paragraphs: `Contains` on a dictionary, and `Contains`/`SequenceEqual` only on `Enumerable`. `create-rule-doc` says rule-specific exceptions are not written on the rule page. The page now lists `ToImmutableHashSet`/`ToImmutableDictionary` as covered but documents only the `Contains` exceptions, so a reader sees one exception class and not the other. Whether to move the existing paragraphs into the spec or to state the builder exception on the page as well changes a rule page, a visible surface. It is an output question for a follow-up issue, not for this run.
