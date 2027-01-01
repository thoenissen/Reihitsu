# Formatter — Switch Case Braces

| | |
|---|---|
| ID prefix | FMT-SWITCH |
| Status | Active |
| Code owners | `SwitchCaseBracePhase`, `SwitchCaseBraceRewriter` |
| Uses | FMT-DOC-003, FMT-DOC-014, FMT-PIPE-002, FMT-PIPE-003, SHARED-BLANK-004, FMT-PIPE-013, FMT-BLANK-011, FMT-PIPE-004, FMT-PIPE-001, FMT-BREAK-012, FMT-BREAK-015, FMT-BREAK-002, FMT-BREAK-021, FMT-STRUCT-001, FMT-STRUCT-003, FMT-SPACE-001, FMT-SPACE-046, FMT-BLANK-014, FMT-BLANK-018, FMT-BLANK-007, FMT-BREAK-008, FMT-PIPE-025, FMT-PIPE-008, FMT-BREAK-044, FMT-PIPE-045 |

This spec covers when the formatter wraps the statements of the sections of a `switch` statement in a `{ … }` block: which sections make a switch braced, what goes inside the block, and every guard that leaves a section or a whole switch as it is.

## Non-goals

- Switch expressions (`x switch { … }`): their layout belongs to FMT-BREAK and FMT-INDENT. They matter here only as content that makes a section multi-line (FMT-SWITCH-005).
- Moving a `break` that is already inside an existing block out of it. RH7501 reports that shape and its code fix moves the `break`; the formatter keeps an existing block as written (FMT-SWITCH-009).
- Blank lines between sections and around and inside the new blocks (FMT-BLANK, SHARED-BLANK-004), which the blank-line phase decides after this phase (FMT-SWITCH-016), and the indentation of the braces (FMT-INDENT). Where the braces the phase inserts start their lines is FMT-BREAK-008's placement, which they get as well (FMT-SWITCH-015).
- The lines that a section, each of its labels, and its first statement start on (FMT-BREAK-033 to FMT-BREAK-035). The phase keeps the labels where it finds them (FMT-SWITCH-006).
- Removing braces from a section. A switch without a multi-line section is left unbraced as written (FMT-SWITCH-001), and an existing block never reaches this phase on one line: the line-break phase, which runs first, puts its braces on their own lines (FMT-BREAK-008), so the block makes its section multi-line and the switch braced (FMT-SWITCH-008).

## Requirements

### FMT-SWITCH-001 — One multi-line section braces the whole switch

When at least one section of a `switch` statement is multi-line (FMT-SWITCH-003 to FMT-SWITCH-008), the formatter MUST wrap the statements of every section of that switch in a block, so that all sections share one shape. When no section is multi-line, the formatter MUST leave every section unbraced. FMT-PIPE-045 states where the layout-only mode adds no braces.

Why: A switch whose sections mix braced and unbraced bodies is harder to scan than one with a uniform shape. A block also scopes the locals of a longer section to that section. Short one-statement sections read best without braces, so the switch stays compact until one section needs the block.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                B();
                break;

            case 2:
                C();
                break;

            default:
                D();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    B();
                }
                break;

            case 2:
                {
                    C();
                }
                break;

            default:
                {
                    D();
                }
                break;
        }
    }
}
```

A switch whose sections each hold one single-line statement and a `break` is left unchanged:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                break;

            case 2:
                B();
                break;
        }
    }
}
```

### FMT-SWITCH-002 — The terminal `break` stays outside the block

When the formatter braces a section, a `break` that is the last statement owned directly by the section MUST be placed after the closing brace of the new block, on its own line. Every other statement, including a final `return`, `throw`, `continue`, or `goto`, MUST go inside the block.

Why: The block scopes the section's work; the `break` ends the section and is not part of that work (SHARED-BLANK-004 uses the same predicate to exempt it from the blank-line rules, and RH7501 asks for the same shape). Any other jump statement is the section's last piece of logic and belongs with the code it ends. The example under FMT-SWITCH-001 shows the `break`; here a `return` ends the section.

Example:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                A();

                return 1;

            case 2:
                return 2;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();

                    return 1;
                }

            case 2:
                {
                    return 2;
                }
        }

        return 0;
    }
}
```

### FMT-SWITCH-003 — Statements that make a section multi-line

A section MUST count as multi-line when, ignoring `break`, `return`, and `throw` statements, it holds more than one statement, or one statement that spans more than one line, or one statement followed by a final `return` or `throw` on a later line. A section MUST NOT count as multi-line merely because a `break`, `return`, or `throw` spans several lines. Whether a statement spans more than one line, and whether a `return` or `throw` is on a later line, MUST be measured on the code as the line-break phase leaves it (FMT-PIPE-001), as FMT-SWITCH-008 does for an existing block. This holds for every line break FMT-BREAK decides, whether it joins, keeps, or adds it: a wrap that FMT-BREAK joins, such as the wrap inside a list element that FMT-BREAK-015 joins, does not make a section multi-line; a wrap that FMT-BREAK keeps does, and so does a line break that FMT-BREAK adds to a statement written on one line, such as the expanded object initializer of FMT-BREAK-021 or the lines of the braces that the structural phase puts around a loop's body (FMT-STRUCT-001, FMT-BREAK-002).

Why: The block is for sections that do more than one thing or whose one thing is long. A section that only returns or throws a wrapped expression stays a single jump, and wrapping it in a block adds two lines without adding structure. FMT-SWITCH-002 shows a statement followed by `return`; FMT-SWITCH-001 shows two statements. The line-break phase runs before this phase, so the lines it counts are the lines of the output; counting the lines of the input instead would put a block around a statement that ends up on one line.

Example — one statement that spans two lines:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A(1,
                  2);
                break;

            case 2:
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A(1,
                      2);
                }
                break;

            case 2:
                {
                    B();
                }
                break;
        }
    }
}
```

