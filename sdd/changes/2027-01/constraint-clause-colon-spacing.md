# RH6028: report the colon of a generic constraint clause without one space on each side

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | RH6028-001, RH6028-002, RH6028-003, RH6028-004, RH6028-005 (new rule) |
| Depends on | [Wrapped constraint clauses get one constraint per line, aligned to the first constraint](../2026-11/constraint-clause-wrap.md) |

## What

A new rule, **RH6028 "Generic type constraint colons must be spaced correctly"**, reports the colon of a `where` clause when a side it shares a line with is not exactly one space wide. Its code fix, with Fix All, puts one space there and changes nothing else.

Each side is judged on its own, as RH6021 judges the colon of a base list: a side with a line break and a side whose whitespace touches a comment are not reported.

Not changed: RH6021 and every other rule, the formatter, the command-line tool, and the Playground page.

## Why

The formatter writes `where T : class` for `where T:class` (FMT-SPACE-009), but no rule reports the wrong gap, so a project that runs only the analyzers sees no diagnostic and no fix. RH6021 leaves this colon out on purpose, because it belongs to a different construct than the two colons RH6021 names.

## Visible output changes

In the entries about code, the first block is the input, and its marks are the diagnostics reported after the change; before it, none of them is reported and no fix is offered. The second block is what the code fix writes.

### A missing space and a wider gap

```csharp
class C<TKey, TValue>
    where TKey{|RH6028::|}notnull
    where TValue{|RH6028::|} class, new()
{
    void M<T>()
        where T {|RH6028::|}struct
    {
    }

    void N<T>()
        where T  {|RH6028::|}  class
    {
    }
}

class D<T>
    where T
        {|RH6028::|}class
{
}

class E<T>
    where T{|RH6028::|}
        class
{
}

class F<T> where T{|RH6028::|}class
{
}
```

```csharp
class C<TKey, TValue>
    where TKey : notnull
    where TValue : class, new()
{
    void M<T>()
        where T : struct
    {
    }

    void N<T>()
        where T : class
    {
    }
}

class D<T>
    where T
        : class
{
}

class E<T>
    where T :
        class
{
}

class F<T> where T : class
{
}
```

The clause of `class F` stays on its line, because RH5110 reports its position. A line break next to the colon stays as well.

### A comment or a directive in the clause

```csharp
class C<T>
    where T{|RH6028::|}
        /* c */
        class
{
}

class D<T> // note
    where T
        /* c */
        {|RH6028::|}class
{
}

class E<T>
    where T
#pragma warning disable CS0618
        {|RH6028::|}class
{
}
```

```csharp
class C<T>
    where T :
        /* c */
        class
{
}

class D<T> // note
    where T
        /* c */
        : class
{
}

class E<T>
    where T
#pragma warning disable CS0618
        : class
{
}
```

The following is not reported, before and after the change:

```csharp
class C<T>
    where T :/* c */ class
{
}

class D<T>
    where T /* c */: class
{
}
```

A comment on the line of a reported colon withholds the fix, as it does for every rule (SHARED-FIX-017):

```csharp
class C<T>
    where T{|RH6028::|}class // note
{
}
```

### The texts of the rule and its page

| Text | Value |
|---|---|
| Title and message | Generic type constraint colons must be spaced correctly |
| Code-fix title | Fix generic type constraint colon spacing |
| Page, Description | The colon `:` of a generic constraint clause (`where T : class`) must carry one space in front of it and one space behind it where the neighbouring code is on the same line. |
| Page, Why is this a problem? | A colon written tight against the tokens on either side fuses the type parameter with its constraint, and a wider gap pulls the two apart. Either way, the constraint is harder to pick out of the clause. |
| Page, How to fix it | Put a single space before and after the colon. The code fix applies this change automatically. |

The example on the page:

```csharp
internal class TestClass<T>
    where T:class
{
    void Method<TItem>()
        where TItem: new()
    {
    }
}
```

```csharp
internal class TestClass<T>
    where T : class
{
    void Method<TItem>()
        where TItem : new()
    {
    }
}
```

## Decisions

### A rule of its own

The constraint clause is a different construct than the base list and the constructor initializer RH6021 names, so it gets its own rule ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

### The fix writes only the two gaps

The fix does not format the clause as a whole. Formatting it would also move the clause to a line of its own and join a wrap inside it, which are RH5110's and the formatter's questions; a user who applies the fix for a space gets only the space. The result for the gap is the formatter's either way.

## Alternatives considered

- **Widen RH6021 to this colon** — rejected: it would add diagnostics of a construct the rule's page does not name to an existing rule (P11).
- **Report only a missing space** — rejected: RH6021 reports a wider gap as well, and the formatter writes exactly one space.
- **Stay silent on the whole clause when a comment or directive stands on either side of the colon** — rejected: the side without it asks the same question as in code without comments, and every spacing rule that checks two sides decides them separately.
- **Report without a fix** — rejected: the fix changes only the whitespace of a gap, so it can be delivered for every gap the rule reports.
