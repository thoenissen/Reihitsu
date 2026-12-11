# Moved strings and comments that span lines keep their value

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-FIX-007, RH7004-007, RH7004-008 (new), RH3004-006, RH3004-007, RH3004-008, RH3004-010 |
| Depends on | [Moved code keeps its lines](../2026-11/moved-code-keeps-its-lines.md) |

## What

The RH7004 fix, which wraps the statements after a using declaration into the block of a `using` statement, and the block-body path of the RH3004 fix, which keeps an anonymous method's block as the lambda's block body, are offered where the code they move holds a string literal or a delimited comment that spans lines. Until now both were withheld for every such string or comment.

Each line of such a string or comment is classified by the string or comment it starts inside, as the formatter's layout-only mode classifies the lines of the code it keeps (FMT-PIPE-035), apart from the column a line of a raw string literal moves by:

- every line of a raw string literal — also an interpolated or a UTF-8 one — moves exactly as the line of its opening quotes moves: with the code around it, by the same number of columns, where that line moves, and not at all where that line keeps its column, as a later line of a verbatim string or a comment does; the literal keeps its value and stays aligned under its opening quotes;
- every later line of a verbatim string, of an interpolated string that is not raw, and of a delimited comment keeps its column and the whitespace in front of it, whatever stands behind it on that line, unless it starts inside a raw string literal nested in one of its holes, which the first item decides.

The layout-only mode itself, and the layout fixes that use it (SHARED-FIX-013), are not changed: they keep moving every line of a raw string literal by the shift of its part.

The rule is stated once in SHARED-FIX-007 (*Moved code*) for both fixes. What stays withheld:

- RH7004: disabled text in the moved statements, and the shapes RH7004-007 already named; a tab in front of a line of a raw string literal that moves now withholds the fix as a tab in front of any moving line does; a using declaration inside an interpolation of an interpolated string, in any `$` form, after which statements move.
- RH3004, block-body path: a string or a comment that spans lines and has a `#` line (unchanged, on both paths), a string or a comment that spans lines in the parameter list, a block whose first statement starts behind the `*/` of a comment that spans lines, a block in which a raw string literal that spans lines is opened on the line of the opening brace, and an anonymous method inside an interpolation of an interpolated string, in any `$` form, whose block spans lines.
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

RH7004, a raw string literal opened behind the end of a comment that spans lines. Its opening quotes stand on the comment's later line, which keeps its column, so every line of the literal keeps its column too:

```csharp
using System.IO;

class C
{
    void M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        /* one
           two */ var t = """
                          x
                          """;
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
           two */ var t = """
                          x
                          """;
            s.Flush();
        }
    }
}
```

RH7004, a raw string literal in a hole of a verbatim interpolated string. Its opening quotes stand on a line that moves, so every line of the literal moves with it:

```csharp
using System.IO;

class C
{
    string M()
    {
        {|RH7004:using|} var s = new MemoryStream();
        var t = $@"a{"""
                     x
                     """}b";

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
            var t = $@"a{"""
                         x
                         """}b";

            return t;
        }
    }
}
```

The RH3004 block body does the same: a raw string literal opened behind the end of a verbatim string's later line keeps its lines as written (RH3004-007). A raw string literal that spans lines and is opened on the line of the block's opening brace keeps the RH3004 block-body fix withheld, as before (RH3004-008).

Moved code inside an interpolation of an interpolated string withholds both fixes (RH7004-007, RH3004-008, third condition). For RH7004 the fix was withheld there before as well. For the RH3004 block body, an anonymous method whose block spans lines in such a hole was offered a fix that changed nothing where the block's lines had to move; now no fix is offered:

```csharp
using System;

class C
{
    static string Run(Func<string> f) => f();

    string M()
    {
        return $"x{Run({|RH3004:delegate|} ()
        {
            var t = "y";
            return t;
        })}z";
    }
}
```

Before: reported, and a code fix is offered whose result is the input. After: reported, and no code fix is offered.

Where the block's braces already stand in the column in which the lambda starts, the column the block-body fix writes them in, no line of the block has to move, and the fix was offered and correct: it replaced `delegate ()` with `() =>` and left every other line as written. The run withholds that case too, in every `$` form, as part of the same rare class (RH3004-008, third condition), rather than adding an exception for a block whose lines do not move:

