# Where the blank line goes next to a directive such as `#pragma` directly above a member

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | FMT-BLANK-006, FMT-BLANK-016, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025, FMT-BLANK-026, FMT-STRUCT-031 |
| Depends on | [Blank lines between members, types, and switch sections, and behind the file header](blank-lines-members-types.md) |

## What

In four gaps the formatter asks for one blank line: between two members, behind the using block, behind the head of a file-scoped namespace, and in front of a switch section behind a section that ends with a closing brace. Where nothing but directives such as `#pragma`, `#nullable`, `#line`, `#warning`, or `#error` stands in such a gap, it was left as written until now. FMT-BLANK-026 now places the blank line there, as it does next to `#if` and `#endif`:

- in front of a **switching directive**, which switches something for the code below it;
- behind a **restoring directive**: `#pragma warning restore`, `#nullable restore`, and `#line default`, a complete list; every other directive that is neither a conditional nor a region directive is a switching one;
- between a restoring directive and a switching one directly below it, and nowhere else between two directives.

The placement next to a comment or a conditional directive follows from that:

- a switching directive with a comment on its own line, a documentation comment, or an `#if` directly below it gets a blank line on both sides; until now it got only the one behind it;
- a restoring directive behind an `#endif` stays with the group above it: the blank line goes behind the directive, no longer between the two;
- a comment on its own line above such a directive keeps the directive and the code below together, as before: the only blank line goes above the comment.

Behind the using block and behind the head of a file-scoped namespace, a gap could get only one blank line until now; it now gets one at each of these places, except next to a whole conditional group that stays with the using block or with the code behind the head, where nothing changes.

Blank lines the author wrote are kept, and one on the other side of a directive does not stand in for the missing one. The other gaps keep their placement: between two fields of one group (FMT-BLANK-022), between statements, in front of a switch section behind a `break` outside a block (FMT-BLANK-006, FMT-BLANK-016), behind an opening brace, and in front of a closing one. Moving or removing a directive, matching a `disable` with its `restore`, and a new analyzer rule for these gaps are not part of this change.

The decision is stated in FMT-BLANK-026 alone; the other FMT-BLANK requirements named above only point to it, and one example of FMT-STRUCT-031 shows the new blank line.

## Why

Two members are otherwise always separated by a blank line, so a `#pragma` between them left a gap that looked different from every other one, and a file written without blank lines kept its members glued together there. The change doc this one depends on recorded that place as open for now. Placed like `#if` and `#endif`, a `disable` and its `restore` visibly enclose the member they are about.

No analyzer rule reports these gaps. The formatter does more than the analyzers here, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options, messages, and exit codes do not change. The results of the code fixes in the last section change with it. The rule pages do not change. The CLI skips a file with an active `#error` as one with syntax errors, as before, so the placement next to `#error` does not show there.

### Between two members

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#pragma warning restore CA1801
#pragma warning restore CA1822
    void O()
    {
    }
#pragma warning restore CA1822
#pragma warning disable CA1801
    void P()
    {
    }
#pragma warning disable CA1822
#pragma warning restore CA1801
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

#pragma warning disable CA1822
#pragma warning disable CA1801
    void N()
    {
    }
#pragma warning restore CA1801
#pragma warning restore CA1822

    void O()
    {
    }
#pragma warning restore CA1822

#pragma warning disable CA1801
    void P()
    {
    }

#pragma warning disable CA1822
#pragma warning restore CA1801

    void Q()
    {
    }
}
```

### Behind the using block and behind the head of a file-scoped namespace

```csharp
using System;
#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130
class C
{
    Action _a;
}
```

Before: unchanged.

After:

```csharp
using System;

#pragma warning disable IDE0130
namespace N;
#pragma warning restore IDE0130

class C
{
    Action _a;
}
```

```csharp
using System;
#nullable restore
namespace N;
#nullable enable
class C
{
    Action _a;
}
```

Before: unchanged.

After:

```csharp
using System;
#nullable restore

namespace N;

#nullable enable
class C
{
    Action _a;
}
```

### In front of a switch section

The section behind the `break;` without braces gets no blank line next to the directive, as before.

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
#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162
            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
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

#pragma warning disable CS0162
            case 2:
                {
                    break;
                }
#pragma warning restore CS0162

            case 3:
                x++;
                break;
#pragma warning disable CS0162
            default:
                break;
        }
    }
}
```

### Which directives restore

