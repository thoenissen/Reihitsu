Role: spec author
Commit: 1cf611fe33fe588afbf39ad664d93506780ec53b
Verdict: shape question

No spec, change doc, or rule page is written yet: the answers below decide whether FMT-BLANK-022 changes at all and what its group is.

## Changed requirements

_None yet._ Depending on the answers: FMT-BLANK-022 (changed) and a new change doc. Under answer 1B nothing changes.

## Examples for the tests

_None yet._ The inputs and outputs below are the seed once the maintainer has picked.

## Examples checked

Fixtures outside the repository; every one was compiled with `scripts/compile-fixture.sh` and formatted with `scripts/format.sh`.

- Question 1, both inputs: compile; *Before* is the formatter's output today, and the output of 1A compiles.
- Questions 2 to 5: every input compiles; *Before* is the formatter's output today and stays the same on a second run; every *After* compiles. Formatting each *After* today gives exactly *Before*, so it differs from today's output only in the blank lines the question is about.
- Question 1, second input: the blank lines of 1A are those today's formatter writes when the `private` fields in it are `private static`, that is, between two groups.

## Output questions

Questions 2 to 5 only matter when question 1 is answered with A; each of their outputs assumes 1A and the recommended answer to the others. All five are about the blank lines the formatter writes; it moves no declaration.

**1 · Formatter — a change of accessibility between two fields of one kind**

Input, with a blank line the author wrote behind `A`:

```csharp
class C
{
    public int A;

    private int _b;
    public static int S;
    private static int _t;
}
```

Before (`main`):

```csharp
class C
{
    public int A;
    private int _b;

    public static int S;
    private static int _t;
}
```

After, A (recommended): a change of accessibility starts a new group.

```csharp
class C
{
    public int A;

    private int _b;

    public static int S;

    private static int _t;
}
```

After, B: groups by kind only, unchanged from today; the issue is closed without a change.

```csharp
class C
{
    public int A;
    private int _b;

    public static int S;
    private static int _t;
}
```

The neighbouring gaps, with a comment in front of the first field or a directive in the gap. Input:

```csharp
class C
{
    // about A
    public int A;
    private int _b;
#if !NEVER
    public int D;
#endif
    private int _e;
#pragma warning disable CS0169
    public int F;
}
```

Before (`main`), and After, B: unchanged.

After, A: as between two kinds today.

```csharp
class C
{
    // about A
    public int A;

    private int _b;

#if !NEVER
    public int D;
#endif

    private int _e;

#pragma warning disable CS0169
    public int F;
}
```

Why A: the fields other code can reach are set apart from the type's own state, and a blank line the author wrote there is no longer removed.

**2 · Formatter — which kinds are split by accessibility**

Input and Before (`main`): the formatter leaves this unchanged.

```csharp
using System;

class C
{
    public const int Max = 1;
    private const int Min = 0;

    public event EventHandler Opened;
    private event EventHandler Closed;

    public static event EventHandler Started;
    private static event EventHandler Stopped;
}
```

After, A (recommended): all five kinds — constants, static fields, instance fields, instance events, static events. The list is complete.

```csharp
using System;

class C
{
    public const int Max = 1;

    private const int Min = 0;

    public event EventHandler Opened;

    private event EventHandler Closed;

    public static event EventHandler Started;

    private static event EventHandler Stopped;
}
```

After, B: constants, static fields, and instance fields only; events declared like fields stay grouped by kind.

```csharp
using System;

class C
{
    public const int Max = 1;

    private const int Min = 0;

    public event EventHandler Opened;
    private event EventHandler Closed;

    public static event EventHandler Started;
    private static event EventHandler Stopped;
}
```

After, C: static fields and instance fields only; constants and events stay grouped by kind.

```csharp
using System;

class C
{
    public const int Max = 1;
    private const int Min = 0;

    public event EventHandler Opened;
    private event EventHandler Closed;

    public static event EventHandler Started;
    private static event EventHandler Stopped;
}
```

Why A: one rule for every kind, without an exception to remember.

**3 · Formatter — which accessibilities start a group, `protected internal` and `private protected` included**

