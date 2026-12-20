# Blank lines between members, types, and switch sections, and behind the file header

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-004, FMT-BLANK-006, FMT-BLANK-016, FMT-BLANK-018, FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-026 |

## What

The formatter's blank-line phase inserts one blank line where none is written in four gaps it left as written until now:

- between two members of one member list — of a type, a namespace, a file-scoped namespace, or the file — nested types, delegates, and namespaces included (FMT-BLANK-021);
- behind the using block of the file, a namespace, or a file-scoped namespace, in front of the element that follows it (FMT-BLANK-023);
- behind the head of a file-scoped namespace, `namespace N;` (FMT-BLANK-024);
- in front of a switch section when the section in front of it ends with a closing brace (FMT-BLANK-025).

Two declarations of one field group that follow each other are the one exception (FMT-BLANK-022). The groups are constants, static fields, instance fields, instance field-like events, and static field-like events; accessibility, `readonly`, and `volatile` start no group. Two declarations of one group get no blank line, and a blank line the author wrote between them is removed when neither has a comment in front of it and no directive or disabled text stands in the gap. A declaration with a comment in front of it — a documentation comment, an ordinary comment on its own line, or one glued to its first token — gets one blank line above that comment, and the author's blank line behind it is kept.

An existing blank line is kept, not doubled. No blank line is inserted behind an opening brace or in front of a closing brace (FMT-BLANK-007), none between the members of an enum, and none between the accessors of an accessor list. A comment glued to the first token of a member takes the blank line above it (FMT-BLANK-018).

In a gap that holds a preprocessor directive, a conditional directive stays with the code it guards (FMT-BLANK-026): the blank line goes in front of an `#if` and behind an `#endif`, never between a directive and the code it guards, and a whole conditional group whose code the build does not compile is separated on both sides like a member. Behind the using block, a conditional group at the end of the block stays with it; behind the head of a file-scoped namespace, the blank line goes directly behind the head. A directive that is neither a conditional nor a region directive, such as `#pragma`, `#nullable`, `#line`, `#warning`, or `#error`, stays as written where it stands directly above the code behind: with nothing but such directives between the code in front and the code behind, the gap is left as written, and with an `#endif` above them, the blank line goes behind the `#endif`, in front of the directives. With a comment between such a directive and the code, the blank line goes behind the directive, above the comment. Where no blank line is asked for — two fields of one group, two using directives — none is inserted around a directive either. The statement rules keep their own placement (FMT-BLANK-006, FMT-BLANK-016).

The non-goal "Blank lines between type members" of `sdd/specs/formatter/blank-lines.md` is replaced by "Blank lines between the members of an enum and between the accessors of an accessor list". FMT-BLANK-004 now names the closing-brace case beside the `break` case. Every formatter example in the specs whose output holds one of these gaps is updated.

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

### Fields and field-like events

Constants, static fields, and instance fields are separated from each other; blank lines between undocumented fields of one group are removed, also between fields that span several lines or carry attribute lists; a field behind a documentation comment, an ordinary comment, or a glued comment gets the blank line above the comment, and the blank line the author wrote behind such a field is kept.

```csharp
class C
{
    private const int A = 1;
    private const int B = 2;
    private static int s_a;
    private int _a;

    private int _b; // b

    private int _c;
    /// <summary>D</summary>
    private int _d;

    private int _e;
    // f
    private int _f;

    private int _g;
    /* h */ private int _h;
    private int[] _i = new[]
                       {
                           1,
                           2
                       };

    [System.NonSerialized]
    private int _j;
    public int P { get; }
}
```

Before:

```csharp
class C
{
    private const int A = 1;
    private const int B = 2;
    private static int s_a;
    private int _a;

    private int _b; // b

    private int _c;

    /// <summary>
    /// D
    /// </summary>
    private int _d;

    private int _e;

    // f
    private int _f;

    private int _g;
    /* h */ private int _h;
    private int[] _i = new[]
                       {
                           1,
                           2
                       };

    [System.NonSerialized]
    private int _j;
    public int P { get; }
}
```

After:

```csharp
class C
{
    private const int A = 1;
    private const int B = 2;

    private static int s_a;

    private int _a;
    private int _b; // b
    private int _c;

    /// <summary>
    /// D
    /// </summary>
    private int _d;

    private int _e;

    // f
    private int _f;

    private int _g;

    /* h */ private int _h;
    private int[] _i = new[]
                       {
                           1,
                           2
                       };
    [System.NonSerialized]
    private int _j;

    public int P { get; }
}
```

Field-like events with the same `static` modifier stay together, and are separated from the fields and from the static events:

