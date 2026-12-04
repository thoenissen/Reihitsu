# The members of an extension block are ordered like a type's members

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH7103-010 (new), RH7110-006 (new), RH7103-001, RH7103-004, RH7110-001, RH7110-003, SHARED-ORDACC-002, SHARED-ORDACC-005, SHARED-ORDER-004 |

## What

RH7103 (static before instance) and RH7110 (accessibility order) compare the members of each C# 14 extension block (`extension(int value) { ... }`) with each other, as they compare the members of a class. Before this change neither rule visits an extension block: SHARED-ORDACC-005 keeps the block itself out of the comparison in its containing class, and its members are never compared.

- **RH7103-010**: a static member of an extension block that follows an instance member of the same group in the same block is reported. The code fix moves it in front of the first such instance member, as RH7103-006 states for a type. The groups are the ones a type has: member kind (RH7103-002), accessibility (RH7103-003), and top-level region (RH7103-004).
- **RH7110-006**: a member of an extension block whose accessibility comes earlier in the accessibility order than that of an earlier member of the same group in the same block is reported, with no fix, as RH7110-001 states for a type.
- **SHARED-ORDACC-002**: a member of an extension block without an accessibility modifier counts as `private`. C# gives it that accessibility: such a member cannot be called from outside the containing class (CS1061).
- **SHARED-ORDER-004**: the region scope covers an extension block. Each top-level region of the block is checked on its own, and the block's top-level regions are the ones SHARED-TYPEREGION-006 states for a type, with the block in place of the type. A region between a block's members belongs to the block, not to the containing type, and a region of the containing type around the whole block does not divide the block's members.
- **SHARED-ORDACC-005**: unchanged in what it decides. The block itself is still compared with no member of its containing type. The requirement now points to RH7103-010 and RH7110-006 for the members inside it.

A block's members are compared only with members of the same block. They are not compared with the containing type's own members, nor with the members of another extension block, even one with the same receiver.

No other rule changes:
- RH7102 and RH7109 compare fields, and an extension block cannot declare a field or a constant (CS9282).
- RH7104 needs a `partial` type declaration, and an extension block takes no modifier (CS0267, CS0106).
- RH7105 and RH7106 already check the modifiers of the members inside a block, because they register by member kind.

No formatter output changes: the formatter does not judge member order. The RH7103 fix moves the member as SHARED-ORDER-001 and SHARED-ORDER-002 state. No other code fix formats the block differently.

## Why

Issue thoenissen/Reihitsu#1845 found that a block's members are never ordered, although the same members in a class are. A reader meets a block's static members (`int.Zero()`) and instance members (`3.Twice()`), and its public and private members, in the same way as a type's. RH7105 and RH7106 already treat them as members. The maintainer decided that RH7103 and RH7110 check them as in a class (questions 1 and 2), only within one block (question 3), and one top-level region of the block at a time (question 4). See *Decisions*.

## Visible output changes

"Before" is today's output on `main` (`scripts/apply-fix.sh RH7103`). For RH7110, which has no fix, it is read from the analyzer's registration. "After" for RH7103 is what the same members give in a class today, which `scripts/apply-fix.sh RH7103` shows on the class form of each input.

### 1. RH7103 — a static member after an instance member in one block

```csharp
public static class E
{
    extension(int value)
    {
        public int Twice() => value * 2;

        public static int Zero() => 0;
    }
}
```

Before: not reported.

After: `Zero` is reported, and the fix gives:

```csharp
public static class E
{
    extension(int value)
    {
        public static int Zero() => 0;

        public int Twice() => value * 2;
    }
}
```

### 2. RH7103 — a member without an accessibility modifier is private

```csharp
public static class E
{
    extension(string text)
    {
        int Length() => text.Length;

        public bool IsEmptyText => text.Length == 0;

        private static int Zero() => 0;

        public static string Blank => "";
    }
}
```

Before: not reported.

After: `Zero` and `Blank` are reported. Fix All gives:

```csharp
public static class E
{
    extension(string text)
    {
        private static int Zero() => 0;

        int Length() => text.Length;

        public static string Blank => "";

        public bool IsEmptyText => text.Length == 0;
    }
}
```

### 3. RH7110 — accessibility order in one block

