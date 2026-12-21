Role: spec author
Commit: 65d9431
Verdict: shape question

No spec, change doc, or requirement ID is written yet; the answers below decide the shape of the two planned requirements. Every *Before* is the output of `scripts/format.sh --force` on fixtures outside the repository; a second pass changed nothing.

## Changed requirements

_None yet._ Planned on the answers: a new FMT-BREAK requirement for an `orderby` clause's orderings (issue 2105), a new one for the `?`, the `*`, and the type argument list (issue 2106), with FMT-BREAK-031, FMT-BREAK-048, FMT-BREAK-054, FMT-BREAK-015, FMT-INDENT-034, and, on question 6A, FMT-UNSUP-017 updated.

## Examples for the tests

_None yet._

## Examples checked

- Inputs of questions 1 to 5 and the code-fix input of question 6: `scripts/compile-fixture.sh` compiles each.
- The formatter input of question 6: its only error is CS9401 (`unsafe` without `/unsafe`), which hides nothing in the gap itself.
- The *After* blocks are proposals; they were not run.

## Output questions

Questions 1 to 4 belong to thoenissen/Reihitsu#2105, 5 and 6 to thoenissen/Reihitsu#2106. In every example of 1 to 4, `xs` is an `int[]`.

**1 · Formatter · `orderby` — the comma starts the next line**

Two recorded answers point in different directions: an earlier work's answer 11A keeps this line break, while answer 2 of this run joins "as any other short list", and other lists do join it.

Input:
```csharp
var q = from y in xs
        orderby y
        , -y
        select y;
var r = from y in xs
        orderby y
        ,
        -y
        select y;
```

Before (`main`):
```csharp
var q = from y in xs
        orderby y
            , -y
        select y;
var r = from y in xs
        orderby y
            ,
            -y
        select y;
```

After, A (recommended):
```csharp
var q = from y in xs
        orderby y, -y
        select y;
var r = from y in xs
        orderby y, -y
        select y;
```

After, B: the line break in front of the comma stays, only the one behind it is joined.
```csharp
var q = from y in xs
        orderby y
            , -y
        select y;
var r = from y in xs
        orderby y
            , -y
        select y;
```

The neighbour `orderby y descending⏎, -y` is already joined today and stays so in both options.

Why A: the same list would otherwise be laid out differently depending on which side of the comma the author broke the line.

(Touches FMT-BREAK-048 and the decision 11A in `unowned-gap-joins.md`.)

**2 · Formatter · `orderby` — an ordering that itself spans several lines**

Input:
```csharp
var q = from y in xs
        orderby y
                + 1,
        -y, y + 2
        select y;
var r = from y in xs
        orderby y,
        y
        + 1
        select y;
var s = from y in xs
        orderby xs.Count(z =>
                         {
                             return z > y;
                         }), -y
        select y;
```

Before (`main`):
```csharp
var q = from y in xs
        orderby y
                + 1,
            -y, y + 2
        select y;
var r = from y in xs
        orderby y,
            y
            + 1
        select y;
var s = from y in xs
        orderby xs.Count(z =>
                         {
                             return z > y;
                         }), -y
        select y;
```

After, A (recommended): one ordering per line, under the first one, as an argument list does today.
```csharp
var q = from y in xs
        orderby y
                + 1,
                -y,
                y + 2
        select y;
var r = from y in xs
        orderby y,
                y
                + 1
        select y;
var s = from y in xs
        orderby xs.Count(z =>
                         {
                             return z > y;
                         }),
                -y
        select y;
```

After, B: joined all the same.
```csharp
var q = from y in xs
        orderby y
                + 1, -y, y + 2
        select y;
var r = from y in xs
        orderby y, y
                   + 1
        select y;
var s = from y in xs
        orderby xs.Count(z =>
                         {
                             return z > y;
                         }), -y
        select y;
```

After, C: unchanged from today; a clause with such an ordering is not joined.

The other side of the boundary: when every ordering fits on one line, the clause is joined, `orderby y, -y`, in all three options. A line break inside an ordering that the formatter removes anyway (`-⏎y`) does not count as spanning lines.

Why A: joined behind `+ 1,` or `}),` the next ordering is easy to miss, and the same code in an argument list already looks like A.

(Touches FMT-BREAK-013, FMT-BREAK-063, FMT-INDENT-034.)

