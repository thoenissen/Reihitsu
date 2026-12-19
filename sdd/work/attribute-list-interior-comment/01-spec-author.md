Role: spec author
Commit: 4c24ef4
Verdict: shape question

The prompt carried no intended fix or hoped-for verdict beyond the issue's own options, which are proposals (`agent-filed`).

No spec diff and no change doc are written yet: what FMT-BREAK-027, SHARED-ATTR-011, and the RH55xx placement specs say depends on question 1, and whether the code-fix side changes depends on question 2. Under every option except "leave it unspecified" a change doc is required (intended behavior changes), so I will write it with the draft once the answers are in.

## Changed requirements

None yet. Expected, by answer:

- 1A: FMT-BREAK-027 changed (drop "leaves the placement of a list with a comment or directive between its brackets unspecified"; state that such a list is placed like every other list, in both directions); FMT-BREAK-024/025 example only if needed; SHARED-ATTR-011 Why changed or the requirement narrowed, by question 2.
- 1B: FMT-BREAK-027 changed (such a list keeps the line it was written on); a new SHARED-ATTR requirement (no placement rule reports a list with a comment or directive between its brackets); SHARED-ATTR-011 retired or narrowed; the 15 placement specs' `Uses`.
- 1C: a new FMT-UNSUP requirement, with a `Special cases` section in the change doc.

## Examples for the tests

None yet.

## Examples checked

Every fixture is in `/tmp/sa2063/`, outside the repository, run on HEAD 4c24ef4 (= `main` d459ad6 plus run docs).

- Question 1 input (`q/Q.cs`): `scripts/compile-fixture.sh` compiles. `scripts/format.sh` gives the *Before* block below, and a second pass gives the same text. `apply-fix.sh --diagnostics-only` on that output: RH5513 at (13,5) and (25,5)-(29,7), RH5523 at (17,12), RH5530 at (9,9). RH5044 reports the four comments on the input; the directive is not reported by RH5044.
- Question 1 *After, A* (`q/Q2A.cs`): it is not built, so I checked it by hand. It compiles. Today's formatter run on it returns it unchanged, apart from adding a final newline, so the parts the change leaves alone match today's output. RH5513, RH5523, and RH5530 report nothing on it.
- Question 2: `scripts/apply-fix.sh RH5513` on the formatted *Before*: `no-fix-offered`, LF and CRLF.
- Issue input (`nb/Issue.cs`): compiles; formatter output as the issue states; RH5530 is reported on it with `no-fix-offered`, as the intake check found.
- Other owners (`in/Owners.cs`, `in/Inline.cs`): the formatter keeps the list on the line of the token behind it for a type, a method, a method with a comment in an attribute argument (`[A(1 /* c */)]`), an expression-bodied method, a local function, a delegate, an enum member, a property, a `//` comment in front of `]`, and a directive between the brackets. The placement rules then report it: RH5505 for the type, RH5513 for the methods and local function, RH5515 for the property, RH5525 for the delegate, RH5530 for the accessors. The enum member is not reported. The field `[A /* c */] int _f;` is not formatted at all, because FMT-UNSUP-004 refuses the whole declaration. In the other direction, a parameter's list (`[A /* c */]⏎int a`) and a lambda's list keep their line break, and RH5523 reports the parameter. `int P { get; [A /* c */] set; }` is laid out over several lines, because the accessor list holds a comment (FMT-BREAK-024), and RH5530 then reports `[A /* c */] set;`. `Owners.cs` has one compile error unrelated to placement (CS0579, duplicate `A` under `DEBUG`).
- Boundary neighbours (`nb/N.cs`, compiles): when the comment is in front of the `[`, the list is placed as usual (`/* c */ [A]⏎void M1()`). When it is behind the `]`, it stays on the list's line and the declaration moves to the next line (`[A] /* c */⏎void M2()`).

## Output questions

The facts the follow-up filter reads, for both questions. The output damages no user code today: every comment and directive is kept, and only a diagnostic remains. There is no corpus hit. I searched `src/` and a clone of `thoenissen/Scruffy` with `rg`, line-based and multi-line, for a comment or a directive between an attribute list's brackets, and found nothing. RH5044 already reports the comment, though not the directive. By `squad/maintainer.md` (*Rare shapes are the lead's*), questions 1 and 2 are therefore rare shapes, and the lead may decide them on the recommendation. Option 1C declares a shape unsupported, so it is escalation 10 and must reach the maintainer whichever way the lead decides the rest.

**1 · Formatter and the attribute placement rules — an attribute list with a comment or directive between its brackets**

Input:
```csharp
using System;

class A : Attribute;

class C
{
    public int Value { [A /* c */] get; set; }

    [A /* c */] void M()
    {
    }

    void N([A /* c */]
        int a, int b)
    {
        Func<int, int> f = [A /* c */]
            (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
    ] void O()
    {
    }
}
```

