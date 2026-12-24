# The Playground shows how the cognitive complexity is counted

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | PLAY-016, PLAY-017, PLAY-018, PLAY-019, PLAY-020, PLAY-021, PLAY-022, PLAY-023, PLAY-024, PLAY-025 (added) |

## What

The Playground gets a checkbox "Show cognitive complexity" (PLAY-016). While it is ticked, the output pane shows notes in a margin to the left of the code (PLAY-017): each structure that RH2009 counts, with its increment and its nesting level (PLAY-018), and the total of each member that RH2009 judges (PLAY-019), which also says when the total is above the default limit and whether RH2009 reports it (PLAY-020). Code that RH2009 does not judge has no notes (PLAY-021).

The totals are RH2009's own for code that uses only .NET types and types it declares itself (PLAY-022). The page downloads the .NET type information when the checkbox is first ticked (PLAY-023), and says when an unknown type can make a total too low (PLAY-024). These lines stand below the button (PLAY-025).

Two non-goals of the Playground spec are narrowed. The page still runs no analyzer, but it is no longer the formatter alone; and it builds a compilation, though not for its highlighting, which stays syntactic.

## Why

RH2009 reports one number for a member. The user cannot see which structures it comes from, or why code in a lambda or a nested structure costs more. `documentation/cognitive-complexity.md` explains the counting with examples; the Playground now shows it for the user's own code.

## Visible output changes

All changes are on the Playground page and in one paragraph of `documentation/cognitive-complexity.md`, which names the checkbox. With the checkbox unticked, the page shows nothing new but the checkbox. The formatter, the analyzers, the code fixes, the rule pages, and `reihitsu-format` do not change.

### 1. The checkbox and the margin

Input: this code, the checkbox ticked, and "Format" pressed.

```csharp
using System.Collections.Generic;

class C
{
    private readonly int _step = 2;

    int Sum(List<int> values, bool strict)
    {
        var total = 0;

        foreach (var value in values)
        {
            if (value > 0 && strict)
            {
                total += value;
            }
            else
            {
                total += value > 9 ? 1 : _step;
            }
        }

        values.ForEach(value =>
                       {
                           if (value > 0)
                           {
                               total--;
                           }
                       });

        return total;
    }
}
```

Before: the output pane shows the formatted code; the page has no checkbox and shows nothing about complexity.

After: a checkbox "Show cognitive complexity" stands next to the "Format" button, unticked whenever the page loads. While it is ticked, the output pane shows these notes to the left of the code, and no note on the other lines:

```text
_step: total 0           |     private readonly int _step = 2;
Sum: total 10            |     int Sum(List<int> values, bool strict)
+1 foreach               |         foreach (var value in values)
+2 if (nesting 1), +1 && |             if (value > 0 && strict)
+1 else                  |             else
+3 ?: (nesting 2)        |                 total += value > 9 ? 1 : _step;
+2 if (nesting 1)        |                            if (value > 0)
```

Ticking and unticking takes effect at once. The notes belong to the code the output shows, so editing the input does not change them. Copying the output gives only the code.

### 2. The text of the notes

Before: nothing. After, the complete list:

| Structure | Note |
|---|---|
| `if`, `switch`, `for`, `foreach`, `while`, `do`, `catch`, `?:`, not nested | `+1 if` |
| the same, nested in two others | `+3 if (nesting 2)` |
| `else if`; `else`; a `?:` that continues a chain | `+1 else if`; `+1 else`; `+1 ?:` |
| `a && b \|\| c`, two sequences | `+1 &&, +1 \|\|` |
| `x is 1 or 2` | `+1 or` |
| `goto`, in each form | `+1 goto` |
| a method that calls itself | `+1 recursion`, on the line of its first such call |
| a lambda or an anonymous method | no note; the code inside it shows its nesting level |
| the member's total, on the line of its name | `Sum: total 10`; without a name, its keyword or operator: `get: total 3`, `this: total 1`, `+: total 3` |

### 3. Which members show a total

Before: nothing. After, the complete list:

| Member | Note |
|---|---|
| a method or a local function with points | `Sum: total 10` |
| a method or a local function without points | `Add: total 0` |
| a field, property, or event with an initializer without points, `int _step = 2;` | `_step: total 0` |
| a field, property, or event whose initializer has points | `Factorial: total 5` |
| a field without initializer, an abstract method, `{ get; set; }` | nothing |

