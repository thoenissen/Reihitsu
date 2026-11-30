# RH3106 decides an element of an implicitly typed array by the array's elements alone

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | RH3106-003 (changed: its deliberate gap for elements of implicitly typed array creations is removed) |

## What

An anonymous method with an empty parameter list that is an element of an implicitly typed array creation (`new[] { … }`, of any rank) is decided by the array's elements alone, never by the expression the array creation, or an element taken from it, reaches:

- When none of the array's other elements gives the array a delegate type as its element type, the array takes its element type from the anonymous method's natural type, and the empty parameter list is never reported — wherever the array or a value taken from it is used.
- When the other elements give the array a delegate type without the anonymous method — an expression of a delegate type, a method group, a lambda, or another anonymous method with a parameter list — the list stays reported, and the fix removes it, as today.

Until now RH3106-003 recorded a deliberate gap: such an element was not reported in a fixed list of shapes (a `var` initializer, `.Length`, `.Method`, `.DynamicInvoke()`, `is Action`, a local of type `object` or `System.Delegate`), and elsewhere it was reported with no code fix — when an element was invoked, or when the array or an element of it was converted to a delegate type, an array of delegates, or a collection of delegates.

## Why

An implicitly typed array takes its element type from the types of its elements, never from the target the array creation or a value taken from it reaches. Without its parameter list, `delegate { }` has no natural type, so `new[] { delegate { } }` has no element type (CS0826) wherever it stands, also in `Action[] a = new[] { delegate { } };` and in `new[] { delegate { } }[0]();`. The change RH3106 asks for cannot be written at that position, so it is not asked for (SHARED-DIAG-011). Reporting with no fix there asked the user for a change that does not compile; the user could only suppress the diagnostic.

thoenissen/Reihitsu#1602 proposed the opposite at first — report and fix such an element where its value reaches a delegate type. That cannot be done: no rewrite of the element alone compiles, because the array creation never takes its target's type. A later proposal on the issue narrowed it to the outcome this doc specifies.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH3106` on the branch's base (2857c20). Each "after" is the behavior this change specifies; it is not built yet. No code-fix result changes: no fix was offered for any of these inputs before.

### 1. An element whose value is invoked, converted, assigned, or passed

```csharp
using System;
using System.Collections.Generic;
using System.Linq;

class C
{
    static void Run(Action a)
    {
    }

    void M()
    {
        var r = new[] { delegate () { return 1; } }[0]();
        new[] { delegate () { } }[0]();
        new[] { delegate () { } }[0].Invoke();
        new[] { delegate () { } }[0].BeginInvoke(null, null);
        Action x = new[] { delegate () { } }[0];
        Func<int> g = new[] { delegate () { return 1; } }[0];
        Action y;
        y = new[] { delegate () { } }[0];
        Run(new[] { delegate () { } }[0]);
        Action[] arr = new[] { delegate () { } };
        IEnumerable<Action> e = new[] { delegate () { } };
        var l = new List<Action>(new[] { delegate () { } });
        Action z = new[] { delegate () { } }.First();
    }
}
```

Before — every list is reported, and no code fix is offered:

```csharp
        var r = new[] { delegate {|RH3106:()|} { return 1; } }[0]();
        new[] { delegate {|RH3106:()|} { } }[0]();
        new[] { delegate {|RH3106:()|} { } }[0].Invoke();
        new[] { delegate {|RH3106:()|} { } }[0].BeginInvoke(null, null);
        Action x = new[] { delegate {|RH3106:()|} { } }[0];
        Func<int> g = new[] { delegate {|RH3106:()|} { return 1; } }[0];
        Action y;
        y = new[] { delegate {|RH3106:()|} { } }[0];
        Run(new[] { delegate {|RH3106:()|} { } }[0]);
        Action[] arr = new[] { delegate {|RH3106:()|} { } };
        IEnumerable<Action> e = new[] { delegate {|RH3106:()|} { } };
        var l = new List<Action>(new[] { delegate {|RH3106:()|} { } });
        Action z = new[] { delegate {|RH3106:()|} { } }.First();
```

