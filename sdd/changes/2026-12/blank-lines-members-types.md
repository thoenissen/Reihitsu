# Blank lines between members, types, and switch sections, and behind the file header

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-004, FMT-BLANK-006, FMT-BLANK-016, FMT-BLANK-018, FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 |

## What

The formatter's blank-line phase inserts one blank line where none is written in four gaps it left as written until now:

- between two members of one member list — of a type, a namespace, a file-scoped namespace, or the file — nested types, delegates, and namespaces included (FMT-BLANK-021);
- behind the using block of the file, a namespace, or a file-scoped namespace, in front of the element that follows it (FMT-BLANK-023);
- behind the head of a file-scoped namespace, `namespace N;` (FMT-BLANK-024);
- in front of a switch section when the section in front of it ends with a closing brace (FMT-BLANK-025).

Two fields that follow each other are the one exception: they get no blank line, and a blank line the author wrote between them is removed unless a comment on its own line, a directive, or disabled text stands in the gap (FMT-BLANK-022). A field with a documentation comment, or an ordinary comment, on its own line in front of it keeps the blank line above that comment (FMT-BLANK-011).

An existing blank line is kept, not doubled. No blank line is inserted behind an opening brace or in front of a closing brace (FMT-BLANK-007), and none between the members of an enum. A directive directly in front of the member, section, or element suppresses the new blank line, and with a comment between the directive and the code, the blank line goes behind the directive, as for the statement rules (FMT-BLANK-006, FMT-BLANK-016). A comment glued to the first token of the member takes the blank line above it (FMT-BLANK-018).

The non-goal "Blank lines between type members" of `sdd/specs/formatter/blank-lines.md` is replaced by "Blank lines between the members of an enum". FMT-BLANK-004 now names the closing-brace case beside the `break` case. Every formatter example in the specs whose output holds one of these gaps is updated.

## Why