### 4. A total above the limit

Before: nothing. After, the complete list:

| Member | Note |
|---|---|
| total 15, nested | `Score: total 15` |
| total 16, nested | `Score: total 16, above the limit of 15`, in red |
| total 17, nothing nested | `Validate: total 17, not reported: nothing is nested` |

### 5. Unknown types

Input: the output shows this code; `Order` is declared nowhere in it.

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    bool Simple(bool first, bool second)
    {
        return first & second;
    }

    bool Framework(List<int> values, bool strict)
    {
        return values.Any() & strict;
    }

    bool Package(Order order, bool strict)
    {
        return order.IsPaid & strict;
    }

    int Own(int depth)
    {
        return Own(depth - 1);
    }

    int OwnFramework(List<int> values)
    {
        return OwnFramework(values.Skip(1).ToList());
    }
}
```

Before: nothing.

After: `Package: total 0`, although RH2009 counts 1 in a project that has `Order`, and a total of 1 for each other member, as in a project. Below the "Format" button stands the line:

```text
Some types in this code are unknown here, so a total can be lower than the one RH2009 computes in your project.
```

The line is shown only when an unknown type can change a total. Code that only uses one, such as `return order.Lines;`, does not show it.

### 6. When there is nothing to show

The checkbox is ticked in every row. The rows are complete.

| Case | Before | After |
|---|---|---|
| The input has syntax errors | message box | message box as before, no notes |
| The input holds unsupported syntax, or code hidden in another build | message box | message box as before, notes on the unchanged code |
| The input is marked as generated | message box | message box as before, no notes |
| A type or member marked `[GeneratedCode]` | nothing | no notes on it |
| No member of the code is scored | nothing | below the button: `This code has no member that RH2009 scores.` |
| The .NET types are still downloading | nothing | below the button: `Loading .NET type information…`; the notes appear when it is done; the page stays usable |
| That download fails | nothing | below the button: `The .NET type information could not be loaded, so the complexity is not shown.`; ticking the checkbox again retries |

## Decisions

The maintainer decided the visible outputs above, in answer to this change's output questions:

### The notes stand in the output pane, behind a checkbox

The points stand on the code they come from, as in the scoring guide's examples, and cannot belong to another text than the one shown. Visitors who only format see the page as before.

### A note names its structure, and a total its member

A line can hold several structures and several members, and only their names tell which points are whose.

### A lambda has no note

It scores nothing itself, and the nesting level of the code inside it already shows its cost.

### A total of 0 is shown

It says that the member was scored; the page's own example would otherwise show nothing.

### The page knows all types of the .NET base class library

Without them the totals would differ from RH2009's for ordinary code. They add about 2.9 MB, compressed, to a page of 12.6 MB, and are downloaded only when the checkbox is first ticked. "All" means the reference assemblies of the base class library; ASP.NET Core and Windows desktop types are as unknown as those of a package.

### The line about unknown types is shown only when one can change a total

Most pasted code uses some unknown type without any effect.

### A total says what RH2009 reports at the default limit

The number alone does not tell whether the rule objects, and a 17 without a report looks like a mistake.

### Notes appear where RH2009 computes a reliable score

Where they are missing, the page says why.

The author of the change decided the rest:

### The agreement with RH2009 has a condition

The totals are promised to equal RH2009's only for code whose types the page knows. An unconditional promise would be false for `Package` above.

### The spec refers to RH2009 for what counts

The Playground spec states what the page shows; the counting stays specified in RH2009 alone, so the two cannot drift apart.

## Alternatives considered

- **A table of the structures below the panes, always visible** — rejected: the user would count lines in panes that have no line numbers.
- **A page of its own with its own input** — rejected: it separates the notes from the formatted code.
- **Only the increment as the note's text** — rejected: on a line with several structures it does not say which one costs what.
- **A note `+0` at every lambda** — rejected: it hides the notes that carry points.
- **Only the core .NET types, or none** — rejected: `values.Any() & strict` would not be counted, and without any types not even `&` on two `bool` parameters or a plain self-call.
- **The line about unknown types whenever the code uses one** — rejected: it would nearly always be there.
- **Notes without type information when the download fails** — rejected: they would show totals that RH2009 does not compute.