```csharp
class C
{
    void M()
    {
    }
#nullable disable
    void N()
    {
    }
#nullable enable
    void O()
    {
    }
#nullable restore
    void P()
    {
    }
#line 200 "Other.cs"
    void Q()
    {
    }
#line hidden
    void R()
    {
    }
#line default
    void S()
    {
    }
#warning T is slow
    void T()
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

#nullable disable
    void N()
    {
    }

#nullable enable
    void O()
    {
    }
#nullable restore

    void P()
    {
    }

#line 200 "Other.cs"
    void Q()
    {
    }

#line hidden
    void R()
    {
    }
#line default

    void S()
    {
    }

#warning T is slow
    void T()
    {
    }
}
```

### A comment or an `#if` directly below the directive

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    // about N
    void N()
    {
    }
#pragma warning disable CA1822
    /// <summary>
    /// About O
    /// </summary>
    void O()
    {
    }
#pragma warning disable CA1822
#if !NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822
    // about Q
    void Q()
    {
    }
#pragma warning disable CA1822
    /* r */ void R()
    {
    }
}
```

Before:

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822

    // about N
    void N()
    {
    }
#pragma warning disable CA1822

    /// <summary>
    /// About O
    /// </summary>
    void O()
    {
    }
#pragma warning disable CA1822

#if !NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822

    // about Q
    void Q()
    {
    }
#pragma warning disable CA1822
    /* r */ void R()
    {
    }
}
```

After:

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822

    // about N
    void N()
    {
    }

#pragma warning disable CA1822

    /// <summary>
    /// About O
    /// </summary>
    void O()
    {
    }

#pragma warning disable CA1822

#if !NEVER
    void P()
    {
    }
#endif
#pragma warning restore CA1822

    // about Q
    void Q()
    {
    }

#pragma warning disable CA1822
    /* r */ void R()
    {
    }
}
```

The same behind the using block and behind the head:

```csharp
using System;
#pragma warning disable IDE0130
// about N
namespace N;
#pragma warning disable CS0169
#if !NEVER
class C
{
    Action _a;
}
#endif
```

Before:

```csharp
using System;
#pragma warning disable IDE0130

// about N
namespace N;
#pragma warning disable CS0169

#if !NEVER
class C
{
    Action _a;
}
#endif
```

After:

```csharp
using System;

#pragma warning disable IDE0130

// about N
namespace N;

#pragma warning disable CS0169

#if !NEVER
class C
{
    Action _a;
}
#endif
```

### A comment above the directive

This does not change; it is shown as the other side of the boundary.

```csharp
class C
{
    void M()
    {
    }
    /// <summary>
    /// About N
    /// </summary>
#pragma warning restore CA1822
    void N()
    {
    }
    // about O
#pragma warning disable CA1822
    void O()
    {
    }
    // about the pragma
#pragma warning restore CA1822
    // about P
    void P()
    {
    }
}
```

Before and after:

```csharp
class C
{
    void M()
    {
    }

    /// <summary>
    /// About N
    /// </summary>
#pragma warning restore CA1822
    void N()
    {
    }

    // about O
#pragma warning disable CA1822
    void O()
    {
    }

    // about the pragma
#pragma warning restore CA1822

    // about P
    void P()
    {
    }
}
```

### Behind an `#endif`

```csharp
class C
{
    void M()
    {
    }
#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822
    void O()
    {
    }
#if !NEVER
    void P()
    {
    }
#endif
#pragma warning disable CA1822
    void Q()
    {
    }
#if !NEVER
    void R()
    {
    }

    // end of the group
#endif
#pragma warning restore CA1822
    void S()
    {
    }
}
```

Before:

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif

#pragma warning restore CA1822
    void O()
    {
    }

#if !NEVER
    void P()
    {
    }
#endif

#pragma warning disable CA1822
    void Q()
    {
    }

#if !NEVER
    void R()
    {
    }

    // end of the group
#endif

#pragma warning restore CA1822
    void S()
    {
    }
}
```

After:

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
    void N()
    {
    }
#endif
#pragma warning restore CA1822

    void O()
    {
    }

#if !NEVER
    void P()
    {
    }
#endif

#pragma warning disable CA1822
    void Q()
    {
    }

#if !NEVER
    void R()
    {
    }

    // end of the group
#endif
#pragma warning restore CA1822

    void S()
    {
    }
}
```

The blank line the formatter wrote behind the `#endif` until now is an authored one when the file is formatted again, so it is kept, and the restoring directive gets the one behind it as well:

```csharp
class C
{
#if !NEVER
    void M()
    {
    }
#endif

#pragma warning restore CA1822
    void N()
    {
    }
}
```

Before: unchanged.

After:

```csharp
class C
{
#if !NEVER
    void M()
    {
    }
#endif

#pragma warning restore CA1822

    void N()
    {
    }
}
```

