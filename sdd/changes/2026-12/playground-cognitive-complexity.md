# The Playground shows how the cognitive complexity is counted

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | PLAY-016, PLAY-017, PLAY-018, PLAY-019, PLAY-020, PLAY-021, PLAY-022, PLAY-023, PLAY-024, PLAY-025 (added) |

## What

The Playground gets a checkbox "Show cognitive complexity" (PLAY-016). While it is ticked, the output pane shows notes in a margin to the left of the code (PLAY-017): each structure that RH2009 counts, with its increment and its nesting level (PLAY-018), and the total of each member that RH2009 judges (PLAY-019), which also says when the total is above the default limit and whether RH2009 reports it (PLAY-020). Code has notes exactly where RH2009 judges it (PLAY-021).

The totals are those RH2009 computes for the code alone, compiled against the .NET types with the implicit usings of a console project (PLAY-022). The page downloads the .NET type information when the checkbox is first ticked (PLAY-023), and says that a total can differ when the code uses an unknown name and the compiler cannot resolve an operator or call that the count depends on, with five exceptions, among them operators that look like enum flags (PLAY-024). These lines stand below the button (PLAY-025).

Two non-goals of the Playground spec are narrowed. The page still shows no analyzer's diagnostics, but it is no longer the formatter alone; and it builds a compilation, though not for its highlighting, which stays syntactic.

## Why

RH2009 reports one number for a member. The user cannot see which structures it comes from, or why code in a lambda or a nested structure costs more. `documentation/cognitive-complexity.md` explains the counting with examples; the Playground now shows it for the user's own code.

## Visible output changes

All changes are on the Playground page and in one paragraph of `documentation/cognitive-complexity.md`, which names the checkbox and the limits of the page's type knowledge. With the checkbox unticked, the page shows nothing new but the checkbox. The formatter, the analyzers, the code fixes, the rule pages, and `reihitsu-format` do not change.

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

The margin, on a pane of 570 pixels. Before: there is no margin, and the code starts at the left edge. After, the complete list:

| Case | After |
|---|---|
| A note that fits into 40 % of the pane, `+1 if` | shown in full; the margin is only as wide as its longest line of notes |
| A longer note, `Validate: total 17, not reported: nothing is nested`, about 430 pixels | cut off with `…`; shown in full when it is pointed at, tapped, or reached with the arrow keys |
| The user scrolls the output to the right | the margin stays in place, and only the code scrolls |
| No line has a note | no margin; the code starts at the left edge |

The blocks in this document give every note in full.

The keyboard, with the checkbox ticked. Before: Tab goes from the input to the output pane and then to the "Format" button. After, for the code above:

| The user presses | After |
|---|---|
| Tab in the input | the output pane has the focus, as before |
| Tab again | the margin has the focus, with `_step: total 0` as the current line; the current line is marked and shown in full |
| the down or up arrow key in the margin | the next or previous line of notes is the current one, scrolled into view; nothing changes at the last or first one |
| Tab or Shift+Tab back to the margin, after leaving it | the line that was current is still the current one |
| a click or tap on a line of notes, then an arrow key | the clicked line is the current one, and the arrow key goes on from it |
| "Format", or the checkbox unticked and ticked again, then Tab to the margin | the first line of notes is the current one |
| Tab in the margin | the "Format" button has the focus: 3 presses from the input, however many lines have notes |
| Tab, when no line has a note or the checkbox is unticked | there is no margin to stop at: 2 presses from the input to "Format" |

When the margin gets the focus, a screen reader says its name, `Cognitive complexity`, together with the current line of notes, `_step: total 0`.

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

A note stands on the line of the operator or word it is for, and notes on one line follow the order of these positions. In wrapped code, before: nothing; after:

```text
+1 if               |         if (first > 0
+1 &&               |             && second > 0
+1 ||               |             || third > 0)
+1 ?:               |                    ? 1
+1 switch           |                      .Kind(true, false) switch
+1 recursion        |                      .Depth(start + 1);
+1 recursion, +1 ?: |         return Fib(n - 1) > 0 ? 1 : 0;
```

### 3. Which members show a total

Before: nothing. After, the complete list:

| Member | Note |
|---|---|
| a method or a local function with points | `Sum: total 10` |
| a method or a local function without points | `Add: total 0` |
| a field, property, or event with an initializer without points, `int _step = 2;` | `_step: total 0` |
| a field, property, or event whose initializer has points | `Factorial: total 5` |
| a field without initializer, an abstract method, `{ get; set; }` | nothing |

