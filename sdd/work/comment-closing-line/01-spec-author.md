Role: spec author
Commit: 36fd0f6
Verdict: shape question

No spec, change doc, or rule page is written yet. Three output questions decide whether SHARED-COMMENT-012 states one principle or many exceptions, and whether a change doc and code changes are needed.

## Changed requirements

_None yet._ With the recommended answers: SHARED-COMMENT-012 changed, each construct requirement of the survey clarified where it states nothing today, SHARED-DIAG-010 gains one exception, and no output changes.

## Survey

Observed at the commit above with one `scripts/format.sh --force` call over 50 fixture files (170 constructs, each with both comment positions), LF and CRLF with the same result; the row on a pattern `or` that ends its line comes from one more LF fixture. A second run changed nothing. The fixtures use undeclared names, so they are parsed only; the examples under *Output questions* compile.

- **(a)** the comment starts behind code: `previous /* x⏎x */ TOKEN`.
- **(b)** the comment starts a line of its own: `previous⏎/* x⏎x */ TOKEN`.
- *stays*: the token is left behind the `*/`. *own line*: the line is broken directly behind the `*/`. *refused*: the file is unsupported and left unchanged.
- "Wrapped elsewhere": another gap of the construct holds a line break, so the construct is on several lines without the comment. "Wrapped by width": the line is longer than 150 characters.
- *Stated today* names what a requirement already says about a token behind such a `*/`; `—` means that only the general clause of SHARED-COMMENT-012 covers it, which asks for *own line*.