A switching directive between an `#endif` and a comment gets a blank line on both sides:

```csharp
class C
{
#if !NEVER
    void M()
    {
    }
#endif
#pragma warning disable CA1822
    // about N
    void N()
    {
    }
}
```

Before:

```csharp
class C
{
#if !NEVER
    void M()
    {
    }
#endif
#pragma warning disable CA1822

    // about N
    void N()
    {
    }
}
```

After:

```csharp
class C
{
#if !NEVER
    void M()
    {
    }
#endif

#pragma warning disable CA1822

    // about N
    void N()
    {
    }
}
```

### Behind an `#if`

```csharp
class C
{
    void M()
    {
    }
#if !NEVER
#pragma warning disable CA1822
    void N()
    {
    }
#endif
#if !NEVER
#pragma warning restore CA1822
    void O()
    {
    }
#endif
}
```

Before:

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
#pragma warning disable CA1822
    void N()
    {
    }
#endif

#if !NEVER
#pragma warning restore CA1822
    void O()
    {
    }
#endif
}
```

After:

```csharp
class C
{
    void M()
    {
    }

#if !NEVER
#pragma warning disable CA1822
    void N()
    {
    }
#endif

#if !NEVER
#pragma warning restore CA1822

    void O()
    {
    }
#endif
}
```

### Blank lines the author wrote

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822
    void N()
    {
    }
#pragma warning disable CA1801

    void O()
    {
    }

#pragma warning restore CA1801
    void P()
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

#pragma warning disable CA1822
    void N()
    {
    }

#pragma warning disable CA1801

    void O()
    {
    }

#pragma warning restore CA1801

    void P()
    {
    }
}
```

### Next to a region directive

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822
    #region R
    void N()
    {
    }
    #endregion
#pragma warning restore CA1822
    void O()
    {
    }
}
```

Before:

```csharp
class C
{
    void M()
    {
    }
#pragma warning disable CA1822

    #region R

    void N()
    {
    }

    #endregion // R

#pragma warning restore CA1822
    void O()
    {
    }
}
```

After:

```csharp
class C
{
    void M()
    {
    }

#pragma warning disable CA1822

    #region R

    void N()
    {
    }

    #endregion // R

#pragma warning restore CA1822

    void O()
    {
    }
}
```

### Behind a semicolon the formatter removes

The gap behind a type whose trailing semicolon the formatter removes is a gap between two members like any other:

```csharp
class C
{
    int _x;
}
#pragma warning disable CS0169
; // f

class D
{
    int _x;
}
```

Before:

```csharp
class C
{
    int _x;
}
#pragma warning disable CS0169

// f

class D
{
    int _x;
}
```

After:

```csharp
class C
{
    int _x;
}

#pragma warning disable CS0169

// f

class D
{
    int _x;
}
```

### Next to a whole conditional group behind the using block or the head

This does not change; it is shown as the other side of the boundary.

```csharp
using System;
#pragma warning restore CS0105
#if NEVER
using System.Text;
#endif
namespace N;
#if NEVER
using System.Text;
#endif
#pragma warning restore CS0105
using System.Linq;
class C
{
    Action _a;
}
```

Before and after:

```csharp
using System;
#pragma warning restore CS0105
#if NEVER
using System.Text;
#endif

namespace N;

#if NEVER
using System.Text;
#endif
#pragma warning restore CS0105
using System.Linq;

class C
{
    Action _a;
}
```

### Code fixes

A code fix whose result is the formatter's layout of a whole node writes the new blank lines inside that node, where it holds a switch section behind a section that ends with a closing brace, such as in a lambda's body, and a directive between the two. Run on such an input, the fixes of RH3202, RH3203, RH3208, RH3209, RH3210, RH5111, RH5112, RH5205, RH5206, RH5301, RH5302, and RH5303 already write the blank lines of this gap next to an `#if` and an `#endif`, so they write these as well; the RH5201 fix lays out a chain through the same code as the RH5112 fix. The fixes that lay out only the parts of a construct, such as those of RH5103 and RH5402, keep the gap as written.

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
                            break;
                        }
#pragma warning disable CS0162
                    case 2:
                        {
                            break;
                        }
#pragma warning restore CS0162
                    default:
                        {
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
                                        break;
                                    }
#pragma warning disable CS0162
                                case 2:
                                    {
                                        break;
                                    }
#pragma warning restore CS0162
                                default:
                                    {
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
                                        break;
                                    }

#pragma warning disable CS0162
                                case 2:
                                    {
                                        break;
                                    }
