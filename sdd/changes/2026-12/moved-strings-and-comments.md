# Moved strings and comments that span lines keep their value

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007, RH7004-007, RH7004-008 (new), RH3004-006, RH3004-007, RH3004-008 |
| Depends on | [Moved code keeps its lines](../2026-11/moved-code-keeps-its-lines.md) |

## What

The RH7004 fix, which wraps the statements after a using declaration into the block of a `using` statement, and the block-body path of the RH3004 fix, which keeps an anonymous method's block as the lambda's block body, are offered where the code they move holds a string literal or a delimited comment that spans lines. Until now both were withheld for every such string or comment.

Each line of such a string or comment is classified by the string or comment it starts inside, as the formatter's layout-only mode classifies the lines of the code it keeps (FMT-PIPE-035):

- every line of a raw string literal — also an interpolated or a UTF-8 one — moves with the code around it, by the same number of columns, so the literal keeps its value;
- every later line of a verbatim string, of an interpolated string that is not raw, and of a delimited comment keeps its column and the whitespace in front of it, whatever stands behind it on that line.

The rule is stated once in SHARED-FIX-007 (*Moved code*) for both fixes. What stays withheld:

- RH7004: disabled text in the moved statements, and the shapes RH7004-007 already named; a tab in front of a line of a raw string literal that moves now withholds the fix as a tab in front of any moving line does.
- RH3004, block-body path: a string or a comment that spans lines and has a `#` line (unchanged, on both paths), a string or a comment that spans lines in the parameter list, and a block whose first statement starts behind the `*/` of a comment that spans lines.
- The member and accessor moves of the ordering rules keep withholding a shifted declaration that holds such a string or comment (SHARED-ORDER-010, unchanged).

## Why

A verbatim string after a using declaration, such as the text of a command, is common code, and the fix was withheld for it only because a line that cannot move as a plain line had no rule. Keeping a later line of a verbatim or interpolated string or of a comment in its column changes neither the value nor the text, and moving every line of a raw string literal together keeps its value, because its closing quotes define the indentation the compiler strips. The formatter already lays out the lines of code it keeps this way, so both fixes and the formatter agree. The RH3004 block body moves its lines by the same shared rule as the RH7004 fix, so both get the same answer.

## Visible output changes

RH7004, a raw string literal:

```csharp
using System.IO;

class C
{
    string M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        var t = """
                a
                  b
                """;

        return t;
    }
}
```

Before: reported, and no code fix is offered. After:

```csharp
using System.IO;

class C
{
    string M()
    {
        using (var s = new MemoryStream())
        {
            var t = """
                    a
                      b
                    """;

            return t;
        }
    }
}
```

RH7004, a verbatim string:

```csharp
using System.IO;

class C
{
    string M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        var t = @"a
b";

        return t;
    }
}
```

Before: reported, and no code fix is offered. After:

```csharp
using System.IO;

class C
{
    string M()
    {
        using (var s = new MemoryStream())
        {
            var t = @"a
b";

            return t;
        }
    }
}
```

The same for an interpolated verbatim string whose later line starts at a hole, and for an interpolated string whose hole spans lines: the later line keeps its column (RH7004-008).

RH7004, a comment that spans lines:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        /* one
           two */
        s.Flush();
    }
}
```

Before: reported, and no code fix is offered. After:

```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
            /* one
           two */
            s.Flush();
        }
    }
}
```

RH3004, a block body that holds a raw string literal:

```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = {|RH3004:delegate|} ()
        {
            var t = """
                    a
                    """;
            return t;
        };
    }
}
```

Before: reported, and no code fix is offered. After:

```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = () =>
                         {
                             var t = """
                                     a
                                     """;
                             return t;
                         };
    }
}
```

RH3004, a block body that holds a verbatim interpolated string and a comment that span lines:

```csharp
using System;

class C
{
    void M()
    {
        Action<string> c = {|RH3004:delegate|} (string name)
        {
            var s = $@"Hello
{name}";
            /* first
               second */
            Console.WriteLine(s);
        };
    }
}
```

Before: reported, and no code fix is offered. After:

```csharp
using System;

class C
{
    void M()
    {
        Action<string> c = (string name) =>
                           {
                               var s = $@"Hello
{name}";
                               /* first
               second */
                               Console.WriteLine(s);
                           };
    }
}
```

No rule page changes: what is reported and how to fix it stay the same for the user; only the inputs for which the code fix is offered grow.

## Decisions

### Raw strings move, the later lines of other strings and comments keep their columns

Maintainer, batch 1, question 1, answer B, the recommended reading. For RH7004, every line of a raw string literal, also `$"""` and `u8`, moves with the statements; the later lines of verbatim and interpolated strings and of delimited comments keep their columns. Rejected: A, raw strings only, with verbatim strings and comments still withheld; C, the later lines of a comment move with the statements; D, no change.

### The RH3004 block body follows the same rule

Maintainer, batch 1, question 2, answer A, the recommended reading. The block-body path of RH3004 classifies the lines of a string or a comment that spans lines as RH7004 does. Rejected: B, raw strings only on that path; C, no change.

### The ordering fixes are not changed

Lead, decision 1. The member and accessor moves of RH7102, RH7103, RH7107, RH7108, and RH7109 are outside the issue; SHARED-ORDER-010 stays as it is, and the question whether they follow the same rule is filed as a follow-up.

### The rule is stated once in SHARED-FIX-007

Spec author. Both fixes move lines by the moved-code rule, so the classification is part of that rule, which RH7004-008 and RH3004-006 reference, rather than a rule of each spec.

### Refusals kept on the RH3004 block-body path

Spec author, local rare-class refusals. A string or a comment that spans lines in the parameter list: the parameter list is code the fix lays out, not code it moves, and such a carrier there is rare. A first statement behind the `*/` of a comment that spans lines: its line would set the shift while keeping its column. The `#` line condition of RH3004-008 stays for both paths.

### A whitespace-only content line of a raw string literal

Spec author. It moves with the literal, loses at most the whitespace it has on a shift to the left, and an empty one stays empty; it does not count for the leftmost line of the RH3004 block body. Each keeps the literal's value.

## Alternatives considered

- **One requirement per fix** instead of the shared moved-code rule — rejected: both fixes move lines by one rule, and splitting it would let the two drift apart.
- **Offer the RH3004 block body also for a string or a comment in the parameter list**, laid out as RH3004-011 lays out a comment there on the expression-body path — rejected for now: rare, and it would add a layout to code the fix lays out rather than moves.
- **Prepend spaces in front of a tab-indented raw string line** — rejected: a tab in front of a moving line has no single column count, and the fixes already withhold for that class (RH5601 reports it).
