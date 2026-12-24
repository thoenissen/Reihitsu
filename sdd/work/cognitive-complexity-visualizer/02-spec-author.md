Role: spec author
Commit: 111f00d
Verdict: change doc written

The change doc (`sdd/changes/2026-12/playground-cognitive-complexity.md`, Draft), the spec diff, and one paragraph in `documentation/cognitive-complexity.md` are written on the maintainer's answers. Seven cases the answers do not decide are under *Output questions*. The spec holds none of them; each question names the requirement its answer completes. No intended fix or suspected cause was handed to me.

## Changed requirements

- PLAY-016 — A checkbox shows the cognitive complexity — added
- PLAY-017 — The notes stand left of the output's code — added
- PLAY-018 — One note per counted structure names its increment — added
- PLAY-019 — Every scored member shows its total — added
- PLAY-020 — A total above the limit says whether RH2009 reports it — added
- PLAY-021 — Code that RH2009 does not judge has no notes — added
- PLAY-022 — The totals equal those of RH2009 for code that uses only .NET types — added
- PLAY-023 — The .NET types are downloaded when they are first needed — added
- PLAY-024 — A line says that a total can be too low — added
- PLAY-025 — The lines about the complexity stand below the button — added
- Non-goals of the Playground spec: "Analyzer diagnostics" and "Semantic highlighting" narrowed; three added (what counts, setting a limit, the complexity of the input as typed).

The `Code owners` row is unchanged, because the new types do not exist yet; the spec header and `sdd/specs/README.md` need them once they do.

## Examples for the tests

PLAY-016 to PLAY-025, every example. The issue's "a test covers that agreement" is PLAY-022.

## Examples checked

Run outside the repository. `count`: the linked sources of `CognitiveComplexityWalker` and `MemberBodyUtilities`, against the 11.0.1 reference assemblies of `Microsoft.NETCore.App`. `compile`: `scripts/compile-fixture.sh`. `format`: `scripts/format.sh`, one pass over the code as shown; it removed only the final line break, except where stated.

The counts confirm the totals. The placement and text of each note were derived by hand from PLAY-018 and PLAY-019, and add up to the counted totals; no code that shows notes exists yet.

- PLAY-017 `Sum` — count 10, `_step` 0; compiles; format unchanged.
- PLAY-018 `M` — count 15; compiles; the example is the output of `format`, which wrapped the chained `?:`.
- PLAY-019 — counts 0, 2, 1, 0, 1, 0, 1, 1 as shown; compiles; the example is the output of `format`, which removed two blank lines between fields.
- PLAY-020 `Score`, `Limit` — counts 16 and 15, both nested; compiles; format unchanged.
- PLAY-020 `Validate` — count 17, not nested; compiles; the example is the output of `format`, which wrapped the chained `?:`. The class is renamed from `Worked3` to `C` after the check.
- PLAY-021 `[GeneratedCode]` — count 1 for each method, `First` left out by SHARED-DIAG-001; compiles; format unchanged.
- PLAY-021 unsupported syntax — count 1; compiles; `format` skips it as unsupported.
- PLAY-021 without a scored member — no member counted; compiles; format unchanged.
- PLAY-022 — counts 1, 1, 0, 1, 1; format unchanged; parsed only: `types.cs(16,18): error CS0246` on `Order`, intended.
- PLAY-024 `Find` — count 0, checked in a class with other methods; format unchanged; parsed only: CS0246 on `Order`, intended.
- PLAY-024 `Count` — count 0; format unchanged; parsed only: CS0246 on `Order`, intended.
- PLAY-016, PLAY-023, PLAY-025 — page behavior without new code; nothing to run.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, for PLAY-016 to PLAY-025 only, until their tests exist.

## Output questions

Every question is about the Playground page with "Show cognitive complexity" ticked. On `main`, the page shows nothing about complexity, so *Before* is "nothing" everywhere.

**1 · Playground · pasted code without its `using` directives**

A .NET project normally has implicit usings, so a pasted file often lacks `using System.Linq;` and the like. RH2009 counts 1 for this method in such a project.

```csharp
class C
{
    bool Framework(List<int> values, bool strict)
    {
        return values.Any() & strict;
    }
}
```

Before (`main`): nothing.

After, A (recommended): `Framework: total 1`. The page treats the implicit usings of a .NET console project as present: `System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Net.Http`, `System.Threading`, `System.Threading.Tasks`. The list is complete; a type of any other namespace still needs its `using` in the code.

After, B: `Framework: total 0`, with the line that some types are unknown.

Why A: most projects have implicit usings, and `List<int>` is a .NET type the page knows.

(Completes PLAY-022.)

**2 · Playground · the line of a note in wrapped code, and the order of two notes that start at one place**

```csharp
class C
{
    int M(int first, int second, int third)
    {
        if (first > 0
            && second > 0
            || third > 0)
        {
            return 1;
        }

        return 0;
    }

    int Fib(int n)
    {
        return Fib(n - 1) > 0 ? 1 : 0;
    }
}
```

| Line | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `if (first > 0` | nothing | `+1 if` | `+1 if, +1 &&, +1 \|\|` |
| `&& second > 0` | nothing | `+1 &&` | nothing |
| `\|\| third > 0)` | nothing | `+1 \|\|` | nothing |
| `return Fib(n - 1) > 0 ? 1 : 0;` | nothing | `+1 ?:, +1 recursion` | `+1 recursion, +1 ?:` |

`and` and `or` in a wrapped `is` pattern follow the first three rows. The last row can be answered on its own, such as `2A, last row: B`.

Why A: the point stands next to the operator it is for. In the last row, the `?:` contains the call, so it comes first.