#pragma warning restore CS0162

                                default:
                                    {
                                        break;
                                    }
                            }
                        };
    }
}
```

The RH5404 fix keeps the gap between two members that keep their code. The gap behind a nested type that does not keep its code, because the fix removes its semicolon, gets the formatter's blank lines, so it changes too.

RH5404 · Element must not be on a single line:

```csharp
class H { class I
    {
        int _x;
    }
    ;
#pragma warning disable CS0169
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
#pragma warning disable CS0169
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

#pragma warning disable CS0169
    int  _y;
}
```

## Decisions

### The placement

The maintainer decided these cases on 2026-12-25, in the run's first question batch, on the outputs shown above:

- **In front of a switching directive, behind a restoring one**, like `#if` and `#endif`, in all four gaps, and between a restoring directive and a switching one below it. Each directive stays next to the code it is about, so a `disable`/`restore` pair visibly encloses its member. Authored blank lines are kept, and one on the other side does not replace the missing one; two neighbouring fields of one kind and a switch section behind an unbraced `break;` get none next to a directive.
- **The restoring directives** are `#pragma warning restore`, `#nullable restore`, and `#line default`, and no others. The directive's own words decide, so the layout of a gap never depends on a directive elsewhere in the file; `#nullable enable` goes with the code below also behind a `#nullable disable`.
- **`#warning` and `#error`** go with the code below, because such a message is normally written above the code it is about.
- **A comment, a documentation comment, or an `#if` directly below a switching directive**: a blank line on both sides of the directive. Below a restoring directive with a comment behind it: only the one between the two, as before.
- **A restoring directive behind an `#endif`** stays with the code above: none between the two, one behind the directive; an authored blank line between them is kept. A switching directive there stays as before.
- **A comment above a restoring or switching directive that stands directly above the member**: only the blank line above the comment, none behind the directive, as before.

This replaces the answer "as written for now" of the change doc this one depends on, for the gap behind the using block and for every directive kind it names, and its answer that a `#pragma` behind an `#endif` gets the blank line behind the `#endif` for restoring directives. Its other answers stand.

### Cases that follow from these answers

Each case follows the answer named with it:

- **Several directives in a row.** Directives of one kind stay together, and so do a switching directive and a restoring one directly below it: the blank line goes in front of the first and behind the last (the placement).
- **A directive behind an `#if`.** The `#if` stays next to what it guards, so none goes between the two; behind a restoring directive there, one goes in front of the code (the placement).
- **A region directive next to the directive** keeps its own blank lines; the directive gets its blank line as elsewhere (the placement).
- **A comment on the line of the code's first token**, glued or documenting, is part of that line, so the directive is placed as without it, and none goes between the two, as before (the placement).
- **A switching directive between an `#endif` and a comment** gets a blank line on both sides: the one behind the `#endif` stays, and so does the one above the comment (the answers on an `#endif` and on a comment below).
- **A comment above the directive and another one below it** stays as before: one blank line above each comment (the answers on a comment above and on a comment below).
- **A comment above an `#endif`, with a restoring directive behind it**, belongs to the group the `#endif` closes, so the directive is placed as behind any `#endif` (the answer on an `#endif`).
- **A delimited comment on its own line** is treated as a `//` comment (the answers on a comment).
- **A whole conditional group at the end of the using block, or directly behind the head of a file-scoped namespace,** stays with the block or with the code behind the head, as decided before, and the directives between the group and the block, or between the group and the code, stay with it: a restoring directive is placed like an `#endif`, which gets no blank line there either (the placement, and the answer on an `#endif`).
- **Below a comment behind the head of a file-scoped namespace**, nothing changes: the comment and what follows it stay with the code behind (the answer on a comment above).

## Alternatives considered

- **A blank line behind every directive** — rejected: it cuts a `disable` off from the member it is about.
- **A blank line in front of every directive** — rejected: it cuts a `restore` off from the member it ends.
- **The gap left as written** — rejected: two members would stay glued together next to a directive only.
- **`#nullable enable` counted as restoring behind an earlier `#nullable disable`** — rejected: the layout of a gap would depend on a directive elsewhere in the file.
- **`#warning` with the code above** — rejected: the message is about the code below it.
- **Only the blank line in front of a switching directive with a comment or an `#if` below it** — rejected: it would replace the earlier answer that the comment gets its blank line.
- **A restoring directive behind an `#endif` separated from it, with or without a blank line behind the directive as well** — rejected: the directive ends what stands above it, as the `#endif` does.
- **A blank line behind a restoring directive also below a comment** — rejected: it would cut a documentation comment off from its member.