Example — a wrap that FMT-BREAK-015 joins does not make the section multi-line, so no section is braced:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A(out
                  var v);
                break;
            case 2:
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A(out var v);
                break;

            case 2:
                B();
                break;
        }
    }
}
```

The wrapped argument list `A(1,⏎2)` of the first example is kept by FMT-BREAK-012, so that section stays multi-line and braces the switch.

Example — an object initializer written on one line is laid out over several lines by FMT-BREAK-021, so the section is multi-line and braces the switch:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                var y = new D { A = 1, B = 2 };
                break;
            case 2:
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    var y = new D
                            {
                                A = 1,
                                B = 2
                            };
                }
                break;

            case 2:
                {
                    B();
                }
                break;
        }
    }
}
```

Example — a loop written on one line gets braces around its body, so the section is multi-line and braces the switch:

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1: while (a) a = false; break;
            case 2: a = true; break;
        }
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1:
                {
                    while (a)
                    {
                        a = false;
                    }
                }
                break;

            case 2:
                {
                    a = true;
                }
                break;
        }
    }
}
```

A section whose only statement is a `return` with a wrapped argument list is not multi-line, so this switch is left unchanged:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                break;

            case 2:
                return Compute(1,
                               2);
        }

        return 0;
    }
}
```

### FMT-SWITCH-004 — A multi-line delimited pattern in a label makes a section multi-line

A section MUST count as multi-line when one of its labels contains a property (recursive), list, or parenthesized pattern that spans more than one line. A label that spans several lines only because a combinator chain (`or`, `and`) or a `when` clause wraps MUST NOT make the section multi-line. FMT-SWITCH-006 takes precedence over this requirement: a section whose only statements are `break` statements MUST NOT make the switch multi-line, whatever its labels span, and it stays unbraced when another section braces the switch.

Why: A pattern whose braces or brackets open and close on different lines is a block-like structure in the label; a braced body below it keeps the section's start and its body visually apart. A wrapped `when` condition or `or` chain is a long expression, not a nested structure, and does not change how the body reads. A section that only breaks has no body to set apart from its label (FMT-SWITCH-006), so its label alone does not brace the switch.

Example:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1
                 }:
                A();
                break;

            case string s:
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1
                 }:
                {
                    A();
                }
                break;

            case string s:
                {
                    B();
                }
                break;
        }
    }
}
```

A wrapped `when` clause is left unchanged:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1 when x > 0
                        && x < 10:
                A();
                break;

            case 2:
                B();
                break;
        }
    }
}
```

A section with a multi-line property pattern whose only statement is `break` does not make the switch multi-line, so this switch is left unchanged:

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1,
                     Y: 2
                 }:
                break;

            case string s:
                B();
                break;
        }
    }
}
```

When another section is multi-line, the switch is braced, and the `break`-only section stays bare (FMT-SWITCH-006):

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1,
                     Y: 2
                 }:
                break;

            case string s:
                A();
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        switch (o)
        {
            case Point
                 {
                     X: 1,
                     Y: 2
                 }:
                break;

            case string s:
                {
                    A();
                    B();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-005 — A multi-line switch expression makes a section multi-line

A section MUST count as multi-line when any of its statements, including a `return` or `throw`, contains a switch expression that spans more than one line.

Why: A multi-line switch expression is a block of arms with its own braces; inside an unbraced section its closing `};` would line up with nothing of the section. This is the one case where a single terminal statement makes the section multi-line (compare FMT-SWITCH-003).

Example:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return x switch
                       {
                           1 => 1,
                           _ => 0
                       };

            case 2:
                return 2;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    return x switch
                           {
                               1 => 1,
                               _ => 0
                           };
                }

            case 2:
                {
                    return 2;
                }
        }

        return 0;
    }
}
```

### FMT-SWITCH-006 — Labels stay together; a `break`-only section stays bare

When the formatter braces a section with several labels, it MUST keep all labels in place and open the block after the last one. A section whose only statements are `break` statements MUST be left unbraced, and it MUST NOT make the switch multi-line.

