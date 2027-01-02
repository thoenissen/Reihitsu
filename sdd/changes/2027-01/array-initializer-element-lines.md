# One element over several lines gives every element of its array a line of its own

| | |
|---|---|
| Status | Draft |
| Date | 2027-01 |
| Affected requirements | FMT-BREAK-108 (new); FMT-BREAK-021, FMT-BREAK-038, FMT-BREAK-046, FMT-BREAK-063, FMT-BREAK-077, FMT-BREAK-095, FMT-BREAK-104, FMT-PIPE-014, RH5310-005 (changed); RH5310-002, RH5310-006 (their text and examples only) |
| Depends on | [A region directive inside a member is unsupported; a multi-line array initializer puts its braces on lines of their own](../2026-11/region-column-nested-rows.md) |

## What

In an array initializer with an element that spans several lines, every element starts its own line (FMT-BREAK-108). Any kind of element counts, whoever wrote its line breaks, and it is judged on the lines the formatter's other line-break rules leave inside it. An array whose elements each stand on one line keeps the rows its author wrote, unless a line is too long. Rows of a multi-dimensional array are elements like any other, and every row and every inner array is judged on its own.

Until now only the element directly behind a multi-line row of a multi-dimensional array started a new line.

What RH5310 reports does not change. Its code fix, and every code fix that formats a node with an array in it, write the new layout.

## Why

An object initializer in an array is always laid out over several lines, and the next element stood behind its closing brace, indented from wherever that brace ended. Collection initializers, collection expressions, and argument lists already give every element a line as soon as one of them spans several, so an array with the same content looked different for no reason a reader can see.

## Visible output changes

The formatter's output — of whole-document formatting, the command-line tool, and the Playground —, results of code fixes, and one sentence of the RH5310 rule page. The blocks of sections 1 to 4 show the statements of a method with these declarations around it: `class X { public int A { get; set; } public int Get(); public static int Make(int a, int b); }` and the parameters `bool c`, `bool d`, `int k`, and `IEnumerable<int> l`. `new[]`, `new T[…]`, `stackalloc`, and the initializer of a declaration behave alike.

### 1. Elements the formatter always lays out over several lines

An object creation with an initializer; the same holds for a collection initializer, an anonymous object, and a `with` expression.

Input:

```csharp
var a = new[] { new X { A = 1 }, new X { A = 2 } };
```

Before:

```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }, new X
               {
                   A = 2
               }
        };
```

After:

```csharp
var a = new[]
        {
            new X
            {
                A = 1
            },
            new X
            {
                A = 2
            }
        };
```

One of them inside a larger element:

Input:

```csharp
var a = new[] { new X { A = 1 }.Get(), new X { A = 2 }.Get() };
```

Before:

```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }.Get(), new X
                     {
                         A = 2
                     }.Get()
        };
```

After:

```csharp
var a = new[]
        {
            new X
            {
                A = 1
            }.Get(),
            new X
            {
                A = 2
            }.Get()
        };
```

A lambda or an anonymous method with a block:

Input:

```csharp
var a = new Func<int>[] { () => { return 1; }, () => { return 2; } };
```

Before:

```csharp
var a = new Func<int>[]
        {
            () =>
            {
                return 1;
            }, () =>
               {
                   return 2;
               }
        };
```

After:

```csharp
var a = new Func<int>[]
        {
            () =>
            {
                return 1;
            },
            () =>
            {
                return 2;
            }
        };
```

A switch expression:

Input:

```csharp
var a = new[] { k switch { 1 => 2, _ => 3 }, 4 };
```

Before:

```csharp
var a = new[]
        {
            k switch
            {
                1 => 2,
                _ => 3
            }, 4
        };
```

After:

```csharp
var a = new[]
        {
            k switch
            {
                1 => 2,
                _ => 3
            },
            4
        };
```

A query:

Input:

```csharp
var a = new[] { from i in l select i, l };
```

Before:

```csharp
var a = new[]
        {
            from i in l
            select i, l
        };
```

After:

```csharp
var a = new[]
        {
            from i in l
            select i,
            l
        };
```

A nested conditional expression:

Input:

```csharp
var a = new[] { c ? (d ? 1 : 2) : 3, 4, 5 };
```

Before:

```csharp
var a = new[]
        {
            c
                ? (d
                       ? 1
                       : 2)
                : 3, 4, 5
        };
```

After:

```csharp
var a = new[]
        {
            c
                ? (d
                       ? 1
                       : 2)
                : 3,
            4,
            5
        };
```

