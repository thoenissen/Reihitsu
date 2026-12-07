Role: spec author
Commit: 3c3e95f
Verdict: #2060: shape question; #2061: spec written (no change needed; FMT-BREAK-022 on `main` already states the maintainer's answer)

## thoenissen/Reihitsu#2060

Both issue bodies have a `Cause` section that names a suspected mechanism (rewriter order). It is a suspected cause, so I ignored it. Nothing below depends on it.

### Shape question (asked before the full draft)

The issue asks only about argument lists. The draft depends on two things that change visible output: (1) whether the list returns to one line at all (A or B), and (2) whether the answer also covers the two other lists that FMT-BREAK-012 lays out the same way as an argument list: the parameter list (a default value) and the attribute argument list. Today all three behave the same way. Each keeps one element per line after a member-access join inside an element. I checked this by running whole-document formatting (inputs below), under LF and CRLF. A second pass changes nothing.

The input class is complete as stated. It is the gaps of a member access that the phase joins inside a list element:
- the gap behind a link's `.`, `?.`, or `!.`, which is the name that FMT-BREAK-020 rejoins: `e.⏎B`;
- the gap in front of the operator of a chain's first link (SHARED-CHAIN-003): `e⏎.B`, `e⏎?.B`;
- a break inside a link operator in front of the first link (SHARED-CHAIN-006, then SHARED-CHAIN-003): `e?⏎.B`, `e⏎!.B`.

I also ran these other joins inside an argument, and each already returns its list to one line today:
- FMT-BREAK-015: `out⏎var`, a named argument;
- FMT-BREAK-016/047: assignment;
- FMT-BREAK-039: `Id⏎(1)`;
- FMT-BREAK-040: `arr⏎[0]`, `arr!⏎[0]`;
- FMT-BREAK-041: lambda `=>` on either side, `static`, `await`, `is`, `not`, a cast, `new`;
- FMT-BREAK-049: `is >⏎1`;
- FMT-BREAK-050: prefix `-`;
- FMT-BREAK-052: `default(System.⏎String)`;
- FMT-BREAK-053: `y⏎++`;
- FMT-BREAK-054: `new int⏎[1]`;
- FMT-BREAK-056: `is int⏎q`;
- FMT-BREAK-059: `Id(1⏎)`.

The bracketed argument list of an element access (`e[e.⏎B, y]`) and a conditional expression (`c ? e.⏎B : 1`) already become one line today, through FMT-BREAK-014 and FMT-BREAK-039's second bullet. So the member-access join is the only join inside a list element that still keeps a FMT-BREAK-012 list wrapped.

**1 · Formatter, argument list: a member access split inside one argument**

Input:
```csharp
class E
{
    public int B;
}

class C
{
    int x;

    void M(int a, int b)
    {
    }

    void N(E e, int y)
    {
        M(e.
            B, y);
        M(e
            .B, y);
        M(e
            ?.B ?? 0, y);
        M(x = e.
            B, y);
        M(x =
            e
            .B, y);
    }
}
```

Before (`main`):
```csharp
        M(e.B,
          y);
        M(e.B,
          y);
        M(e?.B ?? 0,
          y);
        M(x = e.B,
          y);
        M(x = e.B,
          y);
```

After, A (recommended):
```csharp
        M(e.B, y);
        M(e.B, y);
        M(e?.B ?? 0, y);
        M(x = e.B, y);
        M(x = e.B, y);
```

After, B: the output under Before, unchanged.

Why A: every other line break that the formatter removes inside an argument already returns the list to one line. That includes `M(e.G⏎(), y)` and the same member access inside a conditional expression. Only the member access still keeps the list wrapped.

**2 · Formatter, parameter list and attribute arguments: a member access split inside one element** (applies only if 1 is answered A)

Input:
```csharp
using System;

class A : Attribute
{
    public A(int a, int b)
    {
    }
}

class K
{
    public const int V = 1;
}

class C
{
    [A(K.
        V, 1)]
    void P(int a = K
        .V, int b = 0)
    {
    }
}
```

Before (`main`):
```csharp
    [A(K.V,
       1)]
    void P(int a = K.V,
           int b = 0)
    {
    }
```

After, A (recommended): the same as for argument lists:
```csharp
    [A(K.V, 1)]
    void P(int a = K.V, int b = 0)
    {
    }
```

After, B: argument lists only. The output under Before stays unchanged here.

