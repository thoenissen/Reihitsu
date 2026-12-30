# RH2009 counts without type information

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH2009-003 (changed), RH2009-008 (added); PLAY-016, PLAY-018, PLAY-020, PLAY-021, PLAY-022, PLAY-025 (changed), PLAY-023, PLAY-024 (retired) |
| Depends on | [Complexity rule for methods](../2026-11/method-complexity-rule.md), [The Playground shows how the cognitive complexity is counted](playground-cognitive-complexity.md) |

## What

The cognitive complexity of a member follows from the member's own source (RH2009-008). Two increments of RH2009-003 asked the compiler for types until now, and change:

- `&`, `|`, and `^` never count, whatever their operands are. `&&` and `||` count as before.
- Recursion is a call by the member's own name with no receiver or on `this`, whatever its arguments are. It still adds 1 once per member.

The Playground shows these totals without type information. It downloads no .NET types (PLAY-023 retired) and no longer says that a type is unknown (PLAY-024 retired). It still leaves out the members that `[GeneratedCode]` keeps RH2009 from judging (PLAY-021), and now also the accessors of a marked property, indexer, or event, whose notes it showed by mistake.

This replaces two decisions of *Complexity rule for methods*, *What scores, and how*: that `&`, `|`, and `^` count on `bool` and `bool?`, and that a call of the member on any receiver is recursion.

## Why

The same text scored differently depending on declarations elsewhere: `order.State & mask` counted 1 for two `bool` values and 0 for two values of an enum. A reader cannot check such a number by reading the method. The Playground, which sees only the pasted code, had to download about 3 MB of .NET types, guess where a total could be wrong, and warn about it, and was still wrong without a warning in some cases.

## Visible output changes

### 1. RH2009 · `&`, `|`, and `^`

With `{ "design": { "maximumMethodComplexity": 3 } }`; each method holds an `if` (1) with a `while` inside it (2):

```csharp
using System;

class C
{
    private bool _a, _b, _c;

    void One() { if (_a) { while (_a & _b) { } } }
    void Mixed() { if (_a) { while (_a && _b & _c) { } } }
    void Inside() { if (_a) { while (_a && (_b | _c) && _a) { } } }
    void Between() { if (_a) { while ((_a && _b) & (_b && _c)) { } } }
    void Flags(DayOfWeek x, DayOfWeek y) { if (_a) { while ((x & y) != 0) { } } }
}
```

| Method | Before (`main`) | After |
|---|---|---|
| `One` | 4, reported | 3, not reported |
| `Mixed` | 5, reported | 4, reported |
| `Inside` | 6, reported | 4, reported |
| `Between` | 6, reported | 5, reported |
| `Flags` | 3, not reported | 3, not reported |

A total that changes for this reason gets lower, never higher.

### 2. RH2009 · recursion

With the same limit; each method has the complexity 3 without a point for recursion. The receiver is the expression directly in front of the name; every receiver other than `this` itself scores as `Left` does, and parentheses, `!`, and `?.` make no difference:

| Call in the method | Before (`main`) | After |
|---|---|---|
| `Save(n - 1)`, `this.Save(n - 1)`, `Save<T>(n - 1)` | 4, reported | 4, reported |
| `(this).Save(n - 1)`, `this!.Save(n - 1)`, `this?.Save(n - 1)`, `(this.Save)(n - 1)` | 4, reported | 4, reported |
| `((Node)this).Save(n - 1)`, `(this as Node).Save(n - 1)` | 4, reported | 3, not reported |
| `Left.Save(n - 1)`, `Left?.Save(n - 1)` on another `Node`; `Node.Save(n - 1)` with a static `Save` | 4, reported | 3, not reported |
| `Save("x")`, `Save(n, true)`, which call another overload | 3, not reported | 4, reported |
| `Save(n)`, which calls a local function or a delegate named `Save` | 3, not reported | 4, reported |
| `_store.Save(n)` on another type, `base.Save(n)` | 3, not reported | 3, not reported |
| `Save(n)` in the explicit interface implementation `void IStore.Save(int n)` | 3, not reported | 3, not reported |
| `this.Save(n)` in a local function `Save`, which calls the method `Save` | 3, not reported | 3, not reported |