One of them inside an inner array or collection expression:

Input:

```csharp
var a = new[] { new[] { new X { A = 1 } }, new[] { new X { A = 2 } } };
```

Before:

```csharp
var a = new[]
        {
            new[]
            {
                new X
                {
                    A = 1
                }
            }, new[]
               {
                   new X
                   {
                       A = 2
                   }
               }
        };
```

After:

```csharp
var a = new[]
        {
            new[]
            {
                new X
                {
                    A = 1
                }
            },
            new[]
            {
                new X
                {
                    A = 2
                }
            }
        };
```

One of them inside a row of a multi-dimensional array; the row is an array initializer of its own:

Input:

```csharp
var a = new X[,] { { new X { A = 1 }, new X { A = 2 } }, { new X(), new X() } };
```

Before:

```csharp
var a = new X[,]
        {
            {
                new X
                {
                    A = 1
                }, new X
                   {
                       A = 2
                   }
            },
            { new X(), new X() }
        };
```

After:

```csharp
var a = new X[,]
        {
            {
                new X
                {
                    A = 1
                },
                new X
                {
                    A = 2
                }
            },
            { new X(), new X() }
        };
```

### 2. Elements that span several lines because of a line break that stays

A call; the same holds for every other expression whose line break the formatter keeps, such as a method chain, a conditional, or an operator expression:

Input:

```csharp
var a = new[] { X.Make(1,
                       2), X.Make(3, 4) };
```

Before:

```csharp
var a = new[]
        {
            X.Make(1,
                   2), X.Make(3, 4)
        };
```

After:

```csharp
var a = new[]
        {
            X.Make(1,
                   2),
            X.Make(3, 4)
        };
```

An inner array or collection expression:

Input:

```csharp
var a = new int[][] { new[] { 1,
                              2 }, new[] { 3, 4 }, [5,
                                                    6], [7, 8] };
```

Before:

```csharp
var a = new int[][]
        {
            new[]
            {
                1,
                2
            }, new[] { 3, 4 }, [
                                   5,
                                   6
                               ], [7, 8]
        };
```

After:

```csharp
var a = new int[][]
        {
            new[]
            {
                1,
                2
            },
            new[] { 3, 4 },
            [
                5,
                6
            ],
            [7, 8]
        };
```

A string that holds a line break; a `//` comment inside an element has the same effect:

Input:

```csharp
var a = new[] { @"one
two", "three" };
```

Before:

```csharp
var a = new[]
        {
            @"one
two", "three"
        };
```

After:

```csharp
var a = new[]
        {
            @"one
two",
            "three"
        };
```

### 3. The other elements of such an array

Elements without an initializer:

Input:

```csharp
var a = new[] { new X(), new X { A = 1 }, new X(), new X() };
```

Before:

```csharp
var a = new[]
        {
            new X(), new X
                     {
                         A = 1
                     }, new X(), new X()
        };
```

After:

```csharp
var a = new[]
        {
            new X(),
            new X
            {
                A = 1
            },
            new X(),
            new X()
        };
```

Values the author wrote in rows:

Input:

```csharp
var a = new object[] { 1, 2,
                       3, new X { A = 1 }, 4, 5 };
```

Before:

```csharp
var a = new object[]
        {
            1, 2,
            3, new X
               {
                   A = 1
               }, 4, 5
        };
```

After:

```csharp
var a = new object[]
        {
            1,
            2,
            3,
            new X
            {
                A = 1
            },
            4,
            5
        };
```

Rows of a multi-dimensional array:

Input:

```csharp
int[,] a = { { 1,
               2 }, { 3, 4 }, { 5, 6 } };
```

Before:

```csharp
int[,] a = {
               {
                   1,
                   2
               },
               { 3, 4 }, { 5, 6 }
           };
```

After:

```csharp
int[,] a = {
               {
                   1,
                   2
               },
               { 3, 4 },
               { 5, 6 }
           };
```

An array in a tuple:

Input:

```csharp
var a = (k, new[] { new X { A = 1 }, new X(), new X() });
```

Before:

```csharp
var a = (k,
         new[]
         {
             new X
             {
                 A = 1
             }, new X(), new X()
         });
```

After:

```csharp
var a = (k,
         new[]
         {
             new X
             {
                 A = 1
             },
             new X(),
             new X()
         });
```

### 4. Comments and inactive code next to the elements