```csharp
using System;

class C
{
    private int _a;
    public event EventHandler E1;
    public event EventHandler E2;

    public static event EventHandler S1;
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

    public event EventHandler E1;
    public event EventHandler E2;

    public static event EventHandler S1;

    private int _b;
}
```

The fields of a declaration the formatter splits are read as written after the split: a comment in front of the declaration stays in front of its first field only, so the author's blank line behind the last field is removed when the next field is of the same group:

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private int _first;
}
```

Before:

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private int _first;
}
```

After:

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;
    private int _first;
}
```

When the next field is of another group, the blank line stays:

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private static int s_first;
}
```

Before and after:

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private static int s_first;
}
```

A directive in the gap between two fields of one group keeps the author's blank line, and none is inserted:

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

### Directives in front of a member, behind the using block, and in front of a switch section

A conditional group at the end of the using block stays with the block; the fields of one group get no blank line around the directives; an `#if` in front of a member gets the blank line in front of it, and the member behind an `#endif` gets one behind it:

```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif
namespace N;
class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    private int _c;
    void M()
    {
    }
#if !NET
    void N()
    {
    }
#endif
    void O()
    {
    }
}
```

Before: unchanged.

After:

```csharp
using System;
#if NET
using System.Runtime.CompilerServices;
#endif

namespace N;

class C
{
    private int _a;
#if DEBUG
    private int _b;
#endif
    private int _c;

    void M()
    {
    }

#if !NET
    void N()
    {
    }
#endif

    void O()
    {
    }
}
```

A whole conditional group whose code the build does not compile is separated on both sides; a comment behind an `#if` stays with it, and a comment behind an `#endif` gets the blank line above it:

```csharp
class C
{
    void M()
    {
    }
#if NEVER
    void N()
    {
    }
#endif
    void O()
    {
    }
#if !NEVER
    // about P
    void P()
    {
    }
#endif
    // about Q
    void Q()
    {
    }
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

#if NEVER
    void N()
    {
    }
#endif

    void O()
    {
    }

#if !NEVER
    // about P
    void P()
    {
    }
#endif

    // about Q
    void Q()
    {
    }
}
```

A directive that is neither a conditional nor a region directive, such as `#pragma` or `#nullable`, leaves the gap as written when it stands directly above the code behind, behind the using block and between two members alike; with a comment between the directive and the member, the blank line goes behind the directive, above the comment:

```csharp
using System;
#nullable enable
namespace N;
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822
    // about O
    void O()
    {
        Console.WriteLine();
    }
}
```

Before: unchanged.

After:

```csharp
using System;
#nullable enable
namespace N;

class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning restore CA1822

    // about O
    void O()
    {
        Console.WriteLine();
    }
}
```

A conditional group above a directive that stands directly in front of a member keeps its placement: the blank line goes in front of the `#if` and behind the `#endif`, while the `#pragma` directly above `O` stays as written:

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
#pragma warning disable CA1822
    void O()
    {
    }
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

#pragma warning disable CA1822
    void O()
    {
    }
}
```

Switch sections behind a section that ends with a closing brace, with conditional groups between them:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    break;
                }
#if NEVER
            case 2:
                {
                    break;
                }
#endif
            case 3:
                {
                    break;
                }
#if !NEVER
            case 4:
                {
                    break;
                }
#endif
            default:
                {
                    break;
                }
        }
    }
}
```

Before: unchanged.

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
                    break;
                }

#if NEVER
            case 2:
                {
                    break;
                }
#endif

            case 3:
                {
                    break;
                }

#if !NEVER
            case 4:
                {
                    break;
                }
#endif

            default:
                {
                    break;
                }
        }
    }
}
```

Behind the head of a file-scoped namespace, the blank line goes directly behind the head:

```csharp
namespace N;
#if NEVER
using System.Text;
#endif
using System;
class C
{
    Action _a;
}
```

Before: unchanged.

After:

```csharp
namespace N;

#if NEVER
using System.Text;
#endif
using System;

