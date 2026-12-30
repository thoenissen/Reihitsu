Role: spec author
Commit: be99581f5742fb77784343b9602b0bdc1bb1cac0
Verdict: shape question

No spec, change doc, or other file is written yet. The four questions below decide the shape of the draft; three are the issue's open points, and question 2 is a neighbour of them.

## Changed requirements

_None yet._ Expected to change, depending on the answers: FMT-STRUCT-001 to FMT-STRUCT-003, FMT-BREAK-073, FMT-BREAK-074, FMT-INDENT-004, and, with 4B only, SHARED-BRACE-001 to SHARED-BRACE-003, RH5405-001, RH5406-001.

## Examples for the tests

_None yet._

## Examples checked

Every *Input*, *Before*, and *After* below was a file of its own in a fixture directory outside the repository.

- All inputs and After outputs: `scripts/compile-fixture.sh` — compile without errors.
- Before outputs: `scripts/format.sh` on the input; a second run with `--check` reports nothing to format.
- After outputs 1A, 1B, 2A, 2C, 3A: `scripts/format.sh` leaves them unchanged except for the final line break it removes at the end of the file, so they agree with every layout requirement of today. 2B is today's output.
- Question 3's `if` comparison: the same directives behind an `if` were run through `scripts/format.sh`; its body stays unbraced in the same two places.
- Question 4, today's reports: `scripts/apply-fix.sh --diagnostics-only` for RH5405 (one diagnostic, on the `if` body) and RH5406 (none).

## Output questions

Requirement IDs, for the lead only: question 1 touches FMT-STRUCT-001, FMT-BREAK-073, FMT-INDENT-004; question 2 FMT-STRUCT-001, FMT-BREAK-073; question 3 FMT-STRUCT-002, FMT-STRUCT-003, FMT-BREAK-036, and escalation 10 for 3C; question 4 SHARED-BRACE-001, RH5405-001, RH5406-001, P11.

**1 · Formatter · which bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do` get braces**

Input:
```csharp
using System.IO;

class C
{
    void M(object o, bool a)
    {
        using (var m = new MemoryStream())
        using (var n = new MemoryStream())
        {
            m.CopyTo(n);
        }

        lock (this)
        lock (o)
            a = false;

        lock (o)
        using (var m = new MemoryStream())
        {
            m.Flush();
        }

        while (a)
            if (o != null)
            {
                a = false;
            }
    }
}
```

Before (`main`):
```csharp
using System.IO;

class C
{
    void M(object o, bool a)
    {
        using (var m = new MemoryStream())
            using (var n = new MemoryStream())
            {
                m.CopyTo(n);
            }

        lock (this)
            lock (o)
                a = false;

        lock (o)
            using (var m = new MemoryStream())
            {
                m.Flush();
            }

        while (a)
            if (o != null)
            {
                a = false;
            }
    }
}
```

After, A (recommended) — every body gets braces, whatever statement it is:
```csharp
using System.IO;

class C
{
    void M(object o, bool a)
    {
        using (var m = new MemoryStream())
        {
            using (var n = new MemoryStream())
            {
                m.CopyTo(n);
            }
        }

        lock (this)
        {
            lock (o)
            {
                a = false;
            }
        }

        lock (o)
        {
            using (var m = new MemoryStream())
            {
                m.Flush();
            }
        }

        while (a)
        {
            if (o != null)
            {
                a = false;
            }
        }
    }
}
```

After, B — every body gets braces, except a `using` directly in a `using`, a `lock` directly in a `lock`, and a `fixed` directly in a `fixed`. This list is complete, and `await using` counts as `using`. A `using` in a `lock` and an `if` in a `while` get braces, as in A:
```csharp
using System.IO;

class C
{
    void M(object o, bool a)
    {
        using (var m = new MemoryStream())
            using (var n = new MemoryStream())
            {
                m.CopyTo(n);
            }

        lock (this)
            lock (o)
            {
                a = false;
            }

        lock (o)
        {
            using (var m = new MemoryStream())
            {
                m.Flush();
            }
        }

        while (a)
        {
            if (o != null)
            {
                a = false;
            }
        }
    }
}
```

Why A: one rule without exceptions, as for `if` and `else`, and the nested statement stands in the same column as today.

**2 · Formatter · an empty statement as the body**

Input:
```csharp
class C
{
    void M(bool a, int i)
    {
        while (i++ < 9) ;
        do ; while (i++ < 20);
        if (a) ;
        while (a) { ; }
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool a, int i)
    {
        while (i++ < 9)
            ;

        do
            ;
        while (i++ < 20);

        if (a)
        {
            ;
        }

        while (a)
        {
            ;
        }
    }
}
```

After, A (recommended) — the empty statement gets braces like any other body, as behind an `if` today:
```csharp
class C
{
    void M(bool a, int i)
    {
        while (i++ < 9)
        {
            ;
        }

        do
        {
            ;
        }
        while (i++ < 20);

        if (a)
        {
            ;
        }

        while (a)
        {
            ;
        }
    }
}
```

After, B — unchanged from today: the `;` of a loop, `using`, `lock`, or `fixed` stays on its own line without braces.

After, C — the braces replace the `;` of a loop, `using`, `lock`, or `fixed`; behind an `if` and in a block the author wrote, the `;` stays as today:
```csharp
class C
{
    void M(bool a, int i)
    {
        while (i++ < 9)
        {
        }

        do
        {
        }
        while (i++ < 20);

        if (a)
        {
            ;
        }

        while (a)
        {
            ;
        }
    }
}
```

Why A: it is what `if (a) ;` already gives, and it removes no code.

**3 · Formatter · bodies that stay without braces because of comments or directives**

Input:
```csharp
class C
{
    void M(bool a, int b)
    {
        while (a) // head
            // above
            a = b > 1; // trail

        while (a)
#pragma warning disable CS0618
            a = b > 2;
#pragma warning restore CS0618

        while (a)
            M(a,
#if DEBUG
              3);
#else
              4);
#endif

