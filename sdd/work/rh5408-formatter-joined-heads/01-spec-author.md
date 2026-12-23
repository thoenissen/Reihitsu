Role: spec author
Commit: 083043b
Verdict: shape question

No spec, change doc, or rule page is written yet: the answers below decide which requirements change and how each is stated. Every Before was measured with `scripts/apply-fix.sh` (with and without `--diagnostics-only`, LF and CRLF). Every After that shows code is the current output of `scripts/format.sh` on the input, except where a line says otherwise; the diagnostics and fixes themselves are not built. All inputs compile (`scripts/compile-fixture.sh`).

A search of `src/` found no wrapped property head and no auto-property with a wrapped initializer value behind a multi-line accessor list. `thoenissen/Scruffy` is not available here and was not searched.

## thoenissen/Reihitsu#2120

### Changed requirements

None yet. Expected: RH5408-001, RH5408-002, RH5401-001, RH5419-001, their examples, the RH5401 and RH5419 rule pages, and a change doc.

### Examples for the tests

None yet.

### Examples checked

The inputs of the questions below: they compile, and Before is what the scripts reported.

### Output questions

**1 · RH5408 · Simple auto-properties should be single lined, RH5401 · Expression style get-only properties should be single lined, RH5419 · Expression style get-only indexers should be single lined — the only line break is in front of the name**

Input:

```csharp
class C
{
    public int
        P
    {
        get;
        set;
    }

    int
        R => 1;

    int
        this[int i] => i;
}
```

Before (`main`): none of the three is reported. The formatter already joins them.

After, A (recommended): each is reported (`P` from `public` to `}`, `R` and the indexer as a whole), and the fix gives:

```csharp
class C
{
    public int P { get; set; }

    int R => 1;

    int this[int i] => i;
}
```

After, B: not reported, as today.

The boundary A draws: a line break anywhere from the first modifier (or the type) to the name counts when the formatter joins it. A line break the formatter keeps does not count on its own. Its neighbours, on both sides:

| Input (`⏎` is a line break) | Before (`main`) | After, A | After, B |
|---|---|---|---|
| `public⏎int A { get; set; }` | not reported | RH5408, fix: `public int A { get; set; }` | not reported |
| `List<int⏎> B => null;` | not reported | RH5401, fix: `List<int> B => null;` | not reported |
| `int⏎D => 1⏎+ 2;` | not reported | RH5401, no fix offered, as for every property whose expression stays wrapped | not reported |
| `(int X,⏎int Y) A { get; set; }`, which the formatter keeps on two lines | not reported | not reported | not reported |
| `(int X,⏎int Y) B => (1, 2);`, kept as well | not reported | not reported | not reported |

The rows are examples, not a complete list; the sentence above the table is the rule. Under A, the rule pages of RH5401 and RH5419 say that the line breaks in front of the name count too.

Why A: the reason for the silence, that a wrapped signature cannot be put on one line, no longer holds, because the formatter does it.

Requirement IDs (for the lead, not for the question): RH5408-001, RH5408-002, RH5401-001, RH5419-001; FMT-BREAK-041, -052, -056, -076; SHARED-DIAG-010; RH5401-004 and RH5419-004 decide the row without a fix.

**2 · RH5419 · Expression style get-only indexers should be single lined — the only line break is between `this` and the `[`**

Input:

```csharp
class C
{
    int this
        [int i] => i;
}
```

Before (`main`): not reported. The formatter already joins it.

After, A (recommended): reported, the whole indexer, and the fix gives:

```csharp
class C
{
    int this[int i] => i;
}
```

After, B: not reported, as today, also when question 1 is answered with A.

Why A: it is the same kind of line break as in question 1, and leaving it out would make it the one joined line break of an indexer that no rule reports.

Requirement IDs: RH5419-001 states today that this line break is not reported, and the spec has a non-goal for it. The change doc that introduced RH5419 records this without attributing it to the maintainer. With 1B, 2B follows.

### Internal choices

- The changed requirements state their cause as "a line break the formatter joins", not as a list of gaps. Alternative: list the gaps (behind a modifier, inside the type, behind the type). Rejected, because a list misses members.
- One change doc for both issues, since they share the cause. Alternative: one each.

### Follow-up candidates

- The formatter keeps two line breaks inside a type that nothing needs. `int[⏎] P9 { get; }` becomes `int[⏎        ] P9 { get; }`, and `(⏎int A, int B⏎) P5 { get; }` keeps the line breaks behind the `(` and in front of the `)`. Whether they should be joined is an open question about the formatter. It damages no user code; no corpus hit in `src/`, Scruffy not searched. Under 1A, RH5408 does not report either on its own.