| Requirement asking for the line start | Token | (a) | (b) | Stated today |
|---|---|---|---|---|
| FMT-BREAK-002 | namespace `{` | stays | stays | — |
| FMT-BREAK-002 | namespace `}` | stays | stays | — |
| FMT-BREAK-002 | type `{` | stays | stays | — |
| FMT-BREAK-002 | type `}` | stays | stays | — |
| FMT-BREAK-002 | first type member behind `{` | own line | stays | — |
| FMT-BREAK-002 | method `{` | stays | stays | — |
| FMT-BREAK-002 | method `}` | stays | stays | — |
| FMT-BREAK-002 | accessor body `{` | stays | stays | — |
| FMT-BREAK-002 | accessor body `}` | stays | stays | — |
| FMT-BREAK-002 | block statement `{`, body of an `if` | stays | stays | — |
| FMT-BREAK-002 | block statement `}` | stays | stays | — |
| FMT-BREAK-002 | `{` of a block in a statement list, behind a statement | stays | stays | — |
| FMT-BREAK-002 | lambda block `}` | stays | stays | — |
| FMT-BREAK-002 | anonymous method `{` | stays | stays | — |
| FMT-BREAK-002 | local function `{` | stays | stays | — |
| FMT-BREAK-002 | enum `{` | stays | stays | — |
| FMT-BREAK-002 | enum `}` | stays | stays | — |
| FMT-BREAK-002 | extension block `{` | stays | stays | — |
| FMT-BREAK-002, FMT-BREAK-006 | first statement of a block | own line | stays | both: FMT-BREAK-006 |
| FMT-BREAK-004 | `else` | own line | stays | — |
| FMT-BREAK-004 | `catch` | own line | stays | — |
| FMT-BREAK-004 | `finally` | own line | stays | — |
| FMT-BREAK-004 | `while` of `do` behind `}` | own line | stays | — |
| FMT-BREAK-006 | later statement, no blank line required | stays | stays | both: FMT-BREAK-006 |
| FMT-BREAK-006 | later statement, blank line required (`return`) | own line | stays | both: FMT-BREAK-006 |
| FMT-BREAK-007 | field | stays | stays | — |
| FMT-BREAK-007 | method behind a method | stays | stays | — |
| FMT-BREAK-007 | type in a namespace | stays | stays | — |
| FMT-BREAK-007 | nested type | stays | stays | — |
| FMT-BREAK-008 | switch statement `{` | stays | stays | — |
| FMT-BREAK-008 | switch statement `}` | stays | stays | — |
| FMT-BREAK-008 | switch expression `{` | stays | stays | — |
| FMT-BREAK-008 | switch expression `}` | stays | stays | — |
| FMT-BREAK-008 | `}` of a section's block | stays | stays | — |
| FMT-BREAK-010 | constructor initializer `:` | own line | stays | — |
| FMT-BREAK-023 | first `where` of a type | own line | stays | — |
| FMT-BREAK-023 | later `where` of a type | own line | stays | — |
| FMT-BREAK-023 | first `where` of a method | own line | stays | — |
| FMT-BREAK-023 | later `where` of a method | own line | stays | — |
| FMT-BREAK-037 | later constraint, clause wrapped elsewhere | own line | stays | (a): the requirement itself |
| FMT-BREAK-037 | later constraint, clause otherwise on one line | stays | stays | no line start asked on one line; the comment's own line break does not count |
| FMT-BREAK-025 | first accessor | own line | stays | — |
| FMT-BREAK-025 | later accessor, block body | stays | stays | — |
| FMT-BREAK-025 | later accessor, expression body | stays | stays | — |
| FMT-BREAK-025 | event `remove` | stays | stays | — |
| FMT-BREAK-025 | accessor list `}` | stays | stays | — |
| FMT-BREAK-027 | later attribute list of a type | stays | stays | — |
| FMT-BREAK-027 | type behind its list | stays | stays | — |
| FMT-BREAK-027 | later attribute list of a member | stays | stays | — |
| FMT-BREAK-027 | member behind its list | stays | stays | — |
| FMT-BREAK-027 | enum member behind its list | stays | stays | — |
| FMT-BREAK-027, FMT-BREAK-032 | accessor behind its list | stays | stays | — |
| FMT-BREAK-027, FMT-BREAK-032 | later attribute list of an accessor | stays | stays | — |
| FMT-BREAK-064 | extern alias behind extern alias | stays | stays | — |
| FMT-BREAK-064 | first using behind extern alias | stays | stays | — |
| FMT-USING-003 | using behind using | stays | stays | — |
| FMT-BREAK-064 | file attribute list behind using | stays | stays | — |
| FMT-BREAK-064 | file attribute list behind file attribute list | stays | stays | — |
| FMT-BREAK-064 | using behind a file-scoped namespace head | stays | stays | — |
| FMT-BREAK-007 | type behind a using directive | stays | stays | — |
| FMT-BREAK-007 | type behind a file attribute list | stays | stays | — |
| FMT-BREAK-007 | type behind a file-scoped namespace head | stays | stays | — |
| FMT-BREAK-006, FMT-BREAK-007 | top-level statement | stays | stays | — |
| FMT-BREAK-065 | later enum member | own line | stays | both: FMT-BREAK-065 |
| FMT-BREAK-065, FMT-BREAK-002 | first enum member | own line | stays | both: FMT-BREAK-065 |
| FMT-BREAK-012 | argument, list wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | argument, list otherwise on one line | stays | stays | no line start asked on one line; the comment's own line break does not count |
| FMT-BREAK-012 | first argument, list wrapped elsewhere | stays | stays | — |
| FMT-BREAK-012, FMT-BREAK-013 | argument, other element spans lines | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | constructor argument, wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | parameter, wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | parameter, otherwise on one line | stays | stays | no line start asked on one line; the comment's own line break does not count |
| FMT-BREAK-012 | primary-constructor parameter, wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | lambda parameter, wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | indexer parameter, otherwise on one line | stays | stays | no line start asked on one line; the comment's own line break does not count |
| FMT-BREAK-012 | attribute argument, wrapped elsewhere | own line | stays | (a): FMT-BREAK-037, for a parameter of a wrapped list |
| FMT-BREAK-012 | attribute argument, otherwise on one line | stays | stays | no line start asked on one line; the comment's own line break does not count |
| FMT-BREAK-017 | `&&` that leads its line, chain wrapped elsewhere | stays | stays | — |
| FMT-BREAK-017 | `&&` that ends its line, chain wrapped elsewhere | own line | stays | — |
| FMT-BREAK-017 | `&&`, chain otherwise on one line | stays | stays | — |
| FMT-BREAK-017 | `+`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-017 | `as`, otherwise on one line | stays | stays | — |
| FMT-BREAK-017 | pattern `or`, chain wrapped elsewhere | stays | stays | — |
| FMT-BREAK-017 | pattern `or`, chain otherwise on one line | stays | stays | — |
| FMT-BREAK-017 | pattern `or` that ends its line, chain wrapped elsewhere | stays | stays | — |
| FMT-BREAK-018 | `?`, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-018 | `:`, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-018 | `?`, otherwise on one line | own line | stays | — |
| FMT-BREAK-018 | `:`, otherwise on one line | own line | stays | — |
| FMT-BREAK-019 | later chain link | own line | own line | own line in a wrapped chain: FMT-BREAK-019, SHARED-CHAIN-005 |
| FMT-BREAK-019 | first chain link | stays | stays | own line in a wrapped chain: FMT-BREAK-019, SHARED-CHAIN-005 |
| FMT-BREAK-019 | later chain link, chain otherwise on one line | stays | own line | own line in a wrapped chain: FMT-BREAK-019, SHARED-CHAIN-005 |
| FMT-BREAK-021 | object initializer `{` | stays | stays | — |
| FMT-BREAK-021 | object initializer, first element | own line | stays | — |
| FMT-BREAK-021 | object initializer, later element | own line | stays | — |
| FMT-BREAK-021 | object initializer `}` | stays | stays | — |
| FMT-BREAK-021 | collection initializer, later element | own line | stays | — |
| FMT-BREAK-021 | anonymous object, later element | own line | stays | — |
| FMT-BREAK-021 | `with` initializer `{` | stays | stays | — |
| FMT-BREAK-021 | `with` initializer, later element | own line | stays | — |
| FMT-BREAK-022 | collection expression, first element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | collection expression, later element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | collection expression, later element, otherwise on one line | own line | stays | — |
| FMT-BREAK-022 | collection expression `]`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-022 | list pattern, later element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | list pattern `]`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-022 | property pattern `{`, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | property pattern, later element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | property pattern `}`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-022 | positional pattern, later element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | positional pattern `)`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-022 | parenthesized pattern, content, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | parenthesized pattern `)`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-022 | complex element initializer, later element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | complex element initializer `}`, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-046 | array initializer `{` behind `new[]` | own line | own line | — |
| FMT-BREAK-046 | array initializer, first element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-046 | array initializer `}`, wrapped elsewhere | own line | own line | — |
| FMT-BREAK-046 | element behind a multi-line row | own line | own line | — |
| FMT-BREAK-060 | switch-expression arm, later | own line | stays | (a): the requirement itself |
| FMT-BREAK-060, FMT-BREAK-008 | switch-expression arm, first | own line | stays | (a): the requirement itself |
| FMT-BREAK-033 | later switch section | own line | stays | both: FMT-BREAK-033 |
| FMT-BREAK-033, FMT-BREAK-002 | first switch section | own line | stays | both: FMT-BREAK-033 |
| FMT-BREAK-034 | later label of a section | own line | stays | both: FMT-BREAK-034 |
| FMT-BREAK-035 | first statement of a section | own line | stays | both: FMT-BREAK-006 |
| FMT-BREAK-103 | `{` of a section's block | own line | stays | both: FMT-BREAK-103 |
| FMT-BREAK-073 | embedded statement of a loop | stays | stays | (a): the requirement itself |
| FMT-BREAK-074 | `while` of a `do` without a block | stays | stays | (a): the requirement itself |
| FMT-BREAK-075 | later ordering, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-075 | later ordering, otherwise on one line | stays | stays | no line start asked; the requirement itself |
| FMT-BREAK-100 | later tuple element, wrapped elsewhere by a comment | own line | stays | (a): the requirement itself |
| FMT-BREAK-100 | later tuple element, otherwise on one line | own line | stays | (a): the requirement itself |
| FMT-BREAK-099 | condition of a `for` header behind `;` | refused | refused | FMT-UNSUP-017 refuses the file |
| FMT-BREAK-026 | `=>` behind a constraint clause | refused | refused | FMT-UNSUP-013 refuses the file |
| FMT-BREAK-087 | base list `:` behind a multi-line primary constructor | refused | refused | FMT-UNSUP-017 refuses the file |
| FMT-BREAK-002 | lambda block `{` behind `=>` | stays | stays | — |
| FMT-BREAK-024 | auto accessor list `{` | refused | refused | FMT-UNSUP-025 refuses the file |
| FMT-BREAK-098 | `when` of a `case` label | stays | stays | — |
| FMT-BREAK-083 | argument, list wrapped by width | own line | stays | — |
| FMT-BREAK-083 | parameter, list wrapped by width | own line | stays | — |
| FMT-BREAK-089 | `&&`, chain wrapped by width | own line | stays | — |
| FMT-BREAK-091 | `?`, wrapped by width | own line | stays | — |
| FMT-BREAK-092 | pattern `or`, wrapped by width | stays | stays | — |
| FMT-BREAK-093 | collection expression element, wrapped by width | own line | stays | — |
| FMT-BREAK-095 | array initializer element, wrapped by width | own line | stays | — |
| FMT-BREAK-096 | later base type, wrapped by width | own line | stays | — |
| FMT-BREAK-088 | later ordering, wrapped by width | own line | stays | — |
| FMT-BREAK-082 | chain link, wrapped by width | own line | own line | own line in a wrapped chain: FMT-BREAK-019, SHARED-CHAIN-005 |
| FMT-BREAK-025 | accessor list `{` with bodies | stays | stays | — |
| FMT-BREAK-025 | event accessor list `{` | stays | stays | — |
| FMT-BREAK-002 | first member of a namespace | own line | stays | — |
| FMT-BREAK-002 | first member of an extension block | own line | stays | — |
| FMT-BREAK-002 | extension block `}` | stays | stays | — |
| FMT-BREAK-021 | collection initializer `{` | stays | stays | — |
| FMT-BREAK-021 | anonymous object `{` | stays | stays | — |
| FMT-BREAK-021 | nested initializer `}` | stays | stays | — |
| FMT-BREAK-022 | parenthesized pattern `(`, wrapped elsewhere | refused | refused | FMT-UNSUP-017 refuses the file |
| FMT-BREAK-022 | property pattern, first element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-022 | `with(...)` element, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-100 | later tuple-type element (in a type argument), wrapped elsewhere | own line | stays | — |
| FMT-BREAK-100 | later name behind `var`, wrapped elsewhere | own line | stays | — |
| FMT-BREAK-046 | array initializer, first element, otherwise on one line | own line | stays | — |
| FMT-BREAK-046 | array initializer, later element, wrapped elsewhere | stays | stays | — |
| FMT-BREAK-046 | row `{`, wrapped elsewhere | own line | own line | — |
| FMT-SWITCH-002 | `break` behind a block the switch-brace phase inserts | own line | stays | — |
| FMT-BREAK-098 | `when`, line wrapped by width | stays | stays | — |
| FMT-BREAK-007 | field, `/** */` | stays | stays | — |
| FMT-BREAK-065 | later enum member, `/** */` | stays | stays | both: FMT-BREAK-065 |
| FMT-BREAK-006 | later statement, `/** */` | stays | stays | — |
| FMT-BREAK-012 | argument, wrapped elsewhere, `/** */` | own line | stays | — |
| FMT-BREAK-004 | `else`, `/** */` | own line | stays | — |