**3 · Formatter · `orderby` — a comment or a directive behind the comma keeps the line break**

The line break itself has to stay. Open is what the other orderings of the clause do. That such a comment stays supported is already decided.

Input:
```csharp
var q = from y in xs
        orderby y, // c
        -y,
        y + 2
        select y;
var r = from y in xs
        orderby y,
#if DEBUG
        y + 2,
#endif
        -y
        select y;
```

Before (`main`):
```csharp
var q = from y in xs
        orderby y, // c
            -y,
            y + 2
        select y;
var r = from y in xs
        orderby y,
#if DEBUG
        y + 2,
#endif
            -y
        select y;
```

After, A (recommended): one ordering per line, under the first one, as an argument list does today.
```csharp
var q = from y in xs
        orderby y, // c
                -y,
                y + 2
        select y;
var r = from y in xs
        orderby y,
#if DEBUG
        y + 2,
#endif
                -y
        select y;
```

After, B: every other line break is joined, and the kept line stays where it is today.
```csharp
var q = from y in xs
        orderby y, // c
            -y, y + 2
        select y;
var r = from y in xs
        orderby y,
#if DEBUG
        y + 2,
#endif
            -y
        select y;
```

The other side of the boundary: `orderby y, /* c */ -y` on one line is unchanged in both options.

Why A: a clause that cannot be one line reads best with its orderings under each other, and it matches question 2A.

(Touches FMT-BREAK-001, FMT-INDENT-034.)

**4 · Formatter · `orderby` — the joined line is longer than 150 characters**

Input:
```csharp
var q = from y in xs
        orderby y ascending,
        xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(),
        xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
        select y;
```

Before (`main`):
```csharp
var q = from y in xs
        orderby y ascending,
            xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(),
            xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
        select y;
```

After, A (recommended): joined whatever its length.
```csharp
var q = from y in xs
        orderby y ascending, xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(), xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
        select y;
```

After, B: one ordering per line, under the first one, when the author wrapped the clause and the joined line would exceed the maximum line length.
```csharp
var q = from y in xs
        orderby y ascending,
                xs.Where(z => z > y).OrderBy(z => z).Select(z => z + y).Concat(xs).Distinct().Count(),
                xs.Where(z => z < y).Select(z => z - y).Distinct().Count() descending
        select y;
```

The other side of the boundary: a clause that fits is joined in both options.

Why A: no other join looks at the line length today, so B would be the first; wrapping long lines is separate work that can then cover every construct alike. If long `orderby` clauses matter to you before that work, pick B.

(Answer 2 of the run says "joined", but gives "short list" as its reason, which does not reach this clause.)

**5 · Formatter · the type arguments of a generic method call on the next line**

Answer 3 names the type argument list with the reason "it is one type". A method call's type arguments are the same list, but the name in front of them is a method, not a type.

Input:
```csharp
var a = Array.Empty
    <int>();
var b = xs.OfType
    <int>().ToList();
F(Array.Empty
    <int>());
```

Before (`main`): inside an argument list it is already joined, elsewhere it is not.
```csharp
var a = Array.Empty
    <int>();
var b = xs.OfType
    <int>().ToList();

F(Array.Empty<int>());
```

After, A (recommended):
```csharp
var a = Array.Empty<int>();
var b = xs.OfType<int>().ToList();

F(Array.Empty<int>());
```

After, B: unchanged from today.

The neighbours on the type side are joined in both options, as answered: `new List<int>()`, `typeof(Dictionary<,>)`, `List<int>.Enumerator e`, a base type, an attribute's name.

Why A: `<int>` on its own line reads as a comparison, and the same call is already joined inside an argument list.

(Touches FMT-BREAK-015, FMT-BREAK-020.)

**6 · Formatter · a comment or a directive in front of the `?`, the `*`, or the `<` (declare unsupported?)**

Input:
```csharp
var a = (int /* c1 */ ?)o;
var b = sizeof(int /* c2 */ *);
var c = new List /* c3 */ <int>();
var d = new List // c4
    <int>();
var e = new List
#if DEBUG
    <int>();
#else
    <long>();
#endif
```

Before (`main`):
```csharp
var a = (int /* c1 */?)o;
var b = sizeof(int /* c2 */ *);
var c = new List /* c3 */<int>();
var d = new List // c4
    <int>();
var e = new List
#if DEBUG
    <int>();
#else
    <long>();
#endif
```

