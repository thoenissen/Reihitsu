Role: spec author
Commit: 465df1534 (production code as on `dedcf31`)
Verdict: shape question

No change doc, spec, rule page, or ledger line is written yet: the answers below decide the shape of the rule's requirements and of FMT-SPACE-013, FMT-SPACE-014, and FMT-SPACE-045. No input of this run carried an intended fix.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

Fixtures outside the repository: 151 files with one comment gap each, 24 control files, and the input and every changed output of the six questions below (19 files).

- `scripts/compile-fixture.sh`: everything compiles except seven of the 151 one-gap files that use pointers (`p->`, `*p`, `&a`, `int*`). Their only error is CS9401, because the script does not compile with `/unsafe`, so they are parsed only. No code block of a question below uses a pointer.
- `scripts/format.sh --force`: the "Before" texts and the table at the end are its output. The 151 files were formatted twice; the second run changed nothing.
- `scripts/apply-fix.sh --diagnostics-only`, RH6001 to RH6024: **no diagnostic for any of the 151 one-gap files**, glued or spaced, and none for a gap that touches a comment in the question files. Control: the same runs report the spacing errors of the control files that hold no comment (`a ++;`, `int ? x`, and others).
- RH5104 reports 145 of the 151 files, whatever the spacing, because the comment shares its line with code. The six it does not report are a comment behind `#endregion` and behind `#if`/`#endif`, three `/** */` or `///` comments that document a declaration, and the interpolation of a multi-line raw string. RH5038 also reports the comments inside argument lists.

## Output questions

Common to all six questions:

- The new rule takes the next free ID, RH6025; working title "Comments must not touch code". Today no spacing rule reports any of these comments (RH5104 does, for a different reason).
- "After" is the code the new rule's fix writes, and what the formatter writes unless it refuses the file. A comment whose line is unchanged is not reported; every other comment is reported.
- An exception covers one side of a comment, as with `(` and `,`. The exempt side is never reported, with or without a space, so `M( /* c */ a)` stays unreported.
- Decided already and the same in every option: `M(/* c */1)` becomes `M(/* c */ 1)`, `M(a/* c */, b)` becomes `M(a /* c */, b)`, `M(a,/* c */b)` becomes `M(a, /* c */ b)`, `a/* c */+ b` becomes `a /* c */ + b`, and `int x = 1;// c` becomes `int x = 1; // c`.

### 1 · RH6025 · Comments must not touch code — comments next to `[`, `<`, `)`, `]`, `>`

Input:

```csharp
[/* c */Obsolete/* d */]
void G</* c */T/* d */>(int x/* d */)
{
}

void R(int a, int b, int[] v)
{
    M(/* c */a, b/* d */);
    M(/* c */);
    a = v[/* c */a/* d */];
    v = [/* c */1, a/* d */];
    G</* c */int/* d */>(1);
}
```

Before (`main`): not reported. The formatter writes:

```csharp
[/* c */ Obsolete/* d */]
void G</* c */ T/* d */>(int x/* d */)
{
}

void R(int a, int b, int[] v)
{
    M(/* c */ a, b/* d */);
    M(/* c */);
    a = v[/* c */ a/* d */];
    v = [/* c */ 1, a/* d */];
    G</* c */ int/* d */>(1);
}
```

After, A (recommended) — every opening and closing bracket is an exception, like `(`:

```csharp
[/* c */ Obsolete /* d */]
void G</* c */ T /* d */>(int x /* d */)
{
}

void R(int a, int b, int[] v)
{
    M(/* c */ a, b /* d */);
    M(/* c */);
    a = v[/* c */ a /* d */];
    v = [/* c */ 1, a /* d */];
    G</* c */ int /* d */>(1);
}
```

After, B — the opening brackets are exceptions, the closing ones are not:

```csharp
[/* c */ Obsolete /* d */ ]
void G</* c */ T /* d */ >(int x /* d */ )
{
}

void R(int a, int b, int[] v)
{
    M(/* c */ a, b /* d */ );
    M(/* c */ );
    a = v[/* c */ a /* d */ ];
    v = [/* c */ 1, a /* d */ ];
    G</* c */ int /* d */ >(1);
}
```

After, C — only `(` and `,` are exceptions:

```csharp
[ /* c */ Obsolete /* d */ ]
void G< /* c */ T /* d */ >(int x /* d */ )
{
}

void R(int a, int b, int[] v)
{
    M(/* c */ a, b /* d */ );
    M(/* c */ );
    a = v[ /* c */ a /* d */ ];
    v = [ /* c */ 1, a /* d */ ];
    G< /* c */ int /* d */ >(1);
}
```

The bracket list is complete: `(`, `[`, and the `<` of type arguments, type parameters, and function pointers in front of a comment; `)`, `]`, and `>` behind one. Braces are on the other side of the boundary and are no exception in any option: the fix turns `new[] {/* c */1/* d */}` into `new[] { /* c */ 1 /* d */ }`, because code next to a brace has a space too.

Why A: a bracket encloses a comment as it encloses code, and the formatter already writes `M(/* c */)` and `M(a /* c */)`.

Touches FMT-SPACE-004, FMT-SPACE-005, FMT-SPACE-013, FMT-SPACE-045. B and C also change the formatter, which today removes the space in front of `)`, `]`, and `>` behind a comment.

### 2 · RH6025 · Comments must not touch code — a comment in front of `;`

Input:

```csharp
M(a)/* c */;
L:/* c */;

for (/* c */;;)
{
    return/* c */;
}
```

Before (`main`): not reported. The formatter refuses the file: `unsupported syntax: a comment in front of the ; of a statement. The file was left unchanged.` It formats a file that holds only the `for` line or only the `L:` line: `for (/* c */;;)` stays, and `L:/* c */;` becomes `L: /* c */ ;`.

After, A (recommended) — a `;` is an exception, like `,`:

```csharp
M(a) /* c */;
L: /* c */ ;

for (/* c */;;)
{
    return /* c */;
}
```

After, B — a `;` is no exception:

```csharp
M(a) /* c */ ;
L: /* c */ ;

for (/* c */ ;;)
{
    return /* c */ ;
}
```

The `;` of an empty statement behind a label is no exception in either option, because it has a space in front of it without a comment too (`L: ;`). In both options, the formatter keeps refusing the files it refuses today; the rule and its fix still work on them. The same goes for the `;` of a declaration (`int x = 1/* c */;`, `get/* c */;`, `class C/* c */;`).

Why A: a semicolon belongs to the code in front of it, as a comma does.

Touches FMT-SPACE-004, FMT-SPACE-042, FMT-SPACE-045.

### 3 · RH6025 · Comments must not touch code — tokens that are written without a space next to them

Input:

```csharp
a = s/* c */./* c */Length;
s = s/* c */?.Trim();
a/* c */++;
a = -/* c */b;
M/* c */(a);
a = v/* c */[0];
o = typeof/* c */(int);
G/* c */<int>();
M(a/* c */: 1);
v = v[1/* c */../* c */2];
global/* c */::/* c */System.Console.WriteLine();
```

Before (`main`): not reported. The formatter leaves the `?.`, `typeof`, and `a/* c */: 1` lines as written, and `s/* c */.Length` too. It refuses a file that holds any of the other lines, or a comment behind the `.`, for example: `unsupported syntax: a comment or directive between a . and its member name. The file was left unchanged.`

After, A (recommended) — the side on which such a token takes no space next to code is an exception:

```csharp
a = s /* c */./* c */ Length;
s = s /* c */?.Trim();
a /* c */++;
a = -/* c */ b;
M /* c */(a);
a = v /* c */[0];
o = typeof /* c */(int);
G /* c */<int>();
M(a /* c */: 1);
v = v[1 /* c */../* c */ 2];
global /* c */::/* c */ System.Console.WriteLine();
```

