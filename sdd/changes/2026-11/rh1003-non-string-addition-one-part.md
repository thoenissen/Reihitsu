# RH1003 counts an addition whose type is neither `string` nor `dynamic` as one part and reports a chain converted to `object`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH1003-001, RH1003-003, RH1003-005 |

## What

- RH1003-001 flattened every nested addition of a chain, whatever its type, so the operands of an `int` addition counted as separate parts. It now flattens only the nested additions whose type is `string` or `dynamic`.
- The new requirement RH1003-005 states that a nested addition whose own type is neither `string` nor `dynamic` — an `int` addition, the `int` addition of two `char` operands, any other `+` whose result is not a string — is one part of the chain, with or without parentheses. A chain that this leaves with two parts is not reported.
- RH1003-001 now judges the head of a chain by its own type, the result type of its `+` operator, as RH1003-005 defines it, not by the type the chain is converted to. A chain assigned to an `object` variable or passed to an `object` parameter, such as `string.Format`'s argument, was not reported; it is now reported like a chain used as a `string`.
- A chain whose own type is not `string` but whose converted type is — a chain with a `dynamic` operand, whose own type is `dynamic`, assigned to a `string` variable, returned from a method returning `string`, or the expression body of a member of type `string` — stays a head, as on `main`, and its nested `dynamic` additions are flattened like `string` additions, so it keeps `main`'s report. A `string` sub-chain under a `dynamic` addition of such a chain is flattened into it and is not reported separately (RH1003-003); `main` reported it a second time when the chain went on after the `dynamic` operand.

## Why

An addition whose type is neither `string` nor `dynamic` is computed before the concatenation and contributes one value to it. Counting its operands as parts reports two-part concatenations that the rule leaves alone by design (RH1003-001: two parts are short enough to read), and the rewrite the rule page suggests would change the result: `"a" + (x + y)` appends the sum, `$"a{x}{y}"` appends both numbers. Decided as option Q1 of thoenissen/Reihitsu#931 (relayed in thoenissen/Reihitsu#973).

A chain converted to `object` is the same chain as one used as a `string`: the conversion happens after the concatenation and changes neither its parts nor its cost, and passing a concatenation to a formatting or logging call that takes `object` is common code. Judging the head by its own type also gives the whole chain one definition of "type", the one RH1003-005 uses for a nested addition.

A chain with a `dynamic` operand that is used as a `string` is the same concatenation as one with a `string` operand; only the binding of its `+` moves to run time. Its own type is `dynamic`, so judging the head by its own type alone would drop it; its converted type keeps it.

## Visible output changes

### RH1003 · Use string interpolation instead of string concatenation — `int` addition at the start or in parentheses

Input:

```csharp
class C
{
    void M(int x, int y, string name)
    {
        var e = x + y + "a";
        var f = "a" + (x + y);
        var i = 'a' + 'b' + name;
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(int x, int y, string name)
    {
        var e = {|RH1003:x + y + "a"|};
        var f = {|RH1003:"a" + (x + y)|};
        var i = {|RH1003:'a' + 'b' + name|};
    }
}
```

After: none of the three is reported.

Unchanged on both sides of the boundary — each chain has three parts, the `int` addition counting as one, and `name + 'a'` is a `string` addition that stays flattened:

```csharp
class C
{
    void M(int x, int y, string name)
    {
        var a = {|RH1003:"Hello " + (1 + 2) + name|};
        var b = {|RH1003:x + y + "a" + name|};
        var c = {|RH1003:"a" + (x + y) + "b"|};
        var d = {|RH1003:name + 'a' + 'b'|};
    }
}
```

### RH1003 · Use string interpolation instead of string concatenation — a chain converted to `object`

Input:

```csharp
class C
{
    void M(string name)
    {
        object o = "a" + name + "b";
        var f = string.Format("{0}", "a" + name + "b");
        string s = "a" + name + "b";
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(string name)
    {
        object o = "a" + name + "b";
        var f = string.Format("{0}", "a" + name + "b");
        string s = {|RH1003:"a" + name + "b"|};
    }
}
```

After:

```csharp
class C
{
    void M(string name)
    {
        object o = {|RH1003:"a" + name + "b"|};
        var f = string.Format("{0}", {|RH1003:"a" + name + "b"|});
        string s = {|RH1003:"a" + name + "b"|};
    }
}
```

### RH1003 · Use string interpolation instead of string concatenation — a `dynamic` chain used as a `string`

Input:

```csharp
class C
{
    string M(dynamic d, string name, int x)
    {
        string s = "a" + d + "b";
        string t = "a" + name + "b" + d;
        string u = "a" + name + "b" + d + "c";
        string v = x + d + "b";
        return "Hello " + d + "!";
    }

    string N(dynamic d, string name) => name + ", " + d;
}
```

Before (`main`):

```csharp
class C
{
    string M(dynamic d, string name, int x)
    {
        string s = {|RH1003:"a" + d + "b"|};
        string t = {|RH1003:"a" + name + "b" + d|};
        string u = {|RH1003:{|RH1003:"a" + name + "b"|} + d + "c"|};
        string v = {|RH1003:x + d + "b"|};
        return {|RH1003:"Hello " + d + "!"|};
    }

    string N(dynamic d, string name) => {|RH1003:name + ", " + d|};
}
```