What the table shows:

- **(b)** The token stays in every construct except these, which give it its own line: a link of a wrapped chain (not the first link of the fixture `a⏎/* */ .B()⏎.E()`, which stays), the `{` and `}` of an array initializer and of its rows, and the row behind a multi-line row.
- **(a)** The constructs differ. *Own line*: list elements, enum members, switch arms, constraints and `where`, a constructor initializer's `:`, `else`/`catch`/`finally`/`while`, `?` and `:`, a binary operator that ended its line, elements of initializers, collection expressions, patterns, and tuples, orderings, chain links, sections, labels, the first token behind a `{`, the braces of array initializers, and the `{` of a wrapped property pattern. *Stays*: all other braces and closing brackets, members, accessors, attribute lists and what stands behind them, extern aliases, usings and file attribute lists, a `&&`, `+`, or `as` that is not at the end of a line (a `&&` on a line that is too long gets its own line), every pattern combinator, the `when` guard of a `case` label whose line is too long, a statement no blank line is required in front of, an embedded statement, and the `while` of a `do` without a block.
- A `/** */` comment that documents a member or an enum member is first moved onto a line of its own (FMT-DOC-001), so (a) turns into (b) and the token stays. Any other `/** */` comment behaves as `/* */`.
- SHARED-COMMENT-012 contradicts itself on enum members: FMT-BREAK-065 keeps `A,⏎/* x⏎y */ B`, and the clause does not name enum members as an exception.
- No corpus file holds the shape (a search of `src/` and `thoenissen/Scruffy` for code behind the `*/` of a comment that spans lines found only text inside strings and XML documentation).

