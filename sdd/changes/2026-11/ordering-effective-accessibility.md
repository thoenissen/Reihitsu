# The ordering rules group a member without a modifier by its default accessibility

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH7102-001 (changed), RH7103-001 (changed), RH7103-003 (changed), RH7103-009 (added), RH7109-001 (changed), RH7110-001 (changed), RH7110-005 (added); creates `shared/ordering-accessibility.md` (SHARED-ORDACC-001, SHARED-ORDACC-002, SHARED-ORDACC-003, SHARED-ORDACC-004, SHARED-ORDACC-005, SHARED-ORDACC-006) |

## What

RH7102, RH7103, RH7109, and RH7110 compare the members of a type within an accessibility group. Until now, a member without an accessibility modifier was in a group of its own: RH7102 and RH7103 compared it only with other members without a modifier, RH7109 did the same outside interfaces, and RH7110 skipped it. With this change, such a member counts with the accessibility C# gives it: `private` in a class, struct, record, record struct, or union, and `public` in an interface (SHARED-ORDACC-002).

Four declarations get no default group:

- A static constructor is in no accessibility group (SHARED-ORDACC-003). RH7103 compares it with every instance constructor, whatever their accessibility (RH7103-009), and RH7110 does not compare it (RH7110-005).
- The explicit interface implementations of a type form one group of their own (SHARED-ORDACC-004). RH7103 compares them only with each other, a static one after an instance one included, and RH7110 does not compare them (RH7110-005).
- An extension block is compared with no member by any of the rules (SHARED-ORDACC-005).
- A nested type declaration that carries `partial` and no accessibility modifier is compared with no member by any of the rules, whether or not another part exists (SHARED-ORDACC-006). A nested type without `partial` and without a modifier counts with its default accessibility, like every other member.

The four rules state this once, in the new shared spec `shared/ordering-accessibility.md`, which also takes over the list of stated accessibility groups that each rule repeated (SHARED-ORDACC-001).

## Why

`int _a;` and `private int _c;` are both private, and `void Run();` in an interface is as public as `public static void Create()`. A rule that orders members within one accessibility, but keeps a member without a modifier apart from members of the same accessibility, asks for an order C# does not see. It reports `static int _d;` after `int _a;` but not `private static int _b;` after it.

RH7110 skipped such members because "their effective accessibility depends on the declaring type". That dependency can be decided from the declaration alone, as RH2004's fix and SHARED-DOC-002 already do. In a class, struct, record, or union, a member that could state its accessibility and does not is already reported by RH2004, so most new diagnostics there fall on code that also has an RH2004 warning. In an interface, RH2004 does not ask for a modifier (RH2004-004), so there the change matters even in code that follows every rule.

A static constructor runs before any instance constructor, so it is read first; comparing it as `private` would make RH7110 ask for `public C()` in front of `static C()`, the opposite of RH7103-009. Code reaches an explicit interface implementation only through its interface, so neither `private` nor `public` describes it.

An extension block states no accessibility of its own; each of its members does. Counting it as `private` would ask for public nested types in front of every extension block. A `partial` type may take its accessibility from another part, so the declaration alone does not show it; counting it as `private` would misplace a public type. RH2004 skips partial types, but RH7104 reports a `partial` type declaration without an accessibility modifier, nested ones included, and its fix writes out the type's accessibility (RH7104-001, RH7104-004). Code that follows RH7104 therefore never has the shape, and once the modifier is written the type counts with it (SHARED-ORDACC-001).

Because the fix target is the first earlier member of the moved member's group (RH7103-006, and the matching requirements of RH7102 and RH7109), a member without a modifier that was already reported can now move further up: its group now also holds the members that state its default accessibility.

## Visible output changes

Every "before" is the output of `scripts/apply-fix.sh` on this branch's base (0706901) for RH7102, RH7103, and RH7109. For RH7110, which has no code fix, it is derived from `RH7110MembersMustBeOrderedByAccessibilityAnalyzer`, which skips every member without an accessibility modifier. Every "after" is the behavior this change specifies. While the change was being specified, before it was built, each fix result was checked with `apply-fix.sh` on the same input with the default modifiers written out, which the base's code already grouped this way; the tests of this change now pin each "after".

### 1. RH7102 — a constant after a field without a modifier

```csharp
class C
{
    int _a;
    private const int K = 1;
}

interface I
{
    static int Count;
    public const int Max = 1;
}
```

Before: not reported.

After: `K` and `Max` are reported, and the fix moves each in front of the field:

```csharp
class C
{
    int _a;
    private const int {|RH7102:K|} = 1;
}

interface I
{
    static int Count;
    public const int {|RH7102:Max|} = 1;
}
```

```csharp
class C
{
    private const int K = 1;
    int _a;
}

interface I
{
    public const int Max = 1;
    static int Count;
}
```

### 2. RH7103 — static members after instance members without a modifier

```csharp
public class C
{
    int _a;
    private static int _b;
    private int _c;
    static int _d;
}
```

Before: only `_d` is reported, and its fix moves it in front of `_a`.

After: `_b` is reported too, and Fix All moves both, in their written order:

```csharp
public class C
{
    int _a;
    private static int {|RH7103:_b|};
    private int _c;
    static int {|RH7103:_d|};
}
```

```csharp
public class C
{
    private static int _b;
    static int _d;
    int _a;
    private int _c;
}
```

In an interface:

```csharp
interface I
{
    void Run();

    public static void Create()
    {
    }
}
```

Before: not reported. After: `Create` is reported (`public static void {|RH7103:Create|}()`), and the fix moves it in front of `Run`.

### 3. RH7103 — a static constructor after an instance constructor

```csharp
public class C
{
    public C()
    {
    }

    private C(int value)
    {
    }

    static C()
    {
    }
}
```

Before: not reported. A static constructor was compared only with instance constructors without a modifier.

After: the static constructor is reported, and the fix moves it in front of the first instance constructor:

```csharp
public class C
{
    public C()
    {
    }

    private C(int value)
    {
    }

    static {|RH7103:C|}()
    {
    }
}
```

```csharp
public class C
{
    static C()
    {
    }

    public C()
    {
    }

    private C(int value)
    {
    }
}
```

### 4. RH7103 — an explicit interface implementation and a static member without a modifier

```csharp
interface I
{
    void M();
}

class C : I
{
    void I.M()
    {
    }

    static void N()
    {
    }
}
```

Before: `N` is reported (`static void {|RH7103:N|}()`), and its fix moves `N` in front of `I.M`.

After: not reported. `N` is private, and the explicit implementation is in a group of its own. Every such input holds a member without a modifier in a class, which RH2004 reports.

A static explicit implementation after an instance explicit implementation stays reported, before and after, and the fix still moves it in front of the instance one:

```csharp
interface I
{
    void M();
}

interface J
{
    static abstract void S();
}

class C : I, J
{
    void I.M()
    {
    }

    static void J.{|RH7103:S|}()
    {
    }
}
```

### 5. RH7109 — a readonly field after a field without a modifier

```csharp
class C
{
    int _count;
    private readonly int _id;
}
```

Before: not reported.

After: `_id` is reported, and the fix moves it in front of `_count`:

```csharp
class C
{
    int _count;
    private readonly int {|RH7109:_id|};
}
```

```csharp
class C
{
    private readonly int _id;
    int _count;
}
```

### 6. RH7110 — members without a modifier

```csharp
class C
{
    int _a;
    public int B;
}

interface I
{
    private void Helper()
    {
    }

    void Run();
}
```

Before: not reported.

After:

```csharp
class C
{
    int _a;
    public int {|RH7110:B|};
}

interface I
{
    private void Helper()
    {
    }

    void {|RH7110:Run|}();
}
```

Static constructors and explicit interface implementations stay uncompared, as before:

```csharp
using System;

class C : IDisposable
{
    static C()
    {
    }

    public C()
    {
    }

    void IDisposable.Dispose()
    {
    }

    public void Close()
    {
    }
}
```

is not reported, before and after.

### 7. RH7103 — an extension block and a `partial` nested type

```csharp
public static class E
{
    extension(string s)
    {
        public bool IsEmptyText => s.Length == 0;
    }

    static class Cache
    {
    }
}

public class C
{
    partial class N
    {
    }

    static class S
    {
    }
}
```

Before: `Cache` and `S` are reported (`static class {|RH7103:Cache|}`, `static class {|RH7103:S|}`): the extension block and `N` counted as instance members without a modifier. The fix moves `Cache` in front of the extension block and `S` in front of `N`.

After: not reported. Neither the extension block nor the `partial` type `N` is compared with any member. RH7110 compares neither, before and after.

A nested type without `partial` and without a modifier is private, so

```csharp
public class C
{
    class N
    {
    }

    private static class {|RH7103:S|}
    {
    }
}
```

is reported after the change (before: not reported), and the fix moves `S` in front of `N`.

