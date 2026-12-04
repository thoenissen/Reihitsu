Role: spec author
Commit: 11c84dd
Verdict: shape question

The issue itself is the question that decides the shape. As filed, thoenissen/Reihitsu#2050 asks one question: should RH5111's fix be withheld only for a comment or directive in the span the fix joins? The answer decides whether any spec diff exists at all. With A, nothing changes. With B or C, RH5111-005's second paragraph and its last example change. A second part of the question is whether the narrowing is a principle, holding for every construct kind and for directives and disabled text as well as comments, or holds only for the issue's case. That part is an output question too. So I wrote only the question and its inputs. No change doc or spec diff was written yet. I will write both once on the answer.

I have no prompt hints to ignore. The lead's prompt carried no intended fix or verdict.

## Changed requirements

_None yet._ With B, RH5111-005 changes; it is the only requirement affected. The first paragraph, which covers reporting, stays as it is. The second paragraph would say that the fix is withheld only for a comment or directive in the two gaps around the `=`. It would also say that every other comment or directive is left to the formatter's refusal (SHARED-FIX-010), which already withholds the fix for a comment in a variable declaration outside its value (FMT-UNSUP-004). The last example (`other = N(1, #if DEBUG …`) would flip from "no fix" to a fix result.

## Examples for the tests

None yet. Fixtures 01, 03, 04, 08, 11, 12, 13 and 15 below seed the tests for RH5111-005 once the answer is in.

## Examples checked

All fixtures are under `/tmp/rh5111/` (outside the repository).

- `scripts/apply-fix.sh RH5111 /tmp/rh5111/today` and `/tmp/rh5111/more` on 11c84dd: every fixture is reported. Fixtures 01–08 and 11, 12, 13 and 15 get `no-fix-offered`. Fixtures 09, 10 and 14, where the comment is behind the `;`, get `fixed`.
- To get the "after" of reading B, I made a scratch copy of the tree in `/tmp/rh5111/repo` (made with `git archive`, outside the repository and not committed). In that copy, the guard checks only the trivia between the token in front of the `=` and the value's first token. `apply-fix.sh` from that copy gives: `fixed` for 01–10, 12, 14 and 15, and `no-fix-offered` for 11 (the formatter refuses it, FMT-UNSUP-004) and 13 (a comment in the span). Every fix converges in 1 iteration under LF and CRLF, and every result compiles.
- `scripts/format.sh` (whole document) on copies of 01–08, 12 and 15 shows the construct laid out the same way as in the fix results under B. Fixture 12 checked: the formatter also moves `2` to column 18, under `1`, and leaves the disabled `3,` where it is. The rest of the document differs, because the fix leaves the code around the construct as written (SHARED-FIX-006).
- `scripts/compile-fixture.sh` on both directories: every fixture compiles except 06, which fails with CS0592 (`Obsolete` on a parameter). Fixture 06 is not used below.

## Output questions

**1 · RH5111 · Assignments must have proper line breaks — fix for a construct that holds a comment or directive outside the joined gaps**

Today, the fix is withheld when a comment or directive stands anywhere in the reported construct. The fix itself joins only the gap between the target and `=` and the gap between `=` and the value. In every option below, a comment or directive inside those two gaps still withholds the fix.