Why: Stacked labels select one shared body; the block belongs to that body, not to a single label. A section that only breaks has no body to scope, and `case 3: { } break;` would add noise without structure.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
            case 2:
                A();
                B();
                break;

            case 3:
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
            case 2:
                {
                    A();
                    B();
                }
                break;

            case 3:
                break;
        }
    }
}
```

### FMT-SWITCH-007 — Comments survive brace insertion

When the formatter braces a section, a comment trailing the last label MUST stay on the label's line, a comment leading the first statement MUST move with that statement into the block, and a comment trailing the last statement in the block MUST stay on that statement's line (FMT-PIPE-002). A documentation comment written behind the last label, the last statement in the block, or the terminal `break`, on its line, documents nothing and trails that code like an ordinary comment (FMT-DOC-003, FMT-DOC-014), although the parser puts it into the trivia of the token behind it. The layout of these comments is kept as FMT-PIPE-013 states. The whitespace between the label and a comment behind it, and between the last statement and a comment behind it, MUST be carried as written: brace insertion MUST NOT normalize that gap, so a gap of four spaces stays four spaces (FMT-SPACE-001); where there is none, the spacing phase puts one space between the comment and the code it touches, as it does everywhere (FMT-SPACE-046). A blank line between the last comment that leads the first statement and that statement MUST be carried into the block as the wrap finds it; brace insertion MUST NOT remove it. The blank lines between the leading comments are kept as FMT-PIPE-013 states.

A comment that leads the terminal `break`, which stays outside the block (FMT-SWITCH-002), and does not trail the statement in front of it MUST stay in front of that `break`, behind the closing brace of the new block, and MUST be preceded by the blank line FMT-BLANK-011 requires for it in the same run; the blank-line phase, which runs after this phase, inserts it (FMT-SWITCH-016). A comment written in front of the `break` on the `break`'s line is glued to it (FMT-BLANK-018) and gets no blank line from FMT-BLANK-011; above it, as above the terminal `break` itself, no statement requirement inserts one (SHARED-BLANK-004), so only a blank line the author wrote there is kept. The comments around the terminal `break` MUST keep the layout the author gave them, as FMT-PIPE-013 keeps it for the comments of wrapped code: the blank lines between the comments that lead the `break`, the space between two comments on the same line, a comment written in front of the `break` on the `break`'s line, which stays on that line, the blank line between the last comment that leads the `break` and the `break`, and the comments behind the `break`, with the whitespace in front of and between them as written. The line that holds the `break` still starts after the closing brace (FMT-SWITCH-002); only comments the author wrote on it share it. The wrap carries the blank lines behind the last leading comment, at the first statement and at the `break`, as it finds them (FMT-SWITCH-016); the blank-line phase, which runs after it, collapses a run of them to one (FMT-BLANK-014), behind a `///` or `/** */` comment as behind any other, since a comment in front of a statement documents nothing (FMT-DOC-014).

Why: Brace insertion moves the trivia around the labels, the new braces, the statements it wraps, and the terminal `break` it leaves outside. Comments are user-authored content and must keep their position relative to the code they describe. A comment in front of the terminal `break` describes the `break`, so it stays with it outside the block; once the block is there, a comment on a line of its own is no longer the first content of its section, and FMT-BLANK-011 asks for the blank line in front of it. A comment that shares the `break`'s line belongs to that line, and the terminal `break` gets no blank line above it (SHARED-BLANK-004). Leaving that line to a second pass would make the formatter change its own output (FMT-PIPE-004). A blank line between the comments groups them as the author wrote them, and no later pass restores it once it is lost. The terminal `break` is not wrapped, but its trivia crosses the same new brace, so a wrap that changed its comments' layout would change it only because braces were inserted, which FMT-PIPE-013 rules out for the wrapped code. The gap in front of a trailing comment is the author's choice of comment position: the spacing phase leaves whitespace there as it finds it (FMT-SPACE-001), and the same statement keeps it in a plain block and in a braced `if` or `else` body, so a braced section that collapsed it would be the one place where a wrap changes it. The same holds for a blank line between a comment and the statement or `break` it leads: a plain block and a braced `if` or `else` body keep it, so the braced section keeps it too.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: // one
                // first
                A();
                B(); // after b
                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1: // one
                {
                    // first
                    A();
                    B(); // after b
                }
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

A comment in front of the terminal `break` stays in front of it, behind the new block, with a blank line above it:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                B();
                // before break
                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    B();
                }

                // before break
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

A blank line between two comments in front of the terminal `break` is kept:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                B();
                // one

                // two
                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    B();
                }

                // one

                // two
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

The gaps in front of trailing comments, a comment written in front of its statement on the statement's line, and the comments around the terminal `break` keep the author's layout; the comments glued to the terminal `break` get no blank line above them:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:    // label
                /* lead */ A();
                B();    // four
                /* b1 */ /* b2 */ break; /* x */ // y

            case 2:
                C();
                break;    // gap
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:    // label
                {
                    /* lead */ A();
                    B();    // four
                }
                /* b1 */ /* b2 */ break; /* x */ // y

            case 2:
                {
                    C();
                }
                break;    // gap
        }
    }
}
```

A blank line between the last leading comment and the statement it leads is kept, at the first statement and at the terminal `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                // a

                A();
                B();
                // b

                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    // a

                    A();
                    B();
                }

                // b

                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

