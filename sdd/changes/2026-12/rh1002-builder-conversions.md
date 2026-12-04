# RH1002 does not report the builder overloads of `ToImmutableHashSet` and `ToImmutableDictionary`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH1002-001 (changed), RH1002-007 (added) |

## What

RH1002 no longer reports a call that binds to `ImmutableHashSet.ToImmutableHashSet(ImmutableHashSet<T>.Builder)` or `ImmutableDictionary.ToImmutableDictionary(ImmutableDictionary<TKey, TValue>.Builder)`, the two overloads that take only an immutable builder and turn it into its own collection. This holds for an extension call on the builder and for a static call, and however the builder was created: with a custom comparer, without one, or received from elsewhere. A call on a builder that binds to another overload — the overloads of `ToImmutableHashSet` and `ToImmutableDictionary` that take a sequence, with or without a comparer — and the other conversions of a builder, such as `ToFrozenSet`, are reported as before when they pass no custom comparer (RH1002-001, SHARED-EQUAL-002).

In .NET 11, these two are the only static methods of `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, and `FrozenDictionary` that take a builder.

## Why

The two builder overloads take no comparer and return the builder's own collection: the same instance the builder's `ToImmutable()` returns, built without a single call of the comparer, with the comparer the builder was created with as its `KeyComparer`. This was verified by running the overloads on .NET 11. The conversion therefore hashes nothing and chooses no comparer of its own, like `ToImmutable()`, which RH1002 has never reported; the cost RH1002 reports belongs to the builder. RH1002 already judges the builder's comparer where the builder is created: `CreateBuilder` without a custom comparer is reported by RH1002-001. Reporting the conversion as well reports a cost the builder does not have when it was created with a custom comparer, and reports the same cost a second time when it was not (issue thoenissen/Reihitsu#2030).

## Visible output changes

1. A builder created with a custom comparer and converted:

   ```csharp
   using System.Collections.Generic;
   using System.Collections.Immutable;

   struct S
   {
   }

   class C
   {
       void M(IEqualityComparer<S> comparer)
       {
           var builder = ImmutableHashSet.CreateBuilder(comparer);
           var set = builder.ToImmutableHashSet();
           var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
       }
   }
   ```

   Before:

   ```csharp
   var set = builder.{|RH1002:ToImmutableHashSet|}();
   var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).{|RH1002:ToImmutableDictionary|}();
   ```

   After:

   ```csharp
   var set = builder.ToImmutableHashSet();
   var map = ImmutableDictionary.CreateBuilder<S, int>(comparer).ToImmutableDictionary();
   ```

2. A builder created without a custom comparer and converted, in the same class:

   ```csharp
   var defaultSet = ImmutableHashSet.CreateBuilder<S>().ToImmutableHashSet();
   ```

   Before: two diagnostics, on the creation and on the conversion.

   ```csharp
   var defaultSet = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}().{|RH1002:ToImmutableHashSet|}();
   ```

   After: one diagnostic, on the creation.

   ```csharp
   var defaultSet = ImmutableHashSet.{|RH1002:CreateBuilder<S>|}().ToImmutableHashSet();
   ```

3. A builder received as a parameter, `ImmutableHashSet<S>.Builder setBuilder` and `ImmutableDictionary<S, int>.Builder mapBuilder`, converted by an extension call or a static call:

   ```csharp
   var fromParameter = setBuilder.ToImmutableHashSet();
   var fromStaticCall = ImmutableDictionary.ToImmutableDictionary(mapBuilder);
   ```

   Before:

   ```csharp
   var fromParameter = setBuilder.{|RH1002:ToImmutableHashSet|}();
   var fromStaticCall = ImmutableDictionary.{|RH1002:ToImmutableDictionary|}(mapBuilder);
   ```

   After: neither call is reported; the builder is judged where it is created.

   ```csharp
   var fromParameter = setBuilder.ToImmutableHashSet();
   var fromStaticCall = ImmutableDictionary.ToImmutableDictionary(mapBuilder);
   ```

Unchanged: a call on a builder that binds to an overload taking a sequence and a comparer that is not custom, and another conversion of a builder such as `ToFrozenSet`, stay reported, before and after; `ToImmutable()` stays unreported.

```csharp
var rehashedSet = setBuilder.{|RH1002:ToImmutableHashSet|}(EqualityComparer<S>.Default);
var rehashedMap = mapBuilder.{|RH1002:ToImmutableDictionary|}(EqualityComparer<S>.Default);
var frozen = setBuilder.{|RH1002:ToFrozenSet|}();
var direct = setBuilder.ToImmutable();
```

The rule page `documentation/rules/RH1002.md` does not change: it lists the reported methods by name and leaves exceptions to the spec.

## Decisions

### No builder overload of `ToImmutableHashSet` or `ToImmutableDictionary` is reported

The maintainer answered the run's output question on these conversions with its recommended option: no conversion of a builder into its own collection is reported, however the builder was made — `ToImmutableHashSet()` and `ToImmutableDictionary()` called with only the builder, as an extension call or a static call. The neighbours shown in the question stay as they are: a sequence overload with a comparer that is not custom and `ToFrozenSet` stay reported, and `ToImmutable()` stays unreported. Changes 1 to 3 above are that answer. RH1001 still reports the struct in a declared builder type, such as a parameter of type `ImmutableHashSet<S>.Builder`; that rule is not affected.

### The exemption is decided by the bound overload

The analyzer cannot in general see how a builder was created — it may be a parameter, a field, or the result of `ToBuilder()` — and the conversion's own behavior does not depend on it. The requirement therefore names the two builder overloads, and every other overload of the same names stays under RH1002-001.

## Alternatives considered

- **Keep reporting every builder conversion** — rejected by the maintainer's answer: the conversion hashes nothing, and reporting it reports a cost the builder does not have, or the cost of its creation a second time.
- **Exempt only a conversion whose builder is visibly created with a custom comparer in the same method** — rejected by the maintainer's answer: it would keep a second diagnostic for the same cost on a builder created without one, report builders from parameters, fields, and `ToBuilder()` for a comparer the conversion does not choose, and need the analyzer to follow a local to its initializer.
