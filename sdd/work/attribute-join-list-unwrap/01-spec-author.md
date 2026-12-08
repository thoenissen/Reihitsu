Role: spec author
Commit: 5906ba5
Verdict: shape question

The issue is itself the output question: whether there is a change at all (A) or only a clarification of today's behavior (B), and how far it reaches (the merged-lists open point), decides the whole draft — a change doc and a new FMT-BREAK requirement with changed FMT-BREAK-012 and FMT-STRUCT-029 text under A, a clarifying requirement only under B. So only the questions and the inputs they need are written here; no spec diff, no change doc yet.

My prompt carried no intended fix or hoped-for verdict beyond the issue's own options; the issue's "Option A (recommended)" is an agent proposal, and the recommendation below is my own, from the evidence listed under *Inputs for the lead*.

## Changed requirements

_None yet_ — written after the answer. Requirements the answer touches: FMT-BREAK-012 (what counts toward "an element spans several lines"), FMT-BREAK-013, FMT-BREAK-027 (the join itself, unchanged), FMT-STRUCT-029 (its line-break paragraph, its `Why:`, and its `P`/`Q`/`S` example, which today show the merged case wrapping), FMT-BREAK-058 (already does not count this join for an indexer; unchanged).

## Examples for the tests

_None yet._

## Examples checked

All inputs below are in `/tmp/sa/in` and `/tmp/sa/in2`, each file self-contained (with `class A`, `B`, `D : Attribute`).