### 3. Playground · the totals and the notes

The notes follow changes 1 and 2: no `+1 &`, `+1 |`, or `+1 ^`, and `+1 recursion` for the calls of change 2. With the checkbox ticked, `Order` declared nowhere, and the output

```csharp
class C
{
    private Order _order;

    bool Package(Order order, bool strict)
    {
        return order.IsPaid & strict;
    }

    int Find(int id)
    {
        return _order.Find(id);
    }
}
```

Before: `Package: total 0`, `Find: total 0`, and below the button the line

```text
Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.
```

After: `Package: total 0`, `Find: total 0`, and no line. The line is never shown any more.

### 4. Playground · the download of the .NET types

The rows are complete.

| Case | Before (`main`) | After |
|---|---|---|
| The checkbox is ticked for the first time | the line `Loading .NET type information…` until the types are there, then the notes | the notes at once, no line |
| The types cannot be loaded | the line `The .NET type information could not be loaded, so the complexity is not shown.`, no notes | cannot happen; the notes |
| Every member is marked `[GeneratedCode]` | the line about the download, then `This code has no member that RH2009 scores.` | `This code has no member that RH2009 scores.` at once |

### 5. Playground · code marked with `[GeneratedCode]`

Two things change. The rows of both tables are complete; all other marked code has notes, or none, as before.

**A marked property, indexer, or event with accessors** no longer shows the notes of its accessors. This was a defect: PLAY-021 already demanded no notes there, and RH2009 reports nothing on these accessors in a project.

```csharp
using System;
using System.CodeDom.Compiler;

class C
{
    private int _value;
    private Action _done;

    [GeneratedCode("tool", "1.0")]
    public int Marked
    {
        get => _value > 0 ? 1 : 0;
        set => _value = value;
    }

    [GeneratedCode("tool", "1.0")]
    public int Arrow => _value > 0 ? 1 : 0;

    [GeneratedCode("tool", "1.0")]
    public event Action Done
    {
        add => _done += value;
        remove => _done -= value;
    }

    public int Half
    {
        [GeneratedCode("tool", "1.0")]
        get => _value > 0 ? 1 : 0;
        set => _value = value;
    }
}
```

| Code | Before (`main`) | After |
|---|---|---|
| `Marked` | `get: total 1`, `+1 ?:`, and `set: total 0` | no notes |
| `Done` | `add: total 0` and `remove: total 0` | no notes |
| an indexer with accessors, marked like `Marked` | the notes of its accessors | no notes |
| a local function in an accessor of a marked property, indexer, or event | its notes | no notes |
| a `partial` property, indexer, or event with accessors, marked on either part | the notes of its accessors | no notes, except for the shape below |
| `Arrow` | no notes | no notes |
| `Half`, whose `get` alone is marked | `set: total 0` | `set: total 0` |

Code that holds nothing but such members and unscored ones now shows the line `This code has no member that RH2009 scores.`

**A `partial` member marked only on the part without a body** shows the notes of the part with the body when the two parts write the .NET type of a parameter in two ways and the page cannot see that both name one type. The compiler matches the parts by the types of their parameters, and the page knows only the few .NET types that PLAY-022 names: it matches `System.Int32` with `int`, but not `System.Collections.Generic.List<int>` with `List<int>`.

```csharp
using System.CodeDom.Compiler;
using System.Collections.Generic;

partial class C
{
    [GeneratedCode("tool", "1.0")]
    public partial C(System.Collections.Generic.List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial int this[System.Collections.Generic.List<int> values] { get; }

    [GeneratedCode("tool", "1.0")]
    public partial int Same(List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial int Other(System.Collections.Generic.List<int> values);

    [GeneratedCode("tool", "1.0")]
    public partial System.Collections.Generic.List<int> Result(int value);
}

partial class C
{
    public partial C(List<int> values)
    {
    }

    public partial int this[List<int> values] => values == null ? 0 : 1;

    public partial int Same(List<int> values)
    {
        return values == null ? 0 : 1;
    }

    public partial int Other(List<int> values)
    {
        return values == null ? 0 : 1;
    }

    public partial List<int> Result(int value)
    {
        return value > 0 ? new List<int>() : null;
    }
}
```

