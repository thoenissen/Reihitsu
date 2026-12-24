Role: spec author
Commit: 1c4c51c
Verdict: shape question

No spec, change doc, or documentation is written yet: question 1 decides which element the requirements describe, question 5 whether its totals can match RH2009. Questions 2 to 8 are the neighbours, so the maintainer is asked once. No intended fix or suspected cause was handed to me.

## Changed requirements

_None yet._ The full draft adds requirements to `sdd/specs/playground/playground.md` (next free ID PLAY-016) and a change doc.

## Examples for the tests

_None yet._

## Examples checked

Facts for the questions, established outside the repository by calling the RH2009 counting (`CognitiveComplexityWalker.Compute`) on fixtures with three sets of known types: none, `System.Runtime.dll` alone, and all 176 assemblies of the .NET 11 reference pack.

- Question 1's code — `scripts/compile-fixture.sh`: compiles; `scripts/format.sh`: unchanged except for the final line break; `Sum` counts 10 with every set.
- Question 5's code — totals none / core / all: `Simple` 0/1/1, `Framework` 0/0/1, `Package` 0/0/0, `Own` 0/1/1, `OwnFramework` 0/0/1. It compiles except for CS0246 on `Order`, which is intended.
- The counting asks the compiler for types in two places: whether `&`, `|`, `^` is the operator of `bool`, and which method a call binds to (recursion). Without types both go uncounted. A plain self-call `Own(depth - 1)` is already missed when no types are known.
- Sizes, gzip: the published page (`dotnet publish -c Release`, all `.gz` files) 12.6 MB; the 176 reference assemblies 2.9 MB; `System.Runtime.dll` 0.3 MB; `Reihitsu.Analyzer.dll` 0.2 MB. Not tried: loading the reference assemblies in a browser.
- The totals 16 and 17 in question 3 are *Worked examples* 1 and 3 of `documentation/cognitive-complexity.md`; I did not recount them.

## Output questions

Every question is about the Playground page. Questions 2 to 8 are written for answer 1A; with 1B or 1C their texts and cases apply to the table's cells instead of the margin.

**1 · Playground · where and how the complexity is shown**

Input: this code is in the input pane, and the user presses "Format".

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

Before (`main`): the output pane shows the formatted code; the page shows nothing about complexity.

After, A (recommended): a checkbox "Show cognitive complexity" stands next to the "Format" button, unticked whenever the page loads. While it is ticked, the "Formatted output" pane shows a margin to the left of the code, with the notes on the lines they belong to. Excerpt:

```text
Sum: total 10              |     int Sum(List<int> values, bool strict)
                           |     {
                           |         var total = 0;
                           |
+1 foreach                 |         foreach (var value in values)
                           |         {
+2 if (nesting 1), +1 &&   |             if (value > 0 && strict)
                           |             {
                           |                 total += value;
                           |             }
+1 else                    |             else
                           |             {
+3 ?: (nesting 2)          |                 total += value > 9 ? 1 : _step;
                           |             }
                           |         }
                           |
                           |         values.ForEach(value =>
                           |                        {
+2 if (nesting 1)          |                            if (value > 0)
```

Ticking or unticking takes effect at once, without "Format". The notes always belong to the code the output pane shows, so editing the input does not change them; the next "Format" does. Selecting and copying the output still gives only the code.

After, B: a section "Cognitive complexity" below the button, always visible, renewed by "Format". It has one table per member, whose line numbers count the lines of the formatted output; the panes stay as they are and show no line numbers:

```text
Sum: total 10
Line   Structure   Increment   Nesting
11     foreach     +1          0
13     if          +2          1
13     &&          +1
17     else        +1
19     ?:          +3          2
25     if          +2          1
```

After, C: a page of its own, "Cognitive complexity", linked from the header. It has its own input pane, a "Show" button, and the table of B on the right, for the code as typed; the formatting page stays as it is.