```csharp
public static class E
{
    extension(int value)
    {
        int Twice() => value * 2;

        internal int Thrice() => value * 3;

        public int Half() => value / 2;
    }
}
```

Before: not reported.

After: `Thrice` and `Half` are reported, with no fix:

```csharp
public static class E
{
    extension(int value)
    {
        int Twice() => value * 2;

        internal int {|RH7110:Thrice|}() => value * 3;

        public int {|RH7110:Half|}() => value / 2;
    }
}
```

### 4. Unchanged — members of another block or of the containing class

```csharp
public static class E
{
    private static int Seed() => 1;

    extension(int value)
    {
        public int Twice() => value * 2;
    }

    extension(int)
    {
        public static int Zero() => 0;
    }

    public static int One() => 1;
}
```

Before and after: not reported by RH7103 or RH7110.

### 5. Unchanged — two top-level regions of one block

```csharp
public static class E
{
    extension(int value)
    {
        #region Instance

        private int Twice() => value * 2;

        #endregion

        #region Shared

        public static int Zero() => 0;

        public int Thrice() => value * 3;

        #endregion
    }
}
```

Before and after: not reported. Without the two regions, RH7110 would report `Zero` and `Thrice`, which follow the private `Twice`.

### 6. RH7103 — a region of the class around the whole block

```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public int Twice() => value * 2;

        public static int Zero() => 0;
    }

    #endregion
}
```

Before: not reported.

After: `Zero` is reported, and the fix gives:

```csharp
public static class E
{
    #region Extensions

    extension(int value)
    {
        public static int Zero() => 0;

        public int Twice() => value * 2;
    }

    #endregion
}
```

### 7. Rule pages

The pages of RH7103 and RH7110 state that the members of an extension block are compared with each other and with nothing else. They also add the extension block to the places where a member without a modifier counts as `private`.

## Decisions

### RH7103 checks the members of an extension block (question 1, answer A)

A static member that follows an instance member of the same kind and accessibility in one block is reported, and the existing fix moves it (entries 1 and 2). A member without an accessibility modifier counts as `private`, as C# makes it.

### RH7110 checks the members of an extension block (question 2, answer A)

A member that follows a member later in the accessibility order, in one block, is reported (entry 3). RH7110 has no fix.

### Only the members of one block are compared (question 3, answer A)

A block's members are not compared with another block's members or with the containing type's members (entry 4). Each block is its own declaration with its own receiver, and a member cannot move between blocks without changing its receiver.

### Each top-level region inside a block is checked on its own (question 4, answer A)

The block is checked as a class is, and a class is checked one top-level region at a time (SHARED-ORDER-004), so the members of two top-level regions of one block are not compared (entry 5). A region of the containing type around the whole block does not divide the block's members (entry 6): that region belongs to the containing type, and a region between the block's members belongs to the block.

The block's top-level regions are defined by reference to SHARED-TYPEREGION-006, with the block in place of the type, not by a second statement of the rule. SHARED-TYPEREGION-006 itself is not widened: the region rules (RH7305, RH7311, and the others) do not change in this run.

### The other rules the issue names are not changed

RH7102, RH7104, RH7105, RH7106, and RH7109 are dropped from the issue's scope. For code that compiles, none of them can report anything new inside a block (see *What*).

## Alternatives considered

- **Leave the blocks unchecked**: rejected by the maintainer (questions 1 and 2, answer B).
- **Compare all blocks of a class as one list**: rejected by the maintainer (question 3, answer B). RH7103 would report a member that its fix cannot move.
- **State the block's default accessibility in each rule's spec**: rejected. SHARED-ORDACC-002 already owns the default accessibility of every containing kind for every ordering rule.
- **Ignore the regions inside a block**: rejected by the maintainer (question 4, answer B). RH7110 would report `Zero` and `Thrice` in entry 5, across the outline the author chose inside the block.
- **State the block's top-level regions in SHARED-ORDER-004 on their own**: rejected. A second statement of the rule in SHARED-TYPEREGION-006 had already drifted from it in its conditions.
- **Add the extension block to SHARED-TYPEREGION-006**: rejected. That spec is shared by the region rules, which this change does not touch.
- **Register the extension block in RH7102, RH7104, RH7109 as well**: rejected. That would add code that only non-compiling input reaches.
