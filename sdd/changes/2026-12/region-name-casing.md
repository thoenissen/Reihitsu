# Region names keep their casing in the formatter, and rules leave out a name another rule prescribes

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-REGION-001 (retired), FMT-REGION-008 (added), FMT-REGION-002 (changed: repeats the description as written), FMT-REGION-005, FMT-REGION-006, and FMT-REGION-007 (references and examples changed), SHARED-REGGROUP-007 and SHARED-REGGROUP-008 (added), RH7302-006, RH7306-005, RH7307-003, RH7308-004, and RH7311-004 (added), RH7302-001, RH7306-001, RH7307-001, RH7308-001, and RH7311-001 (changed: they except a prescribed name), SHARED-REGGROUP-002 (clarified: a type whose name starts with a lower-case letter is matched like every other), FMT-TAB-002, FMT-INDENT-010, and FMT-PIPE-028 (examples and wording changed) |

## What

- **The formatter keeps the casing of region names.** It writes `#region`, one space, and the trimmed description as before, and repeats the description behind the `#endregion`, but it no longer capitalizes the first letter.
- **The rules that read a region's name leave out a name that the grouping rules prescribe.** RH7401–RH7404 and RH7409–RH7412 ask that an override lies in a region named after its base type, and an implementation in a region named after its interface. When a member of the type prescribes a name in this way, RH7302, RH7306, and RH7307 do not report a region that carries it, RH7308 does not report the members in it, and RH7311 does not compare two prescribed names that differ only in casing. This list of rules is complete.
- **In a branch the build does not compile, the name of any base type or interface that the type has in that build is enough** for RH7302, RH7306, and RH7307 to leave the region out. A base list that the build excludes does not count.
- RH7302 keeps reporting every other description that starts with a lower-case letter, and its code fix keeps capitalizing it.

## Why

For a type whose name starts with a lower-case letter, no layout was free of diagnostics and stable under the formatter: RH7401 asks for exactly `#region myBase`, RH7302 reported that name, and the formatter rewrote it to `#region MyBase`, after which RH7401 reported the member. The same contradiction exists for a type named `Implementation` (RH7306) and one named `Member` or `Members` (RH7307), for a type named like a member kind, such as `Event`, whose overrides RH7308 reported in the region RH7402 asks for, and for a type that takes members from two types whose names differ only in casing (RH7311).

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

   Running the formatter therefore no longer clears RH7302; its code fix still does. The package README changes its RH7302 row under *Formatter* from ✔ to ❌, and the formatter validation test of RH7302, which stands for that ✔, is removed; its input becomes a formatter test that expects the kept casing.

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

   Before: RH7302 reports both regions. After: neither. The same holds for RH7306 and RH7307, and when the override lies in a generated part of `C`.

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

5. RH7302, RH7306, and RH7307 — in a branch the build does not compile, a region named after any base type or interface that the type has in that build is left out, whatever it holds. In a build without `FEATURE`:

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
   #if FEATURE
       #region myBase

       public override void M()
       {
       }

       #endregion // myBase

       #region fields

       int _a;

       #endregion // fields
   #endif
   }
   ```

   Before: RH7302 reports both regions. After: only `#region fields`.

6. RH7308 — a member in a region whose name a member of the type prescribes is not reported:

   ```csharp
   // input
   abstract class Event
   {
       public abstract string Name { get; }
   }

   class Created : Event
   {
       #region Event

       public override string Name => "";

       #endregion // Event
   }

   abstract class Moved : Event
   {
       #region Event

       public string Path => "";

       #endregion // Event
   }
   ```

   Before: RH7308 reports `Name` and `Path`. After: only `Path`, because `Moved` overrides nothing of `Event`.

7. RH7311 — two prescribed names that differ only in casing are not reported:

   ```csharp
   // input
   class myBase
   {
       public virtual void M()
       {
       }
   }

   interface MyBase
   {
       void N();
   }

   class C : myBase, MyBase
   {
       #region MyBase

       public void N()
       {
       }

       #endregion // MyBase

       #region myBase

       public override void M()
       {
       }

       #endregion // myBase
   }
   ```

   Before: RH7311 reports `#region myBase`. After: nothing. An exact repeat is still reported, also of a prescribed name, and so is a pair of which only one name is prescribed.

