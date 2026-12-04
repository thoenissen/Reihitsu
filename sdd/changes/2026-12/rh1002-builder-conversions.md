# RH1002 does not report the conversion of an immutable builder

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH1002-001 (changed), RH1002-007 (added) |

## What

RH1002 no longer reports a call that binds to `ImmutableHashSet.ToImmutableHashSet(ImmutableHashSet<T>.Builder)` or `ImmutableDictionary.ToImmutableDictionary(ImmutableDictionary<TKey, TValue>.Builder)`, the two overloads that convert an immutable builder into its collection. This holds for an extension call on the builder and for a static call, and however the builder was created: with a custom comparer, without one, or received from elsewhere. A call of `ToImmutableHashSet` or `ToImmutableDictionary` on a builder that binds to another overload — the overloads that take a sequence, with or without a comparer — is reported as before when it passes no custom comparer (RH1002-001, SHARED-EQUAL-002).

In .NET 11, these two are the only static methods of `ImmutableHashSet`, `ImmutableDictionary`, `FrozenSet`, and `FrozenDictionary` that take a builder.

## Why

The two builder overloads take no comparer and build the collection with the comparer the builder was created with; running both conversions on a builder created with a custom comparer returns a collection whose `KeyComparer` is that comparer. The conversion therefore chooses no comparer of its own, and the cost RH1002 reports belongs to the builder. RH1002 already judges the builder's comparer where the builder is created: `CreateBuilder` without a custom comparer is reported by RH1002-001. Reporting the conversion as well reports a cost the builder does not have when it was created with a custom comparer, and reports the same cost a second time when it was not (issue thoenissen/Reihitsu#2030).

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

Unchanged: a call on a builder that binds to an overload taking a sequence and a comparer that is not custom stays reported, before and after.

```csharp
var rehashedSet = setBuilder.{|RH1002:ToImmutableHashSet|}(EqualityComparer<S>.Default);
var rehashedMap = mapBuilder.{|RH1002:ToImmutableDictionary|}(EqualityComparer<S>.Default);
```

The rule page `documentation/rules/RH1002.md` does not change: it lists the reported methods by name and leaves exceptions to the spec.

## Decisions

### Neither builder conversion is reported

The maintainer chose option A of issue thoenissen/Reihitsu#2030 (triage, 2026-11-29): `ToImmutableHashSet()` and `ToImmutableDictionary()` called on a builder are not reported, because the builder's creation, `CreateBuilder`, is where its comparer is judged. Changes 1 to 3 above follow from that answer: the conversion is exempt by the overload it binds to, not by how the builder was created.

### The exemption is decided by the bound overload

The analyzer cannot in general see how a builder was created — it may be a parameter, a field, or the result of `ToBuilder()` — and the conversion's own behavior does not depend on it. The requirement therefore names the two builder overloads, and every other overload of the same names stays under RH1002-001.

## Alternatives considered

- **Keep reporting both conversions (option B of the issue)** — rejected by the maintainer's decision: it reports a cost the builder does not have when it was created with a custom comparer.
- **Exempt the conversion only when the builder visibly comes from a `CreateBuilder` call with a custom comparer** — rejected: it would keep a second diagnostic for the same cost on a builder created without one, and a builder from a parameter or a field would still be reported for a comparer the conversion does not choose.