After, B — no such token is an exception:

```csharp
a = s /* c */ . /* c */ Length;
s = s /* c */ ?.Trim();
a /* c */ ++;
a = - /* c */ b;
M /* c */ (a);
a = v /* c */ [0];
o = typeof /* c */ (int);
G /* c */ <int>();
M(a /* c */ : 1);
v = v[1 /* c */ .. /* c */ 2];
global /* c */ :: /* c */ System.Console.WriteLine();
```

The lines are examples of one rule, not a complete list. It also covers `->`, the prefix operators `!`, `+`, `&`, `*`, `++`, and `--`, the `?` of `int?`, the `!` behind an expression, the `(` or `[` behind `new`, `default`, `this`, or a method's name, and the `:` of `[return: A]`. On the other side of the boundary, a token that has a space next to code is no exception: a binary operator, `=`, `=>`, the `:` of a base list, and the `..` of `[.. v]` on its right. A `..` directly behind a bracket starts its value and gets the space too: `v[/* c */..2]` becomes `v[/* c */ ..2]`, as the formatter already writes it.

Why A: it is the reason behind `(` and `,` applied to every token, and the formatter already writes `s /* c */.Length`, `typeof /* c */(int)`, and `M(a /* c */: 1)`.

Touches FMT-SPACE-006, FMT-SPACE-007, FMT-SPACE-013, FMT-SPACE-019, FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-036, FMT-SPACE-040, FMT-SPACE-043, FMT-SPACE-045. B also changes the formatter, which today removes the space between the comment and such a token.

### 4 · RH6025 · Comments must not touch code — tokens where the formatter keeps the author's spacing

Without a comment, the formatter keeps both `(int)b` and `(int) b`, `~C()` and `~ C()`, `case 1:` and `case 1 :`, and `L:` and `L :`. The reason in question 3 therefore does not decide these four.

Input:

```csharp
~/* c */C()
{
}

void R(int a, int b)
{
    switch (a)
    {
        case 1/* c */:
            break;
    }

    a = (int)/* c */b;
    goto L;
    L/* c */: M(a);
}
```

Before (`main`): not reported. The formatter refuses a file with the cast line: `unsupported syntax: a comment or directive between a cast and its operand. The file was left unchanged.` It leaves the other three as written.

After, A (recommended) — `~` and a label's `:` are exceptions, the `)` of a cast is not:

```csharp
~/* c */ C()
{
}

void R(int a, int b)
{
    switch (a)
    {
        case 1 /* c */:
            break;
    }

    a = (int) /* c */ b;
    goto L;
    L /* c */: M(a);
}
```

After, B — none of them is an exception:

```csharp
~ /* c */ C()
{
}

void R(int a, int b)
{
    switch (a)
    {
        case 1 /* c */ :
            break;
    }

    a = (int) /* c */ b;
    goto L;
    L /* c */ : M(a);
}
```

Why A: `~C` and `case 1:` are the usual forms, so the label reads like `M(a /* c */: 1)`, while a cast is written both ways and gets the rule's normal space.

Touches FMT-SPACE-002, FMT-SPACE-013.

### 5 · RH6025 · Comments must not touch code — the braces and the format colon of an interpolation

Input:

```csharp
s = $"{/* c */a/* d */}";
s = $"{a/* c */:N2}";
```

Before (`main`): not reported. The formatter leaves both lines as written; it keeps the author's spacing at these braces and this colon without a comment too.

After, A (recommended) — both braces and the format colon are exceptions:

```csharp
s = $"{/* c */ a /* d */}";
s = $"{a /* c */:N2}";
```

After, B — they are no exceptions:

```csharp
s = $"{ /* c */ a /* d */ }";
s = $"{a /* c */ :N2}";
```

A comment further inside an interpolation is treated like one in other code in both options: `$"{a/* c */+ b}"` becomes `$"{a /* c */ + b}"`, and `$"{a/* c */,5}"` becomes `$"{a /* c */,5}"`. A raw or verbatim interpolated string behaves alike.