### 8. RH7102, RH7103, RH7109 — the fix moves an already-reported member further up

```csharp
public class C
{
    private int _x;
    int _a;
    static int {|RH7103:_b|};
}
```

Before: `_b` is reported, and the fix moves it in front of `_a`, the first member without a modifier:

```csharp
public class C
{
    private int _x;
    static int _b;
    int _a;
}
```

After: `_b` is reported as before, and the fix moves it in front of `_x`, the first private instance field:

```csharp
public class C
{
    static int _b;
    private int _x;
    int _a;
}
```

The same holds for RH7102 with `const int K = 1;` and for RH7109 with `readonly int _b;` in place of `static int _b;`: before, the fix moves the member in front of `_a`; after, in front of `_x`.

### 9. Rule pages

- `RH7102.md`, `RH7103.md`, `RH7109.md`, and `RH7110.md` say that a member without an accessibility modifier counts with its default accessibility: `private` in a class, struct, record, or union, and `public` in an interface.
- `RH7103.md` adds that explicit interface implementations are compared only with each other, and that extension blocks and `partial` nested types without an accessibility modifier are not compared.
- `RH7110.md` adds that static constructors, explicit interface implementations, extension blocks, and `partial` nested types without an accessibility modifier are not compared.
- `RH7103.md` adds that a static constructor must appear before every instance constructor, whatever their accessibility.
- `RH7110.md` drops the sentence that members without an accessibility modifier are ignored.

## Decisions

### All four rules group a member without a modifier by its default accessibility

Maintainer answer 1A in the run for thoenissen/Reihitsu#968. RH7102, RH7103, RH7109, and RH7110 put a member without a modifier into the group of the accessibility C# gives it, and the RH7110 rule page loses its sentence about such members being ignored.

### A static constructor is compared with every instance constructor by RH7103, and with nothing by RH7110

Maintainer answer 2A.

### Explicit interface implementations are compared only with each other

Maintainer answer 3A, and answer 1A of the second batch. They are compared with no member that has an accessibility, and RH7110 compares them with nothing. RH7103 still reports a static explicit implementation after an instance explicit implementation, as before (SHARED-ORDACC-004; section 4).

### A static member without a modifier after an explicit implementation is no longer reported

Maintainer answer 5A of the second batch (section 4).

### An extension block is compared with no member

Maintainer answer 2A of the second batch (SHARED-ORDACC-005). The RH7103 diagnostic on a nested static type without a modifier after an extension block goes away (section 7).

### A `partial` type declaration without a modifier is compared with no member

Maintainer answer 3B of the second batch (SHARED-ORDACC-006). This also holds for a type declared in a single part. A nested type without `partial` and without a modifier counts as `private` in a class, struct, record, record struct, or union (section 7).

### The fix moves a reported member to the first member of its new group

Maintainer answer 4A of the second batch. RH7103-006 and the matching fix requirements of RH7102 and RH7109 are unchanged; their target follows the new grouping (section 8).

## Alternatives considered

- **RH7103 only, as the issue's text asks** — rejected by the maintainer (answer 1). The same cause in RH7102, RH7109, and RH7110 would stay, and the rules would disagree on what "the same accessibility" means.
- **RH7110 keeps ignoring members without a modifier** — rejected by the maintainer (answer 1). Its reason, that the accessibility depends on the declaring type, is decided from the declaration alone.
- **A static constructor counts as `private`** — rejected by the maintainer (answer 2). RH7110 would then report the common `static C()` before `public C()`, against RH7103-009.
- **An explicit interface implementation counts as `private` or `public`** — rejected by the maintainer (answer 3). Neither describes a member reached only through its interface.
- **Explicit interface implementations are compared with nothing, also by RH7103** — rejected by the maintainer (second batch, answer 1). RH7103 would stop reporting a static explicit implementation after an instance one, which nothing in the change asks for.
- **An extension block counts as `private`** — rejected by the maintainer (second batch, answer 2). RH7110 would ask for public nested types in front of every extension block, and RH7103 would keep comparing the block with nested static types.
- **A `partial` type without a modifier counts as `private`** — rejected by the maintainer (second batch, answer 3). It reports a public type as private when another part states `public`.
- **A `partial` type counts with the accessibility the compiler gives it** — rejected by the maintainer (second batch, answer 3). Correct, but the group of every member and every fix's target search would need the semantic model, for a rare shape.
- **Restating the grouping in each rule's spec** — rejected. One shared spec states it once, as `shared/` is meant for.