Rules that report the formatter's own output for a token it leaves behind the `*/` (`scripts/apply-fix.sh`, 31 layout rules run with `--diagnostics-only` on the formatted main fixtures):

| Rule | Construct | Position | Its fix |
|---|---|---|---|
| RH5110 | `where` | (b) | offered, `no-progress` |
| RH5203 | argument | (b) | not offered |
| RH5206 | braces of a switch expression; its arms | (a) and (b); (b) | offered, `no-progress` |
| RH5301 | braces of an object initializer | (a) | offered, `no-progress` |
| RH5302 | `&&` | (a) and (b) | offered, `no-progress` |
| RH5303 | `}` of a complex element initializer | (a) | offered, `no-progress` |
| RH5305 | `]` of a collection expression | (a) | offered, `no-progress` |
| RH5308 | `?`, `:` | (b) | offered, `no-progress` |
| RH5201 | first chain link | (b) | in the deferred register |

RH5102 and RH5109 also reported the (a) form of an argument and a parameter list otherwise on one line; no line start is asked there.

## Recorded maintainer answers

- *Line breaks are decided before switch braces and blank lines* (`sdd/changes/2026-11/phase-order-line-breaks.md`), answers 2 and 3: a statement, a section, and a label stay behind a comment on a line of its own; a section or label behind a comment that starts behind code is broken; a statement there only where a blank line is required.
- *The opening brace of a switch section's block behind a comment* (`sdd/changes/2026-12/section-block-brace-behind-comment.md`), answers 1 and 2: the same split for that brace.