The names that are more than one word of the code. Before: nothing. After:

| Member | Note |
|---|---|
| finalizer `~C()` | `~C: total 0` |
| `implicit operator int(C value)` | `operator int: total 0` |
| `explicit operator checked byte(C value)` | `operator checked byte: total 0` |
| `operator checked +`, next to `operator +` | `checked +: total 0` |
| `int I.Get()`; `int I<int>.Get()` | `I.Get: total 0`; `I<int>.Get: total 0` |
| `int I<int>.Count => 0;` | `I<int>.Count: total 0` |
| `int I<int>.this[int index] => index;` | `I<int>.this: total 0` |
| `static C IAdd<C>.operator +(C left, C right)` | `IAdd<C>.+: total 0` |
| `int @default()` | `@default: total 0` |
| `TItem Same<TItem>(TItem item)` | `Same: total 0`, without its type parameters |

### 4. A total above the limit

Before: nothing. After, the complete list:

| Member | Note |
|---|---|
| total 15, nested | `Score: total 15` |
| total 16, nested | `Score: total 16, above the limit of 15`, in red |
| total 17, nothing nested | `Validate: total 17, not reported: nothing is nested` |
| total 17, points such as `&&` inside an `if`, but no nested structure | `Mark: total 17, not reported: nothing is nested` |
| total 17, structures nested only in a lambda or an anonymous method | `Load: total 17, not reported: only lambdas nest` |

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
Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.
```

`using` directives that the implicit usings of a .NET console project cover may be missing from the code: without its two directives, `Framework` still shows 1. The namespaces are, completely: `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Threading`, `System.Threading.Tasks`.

The line is shown when the code uses an unknown name and the compiler cannot resolve a `&`, `|`, or `^`, or a call by the member's own name; in doubt, it is shown. It is not shown for an operand that cannot be a `bool`, for operators that look like a test of enum flags, for a result compared with a number, for a recursion that counts already, and for a call on `base`. Before: nothing. After; the rows show both sides of each boundary and are not complete:

| Code; `Order` is not declared | Line |
|---|---|
| `return order.IsPaid & strict;` | shown |
| `return IsPaid & strict;` in a class whose base class is not declared | shown |
| `return values.IsSorted() & strict;` with an extension method that is not declared | shown |
| `return order.Find(1);` in `Find`; `Visit(order.Next);` in `Visit(Order order)` | shown |
| `return (a & b) & order.IsPaid & (c & d);`, which shows 2 where RH2009 counts 1 in the project | shown |
| `return timer.Enabled & strict;` with `using System.Timers;`, where the implicit usings make `Timer` ambiguous; the total is 0 | shown |
| `return strict & Settings.Enabled;` with `bool strict`; `Settings` is not declared | shown |
| `return order.IsPaid & order.IsOpen;` | shown |
| `return (order.Kind & Kind.A) == Kind.A;`; `Kind` is not declared, here and below | shown |
| `return (kind & Kind.A) != 0 & strict;` with `Kind kind`, where RH2009 counts the second `&` in the project | shown |
| `return (order.Get(strict & order.IsPaid) & order.Mask) != 0;` with `bool strict`, where RH2009 counts the first `&` in the project | shown |
| `return (a & b) & order.IsPaid;`, which is 1 either way | shown |
| `return Text("a");` in `Text(int value)`: a wrong argument, and an unknown type elsewhere in the code | shown |
| `return _order.Load(id, true);` in `Load(int id)`, which has one parameter; `_order` is of the type `Order` | shown |
| `_order.Load(id);` in `Load(int id)`; `base.Child.Open(id);` in `Open(int id)` of a class whose base class is not declared | shown |
| `child.Mark(strict);` in `Mark(bool strict)`, where `child` comes from a collection whose base class `Collection<Node>` lacks its `using` directive | shown |
| `return own & order.IsPaid;` with a type parameter `T own`; `return date & order.Date;` with `DateTime date` | shown |
| `return (kind & global::Kind.A) == global::Kind.A;` with `Kind kind`: two names for one undeclared type | shown |
| `return (kind & Kind.A) != 0;` with `Kind kind` | not shown |
| `return (kind & Kind.A) == Kind.A;` with `Kind kind`, also when a property `Kind Kind` stands in place of `kind` | not shown |
| `return Kind.A \| Kind.B;`; `return kind & ~Kind.A;` with `Kind kind` | not shown |
| `return Settings.Enabled & Settings.Visible;`, which cannot be told from enum flags, although RH2009 counts 1 where both are a `bool` | not shown |
| `return order.Lines;` | not shown |
| `return (order.Flags & 4) != 0;`; `return mask & order.Flags;` with `int mask` | not shown |
| `return Find(id - 1) + _order.Find(id);` in `Find(int id)`, whose point is already given | not shown |
| `base.OnLoad(e);` in `OnLoad(EventArgs e)` of a class whose base class is not declared | not shown |
| `return _order.Find(id);` in the explicit implementation `int IOrders.Find(int id)`, which no call reaches by its name | not shown |
| `var value = null; value.Refresh; return value & strict;`: an error marks `value.Refresh`, although the mistake is in the code itself | shown |
| `var value = null; value.Refresh(); return value & strict;`: the error is where `value` is declared, and no name is unknown | not shown |
| `return Text("a");` in `Text(int value)`: a wrong argument, and no unknown type anywhere in the code | not shown |
| `_isOn ??= name => Settings.Enabled & strict;` with `Func<string, bool> _isOn` and `Settings` not declared: the compiler rejects the lambda as a whole and reports nothing for `Settings`; the total is 0, and RH2009 counts 1 in the project | not shown |
| `return Get("a");` in `Get(object value)` of a `partial` type whose other part, in another file, holds `Get(string value)` | not shown |

### 6. When there is nothing to show

The checkbox is ticked in every row. The rows are complete.

| Case | Before | After |
|---|---|---|
| The input has syntax errors | message box | message box only, no notes; also while the .NET types are downloading or after that failed |
| The input holds unsupported syntax, or code hidden in another build | message box | message box as before, notes on the unchanged code |
| The input is marked as generated | message box | message box only, no notes; also while the .NET types are downloading or after that failed |
| A type with one part, a method, a property, or a field marked `[GeneratedCode]`; RH2009 does not judge it | nothing | no notes on it |
| A type with several parts, or a local function, marked `[GeneratedCode]`; RH2009 judges it all the same | nothing | its notes |
| No member of the code could be scored | nothing | below the button: `This code has no member that RH2009 scores.`, and nothing about the download |
| Every member is marked `[GeneratedCode]` | nothing | below the button: the line about the download; once that is done, `This code has no member that RH2009 scores.` |
| The .NET types are still downloading | nothing | below the button: `Loading .NET type information…`; the line stays until the notes appear; the page stays usable during the download, not during the first count behind it |
| That download fails | nothing | below the button: `The .NET type information could not be loaded, so the complexity is not shown.`; ticking the checkbox again retries |
| The message box and one of these lines are both shown | message box | the message box, and the line below it |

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

### The implicit usings of a console project count as present

Most projects have them, so pasted code often lacks these directives. A name they make ambiguous is unknown; that is far rarer than a missing directive, and the line about unknown types says that the number is uncertain.

### A note stands at the operator or word it is for

So in wrapped code the point is next to what it counts, and notes on one line follow the same order.

### The margin takes at most 40 % of the pane and stays in place

The notes exist to stand next to their code; a margin as wide as the longest note would push all code out of the pane for one long name. A cut note can be read in full with a mouse, a touch screen, or a keyboard.

### A total names its member as the code does

A finalizer differs from a constructor, and an explicit implementation from the method next to it. Type parameters add length and tell nothing apart that the line does not.

### The line about unknown types follows a simple rule, and is shown in doubt

Most pasted code uses some unknown type without any effect, so an unknown type alone does not show the line. It appears when the compiler also cannot resolve a `&`, `|`, `^`, or a call by the member's own name. Five exceptions stay: an operand that cannot be a `bool`, enum flags, a result compared with a number, a recursion that counts already, and a call on `base`, which never reaches the method itself and is common in overrides. The price is a line where no declaration would change the total, as for `(a & b) & order.IsPaid`; an unneeded warning does little harm, while a wrong total without one misleads. This replaces an earlier answer of this change, the line exactly when an unknown name can change a total: that needed a model of what the compiler would do with declarations the page does not have, and the model was wrong for one shape after the other.

That the line is missing does not promise an equal total (*Operators that look like enum flags show no line*). The line says that a total can differ, not that it can be lower, because an unknown type can also split one sequence of `&` into two.

### Operators that look like enum flags show no line

`(kind & Kind.A) != 0` with an enum from another file is common, and a `&` on an enum never counts. An operator whose operands are both values of the same undeclared type — written as a variable of that type or as `Type.Member` —, or whose result is compared with a number, is therefore taken as one on enum flags. An operator that is itself an operand of the compared one belongs to the same test; one in the argument of a call or in a lambda there does not, because its own result is not compared. The price is a missing line for a class that acts as a `bool`, or that has static `bool` members.

### The margin is one stop for the Tab key

Only the arrow keys go through the notes, so the way from the input to "Format" stays short: a code of 700 lines can have more than 80 lines with notes.

### The current line of notes stays until the notes are shown anew

A user who leaves the margin and comes back goes on where they stopped, and an arrow key goes on from the line the user clicked or tapped. After "Format", or when the checkbox is ticked again, the margin is a new one and starts at its first line.

### A screen reader says the margin's name

A note such as `+1 if` alone does not tell what it is about, so the margin is named `Cognitive complexity`.

### A total says what RH2009 reports at the default limit

The number alone does not tell whether the rule objects, and a 17 without a report looks like a mistake. "Nothing is nested" would contradict a nesting level shown at the code in a lambda, so that case has a text of its own.

### Notes appear where RH2009 computes a reliable score

Where they are missing, the page says why. The page therefore follows RH2009 also for `[GeneratedCode]`: it has notes on marked code that RH2009 judges.

### One explanation at a time, the message box first

A line about the download is of no use where no notes would follow it, and the message about the unchanged input matters most. The loading line stays until the notes are there, because the first count takes a moment too.

The author of the change decided the rest:

### What the compiler reports is taken as reported

The exceptions of the line about unknown types go by the type the compiler reports for an operand and by how the code is written, and an operator or call it resolves is taken as resolved. A missing declaration can make the compiler choose another overload; the page cannot see that, so the line is missing there. Only the built-in types and known enums count as operands that cannot be a `bool`: a class or a struct can have a conversion to `bool`, and the compiler reports a type parameter also where it could not infer a type argument.

Three limits follow from the same reading:

- A name is unknown only where an error of the compiler marks it. Where the compiler rejects an expression only as a whole, as a lambda on the right side of `??=`, it reports nothing for the names inside. If no other name of the code is unknown, a total can then be wrong without the line. The other way round, the page does not ask whose mistake the error is, so a mistake in the code itself, such as an override with other parameters than the base method, can show the line without need.
- An explicit interface implementation has no name by which a call reaches it, so no call in it can be a recursion.
- An undeclared type goes by its name, as reported or written. Two names for one type, as with `global::` or an alias, show the line; an unneeded line does little harm.

### The agreement with RH2009 has a condition

The totals are RH2009's for the code compiled on its own. An unconditional promise that they equal those in the user's project would be false for `Package` above, for the other part of a partial type, and for code that depends on the project's preprocessor symbols or global usings.

### The spec refers to RH2009 for what counts

The Playground spec states what the page shows; which members are judged, the counting, the default limit, and the condition for a report stay decided by RH2009 alone, so the two cannot drift apart.

## Alternatives considered

- **A table of the structures below the panes, always visible** — rejected: the user would count lines in panes that have no line numbers.
- **A page of its own with its own input** — rejected: it separates the notes from the formatted code.
- **Only the increment as the note's text** — rejected: on a line with several structures it does not say which one costs what.
- **A note `+0` at every lambda** — rejected: it hides the notes that carry points.
- **Only the core .NET types, or none** — rejected: `values.Any() & strict` would not be counted, and without any types not even `&` on two `bool` parameters or a plain self-call.
- **The line about unknown types whenever the code uses one** — rejected: it would nearly always be there.
- **The line about unknown types exactly when a declaration of an unknown name can change a total** — rejected: the page would have to predict what the compiler makes of declarations it does not have, about 1000 lines that still missed cases with a wrong total.
- **The line about unknown types also for enum flags** — rejected: it would show for a common test whose total never differs.
- **Every line of notes as a stop for the Tab key** — rejected: 87 presses in a code of 700 lines before "Format" is reached.
- **The first line of notes as the current one at every return to the margin** — rejected: the user would lose their place in a long code.
- **Notes without type information when the download fails** — rejected: they would show totals that RH2009 does not compute.
- **A note where the structure starts, or all notes of a wrapped condition on its first line** — rejected: the point would stand lines away from its operator.
- **A margin as wide as the longest note, which scrolls with the code** — rejected: one long name would hide the code, and scrolling to it would hide the notes.
- **No implicit usings** — rejected: `values.Any() & strict` in code pasted without its directives would show 0.
- **No notes on any code marked `[GeneratedCode]`** — rejected: the page would hide a number that RH2009 computes and can report.
