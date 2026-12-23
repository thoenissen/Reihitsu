# RH5302 and RH5308 report an operator alone on its line

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5302-003, RH5302-004, RH5302-006 (new), RH5308-003, RH5308-004, RH5308-008 (new), FMT-BREAK-017 |

## What

RH5302 reports a `&&` or `||`, and RH5308 a conditional's `?` or `:`, that stands on a line below the code in front of it while the operand or branch behind it starts on a later line. Until now, both rules accepted such an operator when it stood in the right column.

The existing code fixes correct the new diagnostics: they join the operand or branch onto the operator's line, as the formatter does. Nothing else about the fixes changes, so they stay withheld where they were withheld, for a comment between the operator and what follows it (RH5302-005, RH5308-005) and for a conditional in parentheses that is a branch in a `for` header or a tuple (RH5308-007).

The formatter's output does not change. FMT-BREAK-017 now states that the right operand follows its operator on the operator's line, which the formatter already does.

## Why

An operator starts its line so that the line shows how it continues the expression. Without its operand, the line shows nothing, and the next line reads like the start of something new. The formatter already joins the two, and the construct is the one each rule names, so the silence was a gap of the rules ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

### RH5302 · an operator alone on its line, in its column

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                &&
                b;

        return x;
    }
}
```

Before: not reported. After: `&&` is reported, and the code fix writes:

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                && b;

        return x;
    }
}
```

### RH5308 · an operator alone on its line, in its column

```csharp
class C
{
    int M(bool a)
    {
        var x = a
                    ?
                    1
                    : 2;
        var y = a
                    ? 1
                    :
                    2;

        return x;
    }
}
```

Before: not reported. After: the `?` of `x` and the `:` of `y` are reported, and the code fix writes:

```csharp
class C
{
    int M(bool a)
    {
        var x = a
                    ? 1
                    : 2;
        var y = a
                    ? 1
                    : 2;

        return x;
    }
}
```

### RH5302 and RH5308 · a comment in front of the operator on its line

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                /* note */ &&
                b;
        var y = a
                    /* note */ ?
                    b
                    : a;

        return x;
    }
}
```

Before: not reported. After: the `&&` and the `?` are reported, and the code fixes write:

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                /* note */ && b;
        var y = a
                    /* note */ ? b
                    : a;

        return x;
    }
}
```

### RH5302 and RH5308 · a comment between the operator and what follows it

```csharp
class C
{
    bool M(bool a, bool b)
    {
        var x = a
                && // note
                b;
        var y = a
                    ? // note
                    b
                    : a;

        return x;
    }
}
```

Before: not reported. After: the `&&` and the `?` are reported, and no code fix is offered. The same holds for a comment on a line of its own, a directive, or disabled text there. A comment with the operand behind it on the operator's line, as in `&& /* note */ b`, is not reported, as before.

### Rule pages RH5302 and RH5308

The pages now say that the operand or branch follows the operator on its line. Their examples do not change.

RH5302, *Description*, before and after:

```text
This rule ensures that multi-line logical expressions place the logical operator (`&&`, `||`) at the beginning of the continuation line rather than at the end of the preceding line.
```

```text
This rule ensures that multi-line logical expressions place the logical operator (`&&`, `||`) at the beginning of the continuation line, followed by its right operand, rather than at the end of the preceding line or on a line of its own.
```

RH5302, *How to fix it*, before and after:

```text
Move the logical operator from the end of the line to the beginning of the next line.
```

```text
Put the logical operator at the beginning of the line that its right operand starts on.
```

RH5308, *Description*, before and after:

```text
This rule ensures that a conditional (ternary) expression that spans multiple lines places its `?` and `:` tokens at the start of their own lines, indented consistently relative to the condition.
```

```text
This rule ensures that a conditional (ternary) expression that spans multiple lines places its `?` and `:` tokens at the start of their own lines, each followed by its branch and indented consistently relative to the condition.
```

RH5308, *How to fix it*, before and after:

```text
Put each `?` and `:` at the beginning of its own line and indent it one level deeper than the condition.
```

```text
Put each `?` and `:` at the beginning of its own line, with its branch behind it on that line, and indent it one level deeper than the condition.
```

## Decisions

### An operator alone on its line is reported

The maintainer decided for both rules that an operator alone on its line is reported, because the formatter joins it and the gap is the rules' own (P11).

### The report is a requirement of its own

RH5302-006 and RH5308-008 state the report apart from the column requirements RH5302-002 and RH5308-002, because its reason differs: the column shows the structure of the expression, and the operand on the operator's line gives that line its meaning. An operator that violates both still gets one diagnostic.

## Alternatives considered

- **Report every binary operator that stands alone on its line** — rejected: other operators are a non-goal of RH5302, and the formatter may join them without a rule that asks for it.