Why A: `{` and `}` enclose the value as brackets do, and `{ a }` is not how interpolations are usually written.

Touches FMT-SPACE-002, FMT-SPACE-009, FMT-SPACE-013.

### 6 · RH6025 · Comments must not touch code — a comment behind a comma that takes no space

Input:

```csharp
s = $"{a,/* c */5}";
o = typeof(int[,/* c */]);
```

Before (`main`): not reported. The formatter leaves both lines as written, and it writes `$"{a, /* c */ 5}"` as `$"{a, /* c */5}"`.

After, A (recommended) — not reported; both lines stay as written:

```csharp
s = $"{a,/* c */5}";
o = typeof(int[,/* c */]);
```

After, B — only the comma's side is an exception:

```csharp
s = $"{a,/* c */ 5}";
o = typeof(int[,/* c */]);
```

After, C — such a comma is treated like the comma of an argument list:

```csharp
s = $"{a, /* c */ 5}";
o = typeof(int[, /* c */]);
```

The `]` in the second line follows question 1 and is shown as in its option A. The list of such commas is complete: the alignment comma of an interpolation, and the commas of `int[,]` and `Dictionary<,>`; the formatter refuses a file with a comment inside `Dictionary<,>`.

Why A: the accepted change about comments behind an opening bracket keeps `{a,/* d */3}` tight. B and C reverse that.

Touches FMT-SPACE-008, FMT-SPACE-045.

### Neighbours already settled (not to be asked)

| Input | Result | Decided by |
|---|---|---|
| `M(a, b /* c *//* d */ )` | the gap between two comments is not reported and not changed | thoenissen/Reihitsu#1108 Q1 names tokens next to the comment; the FMT-SPACE-045 example keeps `M(/* one *//* two */ a)` |
| `a/* c *//* d */+ b` | `a /* c *//* d */ + b` | the same: each comment is separated from the token next to it |
| `L:/* c *//* d */;` | the formatter still writes a space between the two comments behind a label's colon | FMT-SPACE-042, unchanged |
| `M(// c` with the argument on the next line | not reported | the `(` exception; the comment kinds are alike |
| `M(a,// c`, `{// c`, `}// c`, `l// c` with `.Count` on the next line | reported; one space in front of the comment | the rule |
| `/* c */M(a);`, `M(a);/* c */M(b);`, and a multi-line comment whose `*/` touches `M(b)` | reported; one space | the rule: a comment that shares a line with code |
| `M(a);/// c`, `a/** c */+ b`, `M(/** c */a, b)` | reported; one space, except behind `(` | the rule: a documentation comment that documents nothing |
| `int _a; /** c */int _b;`, `/** c */int _b;`, `X,/// c` in front of an enum member | not reported | the rule leaves out a comment that documents a declaration |
| `#endregion// X`, `#if true// c`, `#endif// c` | not reported | the rule is about code; a comment inside a directive is not checked (SHARED-COMMENT-002) |
| `M( /* c */ a)`, `M(a /* c */ , b)`, `int x = 1;    // c` | not reported | the issue's scope and the change doc of thoenissen/Reihitsu#1078 |

### Today's output per gap

"kept" means the formatter leaves the gap as written; "refused" means it reports the file as unsupported and leaves it unchanged. No RH6001 to RH6024 diagnostic in any row.