(Completes PLAY-018 and PLAY-017.)

**3 · Playground · scrolling sideways, and the width of the margin**

The pane is at most about 570 pixels wide on a large screen. The longest note, `Validate: total 17, not reported: nothing is nested`, takes about 430 of them.

| Case | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| The user scrolls the output to the right | the code scrolls | margin and code scroll together, so the notes leave the view | the margin stays in place, and only the code scrolls |
| A long note | nothing | the margin is as wide as the longest note, and the code starts behind it | the margin takes at most 40 % of the pane; a longer note is cut off with `…` and shown in full when the pointer is on it |
| No line has a note | the code starts at the left edge | the same as before | the same as before |

Why A: every note can be read in full, also without a pointer, and nothing covers the code; the price is that long notes push the code to the right.

(Completes PLAY-017.)

**4 · Playground · the name in the total of four special members**

| Member | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| finalizer `~C()` | nothing | `~C: total 0` | `C: total 0`, like the constructor |
| `implicit operator int(C value)` | nothing | `operator int: total 0` | `operator: total 0` |
| `int I.Get()`, implementing an interface explicitly | nothing | `I.Get: total 0` | `Get: total 0` |
| `int @default()` | nothing | `@default: total 0` | `default: total 0` |

Rows can be answered one by one. Every other member is named as already answered.

Why A: the total names the member as the code next to it does, and tells a finalizer from a constructor.

(Completes PLAY-019.)

**5 · Playground · a total above the limit where only a lambda nests**

RH2009 does not report a member whose structures are nested only in a lambda. Its notes still show a nesting level. The lambda in this method holds six such `if` statements, shortened here; five of them have an `&&`:

```csharp
void Load(List<int> values)
{
    values.ForEach(value =>
                   {
                       if (value > 0 && value < 10)
                       {
                           Console.WriteLine(1);
                       }
                   });
}
```

The `if` statements show `+2 if (nesting 1)`; the total is 17.

Before (`main`): nothing.

After, A (recommended): `Load: total 17, not reported: only lambdas nest`

After, B: `Load: total 17, not reported: nothing is nested`

An anonymous method, `delegate { … }`, counts as a lambda here. With nothing nested at all, the text stays `not reported: nothing is nested`, as already answered.

Why A: "nothing is nested" contradicts the `(nesting 1)` shown a few lines below.

(Completes PLAY-020.)

**6 · Playground · when the line about unknown types appears, and what it says**

`Order` is not declared in the code.

| Code | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| `return order.IsPaid & strict;` | nothing | the line | the line |
| `return (order.Flags & 4) != 0;` — an `&` with a number never counts, whatever `Flags` is | nothing | no line | the line |
| in `Find(int id)`, `return Find(id - 1) + _order.Find(id);` — the first call already gives the one point for recursion | nothing | no line | the line |
| in `Text(int value)`, `return Text("a");` — the call has a wrong argument; no type is unknown | nothing | no line | the line |

The already answered text says that a total can be *lower*. In rare code it can also be higher. This method shows 2, while RH2009 counts 1 in the project, because there all three `&` are one sequence:

```csharp
bool Higher(Order order, bool a, bool b, bool c, bool d)
{
    return (a & b) & order.IsPaid & (c & d);
}
```

- Text, A (recommended): `Some types in this code are unknown here, so a total can differ from the one RH2009 computes in your project.`
- Text, B: `Some types in this code are unknown here, so a total can be lower than the one RH2009 computes in your project.`

The rows and the text can be answered separately, such as `6A, text: B`.

Why A: the line then appears only where a number is uncertain, and what it says is always true.

(Completes PLAY-024; text A also changes the line in PLAY-024 and in the change doc.)

**7 · Playground · two lines at once below the button**

| Case | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|
| The .NET types are downloading, and the input has a syntax error or is marked as generated | message box | message box only | message box and `Loading .NET type information…` |
| The download failed, and the input has a syntax error or is marked as generated | message box | message box only | message box and `The .NET type information could not be loaded, so the complexity is not shown.` |
| The types are downloading or could not be loaded, and the code has no scored member | nothing | only `This code has no member that RH2009 scores.` | only the line about the download |
| The message box and a line are both shown, such as for unsupported syntax with an unknown type | message box | the message box, and the line below it | the line, and the message box below it |

Rows can be answered one by one.

Why A: a line about the download is of no use where no notes would follow it, and the message about the unchanged input matters most.

(Completes PLAY-021, PLAY-023, and PLAY-025.)

## Internal choices

- A structure starts at its first token (PLAY-018), the literal reading of "on the line where it starts": a wrapped `?:` has its note on the line of its condition, not of the `?`; a `switch` expression on the line of the expression before `switch`; recursion on the line where the call's receiver starts. Alternative: the line of `?`, `switch`, or the method's name.
- ".NET types" are the reference assemblies of `Microsoft.NETCore.App`, the 176 files measured for the question; ASP.NET Core and Windows desktop types are unknown, like a package's. Alternative: add those frameworks, for a larger download than the maintainer was told.
- The type information comes from the page's own site (PLAY-023). Alternative: a package server; rejected, because it would tell a third party about the visit.
- The lines below the button are announced to assistive technology politely, and the notes are readable by it (PLAY-025). Nothing on the screen depends on it. Alternative: announce them as an alert.
- Code whose members are all marked `[GeneratedCode]` shows "This code has no member that RH2009 scores.": the answered row for code without a scored member applies literally. Alternative: no line.
- The rule page and `README.MD` are left alone: what RH2009 reports does not change, and the README's sentence about the Playground stays true.

## Follow-up candidates

_None._
