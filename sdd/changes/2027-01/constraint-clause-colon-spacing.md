# RH6028: report the colon of a generic constraint clause without one space on each side

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | RH6028-001, RH6028-002, RH6028-003, RH6028-004, RH6028-005 (new rule); RH6021-002, RH6021-004 |
| Depends on | [Wrapped constraint clauses get one constraint per line, aligned to the first constraint](../2026-11/constraint-clause-wrap.md) |

## What

A new rule, **RH6028 "Generic type constraint colons must be spaced correctly"**, reports the colon of a `where` clause when a side it shares a line with is not exactly one space wide. Its code fix, with Fix All, puts one space there and changes nothing else.

Each side is judged on its own, as RH6021 judges the colon of a base list: a side with a line break and a side whose whitespace touches a comment are not reported. A colon that is not written is not reported either.

In both RH6028 and RH6021, the side behind the colon does not count when no code follows the colon in the file. RH6021 reported that side until now, and its fix wrote a space at the end of the file.

Not changed: every other report and fix of RH6021, every other rule, the formatter, the command-line tool, and the Playground page.

## Why

The formatter writes `where T : class` for `where T:class` (FMT-SPACE-009), but no rule reports the wrong gap, so a project that runs only the analyzers sees no diagnostic and no fix. RH6021 leaves this colon out on purpose, because it belongs to a different construct than the two colons RH6021 names.

At the end of a file, RH6021 asked for a space behind the colon that RH5602 then reported as trailing whitespace, and RH6021 reported the colon again once it was gone. A rule written after RH6021 would do the same.

## Visible output changes

In the entries about code, the first block is the input, and its marks are the diagnostics reported after the change; before it, none of them is reported and no fix is offered, except where an entry says otherwise. The second block is what the code fix writes.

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

A comment on the line of a reported colon withholds the fix until the comment stands on a line of its own, as it does for every rule (SHARED-FIX-017). Both colons are reported, and no fix is offered:

```csharp
class C<T>
    where T{|RH6028::|}/* c */ class
{
}

class D<T>
    where T{|RH6028::|}class // note
{
}
```

### A colon or a constraint that is not written

Code that is still being typed and does not compile; before and after the change, the compiler reports its own errors. The clause of `class C` has no colon and is not reported:

```csharp
class C<T> where T{}

class D<T> where T{|RH6028::|}{}
```

```csharp
class C<T> where T{}

class D<T> where T : {}
```

### No code behind the colon

The file ends directly behind the colon, as while the declaration is being typed. A colon with one space in front of it is not reported:

```csharp
class C<T> where T :
```

```csharp
class D :
```

Before the change, RH6021 reported the colon of `class D :`, and its fix wrote a space behind it, at the end of the file.

A colon without one space in front of it is reported for that side, and the fix writes only that space:

```csharp
class C<T> where T{|RH6028::|}
```

```csharp
class C<T> where T :
```

```csharp
class D{|RH6021::|}
```

```csharp
class D :
```

Before the change, RH6021 reported the colon of `class D:` as well, but its fix also wrote a space behind it.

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

### Every gap but one space is reported, and the fix writes only the gaps

The maintainer decided that every side without exactly one space is reported, whether the space is missing or the gap is too wide, and that the fix changes only the spaces, never a line break or the position of the clause.

The fix does not format the clause as a whole. Formatting it would also move the clause to a line of its own and join a wrap inside it, which are RH5110's and the formatter's questions; a user who applies the fix for a space gets only the space. The result for the gap is the formatter's either way. This departs from the issue, which asks for a fix that hands the layout to the formatter.

### Each side is judged on its own, also next to a comment or directive

The maintainer decided that a comment or directive on one side leaves the other side reported and fixed. `where T :/* c */ class` is not reported; `where T:/* c */ class` and `where T:class // note` are reported without a fix until the comment stands on a line of its own. This departs from the issue, which asks for neither a report nor a fix where a comment, directive, or disabled text stands in the gap.

### A colon that is not written is not reported

The maintainer decided that `where T{}` is not reported and that `where T:{}` is, with a fix that gives `where T : {}`. What decides is whether the colon is written, not whether the code compiles: a colon that stands in the source has a spacing, and one the parser fills in has none.

### A side behind which no code follows does not count

The maintainer decided, for RH6028 and RH6021, that the side behind the colon does not count when no code follows it in the file: `where T :` and `class D :` at the end of the file are not reported, and `where T:` and `class D:` are reported for the left side only, with fixes that write `where T :` and `class D :`. The two rules are the complete list. Nothing else is decided for incomplete code beyond this and the colon or constraint that is not written, because code with syntax errors is of no interest.

### The texts

The maintainer decided the title, the message, the code-fix title, and the page as listed above.

## Alternatives considered

- **Widen RH6021 to this colon** — rejected: it would add diagnostics of a construct the rule's page does not name to an existing rule (P11).
- **Report only a missing space** — rejected: RH6021 reports a wider gap as well, and the formatter writes exactly one space.
- **Let the fix write what the formatter writes for the whole clause** — rejected: it would join a wrap and move the clause for a diagnostic about a space.
- **Report a colon that is not written, without a fix** — rejected: the compiler already says that it is missing.
- **Report the side at the end of the file and only withhold the fix** — rejected: `where T :` would be reported although nothing about it can be corrected.
- **Title "Constraint clause colons must be spaced correctly"** — rejected: RH5110 already calls the construct generic type constraints.
- **Stay silent on the whole clause when a comment or directive stands on either side of the colon** — rejected: the side without it asks the same question as in code without comments, and every spacing rule that checks two sides decides them separately.
- **Report without a fix** — rejected: the fix changes only the whitespace of a gap, so it can be delivered for every gap the rule reports.