class C
{
    Action _a;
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

A code fix whose result is the formatter's layout of a whole node writes the new blank lines inside that node. These fixes lay out the whole node they write, so a switch statement in a lambda inside it gets the blank line of FMT-BLANK-025: the RH5205 fix on a lambda, the RH3208 fix on a local function, the RH3202 and RH3203 fixes that turn an expression body into a block, and the RH3004 fix where the lambda it writes has an expression body. The RH3004 fix keeps the statements of an anonymous method's block as written, so its result for a block body does not change. No fix writes a blank line in front of or behind the node it formats (FMT-PIPE-010). The fixes that format around parts keep the blank lines between two parts as written (FMT-PIPE-035), and the line break SHARED-FIX-007 (*Shared line*) writes between two members that shared a line comes without a blank line (SHARED-FIX-007, *Blank lines*), so the RH5404 fix still inserts no blank line between two members that both keep their code. A member that FMT-PIPE-035 does not let keep its code is laid out as formatting the document lays it out (RH5404-003), so the gaps around it are no gaps between two parts and get the formatter's blank lines: a member behind a nested type whose semicolon the RH5404 fix removes (FMT-STRUCT-031) gets the blank line of FMT-BLANK-021. The RH5110 fix lays out only the constraint clauses and keeps the body as written (RH5110-003), so its result does not change.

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

RH5404 · Element must not be on a single line, on a nested type that does not keep its code, followed by another member:

```csharp
class H { class I
    {
        int _x;
    }
    ;
    int  _y;
}
```

Before:

```csharp
class H
{
    class I
    {
        int _x;
    }
    int  _y;
}
```

After:

```csharp
class H
{
    class I
    {
        int _x;
    }

    int  _y;
}
```

## Decisions

### The layout

The maintainer decided the layout in the 1.9.0 question round (question 1, answer A with one change), for both issues: one blank line where none is written behind the using block, behind the head of a file-scoped namespace, between two type declarations, top-level and nested, between every two members of a type, and between two switch sections when the first ends with `}`; an existing blank line is kept; two consecutive fields get no blank line, and a blank line the author wrote between two undocumented fields is removed, while a field with a documentation comment in front of it keeps its blank line; no blank line behind an opening brace, in front of a closing brace, or between enum members. The decided example above is the maintainer's.

### Which cases follow from it

The maintainer answered the cases the 1.9.0 decision does not name on 2026-12-20, in the run's first question batch, and confirmed two of the answers in a second message. Each answer is shown above as a visible output change:

- **Namespaces** are members of the list they stand in and are separated like types (FMT-BLANK-021).
- **The declaration behind the top-level statements** is separated from them (FMT-BLANK-021).
- **An event declared like a field** between fields is separated from them (FMT-BLANK-022).
- **Fields that span several lines or carry attribute lists** are fields like any other: the author's blank line between them is removed (FMT-BLANK-022).
- **A field behind a comment glued to it at the start of its line** gets the blank line above the comment, as behind a comment on its own line, so the code analysis rule "Comments should be preceded by a blank line" no longer reports the formatter's output (FMT-BLANK-022, FMT-BLANK-018).
- **An undocumented field behind a field with a comment in front of it** keeps the blank line the author wrote between them, and gets none where the author wrote none (FMT-BLANK-022).
- **The fields of a split declaration with a comment in front of it** are read as written after the split: the comment stays in front of the first field only, and the author's blank line behind the last field is removed when the next field is of the same group; behind a field of another group it stays (FMT-BLANK-022). Answered after the audit, on 2026-12-20; separating the groups also by accessibility may be considered later.
- **The field groups.** Constants, static fields, and instance fields are the three groups the maintainer separates; field-like events with the same modifiers stay together, while static and instance ones are separated. Confirmed: only the kind starts a group — constant, static field, instance field, instance field-like event, static field-like event —, and accessibility, `readonly`, and `volatile` do not (FMT-BLANK-022).
- **A blank line the author wrote in front of a directive between two fields of one group** stays (FMT-BLANK-022).
- **Directives in the gap.** A blank line goes behind a directive that closes a conditional group (`#endif`), none behind one that opens a group in front of the member, and one in front of the `#if`. Confirmed: where a gap gets a blank line, it goes in front of the opening `#if`, none between the `#if` and the member it guards, and one behind the `#endif`; where the gap gets none — two fields of one group, two using directives — none goes around the directive either; the same holds for switch sections (FMT-BLANK-026). The decided output of the confirmation is the first example under *Directives in front of a member, behind the using block, and in front of a switch section*.
- **A conditional group whose code the build does not compile, between a field and a member of another kind,** is placed by its directives alone and separated on both sides, as a member is; the formatter does not read the disabled code to find a field in it (FMT-BLANK-026). Answered in the run's second batch.
- **A `#pragma` or `#nullable` directive directly in front of a member** leaves the gap as written for now: no blank line is inserted or removed around it. The case where a comment stands between such a directive and the member keeps its answer, the blank line behind the directive above the comment, which the comment rule places; `#if` and `#endif` keep the placement confirmed above. The maintainer accepted that these gaps are then less uniform than those with an `#if` (FMT-BLANK-026). Answered in the run's second batch.
- **`#line`, `#warning`, and `#error` directly in front of a member** are left as written, as `#pragma` and `#nullable` are (FMT-BLANK-026). Answered in the run's third batch.
- **A `#nullable` directive between the using block and the head of a file-scoped namespace** is left as written as well; only the blank line behind the namespace head is added (FMT-BLANK-026, FMT-BLANK-024). Answered in the run's third batch.
- **A conditional group above a `#pragma` that stands directly in front of a member** keeps its placement: a blank line in front of the `#if` and one behind the `#endif`, in front of the `#pragma`; only the `#pragma` directly above the member stays as written, with no blank line inserted between it and the member (FMT-BLANK-026). The decided output is the example under *Directives in front of a member, behind the using block, and in front of a switch section* that starts with this case. Answered in the run's third batch.
- **Code fixes that lay out a whole node** write the blank line in front of a switch section behind a section that ends with a closing brace, as the formatter does. The RH5404 fix follows the same answer for a member it lays out as formatting the document does, because that member cannot keep its code: the member behind it gets the blank line formatting the document gives.

### One requirement per gap

Each gap is its own requirement, because each has its own reason: the members of a list (FMT-BLANK-021), the field groups as the exception (FMT-BLANK-022), the end of the using block (FMT-BLANK-023), the head of a file-scoped namespace (FMT-BLANK-024), and the switch section behind a closing brace (FMT-BLANK-025). Where the blank line goes in a gap that holds a directive is one requirement for all four gaps (FMT-BLANK-026), because the maintainer decided it once for all of them; the statement rules keep FMT-BLANK-006 and FMT-BLANK-016, which now say that they do not place these blank lines. FMT-BLANK-018 names the first token of a member, of an element behind the header, and of such a switch section.

### The boundary is the member list

A member is decided by the syntax tree: every declaration in the member list of the compilation unit, a namespace, or a type body — the body of an extension block included. An enum's members are not such a list, and neither are the accessors of an accessor list. The group of a field or a field-like event is decided by its declaration kind and its `const` and `static` modifiers alone. The gap between two members is the trivia between the last token of the first and the first token of the second, so a trailing comment of the first member and a comment glued to the second are decided with it.

### Directives by the code they guard

The formatter does not read disabled text, so a conditional group whose code the build does not compile is placed by its directives alone: in a gap between two members or in front of a switch section it is separated on both sides, as a member is; at the end of the using block it stays with the block, as the maintainer decided; directly behind the head of a file-scoped namespace it stays with the code behind it, because the head is one line that no directive belongs to. A directive that is not a conditional or a region directive, such as `#pragma`, opens no group of code and ends what stands above it, so the blank line goes behind it where a comment or an `#if` follows it. Where such directives stand directly above the code behind, they form a run that stays with that code as written, as the maintainer decided for now; what the maintainer left open is only where the blank line goes when nothing but the run stands between the code in front and the code behind, so that gap is left as written. Where an `#endif` stands above the run, the conditional group keeps its decided placement, and the blank line goes behind the `#endif`, in front of the run. The condition is where the directive stands — the lines directly above the code behind, blank lines and region directives aside —, not which directive it is or which gap holds it: the maintainer decided that `#line`, `#warning`, and `#error` are treated as `#pragma` and `#nullable` are, and that the gap behind the using block is left as written as the gap between two members is, so the gap behind the head of a file-scoped namespace and in front of a switch section follows the same rule. A list of directive kinds or of gaps would leave the others with a placement nobody decided.

## Alternatives considered

- **A blank line only where one of the two members spans several lines**, as thoenissen/Reihitsu#2177 proposed — rejected: the maintainer decided a blank line between every two members, with the fields as the one exception.
- **Keep the author's blank lines between fields** — rejected: the maintainer decided that a blank line between two undocumented fields is removed.
- **All fields as one group, or field-like events as members of their own** — rejected: the maintainer decided the five groups.
- **No blank line in a gap whose member is directly preceded by a directive, as for statements, or the blank line behind the last directive** — rejected: the maintainer decided the blank line in front of the `#if` and behind the `#endif`.
- **A blank line behind a `#pragma` or `#nullable` directive directly in front of a member, or one in front of it as in front of an `#if`** — not taken for now: the maintainer left such gaps as written.
- **The whole gap left as written when a `#pragma` stands directly in front of a member, a conditional group above it included** — rejected: the maintainer decided that the conditional group keeps its blank line in front of the `#if` and behind the `#endif`.
- **A disabled conditional group behind a field kept with that field when a member of another kind follows** — rejected: it needs the formatter to read disabled text and decide its kind; the maintainer decided the group is placed by its directives.
- **The author's blank line kept behind the fields of a split declaration with a comment in front of it** — rejected: the maintainer decided that the fields are read as written after the split; keeping it needs the blank-line phase to know which fields a split created.
- **A requirement per member kind** — rejected: the list a member stands in decides, not its kind, so one requirement covers every kind and no kind is missed.
