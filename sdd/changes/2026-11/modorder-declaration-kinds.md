# RH7105 and RH7106 check enum, destructor, local-function, and accessor modifiers

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | SHARED-MODORDER-001, RH7105-004, RH7106-004 |

## What

The two modifier ordering rules, RH7105 (declaration keyword order) and RH7106 (`protected internal`, `private protected`), check four more declaration kinds: enum declarations, destructor declarations, local functions, and accessor declarations. SHARED-MODORDER-001 names them, and states that an accessor's modifier list is judged apart from the modifiers of the property or indexer that holds it. Each new diagnostic gets the fix both rules already offer (RH7105-004, RH7106-004, SHARED-MODORDER-002), withheld as SHARED-MODORDER-003 states. RH7105-004 and RH7106-004 gain an example for the new kinds; their normative text does not change. The rule pages name the declarations the rules check.

The order each rule enforces does not change, and each part of a partial declaration is still judged by the modifiers it carries (SHARED-DIAG-004).

## Why

An enum, a destructor, a local function, and an accessor each carry a modifier list, the construct both rules name, and both rules skipped them only because their list of declaration kinds left them out. This is the rule's own gap in the sense of [The formatter may do more than the analyzers (P11)](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11), decided as such on thoenissen/Reihitsu#1338: a declaration written `new public enum E` or `async static void L()` reads differently from its neighbours for the same reason a misordered method does.

## Visible output changes

Each input below is reported today by neither rule; after the change it is reported, and the code fix rewrites it.

RH7105 on an enum:

```csharp
public class B
{
    public enum E
    {
    }
}

public class C : B
{
    new public enum E
    {
    }
}
```

Before: not reported.

After: `new` is reported by RH7105, and the fix writes:

```csharp
public class B
{
    public enum E
    {
    }
}

public class C : B
{
    public new enum E
    {
    }
}
```

RH7105 on a destructor:

```csharp
public class C
{
    unsafe extern ~C();
}
```

Before: not reported.

After: `unsafe` is reported by RH7105, and the fix writes:

```csharp
public class C
{
    extern unsafe ~C();
}
```

RH7105 on a local function:

```csharp
using System.Threading.Tasks;

public class C
{
    public void M()
    {
        async static Task L()
        {
            await Task.Yield();
        }
    }
}
```

Before: not reported.

After: `async` is reported by RH7105, and the fix writes:

```csharp
using System.Threading.Tasks;

public class C
{
    public void M()
    {
        static async Task L()
        {
            await Task.Yield();
        }
    }
}
```

RH7105 on an accessor:

```csharp
public struct S
{
    public int P { readonly private get; set; }
}
```

Before: not reported.

After: `readonly` is reported by RH7105, and the fix writes:

```csharp
public struct S
{
    public int P { private readonly get; set; }
}
```

RH7106 on an enum and on the accessors of a property and an indexer:

```csharp
public class C
{
    internal protected enum E
    {
    }

    public int P { get; internal protected set; }

    public int this[int index] { get => index; protected private set { } }
}
```

Before: not reported.

After: `protected` of the enum, `protected` of `P`'s `set`, and `private` of the indexer's `set` are reported by RH7106, and the fix writes:

```csharp
public class C
{
    protected internal enum E
    {
    }

    public int P { get; protected internal set; }

    public int this[int index] { get => index; private protected set { } }
}
```

A destructor and a local function carry no accessibility, so RH7106 reports neither.

Rule pages: the description of `documentation/rules/RH7105.md` and of `documentation/rules/RH7106.md` gains the sentence "It checks the modifiers of every type and member declaration, of local functions, and of property and indexer accessors." (RH7105: "The rule checks …"). Their examples do not change.

## Decisions

### An accessor's modifiers are judged apart from its property's

The modifiers in front of `get`, `set`, or `init` form their own list; the property's or indexer's modifiers form another. Each list is judged and fixed on its own, so a property and one of its accessors can each carry a diagnostic. C# writes the two lists apart, so neither rule has a reason to compare across them.

### Parameters and anonymous functions stay out

A parameter's modifiers are not checked: C# fixes the order of several of them (`scoped ref`, `ref readonly`; `ref scoped` reports CS9349 and `readonly ref` reports CS9190), so the RH7105 order would produce code that does not compile, and a parameter is not one of the declarations the rules name. A lambda expression or anonymous method is an expression, not a declaration, so its modifiers (`async static () => …`) are not checked either; under P11 a different construct gets its own rule rather than widening these two. Both are non-goals of `shared/modifier-ordering.md`.

## Alternatives considered

- **Judge an accessor's modifiers together with its property's** — rejected: the two lists stand at different places in the source, and a combined list has no order a fix could write.
- **Check the modifiers of parameters too** — rejected: the RH7105 order contradicts the order C# requires for several parameter modifiers.