After — nothing is reported:

```csharp
        var r = new[] { delegate () { return 1; } }[0]();
        new[] { delegate () { } }[0]();
        new[] { delegate () { } }[0].Invoke();
        new[] { delegate () { } }[0].BeginInvoke(null, null);
        Action x = new[] { delegate () { } }[0];
        Func<int> g = new[] { delegate () { return 1; } }[0];
        Action y;
        y = new[] { delegate () { } }[0];
        Run(new[] { delegate () { } }[0]);
        Action[] arr = new[] { delegate () { } };
        IEnumerable<Action> e = new[] { delegate () { } };
        var l = new List<Action>(new[] { delegate () { } });
        Action z = new[] { delegate () { } }.First();
```

### 2. An element of an array that is itself an element of an implicitly typed array

```csharp
using System;

class C
{
    void M()
    {
        Action t = new[] { new[] { delegate () { } } }[0][0];
    }
}
```

Before — reported, and no code fix is offered:

```csharp
        Action t = new[] { new[] { delegate {|RH3106:()|} { } } }[0][0];
```

After — not reported:

```csharp
        Action t = new[] { new[] { delegate () { } } }[0][0];
```

### Unchanged

These keep today's output, and RH3106-003 now states it: an array whose only other element is `null`, an element inside parentheses under `var`, and an array creation of a higher rank under `var` are not reported; and where another element gives the array its delegate type — a lambda, a method group, an expression of a delegate type, or another anonymous method with a parameter list — the list is reported and the fix removes it:

```csharp
using System;

class C
{
    void N()
    {
    }

    void M(Action someAction)
    {
        var x = new[] { delegate {|RH3106:()|} { }, () => { } };
        var y = new[] { delegate {|RH3106:()|} { }, N };
        Action w = new[] { delegate {|RH3106:()|} { }, someAction }[0];
        var u = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
    }
}
```

Fixed, with one fix at a time:

```csharp
        var x = new[] { delegate { }, () => { } };
        var y = new[] { delegate { }, N };
        Action w = new[] { delegate { }, someAction }[0];
        var u = new[] { delegate { }, delegate () { } };
```

In the last line, once one list is removed, the other anonymous method alone gives the array its element type and is no longer reported.

## Decisions

### The array's own elements decide, not the target

An element of an implicitly typed array creation takes its natural type exactly when the array's other elements give the array no delegate type without it. This is the outcome RH3106-003 already states for every other position; the gap existed only because the analyzer could not yet tell it apart, and it is closed by deciding on the array's elements rather than on the expressions around the array creation.

### What gives the array a delegate type is decided by outcome

Another element gives the array its delegate type when the array keeps that element type without the anonymous method's parameter list. That covers an expression of a delegate type, a method group, a lambda, and another anonymous method with a parameter list, each by its natural type; it does not cover `null` or an element of a type that is not a delegate type, such as `new object()`. The previous text named only "another element that is not an anonymous function and whose type is a delegate type"; the outcome reading agrees with SHARED-DIAG-011, since `new[] { delegate { }, () => { } }` compiles, and with today's output.

## Alternatives considered

- **Report and fix an element whose value reaches a delegate type** (the issue's original goal) — rejected: the array creation never takes its target's type, so `delegate { }` there has no element type to convert to (CS0826), and no fix of the element compiles.
- **Keep the gap** (report with no fix outside a list of shapes) — rejected: it asks for a change that cannot be written at that position, against SHARED-DIAG-011.
- **Count only elements that are not anonymous functions as giving the array a delegate type** (a literal reading of the previous text) — rejected: `new[] { delegate () { }, () => { } }` and `new[] { delegate () { }, delegate () { } }` keep their element type when one list is removed, so the change can be written there and SHARED-DIAG-011 requires the report; this reading would also remove diagnostics that are reported and fixed today.