After, A (recommended): the file is left unchanged, also when the comment stands on one line, and the CLI reports the first such place and exits with code 2:

`error: <file>(<line>,<column>): unsupported syntax: <reason>. The file was left unchanged.`

| Place | Reason |
|---|---|
| In front of the `?` of a nullable type | `a comment or directive in front of the ? of a nullable type` |
| In front of the `*` of a pointer type | `a comment or directive in front of the * of a pointer type` |
| In front of the `<` of a type argument list | `a comment or directive in front of the < of a type argument list` |

The table is complete. No code fix that formats such code is offered any more; for example, RH5403 (statement must not be on a single line) on `if (b) { return Array.Empty /* c */ <int>(); }` is offered today and would not be (that example only with 5A). It would be declared in this work.

After, B: unchanged from today; the line break stays only where a comment or a directive stands in the gap.

The other sides of the boundary: `new List</* c */ int>()`, with the comment behind the `<`, stays formatted in both options. `int /* c */ ? n = null;` and `int /* c */ ? Get()`, in a declaration's type, are already refused today, with their present reasons.

Why A: it is what you chose for the array brackets, the `.` of a name, and every similar place, and no `<int>` is left alone on a line.

Special cases it saves: the check that each of the three joins would need for a comment or a directive in front of it.

(Escalation 10; touches FMT-UNSUP-017, FMT-UNSUP-004, FMT-UNSUP-024, SHARED-FIX-010.)

### Cases already decided, not asked

| Case | Output | Decided by |
|---|---|---|
| `orderby y,⏎-y`, also with a blank line behind the comma, with more orderings, or with `ascending`/`descending` | `orderby y, -y` | answer 2; FMT-BREAK-030 for the blank line |
| `orderby y descending⏎, -y` | joined | FMT-BREAK-048 |
| A comment behind an ordering's comma is supported | not refused | FMT-UNSUP-009 and FMT-UNSUP-017 with its example `orderby y, /* c5 */ -y` |
| A comment or directive in front of a comma on a later line | refused | FMT-UNSUP-009 |
| `int⏎?`, `int[]⏎?`, `int⏎*`, `int*⏎*`, `List⏎<int>`, `Dictionary⏎<,>` in a local, a field, a member, a cast, `typeof`, `sizeof`, `default`, `as`, `is`, a base type, an attribute's name, a using alias | joined | answer 3 |
| The same gaps inside a list element or a constraint | joined today, stays | FMT-BREAK-015, FMT-BREAK-037 |
| `o is int⏎? 1 : 2` | the `?` of a conditional expression, not of a type | FMT-BREAK-018 |
| `int * p` written on one line | keeps its space | FMT-BREAK-031; no join, no change |
| A type parameter list (`class G⏎<T>`, `void N⏎<T>()`), a function pointer's `*` and `<` (`delegate⏎*<int, void>`) | stay as written | answer 3: the list of three gaps is complete |

## Internal choices

- Two requirements, one per issue, rather than widening FMT-BREAK-048 and FMT-BREAK-054: each has its own reason and boundary.
- Each gap is decided by the node that owns the token — the `?` of a nullable type, the `*` of a pointer type, the `<` of a type argument list — not by token kind or by where the type stands.
- On 2A or 3A, the column of the later orderings becomes a requirement of `indentation.md` of its own, instead of an exception inside FMT-INDENT-034.
- On 6A, three rows in FMT-UNSUP-017, no new FMT-UNSUP requirement.

## Follow-up candidates

- A line break inside a function pointer type's head is kept: `delegate⏎*<int, void> p`, `delegate*⏎<int, void> q`, `delegate* unmanaged⏎<int, void> r`, `delegate*⏎unmanaged<int, void> s`, `delegate* unmanaged⏎[Cdecl]<int, void> t`. Question: join each (`delegate*<int, void> p`, recommended) or keep. Damages no code; no corpus hit (`src/` and `thoenissen/Scruffy` searched).
- A line break in front of a type parameter list is kept, also on a type and a delegate (`class G⏎<T>`, `delegate void D⏎<T>();`). Already in the deferred register as `line-break-before-type-parameter-list.md`, which names only a method: a sighting to add. No corpus hit.
