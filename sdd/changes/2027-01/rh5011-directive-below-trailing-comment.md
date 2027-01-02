# RH5011 does not report a `break` whose trailing comment stands above a directive

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH5011-002; wording only: RH5011-001, RH5011-007, FMT-BLANK-006 |

## What

A preprocessor directive directly below a `break` statement exempts it from RH5011. A comment behind the `break` no longer ends that exemption: every comment that belongs to the line of the `break` may stand between the two. That is every comment that starts in front of the first line break outside a comment, whatever its kind, also when a comment there spans several lines, and the later lines of a `///` comment that starts there.

A comment on a line of its own between the `break` and the directive still counts as content, and the `break` is reported. So is a `break` with a comment behind it that documents a type below the directive, since that comment belongs to the type.

Not changed: a `break` without a directive below it, the location and the message of the diagnostic, what the code fix writes where the diagnostic is still reported, and the formatter's output.

## Why

The directive already separates the `break` from the code after it, with or without a comment behind the `break`. The formatter inserts no blank line in front of such a directive, so RH5011 kept reporting formatted code and asked for a layout the formatter does not produce, against SHARED-DIAG-010.

## Visible output changes

In each entry, the input is shown with the diagnostics reported before the change marked. After the change, none of them is reported, and no code fix is offered. Before, the code fix wrote a blank line in front of the directive.

### A comment that ends on the line of the `break`

```csharp
switch (a)
{
    case 1:
        {|RH5011:break|}; // done
#if X
    case 2:
        break;
#endif
    default:
        break;
}
```

After: not reported. The same holds for `break; /* done */`, `break; /* x */ // done`, `break; /// done`, and `break; /** done */`, and when a further comment stands between the directive and the next code.

### A comment that runs over the end of the line

```csharp
while (a > 0)
{
    {|RH5011:break|}; /* a
    b */
#pragma warning disable CS0168
    a++;
}
```

```csharp
while (a > 0)
{
    {|RH5011:break|}; /* a
    b */ // c
#pragma warning disable CS0168
    a++;
}
```

```csharp
while (a > 0)
{
    {|RH5011:break|}; /// done
    /// more
#pragma warning disable CS0168
    a++;
}
```

After: not reported.

### A comment behind the `break` that documents nothing, in front of a type

```csharp
while (true)
    {|RH5011:break|}; /// stray
#pragma warning disable CS0168
/// <summary>Text</summary>
class C
{
}
```

After: not reported. The same holds when a namespace or a local function follows the directive instead of a type with its own documentation.

### The other side of the boundary stays reported

These are reported before and after the change, and the code fix is unchanged:

```csharp
while (a > 0)
{
    {|RH5011:break|};
    // note
#pragma warning disable CS0168
    a++;
}
```

```csharp
while (a > 0)
{
    {|RH5011:break|}; // done
    // more
#pragma warning disable CS0168
    a++;
}
```

```csharp
while (true)
    {|RH5011:break|}; /// <summary>Text</summary>
#pragma warning disable CS0168
class C
{
}
```

## Decisions

### Every comment on the line of the `break` keeps the exemption

The maintainer was asked which comments between a `break` and the directive below it leave the `break` unreported, and answered `Rest: as recommended`, which accepts the standing offer without naming this question. The recommendation is therefore the decision: every comment that belongs to the line of the `break`, as *What* describes it. A comment behind the `break` is part of its line, so the directive is still the next thing below it, and formatted code is no longer reported. It covers every entry under *Visible output changes*.

### The exemption stays one requirement

RH5011-002 is changed instead of a new requirement added: the directive exempts the `break` for the same reason with and without a comment.

### RH5011-001 names a declaration behind top-level statements

RH5011 already reports a `break` in front of a namespace or a type behind the top-level statements, and RH5011-002 relies on that for a comment that documents such a type. RH5011-001 named only a statement and a switch section as the code that follows; it now names the declaration too, and RH5011-007 follows it. No diagnostic and no code fix changes.

### The rule page stays as it is

It does not mention directives, and the change narrows the report in a corner case only.

## Alternatives considered

- **Only comments that end on the line of the `break`** — rejected: a comment that runs over the line end still belongs to that line, the formatter leaves the code as written there too, and RH5011 would go on reporting formatted code.
- **Every comment, also one on a line of its own** — rejected: the formatter puts a blank line above such a comment (FMT-BLANK-011) and RH5020 reports it without one, so RH5011 would disagree with both.
- **Keep reporting every `break` with a comment** — rejected: the diagnostic asks for a blank line that the formatter does not write.