Why A: the points stand on the code they come from, as in the scoring guide's examples, and can never belong to another text than the one shown; a table makes the user count lines in panes that have no line numbers.

**2 · Playground · the text of the notes**

One note per counted structure, on the line where it starts; notes on one line are in source order, separated by a comma. The rows are complete.

| Structure | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `if`, `switch`, `for`, `foreach`, `while`, `do`, `catch`, `?:`, not nested | nothing | `+1 if` | `+1` |
| the same, nested in two others | nothing | `+3 if (nesting 2)` | `+3 (nesting 2)` |
| `else if`; `else`; a `?:` that continues a chain | nothing | `+1 else if`; `+1 else`; `+1 ?:` | `+1` |
| `a && b \|\| c`, two sequences | nothing | `+1 &&, +1 \|\|` | `+1, +1` |
| `x is 1 or 2` | nothing | `+1 or` | `+1` |
| `goto`, in each form | nothing | `+1 goto` | `+1` |
| a method that calls itself | nothing | `+1 recursion`, on the line of its first such call | `+1`, on that line |
| the member's total, on the line of its name | nothing | `Sum: total 10`; for a member without a name its keyword or operator: `get: total 3`, `this: total 1`, `+: total 3` | `total 10` |

Why A: a line can hold several structures and several members, and only their names tell which points are whose.

**3 · Playground · the line of a lambda**

A lambda scores nothing but makes the code inside it cost more. Input: `values.ForEach(value => { if (value > 0) { total--; } });`

Before (`main`): nothing.

After, A (recommended): no note for the lambda; the `if` in it shows `+2 if (nesting 1)`.

After, B: the lambda's line also shows `+0 lambda (nests)`, as does every other lambda or anonymous method, also one with nothing to count in it, such as `x => x.Name`.

Why A: the nesting level at the `if` already shows the cost, and a note on every short lambda hides the notes that carry points.

**4 · Playground · which members show a total**

| Member | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| a method with points | nothing | `Sum: total 10` | `Sum: total 10` |
| a method without points | nothing | `Add: total 0` | nothing |
| a field, property, or event with an initializer without points, `int _step = 2;` | nothing | `_step: total 0` | nothing |
| a field, property, or event whose initializer has points | nothing | `Factorial: total 5` | `Factorial: total 5` |
| a field without initializer, an abstract method, `{ get; set; }` | nothing | nothing | nothing |

A local function shows a total of its own in both options, like a method. The rows are complete.

Why A: a total of 0 says that the member was scored, and the page's own example, `Add`, would otherwise show nothing at all.

**5 · Playground · which types the count knows**

RH2009 needs the types of the code for two things: `&`, `|`, `^` count only on `bool`, and a call counts as recursion only when it reaches the method itself. The page knows no types today.

```csharp
bool Simple(bool a, bool b) => a & b;

bool Framework(List<int> values, bool strict) => values.Any() & strict;

bool Package(Order order, bool strict) => order.IsPaid & strict;

int Own(int depth) => Own(depth - 1);

int OwnFramework(List<int> values) => OwnFramework(values.Skip(1).ToList());
```

`Order` is a type the pasted code does not declare, such as one from a NuGet package or another file.

| Member | Total by RH2009 in a project | Before (`main`) | After, A (recommended): all .NET types | After, B: core .NET types only | After, C: no types |
|---|---|---|---|---|---|
| `Simple` | 1 | nothing | 1 | 1 | 0 |
| `Framework` | 1 | nothing | 1 | 0 | 0 |
| `Package` | 1 | nothing | 0 | 0 | 0 |
| `Own` | 1 | nothing | 1 | 1 | 0 |
| `OwnFramework` | 1 | nothing | 1 | 0 | 0 |
| Extra download (the page is 12.6 MB today) | | | about 2.9 MB, only when the box is first ticked | about 0.3 MB, only when the box is first ticked | none |

