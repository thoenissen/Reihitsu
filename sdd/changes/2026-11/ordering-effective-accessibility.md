# The ordering rules group a member without a modifier by its default accessibility

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | RH7102-001 (changed), RH7103-001 (changed), RH7103-003 (changed), RH7103-009 (added), RH7109-001 (changed), RH7110-001 (changed), RH7110-005 (added); creates `shared/ordering-accessibility.md` (SHARED-ORDACC-001 to SHARED-ORDACC-004) |

## What

RH7102, RH7103, RH7109, and RH7110 compare the members of a type within an accessibility group. Until now, a member without an accessibility modifier was in a group of its own: RH7102 and RH7103 compared it only with other members without a modifier, RH7109 did the same outside interfaces, and RH7110 skipped it. With this change, such a member counts with the accessibility C# gives it: `private` in a class, struct, record, record struct, or union, and `public` in an interface (SHARED-ORDACC-002).

Two declarations cannot state an accessibility and get no default group:

- A static constructor is in no accessibility group (SHARED-ORDACC-003). RH7103 compares it with every instance constructor, whatever their accessibility (RH7103-009), and RH7110 does not compare it (RH7110-005).
- The explicit interface implementations of a type form one group of their own (SHARED-ORDACC-004). RH7103 compares them only with each other, and RH7110 does not compare them (RH7110-005).

The four rules state this once, in the new shared spec `shared/ordering-accessibility.md`, which also takes over the list of stated accessibility groups that each rule repeated (SHARED-ORDACC-001).

## Why

`int _a;` and `private int _c;` are both private, and `void Run();` in an interface is as public as `public static void Create()`. A rule that orders members within one accessibility, but keeps a member without a modifier apart from members of the same accessibility, asks for an order C# does not see. It reports `static int _d;` after `int _a;` but not `private static int _b;` after it.

RH7110 skipped such members because "their effective accessibility depends on the declaring type". That dependency can be decided from the declaration alone, as RH2004's fix and SHARED-DOC-002 already do. In a class, struct, record, or union, a member that could state its accessibility and does not is already reported by RH2004, so most new diagnostics there fall on code that also has an RH2004 warning. In an interface, RH2004 does not ask for a modifier (RH2004-004), so there the change matters even in code that follows every rule.

A static constructor runs before any instance constructor, so it is read first; comparing it as `private` would make RH7110 ask for `public C()` in front of `static C()`, the opposite of RH7103-009. Code reaches an explicit interface implementation only through its interface, so neither `private` nor `public` describes it.

## Visible output changes

Every "before" is the output of `scripts/apply-fix.sh` on this branch's base (0706901) for RH7102, RH7103, and RH7109. For RH7110, which has no code fix, it is derived from `RH7110MembersMustBeOrderedByAccessibilityAnalyzer`, which skips every member without an accessibility modifier. Every "after" is the behavior this change specifies; it is not built yet. Each fix result was checked with `apply-fix.sh` on the same input with the default modifiers written out, which today's code already groups this way.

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

### 7. Rule pages

- `RH7102.md`, `RH7103.md`, `RH7109.md`, and `RH7110.md` say that a member without an accessibility modifier counts with its default accessibility: `private` in a class, struct, or record, and `public` in an interface.
- `RH7103.md` adds that a static constructor must appear before every instance constructor, whatever their accessibility.
- `RH7110.md` drops the sentence that members without an accessibility modifier are ignored.

## Decisions

### All four rules group a member without a modifier by its default accessibility

Maintainer answer 1A in the run for thoenissen/Reihitsu#968. RH7102, RH7103, RH7109, and RH7110 put a member without a modifier into the group of the accessibility C# gives it, and the RH7110 rule page loses its sentence about such members being ignored.

### A static constructor is compared with every instance constructor by RH7103, and with nothing by RH7110

Maintainer answer 2A.

### Explicit interface implementations take part in neither rule's accessibility comparison

Maintainer answer 3A. They are compared with no member that has an accessibility. Whether RH7103 still compares a static explicit implementation with an instance explicit implementation, as it does today, is an open output question of the run. This draft keeps today's behavior (SHARED-ORDACC-004).

## Alternatives considered

- **RH7103 only, as the issue's text asks** — rejected by the maintainer (answer 1). The same cause in RH7102, RH7109, and RH7110 would stay, and the rules would disagree on what "the same accessibility" means.
- **RH7110 keeps ignoring members without a modifier** — rejected by the maintainer (answer 1). Its reason, that the accessibility depends on the declaring type, is decided from the declaration alone.
- **A static constructor counts as `private`** — rejected by the maintainer (answer 2). RH7110 would then report the common `static C()` before `public C()`, against RH7103-009.
- **An explicit interface implementation counts as `private` or `public`** — rejected by the maintainer (answer 3). Neither describes a member reached only through its interface.
- **Restating the grouping in each rule's spec** — rejected. One shared spec states it once, as `shared/` is meant for.
