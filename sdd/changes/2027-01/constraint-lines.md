# RH5128, RH5129, and RH5130: the constraints of a `where` clause start on the line of the colon, are on one line or one per line, and end their lines with the commas

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | the new specs RH5128, RH5129, and RH5130; FMT-BREAK-037 (its `Why` names the new rules, no output change) |

## What

Three new layout rules for the constraints of a generic constraint clause, all warnings that are enabled by default and all with a code fix that supports Fix All:

- **RH5128 — The first constraint should be on the same line as the colon** reports a first constraint below the clause's colon when no comment or directive stands between the two.
- **RH5129 — Constraints should either all be on one line or each on its own line** reports constraints that have a line break between two of them or inside one and of which two neighbours share a line.
- **RH5130 — Comma must be on same line as previous constraint** reports a comma that starts a line.

They hold for every declaration that can own a constraint clause. Each fix lays out the whole clause as the formatter does and keeps the code of each constraint.

## Why

The formatter lays out a wrapped constraint clause with one constraint per line, aligned under the first one behind the colon, and with the commas at the end of the lines (FMT-BREAK-037, FMT-INDENT-032), but no rule reported a clause that departs from it, so code that is not run through the formatter could keep it. RH5110 judges only the position of the `where` keyword. Parameters, the arguments of a call, and the arguments of an attribute have rules for the same three mistakes; a constraint list is a different construct, so it gets rules of its own ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

## Visible output changes

Before this change, none of the clauses below was reported by a rule for the layout of its constraints, and none had a fix.

### What is reported

```csharp
using System;

class C
{
    void M1<T>()
        where T :
            {|RH5128:IDisposable|}
    {
    }

    void M2<T>()
        where T :
            {|RH5128:class|}, new()
    {
    }

    void M3<T>()
        where T : {|RH5129:class, IComparable<T>,
            IEquatable<T>, new()|}
    {
    }

    void M4<T>()
        where T : {|RH5129:IEquatable<(int, // c
                              string)>, new()|}
    {
    }

    void M5<T>()
        where T : {|RH5129:IEquatable<
                      T>, new()|}
    {
    }

    void M6<T>()
        where T : class
                  {|RH5130:,|} new()
    {
    }

    void M7<T>()
        where T :
            {|RH5129:{|RH5128:class|}
            {|RH5130:,|} IDisposable, new()|}
    {
    }
}
```

These stay without a diagnostic:

```csharp
using System;

class C
{
    void M1<T>()
        where T : class, new()
    {
    }

    void M2<T>()
        where T : class,
            new()
    {
    }

    void M3<T>()
        where T
            : class, new()
    {
    }

    void M4<T>()
        where
            T : class, new()
    {
    }

    void M5<T>()
        where T : IEquatable<
                      T>
    {
    }
}
```

The column of `new()` in the second clause and the line breaks in the last three are not reported, although the formatter changes them.

### Comments and directives: what is reported

```csharp
using System;

class C
{
    void M1<T>()
        where T : // c
                  class
    {
    }

    void M2<T>()
        where T : // c
                  class, new()
    {
    }

    void M3<T>()
        where T :
#pragma warning disable CS0168
                  class, new()
    {
    }

    void M4<T>()
        where T // c
            : class, new()
    {
    }

    void M5<T>()
        where T : class, /* c
                  d */ new()
    {
    }
}
```

is not reported: the formatter keeps the first constraint or the colon on its line there, all constraints stand on one line, and code behind the last line of a comment belongs to the line on which the comment starts. These are reported:

```csharp
using System;

class C
{
    void M1<T>()
        where T : // c
                  {|RH5129:class, IDisposable,
                  new()|}
    {
    }

    void M2<T>()
        where T : class // c
                  {|RH5130:,|} new()
    {
    }

    void M3<T>()
        where T : class
#pragma warning disable CS0168
                  {|RH5130:,|} new()
    {
    }
}
```

The fix is not offered for the last two clauses, which the formatter refuses.

### A file with a syntax error

None of the rules reports anything while the file holds a syntax error, wherever the error is:

```csharp
using System;

class C
{
    int _broken = ;

    void M1<T>()
        where T :
            class, IDisposable
            , new()
    {
    }
}
```

### What the fixes write

Input:

```csharp
using System;

class C
{
    void M1<T>()
        where T :
            {|RH5128:IEquatable< int >|}
    {
    }

    void M2<T>()
        where T :
            {|RH5128:class|}, new()
    {
    }

    void M3<T>()
        where T : {|RH5129:class, IEquatable< (int,int) >,
            new( )|}
    {
    }

    void M4<T>()
        where T : {|RH5129:IEquatable<(int, // c
                              string)>, new()|}
    {
    }

    void M5<T>()
        where T : {|RH5129:IEquatable<
                      T>, new()|}
    {
    }

    void M6<T>()
        where T : class
                  {|RH5130:,|} new()
    {
    }

    void M7<T>()
        where T
            : {|RH5129:class, IDisposable,
              new()|}
    {
    }

    void M8<T>() where  T:{|RH5129:class,IDisposable,
            new()|}
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M1<T>()
        where T : IEquatable< int >
    {
    }

    void M2<T>()
        where T : class,
                  new()
    {
    }

    void M3<T>()
        where T : class,
                  IEquatable< (int,int) >,
                  new( )
    {
    }

    void M4<T>()
        where T : IEquatable<(int, // c
                              string)>,
                  new()
    {
    }

    void M5<T>()
        where T : IEquatable<T>, new()
    {
    }

    void M6<T>()
        where T : class,
                  new()
    {
    }

    void M7<T>()
        where T : class,
                  IDisposable,
                  new()
    {
    }

    void M8<T>() where T : class,
                           IDisposable,
                           new()
    {
    }
}
```