Every other structure counts the same in A, B, and C. Each option also adds about 0.2 MB to the page itself, for the counting code.

Why A: it is the only option whose totals equal RH2009's for code that uses nothing but .NET, and a visitor who only formats downloads none of the types.

**6 · Playground · a total that can be too low**

Input: `Package` of question 5. The total shows 0, while RH2009 counts 1 in the project that has `Order`.

Before (`main`): nothing.

After, A (recommended): below the "Format" button, while the box is ticked:

```text
Some types in this code are unknown here, so a total can be lower than the one RH2009 computes in your project.
```

It is shown only when an unknown type can change a total: at a `&`, `|`, or `^` with an operand of unknown type, or at a call by the member's own name that cannot be resolved. `int Count(Order order) => order.Lines;` uses an unknown type too, but shows no line.

After, B: the same line whenever the code uses any unknown type, so also for `Count`.

After, C: no line in either case.

Why A: the user learns that a number is uncertain exactly when it is; most pasted code uses some unknown type without any effect on the totals.

**7 · Playground · whether the total says what RH2009 reports**

The Playground reads no `reihitsu.json`, so the limit is the default, 15. The rows are complete.

| Member | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| total 15, nested | nothing | `Score: total 15` | `Score: total 15` |
| total 16, nested | nothing | `Score: total 16, above the limit of 15`, in red | `Score: total 16` |
| total 17, nothing nested, so RH2009 never reports it | nothing | `Validate: total 17, not reported: nothing is nested` | `Validate: total 17` |

Why A: the number alone does not tell whether the rule objects, and a 17 without a report looks like a mistake.

**8 · Playground · when there is nothing to show**

The box is ticked in every row. The rows are complete.

| Case | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| The input has syntax errors | message box | message box as today, no notes | message box as today, notes for the code as far as it can be read |
| The input holds unsupported syntax, or code hidden in another build; the output is the input unchanged | message box | message box as today, notes on the unchanged code | message box as today, no notes |
| The input is marked as generated; RH2009 never analyzes such code | message box | message box as today, no notes | message box as today, notes on the unchanged code |
| A type or member marked `[GeneratedCode]`; RH2009 never analyzes it either | nothing | no notes on it | notes on it |
| No member of the code is scored, such as an empty class or an interface | nothing | below the button: `This code has no member that RH2009 scores.` | nothing |
| The types of question 5 are still downloading | nothing | below the button: `Loading .NET type information…`; the notes appear when it is done; the page stays usable | the notes appear when it is done, without a text |
| That download fails | nothing | below the button: `The .NET type information could not be loaded, so the complexity is not shown.`; ticking the box again retries | notes without type information, with the line of question 6 |

The last two rows do not apply with answer 5C. Rows can be answered one by one, such as `8A, generated: B`.

Why A: notes appear exactly where RH2009 would compute a reliable score, and where they are missing the page says why.

## Internal choices

- A change doc is required: the page gains an element, and two non-goals of the Playground spec no longer hold as written — "The Playground runs only the formatter" and "The Playground builds no compilation". I will narrow both, keeping highlighting syntactic. Alternative: none.
- The requirements go into `playground.md` with the prefix PLAY. Alternative: a second Playground spec; rejected, because it is one page.
- The Playground spec references the RH2009 requirements for what counts and never restates them; the RH2009 spec gains no requirement.
- Which code counts when it holds `#if` or top-level statements is not asked: the page defines no preprocessor symbols (PLAY-005), and RH2009 judges no top-level statements (its non-goal).
- The heading and the introductory text of the page stay unchanged, and `documentation/cognitive-complexity.md` gains one sentence naming the visualizer. The rule page is left alone, since what is reported does not change.
- The issue's goal "the totals match the RH2009 diagnostics for the same code" holds only for code whose types the page knows; the requirement will state that condition. Alternative: an unconditional promise, which the `Package` case disproves.

## Follow-up candidates

_None._
