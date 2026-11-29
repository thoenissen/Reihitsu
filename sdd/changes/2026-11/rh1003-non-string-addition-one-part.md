# RH1003 counts an addition whose type is not `string` as one part and reports a chain converted to `object`

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | RH1003-001, RH1003-005 |

## What

- RH1003-001 flattened every nested addition of a chain, whatever its type, so the operands of an `int` addition counted as separate parts. It now flattens only the nested additions whose type is `string`.
- The new requirement RH1003-005 states that a nested addition whose own type is not `string` — an `int` addition, the `int` addition of two `char` operands, any other `+` whose result is not a string — is one part of the chain, with or without parentheses. A chain that this leaves with two parts is not reported.
- RH1003-001 now judges the head of a chain by its own type, the result type of its `+` operator, as RH1003-005 defines it, not by the type the chain is converted to. A chain assigned to an `object` variable or passed to an `object` parameter, such as `string.Format`'s argument, was not reported; it is now reported like a chain used as a `string`.

## Why

An addition whose type is not `string` is computed before the concatenation and contributes one value to it. Counting its operands as parts reports two-part concatenations that the rule leaves alone by design (RH1003-001: two parts are short enough to read), and the rewrite the rule page suggests would change the result: `"a" + (x + y)` appends the sum, `$"a{x}{y}"` appends both numbers. Decided as option Q1 of thoenissen/Reihitsu#931 (relayed in thoenissen/Reihitsu#973).

A chain converted to `object` is the same chain as one used as a `string`: the conversion happens after the concatenation and changes neither its parts nor its cost, and passing a concatenation to a formatting or logging call that takes `object` is common code. Judging the head by its own type also gives the whole chain one definition of "type", the one RH1003-005 uses for a nested addition.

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

The rule page is not changed: it describes chains of three or more parts, which stays true for both changes.

## Decisions

### A non-`string` addition is one part

Decided by the maintainer for thoenissen/Reihitsu#931 Q1, and confirmed by the maintainer in this run (answer 1A of the output-question batch): an addition whose type is not `string` counts as a single part, `x + y + "a"`, `"a" + (x + y)`, and `'a' + 'b' + name` are not reported, and `"Hello " + (1 + 2) + name` and `x + y + "a" + name` stay reported. The `char` case follows from the same rule, because `'a' + 'b'` is an `int` addition.

### A chain converted to `object` is reported

Decided by the maintainer in this run (answer 2A of the output-question batch, the skeptic's question S1, option A): `object o = "a" + name + "b"` and `string.Format("{0}", "a" + name + "b")` are reported. It is the same three-part chain whatever it is assigned or passed to. The question arose because RH1003-005 defines a nested addition's type as its own type before conversion, while the analyzer judged the head by its converted type; RH1003-001 now judges the head by its own type too, so one definition of "type" holds for the whole chain.

### A requirement of its own

The rule has its own reason (the value is computed before the concatenation), so it is RH1003-005; RH1003-001 only narrows its flattening to `string` additions and points to it.

## Alternatives considered

- **Keep flattening every addition** — rejected by the maintainer's decision; it reports two-part concatenations and suggests a rewrite that changes the result.
- **Report only a chain used as a `string`** (today's head check by converted type) — rejected by the maintainer (option B of the skeptic's question S1, answer 2A chose A).
- **Judge the nested addition by its converted type** — rejected: the operand of a concatenation is converted to `object` or `string` after the addition is computed, so the conversion says nothing about whether the addition is itself a concatenation.
