# A statement a fix moves takes the column one level below the line its list opens on

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | SHARED-STMT-004, SHARED-STMT-007, SHARED-AFTERBRACE-002, RH5103-003, RH5103-005, RH3208-002 |

## What

The code fixes that move a statement of a block or of a switch section to a line of its own — the statement blank-line fixes (RH5001–RH5010, RH5012–RH5019, RH5021, RH5029), the RH3208 fix where it moves the statement behind the converted local function, and the RH5103 fix — give the moved statement one column, everywhere: one indentation level deeper than the line on which its list opens, as that line stands in the document. For a block, that is the line of its `{`; for a switch section, the line on which its first label starts. The new requirement SHARED-STMT-007 states it once, and the three requirements that computed a column of their own reference it.

Until now, the column came from three different rules:

- the statement blank-line fixes and RH3208, outside an object initializer or anonymous object: the statement's nesting depth;
- the same fixes inside an object initializer or anonymous object: the column of the line on which the preceding statement starts, as written, with one more level when that line starts with a label, and no fix at all when that line starts with anything other than a statement or label of the same list — the rest of a multi-line comment, a wrapped argument, a nested statement, a closing brace, or a label's continuation with no other statement of the section on a line of its own;
- RH5103, everywhere: the column of the line on which the preceding statement starts, as written, and in a switch section the section's statement column by depth.

The refusal inside an initializer is deleted: every fix that was withheld there for lack of a column is now offered. RH5103-005, which withholds the RH5103 fix when the block's `{` stands on the line on which the preceding statement starts, stays; only its `Why:` is reworded for the new column. Nothing else changes: where a list's statements stand where the line its list opens on puts them — the normal case — every fix gives the same output as before.

## Why

The column a fix gives a moved statement was a prediction, and each rule made it differently. The nesting depth ignores how the list is laid out in the document: a lambda's block laid out under the lambda (FMT-INDENT-028) has its statements far right of the depth, and the moved statement landed left of its siblings. Reading the line of the preceding statement copies whatever starts that line — the embedded statement of an unbraced `if`, a label of another section, a statement that stands off its column — and where that line held no column of the list, inside an initializer, the fixes had to refuse; each new shape of that line was a new finding. RH5103 and the statement fixes gave different columns for the same input.

Every list opens on a line, and a fix that moves one statement never moves that line, so one level below it is a column that exists for every input. It is the column the formatter gives the list's statements relative to that line (FMT-INDENT-002, FMT-INDENT-003), it needs no case list, and it makes the four fixes agree.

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

## Decisions

### One column for every fix that moves a statement

The maintainer chose that the moved statement takes one indentation level more than the line on which its list opens — the line of the block's `{`, or of the switch section's first label — as that line stands in the document, that the statements around it are not changed, and that the fix is offered in every case it was withheld for lack of a column. The two alternatives were to keep today's three rules and the refusal, or to take the column that formatting the whole document would give the statement.

### RH5103 keeps its refusal for a block whose `{` is on the line

The maintainer chose to keep RH5103-005: in a block whose `{` stands on the line on which the preceding statement starts, such as `Action a = () => { M(); M(); };`, the RH5103 fix stays withheld. Applying the new column there would put the moved statement one level below the line of the lambda's declaration, while the formatter puts a lambda block's statements under the lambda.

### The rule is stated once, in the statement blank-line spec

SHARED-STMT-007 is added to `shared/statement-blank-lines.md`, which already owns the statement blank-line fixes and their column; SHARED-AFTERBRACE-002 and RH5103-003 reference it. A separate shared spec for one requirement was not worth a new prefix and index row.

### A tab in front of the line is left unspecified

The requirement does not state the column when the whitespace in front of the list's opening line holds a tab. The formatter replaces such tabs, and no answer decides whether a tab counts as one column or as an indentation level there.

## Alternatives considered

- **Keep the three rules and the refusal inside an initializer** — rejected by the maintainer: it keeps the per-construct refusal that each new line shape extends, and the wrong column behind an unbraced `if` body.
- **The column formatting the whole document would give the statement** — rejected by the maintainer: an initializer's `{` written under `return` rather than under `new` is common, and that column would put the moved statement far right of its siblings; it would also withhold the fix in every document the formatter refuses as a whole.
- **Apply the new column also where RH5103-005 withholds the fix** — rejected by the maintainer, for the reason under *Decisions*.