- `scripts/compile-fixture.sh /tmp/sa/in` and `/tmp/sa/in2`: every file compiles (an attribute on an anonymous method's parameter is CS7014, so that parameter list is not reachable and was dropped).
- `scripts/format.sh` on a copy of `/tmp/sa/in`, twice: the second pass changed nothing; the outputs quoted as "Before" below are that output, on commit 5906ba5 (code identical to `main` f487f27).
- `scripts/apply-fix.sh RH5523 /tmp/sa/in`: `void P([A]⏎int a, int b)` is fixed to `void P([A] int a, int b)` (one line).
- `scripts/apply-fix.sh RH5524 /tmp/sa/in`: the merged cases `P`, `Q`, `S`, and the lambda are fixed to one line each (`void P([A, B] int x, int y)`, `M(([A, B] int x, int z) => x, y);`).
- `scripts/apply-fix.sh RH5109` and `RH5102` on `/tmp/sa/in`: no diagnostic on any of these inputs (neither rule reports either layout).

## Output questions

### 1 · Formatter — a parameter list whose only line break is behind a parameter's attribute list

Input:
```csharp
class C
{
    void P([A]
        int a, int b)
    {
    }

    void N(int y)
    {
        M(([A]
            int a) => a, y);
    }
}
```

Before (`main`):
```csharp
class C
{
    void P([A] int a,
           int b)
    {
    }

    void N(int y)
    {
        M(([A] int a) => a,
          y);
    }
}
```

After, A (recommended):
```csharp
class C
{
    void P([A] int a, int b)
    {
    }

    void N(int y)
    {
        M(([A] int a) => a, y);
    }
}
```

After, B: unchanged from Before.

Why A: the formatter already moves `[A]` onto the parameter's line, so nothing is left that wraps the list, as for every other line break it removes inside a parameter.

Reach of option A (complete list): every parameter list that is laid out one-line-or-one-per-line — of a method, a constructor, an operator, a local function, a delegate, a parenthesized lambda, and the primary constructor of a class, a struct, or a record — and every argument list around such a lambda, at every depth. Examples of the same answer on the siblings (today's output, which A turns into one line each):

```csharp
delegate void Del([A] int a,
                  int b);

record R([property: A] int Id,
         int Other);

class G
{
    public G([A] int a,
             int b)
    {
    }

    void M()
    {
        void L([A] int a,
               int b)
        {
        }
    }
}
```

Under A each becomes one line, e.g. `delegate void Del([A] int a, int b);` and `void L([A] int a, int b)`.

Neighbours already on one line today, in every option — an indexer's parameter list and a type parameter list:
```csharp
class G<[A]
    T, U>
{
    int this[[A]
        int a, int b] => a;
}
```
gives
```csharp
class G<[A] T, U>
{
    int this[[A] int a, int b] => a;
}
```

Neighbours on the other side of the boundary — the output is the same in A and B (the list stays one parameter per line):
```csharp
class C
{
    void P([A(1,
        2)] int a, int b)
    {
    }

    void Q([A,
        B] int a, int b)
    {
    }

    void R([A]
        int a,
        int b)
    {
    }

    void S([A] // c
        int a, int b)
    {
    }
}
```
gives, in A and in B:
```csharp
class C
{
    void P([A(1,
              2)] int a,
           int b)
    {
    }

    void Q([A,
            B] int a,
           int b)
    {
    }

    void R([A] int a,
           int b)
    {
    }

    void S([A] // c
           int a,
           int b)
    {
    }
}
```
(`P`, `Q`: the attribute list itself stays over several lines; `R`: a line break between two parameters; `S`: the comment keeps `[A]` and `int a` apart.)

Also unchanged in every option, and not part of this question: a lambda's own attribute list (`M([A]⏎(int a) => a, y)` and `M([A] (int a) => a, y)` both give `M([A]⏎  (int a) => a,⏎  y);`) — that line break is one the formatter writes, not one it removes.

### 2 · Formatter — the same, when the line break stands between two attribute lists of the parameter (asked only if question 1 is answered A)

Input:
```csharp
record R([property: A]
    [B] int Id, int Other);

class C
{
    void P([A]
        [B] int x, int y)
    {
    }

    void Q([A] [B]
        int x, int y)
    {
    }

    void S([A,
        D] [B] int x, int y)
    {
    }

    void N(int y)
    {
        M(([A]
            [B] int x, int z) => x, y);
    }
}
```

Before (`main`):
```csharp
record R([property: A] [B] int Id,
         int Other);

class C
{
    void P([A, B] int x,
           int y)
    {
    }

    void Q([A, B] int x,
           int y)
    {
    }

    void S([A, D, B] int x,
           int y)
    {
    }

    void N(int y)
    {
        M(([A, B] int x,
           int z) => x,
          y);
    }
}
```

After, A (recommended) — these go with question 1:
```csharp
record R([property: A] [B] int Id, int Other);

class C
{
    void P([A, B] int x, int y)
    {
    }

    void Q([A, B] int x, int y)
    {
    }

    void S([A, D, B] int x, int y)
    {
    }

    void N(int y)
    {
        M(([A, B] int x, int z) => x, y);
    }
}
```

After, B: unchanged from Before — a line break among several attribute lists still wraps the list, while one behind a single list (question 1) does not.

Why A: every attribute list of the parameter ends up on its line in both cases, and the RH5524 fix already gives exactly this one-line result for these inputs.

Boundary note for answer A: `S` becomes one line because the merge into `[A, D, B]` already drops the line break inside the lists; `Q` of question 1 (`[A,⏎B] int a`, a single list, nothing merged) keeps its attribute list over two lines and stays one parameter per line.

## Internal choices

- Handed over as a shape question rather than a full draft: the answer to question 1 decides whether a change doc exists at all, and question 2 decides whether FMT-STRUCT-029's line-break paragraph and its `P`/`Q`/`S` example change. Alternative: draft on A and rework on B — rejected, since B would leave only a clarification.
- Planned wording under A (for the draft, no visible output in question): state the boundary by its cause — a line break in a gap that FMT-BREAK-027 joins (behind a parameter's attribute list, toward the next list or the parameter's first token) does not count toward FMT-BREAK-012 — in a new FMT-BREAK requirement shaped like FMT-BREAK-061, with FMT-BREAK-012's list of joins that do not count extended by it; FMT-STRUCT-029 keeps the line break it already keeps (its output stays allowed) but its `Why:` and example are updated. Alternative: only extend FMT-BREAK-012's sentence — rejected, the sibling list and the boundary cases need their own examples.

## Follow-up candidates

_None._

## Inputs for the lead

- The premise holds: other in-element joins already leave the list on one line (`void P(int⏎a, int b)` → `void P(int a, int b)`; `void Q(ref⏎int a, int b)` → `void Q(ref int a, int b)`), checked with `scripts/format.sh` on `/tmp/sa/in2`.
- The code fixes and whole-document formatting disagree today: RH5523's fix gives `void P([A] int a, int b)` and RH5524's fix gives one line for every merged case, while `scripts/format.sh` gives one parameter per line for the same inputs.
- The pinned test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (tagged FMT-STRUCT-029) asserts question 2's Before; answer A to question 2 changes its expected value, so that test's change is decided by question 2.
- Callers that reach both inputs: whole-document formatting (CLI, `scripts/format.sh`), shown above.