        do
            a = b > 5;
#pragma warning disable CS0618
        while (a);
#pragma warning restore CS0618
    }
}
```

Before (`main`):
```csharp
class C
{
    void M(bool a, int b)
    {
        while (a) // head

            // above
            a = b > 1; // trail

        while (a)
#pragma warning disable CS0618
            a = b > 2;
#pragma warning restore CS0618

        while (a)
            M(a,
#if DEBUG
              3);
#else
              4);
#endif

        do
            a = b > 5;
#pragma warning disable CS0618
        while (a);
#pragma warning restore CS0618
    }
}
```

After, A (recommended) — the same as for `if` and `else` today. Comments never keep a body unbraced. A body stays unbraced in exactly two cases: a directive stands between the header and the body (second loop), or an `#if` group starts inside the body and ends behind it (third loop). Such a body keeps today's layout. A directive behind the body does not matter (fourth loop), and an `#if` group that lies wholly inside the body gets the braces around it:
```csharp
class C
{
    void M(bool a, int b)
    {
        while (a) // head
        {
            // above
            a = b > 1; // trail
        }

        while (a)
#pragma warning disable CS0618
            a = b > 2;
#pragma warning restore CS0618

        while (a)
            M(a,
#if DEBUG
              3);
#else
              4);
#endif

        do
        {
            a = b > 5;
        }
#pragma warning disable CS0618
        while (a);
#pragma warning restore CS0618
    }
}
```

After, B — as A, but a comment between the header and the body also keeps the body unbraced: the first loop stays as under *Before*, the other three are as in A.

After, C — a directive between the header and an unbraced body is declared unsupported, for `if` and `else` as well. The input is left unchanged, and the CLI reports for it:

`error: <path>(10,1): unsupported syntax: a directive between a statement's header and its unbraced body. The file was left unchanged.`

Every code fix that formats code holding such a place is then no longer offered there, for example RH3004, RH5111, and RH5205 on a lambda that contains it (examples, not a complete list); the fixes of RH5405, RH5406, and RH5407 are already not offered there today. A file that holds only loops like the first, third, and fourth is still formatted as in A. It would be declared in a change of its own; this work would do A until then.

Why A: loops then behave exactly like `if` and `else`, comments stay where they are, and a file with an `#if` around a loop body is still formatted. C would delete one special case: the check that leaves a body with a directive in front of it unbraced.

**4 · RH5405 · Braces must not be omitted, and RH5406 · Braces must not be omitted from multi-line child statements — bodies of loops, `using`, `lock`, and `fixed`**

Input:
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            M(a, b);

        while (a)
            M(a, b);

        while (a)
            M(a,
              b);
    }
}
```

Before (`main`): only the body of the `if` is reported (RH5405, "Braces must not be omitted"):
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5405:M(a, b);|}

        while (a)
            M(a, b);

        while (a)
            M(a,
              b);
    }
}
```

After, A (recommended): unchanged from today. Only the formatter braces the bodies of the seven statements; no rule reports them.

After, B — RH5405 reports their one-line bodies and RH5406 their multi-line bodies, with today's messages and the fix that adds the braces. These two rules are the complete list; RH5407 compares the branches of an `if` and does not change. A body the formatter leaves unbraced by the answer to question 1 or 2 is not reported:
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            {|RH5405:M(a, b);|}

        while (a)
            {|RH5405:M(a, b);|}

        while (a)
            {|RH5406:M(a,
              b);|}
    }
}
```

After, C: unchanged in this work; rules of their own for these bodies follow in a separate change.

Why A: RH5405 and RH5406 are documented as rules about `if` and `else`, and B would bring new warnings to every project that uses the analyzers, while the formatter corrects the bodies without them.

## Internal choices

- The braces follow the principle, not a list of body kinds: `await foreach`, `await using`, and `foreach` with a deconstruction are covered as forms of their statements. Alternative: name each kind; rejected, a list misses members.
- The layout of FMT-BREAK-073, FMT-BREAK-074, and FMT-INDENT-004 stays for bodies left unbraced, also under 1A with 2A: directives (question 3) and parts a code fix keeps as written still produce them. Alternative: retire them; the maintainer said the layout has to keep working.
- Not asked, because existing requirements or answers decide the output:
  - A comment behind the header stays behind it, and a trailing comment stays with the statement, as FMT-BREAK-036 and FMT-STRUCT-002 state; question 3 shows it.
  - The braces of a statement behind a label stand under the label (`embedded-statement-lines.md`, *A statement behind a label keeps its label's line*). Today's output for braced input shows it.
- For the full change doc, not a shape question: code fixes that hand a lambda's layout to the formatter will brace loop bodies in it. `scripts/apply-fix.sh RH5205` on a lambda with `while (a) a = false;` and `if (a) a = false;` today braces the `if` body and only breaks the line of the `while` body. The change doc will list this output for RH5205, RH3004, and RH5111, and the lead can ask it with the second batch.

## Follow-up candidates

_None._