| Gap | Input | Formatter today |
|---|---|---|
| behind `(` | `M(/* c */a, b)`, `(/* c */a + b)`, `void M(/* c */int a)` | space behind the comment |
| behind `[` | `v[/* c */a]`, `[/* c */1, a]`, `[/* c */A]` | space behind the comment |
| behind `<` | `G</* c */int>()`, `class C</* c */T>` | space behind the comment |
| behind `->` | `q->/* c */V` | `q->/* c */ V` |
| in front of `)`, `]`, `>` | `M(a, b/* c */)`, `v[a/* c */]`, `G<int/* c */>()`, `[A/* c */]` | kept; a space between the comment and the bracket is removed |
| in front of `,` | `M(a/* c */, b)` | kept |
| behind `,` | `M(a,/* c */b)` | `M(a,/* c */ b)` |
| in front of `;` | `M(a, b)/* c */;`, `int x = 1/* c */;`, `return/* c */;`, `get/* c */;`, `int _a/* c */;`, `class C/* c */;`, `using System/* c */;` | refused |
| in front of `;` | `for (/* c */;;)` | kept |
| behind a label's `:` | `L: /* c */;`, `L:/* c */M(a);` | `L: /* c */ ;`, `L: /* c */ M(a);` |
| behind a `;` of a `for` header | `for (int i = 0;/* c */i < a; i++)` | refused |
| in front of `.`, `?.`, `->` | `s/* c */.Length`, `s/* c */?.Trim()`, `q/* c */->V` | kept; `s /* c */ .Length` becomes `s /* c */.Length` |
| behind `.`, inside `?.`, next to `::` | `s./* c */Length`, `s?/* c */.Trim()`, `global/* c */::System` | refused |
| behind a prefix operator | `-/* c */b`, `!/* c */true`, `&/* c */a`, `*/* c */p`, `++/* c */a` | refused |
| in front of a postfix operator | `a/* c */++`, `s/* c */!` | refused |
| in front of the `(`, `[`, or `<` of a list | `M/* c */(a)`, `v/* c */[0]`, `new/* c */(1)`, `new/* c */[] { 1 }`, `List/* c */<int>`, `this/* c */[int a]`, `void M/* c */()` | refused |
| in front of a keyword's `(` | `typeof/* c */(int)`, `default/* c */(int)` | kept; `typeof /* c */ (int)` becomes `typeof /* c */(int)` |
| in front of `:` | `M(a/* c */: 1)`, `[type/* c */: A]` | kept; `M(a /* c */ : 1)` becomes `M(a /* c */: 1)` |
| in front of a label's `:` | `case 1/* c */:`, `L/* c */:` | kept, also with a space |
| in front of a base list's `:` | `class C/* c */: B` | refused |
| behind `:` | `M(a:/* c */1)`, `class C :/* c */ B` | `M(a:/* c */ 1)`; kept |
| next to a range's `..` | `v[1/* c */..2]`, `v[1../* c */2]` | refused |
| next to a spread's `..` | `[/* c */.. v]`; `[../* c */v]` | `[/* c */ .. v]`; refused |
| in front of `?` or `*` of a type | `int/* c */? x = null;`, `int/* c */* x = p;` | refused |
| behind a cast | `(int)/* c */b` | refused |
| behind `~` | `~/* c */C()` | kept, also with spaces |
| next to a binary operator | `a/* c */+ b`; `a +/* c */b` | `a/* c */ + b`; refused |
| in front of a conditional's `:` | `a > 1 ? a/* c */: b` | `a > 1 ? a/* c */ : b` |
| next to braces on one line | `new[] {/* c */1 }`, `new[] { 1/* c */}` | `new[] {/* c */ 1 }`, `new[] { 1/* c */ }` |
| inside an interpolation | `{/* c */a}`, `{a/* c */}`, `{a/* c */:N2}`, `{a/* c */,5}`, `{a,/* c */5}` | kept |
| `//` behind code | `int x = 1;// c` | kept |

## Internal choices

- The exceptions are to be stated by their cause, on the answers: a token that takes no space on that side next to code. The alternative, a list of tokens, misses members.
- When a comment stands in a gap that is tight without it, only the side next to the token that asks for no space is the exception, as FMT-SPACE-045 already decides: `a /* c */, b` and `typeof /* c */(int)`. The alternative, both sides, contradicts `M(a/* c */, b)` becoming `M(a /* c */, b)` in the issue.

## Follow-up candidates

_None._