| Member | Before (`main`) | After |
|---|---|---|
| `Same`, whose parts write the parameter's type alike | no notes | no notes |
| `Result`, whose parts differ in the return type alone | no notes | no notes |
| `Other` | no notes | `Other: total 1` and `+1 ?:` |
| the constructor `C` | no notes | `C: total 0` |
| the indexer, written with `=>` | no notes | `this: total 1` and `+1 ?:` |
| the indexer, written with `get` and `set` accessors | the notes of its accessors | the notes of its accessors |
| any of them, marked on the part with the body | no notes, but the notes of the accessors of an indexer that has them | no notes |

RH2009 judges none of these members in a project.

### 6. The rule page and the scoring guide

`documentation/rules/RH2009.md` and `documentation/cognitive-complexity.md` state changes 1 and 2, and the guide no longer says that a total of the Playground can differ because of unknown types; it names the project's preprocessor symbols and its limit instead.

## Decisions

### The count uses no type information

The maintainer decided to go on with the change, although it reverses two accepted decisions. The Playground's line about unknown types goes with it.

### `&`, `|`, and `^` never count

The maintainer decided this for all operands: flag and mask code is not a decision the reader has to follow. `&&` and `||` count as before, and the compound assignments still score nothing. What the operators separate follows from the existing counting: like a comparison or a call, a `&` between two `&&` starts a new sequence, and one that is an operand of a `&&` does not interrupt it.

### Recursion goes by the own name, with no receiver or `this`

The maintainer decided this, whatever the number of arguments: it is the simplest rule that rarely charges a wrapper or an override for passing a call on. The price is a tree walk, `Left.Depth()`, that loses its point, and a call of another overload, a local function, or a delegate of the same name that gains one.

### Parentheses, `!`, and `?.` do not change the receiver, a cast does

The maintainer decided that `(this).M(…)`, `this!.M(…)`, `this?.M(…)`, and `(this.M)(…)` keep the point, because parentheses, `!`, and `?.` do not change what is called, and that `((C)this).M(…)` and `(this as C).M(…)` lose it, because a cast makes a different receiver.

### A call that can never be recursion does not count

The maintainer decided that a call by the simple name in an explicit interface implementation scores nothing: no call by that name reaches the implementation, and the declaration shows it. The same reason covers `this.Save(n)` in a local function `Save`: no call on `this` reaches a local function.

### The Playground drops the type download

The maintainer decided this although the `partial` members of section 5 then show notes that RH2009 does not have: only this rare shape changes, while the download costs every visitor who ticks the checkbox. An indexer of that shape with accessors keeps the notes it has today, for the same reason.

### The accessors of marked members are corrected in this change

The Playground's notes on the accessors of a marked property, indexer, or event contradicted PLAY-021. The requirement stays as it is and now names the case. The change reworks how the page finds out which marked code is judged, so the defect is fixed with it.

## Alternatives considered

- **Keep the type information** — rejected: a total depends on code the reader and the Playground do not see.
- **`&`, `|`, and `^` always count** — rejected: every mask and flag combination would score.
- **Recursion only when the number of arguments matches the parameters** — rejected: optional parameters, `params`, and extension methods make "matches" a rule of its own, and overloads that differ in their types would count all the same.
- **Every call by the own name, on any receiver** — rejected: wrappers and overrides, `_store.Save(n)` and `base.Save(n)`, would be charged for passing a call on.
- **Only the plain spelling `this.M(…)`** — rejected: parentheses, a `!`, or a `?.` would take the point from the same call.
- **No point for recursion** — rejected: every recursive member would lose it.
- **Keep the download for `[GeneratedCode]` alone** — rejected: about 3 MB and a loading line for every visitor who ticks the checkbox, to hide the notes of one rare shape.
- **Declare more .NET types in the page instead of downloading them** — rejected: any such list leaves the next type out.
