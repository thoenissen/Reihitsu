# A statement a fix moves takes the column one level below the line its list opens on

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | SHARED-STMT-004, SHARED-STMT-007, SHARED-AFTERBRACE-002, SHARED-FIX-007, RH5103-003, RH5103-005, RH3208-002, RH5011-005 |

## What

The code fixes that move a statement of a block or of a switch section to a line of its own — the statement blank-line fixes (RH5001–RH5010, RH5012–RH5019, RH5021, RH5029), the RH3208 fix where it moves the statement behind the converted local function, the RH5103 fix, and the RH5011 fix where it moves a statement off the `break` line — give the moved statement one column, everywhere: one indentation level deeper than the line on which its list opens, as that line stands in the document. For a block, that is the line of its `{`; for a switch section, the line on which its first label starts. The line counts whatever starts it: code of the list's own nesting level, code of another nesting level, or the rest of a comment or string literal that started on an earlier line. The moved statement starts with the whitespace in front of that line's first character that is not whitespace, as written, a tab included, followed by four spaces. The new requirement SHARED-STMT-007 states it once, and the four requirements that computed a column of their own reference it. SHARED-FIX-007, which asks a fix to lay out its changed code as the formatter does, names SHARED-STMT-007 as a departure. Fixes that put a statement on a line of its own by laying a block out through the formatter, such as those of RH5402, RH5403, and RH5417, are not covered and do not change.

Until now, the column came from four different rules:

- the statement blank-line fixes and RH3208, outside an object initializer or anonymous object: the statement's nesting depth;
- the same fixes inside an object initializer or anonymous object: the column of the line on which the preceding statement starts, as written, with one more level when that line starts with a label, and no fix at all when that line starts with anything other than a statement or label of the same list — the rest of a multi-line comment, a wrapped argument, a nested statement, a closing brace, or a label's continuation with no other statement of the section on a line of its own;
- RH5103, everywhere: the column of the line on which the preceding statement starts, as written, and in a switch section the section's statement column by depth;
- RH5011, everywhere: the whitespace of the `break` line, as written.

Where the statement blank-line fixes indented by depth, they wrote spaces only; where a rule copied a line, it copied the line's whitespace, tabs included.

The refusal inside an initializer is deleted: every fix that was withheld there for lack of a column is now offered. RH5103-005, which withholds the RH5103 fix when the block's `{` stands on the line on which the preceding statement starts, stays; only its `Why:` is reworded for the new column. Nothing changes where the line on which the list opens starts with the block's `{`, the block's owner, or the section's first label, in the column of its nesting depth and behind spaces only, and the statement in front of the moved one starts its own line one level below that line — the normal case: there every fix gives the same output as before. The list below names each class of input whose output changes.

## Why

The column a fix gives a moved statement was a prediction, and each rule made it differently. The nesting depth ignores how the list is laid out in the document: a lambda's block laid out under the lambda (FMT-INDENT-028) has its statements far right of the depth, and the moved statement landed left of its siblings. Reading the line of the preceding statement copies whatever starts that line — the embedded statement of an unbraced `if`, a label of another section, a statement that stands off its column — and where that line held no column of the list, inside an initializer, the fixes had to refuse; each new shape of that line was a new finding. RH5103 and the statement fixes gave different columns for the same input.

Every list opens on a line, and a fix that moves one statement never moves that line, so one level below it is a column that exists for every input. Where that line starts with the block's `{`, the block's owner, or the section's first label, it is the column the formatter gives the list's statements relative to that line (FMT-INDENT-002, FMT-INDENT-003); where it starts with code of another nesting level or inside a comment or string, the column still follows the line as written, because finding the list's column from that code would repeat the formatter's indentation in the fix. The rule needs no case list, and the four fixes give the same column wherever each offers a fix.

## Visible output changes

The surface is the code-fix result. RH5002 stands for every statement blank-line fix; each change holds for all of them.

### 1. Inside an object initializer, a fix withheld today is offered

Behind the rest of a block comment, for RH5002:

```csharp
class Holder
{
    public System.Action<int> A { get; set; }
}

class C
{
    Holder Create()
    {
        return new Holder
        {
            A = value =>
            {
                value++; /* x
                        y */ value++; if (value > 2) { }
            },
        };
    }
}
```

Before: RH5002 is reported on the `if`, and no code fix is offered.

After:

```csharp
            A = value =>
            {
                value++; /* x
                        y */ value++;

                if (value > 2) { }
            },
```

The same holds for RH5029 behind a `case` label that continues on a second line when no other statement of the section starts a line of its own:

```csharp
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1); var y = 1; return y;
                    case 2 when
                    Check(value): Method(2); var z = 2; return z;
                    default:
                        return 0;
                }
```

Before: RH5029 is reported on both declarations, and no code fix is offered.

After:

```csharp
                switch (value)
                {
                    case 1 when
                        Check(value): Method(1);

                        var y = 1; return y;
                    case 2 when
                    Check(value): Method(2);

                        var z = 2; return z;
                    default:
                        return 0;
                }
```

And for RH3208 when the local function stands on the continuation line of a wrapped argument list:

```csharp
            F = value =>
            {
                var a = Add(value,
                            1); int M() => 1; /* a
                b */ M();
                return a;
            },
```

Before: RH3208 is reported, and no code fix is offered.

After:

```csharp
            F = value =>
            {
                var a = Add(value,
                            1); int M()
                                {
                                    return 1;
                                } /* a
                b */

                M();
                return a;
            },
```

### 2. Inside an object initializer, a statement next to a statement off the list's column

```csharp
            B = value =>
            {
                  value++; if (value > 2) { }
            },
```

Before:

```csharp
            B = value =>
            {
                  value++;

                  if (value > 2) { }
            },
```

After:

```csharp
            B = value =>
            {
                  value++;

                if (value > 2) { }
            },
```

### 3. A lambda's block laid out under the lambda

```csharp
using System;

class C
{
    void M()
    {
        Action<int> f = value =>
                        {
                            value++; if (value > 0) { }
                        };
    }
}
```

Before:

```csharp
        Action<int> f = value =>
                        {
                            value++;

            if (value > 0) { }
                        };
```

After:

```csharp
        Action<int> f = value =>
                        {
                            value++;

                            if (value > 0) { }
                        };
```

### 4. A block whose `{` stands off the depth

```csharp
class C
{
    void M(int a)
      {
          a++; if (a > 0) { }
      }
}
```

Before:

```csharp
    void M(int a)
      {
          a++;

        if (a > 0) { }
      }
```

After:

```csharp
    void M(int a)
      {
          a++;

          if (a > 0) { }
      }
```

### 5. RH5103 behind the embedded statement of an `if`

```csharp
class C
{
    void M(int a)
    {
        if (a > 0)
            a--; a++; a += 2;
    }
}
```

Before:

```csharp
        if (a > 0)
            a--; a++;
            a += 2;
```

After:

```csharp
        if (a > 0)
            a--; a++;
        a += 2;
```

### 6. RH5103 next to a statement off the list's column

```csharp
class C
{
    void M(int a)
    {
          a++; a += 2;
    }
}
```

Before:

```csharp
    {
          a++;
          a += 2;
    }
```

After:

```csharp
    {
          a++;
        a += 2;
    }
```

### 7. A switch section whose first label stands behind a statement of another section

For RH5103:

```csharp
        switch (x)
        {
            case 6:
                break; case 7: M(); break;
        }
```

Before:

```csharp
            case 6:
                break; case 7: M();
                break;
```

After:

```csharp
            case 6:
                break; case 7: M();
                    break;
```

RH5002 on `case 7: a++; if (a > 0) { }` in the same place moves the `if` from column 16 to column 20 the same way.

### 8. A switch section whose first label stands on the line of the `switch` statement's `{`

For RH5002:

```csharp
        switch (a) { case 3: a++; if (a > 3) { } break; }
```

Before:

```csharp
        switch (a) { case 3: a++;

                if (a > 3) { } break; }
```

After:

```csharp
        switch (a) { case 3: a++;

            if (a > 3) { } break; }
```