Example — documentation comments behind the last statement in the block and behind the terminal `break`:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                A(); /** a */ break;
            case 2:
                A();
                A(); /// b
                break; /// c
            default:
                A();
                A();
                return; /** d */ }
    }

    void A()
    {
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    A(); /** a */
                }
                break;

            case 2:
                {
                    A();
                    A(); /// b
                }
                break; /// c

            default:
                {
                    A();
                    A();

                    return; /** d */
                }
        }
    }

    void A()
    {
    }
}
```

### FMT-SWITCH-008 — An existing block makes the switch braced

A section whose body already starts with a block MUST keep that block, and because FMT-BREAK places the braces of every block on their own lines before this phase runs, such a section MUST count as multi-line and brace the rest of the switch.

Why: An author who wrote a block in one section asked for scoping there, and FMT-SWITCH-001 then extends the same shape to the other sections. Removing the block instead could turn locals that are scoped to their section into locals shared across the switch.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                { A(); }
                break;

            case 2:
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                }
                break;

            case 2:
                {
                    B();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-009 — An existing block is not restructured

When a section's body already starts with a block, the formatter MUST NOT add a second block, MUST NOT move statements into or out of it, and MUST leave any statements that follow the block where they are.

Why: The author chose what the block scopes. Moving statements across the block boundary changes which locals are visible where, and the phase cannot tell which of the author's choices are deliberate. A `break` inside the block is RH7501's concern, not the formatter's.

Example — section 1 is kept; section 2 is braced because section 1 is multi-line:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                }

                B();
                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                }

                B();
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-010 — A section whose braces a directive could break is left unbraced

The formatter MUST NOT brace a section when at least one of these conditions holds:

- **A directive in front of a label or a statement.** A preprocessor directive of any kind, or disabled text, stands in the leading trivia of one of the section's labels or directly owned statements.
- **A conditional directive inside the section.** An `#if`, `#elif`, `#else`, or `#endif` stands between two tokens of the section, from the first token of its first label to its last token, at any depth, a label's pattern or `when` clause, an argument list, and the braces of a block, an initializer, or a lambda inside the section included. Any other directive that stands behind the first token of a label or a directly owned statement, such as a `#pragma` in the block of an `if`, does not count.
- **An `#if` directly behind a section that ends in an `if` without `else`, or in a `try`.** FMT-STRUCT-003 states for a body when it ends in such a statement and when an `#if` counts as directly behind it; the same holds here for the section's last statement. A section that ends in neither statement, such as one with a terminal `break`, does not meet this condition, also with an `#if` behind it.
- **A local or a label of the section, and a conditional directive in the switch.** The section declares a local directly, as FMT-SWITCH-014 states it, or owns a labeled statement directly, and an `#if`, `#elif`, `#else`, or `#endif` stands anywhere between the opening and the closing brace of the switch, in another section, between two sections, or in front of the closing brace included. A local or a label in a block inside the section does not count, and neither does any other directive, such as a `#pragma`, or a conditional directive in front of or behind the switch.

No condition reads what a group contains, or which of its branches the build compiles. Each section is decided on its own: the other sections of the switch MUST still be braced when the switch is multi-line, and a section left unbraced here still counts for whether it is (FMT-SWITCH-003).

Why: Brace insertion carries the leading trivia of the section's first statement and of its trailing `break` across the new braces as written when it holds a comment, and drops it when it holds none (FMT-PIPE-013), so a directive there would be dropped (FMT-PIPE-002) or end up on the other side of a new brace. The first condition refuses a directive anywhere in the leading trivia of the section's labels and directly owned statements, also one whose group lies wholly between two statements inside the new block: one check on the directive's presence covers every position, and the case is rare. The other conditions protect the other builds of the file (FMT-PIPE-003), as FMT-STRUCT-003 does for a body. The formatter reads one build, and a conditional directive marks a place where another one has other code. Inside a statement, that code can end the section and start the next one, so the two braces would stand in different sections, or one of them in one branch only. Inside a label, it can end the label earlier, so the colon in front of the opening brace is part of an expression there. Behind a section that ends in an `if` or a `try`, it can be an `else`, a `catch`, or a `finally`, which the closing brace would cut off its statement. Anywhere else in the switch, it can name a local or a label that the section declares: C# scopes both to the whole switch block, and the new block would hide them. The name is then unknown there, or, without any error, it means a field of the same name instead of the local. A label or local in a block inside the section is hidden from that code already. Whether the other build's code really does any of this is not read, because that needs a parser for that build (`sdd/policy.md`, *Special cases do not grow the source*); a section stays unbraced where braces would do no harm instead. Adding braces is a service of the formatter, not a duty, so one unbraced section is the safe outcome, and the rest of the switch still gets the uniform shape. A directive that is not conditional says nothing about another build, so inside a statement it moves with that statement and does not block the section.

Example — with `DEBUG` undefined, `A();` is disabled text in section 1:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
#if DEBUG
                A();
#endif
                B();
                break;

            case 2:
                C();
                D();
                break;

            case 3:
                E();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
#if DEBUG
                A();
#endif
                B();
                break;

            case 2:
                {
                    C();
                    D();
                }
                break;

            case 3:
                {
                    E();
                }
                break;
        }
    }
}
```

Example — a conditional directive inside a section, in the block of an `if` and in an argument list: sections 1 and 2 are not braced. The `#pragma` in section 3 does not count:

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                if (b)
                {
#if DEBUG
                    N(1);
#endif
                    N(2);
                }
                break;
            case 2:
                N(
#if X
                  1
#else
                  2
#endif
                  );
                break;
            case 3:
                if (b)
                {
#pragma warning disable CS0618
                    N(4);
#pragma warning restore CS0618
                }
                break;
        }
    }

    void N(int i)
    {
    }
}
```

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                if (b)
                {
#if DEBUG
                    N(1);
#endif
                    N(2);
                }
                break;

            case 2:
                N(
#if X
                  1
#else
                  2
#endif
                  );
                break;

            case 3:
                {
                    if (b)
                    {
#pragma warning disable CS0618
                        N(4);
#pragma warning restore CS0618
                    }
                }
                break;
        }
    }

    void N(int i)
    {
    }
}
```