These answers name statements and switch parts only. No recorded answer states the principle for every construct, as thoenissen/Reihitsu#1572 says, nor the opposite, as the comment on it says. Their reason, "the formatter leaves code behind a comment on its line in many places", does not give one output for the constructs below, so no question is resolved by an answered pattern.

## Examples for the tests

_None yet._

## Examples checked

- Questions 1 and 2, inputs: `scripts/compile-fixture.sh` compiles all; `scripts/format.sh` leaves both unchanged, so each is also its *Before*.
- Question 1, After B and question 2, After B: compile, and `scripts/format.sh` leaves them unchanged. Both layouts were written by hand and are not today's output for the inputs.
- The boundary blocks: compile; the outputs are what `scripts/format.sh` wrote, stable in a second run.
- Question 3: `scripts/apply-fix.sh --diagnostics-only` for RH5203 and RH5302 on question 1's input.

## Output questions

**1 · Formatter · code behind the `*/` of a multi-line comment that starts on a line of its own**

Input:
```csharp
class C
{
    int _a;

    /* a
    a */ int _b;

    void M(bool x, bool y, bool z)
    /* b
    b */ {
        if (x)
        {
            N(1,
              /* c
              c */ 2,
              3);
        }
        /* d
        d */ else
        {
            _a = 1;
        }

        x = y
            /* e
            e */ && z;
    }

    C N(params int[] values)
    {
        return this;
    }

    enum E
    {
        A,
        /* f
        f */ B
    }
}
```

