# Region names keep their casing in the formatter, and a name another rule prescribes is not reported

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-REGION-001 (retired), FMT-REGION-008 (added), FMT-REGION-002 (changed: repeats the description as written), FMT-REGION-005, FMT-REGION-006, and FMT-REGION-007 (references and examples changed), SHARED-REGGROUP-007 (added), RH7302-006, RH7306-005, and RH7307-003 (added), RH7302-001, RH7306-001, and RH7307-001 (changed: they except a prescribed name), SHARED-REGGROUP-002 (clarified: a type whose name starts with a lower-case letter is matched like every other), FMT-TAB-002, FMT-INDENT-010, and FMT-PIPE-028 (examples and wording changed) |

## What

- **The formatter keeps the casing of region names.** It writes `#region`, one space, and the trimmed description as before, and repeats the description behind the `#endregion`, but it no longer capitalizes the first letter.
- **A region name that the grouping rules prescribe is not reported by the rules about region names.** RH7401–RH7404 and RH7409–RH7412 ask that an override lies in a region named after its base type, and an implementation in a region named after its interface. When a member of the type prescribes a name in this way, RH7302, RH7306, and RH7307 do not report a region that carries it.
- RH7302 keeps reporting every other description that starts with a lower-case letter, and its code fix keeps capitalizing it.

## Why

For a type whose name starts with a lower-case letter, no layout was free of diagnostics and stable under the formatter: RH7401 asks for exactly `#region myBase`, RH7302 reported that name, and the formatter rewrote it to `#region MyBase`, after which RH7401 reported the member. The same contradiction exists for a type named `Implementation` (RH7306) and one named `Member` or `Members` (RH7307).

## Visible output changes

1. Formatter — the description of a region keeps its first letter:

   ```csharp
   // input
   class C
   {
       #region   äpfel und birnen

       int _a;

       #endregion

       #region fields

       int _b;

       #endregion // Fields
   }
   ```

   ```csharp
   // before
   class C
   {
       #region Äpfel und birnen

       int _a;

       #endregion // Äpfel und birnen

       #region Fields

       int _b;

       #endregion // Fields
   }
   ```

   ```csharp
   // after
   class C
   {
       #region äpfel und birnen

       int _a;

       #endregion // äpfel und birnen

       #region fields

       int _b;

       #endregion // fields
   }
   ```

   The same holds in a branch the build does not compile. RH7302 still reports both regions, and its fix capitalizes them. No code fix changes its result: the fixes that format through the formatter use its node-level entry points, which never applied the capitalization (FMT-PIPE-028).

2. RH7302 — a name a member of the type prescribes is not reported, for a base type and for an interface. A name that no member prescribes still is:

   ```csharp
   // input
   class myBase
   {
       public virtual void M()
       {
       }
   }

   class C : myBase
   {
       #region myBase

       public override void M()
       {
       }

       #endregion // myBase
   }

   class D : myBase
   {
       #region myBase

       int _a;

       #endregion // myBase
   }
   ```

   Before: RH7302 reports `#region myBase` in `C` and in `D`. After: it reports the one in `D` only, because `D` overrides nothing of `myBase`.

3. RH7302 — the name decides, not what the region holds or where it lies, so none of these regions is reported any more:

   ```csharp
   // input
   class myBase
   {
       public virtual void M()
       {
       }
   }

   partial class C : myBase
   {
       public override void M()
       {
           #region myBase
           System.Console.WriteLine();
           #endregion
       }
   }

   partial class C
   {
       #region myBase

       int _a;

       #endregion
   }
   ```

   Before: RH7302 reports both regions. After: neither.

4. RH7306 and RH7307 — the same exception for a type named `Implementation`, `Member`, or `Members`:

   ```csharp
   // input
   class Implementation
   {
       public virtual void M()
       {
       }
   }

   class C : Implementation
   {
       #region Implementation

       public override void M()
       {
       }

       #endregion // Implementation
   }
   ```

   Before: RH7306 reports the `#region` and the `#endregion`. After: neither. With `Member` in place of `Implementation`, the same holds for RH7307.

Unchanged: a region in a branch that `#if` excludes is still reported when the override that would prescribe its name lies in an excluded branch as well.

## Decisions

### Prescribed names are ignored, and the formatter keeps the casing

The maintainer decided both in thoenissen/Reihitsu#912 (round 8, item 10) for the question thoenissen/Reihitsu#1304 (Q5) raised: names that are prescribed must be ignored by the rules, RH7302 and any other region-naming rule, and the formatter must no longer change the casing of regions. RH7302 and its fix stay as they are for every other description.

### Which names are prescribed is stated once

SHARED-REGGROUP-007 defines a prescribed name through the requirements that decide what RH7401–RH7412 accept, and each rule about region names refers to it. A second definition could differ from what the grouping rules ask for, and the contradiction would return.

### The severity of the grouping rules does not count

A name stays prescribed when the grouping rule that asks for it is turned off. A rule's verdict then does not change with the configuration of another rule.

## Alternatives considered

- **Match the region name after capitalizing it**, so that RH7401 accepts `#region MyBase` for `myBase` — rejected by the maintainer: the region's name would no longer be the type's name.
- **Keep the capitalization in the formatter and skip prescribed names** — rejected by the maintainer's decision. The formatter also works on syntax alone and cannot tell which type a member comes from.
- **Do not report any region named after a base type or an interface of the type** — rejected: when no member comes from that type, no rule asks for the name, and the decision keeps RH7302 for every other description.