Example — with `X`, `case 2:` is not compiled, and `N(2);` is the body of `if (b)` in section 1, so a closing brace behind `N(1);` would be missing there. Section 1 is not braced; section 2 is not either, because the `#endif` leads its first statement:

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                if (b)
#if !X
                    N(1);
                    break;
            case 2:
#endif
                    N(2);
                N(3);
                break;
            case 3:
                N(4);
                N(5);
                break;
        }
    }

    void N(int i)
    {
    }
}
```

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                if (b)
#if !X
                    N(1);
                break;

            case 2:
#endif
                N(2);
                N(3);
                break;

            case 3:
                {
                    N(4);
                    N(5);
                }
                break;
        }
    }

    void N(int i)
    {
    }
}
```

Example — a conditional directive inside a label: with `X`, the colon behind the `#endif` belongs to the conditional expression `b ? 3 : N(1)`, so section 1 is not braced. The `#pragma` inside the label of section 3 does not count, while the one in section 2, in front of the `break`, does:

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1
#if X
                when b: a = b ? 3
#endif
                : N(1);
                N(2);
                break;
            case 2
#pragma warning disable CS0618
                : N(3);
#pragma warning restore CS0618
                break;
            case 3 when a
#pragma warning disable CS0618
                > 2:
                N(4);
                break;
        }
    }

    int N(int i)
    {
        return i;
    }
}
```

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1
#if X
                when b: a = b ? 3
#endif
                :
                N(1);
                N(2);
                break;

            case 2
#pragma warning disable CS0618
                :
                N(3);
#pragma warning restore CS0618
                break;

            case 3 when a
#pragma warning disable CS0618
                        > 2:
                {
                    N(4);
                }
                break;
        }
    }

    int N(int i)
    {
        return i;
    }
}
```

Example — an `#if` directly behind a section that ends in a `try`, and behind one whose loop ends in an `if` without `else`: sections 1 and 3 are not braced. Sections 2 and 4 are not either, because a directive leads their label:

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                try
                {
                    return N(1);
                }
                catch
                {
                    return 0;
                }
#if X
                finally
                {
                    N(2);
                }
#endif
            case 2:
                return N(3);
            case 3:
                while (true)
                    if (b)
                        return N(4);
#if X
                    else
                        return N(5);
#endif
            case 4:
                return N(6);
            case 5:
                N(7);
                return N(8);
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                try
                {
                    return N(1);
                }
                catch
                {
                    return 0;
                }

#if X
                finally
                {
                    N(2);
                }
#endif

            case 2:
                return N(3);
            case 3:
                while (true)
                    if (b)
                    {
                        return N(4);
                    }

#if X
                    else
                        return N(5);
#endif

            case 4:
                return N(6);
            case 5:
                {
                    N(7);

                    return N(8);
                }
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

Example — the other side: an `#if` behind a section that ends in an `if` with an `else`, and behind a terminal `break`, whose section holds a `try` in front of it. Sections 1 and 4 are braced:

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                if (b)
                    return N(1);
                else
                    return N(2);
#if X
            case 2:
                return N(3);
#endif
            case 3:
                return N(4);
            case 4:
                try
                {
                    N(5);
                }
                catch
                {
                }
                break;
#if X
            case 5:
                return N(6);
#endif
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                {
                    if (b)
                    {
                        return N(1);
                    }
                    else
                    {
                        return N(2);
                    }
                }

#if X
            case 2:
                return N(3);
#endif

            case 3:
                return N(4);
            case 4:
                {
                    try
                    {
                        N(5);
                    }
                    catch
                    {
                    }
                }
                break;
#if X
            case 5:
                return N(6);
#endif
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

Example — a group that starts in front of section 1: its `#else` behind section 2 is not an `#if`, and no build holds both, so section 2 is braced. The `#if` leads the label of section 1:

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
#if !X
            case 1:
                return N(1);
            case 2:
                while (true)
                    if (b)
                        return N(2);
#else
            case 1:
                return N(3);
#endif
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

```csharp
class C
{
    int M(int a, bool b)
    {
        switch (a)
        {
#if !X
            case 1:
                return N(1);
            case 2:
                {
                    while (true)
                    {
                        if (b)
                        {
                            return N(2);
                        }
                    }
                }
#else
            case 1:
                return N(3);
#endif
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }
}
```

Example — code of another build in a later section: with `X`, section 4 uses the local of section 1 and the label of section 2, so these two are not braced. The local of section 3 stands in a block of its own, so section 3 is braced. Section 5 is not, because the `#endif` leads its label:

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                int y = 1;
                N(y);
                break;
            case 2:
                again:
                N(2);
                break;
            case 3:
                if (b)
                {
                    int z = 3;
                    N(z);
                }
                break;
#if X
            case 4:
                y = 4;
                N(y);
                goto again;