Before (`main`), formatter output, stable on a second pass:
```csharp
using System;

class A : Attribute;

class C
{
    public int Value
    {
        [A /* c */] get;
        set;
    }

    [A /* c */] void M()
    {
    }

    void N([A /* c */]
           int a,
           int b)
    {
        Func<int, int> f = [A /* c */]
            (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
     ] void O()
    {
    }
}
```
On this output, RH5530 · Accessor attributes must follow placement rules reports `[A /* c */]` of `get`; RH5513 · Method attributes must be on their own line reports `[A /* c */]` of `M` and the list of `O`; RH5523 · Parameter attributes must stay inline reports `[A /* c */]` of `a`. None of them offers a fix. The lambda's list is reported by no rule.

After, A (recommended): the formatter places such a list like any other. A declaration's list starts its own line, with the declaration on the next line. A parameter's or lambda's list is joined onto the line of what follows it. No placement rule reports the output:
```csharp
using System;

class A : Attribute;

class C
{
    public int Value
    {
        [A /* c */]
        get;
        set;
    }

    [A /* c */]
    void M()
    {
    }

    void N([A /* c */] int a, int b)
    {
        Func<int, int> f = [A /* c */] (int x) => x;
    }

    [A
#if DEBUG
    , Obsolete
#endif
     ]
    void O()
    {
    }
}
```

After, B: the formatter output is the *Before* block unchanged. None of the attribute placement rules reports a list with a comment or directive between its brackets, either on this output or on the input (today the input's `[A /* c */] void M()` is reported, with no fix). The list of rules is complete: RH5501, RH5503, RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5523, RH5525, RH5527, RH5530.

After, C: the shape is declared unsupported. The input is returned unchanged, and the CLI reports, for example:
```text
error: C.cs(7,27): unsupported syntax: a comment or directive inside an attribute list. The file was left unchanged.
```
The reason text is indicative; it would be worded with the requirement. The code fixes that format their result through the formatter are no longer offered on a declaration that holds such a list, for example the expression-body fixes RH5401 and RH5419 on such a property or indexer. The placement fixes are not offered there today and stay that way. The shape would be declared in this work. Every file that holds a conditional attribute between an attribute list's brackets, or a comment there, is refused.

Why A: the comment or directive stays exactly where it was, inside the brackets, and only the gap behind the `]` changes. The list then sits where every other list of its owner sits, and the formatted output is clean for the placement rules.
Special cases C would delete: the line-break step's skip of such a list when placing it (option A deletes this as well), and the attribute-list split's and merge's skip of such a list.

Neighbours, the other side of the boundary. They are unchanged under every option, because the comment is outside the brackets:
```csharp
    /* c */ [A] void M1()
    {
    }

    [A] /* c */ void M2()
    {
    }
```
becomes today, and under A, B, and C alike:
```csharp
    /* c */ [A]
    void M1()
    {
    }

    [A] /* c */
    void M2()
    {
    }
```

**2 · RH5513 · Method attributes must be on their own line — the code fix on a list with a comment between its brackets** (only if 1A)

Input:
```csharp
class C
{
    [A /* c */] void M()
    {
    }
}
```

Before (`main`): reported; no fix offered.

After, A (recommended): the fix is offered:
```csharp
class C
{
    [A /* c */]
    void M()
    {
    }
}
```

After, B: reported; no fix offered (unchanged).

The same answer holds for every placement rule's fix. The list is complete: the separate-line fixes of RH5501, RH5503, RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5517, RH5519, RH5521, RH5525, RH5527, and RH5530, and RH5523's same-line fix (`void N([A /* c */]⏎int a)` becomes `void N([A /* c */] int a)`). The split fix of a list with several attributes still withholds itself for a comment inside the list, under every option, because it rewrites the inside of the list.

Why A: the fix only rewrites the gap behind the `]`, so the comment is not touched, and the fix then writes what the formatter writes. Under 1A, the reason the fix is withheld today ("only the author can tell whether the new layout reads right") no longer holds, because the formatter gives that layout anyway.

## Internal choices

- A change doc is required under every answer to question 1 (intended behavior changes; FMT-BREAK-027 currently leaves the case unspecified). The alternative is to treat 1A as a clarification, which it is not: it changes output.
- The boundary is stated by its cause: trivia between two tokens of the list, from its `[` through its `]`, inside an attribute's argument list as well. This is the span `InteriorContainsCommentOrDirective` checks. Comment kinds and directive kinds are given only as explanation.

## Follow-up candidates

- **Formatter · spacing behind a comment that directly follows `[`.** `[/* c */ A] int F1() => 1;` becomes `[/* c */A] int F1()…`: the space between the comment and the attribute is removed. Damages no user code (whitespace only); no corpus hit; RH5044 reports the comment. Rare shape, so it goes to the deferred register.
- **List shape with an interior comment.** `[A /* c */, B] void M()` is not split by the formatter (FMT-STRUCT-028 guard). The one-attribute-per-list rule reports it with no fix (SHARED-ATTR-019), so even under 1A that output is not analyzer-clean. It is outside this issue, which is about placement. Damages no user code; no corpus hit; RH5044 reports the comment. Rare shape, so it goes to the deferred register, unless the lead picks 1C, which covers it.
