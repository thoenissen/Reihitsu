# RH1003 counts an addition whose type is not `string` as one part

| | |
|---|---|
| Status | Draft |
| Date | 2026-11 |
| Affected requirements | RH1003-001, RH1003-005 |

## What

- RH1003-001 flattened every nested addition of a chain, whatever its type, so the operands of an `int` addition counted as separate parts. It now flattens only the nested additions whose type is `string`.
- The new requirement RH1003-005 states that a nested addition whose own type is not `string` — an `int` addition, the `int` addition of two `char` operands, any other `+` whose result is not a string — is one part of the chain, with or without parentheses. A chain that this leaves with two parts is not reported.

## Why

An addition whose type is not `string` is computed before the concatenation and contributes one value to it. Counting its operands as parts reports two-part concatenations that the rule leaves alone by design (RH1003-001: two parts are short enough to read), and the rewrite the rule page suggests would change the result: `"a" + (x + y)` appends the sum, `$"a{x}{y}"` appends both numbers. Decided as option Q1 of thoenissen/Reihitsu#931 (relayed in thoenissen/Reihitsu#973).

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

The rule page is not changed: it describes chains of three or more parts, which stays true.

## Decisions

### A non-`string` addition is one part

Decided by the maintainer for thoenissen/Reihitsu#931 Q1: an addition whose type is not `string` counts as a single part, `x + y + "a"` and `"a" + (x + y)` are not reported, and `"Hello " + (1 + 2) + name` stays reported. The `char` case follows from the same rule, because `'a' + 'b'` is an `int` addition.

### A requirement of its own

The rule has its own reason (the value is computed before the concatenation), so it is RH1003-005; RH1003-001 only narrows its flattening to `string` additions and points to it.

## Alternatives considered

- **Keep flattening every addition** — rejected by the maintainer's decision; it reports two-part concatenations and suggests a rewrite that changes the result.
- **Judge the nested addition by its converted type** — rejected: the operand of a concatenation is converted to `object` or `string` after the addition is computed, so the conversion says nothing about whether the addition is itself a concatenation.
