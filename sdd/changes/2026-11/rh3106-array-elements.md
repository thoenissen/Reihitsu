# RH3106 decides an element of an implicitly typed array by the array's elements alone

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH3106-003 (changed: its deliberate gap for elements of implicitly typed array creations is removed) |

## What

An anonymous method with an empty parameter list that is an element of an implicitly typed array creation (`new[] { … }`, of any rank) is decided by the array's elements alone, never by the expression the array creation, or an element taken from it, reaches:

- When none of the array's other elements gives the array a delegate type as its element type, the array takes its element type from the anonymous method's natural type, and the empty parameter list is never reported — wherever the array or a value taken from it is used.
- When the other elements give the array a delegate type without the anonymous method — an expression of a delegate type, a method group that has a natural type, a lambda, or another anonymous method with a parameter list — the list stays reported, and the fix removes it, as today.

The same holds for an anonymous method that a lambda or another anonymous method returns when that function is itself such an element, and for an array creation that is the argument of a generic method or of overloaded methods.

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

### 3. An anonymous method that an element of the array returns, and an inner array inside an explicitly typed one

```csharp
using System;

class C
{
    void M()
    {
        Action a = new[] { () => delegate () { } }[0]();
        new[] { delegate () { return delegate () { }; } }[0]()();
        var x = new Action[][] { new[] { delegate () { } } };
    }
}
```

Before — every list is reported, and no code fix is offered:

```csharp
        Action a = new[] { () => delegate {|RH3106:()|} { } }[0]();
        new[] { delegate {|RH3106:()|} { return delegate {|RH3106:()|} { }; } }[0]()();
        var x = new Action[][] { new[] { delegate {|RH3106:()|} { } } };
```

After — nothing is reported:

```csharp
        Action a = new[] { () => delegate () { } }[0]();
        new[] { delegate () { return delegate () { }; } }[0]()();
        var x = new Action[][] { new[] { delegate () { } } };
```

### 4. The array creation in further positions

```csharp
using System;
using System.Collections.Generic;

class C
{
    Action[] f = new[] { delegate () { } };

    Action[] P => new[] { delegate () { } };

    void RunMany(params Action[] a)
    {
    }

    Action[] R()
    {
        return new[] { delegate () { } };
    }

    IEnumerable<Action> Y()
    {
        yield return new[] { delegate () { } }[0];
    }

    void M(bool b, int i, Action s)
    {
        Func<Action[]> g = () => new[] { delegate () { } };
        var c = (Action[])new[] { delegate () { } };
        Action[] h = b ? new[] { delegate () { } } : null;
        (Action[] x, int y) t = (new[] { delegate () { } }, 1);
        var l = new List<Action> { new[] { delegate () { } }[0] };
        List<Action> k = [.. new[] { delegate () { } }];
        Action a = i switch
                   {
                       _ => new[] { delegate () { } }[0]
                   };
        Action n = s ?? new[] { delegate () { } }[0];
        RunMany(new[] { delegate () { } });
    }
}
```

Before — every list is reported, and no code fix is offered:

```csharp
using System;
using System.Collections.Generic;

class C
{
    Action[] f = new[] { delegate {|RH3106:()|} { } };

    Action[] P => new[] { delegate {|RH3106:()|} { } };

    void RunMany(params Action[] a)
    {
    }

    Action[] R()
    {
        return new[] { delegate {|RH3106:()|} { } };
    }

    IEnumerable<Action> Y()
    {
        yield return new[] { delegate {|RH3106:()|} { } }[0];
    }

    void M(bool b, int i, Action s)
    {
        Func<Action[]> g = () => new[] { delegate {|RH3106:()|} { } };
        var c = (Action[])new[] { delegate {|RH3106:()|} { } };
        Action[] h = b ? new[] { delegate {|RH3106:()|} { } } : null;
        (Action[] x, int y) t = (new[] { delegate {|RH3106:()|} { } }, 1);
        var l = new List<Action> { new[] { delegate {|RH3106:()|} { } }[0] };
        List<Action> k = [.. new[] { delegate {|RH3106:()|} { } }];
        Action a = i switch
                   {
                       _ => new[] { delegate {|RH3106:()|} { } }[0]
                   };
        Action n = s ?? new[] { delegate {|RH3106:()|} { } }[0];
        RunMany(new[] { delegate {|RH3106:()|} { } });
    }
}
```

After — nothing is reported; the output is the input as written.

### 5. The array creation as the argument of a generic method or of overloaded methods

```csharp
using System;

class C
{
    static T Id<T>(T t) => t;

    void Run(Action[] a)
    {
    }

    void Run(Action<int>[] a)
    {
    }

    void M()
    {
        var a = Id(new[] { delegate () { } });
        Run(new[] { delegate () { } });
    }
}
```

Before — both lists are reported, and no code fix is offered:

```csharp
        var a = Id(new[] { delegate {|RH3106:()|} { } });
        Run(new[] { delegate {|RH3106:()|} { } });
```

After — neither is reported:

```csharp
        var a = Id(new[] { delegate () { } });
        Run(new[] { delegate () { } });
```

An anonymous method passed directly, `Id(delegate () { })`, stays reported with no code fix (RH3106-002).

### 6. Two anonymous methods in an array creation with a typed target

```csharp
using System;

class C
{
    void M()
    {
        Action[] a = new[] { delegate () { }, delegate () { } };
    }
}
```