Before (`main`): unchanged from the input.

After, A (recommended): unchanged from the input. The code stays behind the `*/` in every construct, as you decided for statements, switch sections, and labels. The exceptions are complete and keep today's output, shown below.

After, B: every such token starts its own line; statements, sections, labels, and the brace of a section's block stay as decided.
```csharp
class C
{
    int _a;

    /* a
    a */
    int _b;

    void M(bool x, bool y, bool z)

    /* b
    b */
    {
        if (x)
        {
            N(1,

              /* c
              c */
              2,
              3);
        }

        /* d
        d */
        else
        {
            _a = 1;
        }

        x = y

            /* e
            e */
            && z;
    }

    C N(params int[] values)
    {
        return this;
    }

    enum E
    {
        A,

        /* f
        f */
        B
    }
}
```

The exceptions, the same under A and B — a link of a wrapped chain, and the braces and rows of an array initializer:
```csharp
class C
{
    C N()
    {
        return this;
    }

    void M()
    {
        var a = N().N()
                   /* a
                   a */ .N();
        var b = new[]
                {
                    1,
                    2
                /* b
                b */ };
    }
}
```

is formatted, today and under both options, as:
```csharp
class C
{
    C N()
    {
        return this;
    }

    void M()
    {
        var a = N().N()

                   /* a
                   a */
                   .N();
        var b = new[]
                {
                    1,
                    2

                    /* b
                b */
                };
    }
}
```

Why A: it is today's output in every other construct and the rule you already chose for statements and switch parts.

**2 · Formatter · code behind the `*/` of a multi-line comment that starts behind code**

Input, the constructs that keep the code there today:
```csharp
class C
{
    int _a; /* a
    a */ int _b;

    [System.Obsolete] /* b
    b */ int P
    {
        get => _a; /* c
        c */ set => _a = value;
    }

    void M(bool x, bool y) /* d
    d */ {
        x = x /* e
            e */ && y;
        _b = 1; /* f
        f */ }
}
```

Before (`main`): unchanged from the input.