Input and Before (`main`): the formatter leaves this unchanged. The six accessibilities are complete.

```csharp
class C
{
    public int A;
    internal int B;
    protected internal int D;
    protected int E;
    private protected int F;
    private int _g;
}
```

After, A (recommended): each of the six is its own group.

```csharp
class C
{
    public int A;

    internal int B;

    protected internal int D;

    protected int E;

    private protected int F;

    private int _g;
}
```

After, B: four groups; `protected internal` counts as `internal`, and `private protected` as `protected`.

```csharp
class C
{
    public int A;

    internal int B;
    protected internal int D;

    protected int E;
    private protected int F;

    private int _g;
}
```

After, C: two groups; `private` on one side, the other five on the other.

```csharp
class C
{
    public int A;
    internal int B;
    protected internal int D;
    protected int E;
    private protected int F;

    private int _g;
}
```

Why A: RH7110 (accessibility order) already treats the six as separate steps, so each step of that order becomes one block.

**4 · Formatter — a field without an accessibility modifier**

Input and Before (`main`): the formatter leaves this unchanged.

```csharp
class C
{
    public int A;
    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;
    private static int _u;
}
```

After, A (recommended): it counts with the accessibility C# gives it, `private` in a class or struct and `public` in an interface.

```csharp
class C
{
    public int A;

    int _b;
    private int _c;
}

interface I
{
    static int S;
    public static int T;

    private static int _u;
}
```

After, B: the written modifier counts, so a field without one is a group of its own.

```csharp
class C
{
    public int A;

    int _b;

    private int _c;
}

interface I
{
    static int S;

    public static int T;

    private static int _u;
}
```

Why A: `int _b;` and `private int _c;` are equally private, and the ordering rules count them that way already.

**5 · Formatter — `readonly` within one accessibility**

Input and Before (`main`): the formatter leaves this unchanged.

```csharp
class C
{
    public readonly int A;
    public int B;
    private readonly int _c;
    private int _d;
    private volatile int _e;
}
```

After, A (recommended): `readonly` starts no group, as today; only the accessibility does.

```csharp
class C
{
    public readonly int A;
    public int B;

    private readonly int _c;
    private int _d;
    private volatile int _e;
}
```

After, B: `readonly` starts a group as well, within each accessibility.

```csharp
class C
{
    public readonly int A;

    public int B;

    private readonly int _c;

    private int _d;
    private volatile int _e;
}
```

Under both, `volatile`, `new`, `required`, and every other modifier start no group: `_d` and `_e` stay together.

Why A: splitting by both leaves many groups of a single field, and the maintainer decided earlier that `readonly` starts none.

## Internal choices

- The gaps with a comment or a directive (second input of question 1) are not asked separately: once two fields are of different groups, FMT-BLANK-021 and FMT-BLANK-026 give exactly the output shown, as between two kinds today. Alternative: a question of its own.
- "Separate only when the author wrote a blank line" is not offered as an option: `sdd/policy.md`, *Formatter completeness*, does not accept an authored blank line between two members as a gap the formatter may leave to the author. Alternative: offer it as 1C.
- With 4A, the group is the one SHARED-ORDACC-001 and SHARED-ORDACC-002 state, referenced by ID rather than restated. Alternative: an own statement in FMT-BLANK-022.

## Facts for the draft

- Corpus, by a line-based search over single-line field declarations that state at least one modifier: `src/` holds ten places where two neighbouring fields of one kind differ in accessibility, all constants and all with a documentation comment in front of the second one, so a blank line stands there already; `thoenissen/Scruffy` (commit 0a4f3f0) holds none. No line of either corpus was found that 1A would change, and the corpus gives no evidence for or against it.
- `sdd/changes/2026-12/blank-lines-members-types.md`, *Decisions*, records the earlier maintainer decision that accessibility, `readonly`, and `volatile` start no group, and that separating by accessibility may be considered later. 1A replaces the accessibility part; the change doc itself is history and stays unedited.
- Issue #2362's comment is agent text and is not used as an answer.

## Follow-up candidates

_None._
