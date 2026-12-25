Role: spec author
Commit: 4ce41f6
Verdict: shape question

No spec, change doc, or documentation is written yet. The answer decides whether RH7501-004 gains a condition that withholds the fix (A), a definition of the `break`'s indentation for a line that starts with a comment (B), or both (C).

## Changed requirements

_None yet._ Every option changes RH7501-004 and needs a change doc.

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository, run with `scripts/apply-fix.sh RH7501` under LF and CRLF (both agree) and `scripts/compile-fixture.sh` (every input, and the output of B for both inputs, compiles):

| Text between the `break;` line and the block's `}` | RH7501 today |
|---|---|
| `/* a`, line break, ` */ }` (input 1) | invalid-result |
| `/* a */ }` (input 2) | fixed, comment written twice |
| `/* a */ /* b */ }` | fixed, both comments written twice |
| `/* a`, line break, ` */ /* b */ }` | invalid-result |
| `/** a */ }` | fixed, comment written twice |
| `/** a`, line break, ` */ }` | invalid-result |
| `/* a */` or a comment on several lines, on its own lines above `}` | fixed, comment kept once |
| `} // a` | fixed, comment kept once |
| `break; /* a`, line break, ` */ }` (the comment starts behind the `break`) | no-fix-offered |

`scripts/apply-fix.sh RH5104` on the first six inputs: RH5104 reports the comment and its fix is offered; it puts the brace on a line of its own below the comment. `scripts/apply-fix.sh RH7501` on input 1 in that form: fixed, compiles, comment kept once.

## Output questions

**1 · RH7501 · Break statements should not be inside explicit switch case blocks — a comment in front of the block's closing brace on its line**

The options cover every comment in front of the closing brace on the brace's line: one or several, `/* */` or `/** */`. The list is complete. The diagnostic on the `break` is reported in every option.

Input 1, the comment spans several lines:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a
 */ }
        }
    }
}
```

Input 2, the comment stands on one line:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a */ }
        }
    }
}
```

Before (`main`), input 1 — does not compile:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a
 */ }
 */ break;
        }
    }
}
```

Before (`main`), input 2 — the comment is written twice:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a */ }
                /* a */ break;
        }
    }
}
```

After, A (recommended): no fix offered for either input; the diagnostic stays. RH5104 (a comment that shares a line with code) already reports the comment and offers a fix that puts the brace on its own line. After it, the RH7501 fix is offered.

After, B: the fix is offered for both; the `break` is indented like the line on which the comment starts. Input 1:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a
 */ }
                break;
        }
    }
}
```

Input 2:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a */ }
                break;
        }
    }
}
```

After, C: the fix is offered for input 2 with the output of B; no fix is offered for input 1.

Neighbouring shape on the other side of the boundary, unchanged under every option — the comment stands on its own line above the brace, and the fix is offered:

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                    break;
                /* a */
                }
        }
    }
}
```

gives

```csharp
class C
{
    void M(int x)
    {
        var a = 0;

        switch (x)
        {
            case 1:
                {
                    a++;
                /* a */
                }
                break;
        }
    }
}
```

Likewise, a comment behind the brace, `} // a`, does not withhold the fix under any option.

Why A: the shape is rare, and the RH5104 fix turns it into the ordinary shape in one step, after which the RH7501 fix gives a clean result.

For the lead, not part of the question:

- Requirements touched: RH7501-004. "The whitespace in front of the block's closing brace" does not say which whitespace is meant when a comment stands in front of the brace on its line.
- SHARED-FIX-003 rules out today's output for input 1, which gets a compile error. For both inputs the fix writes comment text a second time, which no requirement asks for.
- SHARED-FIX-017 does not decide the case. The brace's line stays in the result with its whole text, so it does not count as changed, and that requirement withholds nothing here. Nor does it demand that the fix be offered. It and A differ in this: A withholds the fix although the comment's line does not change.
- B and C look like cheap checks too (not built); the reason for A is not that the others need machinery.
- Why it is asked although withholding a fix for a rare class normally is not: the issue names the case as an open output question, and the readings give different output (`squad/maintainer.md`, *Ask unless an example decides it*). The issue's recommendation of A was not taken as an answer; the reason given here comes from the RH5104 runs above.

## Internal choices

- The question covers the whole class, a comment between the start of the closing brace's line and the brace, instead of the issue's two inputs. Alternative: the two inputs only, which would leave `/** */` and several comments with today's defect.
- The rule page `documentation/rules/RH7501.md` stays unchanged under every option: this is a corner case.

## Follow-up candidates

_None._ Corpus search for a comment that ends in front of a closing brace on its line (`src/` and `thoenissen/Scruffy`): no corpus hit.
