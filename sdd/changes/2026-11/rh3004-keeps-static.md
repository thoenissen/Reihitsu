# The RH3004 fix keeps `static`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH3004-003 (changed), RH3004-006, RH3004-008, RH3004-009, and RH3004-011 (wording follows RH3004-003) |

## What

The RH3004 code fix carries the `static` modifier of an anonymous method over to the lambda it writes, as it already carries over `async`. Where an anonymous method has both, the lambda has both in the order they were written. Until now the fix wrote only `async` and dropped `static`.

## Why

`static` on an anonymous function is the author's statement that it captures nothing (no local, no parameter, no `this`), and the compiler checks it. A lambda states and checks the same thing with the same keyword; C# treats both under one feature, the static anonymous function of C# 9, so a `static` lambda compiles wherever the `static` anonymous method did. Dropping the keyword gives the same delegate and still compiles, but it silently removes a guarantee the author wrote, and a later edit that captures a variable is no longer rejected. The fix already keeps `async` for the same reason: the parameter list and the modifiers are the parts of the anonymous method that keep their meaning in a lambda.

## Visible output changes

Each "before" is the output of `scripts/apply-fix.sh RH3004` on this branch's base (66188c0); each "after" is what this change specifies, which the formatter leaves unchanged. The change is not built yet.

### 1. A `static` anonymous method with an expression body

```csharp
using System;

class C
{
    void M()
    {
        N(static delegate (int x) { return x + 1; });
    }

    void N(Func<int, int> f)
    {
    }
}
```

Before:

```csharp
        N((int x) => x + 1);
```

After:

```csharp
        N(static (int x) => x + 1);
```

### 2. A `static` anonymous method with a block body

The block aligns under the parameter list's `(`, as for every `static` lambda without `async` (FMT-INDENT-028), so it moves right by the width of `static `.

```csharp
using System;

class C
{
    void M()
    {
        Action<int> b = static delegate (int x) { Console.WriteLine(x); };
    }
}
```

Before:

```csharp
        Action<int> b = (int x) =>
                        {
                            Console.WriteLine(x);
                        };
```

After:

```csharp
        Action<int> b = static (int x) =>
                               {
                                   Console.WriteLine(x);
                               };
```

A block the formatter already laid out stays in its column. The formatter aligns the block of a `static` anonymous method at `delegate` (FMT-INDENT-031), and the lambda's `(` takes the column `delegate` stood in, so the block keeps that column; dropping `static` would move it left by the width of `static `.

```csharp
        Action<int> b = static delegate (int x)
                               {
                                   Console.WriteLine(x);
                               };
```

Before:

```csharp
        Action<int> b = (int x) =>
                        {
                            Console.WriteLine(x);
                        };
```

After:

```csharp
        Action<int> b = static (int x) =>
                               {
                                   Console.WriteLine(x);
                               };
```

### 3. `static` and `async`, in either order

The order is kept as written. The block aligns under `async` (FMT-INDENT-028), so it stays where it was for `async static` and moves for `static async`.

```csharp
using System;
using System.Threading.Tasks;

class C
{
    void M()
    {
        Func<Task> c = static async delegate () { await Task.Delay(1); };
        Func<Task> d = async static delegate () { await Task.Delay(1); };
    }
}
```

Before:

```csharp
        Func<Task> c = async () =>
                       {
                           await Task.Delay(1);
                       };
        Func<Task> d = async () =>
                       {
                           await Task.Delay(1);
                       };
```

After:

```csharp
        Func<Task> c = static async () =>
                              {
                                  await Task.Delay(1);
                              };
        Func<Task> d = async static () =>
                       {
                           await Task.Delay(1);
                       };
```

### 4. A comment over several lines in the parameter list

The parameter list moves into the column `delegate` stood in, behind `static` and one space; the comment's later line keeps its column (RH3004-011).

```csharp
using System;

class C
{
    void M()
    {
        Func<int, int> a = static delegate (int x /* first
                                                     second */) { return x; };
    }
}
```

Before:

```csharp
        Func<int, int> a = (int x /* first
                                                     second */) => x;
```

After:

```csharp
        Func<int, int> a = static (int x /* first
                                                     second */) => x;
```

The rule page `documentation/rules/RH3004.md` does not change: its example has no modifier.

## Decisions

### The maintainer's answer

The maintainer answered the output questions on the four visible output changes "as recommended":

- Entry 1: the lambda keeps `static`.
- Entry 2: the lambda keeps `static`, and its block aligns under `(`.
- Entry 3: `static` and `async` keep the order they were written in.
- Entry 4: the lambda keeps `static`, and the comment's later line keeps its column.

### `static` and `async` keep the order they were written in

Both orders compile, on an anonymous method and on a lambda, and no Reihitsu rule or formatter phase orders a lambda's modifiers. The fix keeps what the author wrote and does not introduce an order of its own.

### Requirement wording

RH3004-003 states the modifiers the fix carries over. RH3004-006 names the anchor as `async`, otherwise the opening parenthesis of the parameter list, wherever `static` stands, so `static` is never the anchor, which FMT-INDENT-028 already decides. RH3004-008 and RH3004-009 name `static` among the tokens an anonymous method can start with, which they already covered as "its first token". RH3004-011 places the parameter list behind the lambda's last modifier instead of only behind `async`.

## Alternatives considered

- **Keep dropping `static`** (option B of the issue): rejected. The result compiles, but the fix silently removes a compiler-checked guarantee the author wrote.
- **Write the modifiers in a fixed order, `static async`**: rejected. Nothing in the repository decides an order for a lambda's modifiers, and reordering them would be an edit nobody asked for.