A comment behind a comma stays there, also when it labels the element behind it, and so does one in front of a comma:

Input:

```csharp
var a = new object[] { 1, /* name */ "a", new X { A = 1 } /* one */, 2 };
```

Before:

```csharp
var a = new object[]
        {
            1, /* name */ "a", new X
                               {
                                   A = 1
                               } /* one */, 2
        };
```

After:

```csharp
var a = new object[]
        {
            1, /* name */
            "a",
            new X
            {
                A = 1
            } /* one */,
            2
        };
```

Elements in an inactive `#if` part stay as written:

Input:

```csharp
var a = new object[]
        {
            new X { A = 1 }, 2,
#if DEBUG
            3, 4,
#endif
            5, 6
        };
```

Before:

```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            }, 2,
#if DEBUG
            3, 4,
#endif
            5, 6
        };
```

After:

```csharp
var a = new object[]
        {
            new X
            {
                A = 1
            },
            2,
#if DEBUG
            3, 4,
#endif
            5,
            6
        };
```

An element behind a comment that starts its line stays behind it. Directly behind a multi-line row, it moved to the line below the comment before:

Input:

```csharp
int[,] a = {
               {
                   1,
                   2
               },
               /* second */ { 3, 4 },
               /* third */ { 5, 6 }
           };
```

Before:

```csharp
int[,] a = {
               {
                   1,
                   2
               },

               /* second */
               { 3, 4 },
               /* third */ { 5, 6 }
           };
```

After:

```csharp
int[,] a = {
               {
                   1,
                   2
               },
               /* second */ { 3, 4 },
               /* third */ { 5, 6 }
           };
```

### 5. What stays as it is

An element whose line break the formatter joins does not span several lines, and a comment or a directive between two elements does not break up the rows:

Input:

```csharp
var a = new object[] { 1, (int)
    k, 3 };
var b = new[]
        {
            1, 2, // c
            3, 4
        };
```

Before:

```csharp
var a = new object[] { 1, (int)k, 3 };
var b = new[]
        {
            1, 2, // c
            3, 4
        };
```

After:

```csharp
var a = new object[] { 1, (int)k, 3 };
var b = new[]
        {
            1, 2, // c
            3, 4
        };
```

Also unchanged: an array in the header of a `for` statement and one with a line that is too long, which had one element per line already; an array whose only element over several lines stands in an inactive `#if` part; and an array inside the braces of a non-verbatim interpolated string before C# 11, where no line break is written.

### 6. The code fix of RH5310

The fix for the braces lays out the elements too. An element stays as it is written, so `new X { A = 1 }` on one line does not count there, although formatting the document breaks it up afterwards.

Input:

```csharp
class X
{
    public int A { get; set; }

    public static int Make(int a, int b)
    {
        return a + b;
    }
}

class C
{
    void M()
    {
        var a = new[] { X.Make(1,
                               2), 3, 4 };
        int[,] b = { { 1,
                       2 }, { 3, 4 }, { 5, 6 } };
        var c = new[] { new X { A = 1 }, null,
                        null };
    }
}
```

Before:

```csharp
class X
{
    public int A { get; set; }

    public static int Make(int a, int b)
    {
        return a + b;
    }
}

class C
{
    void M()
    {
        var a = new[]
                {
                    X.Make(1,
                           2), 3, 4
                };
        int[,] b = {
                       {
                           1,
                           2
                       },
                       { 3, 4 }, { 5, 6 }
                   };
        var c = new[]
                {
                    new X { A = 1 }, null,
                    null
                };
    }
}
```

After:

```csharp
class X
{
    public int A { get; set; }

    public static int Make(int a, int b)
    {
        return a + b;
    }
}

class C
{
    void M()
    {
        var a = new[]
                {
                    X.Make(1,
                           2),
                    3,
                    4
                };
        int[,] b = {
                       {
                           1,
                           2
                       },
                       { 3, 4 },
                       { 5, 6 }
                   };
        var c = new[]
                {
                    new X { A = 1 }, null,
                    null
                };
    }
}
```

The fix of an inner array creation alone still changes nothing behind it, here as before and after the change, and the rule does not report the brace in front of `new[] { 3 }`:

Input:

```csharp
class C
{
    void M()
    {
        int[][] a = {
                        new[] { 1,
                                2 }, new[] { 3 }
                    };
    }
}
```

After:

```csharp
class C
{
    void M()
    {
        int[][] a = {
                        new[]
                        {
                            1,
                            2
                        }, new[] { 3 }
                    };
    }
}
```

