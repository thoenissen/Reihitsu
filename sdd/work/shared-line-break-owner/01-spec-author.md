Role: spec author
Commit: e2c895c
Verdict: #1775: shape question; #1961: nothing to write (SHARED-FIX-002 decides); #1957: nothing to write (SHARED-FIX-006 and SHARED-FIX-008 decide)

This is the handover *Before the full draft* asks for: two output questions decide the shape of the spec diff for thoenissen/Reihitsu#1775, so no spec file is changed yet. The full draft follows on the answers.

## thoenissen/Reihitsu#1775

### Changed requirements

_None yet._ What the full draft will change depends on the answers:

- SHARED-FIX-007 (*Shared line*) — clarified: it will state once, for every member fix, where a separated member starts and the two rare classes (the line does not begin with a member; a comment stands in the gap), instead of RH3202-002, RH5417-003, SHARED-GETONLY-008, and RH5110-001's paragraph each restating them. Those four then refer to it.
- SHARED-GETONLY-008 — changed only if question 2 is answered A (its comment-gap withholding goes).
- SHARED-ATTR-008 or a new SHARED-ATTR requirement — only if question 1 is answered A or B (where the attribute fixes start a member they separate from a sibling).

A change doc is required for any answer other than C to question 1 and for any answer to question 2 (A changes SHARED-GETONLY-008 and the pinned RH3202/RH5417/RH5513 outputs; B adds a withholding; C adds an exception to SHARED-FIX-007). The lead decides the lane widening.

### Examples for the tests

None yet; they follow from the answers.

### Examples checked

- Every "Before" below: `scripts/apply-fix.sh RH5511|RH3202|RH5110|RH3209 <dir>` on main's code (tree at e2c895c), LF and CRLF arms identical, all `fixed (1 action(s), 1 iteration(s))` except RH3209 `no-fix-offered`.
- Question 2, option A outputs: the five result files run through `scripts/format.sh` match the formatter's lines for the members and the comment (the formatter also expands `{ }` bodies and drops the final newline, which the examples do not show); the inputs formatted whole give the same separation. `scripts/compile-fixture.sh` on inputs and outputs: all compile.

### Output questions

**1 · RH5511 · Constructor attributes must follow placement rules — where a member starts that the fix separates from a member on its line**

The same holds for every attribute-placement fix that puts a member's list on its own line (RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525; complete list). The line below the list always gets the declaration's nesting depth in spaces (unchanged). In the inputs, `→` is a tab.