```csharp
using System;

class C
{
    static string Run(Func<string> f) => f();

    string M()
    {
        return $"x{Run({|RH3004:delegate|} ()
                       {
                           var t = "y";
                           return t;
                       })}z";
    }
}
```

Before: reported, and the code fix gives:

```csharp
using System;

class C
{
    static string Run(Func<string> f) => f();

    string M()
    {
        return $"x{Run(() =>
                       {
                           var t = "y";
                           return t;
                       })}z";
    }
}
```

After: reported, and no code fix is offered; such an anonymous method is rewritten by hand. A block on one line in such a hole, and a block that only returns a value, keep the fix as before.

No rule page changes: what is reported and how to fix it stay the same for the user; only the inputs for which the code fix is offered grow.

## Decisions

### Raw strings move, the later lines of other strings and comments keep their columns

Maintainer, batch 1, question 1, answer B, the recommended reading. For RH7004, every line of a raw string literal, also `$"""` and `u8`, moves with the statements; the later lines of verbatim and interpolated strings and of delimited comments keep their columns. Rejected: A, raw strings only, with verbatim strings and comments still withheld; C, the later lines of a comment move with the statements; D, no change.

### The RH3004 block body follows the same rule

Maintainer, batch 1, question 2, answer A, the recommended reading. The block-body path of RH3004 classifies the lines of a string or a comment that spans lines as RH7004 does. Rejected: B, raw strings only on that path; C, no change.

### A raw string literal moves as the line of its opening quotes

Maintainer, batch 2, question 1, answer B, the recommended reading. Every line of a raw string literal moves exactly as the line of its opening quotes moves: where that line keeps its column — a later line of a verbatim or non-raw interpolated string, or of a comment that spans lines, behind whose end the literal is opened — the literal stays as written; where that line moves — also inside a hole of a non-raw interpolated string — the literal moves with it. This holds for the RH7004 fix and the RH3004 block body alike. Rejected: A, the literal's own lines move by the shift while its opening line keeps its column, which leaves a literal RH5202 reports in code that was laid out correctly, and keeps the literal in place inside a non-raw hole; C, no fix offered for a raw string literal opened on a line that keeps its column or nested in a non-raw hole.

### No shape is declared unsupported

Maintainer, batch 2, answers B to both shapes the skeptic named under `sdd/policy.md`, *Special cases do not grow the source*. Code behind the `*/` of a comment that spans lines is not declared unsupported; RH7004 keeps that code in its column with the comment's later line, and the RH3004 block body keeps withholding its fix where its first statement starts there. A string or a comment that spans lines in a parameter list is not declared unsupported; the RH3004 block body keeps withholding its fix for it, and the expression-body path keeps laying out such a comment (RH3004-011). Rejected: A for each, declaring the shape unsupported, which would refuse every file that holds it and delete these local refusals; the formatter already handles both shapes, so refusing the whole file would buy CLI users nothing.

### Only the RH7004 fix and the RH3004 block body change

Lead, decision 6. The classification is shared with the formatter's layout-only mode rather than written a third time, and the new behavior reaches only the RH7004 fix and the RH3004 block body: the ordering fixes (SHARED-ORDER-010), the layout fixes of SHARED-FIX-013, and the formatter keep their output, including the layout fixes' refusal for a tab in front of a later line of a verbatim string inside a part. A line inside an interpolation hole of a raw string literal that moves, outside every string and comment nested in the hole, that holds only whitespace is a blank line of the code there and is written empty.

Lead, decision 8. A comment line in column 0 that starts in a hole of a raw string literal follows the literal, as every other line of it does, since answer 1B gives every line of the literal one outcome; a line inside a non-raw string or a comment that spans lines nested in a hole keeps its column.

### The ordering fixes are not changed

Lead, decision 1. The member and accessor moves of RH7102, RH7103, RH7107, RH7108, and RH7109 are outside the issue; SHARED-ORDER-010 stays as it is, and the question whether they follow the same rule is filed as a follow-up.

### The rule is stated once in SHARED-FIX-007

Spec author. Both fixes move lines by the moved-code rule, so the classification is part of that rule, which RH7004-008 and RH3004-006 reference, rather than a rule of each spec.

### Refusals kept on the RH3004 block-body path

Spec author, local rare-class refusals. A string or a comment that spans lines in the parameter list: the parameter list is code the fix lays out, not code it moves, and such a carrier there is rare. A first statement behind the `*/` of a comment that spans lines: its line would set the shift while keeping its column. The `#` line condition of RH3004-008 stays for both paths.