Unchanged: the rule pages, the diagnostics of RH7401–RH7412, and the diagnostics on a region named after a type that only an excluded base list names (*An excluded base list does not count* below).

## Decisions

### Prescribed names are ignored, and the formatter keeps the casing

The maintainer decided both in thoenissen/Reihitsu#912 (round 8, item 10) for the question thoenissen/Reihitsu#1304 (Q5) raised: names that are prescribed must be ignored by the rules, RH7302 and any other region-naming rule, and the formatter must no longer change the casing of regions. RH7302 and its fix stay as they are for every other description.

### Which rules leave a prescribed name out

The maintainer decided that RH7308 leaves out a region with a prescribed name too, and that RH7311 does so for two prescribed names that differ only in casing. The rules are RH7302, RH7306, RH7307, RH7308, and, limited in that way, RH7311; the list is complete. For each of them, a diagnostic on such a region asked for a change that a grouping rule then reports. RH7311 keeps reporting an exact repeat, because the two regions can be merged, and a pair of which only one name is prescribed, because the other one can be renamed.

### The name decides, not the region

The maintainer decided that RH7302, RH7306, and RH7307 judge the name alone: what the region holds and where it lies — in a method body or in another part of a `partial` type — do not matter, and an override in a generated part counts. A type that overrides nothing of `myBase` keeps its diagnostic.

### In a branch the build does not compile, the name of a base type or an interface is enough

The maintainer decided this for RH7302, RH7306, and RH7307. The member that asks for the name lies in the same branch, so the build does not know it; reporting the name would leave a project that is built with and without the branch no name free of diagnostics. The exception reads only the base types and interfaces that the type has in the analyzed build.

### An excluded base list does not count

The maintainer decided that RH7302, RH7306, and RH7307 keep reporting a region named after its base type when `#if` excludes the whole type declaration or its base list. The analyzed build does not know that base type, and the excluded text is not parsed for a base list. In a build without `FEATURE`, RH7302 reports both regions, before and after this change:

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

#if FEATURE
class D : myBase
{
    #region myBase

    public override void M()
    {
    }

    #endregion
}
#endif

class E
#if FEATURE
    : myBase
#endif
{
#if FEATURE
    #region myBase

    public override void M()
    {
    }

    #endregion
#endif
}
```

The accepted cost: in a project built with and without `FEATURE`, such a region has no name free of diagnostics, because RH7401 asks for `#region myBase` in the build that compiles it.

### The rule page of RH7302 stays unchanged

The maintainer decided against naming the exception on the page. A rule page describes the normal case, and a type whose name starts with a lower-case letter is an exception; the exception is in the specs. The pages of the other four rules stay unchanged for the same reason.

### Only a member that a grouping rule checks prescribes a name

The property of a positional record parameter, a member the compiler synthesizes for a record, and an operator can override or implement another member, but RH7401–RH7412 do not check them, so they may lie in any region and leave the choice of name to the author. A region named after their base type or interface stays reported as before.

### Which names are prescribed is stated once

SHARED-REGGROUP-007 defines a prescribed name through the requirements that decide what RH7401–RH7412 accept, and each rule that leaves such a name out refers to it. A second definition could differ from what the grouping rules ask for, and the contradiction would return.

### The severity of the grouping rules does not count

A name stays prescribed when the grouping rule that asks for it is turned off. A rule's verdict then does not change with the configuration of another rule.

## Alternatives considered

- **Match the region name after capitalizing it**, so that RH7401 accepts `#region MyBase` for `myBase` — rejected by the maintainer: the region's name would no longer be the type's name.
- **Keep the capitalization in the formatter and skip prescribed names** — rejected by the maintainer's decision. The formatter also works on syntax alone and cannot tell which type a member comes from.
- **Leave out every region named after a base type or an interface of the type, also in code the build compiles** — rejected: when no member comes from that type, no rule asks for the name, and the decision keeps RH7302 for every other description.
- **Judge a region in an excluded branch by the members the build compiles only** — rejected by the maintainer: the region would be reported in one build, and the capitalized name would make RH7401 report the member in the other.
- **Read the base list out of the excluded text**, so that the regions of `D` and `E` above are left out too — rejected by the maintainer: it needs a parser for disabled text.
- **Leave RH7308 and RH7311 as they are** — rejected by the maintainer: both contradict the grouping rules in the same way as RH7302 does.