Input (the issue's case: a comment inside the assigned initializer):
```csharp
class C
{
    C Inner { get; set; }
    int X { get; set; }

    void M()
    {
        var c = new C
        {
            {|RH5111:Inner =
            { // c
                X = 1
            }|}
        };
    }
}
```

Before (`main`): no fix offered. The diagnostic stays. Formatting the document joins the brace to `Inner =`.

After, A: no fix offered. The diagnostic stays (unchanged).

After, B (recommended), and C:
```csharp
class C
{
    C Inner { get; set; }
    int X { get; set; }

    void M()
    {
        var c = new C
        {
            Inner = { // c
                        X = 1
                    }
        };
    }
}
```

Neighbouring shapes, each shown with today's output (no fix offered in every one) and its output under B. The list is complete for the kinds the guard distinguishes: a comment, a directive, or disabled text, standing in the value, in the target, or elsewhere in a property, parameter, or enum member.

A directive inside the value:
```csharp
class C
{
    void M()
    {
        int x;
        {|RH5111:x =
            N(1,
#if DEBUG
#endif
              2)|};
    }

    int N(int a, int b) => a + b;
}
```
Before: no fix offered. A: no fix offered. C: no fix offered. B:
```csharp
class C
{
    void M()
    {
        int x;
        x = N(1,
#if DEBUG
#endif
              2);
    }

    int N(int a, int b) => a + b;
}
```

Code an `#if` excludes, inside the value:
```csharp
class C
{
    void M()
    {
        var {|RH5111:x =
            N(1,
#if NEVER
              3,
#endif
              2)|};
    }

    int N(int a, int b) => a + b;
}
```
Before: no fix offered. A: no fix offered. C: no fix offered. B (`2` moves under `1`, where formatting the document puts it, and the excluded line stays as written):
```csharp
class C
{
    void M()
    {
        var x = N(1,
#if NEVER
              3,
#endif
                  2);
    }

    int N(int a, int b) => a + b;
}
```

A comment in a lambda that is the value:
```csharp
using System;

class C
{
    void M()
    {
        Action a;
        {|RH5111:a =
            () =>
            {
                // c
                M();
            }|};
    }
}
```
Before: no fix offered. A: no fix offered. B and C:
```csharp
using System;

class C
{
    void M()
    {
        Action a;
        a = () =>
            {
                // c
                M();
            };
    }
}
```

A comment in the target:
```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        {|RH5111:A[/* i */ 0]
            = 1|};
    }
}
```
Before: no fix offered. A: no fix offered. B and C (formatting the document removes the space behind the comment in the same way):
```csharp
class C
{
    int[] A = new int[2];

    void M()
    {
        A[/* i */0] = 1;
    }
}
```

A comment in a property's accessor list (the fix formats the whole property, as formatting the document does):
```csharp
class C
{
    {|RH5111:int P { get; /* c */ set; }
        = 5;|}
}
```
Before: no fix offered. A: no fix offered. B and C:
```csharp
class C
{
    int P
    {
        get; /* c */
        set;
    } = 5;
}
```

Both sides of the boundary, the same under A, B, and C. A comment in a gap around the `=` keeps the fix withheld:
```csharp
class C
{
    void M()
    {
        int z;
        {|RH5111:z = /* c */
            2|};
    }
}
```
No fix offered.

A comment behind the `;`, outside the construct, keeps the fix, as it does today:
```csharp
class C
{
    void M()
    {
        int x;
        {|RH5111:x =
            1|}; // c
    }
}
```
```csharp
class C
{
    void M()
    {
        int x;
        x = 1; // c
    }
}
```

The formatter refuses a comment between a declaration's type and its name, so no fix is offered there under A, B, or C:
```csharp
class C
{
    void N()
    {
        int /* t */ {|RH5111:x
            = 1|};
    }
}
```
No fix offered.

Options in words:
- **A**: keep today's guard.
- **B** (recommended): withhold the fix only for a comment, directive, or excluded code in the two gaps around the `=`. This holds for every construct kind RH5111 reports. Anywhere else, the fix is offered wherever the formatter formats the construct.
- **C**: like B for comments only. A directive or excluded code anywhere in the construct still withholds the fix.

Why B: the fix lays the construct out exactly as formatting the document does, and that layout keeps every comment and directive outside the joined gaps with its code. A wider guard withholds a fix that is safe, and the IDE then shows RH5111 without a fix on code the formatter changes.

## Internal choices

- I handed over a shape question instead of a full draft. With A the run writes no spec, and B and C produce different diffs. The alternative was a full draft on B, which an answer of A or C would throw away.
- If B: I would state the guard as "trivia from the end of the token in front of the `=` through the start of the value's first token". That is the trivia of the two gaps the fix joins. Every other comment or directive would be left to SHARED-FIX-010 (FMT-UNSUP-004 for a declarator's own comments), with no list of positions. RH5111-005's sentence about the declarator's leading and trailing trivia becomes redundant under that rule, because FMT-UNSUP-004 refuses those comments when FindUnsupportedSyntax is asked about the declaration (fixture 11). The alternative is to keep the declarator sentence as a second, local guard.
- If B or C: no rule page change. `documentation/rules/RH5111.md` does not describe when the fix is withheld (role file, step 4: a withheld or offered fix in a corner case does not change the page).

## Follow-up candidates

_None._ I checked RH5102 as a possible sibling: a comment inside a lambda argument. RH5102 does not report that input (`no-diagnostic`), so it is not a candidate.