Before — both lists are reported; the fix removes the first, and the second then stays reported with no code fix:

```csharp
        Action[] a = new[] { delegate { }, delegate {|RH3106:()|} { } };
```

After — both lists are reported; the fix removes the first, and the second is then no longer reported, as under `var`:

```csharp
        Action[] a = new[] { delegate { }, delegate () { } };
```

The code-fix result is the same; only the diagnostic left on it goes away. Under Fix All the second fix is withheld, as before, because removing both lists does not compile (CS0826).

### Unchanged

These keep today's output, and RH3106-003 now states it: an array whose only other element is `null`, `default`, an expression of type `System.Delegate`, or a method group of overloaded methods, an element inside parentheses under `var`, and an array creation of a higher rank under `var` are not reported; and where another element gives the array its delegate type — a lambda, a method group, an expression of a delegate type, or another anonymous method with a parameter list — the list is reported and the fix removes it:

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
        var z = new[] { () => delegate {|RH3106:()|} { }, () => someAction };
        var u = new[] { delegate {|RH3106:()|} { }, delegate {|RH3106:()|} { } };
    }
}
```

Fixed, with one fix at a time:

```csharp
        var x = new[] { delegate { }, () => { } };
        var y = new[] { delegate { }, N };
        Action w = new[] { delegate { }, someAction }[0];
        var z = new[] { () => delegate { }, () => someAction };
        var u = new[] { delegate { }, delegate () { } };
```

In the last line, once one list is removed, the other anonymous method alone gives the array its element type and is no longer reported. Under a typed target such as `Action[]` this output is new (entry 6); under `var` it is today's.

## Decisions

### Maintainer answers (2026-11)

Asked as three output questions before the tests were written; the maintainer answered **1A, 2A, 3A**, each as recommended:

1. **A** — an anonymous method that is an element of `new[] { … }` none of whose other elements gives the array a delegate type is not reported anywhere the array or a value taken from it goes: invoked, a typed local, an assignment, an argument, a `params` argument, `IEnumerable<Action>`, `new List<Action>(…)`, `.First()`, a nested array, a lambda inside an element that returns it, `return`, and the further positions of entries 1 to 4. Where another element gives the array a delegate type, the report and the fix stay. (B, rejected: keep today's reports with no fix.)
2. **A** — another anonymous method with a parameter list, or a lambda, as the other element gives the array a delegate type: `var u = new[] { delegate () { }, delegate () { } };` and `var w = new[] { delegate () { }, () => { } };` stay reported and fixed as today, and after the first fix the second list is no longer reported; `Action[] a = new[] { delegate () { }, delegate () { } };` behaves the same (entry 6). (B, rejected: count only elements that are not anonymous functions, which leaves these unreported.)
3. **A** — an array creation passed to a generic method or to overloaded methods is not reported (entry 5). (B, rejected: keep both reported with no fix.)


### The array's own elements decide, not the target

An element of an implicitly typed array creation takes its natural type exactly when the array's other elements give the array no delegate type without it. This is the outcome RH3106-003 already states for every other position; the gap existed only because the analyzer could not yet tell it apart, and it is closed by deciding on the array's elements rather than on the expressions around the array creation.

### What gives the array a delegate type is decided by outcome

Another element gives the array its delegate type when the array keeps that element type without the anonymous method's parameter list. That covers an expression of a delegate type, a method group that has a natural type, a lambda, and another anonymous method with a parameter list, each by its natural type; it does not cover `null`, `default`, a method group of overloaded methods, which has no natural type, an expression of type `System.Delegate`, or an element of a type that is not a delegate type, such as `new object()`. The previous text named only "another element that is not an anonymous function and whose type is a delegate type"; the outcome reading agrees with SHARED-DIAG-011, since `new[] { delegate { }, () => { } }` compiles, and with today's output.

### An overload or a type inference the array decides does not choose for the element

RH3106-002 withholds the fix where overload resolution or type inference chooses among candidates for the anonymous method. Where the array creation is the argument, the array, not the anonymous method, is what they bind, and the array's element type is decided by its elements alone: without the list it has none (CS0826), whatever method receives it. So RH3106-003 applies, not RH3106-002, and the list is not reported (maintainer answer 3).

### Returned anonymous methods follow the same rule

An anonymous method that a lambda or anonymous method returns, where that function is an element of an implicitly typed array, has no delegate target: the function's return type is inferred from the anonymous method, and the array's element type from the function. RH3106-003's item on returned anonymous methods already covers this; the analyzer reported it only because the same gap decided it. Without the list it does not compile (CS0826), so it is not reported (entry 3).

## Alternatives considered

- **Report and fix an element whose value reaches a delegate type** (the issue's original goal) — rejected: the array creation never takes its target's type, so `delegate { }` there has no element type to convert to (CS0826), and no fix of the element compiles.
- **Keep the gap** (report with no fix outside a list of shapes) — rejected: it asks for a change that cannot be written at that position, against SHARED-DIAG-011.
- **Count only elements that are not anonymous functions as giving the array a delegate type** (a literal reading of the previous text) — rejected: `new[] { delegate () { }, () => { } }` and `new[] { delegate () { }, delegate () { } }` keep their element type when one list is removed, so the change can be written there and SHARED-DIAG-011 requires the report; this reading would also remove diagnostics that are reported and fixed today.