The code inside a constraint stays as written, apart from a line break that formatting removes. The `where` of the last clause keeps its place; RH5110 reports it. A constraint that would land left of its clause when moved as one piece is formatted instead, as behind the fixes for parameters and arguments.

### What the fixes do next to a comment or a directive

The fix is offered where the line of the comment or the directive stays as it is. Input:

```csharp
using System;

class C
{
    void M1<T>()
        where T : {|RH5129:class, IDisposable,
            // c
            new()|}
    {
    }

    void M2<T>()
        where T : {|RH5129:class, IDisposable,
#pragma warning disable CS0168
            new()|}
    {
    }

    void M3<T>()
        where T : {|RH5129:class, IDisposable,
#if X
                  ICloneable, IFormattable,
#endif
                  new()|}
    {
    }

    void M4<T>()
        where T : // c
                  {|RH5129:class, IDisposable,
                  new()|}
    {
    }

    void M5<T>()
        where T :
            // c
            {|RH5129:class, IDisposable,
            new()|}
    {
    }
}
```

After:

```csharp
using System;

class C
{
    void M1<T>()
        where T : class,
                  IDisposable,

                  // c
                  new()
    {
    }

    void M2<T>()
        where T : class,
                  IDisposable,
#pragma warning disable CS0168
                  new()
    {
    }

    void M3<T>()
        where T : class,
                  IDisposable,
#if X
                  ICloneable, IFormattable,
#endif
                  new()
    {
    }

    void M4<T>()
        where T : // c
                  class,
                  IDisposable,
                  new()
    {
    }

    void M5<T>()
        where T :

                  // c
                  class,
                  IDisposable,
                  new()
    {
    }
}
```

The blank line above the comment is the one the formatter writes there. Each of these is reported, and no code fix is offered, because the fix would split or join the line of the comment, or because the formatter refuses the clause:

```csharp
using System;

class C
{
    void M1<T>()
        where T : {|RH5129:class, IDisposable, // c
                  new()|}
    {
    }

    void M2<T>()
        where T :
            {|RH5128:class|}, // c
            new()
    {
    }

    void M3<T>()
        where T : class
                  {|RH5130:,|} // c
                  new()
    {
    }

    void M4<T>()
        where T : class // c
                  {|RH5130:,|} new()
    {
    }
}
```

### Texts

| Text | Before | After |
|---|---|---|
| RH5128 title and message | none | `The first constraint should be on the same line as the colon` |
| RH5128 code fix | none | `Move the first constraint to the same line` |
| RH5129 title and message | none | `Constraints should either all be on one line or each on its own line` |
| RH5129 code fix | none | `Place each constraint on its own line` |
| RH5130 title and message | none | `Comma must be on same line as previous constraint` |
| RH5130 code fix | none | `Move comma` |

Each rule gets a rule page and a row in the package's rule table.

## Decisions

### One rule per mistake

The maintainer decided that constraints that share a line and a comma that starts a line get a rule each, as for parameters and arguments, so each rule can be turned off alone. In a clause whose only flaw is its comma, every constraint has its own line.

### The first constraint below the colon is reported

The maintainer decided that a first constraint below the colon is reported by a rule of its own. Its fix writes one constraint per line for `where T :⏎ class, new()`, because the formatter counts the line break behind the colon as a wrap, unlike one behind the opening parenthesis of an argument list. A first constraint that a comment or a directive keeps below the colon is not reported.

### A constraint behind the last line of a multi-line constraint is reported

The maintainer decided that RH5129 reports two neighbours that share a line also when the first one spans lines, as RH5127 does for an attribute.

### Line breaks behind `where` and in front of the colon are not reported

The maintainer decided this: no constraint and no comma is out of place there. The fix of a clause that is reported for its constraints joins them.

### The code inside a constraint stays as written

The maintainer decided that the fixes do not format the code of a constraint, as those for parameters and arguments do not: the diagnostic is not about that code. The RH5110 fix, which formats the clauses, is unchanged.

### A comment or a directive does not withhold the fix by itself

The maintainer decided that the fix is offered where the line of the comment or the directive stays unchanged, and withheld where the fix would split it. It follows that a conditional directive does not withhold the fix either: the fix changes only whitespace and keeps the directive, its line, and the excluded code, so no build configuration changes.

### One change for the three rules

The rules share their construct, their fix, and most boundaries, so one change doc covers them, and RH5129 states the layout and the withheld fix for all three.

## Alternatives considered

- **Widen RH5110 to the line breaks inside a clause** — rejected: it names the position of the `where` keyword, and the constraint list is a different construct (P11).
- **Widen RH5107 or RH5125 to constraints** — rejected: their titles name parameters and arguments (P11).
- **One rule for every mistake** — rejected by the maintainer: a project could not turn one off alone.
- **Leave a first constraint below the colon unreported** — rejected by the maintainer: parameters, calls, and attributes each have that rule.
- **Report two constraints only when they start on one line** — rejected by the maintainer: `string)>, new()` is neither one line nor one constraint per line.
- **A further rule for a line break behind `where` or in front of the colon** — rejected by the maintainer.
- **Format the whole clause, as the RH5110 fix does** — rejected by the maintainer: the diagnostic is not about the code inside a constraint.
- **Withhold the fix for every comment or directive in the clause, as RH5107 and RH5127 do for their lists** — rejected by the maintainer: nothing moves away from its constraint.
- **Report the column of a wrapped constraint** — not part of this change: it is another mistake, which RH5203 reports for a call in a rule of its own.