#endif
            case 5:
                N(5);
                break;
        }
    }

    void N(int i)
    {
    }
}
```

```csharp
class C
{
    void M(int a, bool b)
    {
        switch (a)
        {
            case 1:
                int y = 1;

                N(y);
                break;

            case 2:
                again:
                N(2);
                break;

            case 3:
                {
                    if (b)
                    {
                        int z = 3;

                        N(z);
                    }
                }
                break;
#if X
            case 4:
                y = 4;
                N(y);
                goto again;
#endif
            case 5:
                N(5);
                break;
        }
    }

    void N(int i)
    {
    }
}
```

Example — code of another build directly behind the section: with `X`, it belongs to section 1 and uses `z`, so section 1 is not braced. Section 3 declares nothing and is braced:

```csharp
class C
{
    int M(int a)
    {
        switch (a)
        {
            case 1:
                if (T(out var z))
                    N(1);
                return N(2);
#if X
                again:
                return N(z);
#endif
            case 2:
                return N(3);
            case 3:
                N(4);
                return N(5);
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }

    bool T(out int i)
    {
        i = 0;

        return true;
    }
}
```

```csharp
class C
{
    int M(int a)
    {
        switch (a)
        {
            case 1:
                if (T(out var z))
                {
                    N(1);
                }

                return N(2);
#if X
                again:
                return N(z);
#endif
            case 2:
                return N(3);
            case 3:
                {
                    N(4);

                    return N(5);
                }
        }

        return 0;
    }

    int N(int i)
    {
        return i;
    }

    bool T(out int i)
    {
        i = 0;

        return true;
    }
}
```

Example — the other side: a `#pragma` in the switch, and conditional directives only in front of and behind it, do not keep section 1 unbraced, although it declares a local. The `#pragma` in front of its label keeps section 2 unbraced:

```csharp
class C
{
    void M(int a)
    {
#if X
        a++;
#endif
        switch (a)
        {
            case 1:
                int y = 1;
                N(y);
                break;
#pragma warning disable CS0618
            case 2:
                N(2);
                break;
#pragma warning restore CS0618
        }
#if X
        N(3);
#endif
    }

    void N(int i)
    {
    }
}
```

```csharp
class C
{
    void M(int a)
    {
#if X
        a++;
#endif
        switch (a)
        {
            case 1:
                {
                    int y = 1;

                    N(y);
                }
                break;
#pragma warning disable CS0618
            case 2:
                N(2);
                break;
#pragma warning restore CS0618
        }
#if X
        N(3);
#endif
    }

    void N(int i)
    {
    }
}
```

### FMT-SWITCH-011 — A `goto` into another section leaves the switch alone

The formatter MUST NOT brace any section of a switch in which an ordinary `goto` statement in one section targets a label declared in another section of the same switch, including a `goto` inside a switch nested in a section (FMT-PIPE-003). `goto case` and `goto default` MUST NOT trigger this guard. A `goto` in code the build does not compile is not read and MUST NOT trigger it either; FMT-SWITCH-010 leaves the section of the label alone unbraced when a conditional directive stands in the switch.

Why: A label inside a block is out of scope for a `goto` outside that block, so bracing the target's section would make the code fail to compile. `goto case` and `goto default` target switch labels, which stay outside the new blocks.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();

                goto target;

            case 2:
                target:
                B();
                C();
                break;
        }
    }
}
```

is left unchanged.

### FMT-SWITCH-012 — Labels in lambdas and local functions are their own scope

When it looks for a `goto` into another section (FMT-SWITCH-011), the formatter MUST ignore labels and `goto` statements inside lambdas, anonymous methods, and local functions.

Why: Each of these bodies has its own label scope; a `goto` inside a lambda can only reach a label in the same lambda, so equal label names in two sections' lambdas do not connect the sections. Treating them as a cross-section jump would leave a switch unbraced for no reason.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                Action a = () =>
                           {
                               goto target;
                               target:
                               return;
                           };
                break;

            case 2:
                Action b = () =>
                           {
                               target:
                               return;
                           };
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    Action a = () =>
                               {
                                   goto target;
                                   target:
                                   return;
                               };
                }
                break;

            case 2:
                {
                    Action b = () =>
                               {
                                   target:
                                   return;
                               };
                }
                break;
        }
    }
}
```

### FMT-SWITCH-013 — Nested switches are decided independently

The formatter MUST decide the braces of every `switch` statement on its own sections: a nested switch MUST be braced or left unbraced by its own sections, and its own shape MUST NOT make the sections of the enclosing switch braced or unbraced except through the lines it occupies in its section.

Why: Each switch is a separate decision with its own sections. An inner switch of one-line sections stays compact even when the outer switch is braced because the inner switch spans several lines.

Example:

```csharp
class C
{
    void M(int x, int y)
    {
        switch (x)
        {
            case 1:
                switch (y)
                {
                    case 1:
                        A();
                        break;

                    case 2:
                        B();
                        break;
                }

                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x, int y)
    {
        switch (x)
        {
            case 1:
                {
                    switch (y)
                    {
                        case 1:
                            A();
                            break;

                        case 2:
                            B();
                            break;
                    }
                }
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-014 — A local used by another section leaves the switch alone

The formatter MUST NOT brace any section of a switch in which a local declared directly in one section is used in another section of the same switch (FMT-PIPE-003). A local is declared directly in a section when a statement that the section owns directly, or such a statement behind a label, declares it outside any lambda, anonymous method, local-function body, or query clause:

- a local declaration, `const` included, or a deconstruction declaration (`var (a, b) = …;`, `(var a, var b) = …;`);
- a local function;
- a variable that `out var` or a pattern declares in the initializer of a local declaration, an expression statement, a `return`, `throw`, or `yield return` statement, the condition of an `if` statement, the governing expression of a nested `switch` statement, or the expression of a `lock` statement, such as `var b = F(out var o);`, `F(out var o);`, or `if (p is int n)`.

A use anywhere in the other section counts — in its statements, its nested blocks and lambdas, a nested switch, and its labels, such as a constant in `case K:` or a call in a `when` clause — before or after the declaring section. A local that is declared inside a nested block, lambda, anonymous method, local-function body, or query clause (`from a in xs where a is int n select n`) of a section, in a section of a nested switch, in the condition of an `else if`, in an embedded statement of an `if` or `else`, or in the header of a `while`, `do`, `for`, `foreach`, `using`, or `fixed` statement, and a local that is used only in the section that declares it, MUST NOT trigger this guard.

A use in code the build does not compile is not read and MUST NOT trigger this guard; FMT-SWITCH-010 leaves the declaring section alone unbraced when a conditional directive stands in the switch.

This requirement specifies the outcome only for uses by simple name; it leaves a member name behind `.` that only looks like the local's name unspecified.

Why: C# scopes a local declared directly in a switch section to the whole switch block, so another section may assign and read it, use a constant in its `case` label, and call a local function declared in a section below it. C# scopes a variable in a loop, `using`, `fixed`, or `else if` header, or in an embedded statement, to that statement, and a pattern variable in a query clause to that clause, so it never reaches another section. A block around the declaring section limits the local to that block, and the code in the other section no longer compiles (CS0103). Like a `goto` into another section (FMT-SWITCH-011), the shared local ties the sections together, so the whole switch keeps the shape the author wrote. A local declared in a nested block, a lambda, or a local function is already scoped to that body, and a local no other section uses loses nothing in a block.

Example — the local `y` of section 1 is assigned and read in section 2:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                int y = 1;

                F(y);
                break;

            case 2:
                y = 2;
                F(y);
                break;
        }
    }
}
```

is left unchanged. So is a switch whose pattern variable is used in another section:

```csharp
class C
{
    void M(int x, object p)
    {
        switch (x)
        {
            case 1:
                if (p is int n)
                {
                    F(n);
                }

                break;

            case 2:
                n = 2;
                F(n);
                break;
        }
    }
}
```

and one whose local function is called from a section above its declaration:

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case 1:
                return L();

            case 2:
                int L()
                {
                    return 1;
                }

                G();

                return L();
        }

        return 0;
    }
}
```

and one whose constant is the label of another section:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                const int K = 2;

                F(K);
                break;

            case K:
                F(x);
                break;
        }
    }
}
```

A local used only in the section that declares it does not block the braces of a switch without a conditional directive:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                int y = 1;

                F(y);
                break;

            case 2:
                F(2);
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    int y = 1;

                    F(y);
                }
                break;

            case 2:
                {
                    F(2);
                }
                break;
        }
    }
}
```

Neither does a local declared in a nested block or in a `foreach` header, even when another section uses a field of the same name:

```csharp
class C
{
    int y;

    void M(int x, int[] ys)
    {
        switch (x)
        {
            case 1:
                if (x > 0)
                {
                    int y = 1;

                    F(y);
                }

                foreach (var y in ys)
                {
                    F(y);
                }

                break;

            case 2:
                F(y);
                break;
        }
    }
}
```

```csharp
class C
{
    int y;