Inputs (each in `internal class C { … }` at the class's depth, `FirstAttribute` declared elsewhere):

```csharp
→private int _pad; [First] internal C() { }        // 1a tab, sibling in front
→[First] internal C() { } private int _pad;        // 1b tab, sibling behind
        private int _pad; [First] internal C() { } // 1c 8 spaces at depth 1, sibling in front
        [First] internal C() { } private int _pad; // 1d 8 spaces at depth 1, sibling behind
```

and inside `namespace N { … }`, a type written on one line:

```csharp
    internal class C { private int _pad; [First] internal C() { } } // 1e
    internal class C { [First] internal C() { } private int _pad; } // 1f
```

Before (`main`):

```csharp
→private int _pad;            // 1a
    [First]
    internal C() { }

→[First]                      // 1b
    internal C() { }
→private int _pad;

        private int _pad;     // 1c
    [First]
    internal C() { }

        [First]               // 1d
    internal C() { }
        private int _pad;

    internal class C { private int _pad;   // 1e
        [First]
        internal C() { } }

    internal class C { [First]             // 1f
        internal C() { } private int _pad; }
```

After, A — as every other member fix (RH3202, RH5417, RH5110, …): the separated member repeats the whitespace of the line it was on, and nothing is separated on a line that does not begin with a member. Changes 1a, 1c, 1e; 1b, 1d, 1f stay:

```csharp
→private int _pad;            // 1a
→[First]
    internal C() { }

        private int _pad;     // 1c
        [First]
    internal C() { }

    internal class C { private int _pad; [First]   // 1e
        internal C() { } }
```

After, B (recommended) — every line the attribute fix starts gets the declaration's nesting depth in spaces, in front of and behind the member, on every line. Changes 1b, 1d, 1f; 1a, 1c, 1e stay:

```csharp
→[First]                      // 1b
    internal C() { }
    private int _pad;

        [First]               // 1d
    internal C() { }
    private int _pad;

    internal class C { [First]             // 1f
        internal C() { }
        private int _pad; }
```

After, C — today's output for all six.

Why B: the fix already puts the declaration below the list at its depth in spaces and never copies a stray tab or space from the line; B gives the member it separates the same column on both sides, so the attribute, its declaration, and the separated sibling line up (in 1c and 1d, A and C leave the attribute or the sibling four columns off its declaration).

**2 · RH3202 · Expression-style methods should not be used — a comment between the fixed member and a member on its line**

The same decision holds for every fix that separates members on one line: RH3202, RH3203, RH3205, RH3206, RH3207, RH3208, RH5110, RH5111, RH5113, RH5401, RH5404, RH5408, RH5412–RH5416, RH5417, RH5418, RH5419, RH2001, the attribute-placement fixes of question 1, and RH3209/RH3210 (complete list of the shared-line callers in the code; RH3208 only for a member, not a local function).

Inputs:

```csharp
internal class C
{
    private int _a; internal int M() => 1; /* c */ private int _b;   // 2a comment behind
}
```

```csharp
internal class C
{
    private int _a; /* c */ internal int M() => 1;                    // 2b comment in front
}
```

```csharp
internal class C
{
    private int _pad; /* c */ [First] internal C() { }                // 2c RH5511, comment in front
}
```

```csharp
internal class C
{
    public int A { get => 1; } /* c */ public int B => 2;             // 2d RH3209
}
```

Before (`main`):

```csharp
    private int _a;                       // 2a
    internal int M()
    {
        return 1;
    } /* c */ private int _b;

    private int _a; /* c */ internal int M()      // 2b
                            {
                                return 1;
                            }

    private int _pad; /* c */ [First]     // 2c
    internal C() { }
```

2d: no fix offered; the diagnostic stays.

RH5110 behaves as 2a: `private int _a; internal class D<T> where T : class { private int _x; } /* c */ private int _b;` ends with `    } /* c */ private int _b;`. Without the comment (neighbour on the other side), every input above is separated today, e.g. 2a gives `    }` and `    private int _b;` on two lines.

After, A (recommended) — separate them; the comment stays on its line, behind the code in front of it (what formatting the document gives):

```csharp
    private int _a;                       // 2a
    internal int M()
    {
        return 1;
    } /* c */
    private int _b;

    private int _a; /* c */               // 2b
    internal int M()
    {
        return 1;
    }

    private int _pad; /* c */             // 2c
    [First]
    internal C() { }

    public int A => 1; /* c */            // 2d (fix now offered)
    public int B => 2;
```

After, B — no fix offered for 2a, 2b, 2c (as for 2d today); the diagnostic stays.

After, C — today's output: the fix is offered and the members stay on one line (2d stays without a fix).

Why A: it is exactly what formatting the document writes, so the fix's result is final, the comment stays where the author put it, and no fix is given up.

### Internal choices

- SHARED-FIX-007 (*Shared line*) states the "line begins with a member" condition and the comment-gap outcome once; RH3202-002, RH5417-003, SHARED-GETONLY-008, and RH5110-001's paragraph refer to it instead of restating the definition. Alternative: keep the four restatements. Recommended: one statement, as the issue asks; no output changes by it.
- The issue's `/** c */` facet (RH3209/RH3210 in `DocumentationMode.Parse`) needs nothing: SHARED-GETONLY-008 already states "whatever the kind of its trivia", and `RH3209…AnalyzerTests` (around line 2188) and `RH3210…AnalyzerTests` (around line 782) cover `/** c */` in the gap. Question 2 decides whether that withholding stays.
- The issue text, its comment, and the prompt carry recommendations (A for question 1, a suspected single owner); I did not take them over: question 1 recommends B on the outputs.

### Follow-up candidates

_None._ (The formatter counterpart of the comment gap is already filed as thoenissen/Reihitsu#2074.)

## thoenissen/Reihitsu#1961

Nothing to write. SHARED-FIX-002 already requires that one Fix All application corrects every offered diagnostic and equals the single fixes applied one after another; two iterations for `class A { } class B { }` (and the `{ };` form) is a bug against it. The final text the issue reports (`class A;` / `class B;`) is the result of the single fixes in sequence, so no output is in question.

## thoenissen/Reihitsu#1957

Nothing to write, and the narrowing that the issue's agent comment proposes does not hold. Reproduced with `scripts/apply-fix.sh RH2001` on the issue input: `    #nullable enable` becomes `#nullable enable` (column 0) under LF and CRLF, and the CRLF arm reports `[line-ending-drift]` (CRLF=7, LF=1). The same input with `// c` or a `#region`/`#endregion` pair behind the property is unchanged around the comment or directive. The `#nullable` line stands in the leading trivia of the next member, outside the node the fix replaces, so its column is decided by SHARED-FIX-006 (the layout of the code around the changed node stays as it was; *Formatting*: the fix formats only the node it replaces), not left open by SHARED-FIX-003. The written LF is decided by SHARED-FIX-008 if it lies in the span the fix changes, and by SHARED-FIX-006 otherwise. Both defects are bugs against unchanged requirements; the issue's required output stands as written.

## Whole run

- No spec, change doc, or rule page changed in this handover.
- Fixtures used: `/tmp/sa/` (outside the repository).