On code written without trivia, the formatter left these gaps without a blank line, so its output of such code was far from the layout people write. The trivia-free measurement of `src/` and `thoenissen/Scruffy` found these gaps as the most frequent differences: between two members, 5,608 times in 1,350 files; behind the using directives, 1,716 times; and behind a file-scoped namespace and between top-level types, 1,833 times. The maintainer decided the layout in the 1.9.0 question round, for both issues of this change (thoenissen/Reihitsu#2177 and thoenissen/Reihitsu#2065), and asked for one change doc covering them.

No analyzer rule reports these gaps. The formatter does more than the analyzers here, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. Code-fix results change where a fix lays out a whole node as the formatter lays it out and that node holds a switch section behind a section that ends with a closing brace (last item). The rule pages do not change.

### The decided example

```csharp
using System;namespace N;class C{private int _a;private int _b;public int P{get;}void M(int x){switch(x){case 1:{M(2);break;}default:{M(3);break;}}}}class D{}
```

Before:

```csharp
using System;
namespace N;
class C
{
    private int _a;
    private int _b;
    public int P { get; }
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }
            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
class D;
```

After:

```csharp
using System;

namespace N;

class C
{
    private int _a;
    private int _b;

    public int P { get; }

    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }

            default:
                {
                    M(3);

                    break;
                }
        }
    }
}

class D;
```

### Members, types, and comments in front of a member

```csharp
namespace N
{
    class A
    {
        void M()
        {
        } // m
        void N()
        {
        }
        // about O
        void O()
        {
        }
        /* p */ void P()
        {
        }
        delegate void D();
    }
    class B
    {
    }
}
```

Before:

```csharp
namespace N
{
    class A
    {
        void M()
        {
        } // m
        void N()
        {
        }

        // about O
        void O()
        {
        }
        /* p */ void P()
        {
        }
        delegate void D();
    }
    class B;
}
```

After:

```csharp
namespace N
{
    class A
    {
        void M()
        {
        } // m

        void N()
        {
        }

        // about O
        void O()
        {
        }

        /* p */ void P()
        {
        }

        delegate void D();
    }

    class B;
}
```

### Fields

Blank lines between undocumented fields are removed, also between fields that span several lines or carry attribute lists; a field behind a comment on its own line keeps the blank line above the comment.

```csharp
class C
{
    private const int A = 1;
    private int _a;

    private int _b; // b

    private int _c;
    /// <summary>D</summary>
    private int _d;
    // e
    private int _e;

    /* f */ private int _f;
    private int[] _g = new[]
                       {
                           1,
                           2
                       };

    [System.NonSerialized]
    private int _h;
    public int P { get; }
}
```

Before:

```csharp
class C
{
    private const int A = 1;
    private int _a;

    private int _b; // b

    private int _c;

    /// <summary>
    /// D
    /// </summary>
    private int _d;

    // e
    private int _e;

    /* f */ private int _f;
    private int[] _g = new[]
                       {
                           1,
                           2
                       };

    [System.NonSerialized]
    private int _h;
    public int P { get; }
}
```

After:

```csharp
class C
{
    private const int A = 1;
    private int _a;
    private int _b; // b
    private int _c;

    /// <summary>
    /// D
    /// </summary>
    private int _d;

    // e
    private int _e;
    /* f */ private int _f;
    private int[] _g = new[]
                       {
                           1,
                           2
                       };
    [System.NonSerialized]
    private int _h;

    public int P { get; }
}
```

A directive in the gap between two fields keeps the gap as written:

```csharp
class C
{
    private int _a;

#if DEBUG
    private int _b;
#endif
    private int _c;
}
```

Before and after: unchanged.

### An event declared like a field

```csharp
using System;

class C
{
    private int _a;
    public event EventHandler E;
    private int _b;
}
```

Before: unchanged.

After:

```csharp
using System;

class C
{
    private int _a;

    public event EventHandler E;

    private int _b;
}
```

### Namespaces, and a type behind the top-level statements

```csharp
namespace A
{
    class C
    {
    }
    namespace B
    {
        class D
        {
        }
    }
}
namespace E
{
    class F
    {
    }
}
```

Before:

```csharp
namespace A
{
    class C;
    namespace B
    {
        class D;
    }
}
namespace E
{
    class F;
}
```

After:

```csharp
namespace A
{
    class C;

    namespace B
    {
        class D;
    }
}

namespace E
{
    class F;
}
```

```csharp
using System;
Console.WriteLine(new P(1));
record P(int X);
```

Before: unchanged.

After:

```csharp
using System;

Console.WriteLine(new P(1));

record P(int X);
```

### The using block and the head of a file-scoped namespace

```csharp
namespace N;
using System;
class C
{
    int _a;
}
```

Before: unchanged.

After:

```csharp
namespace N;

using System;

class C
{
    int _a;
}
```

### Directives in front of a member

```csharp
class C
{
    void M()
    {
    }
#if DEBUG
    void N()
    {
    }
#endif
    void O()
    {
    }
#pragma warning disable CS0169
    // p
    int _p;
}
```

Before: unchanged.

After:

```csharp
class C
{
    void M()
    {
    }
#if DEBUG
    void N()
    {
    }
#endif
    void O()
    {
    }
#pragma warning disable CS0169

    // p
    int _p;
}
```

### Switch sections

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }
            case 2:
                {
                    M(3);
                }
                break;
            case 3:
                {
                    return;
                }
            case 4:
                return;
            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
```

Before:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }
            case 2:
                {
                    M(3);
                }
                break;

            case 3:
                {
                    return;
                }
            case 4:
                {
                    return;
                }
            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
```

After:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    M(2);

                    break;
                }

            case 2:
                {
                    M(3);
                }
                break;

            case 3:
                {
                    return;
                }

            case 4:
                {
                    return;
                }

            default:
                {
                    M(3);

                    break;
                }
        }
    }
}
```

Sections that end in `return` or `throw` without braces get no blank line, as before.

### Code fixes that format a whole node

A code fix whose result is the formatter's layout of a whole node writes the new blank lines inside that node. These fixes lay out the whole node they write, so a switch statement in a lambda inside it gets the blank line of FMT-BLANK-025: the RH5205 fix on a lambda, the RH3208 fix on a local function, the RH3202 and RH3203 fixes that turn an expression body into a block, and the RH3004 fix where the lambda it writes has an expression body. The RH3004 fix keeps the statements of an anonymous method's block as written, so its result for a block body does not change. No fix writes a blank line in front of or behind the node it formats (FMT-PIPE-010). The fixes that format around parts keep the blank lines between two parts as written (FMT-PIPE-035), and the line break SHARED-FIX-007 (*Shared line*) writes between two members that shared a line comes without a blank line (SHARED-FIX-007, *Blank lines*), so the RH5404 fix still inserts no blank line between two members. The RH5110 fix lays out only the constraint clauses and keeps the body as written (RH5110-003), so its result does not change.

RH5205 · Statement lambda opening braces should be aligned:

```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
            {
                switch (x)
                {
                    case 1:
                        {
                            x++;

                            break;
                        }
                    default:
                        {
                            x--;

                            break;
                        }
                }
            };
    }
}
```

Before:

```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        x++;

                                        break;
                                    }
                                default:
                                    {
                                        x--;

                                        break;
                                    }
                            }
                        };
    }
}
```

After:

```csharp
using System;

class C
{
    void M()
    {
        Action<int> a = x =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        x++;

                                        break;
                                    }

                                default:
                                    {
                                        x--;

                                        break;
                                    }
                            }
                        };
    }
}
```

## Decisions

### The layout

The maintainer decided the layout in the 1.9.0 question round (question 1, answer A with one change), for both issues: one blank line where none is written behind the using block, behind the head of a file-scoped namespace, between two type declarations, top-level and nested, between every two members of a type, and between two switch sections when the first ends with `}`; an existing blank line is kept; two consecutive fields get no blank line, and a blank line the author wrote between two undocumented fields is removed, while a field with a documentation comment in front of it keeps its blank line; no blank line behind an opening brace, in front of a closing brace, or between enum members. The decided example above is the maintainer's.

### Which cases follow from it

The cases the decision does not name are listed above as visible output changes, each with its own example: namespaces as members, a type declaration behind the top-level statements, an event declared like a field, fields that span lines or carry attribute lists, and directives in the gap. They are open until the maintainer answers them; this section records the answers.

### One requirement per gap

Each gap is its own requirement, because each has its own reason: the members of a list (FMT-BLANK-021), the fields as the exception (FMT-BLANK-022), the end of the using block (FMT-BLANK-023), the head of a file-scoped namespace (FMT-BLANK-024), and the switch section behind a closing brace (FMT-BLANK-025). The placement of the blank line around comments and directives is not restated in each: FMT-BLANK-006 and FMT-BLANK-016, which already decide it for the statement rules, now name the new requirements too, and FMT-BLANK-018 names the first token of a member, of an element behind the header, and of such a switch section.

### The boundary is the member list

A member is decided by the syntax tree: every declaration in the member list of the compilation unit, a namespace, or a type body — the body of an extension block included. An enum's members are not such a list. A field is a field declaration of any shape; an event declared like a field is an event. The gap between two members is the trivia between the last token of the first and the first token of the second, so a trailing comment of the first member and a comment glued to the second are decided with it.

## Alternatives considered

- **A blank line only where one of the two members spans several lines**, as thoenissen/Reihitsu#2177 proposed — rejected: the maintainer decided a blank line between every two members, with the fields as the one exception.
- **Keep the author's blank lines between fields** — rejected: the maintainer decided that a blank line between two undocumented fields is removed.
- **Insert the blank line in front of a directive that directly precedes a member** — rejected: a blank line there separates the directive from the code the author grouped behind it, which FMT-BLANK-006 and FMT-BLANK-016 already avoid for statements.
- **A requirement per member kind** — rejected: the list a member stands in decides, not its kind, so one requirement covers every kind and no kind is missed.