The fix is not offered where a comment shares a line with code the fix changes. It now moves an element that stands behind a comment on the same line, so it is no longer offered for:

```csharp
class C
{
    void M()
    {
        var a = new[] {|RH5310:{|}
            Get(1,
                2), /* three */ 3
        };
    }

    int Get(int a, int b)
    {
        return a + b;
    }
}
```

The other way round, it no longer moves an element away from a comment that starts its line, so it is now offered where it was not before:

Input:

```csharp
class C
{
    void M()
    {
        int[,] a = {
                       { 1,
                         2 },
                       /* second */ { 3, 4 }
                   };
    }
}
```

After:

```csharp
class C
{
    void M()
    {
        int[,] a = {
                       {
                           1,
                           2
                       },
                       /* second */ { 3, 4 }
                   };
    }
}
```

### 7. Other code fixes

A code fix that formats a whole node writes the same layout for an array in it. The RH3202 fix:

Input:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    X[] Get() => new[] { new X { A = 1 }, null };
}
```

Before:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    X[] Get()
    {
        return new[]
               {
                   new X
                   {
                       A = 1
                   }, null
               };
    }
}
```

After:

```csharp
class X
{
    public int A { get; set; }
}

class C
{
    X[] Get()
    {
        return new[]
               {
                   new X
                   {
                       A = 1
                   },
                   null
               };
    }
}
```

Run with the same change of the result: the fixes of RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5201, RH5206, RH5207, RH5301, RH5302, and RH7101. The list is what was run, not a complete list: every fix that formats a node with an array in it follows the formatter (SHARED-FIX-007). A fix that keeps the parts of its construct leaves an array inside a part as written (FMT-PIPE-035), such as the fixes of RH5102, RH5303, and RH5305.

### 8. The rule page of RH5310

In *How to fix it*, before:

```text
You decide how the elements are distributed over the lines between the braces.
```

After:

```text
You decide how the elements are distributed over the lines between the braces, as long as each of them stands on one line. When an element spans several lines, the code fix puts every element on a line of its own.
```

## Decisions

### Every element that spans several lines counts

The maintainer's answer to question 1 of the first batch, option A: whatever the element is, not only creations with an initializer. It decides sections 1 and 2, the comment behind or in front of a comma in section 4, and section 5.

### One such element gives every element its own line

The maintainer's answer to question 2 of the first batch, option A. It decides section 3, the label and the inactive part in section 4, and, with the first answer, sections 6 and 7, since these fixes write what the formatter writes.

Both answers replace the maintainer's earlier decision that the line breaks between the elements of an array stay as written and that only a row moves the element behind it ([entry *Only a row moves the element behind it*](../2026-11/region-column-nested-rows.md#only-a-row-moves-the-element-behind-it)).

### RH5310 reports what it reports today

The maintainer's answer to question 3 of the first batch, option A. The closing brace of an inner array creation in front of the next element is not reported, while that of a row still is: the formatter may do more than the rule.

### An element stays behind a comment that starts its line

Open: the last case of section 4 and the last case of section 6 are asked with this draft.

### The sentence on the rule page

Open: section 8 is asked with this draft.

### A comment on a line the fix splits withholds the fix

RH5310-006 and SHARED-FIX-017, both unchanged in what they ask, decide the withheld fix in section 6.

### A requirement of its own

FMT-BREAK-046 decides the braces and FMT-BREAK-108 the elements, because the two have different reasons and the elements of an array without braces out of place are decided as well. The exception for rows in FMT-BREAK-046 is removed; a row is an element like any other.

### An element is judged on the lines the formatter leaves

As FMT-BREAK-046 judges an initializer: a line break the formatter joins does not count, and one it writes does. Judged on the lines as written, `new X { A = 1 }` would move its neighbours only in a second run.

## Alternatives considered

- **Only creations with an initializer, anonymous objects, and `with` expressions count (question 1, B)** — rejected by the maintainer: a list of kinds leaves the same hidden element behind a lambda, a switch expression, or a wrapped call.
- **Only the element and the one behind it start a line (question 2, B)** — rejected by the maintainer: rows such as `4, 5` beside elements with lines of their own no longer read as a table.
- **RH5310 also reports the closing brace of an inner array creation (question 3, B)** — rejected by the maintainer: the change is about a layout, not about new warnings.
- **One element per line in every array over several lines** — rejected: it would spread long lists of literal data.