After: the same, except that `u` is reported once, on the whole chain:

```csharp
        string u = {|RH1003:"a" + name + "b" + d + "c"|};
```

An `int` addition inside a `dynamic` chain used as a `string` is one part (answer 4):

```csharp
class C
{
    void M(dynamic d, int x, int y)
    {
        string w = d + (x + y);
        string z = d + (x + y) + "a";
    }
}
```

Before (`main`):

```csharp
class C
{
    void M(dynamic d, int x, int y)
    {
        string w = {|RH1003:d + (x + y)|};
        string z = {|RH1003:d + (x + y) + "a"|};
    }
}
```

After: `w` is not reported, and `z` stays reported:

```csharp
class C
{
    void M(dynamic d, int x, int y)
    {
        string w = d + (x + y);
        string z = {|RH1003:d + (x + y) + "a"|};
    }
}
```

Unchanged on both sides: a `dynamic` chain converted to `dynamic` or `object`, or cast explicitly, is not reported, and the `string` sub-chain of `p` heads a chain of its own:

```csharp
class C
{
    void M(dynamic d, string name)
    {
        dynamic p = {|RH1003:"a" + name + "b"|} + d;
        dynamic q = "a" + d + "b";
        object o = "a" + d + "b";
        string c = (string)("a" + d + "b");
    }
}
```

The rule page is not changed: it describes chains of three or more parts, which stays true for both changes.

## Decisions

### An addition that is not a concatenation is one part

Decided by the maintainer for thoenissen/Reihitsu#931 Q1, and confirmed by the maintainer in this run (answer 1A of the output-question batch): an addition whose type is not `string` counts as a single part, `x + y + "a"`, `"a" + (x + y)`, and `'a' + 'b' + name` are not reported, and `"Hello " + (1 + 2) + name` and `x + y + "a" + name` stay reported. The `char` case follows from the same rule, because `'a' + 'b'` is an `int` addition. Answer 3 (below) keeps a nested `dynamic` addition flattened, so the rule as specified covers an addition whose type is neither `string` nor `dynamic`.

### A chain converted to `object` is reported

Decided by the maintainer in this run (answer 2A of the output-question batch, the skeptic's question S1, option A): `object o = "a" + name + "b"` and `string.Format("{0}", "a" + name + "b")` are reported. It is the same three-part chain whatever it is assigned or passed to. The question arose because RH1003-005 defines a nested addition's type as its own type before conversion, while the analyzer judged the head by its converted type; RH1003-001 now judges the head by its own type too, so one definition of "type" holds for the whole chain.

### A `dynamic` chain used as a `string` keeps `main`'s output

Decided by the maintainer in this run (answer 3, output question 10, option B, after the audit found that judging the head by its own type alone dropped these chains): `string s = "a" + d + "b"`, `string t = "a" + name + "b" + d` (the whole chain), and `return "Hello " + d + "!"` in a method returning `string` are reported as whole chains; `dynamic x = "a" + d + "b"` and `object o = "a" + d + "b"` stay unreported, and the cases of answer 2A are unchanged. RH1003-001 therefore has two head conditions: the own type is `string`, whatever the chain is converted to (2A), or the own type is not `string` and the converted type is `string` (B). Within such a chain, a nested `dynamic` addition is flattened, as `main` did; a nested addition of another type stays one part (RH1003-005, answer 1A). An explicit cast `(string)(…)` gives the addition no converted type of `string`, so a cast `dynamic` chain stays unreported, as on `main`. `main`'s second diagnostic on a `string` sub-chain under a `dynamic` addition is dropped, because RH1003-003 already allows one diagnostic per chain.

The second head condition also covers an addition of a user-defined type with an implicit conversion to `string`; its nested additions of that type are one part (RH1003-005), so `string s = foo + "a" + name`, reported on `main`, is not reported. That belongs to the user-defined-operator class the lead ruled rare (decision 4 of the run) and is not tested.

### An `int` addition stays one part inside a `dynamic` chain

Decided by the maintainer in this run (answer 4, output question 11, option A): answers 1A and 3B both bore on `string w = d + (x + y);` (`d` `dynamic`, `x` and `y` `int`), which `main` reports. RH1003-005 holds inside a `dynamic` chain too: `x + y` is computed first and adds one value, so `w` has two parts and is not reported, and `string z = d + (x + y) + "a";` has three parts and stays reported. Only a nested addition whose own type is `string` or `dynamic` is flattened.

### A requirement of its own

The rule has its own reason (the value is computed before the concatenation), so it is RH1003-005; RH1003-001 only narrows its flattening to `string` and `dynamic` additions and points to it.

## Alternatives considered

- **Keep flattening every addition** — rejected by the maintainer's decision; it reports two-part concatenations and suggests a rewrite that changes the result.
- **Report only a chain used as a `string`** (today's head check by converted type) — rejected by the maintainer (option B of the skeptic's question S1, answer 2A chose A).
- **Report no chain whose own type is not `string`** (option A of output question 10) — rejected by the maintainer (answer 3 chose B); it would drop `dynamic` chains used as a `string` that `main` reports.
- **Judge the nested addition by its converted type** — rejected: the operand of a concatenation is converted to `object` or `string` after the addition is computed, so the conversion says nothing about whether the addition is itself a concatenation.