RH5103 on `switch (a) { case 1: a++; break; }` moves the `break;` from column 16 to column 12 the same way.

### 9. A switch section whose labels stand off the depth

For RH5002:

```csharp
        switch (a)
        {
              case 1: a++; if (a > 0) { }
                break;
        }
```

Before:

```csharp
              case 1: a++;

                if (a > 0) { }
                break;
```

After:

```csharp
              case 1: a++;

                  if (a > 0) { }
                break;
```

RH5103 on `case 1: a++; break;` with the label in column 14 moves the `break;` from column 16 to column 18 the same way.

### 10. A block whose `{` stands behind a `case` label and the block's owner

For RH5002:

```csharp
        switch (a)
        {
            case 1: if (a > 0) {
                a++; if (a > 1) { }
            }
                break;
        }
```

Before:

```csharp
            case 1: if (a > 0) {
                a++;

                    if (a > 1) { }
            }
```

After, one level below the column of `case`:

```csharp
            case 1: if (a > 0) {
                a++;

                if (a > 1) { }
            }
```

Items 7 and 8 are the same class for a switch section: the line on which the list opens starts with code of another nesting level, and the moved statement follows that line whatever starts it.

### 11. A block that opens on a line that starts inside a multi-line comment or string

For RH5002, behind the end of a block comment:

```csharp
        /* note
  end */ if (a > 0) {
            a++; if (a > 1) { }
        }
```

Before:

```csharp
  end */ if (a > 0) {
            a++;

            if (a > 1) { }
        }
```

After, one level below the column of `end` (2):

```csharp
  end */ if (a > 0) {
            a++;

      if (a > 1) { }
        }
```

The same holds behind the last line of a verbatim string, with `using System;` and a method `static string F(Action a) => "";` in the class:

```csharp
        var s = @"abc
  def" + F(() => {
            int value = 1; if (value > 0) { }
        });
```

Before: the `if` moves to column 12. After: to column 6, one level below the column of `def`.

### 12. A line on which the list opens that is indented with a tab

`→` marks a tab. For RH5002 in a method body:

```csharp
class C
{
→void M(int a)
→{
→→a++; if (a > 0) { }
→}
}
```

Before, spaces by depth:

```csharp
→{
→→a++;

        if (a > 0) { }
→}
```

After, the tab in front of the `{`, then four spaces:

```csharp
→{
→→a++;

→    if (a > 0) { }
→}
```

For RH5103:

```csharp
class C
{
→void Method()
→{
→→int first = 1; int second = 2; int third = 3;
→}
}
```

Before, the preceding statement's line copied:

```csharp
→{
→→int first = 1;
→→int second = 2;
→→int third = 3;
→}
```

After:

```csharp
→{
→→int first = 1;
→    int second = 2;
→    int third = 3;
→}
```

Inside an object initializer, where the fixes already copied the line and added four spaces, nothing changes.

### 13. RH5011 behind a `case` label

```csharp
        switch (a)
        {
            case 1: a++; break; a--;
            default:
                break;
        }
```

Before, the indentation of the `break` line:

```csharp
            case 1: a++; break;

            a--;
            default:
```

After, one level below the column of `case`:

```csharp
            case 1: a++; break;

                a--;
            default:
```

Where the `break` line is the line on which the list opens, such as `while (true) { break; a++; }` written on the line of the `while`, the moved statement also goes one level below that line rather than into its column.

## Decisions

### One column for every fix that moves a statement

The maintainer chose that the moved statement takes one indentation level more than the line on which its list opens — the line of the block's `{`, or of the switch section's first label — as that line stands in the document, that the statements around it are not changed, and that the fix is offered in every case it was withheld for lack of a column. The two alternatives were to keep today's three rules and the refusal, or to take the column that formatting the whole document would give the statement.

### RH5103 keeps its refusal for a block whose `{` is on the line

The maintainer chose to keep RH5103-005: in a block whose `{` stands on the line on which the preceding statement starts, such as `Action a = () => { M(); M(); };`, the RH5103 fix stays withheld. Applying the new column there would put the moved statement one level below the line of the lambda's declaration, while the formatter puts a lambda block's statements under the lambda.