Why A: the formatter lays out argument lists, parameter lists, and attribute argument lists by one shared rule. Option B would give the same wrap two different layouts depending on the kind of list.

The other side of the boundary (shown so the answer cannot be read two ways). These inputs are unchanged under every option above:
```csharp
        M(e.F
            .G(), y);
        M([e.
            B, y], y);
        M(e.G
            (), y);
```
gives today, and keeps:
```csharp
        M(e.F
           .G(),
          y);
        M([
              e.B,
              y
          ],
          y);
        M(e.G(), y);
```
- In the first input, the line break in front of `.G()` remains after formatting. A wrapped chain keeps its wrap (SHARED-CHAIN-002, SHARED-CHAIN-005), so the argument spans two lines.
- In the second input, the collection expression is judged on its lines as written. This is the maintainer's answer B on thoenissen/Reihitsu#2061, stated in FMT-BREAK-022.
- In the third input, the list is already joined today.

The lists the questions name are complete: they are the three lists FMT-BREAK-012 lays out. The bracketed argument list of an element access already becomes one line (FMT-BREAK-014).

### Changed requirements
None yet. The full draft waits for the answers to 1 and 2.

### Examples for the tests
None yet.

### Examples checked
- Question inputs (`args.cs`, `siblings.cs`, `boundary.cs` in a fixture directory outside the repository):
  - `scripts/compile-fixture.sh`: 3 of 3 compile.
  - `scripts/format.sh`, run twice: the output matches Before and the boundary block above, and the second pass makes no change.
  - The same inputs converted to CRLF format to the same lines.
- Reading A outputs:
  - `scripts/compile-fixture.sh`: 2 of 2 compile.
  - `scripts/format.sh` on them today changes nothing, apart from the final newline. So A's one-line form is already a fixed point.

### Output questions
1 and 2 above.

### Internal choices
- Spec shape I plan to write if the answer is A:
  - a new requirement FMT-BREAK-061, built like FMT-BREAK-047, stating that a member-access join inside an element does not make the list multi-line;
  - add the member-access joins to the "judged once … joined" sentence of FMT-BREAK-012 (and of FMT-BREAK-014, for consistency);
  - add a cross-reference in FMT-BREAK-020.
  - The alternative is to only extend FMT-BREAK-012's sentence. I rejected it because a separate requirement gives the tests a tag of their own and states the boundary (a chain that stays wrapped) with examples on both sides.
- If the answer to 1 is B, FMT-BREAK-012 instead gets a clarification that the member-access join counts. That case needs no change doc.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2061

The maintainer's answer B is recorded in the issue body: a collection expression is judged on its lines as written. FMT-BREAK-022 (`sdd/specs/formatter/line-breaks.md`) already states it in its first bullet. That bullet names the joins of FMT-BREAK-016, FMT-BREAK-015, FMT-BREAK-020, and FMT-BREAK-041 (`new`). The issue's inputs are already in examples:
- FMT-BREAK-022's last-but-one example: `[x⏎+= 1, y]`, `[Ov(out⏎var z), y]`, `[e.⏎B, y]`;
- FMT-BREAK-047's second example: `M([x⏎+= 1, y], y)`;
- FMT-BREAK-046's "On one line" bullet: an array initializer judged on the lines the other rules leave.

`[new⏎E(), y]` and `[x.⏎GetHashCode(), y]` are covered by the bullet's text (FMT-BREAK-041 `new`, FMT-BREAK-020) but are not shown in an example. That is enough for a test to tag FMT-BREAK-022.

Whole-document formatting of the issue's six inputs today gives exactly the issue's Before output, and a second pass changes nothing.

No spec change is needed. Whether each input is covered by a test under both line endings is the test implementer's coverage-first check (`squad/coverage-first.md`). FMT-BREAK-022 is tagged in 10 test files; I did not check them input by input.

### Changed requirements
None.

### Examples for the tests
FMT-BREAK-022 (the example "written over several lines only at a gap this phase joins"), FMT-BREAK-047 (second example, last statement), FMT-BREAK-046.

### Examples checked
The issue's six inputs, run through `scripts/format.sh` twice: the output matches the issue's Before, and the second pass is stable.

### Output questions
_None._ The maintainer already answered it (B).

### Internal choices
_None._

### Follow-up candidates
_None._

## Whole run
No spec file changed, so the architecture tests were not run.