After, A (recommended): unchanged from the input. The list of constructs that keep the code is complete: braces and closing brackets (except those of an array initializer, the opening brace of a wrapped property pattern, and the opening brace of a switch section's block), members, accessors, attribute lists and the declaration behind them, extern aliases, usings and file attribute lists, a binary operator that neither ends a line nor stands on a line that is too long, a pattern combinator, the `when` guard of a `case` label whose line is too long, a later statement without a required blank line, the unbraced body of a loop, `using`, `lock`, or `fixed`, and the `while` of a `do` without a block.

After, B: the code starts its own line in these constructs too. Only the later statement, the unbraced body, and the `while` of a `do` without a block stay as written.
```csharp
class C
{
    int _a; /* a
    a */
    int _b;

    [System.Obsolete] /* b
    b */
    int P
    {
        get => _a; /* c
        c */
        set => _a = value;
    }

    void M(bool x, bool y) /* d
    d */
    {
        x = x /* e
            e */
            && y;
        _b = 1; /* f
        f */
    }
}
```

The other side, the same under A and B — constructs that already start a new line, and a later statement that stays:
```csharp
class C
{
    void M(bool x, bool y)
    {
        N(1, /* a
          a */ 2,
          3);

        if (x)
        {
            y = x;
        } /* b
        b */ else
        {
            x = y;
        }

        x = y /* c
                  c */ ? x : y;
        x = y; /* d
        d */ y = x;
    }

    void N(params int[] values)
    {
    }

    enum E
    {
        A, /* e
        e */ B
    }
}
```

is formatted, today and under both options, as:
```csharp
class C
{
    void M(bool x, bool y)
    {
        N(1, /* a
          a */
          2,
          3);

        if (x)
        {
            y = x;
        } /* b
        b */
        else
        {
            x = y;
        }

        x = y /* c
                  c */
                ? x
                : y;
        x = y; /* d
        d */ y = x;
    }

    void N(params int[] values)
    {
    }

    enum E
    {
        A, /* e
        e */
        B
    }
}
```

Why A: nothing changes for a shape that no known file holds, and a member keeps its place as a statement already does.

**3 · Layout rules · reports on code the formatter leaves behind such a `*/`** (asked for the case that question 1 or 2 is answered A)

RH5110 (Generic type constraints should be on their own line with proper indentation), RH5203 (Multi-line arguments should be aligned), RH5206 (Switch expression braces should be anchored), RH5301 (Object initializer should be formatted correctly), RH5302 (Logical expressions should be formatted correctly), RH5303 (Collection initializer should be formatted correctly), RH5305 (Collection expressions should be formatted correctly), RH5308 (Conditional expressions should be formatted correctly). The list is the rules found so far, not a closed one; the answer holds for every layout rule.

Input: the code of question 1.

Before (`main`): RH5203 reports the `2` behind `c */`, and RH5302 the `&&` behind `e */`. Formatting does not clear either report.

After, A (recommended): reported as today.

After, B: neither is reported.

Why A: the report tells the author that the code is not on its own line, which only moving the comment by hand can solve.

## Requirement IDs behind the questions

- Question 1: SHARED-COMMENT-012 (first bullet), against today's output; FMT-BREAK-002, 004, 007, 010, 012, 017, 018, 021, 022, 023, 025, 027, 037, 046, 060, 064, 065, 075, 100, FMT-USING-003, FMT-BREAK-019 with SHARED-CHAIN-005.
- Question 2: SHARED-COMMENT-012 (first bullet); FMT-BREAK-002, 007, 008, 017, 021, 022, 025, 027, 032, 064, 092, 098, FMT-USING-003.
- Question 3: SHARED-DIAG-010 says a layout rule MUST NOT report a shape the formatter deliberately keeps; the second bullet of SHARED-COMMENT-012 says the rule MUST report the token. The two agree only while the formatter breaks the line. Under 3A, SHARED-DIAG-010 names the exception; under 3B, the second bullet changes and the rules' code with it.

What each answer does to the run: 1A, 2A, 3A is a clarification with tests and no code or output change, so no change doc is needed unless the lead reads the reworded MUST as changed behavior. 1B, 2B, or 3B needs a change doc and code changes.

## Internal choices

- The spec wording under 1A and 2A: state the cause once in SHARED-COMMENT-012, "a line break in front of the comment already separates the token from the code in front of it, so the token stays; where the comment starts behind code, the construct's requirement says whether the comment's own line break counts as the one it asks for", and one sentence in each construct requirement. Alternative: a list of constructs in SHARED-COMMENT-012.
- Not offered as an option of question 2: leaving the code behind the `*/` in every construct. It contradicts the recorded answers on sections, labels, and the section block's brace, and the examples of FMT-BREAK-065 and FMT-BREAK-037.
- The reported fix behavior (`no-progress`, against SHARED-FIX-005) is not part of question 3: withholding such a fix brings the code back to an unchanged requirement.

## Follow-up candidates

- **RH5110, RH5206, RH5301, RH5303, and RH5305 offer a fix without effect** on the constructs of the second table, as the deferred entry `rh5302-rh5308-operator-behind-multiline-comment-tail.md` records for RH5302 and RH5308 (SHARED-FIX-005). No user code is changed; no corpus hit. A sighting for that entry.
- **thoenissen/Reihitsu#1864, thoenissen/Reihitsu#2074, and the deferred entries `line-start-token-behind-multi-line-comment-tail.md` and `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`** ask what questions 1 to 3 ask; the answers settle or change them. thoenissen/Reihitsu#1864 says that only the member-access chain breaks the line in case (b); the array initializer does too.
