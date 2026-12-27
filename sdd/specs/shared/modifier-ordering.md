# Shared — Modifier ordering

| | |
|---|---|
| ID prefix | SHARED-MODORDER |
| Status | Active |
| Code owners | `ModifierOrderingUtilities`, `ModifierOrderingCodeFixProviderBase` |
| Uses | SHARED-DIAG-008 |

This spec covers what the two modifier ordering rules share: which declarations they check, what their code fixes write into the modifier list, and when the fixes are withheld. It applies to RH7105 (declaration keyword order) and RH7106 (`protected` before `internal`, `private` before `protected`). Which order each rule enforces, which modifier it reports, and where the fix puts each keyword is that rule's own spec.

## Non-goals

- The order each rule enforces — RH7105 and RH7106.
- How a fix lays out the code it changes — [`code-fixes.md`](code-fixes.md).
- Which accessibility a declaration should have — RH2004, RH2005, RH7104.
- The modifiers of a parameter, such as `scoped ref`, `ref readonly`, or `this ref`. C# fixes the order of several of them, so `ref scoped` and `readonly ref` do not compile, and a parameter is not one of the declarations the two rules name.
- The modifiers of an anonymous function — a lambda expression or an anonymous method, such as `async static () => …`. An anonymous function is an expression, not a declaration.

## Requirements

### SHARED-MODORDER-001 — The checked declarations

A modifier ordering rule MUST check the modifier list of every class, struct, interface, record, record struct, union, enum, delegate, field, constructor, destructor, property, event, event field, method, indexer, operator, and conversion operator declaration, of every local function, and of every accessor declaration.

An accessor's modifier list is its own: the modifiers written in front of `get`, `set`, or `init` are judged on their own, apart from the modifiers of the property or indexer that holds the accessor, and the property's modifiers are judged apart from its accessors'. A misordered accessor is reported while its property's modifiers are in order, and a misordered property is reported while its accessors' modifiers are in order; when both are misordered, each is reported.

Why: Checking the same declarations in both rules keeps them consistent: a declaration whose modifier order one rule checks is checked by the other too. An enum, a destructor, a local function, and an accessor carry a modifier list like every other declaration, and a reader compares it with the modifier lists around it in the same way. An accessor's modifiers are a list of their own because C# writes them in front of the accessor keyword, not among the property's modifiers.

Example — RH7105 checks a class, a union, a field, an event field, a property, a method, an operator, and a conversion operator:

```csharp
using System;

{|RH7105:static|} public class S
{
}

{|RH7105:readonly|} public union U(int, string);

public class C
{
    {|RH7105:static|} public int F;

    {|RH7105:static|} public event Action E;

    {|RH7105:static|} public int P { get; set; }

    {|RH7105:static|} public void M()
    {
    }

    {|RH7105:static|} public C operator +(C a, C b)
    {
        return a;
    }

    {|RH7105:static|} public implicit operator int(C c)
    {
        return 0;
    }
}
```

Example — RH7106 checks a struct, an interface, a record, a record struct, a union, a delegate, a constructor, an event, and an indexer:

```csharp
using System;

public class C
{
    internal {|RH7106:protected|} struct S
    {
    }

    internal {|RH7106:protected|} interface I
    {
    }

    internal {|RH7106:protected|} record R;

    internal {|RH7106:protected|} record struct RS;

    internal {|RH7106:protected|} union U(int, string);

    internal {|RH7106:protected|} delegate void D();

    internal {|RH7106:protected|} C()
    {
    }

    internal {|RH7106:protected|} event Action E
    {
        add
        {
        }

        remove
        {
        }
    }

    internal {|RH7106:protected|} int this[int index] => index;
}
```

Example — RH7105 checks an enum, a destructor, a local function, and an accessor:

```csharp
using System.Threading.Tasks;

public class B
{
    public enum E
    {
    }
}

public class C : B
{
    {|RH7105:new|} public enum E
    {
    }

    {|RH7105:unsafe|} extern ~C();

    public void M()
    {
        {|RH7105:async|} static Task L()
        {
            await Task.Yield();
        }
    }
}

public struct S
{
    public int P { {|RH7105:readonly|} private get; set; }
}
```

Example — RH7106 checks an enum and an accessor of a property and of an indexer:

```csharp
public class C
{
    internal {|RH7106:protected|} enum E
    {
    }

    public int P { get; internal {|RH7106:protected|} set; }

    public int this[int index] { get => index; protected {|RH7106:private|} set { } }
}
```

Example — the accessor's modifiers and the property's modifiers are judged apart:

```csharp
public class C
{
    public int A { get; internal {|RH7106:protected|} set; }

    internal {|RH7106:protected|} int B { get; private set; }

    internal {|RH7106:protected|} int R { get; protected {|RH7106:private|} set; }
}

public struct S
{
    public int P { {|RH7105:readonly|} private get; set; }

    {|RH7105:static|} public int Q { get; private set; }
}
```

The `set` accessor of `A` is reported while the property's `public` is in order; the property `B` is reported while its `private set` is in order; the same holds for RH7105 on `P` and `Q`. The property `R` and its own `set` accessor are both misordered, and each is reported.

### SHARED-MODORDER-002 — The fix writes the modifiers in its rule's order

When no comment and no directive stands between the declaration's last modifier and the token after it, the code fix MUST write the declaration's modifier keywords in the order its rule produces, keeping every keyword the declaration had. The trivia in front of the first modifier MUST stay in front of the new first modifier, and each modifier MUST be followed by a single space.

Why: The diagnostic is about the order of the keywords, so the fix writes the same keywords in the order the rule asks for. The trivia in front of the first modifier — the indentation, a comment on the same line, a documentation comment of a declaration without attributes — belongs to the declaration, not to the keyword that happened to come first.

Example — RH7105:

```csharp
class C
{
    /** lead */ {|RH7105:static|}   public int A;
}
```

```csharp
class C
{
    /** lead */ public static int A;
}
```

### SHARED-MODORDER-003 — A comment or directive between the modifiers withholds the fix

The code fix MUST NOT be offered when a comment follows a modifier on that modifier's line, when a comment or a directive of any kind, a conditional directive included (SHARED-DIAG-008), precedes any modifier but the first, or when a comment, or a directive of any kind, a conditional directive included, stands between the last modifier and the token after it. The diagnostic is still reported. A comment or directive in front of the first modifier does not withhold the fix (SHARED-MODORDER-002).

Why: The fix writes each modifier with a single space after it, so trivia between the modifiers would be dropped, and a comment written next to one keyword cannot be placed next to the same keyword in the new order. A directive behind the last modifier would end up on the line of the modifiers, where it does not parse, and a comment there could not keep its line without the fix changing the layout around it. A reported diagnostic without a fix is a supported end state.

Example — a comment after a modifier:

```csharp
class C
{
    {|RH7105:static|} /* keep */ public int Value { get; set; }
}
```

is reported, and no code fix is offered.

Example — a directive in front of a later modifier:

```csharp
class C
{
    internal
#pragma warning disable CS0169
    {|RH7106:protected|} int _value;
}
```

is reported, and no code fix is offered.

Example — a directive behind the last modifier:

```csharp
class C
{
    {|RH7105:static|} public
#pragma warning disable CS0169
    int _a;
}
```

is reported, and no code fix is offered.

Example — a comment between the last modifier and the type:

```csharp
class C
{
    {|RH7105:static|} public
    // the counter
    int _a;

    {|RH7105:static|} public
    /* the total */ int _b;
}
```

is reported, and no code fix is offered.