## thoenissen/Reihitsu#2124

### Changed requirements

None yet. Expected: RH5408-002, RH5408-005, and, with 5A, the RH5408 rule page.

### Examples for the tests

None yet.

### Examples checked

As for thoenissen/Reihitsu#2120.

### Output questions

**3 · RH5408, RH5401, RH5419 (titles as in question 1) — a comment stands at the line break in front of the name**

Input:

```csharp
class C
{
    public int // c
        P
    {
        get;
        set;
    }

    int // c
        R => 1;

    int // c
        this[int i] => i;
}
```

Before (`main`): none of the three is reported. The formatter refuses the file: `unsupported syntax: a comment or directive between a declaration's type and its name`.

After, A (recommended): each is reported, and no fix is offered; the author moves the comment first.

After, B: not reported, as today.

The neighbours, the same under both options:

| Input (`⏎` is a line break) | Today and after |
|---|---|
| `public int /* c */ P⏎{⏎get;⏎set;⏎}` | RH5408, no fix offered |
| `int // c⏎R⏎=> 1;` | RH5401, no fix offered |
| `int P // c⏎{⏎get;⏎set;⏎}` | not reported |

A and B treat a directive in place of the comment the same way.

Why A: the first two neighbours, with a comment in the same place, are already reported without a fix.

Requirement IDs: SHARED-DIAG-010 (a refused shape is reported as the rule's own requirements state), SHARED-FIX-010, FMT-UNSUP-017, RH5408-002, RH5408-003 (the third neighbour), RH5401-001, RH5419-001. This is the literal input of thoenissen/Reihitsu#2124. Its quoted formatter output no longer occurs. The question only arises with 1A; with 1B, 3B follows.

**4 · RH5408 · Simple auto-properties should be single lined — accessors on several lines behind a type the formatter keeps wrapped**

Input:

```csharp
class C
{
    public (int X,
            int Y) A
    {
        get;
        set;
    }
}
```

Before (`main`): not reported. The formatter already puts the accessors on the line of the name.

After, A (recommended): reported from `public` to the closing `}`, like every other RH5408 diagnostic, and the fix gives:

```csharp
class C
{
    public (int X,
            int Y) A { get; set; }
}
```

After, B: reported on the accessor list only, from `{` to `}`; the fix gives the same result as A.

After, C: not reported, as today.

The neighbour, not reported under any option:

```csharp
class C
{
    public (int X,
            int Y) B { get; set; }
}
```

Why A: the accessors can be put on one line even though the type cannot, and one location for the whole rule is easier to follow than two.

Requirement IDs: RH5408-002, RH5408-004, FMT-BREAK-024. This is what remains of thoenissen/Reihitsu#2124 now that its own input is refused.

**5 · RH5408 · Simple auto-properties should be single lined — accessors on several lines in front of an initializer value on several lines**

Input:

```csharp
class C
{
    int A
    {
        get;
        set;
    } = N(1,
          2);

    static int N(int a, int b) => a;
}
```

Before (`main`): not reported. The formatter already puts the accessors on the line of the name.

After, A (recommended): `A` is reported from `int` to the `;`, and the fix gives:

```csharp
class C
{
    int A { get; set; } = N(1,
                            2);

    static int N(int a, int b) => a;
}
```

After, B: not reported, as today.

The neighbours:

| Input (`⏎` is a line break) | Before (`main`) | After, A | After, B |
|---|---|---|---|
| `int B { get; set; } = N(1,⏎2);` | not reported | not reported | not reported |
| `int⏎D { get; set; } = N(1,⏎2);` | not reported | reported, if 1A is chosen; fix: `int D { get; set; } = N(1,⏎2);` | not reported |

Under A, the rule page's sentence "A property whose initializer spans several lines by itself is not reported" changes to say that line breaks inside the initializer's value do not count.

Why A: it is the case of question 4 with the wrap behind the accessors instead of in front of them.

Requirement IDs: RH5408-002, third condition, whose `Why:` gives the same reason for the wrapped value as for the wrapped signature. Neither issue names this case; it is asked because it decides whether RH5408-002 states one principle or two cases. Without an answer for it, it stays as it is today.

### Internal choices

- Question 3 is written once, for all three rules, under this issue, because this issue holds its literal input.

### Follow-up candidates

_None._

## Whole run

- No build or test run was needed: nothing under `sdd/specs/`, `documentation/`, or the resources changed.
- After the answers, the spec author writes the change doc, the spec diff, and the rule pages in one draft.