    void M(int x, int[] ys)
    {
        switch (x)
        {
            case 1:
                {
                    if (x > 0)
                    {
                        int y = 1;

                        F(y);
                    }

                    foreach (var y in ys)
                    {
                        F(y);
                    }
                }
                break;

            case 2:
                {
                    F(y);
                }
                break;
        }
    }
}
```

### FMT-SWITCH-015 — The inserted braces are placed as the block of a section

The braces the phase inserts MUST start their lines as FMT-BREAK-008 places the braces of a block that forms a switch section's body: the opening brace starts the next line with text below the last label, behind the comments that trail it (FMT-SWITCH-007); the first statement in the block, or the first comment on a line of its own that leads it, starts the next line with text below the opening brace; the closing brace starts the next line with text below the last statement in the block, behind the comments that trail it; and the terminal `break` that stays outside the block (FMT-SWITCH-002), or the first comment on a line of its own that leads it, starts the next line with text below the closing brace. "The next line with text" is the line directly below when the phase carries no blank line into that gap, as in the example below; where it carries one, the blank line stays between the two (FMT-SWITCH-016), as in FMT-SWITCH-016's example, and the blank-line phase decides it.

Why: The line-break phase runs before this phase (FMT-PIPE-001), because whether a section spans several lines is measured on its output (FMT-SWITCH-003, FMT-SWITCH-008), so it never sees the braces this phase inserts. A block the author wrote and a block this phase inserts are the same construct and get the same lines, whichever code writes the line breaks around the inserted braces; a placement of their own would let a braced section differ from the same block written by hand.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                A();
                B();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    B();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-016 — Brace insertion writes no blank line and carries those that lead a comment

When the phase braces a section, it MUST NOT write a blank line: the line breaks it writes in front of and behind the new braces MUST form no blank line. The leading trivia of the first statement it wraps and of the terminal `break` it leaves outside the block (FMT-SWITCH-002) crosses a new brace. Where that trivia holds a comment, the phase MUST carry it as written, every blank line in it included, as in the first example below; where it holds no comment, the phase MUST NOT carry it, so a blank line the author wrote there without a comment is not kept, as in the second example. The blank lines around and inside the new block — behind the last label, behind the opening brace, in front of the closing brace, and between the closing brace and the terminal `break` or what follows it — are then decided by the blank-line phase, which runs after this phase (FMT-PIPE-025), as for any other block.

Why: Blank lines are decided by FMT-BLANK alone. The blank-line phase sees the new block, so it decides the blank lines around it as it decides them around a block the author wrote: none behind the opening brace or in front of the closing brace (FMT-BLANK-007), and the one FMT-BLANK-011 asks for in front of a comment behind the block. A phase that also decided them would make one decision in two places (FMT-PIPE-025). A blank line in front of a comment groups the comments as the author wrote them (FMT-SWITCH-007), so it travels with the comment. A blank line without a comment in front of the first statement would land behind the new opening brace, where FMT-BLANK-007 allows none, and one in front of the terminal `break` would separate the `break` from the block it closes, which SHARED-BLANK-004 exempts from that blank line; the phase therefore carries neither.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:

                // a
                A();
                B();


                // b
                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    // a
                    A();
                    B();
                }

                // b
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

Without a comment in front of the first statement or the terminal `break`, the blank lines the author wrote there are not carried:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:

                A();
                B();

                break;

            case 2:
                C();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                {
                    A();
                    B();
                }
                break;

            case 2:
                {
                    C();
                }
                break;
        }
    }
}
```

### FMT-SWITCH-017 — A switch inside a non-verbatim interpolation is left unbraced before C# 11

When the language version is C# 10 or earlier (FMT-PIPE-008), the formatter MUST NOT brace any section of a `switch` statement that stands, at any depth, inside an interpolation of an interpolated string that is not verbatim, as FMT-BREAK-044 defines that position and its conditions; this takes precedence over FMT-SWITCH-001. The conditions are each needed:

- *Not verbatim*: a switch that stands only inside interpolations of verbatim interpolated strings is braced as FMT-SWITCH-001 states, in every language version (`b` below).
- *Inside the interpolation*: a switch that merely contains a non-verbatim interpolated string is braced as FMT-SWITCH-001 states (`c` below).
- *C# 10 or earlier*: with C# 11 or later, FMT-SWITCH-001 applies to every switch.

Why: The braces the phase inserts start lines of their own (FMT-SWITCH-015), and before C# 11 such an interpolation cannot contain a line break (FMT-BREAK-044), so braced output would not compile (FMT-PIPE-003). Placing the inserted braces on the switch's line instead would give them a placement of their own for a shape people seldom write (`sdd/policy.md`, *Code-fix coverage*), so the switch is left as written; since FMT-SWITCH-001 gives all sections of a switch one shape, no section of it is braced.

Example — the same input under C# 10 and under C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    void G()
    {
    }

    string M(int x)
    {
        var a = $"a {F(() => { switch (x) { case 1: G(); G(); return 1; default: return 2; } })} b";
        var b = $@"a {F(() => { switch (x) { case 1: G(); G(); return 1; default: return 2; } })} b";
        var c = F(() => { switch (x) { case 1: G(); return $"{x}".Length; default: return 2; } });

        return a + b + c;
    }
}
```

C# 10 — the switch of `a` stays as written; the switch of `b` stands inside a verbatim interpolation only, and the switch of `c` merely contains a non-verbatim interpolated string, so both are braced:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    void G()
    {
    }

    string M(int x)
    {
        var a = $"a {F(() => { switch (x) { case 1: G(); G(); return 1; default: return 2; } })} b";
        var b = $@"a {F(() =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        G();
                                        G();

                                        return 1;
                                    }

                                default:
                                    {
                                        return 2;
                                    }
                            }
                        })} b";
        var c = F(() =>
                  {
                      switch (x)
                      {
                          case 1:
                              {
                                  G();

                                  return $"{x}".Length;
                              }

                          default:
                              {
                                  return 2;
                              }
                      }
                  });

        return a + b + c;
    }
}
```

C# 11 — every switch is braced:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    void G()
    {
    }

    string M(int x)
    {
        var a = $"a {F(() =>
                       {
                           switch (x)
                           {
                               case 1:
                                   {
                                       G();
                                       G();

                                       return 1;
                                   }

                               default:
                                   {
                                       return 2;
                                   }
                           }
                       })} b";
        var b = $@"a {F(() =>
                        {
                            switch (x)
                            {
                                case 1:
                                    {
                                        G();
                                        G();

                                        return 1;
                                    }

                                default:
                                    {
                                        return 2;
                                    }
                            }
                        })} b";
        var c = F(() =>
                  {
                      switch (x)
                      {
                          case 1:
                              {
                                  G();

                                  return $"{x}".Length;
                              }

                          default:
                              {
                                  return 2;
                              }
                      }
                  });

        return a + b + c;
    }
}
```