### A raw string literal opened on the opening brace's line withholds the RH3004 block body

Lead, decision 13, on a disagreement the implementer found between SHARED-FIX-007 and RH3004-006. Where the block's first statement stands behind the opening brace and opens a raw string literal that spans lines, RH3004-006 moved the first statement by its own shift and the lines after it by the shift of their leftmost line, so the literal's later lines moved by another number of columns than its opening quotes, which SHARED-FIX-007 forbids; the literal kept its value but was left misaligned, a result RH5202 reports. The block-body fix is withheld for that class (RH3004-008, second condition), with a cheap syntactic check: a raw string literal in the block, a raw string token or an interpolated string opened by raw quotes, that starts on the opening brace's line and ends on a later one. It is a rare class — a statement behind the block's `{` in a block over several lines — so it is refused locally (`sdd/policy.md`, *Code-fix coverage*). Before this change the fix was withheld there as for every string that spans lines, so no output changes. A raw string literal opened on a later line, also where the first statement stands behind the brace, keeps the fix. Rejected: moving the literal's later lines by the first statement's shift and leaving them out of the leftmost line, which needs a second shift for the lines after the brace's line and a rule for where that shift crosses column 0; withholding only where a line after the brace's line starts left of the first statement, where the two shifts differ, which would measure lines for a class that is rare either way.

### A whitespace-only content line of a raw string literal

Spec author. It moves with the literal, loses at most the whitespace it has on a shift to the left, and an empty one stays empty; it does not count for the leftmost line of the RH3004 block body. Each keeps the literal's value. A tab on such a line withholds neither fix (lead, decision 9): the line has no first character whose column the tab would decide, so the shift goes in front of its whitespace and the tab stays behind it, as RH7004-007 and RH3004-006 state.

### Moved code inside an interpolation withholds both fixes

Lead, decision 17, on audit finding 1. The fixes classified a moved line by every string around it up to the member, so an interpolated string that holds the moved code — the using declaration, or the anonymous method — decided its lines as if the moved code held it, and every moved line kept its column. Both fixes are withheld for that class by its cause, with a cheap check of the ancestors of the using declaration or the anonymous method: RH7004 where statements move after a declaration inside an interpolation, the RH3004 block body where the block spans lines inside one, in every `$` form. The class is rare, so it is refused locally (`sdd/policy.md`, *Code-fix coverage*); whether to declare it unsupported instead is asked before publishing (escalation 10). SHARED-FIX-007 now names the strings that classify a moved line: those that start inside the moved code. A declaration that is the last statement of its block, a block on one line, and the expression-body path keep the fix, as before: no line of them starts inside the interpolation. Rejected: bounding the classification to the moved code, as the formatter's layout-only mode bounds it to its part, which would give the moved lines a rule for where the classification stops for a rare class.

Lead, decision 23, on audit finding 3. The RH3004 refusal also covers a block over several lines in a hole whose braces already stand in the lambda's column, where no line moves and `main`'s fix was correct; the run withdraws that fix as part of the same rare class. Rejected: narrowing the refusal to a block whose lines move by a nonzero number of columns, which would keep `main`'s output for that shape but add an exception that depends on the shift to a refusal stated by its cause.

### The first content line of an interpolated raw string literal, and a `#` line in a hole

Lead, decisions 18 and 19, on audit finding 2 and a hint. Every content line of a raw string literal is content that moves with the literal, also the first one of an interpolated raw string literal, whose text starts at the start of its line; a whitespace-only one is not a blank line of code and is not written empty. A line in a hole of a raw string literal that starts with `#` is no directive line, because the compiler reads no directive inside an interpolation (CS1056); it follows the literal as every other line of it does.

## Alternatives considered

- **One requirement per fix** instead of the shared moved-code rule — rejected: both fixes move lines by one rule, and splitting it would let the two drift apart.
- **Offer the RH3004 block body also for a string or a comment in the parameter list**, laid out as RH3004-011 lays out a comment there on the expression-body path — rejected for now: rare, and it would add a layout to code the fix lays out rather than moves.
- **Prepend spaces in front of a tab-indented raw string line** — rejected: a tab in front of a moving line has no single column count, and the fixes already withhold for that class (RH5601 reports it).