### The rule is stated once, in the statement blank-line spec

SHARED-STMT-007 is added to `shared/statement-blank-lines.md`, which already owns the statement blank-line fixes and their column; SHARED-AFTERBRACE-002 and RH5103-003 reference it. A separate shared spec for one requirement was not worth a new prefix and index row.

### The line counts whatever starts it

The maintainer chose that the moved statement follows the line on which its list opens also where that line starts with code of another nesting level — a `case` label in front of the block's owner, the `switch` statement's `{`, a statement of another section — one level below the line's first character, rather than at the column the statements get when that code keeps its place and the rest is laid out by nesting. The cost is that RH5204 reports the moved line in those cases; the shapes are rare and already reported by RH5402 or RH5103, and the alternative would count nesting levels as the formatter does.

### A tab in front of the line is kept, and four spaces follow it

The maintainer chose that the moved statement starts with the whitespace in front of the line on which its list opens, as written, a tab included, followed by four spaces. It is one mechanism for every line, and it keeps the existing output inside an object initializer. The maintainer also chose that a general rule — every code fix withheld in a document that holds a tab RH5601 reports — is a separate change, which would then remove this tab handling.

### A line that starts inside a comment or string counts from its first character

The maintainer chose that a line on which a list opens that starts inside a multi-line comment or string — behind the end of a block comment or of a verbatim string — gives the column one level below its first character that is not whitespace, rather than withholding the fix there. The case is rare and needs no special case.

### RH5011 takes the same column

The RH5011 fix, where it moves a statement off the `break` line (RH5011-005), takes the column SHARED-STMT-007 states instead of the indentation of the `break` line. The maintainer's answer named the statement blank-line fixes RH5001–RH5021, and its reason gives RH5011 one column, so RH5011 follows it rather than keeping a fourth rule that contradicts SHARED-STMT-007.

### SHARED-STMT-007 names its fixes, and SHARED-FIX-007 names it as a departure

SHARED-STMT-007 applies to the fixes it lists, not to every fix that puts a statement on a line of its own: the RH5402, RH5403, and RH5417 fixes lay a block out through the formatter and state their own columns. SHARED-FIX-007 asks a fix to lay out its changed code as the formatter does; where the line on which a list opens is not where formatting puts it, or starts with code of another nesting level, the column SHARED-STMT-007 states differs from that layout, so SHARED-FIX-007 names it as a departure and the two requirements do not contradict each other.

### The fixes compute the column themselves

The issue proposed that the fixes obtain the column from the formatter instead of computing one. The formatter's node-level entry points keep the column of their target's first token where the document has it (FMT-PIPE-017, FMT-PIPE-018), and formatting the enclosing block or section would move the list's other statements (SHARED-FIX-006). The column of SHARED-STMT-007 is therefore a rule of the fix, read from one line, and no longer a prediction of what a formatter phase would do.

## Alternatives considered

- **Keep the three rules and the refusal inside an initializer** — rejected by the maintainer: it keeps the per-construct refusal that each new line shape extends, and the wrong column behind an unbraced `if` body.
- **The column formatting the whole document would give the statement** — rejected by the maintainer: an initializer's `{` written under `return` rather than under `new` is common, and that column would put the moved statement far right of its siblings; it would also withhold the fix in every document the formatter refuses as a whole.
- **Apply the new column also where RH5103-005 withholds the fix** — rejected by the maintainer, for the reason under *Decisions*.
- **The column the statements get when the code that starts the line keeps its place and the rest is laid out by nesting** — rejected by the maintainer: it needs a model of nesting levels in the fix for shapes other rules already report.
- **One more tab than the line on which the list opens, where that line is indented with tabs only** — rejected by the maintainer: a special case for a shape RH5601 already reports.
- **No fix where the line on which the list opens starts inside a comment or string** — rejected by the maintainer: it withholds a fix that is offered today and adds a special case.
- **Keep RH5011's own column** — not taken: it would leave a rule that contradicts SHARED-STMT-007 for the same kind of move.
