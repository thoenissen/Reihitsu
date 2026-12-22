Role: spec author
Commit: 64f135b20c73fd2efa915b8bc8cee984702980ec
Verdict: shape question

No spec and no change doc is written yet; the two answers below decide the requirement's shape. Both issues share both questions.

## thoenissen/Reihitsu#2040

### Changed requirements

_None yet._ Touched by the answers: FMT-SPACE-013 (its example `M( /* four */ a)` gives `M( /* four */a)` changes under 1A and 1B), FMT-SPACE-004, FMT-SPACE-005, FMT-SPACE-006.

### Output questions

**1 · Formatter · the space behind a comment that stands behind an opening bracket**

Input:
```csharp
class C
{
    void P(/* c */ [A] int a)
    {
    }

    void Q(/* c */int a)
    {
    }

    int N(Func<int, int> f, int b = 0)
    {
        N(/* lead */ static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
        N(/* lead */   static (int x) => x + 1);

        return 0;
    }
}
```

Before (`main`): no space behind the comment, whatever the author wrote.
```csharp
    void P(/* c */[A] int a)
    void Q(/* c */int a)

        N(/* lead */static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
```

After, A (recommended): always one space, also where the author wrote none.
```csharp
    void P(/* c */ [A] int a)
    void Q(/* c */ int a)

        N(/* lead */ static (int x) => x + 1);
        N(/* lead */ static (int x) => x + 1);
        N(/* lead */ static (int x) => x + 1);
```

After, B: the author's space is kept as one space; where the author wrote none, none is written.
```csharp
    void P(/* c */ [A] int a)
    void Q(/* c */int a)

        N(/* lead */ static (int x) => x + 1);
        N(/* lead */static (int x) => x + 1);
        N(/* lead */ static (int x) => x + 1);
```

After, C: unchanged from today.

The other side of the boundary. These gaps are the same under A, B, and C, as today: the token behind the comment itself takes no space in front of it, or the gap already gets one space, or the space stands in front of the comment.
```csharp
F(/* c */ );            // today and after: F(/* c */);
F(a /* c */ );          // today and after: F(a /* c */);
typeof /* c */ (int)    // today and after: typeof /* c */(int)
F(a, /* c */b);         // today and after: F(a, /* c */ b);
```
In `F( /* c */ a);` the space in front of the comment stays under every option; only the one behind it is asked about.

Why A: the first parameter or argument then reads like every later one (`F(a, /* c */ b)`), and the output does not depend on how the author typed it.

**2 · Formatter · which opening brackets this covers** (only if 1 is answered A or B; outputs shown for 1A)

Input:
```csharp
class C
{
    [/* c */ Obsolete]
    void M(int a, int[] b)
    {
        if (/* c */ a > 1)
        {
            a = 1;
        }

        var t = (/* c */ a, 2);
        var u = b[/* c */ a];
        int[] r = [/* c */ 1, 2];
        var p = (/* c */ a + 1) * 2;
        var l = new List</* c */ int>();
        M(/* c */ a, b);
    }
}
```

Before (`main`): the space behind each comment is removed (`[/* c */Obsolete]`, `if (/* c */a > 1)`, `M(/* c */a, b);`).

After, A (recommended): every opening bracket, so the input stays as written. The list is complete: every `(`, every `[`, the `<` of a type argument list, a type parameter list, or a function pointer, and the `->` of a pointer member access (`p->/* c */ V`), the one symbol besides the brackets with the same loss.

After, B: only the parentheses and brackets of parameter lists and argument lists, attribute arguments and indexers included; the list is complete.
```csharp
    [/* c */Obsolete]

        if (/* c */a > 1)

        var t = (/* c */a, 2);
        var u = b[/* c */ a];
        int[] r = [/* c */1, 2];
        var p = (/* c */a + 1) * 2;
        var l = new List</* c */int>();
        M(/* c */ a, b);
```

Why A: the comment and the code behind it are the same in each of these places, so one rule for all of them is the least surprising.

### Observed facts behind the questions

`scripts/format.sh` on fixtures outside the repository, LF; a second pass changed nothing.

- The loss occurs exactly where the left token alone asks for no space. Seen for `(` of parameter, argument, attribute-argument, tuple, cast, parenthesized-expression, `if`, `while`, `for`, `foreach`, `using`, `lock`, `switch`, `catch`, `typeof`, `default`, `nameof`, lambda-parameter, and pattern positions; for `[` of element access, indexer, collection expression, list pattern, array size, attribute list, and calling convention; for `<` of type arguments, type parameters, and a function pointer; and for `->`.
- It also occurs behind the closing `*/` of a comment that spans lines (`close */ a` gives `close */a`) and behind the last of several comments.
- `for (/* c */ ; ; )` gives `for (/* c */;;)`; the `;` takes no space in front of it.
- A `/** */` comment behind the bracket is moved onto its own line, so no same-line gap is left; the whitespace behind it is kept.
- A gap with a line break (`M(` line break `/* a */a)`) is left as written, spaced or tight (FMT-SPACE-001).
- Comments behind a prefix operator, `.`, `?.`, `::`, a cast, or `..` are refused as unsupported by existing requirements; those in reach of the questions are not.

### Examples checked

- Question 1 input, its boundary block, and the question 2 input without its last statement `M(/* c */ a, b);`: `scripts/compile-fixture.sh`, all compile (question 1 with an attribute class `A`; the boundary block inside a method); `scripts/format.sh` twice gives the *Before* outputs. `M(/* c */ a, b);` was run as `P2(/* c */ a);`, which loses the space the same way.
- The *After* outputs of 1A, 1B, and 2 are not built, so they are not run.

### Internal choices

- State the rule by its cause, not by a list: the space is removed when the token behind the comment takes no space in front of it, and is decided as the answer gives when only the token in front of the comment asks for none. Alternative: list the brackets.
- Declaring a comment behind an opening bracket unsupported is not offered: it would delete no special case, and a shape that deletes nothing is not declared (`sdd/policy.md`, *Special cases do not grow the source*).

### Follow-up candidates

_None._ The deferred entry `squad/deferred/block-comment-behind-attribute-list-open-bracket.md` asks question 2's `[/* c */ Obsolete]` case; an answer 2A settles it, and the entry is then deleted in this run.

## thoenissen/Reihitsu#1556

The parameter's attribute list is the first line of question 1 (`void P(/* c */ [A] int a)`). The loss does not depend on the attribute list: `void Q(/* c */ int a)` loses the space too. It is not a defect against a spec: FMT-SPACE-004 with FMT-SPACE-013 states today's output. Nothing else is open for this issue; its spec diff waits for the same answers.
