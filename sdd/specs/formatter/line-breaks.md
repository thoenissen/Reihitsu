# Formatter — Line breaks

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakPhase`, `BracePlacer`, `TokenGapNormalizer`, `LineBreakDetection`, `LineBreakTriviaUtilities`, `WidthWrapper`, `WidthConstruct`, `WidthConstructSurroundings`, `OverlongLine`, `LinePiece`, `MovedLines`, `WidthWrapMarks` |
| Uses | FMT-BLANK-001, FMT-CLEAN-001, FMT-CLEAN-010, FMT-DOC-003, FMT-DOC-014, FMT-INDENT-016, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-003, FMT-PIPE-004, FMT-PIPE-008, FMT-PIPE-021, FMT-PIPE-025, FMT-PIPE-040, FMT-PIPE-042, FMT-SPACE-001, FMT-SPACE-002, FMT-SPACE-003, FMT-SPACE-008, FMT-SPACE-009, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-037, FMT-SPACE-040, FMT-SPACE-042, FMT-SPACE-045, FMT-SPACE-046, FMT-STRUCT-001, FMT-STRUCT-026, FMT-SWITCH-017, SHARED-CHAIN-001, SHARED-CHAIN-003, SHARED-CHAIN-005, SHARED-CHAIN-006 |

This spec covers `LineBreakPhase`, the phase of the pipeline that decides where lines break (its position in the phase order is FMT-PIPE-001): brace placement, one statement, one member, and one enum member per line, the line starts of extern alias directives, using directives, and file attribute lists, the layout of argument, parameter, attribute, and type-argument lists, the clauses of a query, the orderings of an `orderby` clause, initializers and patterns, the arms of switch expressions, assignments, operators, conditionals, chains, generic constraints, attribute lists, accessor lists, the lines that switch sections, their labels, and their first statements start, and `case … when` guards. The phase adds and removes line breaks and keeps the blank lines it finds (FMT-BREAK-030), and it changes tokens only where it shapes an accessor's attribute lists (FMT-BREAK-032). This spec also covers the wrap of a line that is longer than the maximum line length (FMT-BREAK-077 to FMT-BREAK-085 and FMT-BREAK-088 to FMT-BREAK-101), which reads the finished lines and after which the phases run again (FMT-PIPE-042). The columns the resulting lines start in are decided later by FMT-INDENT, and the spaces between tokens on a line by FMT-SPACE.

The requirements of the phase are divided by area between this spec and five area specs, which share the ID prefix FMT-BREAK and together are the spec of the phase, so "this spec" in a requirement means all six: [line-breaks-statements.md](line-breaks-statements.md) (braces of blocks, statements, and switch statements), [line-breaks-declarations.md](line-breaks-declarations.md) (members, enum members, extern alias and using directives, constructor initializers, the base list behind a primary constructor, and generic constraints), [line-breaks-attributes-accessors.md](line-breaks-attributes-accessors.md) (accessor lists, expression-bodied properties, and attribute lists), [line-breaks-lists-expressions.md](line-breaks-lists-expressions.md) (lists, query clauses, the orderings of an `orderby` clause, initializers, patterns, switch-expression arms, assignments, operators, conditionals, chains, base lists, and lambda return types), and [line-breaks-joins.md](line-breaks-joins.md) (the joins of a continuation, an attached part, a part of a type, and a semicolon onto the line in front of it, and the layout of a `for` header and a tuple). This spec holds the requirements every area relies on, and its non-goals hold for every area spec.

## Non-goals

- Indentation and alignment of the lines this phase produces — FMT-INDENT. Examples here show the final output, so they include its alignment.
- How many blank lines separate statements, members, comments, and directives — FMT-BLANK. This phase keeps the blank lines it finds (FMT-BREAK-030).
- Whether an unbraced body gets braces, whether a member is expression-bodied, and whether an empty type becomes a semicolon declaration — FMT-STRUCT. Braces of switch sections — FMT-SWITCH.
- Starting a wrap because a line is long at any construct other than the break points FMT-BREAK-077 names. Everywhere else the phase only normalizes wraps the author made, apart from the shapes it always lays out over several lines (braces, object initializers, switch-expression arms, query clauses, nested conditionals).

## Requirements

### FMT-BREAK-001 — Joins never cross comments, directives, or disabled text

Wherever this phase joins two tokens onto one line, it MUST refuse the join when a comment, a preprocessor directive, or disabled text sits in the gap between them, and leave that gap's line breaks as written. Where it breaks a line, it MUST insert the line break in front of the moved token, so a comment that trailed the previous token stays at the end of the previous line.

Why: A `//` comment ends its line, so joining across it would comment out code; a directive must start its own line; and moving a comment from behind one token to behind another changes what the comment is about (FMT-PIPE-002). Every requirement below that joins lines is subject to this guard and does not repeat it.

Example — neither the comment nor the directive lets the second argument join the first:

```csharp
class C
{
    void M()
    {
        Foo(out /* why */
            var value);
        Foo(a, // first
            b);
        Foo(a,
#if X
            b);
#else
            c);
#endif
    }
}
```

is left unchanged.

### FMT-BREAK-029 — Whitespace in front of a line break is left to the cleanup phase

The phase MUST NOT remove whitespace trivia that stands directly in front of a line break, in the trailing trivia of the token or comment that ends the line: neither where it writes a line break into the leading trivia of a token it moves onto a new line, nor where it also rewrites the trailing trivia of the token in front of that line break as it places the token behind it — a `}` behind `M();`, the brace of an object initializer behind its type —, nor in front of a line break it keeps. The cleanup phase removes that whitespace (FMT-CLEAN-001), so the final output holds none. This holds wherever the token in front of the line break stands, inside the node the phase lays out or outside it.

The condition is a line break that the gap holds after the phase. Where the phase joins two tokens onto one line, the gap holds no line break afterwards, and FMT-BREAK-031 decides its whitespace: the whitespace that stood in front of the removed line break goes with the join, as in an assignment whose `=` is followed by spaces and a line break in front of `Foo()`, which becomes `x =Foo()` in the phase's output and `x = Foo()` in the final output (FMT-SPACE-002). Whitespace that starts a line, in front of its first token or comment, is not decided by this requirement.

Why: Whitespace at the end of a line has one owner, the cleanup phase, which removes it in front of every line break (FMT-CLEAN-010). A second removal in this phase reaches only the tokens of the node it rewrites, so the phase's output would depend on where a node starts, and two components would own one decision. Whitespace that ends a line decides nothing in the phases between: the spacing phase leaves the whitespace of a gap with a line break as it is (FMT-SPACE-001), and the indentation phase places lines by their first token.

Example — in

```csharp
class C
{
    void M() {
        if (true) {
            M();
        }
    }
}
```

the phase moves both `{` onto lines of their own. Its output keeps the space behind `void M()` and the space behind `if (true)`; the final output holds neither:

```csharp
class C
{
    void M()
    {
        if (true)
        {
            M();
        }
    }
}
```

Example — the phase also rewrites the trailing trivia of the token in front of a line break it writes, and keeps its whitespace there too: in

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();   }

        var c = new C { X = 1 };
    }
}
```

the phase moves the `}` behind `M();` onto a line of its own and lays out the object initializer over several lines (FMT-BREAK-021). Its output keeps the three spaces behind `M();`, the space behind `new C`, the space behind `{`, and the space behind `X = 1`, each now in front of a line break; the final output holds none of them:

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();
        }

        var c = new C
                {
                    X = 1
                };
    }
}
```

### FMT-BREAK-030 — The phase keeps the blank lines of every gap it does not join

In every gap between two tokens that this phase leaves on separate lines, whether it inserts the line break or keeps one, it MUST leave the number of blank lines as it found it: it MUST NOT insert a blank line and MUST NOT remove one. Where it joins two tokens onto one line, the gap holds no line break afterwards, so its blank lines go with the join; whether it may join is decided by the requirements above and FMT-BREAK-001.

Why: Blank lines are decided by FMT-BLANK alone, in the blank-line phase, which runs after this phase (FMT-PIPE-001). A phase that also decided them would make one decision in two places (FMT-PIPE-025): the blank-line phase would have to undo a blank line this phase inserted, or restore one it removed. Keeping the count hands every blank line to FMT-BLANK as the author wrote it.

Example — run alone, this phase leaves the input below unchanged, with the blank line above the block statement and the blank line above the comment glued to the brace of the creation's initializer:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
        }

        {
        }

        var p = new P

                /* c */ {
                    X = 2
                };
    }
}
```

In the whole pipeline, FMT-BLANK keeps the first of these blank lines and removes the second after this phase runs.

### FMT-BREAK-031 — A join writes the minimal separator, and the phase writes no other space

Where the phase joins two tokens onto one line, it MUST leave the gap between them without whitespace, unless the two tokens written without whitespace would not parse back as the same two tokens — they would read as one token, as another pair of tokens, or as the start of a comment, or a dot that ends the first touches a dot that starts the second, and the parser composes dots across the gap: two `..` written as `....` parse with the error CS8635 (unexpected character sequence `...`); there it MUST write exactly one space. The phase MUST NOT write, remove, or change whitespace in any other gap between two tokens that are on the same line before and after the phase. The spaces of every gap on one line, a joined gap included, are decided by FMT-SPACE (FMT-SPACE-002).

This holds for every join of the phase: a list element's interior wrap (FMT-BREAK-015), a list, its delimiters, and its separators (FMT-BREAK-011 to FMT-BREAK-014), an assignment's operator and value (FMT-BREAK-016), the branch behind a `?` or `:` that moves to the next line (FMT-BREAK-018), a chain's member names (FMT-BREAK-019, FMT-BREAK-020), an argument list's opening parenthesis and the token in front of it (FMT-BREAK-039), an attribute argument list's opening parenthesis and the attribute's name (FMT-BREAK-107), an element access, a conditional element access, or a null-forgiving operator and the token in front of it (FMT-BREAK-040), a binary operator that moves to the start of the next line and the operand behind it, a pattern combinator and the pattern behind it, and the type behind the `is` of a type test (FMT-BREAK-017), the gaps FMT-BREAK-041 joins, the gaps next to a query clause's keywords (FMT-BREAK-048), the `into` of a query continuation and the token in front of it (FMT-BREAK-105), a relational pattern's operator and its value (FMT-BREAK-049), a prefix operator and its operand (FMT-BREAK-050), a statement's `;` and the token in front of it (FMT-BREAK-051), the gaps next to the `.` or `::` of a name (FMT-BREAK-052), a postfix `++` or `--` and its operand (FMT-BREAK-053), an array rank specifier and the token in front of it (FMT-BREAK-054), a declaration's type and the name it declares (FMT-BREAK-056), the `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` keyword of a declaration head and the token behind it (FMT-BREAK-057), the keyword of a type declaration, a namespace, or a using declaration, or of a `ref` or `scoped` type, and the token behind it (FMT-BREAK-066), a recursive or list pattern and its designation (FMT-BREAK-067), the keywords of a `yield`, a `goto`, or a directive's head (FMT-BREAK-070), a range's `..` and its operands (FMT-BREAK-071), a spread element's or a slice pattern's `..` and what follows it (FMT-BREAK-072), the comma of an `orderby` clause and the tokens next to it (FMT-BREAK-075), the `?` of a nullable type, the `*` of a pointer type, or the `<` of a type argument list and the token in front of it (FMT-BREAK-076), the tokens of a function-pointer type through its `<` and those between an array type's brackets (FMT-BREAK-102), a constraint clause's `where` keyword and its type parameter, its type parameter and its colon, two tokens of one of its constraints, and the colon and the first constraint of a wrapped clause (FMT-BREAK-037), a base list's colon and its first base type (FMT-BREAK-042), a constructor initializer's colon and its `this` or `base` keyword (FMT-BREAK-055), an accessor list and its accessors (FMT-BREAK-024), the arrow of an expression-bodied member and its expression, and the arrow and the token in front of it where that token ends no constraint clause or constructor initializer (FMT-BREAK-026), a `when` guard (FMT-BREAK-028), a declaration's or a directive's semicolon (FMT-BREAK-009), the token behind an attribute list (FMT-BREAK-027), and the gaps inside an attribute list behind its `[`, around its target's colon, and in front of its `]` (FMT-BREAK-068).

Why: A space chosen by the kind of the joined tokens is a spacing decision, which FMT-SPACE owns; when this phase made it, the same pair was spaced one way when joined and another way when written on one line, and the phase spaced constructs such as a property's arrow even where it joined nothing. Two tokens that would read as one are the exception, because the phase's text has to be its tree (FMT-PIPE-021) and the program must not change (FMT-PIPE-003): `protected` and `internal` joined without a space read as the identifier `protectedinternal`, `-` and `-b` as `--b`, and `/` and `*p` as the start of a comment. Touching dots need the space for the same reason, because the parser composes them across the gap and the phase's text would no longer parse without a syntax error (FMT-PIPE-021): `a[1 ..⏎..2]`, whose range's `..` joins its right operand (FMT-BREAK-071), becomes `a[1 .. ..2]`, never `a[1 ....2]`; the spacing phase then removes the space in front of the first `..` and keeps the one between the two (FMT-SPACE-040), giving `a[1.. ..2]`. The structural transforms follow the same rule for the tokens they create (FMT-STRUCT-026).

Example — run alone, this phase turns

```csharp
class C
{
    public int P
        => 1;

    public int Q
    {
        get;
        protected
        internal set;
    }

    unsafe int M(bool b, int a, int* p)
    {
        N(name:
          a);

        var x = a -
                -a;
        var y = a /
                *p;

        return b ?
               1 :
               2;
    }
}
```

into a tree whose text holds `public int P=> 1;`, `public int Q{get;protected internal set;}`, `N(name:a);`, `var x = a` followed by `- -a;` on the next line, `var y = a` followed by `/ *p;`, and `return b` followed by `?1` and `:2` on lines of their own. The final output is spaced by FMT-SPACE:

```csharp
class C
{
    public int P => 1;

    public int Q { get; protected internal set; }

    unsafe int M(bool b, int a, int* p)
    {
        N(name: a);

        var x = a
                - -a;
        var y = a
                / *p;

        return b
                   ? 1
                   : 2;
    }
}
```

A gap the phase does not join keeps its whitespace: `public int R =>1;` and `public int S {get;set;}` written on one line leave the phase as they are.

One join is a recorded exception: where the phase merges the attribute lists of an accessor (FMT-BREAK-032), the shared merge that the attribute-list code fixes also use writes one space behind the merged list's `]` and behind a token it leaves touching a joined token. The spacing phase decides the same space for both pairs (FMT-SPACE-003, FMT-SPACE-008), so the final output does not depend on it. The exception is recorded as long as the phase merges the attribute lists of accessors. It covers only those two spaces: inside the merged list the merge writes no whitespace, and the gap behind each comma between two attributes, also behind a comma the first list held with a space in the input, is left without whitespace for the spacing phase (FMT-BREAK-032).

### FMT-BREAK-044 — No line break is written into a non-verbatim interpolation before C# 11

When the language version is C# 10 or earlier (FMT-PIPE-008), the formatter MUST NOT write a line break between two tokens that stand, at any depth, between the braces of an interpolation of an interpolated string that is not verbatim — one whose `InterpolatedStringExpressionSyntax` starts with `$"`, not with `$@"` or `@$"`. This takes precedence over every other requirement of this spec that would break a line there, such as the braces of a lambda or an anonymous method (FMT-BREAK-002), the statements of its block (FMT-BREAK-006), or an object initializer (FMT-BREAK-021). It binds every other phase that writes a line break as well, and takes precedence over that phase's requirements:

- *Structural transforms*: the brace transform of FMT-STRUCT-001 wraps no body that stands there, neither of an `if` or `else` nor of a loop, `using`, `lock`, `fixed`, or `do`, when an interpolation of a non-verbatim interpolated string that contains the body holds a documentation comment anywhere between its braces; such a body stays as written, at every depth of nesting, also when the comment stands nowhere near it. The condition is the comment in the interpolation, not a brace next to it: the separator FMT-STRUCT-026 writes between an inserted `{` or `}` and a comment behind it that leads the next token is a line break, and for a body nested in another body that next token depends on whether the outer body is wrapped, so the transform does not decide it brace by brace. Where no such interpolation holds a documentation comment, the body is braced as FMT-STRUCT-001 states, so `if (b) return 1;` and `while (b) return 1;` are still braced there — also when only another interpolation of the same string holds one, and when the interpolation holds only ordinary comments. Any other transform that would write a line break there is not applied to that construct, which stays as written.
- *Documentation-comment phase*: it moves no documentation comment onto a new line there. This follows from FMT-DOC-003 in every language version: a comment in an interpolation documents nothing.
- *Switch-case brace phase*: it braces no switch there (FMT-SWITCH-017).
- *Blank-line phase*: since a blank line is written with a line break, it inserts no blank line there, and this takes precedence over every blank-line requirement that would insert one, such as the blank line in front of a `return` that is not the first statement of its block (FMT-BLANK-001), so `F(() => { var a = 1; return a; })` keeps its line.

This requirement is the one statement of the structural, documentation-comment, and blank-line parts. Apart from the spaces next to a documentation comment (below), every other requirement still applies inside the interpolation. The conditions are each needed:

- *Not verbatim*: an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains is laid out as the other requirements state, in every language version.
- *At any depth*: a token inside a verbatim interpolated string, a lambda, or a nested interpolated string that stands inside the interpolation of a non-verbatim one is covered as well; a token of a lambda or block that merely contains a non-verbatim interpolated string, outside its interpolations, is not.
- *C# 10 or earlier*: with C# 11 or later, the other requirements apply inside every interpolation.

A line break the input already holds in such an interpolation is not the subject of this requirement.

A documentation comment between the braces of such an interpolation documents nothing (FMT-DOC-003), but the formatter MUST NOT lay out the spaces of its gap as around an ordinary comment. It reads the comment where the parser puts it, in the trivia of the token behind it, which takes precedence over FMT-SPACE-002, FMT-SPACE-008, FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-045, and FMT-DOC-014:

- *In front of the comments*: whitespace in front of the documentation comment, and in front of every other comment of the gap, stays as written, also behind a comma that takes no space next to code.
- *Behind the last comment*: the spacing rule of the two tokens decides, as FMT-SPACE-014 states: `F(1    /** d */ , 2)` becomes `F(1    /** d */, 2)`. Where no rule decides the token pair, whitespace stays as written here as well.
- *A missing space*: a comment that touches code gets its space as everywhere (FMT-SPACE-046), in front of it and behind it: `F(1/** d */, 2)` becomes `F(1 /** d */, 2)`, `F(/** d */2, 1)` becomes `F(/** d */ 2, 1)`, and `{a,  /** d */5}` becomes `{a,  /** d */ 5}`.

The gap behind a label's colon is the exception; FMT-SPACE-042 decides it there too.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break, at any depth (CS8967), and the parser does not report it as a syntax error, so a line break written there turns a compiling file into one that does not compile (FMT-PIPE-003). The interpolations of a verbatim interpolated string accept line breaks in every language version. Code that compiles before C# 11 already has each such interpolation on one line, so the phase never has to join one. In such an interpolation, a documentation comment is the only trivia that can lead a token on the line: an ordinary delimited comment trails the token in front of it, and a single-line comment, a directive, or disabled text would end the line. A `/** … */` comment there is a rare input, so the structural phase leaves the construct as written rather than model a layout for it; the brace transform refuses the whole interpolation by that one cheap check, instead of deciding each brace from the comment next to it. For the same reason, no phase reads the comment as the ordinary comment it would be laid out as elsewhere: what FMT-DOC-014 gives, a line break between the comment and the token behind it included, is not needed on a line that must not be broken.

Example — the same input under C# 10 and under C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate { return 1; })} b";
        var b = $@"a {F(delegate { return 1; })} b";
        var c = $"a {$@"x {F(delegate { return 1; })}"} b";
        var d = $@"a {$"x {F(delegate { return 1; })}"} b";
        var e = F(delegate { return $"x {1}".Length; });

        return a + b + c + d + e;
    }
}
```

C# 10 — `a`, `c`, and `d` keep their interpolations on one line; `b` is verbatim only, and the anonymous method of `e` stands outside the interpolation:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate { return 1; })} b";
        var b = $@"a {F(delegate
                        {
                            return 1;
                        })} b";
        var c = $"a {$@"x {F(delegate { return 1; })}"} b";
        var d = $@"a {$"x {F(delegate { return 1; })}"} b";
        var e = F(delegate
                  {
                      return $"x {1}".Length;
                  });

        return a + b + c + d + e;
    }
}
```

C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M()
    {
        var a = $"a {F(delegate
                       {
                           return 1;
                       })} b";
        var b = $@"a {F(delegate
                        {
                            return 1;
                        })} b";
        var c = $"a {$@"x {F(delegate
                             {
                                 return 1;
                             })}"} b";
        var d = $@"a {$"x {F(delegate
                             {
                                 return 1;
                             })}"} b";
        var e = F(delegate
                  {
                      return $"x {1}".Length;
                  });

        return a + b + c + d + e;
    }
}
```

Example — the body of a loop under C# 10: the interpolation of `y` holds a documentation comment, so the body stays unbraced, and those of `t` and `u` hold none, or only an ordinary comment, so the body is braced on its line:

```csharp
class C
{
    string M(bool b)
    {
        var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
        var t = $"a {F(() => { while (b) return 1; return 2; })} b";
        var u = $"a {F(() => { while (b) /* d */ return 1; return 2; })} b";

        return y + t + u;
    }

    int F(System.Func<int> f)
    {
        return f();
    }
}
```

```csharp
class C
{
    string M(bool b)
    {
        var y = $"a {F(() => { while (b) /** d */ return 1; return 2; })} b";
        var t = $"a {F(() => { while (b) { return 1; }return 2; })} b";
        var u = $"a {F(() => { while (b) /* d */ { return 1; }return 2; })} b";

        return y + t + u;
    }

    int F(System.Func<int> f)
    {
        return f();
    }
}
```

Example — a delimited documentation comment inside the interpolation, under C# 10 and under C# 11; in C# 11, it is laid out as `/* c */` is (FMT-DOC-014):

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() => { var a = 1; /** d */ return a; })} b";
        var y = $"a {F(() => { if (b) /** d */ return 1; return 2; })} b";
        var z = $"a {F(() => { if (b) return 1; /** d */ return 2; })} b";
        var u = $"a {F(() => { if (b) if (!b) return 1; /** d */ return 2; })} b";
        var v = $"a {F(() => { if (b) return 1; return 2; }) /** d */} b";
        var t = $"a {F(() => { if (b) return 1; /* c */ return 2; })} b";
        var w = $"a {F(() => { if (b) return 1; return 2; })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

C# 10 — the comment of `x` stays behind `var a = 1;`. Every `if` of `y`, `z`, `u`, and `v` stays unbraced, because its interpolation holds a documentation comment: in `y` and `z` the comment stands next to a brace the transform would insert, in `u` next to the closing brace of the inner body, and in `v` next to no brace at all. The `if` of `t`, whose interpolation holds only an ordinary comment, and of `w`, where only another interpolation of the string holds one, is braced, with the spacing that FMT-SPACE-002, FMT-SPACE-009, and FMT-SPACE-037 give inside the interpolation:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() => { var a = 1; /** d */ return a; })} b";
        var y = $"a {F(() => { if (b) /** d */ return 1; return 2; })} b";
        var z = $"a {F(() => { if (b) return 1; /** d */ return 2; })} b";
        var u = $"a {F(() => { if (b) if (!b) return 1; /** d */ return 2; })} b";
        var v = $"a {F(() => { if (b) return 1; return 2; }) /** d */} b";
        var t = $"a {F(() => { if (b) { return 1; /* c */ }return 2; })} b";
        var w = $"a {F(() => { if (b) { return 1; }return 2; })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

C# 11:

```csharp
using System;

class C
{
    int F(Func<int> f)
    {
        return f();
    }

    string M(bool b)
    {
        var x = $"a {F(() =>
                       {
                           var a = 1; /** d */

                           return a;
                       })} b";
        var y = $"a {F(() =>
                       {
                           if (b) /** d */
                           {
                               return 1;
                           }

                           return 2;
                       })} b";
        var z = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /** d */
                           }

                           return 2;
                       })} b";
        var u = $"a {F(() =>
                       {
                           if (b)
                           {
                               if (!b)
                               {
                                   return 1; /** d */
                               }
                           }

                           return 2;
                       })} b";
        var v = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       }) /** d */} b";
        var t = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1; /* c */
                           }

                           return 2;
                       })} b";
        var w = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           return 2;
                       })} {/** d */ 1} b";

        return x + y + z + u + v + t + w;
    }
}
```

Example — the spaces next to a documentation comment, under C# 10 and under C# 11:

```csharp
class C
{
    int F(int a, int b)
    {
        var x = $"a {F(1,    /** d */ 2)} b";
        var y = $"a {F(1    /** d */ , 2)} b";
        var z = $"a {F(/** d */2, 1)} b";
        var v = $"a {F(1/** d */, 2)} b";
        var w = $"a {F(1,    /* c */ 2)} b";

        return F(1,    /** d */ 2);
    }
}
```

C# 10 — in `x` and `y`, the spaces in front of the comment stay, and in `z` and `v`, the comment gets the space it lacks. `w` holds an ordinary comment, and the comment behind `return` stands outside an interpolation, so both are laid out as everywhere:

```csharp
class C
{
    int F(int a, int b)
    {
        var x = $"a {F(1,    /** d */ 2)} b";
        var y = $"a {F(1    /** d */, 2)} b";
        var z = $"a {F(/** d */ 2, 1)} b";
        var v = $"a {F(1 /** d */, 2)} b";
        var w = $"a {F(1, /* c */ 2)} b";

        return F(1, /** d */ 2);
    }
}
```

C# 11:

```csharp
class C
{
    int F(int a, int b)
    {
        var x = $"a {F(1, /** d */ 2)} b";
        var y = $"a {F(1 /** d */, 2)} b";
        var z = $"a {F(/** d */ 2, 1)} b";
        var v = $"a {F(1 /** d */, 2)} b";
        var w = $"a {F(1, /* c */ 2)} b";

        return F(1, /** d */ 2);
    }
}
```

### FMT-BREAK-063 — A line break a join removes counts by the construct around it

Where a construct is laid out by whether it, or one of its elements, spans several lines, a line break that a join of this phase removes inside that construct MUST count by the construct's kind, whichever requirement of this phase makes the join:

- **It does not count** for a list FMT-BREAK-012 lays out — an argument list, a parameter list, and an attribute argument list —, for a bracketed argument list that holds an index and an angle-bracket list FMT-BREAK-014 joins, for an indexer's parameter list FMT-BREAK-058 joins, for a conditional expression (FMT-BREAK-018), for an array initializer (FMT-BREAK-046, FMT-BREAK-108), for a constraint clause (FMT-BREAK-037), for an `orderby` clause (FMT-BREAK-075), and for the pattern of a `case` label, whose `when` guard FMT-BREAK-028 places. The construct is judged on the lines it has once the join is made, so a construct that spans several lines only because of the removed line break is laid out as the line it becomes: a list stays single-line, a conditional expression keeps `?` and `:` on its line, an array initializer keeps its braces on the line, a constraint clause and an `orderby` clause stay unwrapped, and a `when` guard stays on its label's line. For a list this holds wherever the join stands inside an element: directly in the element, inside a nested list at every depth, and inside a construct nested in the element whose lines FMT-BREAK-015 does not join, such as an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer, in a chain or not.
- **It counts** for a construct FMT-BREAK-022 decides — a collection expression, a list pattern, a property pattern clause, a parenthesized pattern, a positional pattern clause, and a complex element initializer: one that spans several lines only because of the removed line break gets one element per line, and the join is made inside its element. Such a construct nested in a construct of the first bullet passes the count on: it spans several lines, so a list FMT-BREAK-012 lays out around it becomes one element per line (FMT-BREAK-013), a conditional expression around it gets one branch per line, and an array initializer around it puts its braces on lines of their own (FMT-BREAK-046) and gets one element per line (FMT-BREAK-108). A construct that stands inside a `for` header or a tuple is no construct around the joined line breaks in this sense: FMT-BREAK-099 and FMT-BREAK-100 join the line breaks inside it as well.

The joins this covers are every join of this phase. Among them are a wrap inside a list element (FMT-BREAK-015), the line break in front of the opening brace of an array initializer on one line inside a list element (FMT-BREAK-046), the line breaks around an assignment operator (FMT-BREAK-016, FMT-BREAK-047), a split member access (FMT-BREAK-020, SHARED-CHAIN-003, SHARED-CHAIN-006, FMT-BREAK-061), the line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line (FMT-BREAK-062), the line breaks inside an attribute list behind its `[`, around its target's colon, and in front of its `]` (FMT-BREAK-068), the line break in front of the opening parenthesis of an argument list (FMT-BREAK-039) or of an attribute argument list (FMT-BREAK-107) and in front of its closing parenthesis (FMT-BREAK-059), the line break in front of an element access or a null-forgiving operator (FMT-BREAK-040), the continuations of FMT-BREAK-041, a lambda's return type (FMT-BREAK-045), a query clause's keyword (FMT-BREAK-048), the `into` of a query continuation (FMT-BREAK-105), a relational pattern's value (FMT-BREAK-049), a prefix operator's operand (FMT-BREAK-050), a name split at its `.` or `::` (FMT-BREAK-052), a postfix `++` or `--` (FMT-BREAK-053), an array rank specifier (FMT-BREAK-054), a nullable type's `?`, a pointer type's `*`, or a type argument list's `<` (FMT-BREAK-076), the line breaks inside a function-pointer type and between an array type's brackets (FMT-BREAK-102), a line break next to the comma of an `orderby` clause (FMT-BREAK-075), a declaration's type and the name it declares (FMT-BREAK-056), the keyword of a type declaration, a namespace, or a using declaration, or of a `ref` or `scoped` type (FMT-BREAK-066), a pattern's designation (FMT-BREAK-067), and the join of a nested single-line list behind its opening delimiter (FMT-BREAK-012) or of a nested index or angle-bracket list onto one line (FMT-BREAK-014), and the line breaks an author wrote inside a `for` header (FMT-BREAK-099) and inside a tuple (FMT-BREAK-100).

The conditions, each with both sides:

- **A line break the join removes.** A line break that a comment, a directive, or disabled text keeps in the gap (FMT-BREAK-001) is not removed and counts for every construct: in `N(a // c⏎.Length, i)` the comment keeps the line break in front of `.Length`, so the argument spans two lines and the list gets one argument per line, while in `N(a⏎.Length, -⏎i)` both line breaks are removed and the list stays on one line.
- **Inside the construct.** The line break stands between the construct's first and last token. A line break in front of the construct's first token is not inside it and decides nothing about the construct: `M⏎(1, 2)` joins the `(` onto `M` (FMT-BREAK-039), and the list `(1, 2)` is single-line as written; `M(1,⏎2)` holds its line break inside the list, between two arguments, and gets one argument per line (FMT-BREAK-012).

This requirement decides only line breaks a join removes. A line break this phase keeps counts as written; a line break this phase writes counts as the requirement of the construct around it states (FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-018, FMT-BREAK-022, FMT-BREAK-061). This requirement specifies the count for the constructs it names and leaves every other construct to the requirements that lay it out.

Why: A list, an index, a conditional expression, an array initializer, a constraint clause, and an `orderby` clause ask whether their parts are on one line. A line break that only split one part never separated two parts; once the phase joins it, the part is on one line, and keeping the construct wrapped would lay out a one-line construct as multi-line because of a line break that no longer exists. The first pass then already gives the construct its final layout, so formatting its output again leaves it unchanged (FMT-PIPE-004). The constructs of FMT-BREAK-022 keep the one-element-per-line layout their author's line breaks give them, whichever requirement later removes such a line break, as the maintainer decided for them (FMT-BREAK-022). One statement of the count keeps the requirements of the joins and of the constructs from naming the joins each on their own, which drifts as joins are added.

Example — the removed line breaks leave a list, an index list, a conditional expression, an array initializer, and a parameter list on one line, also in a nested list:

```csharp
using System;

class A : Attribute;

class C
{
    void M(int[] a, int[,] g, int i, bool b)
    {
        N(a
            .Length, -
            i);
        N(N(
            i, 1), 0);
        _ = g[N(i
            ),
            0];

        var x = b ? N
            (i) : i
            ++;
        var y = new[] { N
            (i), 0 };
    }

    void P([A]
        int a, int b = int
        .MaxValue)
    {
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

```csharp
using System;

class A : Attribute;

class C
{
    void M(int[] a, int[,] g, int i, bool b)
    {
        N(a.Length, -i);
        N(N(i, 1), 0);
        _ = g[N(i), 0];

        var x = b ? N(i) : i++;
        var y = new[] { N(i), 0 };
    }

    void P([A] int a, int b = int.MaxValue)
    {
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

Example — a collection expression and a list pattern still count the removed line break and get one element per line, and a collection expression in an argument makes its argument list one argument per line:

```csharp
class C
{
    void M(int i, int[] o)
    {
        int[] z = [N
            (i), 0];

        N(Sum([N
            (i), 0]), 0);
        _ = o is [>
            1, 2];
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }

    int Sum(int[] v)
    {
        return 0;
    }
}
```

```csharp
class C
{
    void M(int i, int[] o)
    {
        int[] z = [
                      N(i),
                      0
                  ];

        N(Sum([
                  N(i),
                  0
              ]),
          0);
        _ = o is [
                     > 1,
                     2
                 ];
    }

    int N(int x)
    {
        return x;
    }

    int N(int x, int y)
    {
        return x;
    }

    int Sum(int[] v)
    {
        return 0;
    }
}
```

Example — a comment keeps the line break in front of the first link, which then counts, and the list gets one argument per line:

```csharp
class C
{
    void M(int[] a, int i)
    {
        N(a // c
            .Length, i);
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

```csharp
class C
{
    void M(int[] a, int i)
    {
        N(a // c
          .Length,
          i);
    }

    int N(int x, int y)
    {
        return x;
    }
}
```

### FMT-BREAK-077 — A line over the maximum line length is wrapped at its break points

When a line of the formatted document is longer than the maximum line length of the run (FMT-PIPE-040), its length counted as FMT-BREAK-078 states, and the line has a break point, the formatter MUST break the line there, and MUST check every resulting line again, until no line over the maximum has a break point left. The break points are the member-access chains FMT-BREAK-082 names, the argument and parameter lists FMT-BREAK-083 names, the `orderby` clauses FMT-BREAK-088 names, the operator chains FMT-BREAK-089 names, the conditional expressions of FMT-BREAK-091, the pattern chains of FMT-BREAK-092, the collection expressions, patterns, and element initializers FMT-BREAK-093 names, the array initializers of FMT-BREAK-095, the base lists of FMT-BREAK-096, and the `for` headers of FMT-BREAK-099. FMT-BREAK-090, FMT-BREAK-094, FMT-BREAK-097, and FMT-BREAK-101 state which neighbours of them are no break points, and FMT-BREAK-084, FMT-BREAK-085, and FMT-BREAK-100 where none of them is broken. A construct is a break point of a line when the line is one of the construct's lines and a gap that the construct's multi-line form breaks holds no line break, whichever of its lines that gap stands on; a construct that already has its multi-line form has no such gap left. A gap whose line break the phases remove is never a gap of a break point: every line break the wrap writes stays in every later run of the phases, apart from those of an `orderby` clause or a `for` header that fits on one line again, which FMT-BREAK-088 and FMT-BREAK-099 decide and only a break that moves the clause or the header causes, and those of a `for` header in which a gap next to a comment gets a line break because of the wrap, which FMT-BREAK-099 lays out again. Each break therefore uses up a gap that only a break in front of it, or one next to a comment in its `for` header, can give back; a gap next to a comment is never given back, and a line waits only for lines in front of it (*A line that another break moves*), so every repetition breaks at least one line, and the wrap ends. Which break point goes first is decided by FMT-BREAK-079, FMT-BREAK-080, and FMT-BREAK-081, and the layout of the wrapped document by FMT-PIPE-042.

- **A line within the maximum.** A line exactly as long as the maximum, or shorter, MUST NOT be wrapped because of its length. A wrap the author wrote MUST NOT be joined because the joined line would fit; the joins of this phase look at no length.
- **A construct the author broke in part.** A construct is on one line or in its multi-line form as soon as one of its lines is longer than the maximum, never partly broken: the formatter MUST then break every gap of the multi-line form, also when the long line itself holds none of the unbroken gaps, and when breaking them makes that line no shorter. A construct's lines are those from its first token through its last one, the lines between the braces of a block, an initializer, or a switch expression inside it included; since the construct is the outermost one (FMT-BREAK-079), it is broken before the code between the braces. A construct whose lines are all within the maximum keeps the author's line breaks, except in a `for` header: there no authored line break is kept that can be joined, and a construct that cannot stand on one line gets its multi-line form without a line that is too long (FMT-BREAK-099). An operator chain (FMT-BREAK-089), an array initializer whose elements each stand on one line (FMT-BREAK-095, FMT-BREAK-108), a base list (FMT-BREAK-096), and a member-access chain (FMT-BREAK-082) can be broken in part; every other break point gets its multi-line form from the first line break between two of its elements, and from an element over several lines as the requirement that lays it out states. A member-access chain with a line that is too long between the braces of a lambda's block, or in an argument list over several lines, is therefore broken like an operator chain with one.
- **A line without a break point.** The line MUST stay as long as it is, such as one that holds a long string literal.
- **A line that another break moves.** A line break can move the lines below it that are aligned to the code it moves, directly or through another line. A line MUST NOT be wrapped because of its length while a line in front of it that is longer than the maximum still has a break point to break whose line breaks can move it, also when the line in front breaks at another break point first, as FMT-BREAK-080 orders them. It MUST be measured in the columns it has once no such break is left, so a line that is within the maximum there MUST NOT be wrapped. Only a line, or a part of one, that is longer than the maximum in every column need not wait (FMT-PIPE-042). A line in front that is within the maximum, or that has no break point, keeps no line waiting; a gap on it is broken only together with the construct of a longer line.
- **A line that stays over the maximum.** A line MUST be broken at its break points also when a resulting line is still longer than the maximum.

The wrap itself inserts line breaks only: it MUST NOT remove a line break or a blank line. A comment that stands in a gap the wrap breaks stays on the line in front of the break, as it does when this phase breaks the gap: `Register(a, /* c */ b)` becomes `Register(a, /* c */⏎b)`.

Why: A line that runs past the limit is cut off or scrolled in an editor and a review, so its construct is laid out over several lines, in the form the formatter gives it when an author wraps it. The maintainer decided that only such lines are wrapped: a wrap that fits is the author's choice, and joining it would undo a layout chosen for reading. A construct over the limit is laid out in one of the two usual forms, on one line or stacked, and a mix of both is neither; the maintainer decided this for a construct the author broke in part, and that a line between braces counts for the construct around them, a member-access chain included, since the construct is on several lines anyway. Breaking a line that no break makes short enough still leaves the shortest line its constructs allow. A wrap whose line breaks the phases remove would be written again in every repetition and never end. A line that is over the limit only until the line above it breaks is not over the limit in the finished document, so nothing in it has to be wrapped. A break written before the line above has made all of its own would stay, since a wrap that fits is kept, and formatting the output again could then give another layout (FMT-PIPE-004).

Example — with the maximum line length 80; the first call's line has 80 characters and the second one's 81, the third call is wrapped within the limit, and the literal, whose line has 82 characters, holds no break point:

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner, module.Kind, module.Order);
        registry.Register(module.Name, module.Owner, module.Kind, module.Orders);
        registry.Register(module.Name,
                          module.Owner);

        var text = "This literal has no break point, so its line stays as it is.";
    }
}
```

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner, module.Kind, module.Order);
        registry.Register(module.Name,
                          module.Owner,
                          module.Kind,
                          module.Orders);
        registry.Register(module.Name,
                          module.Owner);

        var text = "This literal has no break point, so its line stays as it is.";
    }
}
```

Example — with the maximum line length 80; breaking the first line moves the second one, which then has 76 characters, so its call `Read(section, 1)` stays on its line:

```csharp
class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.FindModule(section, revision, true).Value = repository.Load(section,
                                                                             Read(section, 1));
    }

    string Read(string section, int index)
    {
        return section;
    }
}
```

```csharp
class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.FindModule(section,
                            revision,
                            true).Value = repository.Load(section,
                                                          Read(section, 1));
    }

    string Read(string section, int index)
    {
        return section;
    }
}
```

Example — with the maximum line length 80; the first line breaks at the list of the first `Read` and, still 90 characters long, at the one of `FindModule` too; only this second break moves the line of `Read(section, 1)`, which waits for it and then has 76 characters:

```csharp
class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.FindModule(section, revision, true).Value = repository.Load(Read(section, revision),
                                                                             Read(section, 1));
    }

    string Read(string section, int index)
    {
        return section;
    }
}
```

```csharp
class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.FindModule(section,
                            revision,
                            true).Value = repository.Load(Read(section,
                                                               revision),
                                                          Read(section, 1));
    }

    string Read(string section, int index)
    {
        return section;
    }
}
```

Example — with the maximum line length 80; each construct with a line that is too long is broken fully, although none of these lines holds a gap between two of its elements; the lines of `margin` fit, so it keeps its layout:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IStorage<TFirst, TSecond, TThird>;

class OrderStorage : IOrderRepository, IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

class C
{
    void M(dynamic access, dynamic module)
    {
        object[] values = {
                              1, 2, 3,
                              access.GetNameOf(module.Name, module.Owner, module.Priority),
                              4, 5, 6
                          };
        string[] names = {
                             "one", "two", "three",
                             "the name of the configuration that is read at the start",
                             "four", "five", "six"
                         };
        var size = module.Width + module.Height
                   + access.GetSizeOf(module.Name, module.Owner, module.Priority, 1);
        var margin = module.Left + module.Right
                     + module.Border;
    }
}
```

```csharp
interface IOrderRepository;

interface IOrderService;

interface IStorage<TFirst, TSecond, TThird>;

class OrderStorage : IOrderRepository,
                     IOrderService,
                     IStorage<IOrderRepository, IOrderService, IStorage<int, int, string>>;

class C
{
    void M(dynamic access, dynamic module)
    {
        object[] values = {
                              1,
                              2,
                              3,
                              access.GetNameOf(module.Name,
                                               module.Owner,
                                               module.Priority),
                              4,
                              5,
                              6
                          };
        string[] names = {
                             "one",
                             "two",
                             "three",
                             "the name of the configuration that is read at the start",
                             "four",
                             "five",
                             "six"
                         };
        var size = module.Width
                   + module.Height
                   + access.GetSizeOf(module.Name,
                                      module.Owner,
                                      module.Priority,
                                      1);
        var margin = module.Left + module.Right
                     + module.Border;
    }
}
```

Example — with the maximum line length 80; a line between the braces is too long, so the operator chain and the array around them are broken fully, and the lines between the braces then fit; every line of `sum` fits, so it keeps its layout, while an array with an element over several lines gets one element per line also where every line fits (FMT-BREAK-108):

```csharp
using System.Collections.Generic;
using System.Linq;

class Section
{
    public string Name { get; set; }
}

class C
{
    void M(dynamic access, Section module, int width, List<int> names)
    {
        var total = width + names.Count + names.Sum(name =>
                                                    {
                                                        return access.GetSizeOf(name, module, 1);
                                                    });
        var sum = width + names.Count + names.Sum(name =>
                                                  {
                                                      return name + 1;
                                                  });
        Section[] sections = { access.First, access.Second, new Section
                                                            {
                                                                Name = access.Find(module, 100)
                                                            } };
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class Section
{
    public string Name { get; set; }
}

class C
{
    void M(dynamic access, Section module, int width, List<int> names)
    {
        var total = width
                    + names.Count
                    + names.Sum(name =>
                                {
                                    return access.GetSizeOf(name, module, 1);
                                });
        var sum = width + names.Count + names.Sum(name =>
                                                  {
                                                      return name + 1;
                                                  });
        Section[] sections = {
                                 access.First,
                                 access.Second,
                                 new Section
                                 {
                                     Name = access.Find(module, 100)
                                 }
                             };
    }
}
```

### FMT-BREAK-078 — The length of a line ends with its code

The length of a line is the number of UTF-16 code units, the unit of a .NET string's length, from its first column through the end of the last token on it, the indentation, the spacing, and every comment in front of that end included; of a token that spans lines, the characters it has on the line count. Comments and whitespace behind the last token MUST NOT count. A line without a token — a comment, a directive, or disabled text — has no length under this requirement and is not wrapped.

Why: The wrap moves code, not comments. When the code fits and only the comment at the end of the line runs over the limit, breaking the code leaves the comment as long as it was, as the maintainer decided. A comment in front of code pushes that code to the right, so it counts. UTF-16 code units give one length for the same text on every machine; the columns an editor shows depend on its font.

Example — with the maximum line length 80; the code of the first line ends in column 53, the code of the second one behind column 80, and the comment in front of the third one's code counts:

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner); // the owner may be empty here
        registry.Register(module.Name, module.Owner, module.Kind, module.Versions); // all
        /* the short form */ registry.Register(module.Name, module.Owner, module.Kind);
    }
}
```

```csharp
class C
{
    void M(dynamic registry, dynamic module)
    {
        registry.Register(module.Name, module.Owner); // the owner may be empty here
        registry.Register(module.Name,
                          module.Owner,
                          module.Kind,
                          module.Versions); // all
        /* the short form */ registry.Register(module.Name,
                                               module.Owner,
                                               module.Kind);
    }
}
```

### FMT-BREAK-079 — The outermost break point of a line breaks first, and fully

Of the break points of a line that is longer than the maximum line length (FMT-BREAK-077), the formatter MUST break one that lies inside no other break point of that line, and MUST break it fully, into its multi-line form: every gap that form breaks, those on other lines included — never only as many as make the line fit. A break point inside it MUST NOT be broken unless a resulting line that holds it is still longer than the maximum, or it stands in a `for` header and cannot stand on one line (FMT-BREAK-099). A chain contains the argument lists of its links and of its root, and everything inside them; an `orderby` clause contains its orderings; an operator chain, a conditional expression, and a pattern chain contain their operands, branches, and patterns; an initializer, a collection expression, a delimited pattern, and a base list contain their elements; and the header of a `for` statement contains its three parts.

Why: The outermost construct is the one the line is about, so breaking it first shows the structure of the statement, while an inner list broken on its own leaves the line's structure hidden behind it. A partly broken chain or list hides its later parts at the end of a line, as a partly wrapped one does (FMT-BREAK-012, SHARED-CHAIN-005). The maintainer decided this order.

Example — with the maximum line length 80; in `a`, breaking the chain is enough, and the argument list of `Insert` stays on its line; in `b`, the line of `.Select(…)` still has 86 characters, and the argument list inside it breaks as well:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, string replacement, string separator)
    {
        var a = names.Where(x => x.Length > 3).Select(x => x.Insert(0, separator)).ToList();
        var b = names.Where(x => x.Length > 3).Select(x => Join(x.Trim(), names.Count, replacement, separator)).ToList();
    }

    string Join(string name, int count, string replacement, string separator)
    {
        return name;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, string replacement, string separator)
    {
        var a = names.Where(x => x.Length > 3)
                     .Select(x => x.Insert(0, separator))
                     .ToList();
        var b = names.Where(x => x.Length > 3)
                     .Select(x => Join(x.Trim(),
                                       names.Count,
                                       replacement,
                                       separator))
                     .ToList();
    }

    string Join(string name, int count, string replacement, string separator)
    {
        return name;
    }
}
```

### FMT-BREAK-080 — Of two break points side by side, the last one on the line breaks first

When several break points of a line lie inside no other break point of that line, the formatter MUST break the last of them first, the one whose code stands furthest to the right, and MUST break one in front of it only when the line that holds it is still longer than the maximum line length. This holds, for example, for the two sides of an assignment and for a lambda's parameter list and the calls in its body. FMT-BREAK-081 and FMT-BREAK-098 state the two exceptions: the parameter list of a primary constructor and the pattern of a `case` label.

Why: The head of the statement and a lambda's short parameter list stay readable, and the part that is wrapped is the one that runs over the limit. The maintainer decided this order.

Example — with the maximum line length 80; in the first statement, breaking the last list is enough; in the second one, the line in front of it is still too long, and its list breaks too; in the third one, the lambda's parameter list stays on its line:

```csharp
using System;

class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.Find(section, revision).Value = repository.Load(section, revision, 1);
        registry.FindModule(section, revision, true).Value = repository.Load(section, revision);
        Subscribe((sender, message) => repository.Forward(sender, message, revision));
    }

    void Subscribe(Action<string, string> handler)
    {
    }
}
```

```csharp
using System;

class C
{
    void M(dynamic registry, dynamic repository, string section, int revision)
    {
        registry.Find(section, revision).Value = repository.Load(section,
                                                                 revision,
                                                                 1);
        registry.FindModule(section,
                            revision,
                            true).Value = repository.Load(section,
                                                          revision);
        Subscribe((sender, message) => repository.Forward(sender,
                                                          message,
                                                          revision));
    }

    void Subscribe(Action<string, string> handler)
    {
    }
}
```

### FMT-BREAK-081 — The parameter list of a primary constructor breaks before its base type's arguments

When the parameter list of a primary constructor and a break point inside the type's base list stand on one line that is longer than the maximum line length, the formatter MUST break the parameter list first, although it stands in front (FMT-BREAK-080). The base list then starts a line of its own (FMT-BREAK-087), and the arguments of its base type MUST be broken only when that line is still longer than the maximum. The same holds when the break point is the base list itself (FMT-BREAK-096), which then breaks only when its own line is still longer than the maximum, and before the arguments of its base type. A parameter list with fewer than two parameters is no break point (FMT-BREAK-083), so the arguments of the base type break in the line they stand on.

Why: The parameter list belongs to the type itself, and the base type's arguments then stay on one line close to it. The maintainer decided this order.

Example — with the maximum line length 80:

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

class OrderService(IOrderRepository orders, ILogger logger) : Service(orders, logger);

class DefaultOrderService(ILogger logger) : Service(new OrderRepository(), logger);

class OrderRepository : IOrderRepository;
```

```csharp
interface IOrderRepository;

interface ILogger;

class Service(IOrderRepository orders, ILogger logger)
{
    object _orders = orders;
    object _logger = logger;
}

class OrderService(IOrderRepository orders,
                   ILogger logger)
    : Service(orders, logger);

class DefaultOrderService(ILogger logger) : Service(new OrderRepository(),
                                                    logger);

class OrderRepository : IOrderRepository;
```

Example — with the maximum line length 80; the `+` in the base type's arguments does not hold the parameter list back:

```csharp
class Weight(int sum, string name)
{
    object[] _values = [sum, name];
}

class OrderWeight(int first, int second, string name) : Weight(first + second, name);
```

```csharp
class Weight(int sum, string name)
{
    object[] _values = [sum, name];
}

class OrderWeight(int first,
                  int second,
                  string name)
    : Weight(first + second, name);
```

### FMT-BREAK-082 — A chain with several calls breaks behind its first call

A member-access chain with two or more invoked links (SHARED-CHAIN-001) is a break point: the formatter MUST break it in front of every link behind its first invoked link, the multi-line form SHARED-CHAIN-005 gives a wrapped chain. The property reads in front of the first invoked link MUST stay on the root's line, also when that line stays longer than the maximum line length. The chain is broken as soon as one of its lines is longer than the maximum, whichever line that is, a line between the braces of a lambda's block and a line of an argument list included, and also when that makes the line no shorter (FMT-BREAK-077, *A construct the author broke in part*); a chain whose lines all fit keeps the author's line breaks, except in a `for` header, where FMT-BREAK-099 joins it or, when it cannot stand on one line, breaks it fully. A chain without an invoked link MUST NOT be broken because of its length. A chain with one invoked link MUST NOT be broken because of its length either: the argument lists inside it are break points of their own (FMT-BREAK-083), and the property reads behind that link MUST stay behind it, also when their line stays longer than the maximum.

An invocation the chain starts with, such as `Load(a)` in `Load(a).First()`, is the chain's root, not a link.

Why: The first link and the first call stay on the root's line (SHARED-CHAIN-003, SHARED-CHAIN-005), so a chain has steps to put on lines of their own only from its second call on. A run of property reads says where a value is, not what is done to it; splitting it line by line would also take a type name such as `Microsoft.CodeAnalysis.CSharp.SyntaxFactory` apart in front of a call. The maintainer decided that such a run stays on one line, in front of a call and behind a chain's only call alike, and that a chain around a line that is too long is stacked, since later calls behind the brace or the last argument of an earlier one would leave a mix of one line and stacked.

Example — with the maximum line length 80; the chain of property reads stays long, the chain with one call breaks at its arguments, and the chains with several calls break behind the first call, a property read behind a later call included:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic order, List<string> names, string culture, string fallback)
    {
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(culture, fallback, true, false);
        var count = names.Where(x => x.Length > 3).Select(x => x.Trim()).ToList().Count;
        var first = this.Settings.Lines.Where(x => x.Length > 3).First(x => x != culture);
    }

    C Settings { get; set; }

    List<string> Lines { get; set; }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic order, List<string> names, string culture, string fallback)
    {
        var street = order.Customer.PrimaryContact.PostalAddress.StreetName.OriginalText;
        var name = order.Customer.PrimaryContact.GetName(culture,
                                                         fallback,
                                                         true,
                                                         false);
        var count = names.Where(x => x.Length > 3)
                         .Select(x => x.Trim())
                         .ToList()
                         .Count;
        var first = this.Settings.Lines.Where(x => x.Length > 3)
                                       .First(x => x != culture);
    }

    C Settings { get; set; }

    List<string> Lines { get; set; }
}
```

Example — with the maximum line length 80; property reads behind the only call stay behind it, whether that call has no list to break, as in `street`, or one that breaks, as in `city`:

```csharp
class C
{
    void M(dynamic repository, string name, string owner)
    {
        var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
        var city = repository.GetCustomer(name, owner).PostalAddress.City.OriginalText.Value;
    }
}
```

```csharp
class C
{
    void M(dynamic repository, string name, string owner)
    {
        var street = repository.GetCustomerByName(name).PostalAddress.Street.OriginalText;
        var city = repository.GetCustomer(name,
                                          owner).PostalAddress.City.OriginalText.Value;
    }
}
```

Example — with the maximum line length 80; in `sizes`, `texts`, and `found`, the line that is too long holds no `.` the chain breaks at, and the chain is broken there all the same; the call in `found` then fits on its line, and the first line of `texts` stays long; every line of `known` fits, so it keeps its layout:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<int> names)
    {
        var sizes = names.Where(name =>
                                {
                                    return access.GetSizeOf(name, module, module.Name, 1);
                                }).Select(name => name + 1).ToList();
        var texts = access.Load("the name of the configuration that is read at the start",
                                module.Name).Trim().ToUpper();
        var found = names.Where(name => name > 1).Select(name =>
                                                         {
                                                             return access.GetSize(name, 1);
                                                         }).ToList();
        var known = names.Where(name =>
                                {
                                    return name > 1;
                                }).Select(name => name + 1).ToList();
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<int> names)
    {
        var sizes = names.Where(name =>
                                {
                                    return access.GetSizeOf(name,
                                                            module,
                                                            module.Name,
                                                            1);
                                })
                         .Select(name => name + 1)
                         .ToList();
        var texts = access.Load("the name of the configuration that is read at the start",
                                module.Name)
                          .Trim()
                          .ToUpper();
        var found = names.Where(name => name > 1)
                         .Select(name =>
                                 {
                                     return access.GetSize(name, 1);
                                 })
                         .ToList();
        var known = names.Where(name =>
                                {
                                    return name > 1;
                                }).Select(name => name + 1).ToList();
    }
}
```

### FMT-BREAK-083 — An argument list or a parameter list breaks between its elements

An argument list in parentheses and a parameter list in parentheses, each with two or more elements, are break points: the formatter MUST put every element on its own line, with the first one behind the opening parenthesis (FMT-BREAK-011, FMT-BREAK-012). The argument list may be that of a call, an object creation, a constructor initializer, or a base type; the parameter list is any that FMT-BREAK-011 names except an indexer's: a method's, a constructor's, an operator's, a delegate's, a local function's, a primary constructor's, a record's, a union's case-type list, an anonymous method's, and a parenthesized lambda's.

A list with one element MUST NOT be broken because of its length; a chain or a list inside that element is a break point of its own. A list whose elements the phases join onto one line whenever a line break stands between two of them is no break point either (FMT-BREAK-077). Today these are an index list, a type argument list, a type parameter list, and a function-pointer parameter list (FMT-BREAK-014), the calling conventions of a function-pointer type (FMT-BREAK-102), and an indexer's parameter list (FMT-BREAK-058). An argument list inside an index is a break point like any other; an operator directly in an index or an array size is none (FMT-BREAK-101).

Why: The first element stays behind the opening parenthesis, so a list with one element has no gap to break. A line break the phases remove cannot be kept by a wrap.

Example — with the maximum line length 80; the constructor's initializer already stands on a line of its own (FMT-BREAK-010) and breaks only where that line is too long; the indexer's parameter list and the list with one argument stay long:

```csharp
using System.Collections.Generic;

delegate void Handler(string sender, string message, int revision, bool isCritical);

class B
{
    protected B(string sender, string message, int revision)
    {
    }
}

class C : B
{
    int[] _values = [];

    C(string sender, string message, int revision, int priority, bool isCritical)
        : base(sender.Trim(), message.Trim(), revision + priority)
    {
    }

    C(string message, int revision)
        : base("the sender of every message without one", message.Trim(), revision)
    {
    }

    int this[string firstName, string secondName, int revision, bool isCritical] => 1;

    void M(string sender, int revision)
    {
        var a = new Dictionary<List<string>, Dictionary<int, string>>(revision, null);
        var b = _values[Compute(sender.Length, revision, sender.Length + revision, 1)];
        var c = Identity("a list with one argument has nothing to break between");
    }

    int Compute(int length, int revision, int sum, int factor)
    {
        return length;
    }

    string Identity(string text)
    {
        return text;
    }
}
```

```csharp
using System.Collections.Generic;

delegate void Handler(string sender,
                      string message,
                      int revision,
                      bool isCritical);

class B
{
    protected B(string sender, string message, int revision)
    {
    }
}

class C : B
{
    int[] _values = [];

    C(string sender,
      string message,
      int revision,
      int priority,
      bool isCritical)
        : base(sender.Trim(), message.Trim(), revision + priority)
    {
    }

    C(string message, int revision)
        : base("the sender of every message without one",
               message.Trim(),
               revision)
    {
    }

    int this[string firstName, string secondName, int revision, bool isCritical] => 1;

    void M(string sender, int revision)
    {
        var a = new Dictionary<List<string>, Dictionary<int, string>>(revision,
                                                                      null);
        var b = _values[Compute(sender.Length,
                                revision,
                                sender.Length + revision,
                                1)];
        var c = Identity("a list with one argument has nothing to break between");
    }

    int Compute(int length, int revision, int sum, int factor)
    {
        return length;
    }

    string Identity(string text)
    {
        return text;
    }
}
```

### FMT-BREAK-084 — Attributes are not wrapped because of their length

Neither an attribute argument list nor a break point inside an attribute MUST be broken because of its line's length, whatever owns the attribute. A parameter list around an attribute is a break point like any other (FMT-BREAK-083). An attribute argument list the author wraps keeps the layout FMT-BREAK-012 gives it.

Why: Attributes often hold rows of data, such as those of a data-driven test, which read as rows; one argument per line would make each row a block. The maintainer decided that attributes keep their line.

Example — with the maximum line length 80:

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
    void M()
    {
    }

    void N([SuppressMessage("Design", "CA1801")] int first, int second, int third)
    {
    }
}
```

```csharp
using System.Diagnostics.CodeAnalysis;

class C
{
    [SuppressMessage("Design", "CA1031", Justification = "Reported to the caller.")]
    void M()
    {
    }

    void N([SuppressMessage("Design", "CA1801")] int first,
           int second,
           int third)
    {
    }
}
```

### FMT-BREAK-085 — Nothing inside an interpolated string is wrapped because of its length

A break point that stands, at any depth, inside an interpolated string MUST NOT be broken because of its line's length, in every language version and whether or not the string is verbatim or raw. A break point around the string is one like any other.

Why: A string reads as one piece, like a string literal, which stays as long as it is. The maintainer decided that a hole keeps its line. Before C# 11 a line break in a hole of a string that is not verbatim would not compile either (FMT-BREAK-044).

Example — with the maximum line length 80; the first string stays long, and the argument list around the second one breaks, whose string then stays long on its own line:

```csharp
class C
{
    void M(dynamic writer, dynamic module)
    {
        var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

        writer.Write(module, $"{writer.Describe(module.Name, module.Owner)} was loaded.");
    }
}
```

```csharp
class C
{
    void M(dynamic writer, dynamic module)
    {
        var text = $"Section {writer.Describe(module.Name, module.Owner)} was loaded.";

        writer.Write(module,
                     $"{writer.Describe(module.Name, module.Owner)} was loaded.");
    }
}
```

### FMT-BREAK-086 — A break point inside or in front of a construct that is not wrapped by length stays on its line

Status: Retired — every construct it named is a break point now (FMT-BREAK-089, FMT-BREAK-091 to FMT-BREAK-093, FMT-BREAK-095, FMT-BREAK-096) or, as a comparison with a literal and a construct with a single element, never one (FMT-BREAK-090, FMT-BREAK-094), so no construct is left for a break point to wait for; FMT-BREAK-079 and FMT-BREAK-080 alone state the order.

### FMT-BREAK-088 — An `orderby` clause that is too long breaks between its orderings

An `orderby` clause with two or more orderings is a break point: the formatter MUST put every ordering behind the first on a line of its own, the form FMT-BREAK-075 gives a wrapped clause, and MUST break a chain or a list inside an ordering only when that ordering's line is still longer than the maximum line length (FMT-BREAK-079). A clause with one ordering MUST NOT be broken because of its length; a chain or a list inside that ordering is a break point of its own.

- **A clause that fits.** The line breaks the author wrote between the orderings do not count: FMT-BREAK-075 joins the clause, and it is measured on the line this gives. A clause that is one ordering per line in the finished document only because of its length MUST be one whose line, with its orderings joined, is longer than the maximum. Where another line break moves a clause the wrap has broken to columns in which it fits, the formatter MUST join it again.
- **The line breaks stay in the run.** The phases that lay out the wrapped document again (FMT-PIPE-042) MUST keep the line breaks this requirement writes, although FMT-BREAK-075 joins the same line breaks when an author wrote them.

Why: The orderings are the outermost list of the clause's line, so they break first, and a list of orderings an author wrote one per line then keeps that layout where the joined line would be too long. A clause that fits is still joined, as any clause was before. The maintainer decided both.

Example — with the maximum line length 80; in `ordered` and `ranked`, breaking between the orderings is enough; in `joined`, the line of the first ordering is still too long, and its chain breaks too; the clause of `sorted` fits and is joined; the one of `single` has one ordering:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, List<string> others, string separator)
    {
        var ordered = from name in names
                      orderby name.Length, others.Count(x => x == name), name.Trim()
                      select name;
        var ranked = from name in names
                     orderby others.Where(x => x == name).Distinct().Count(), name.Length
                     select name;
        var joined = from name in names
                     orderby name.Insert(0, separator).Trim().Replace(separator, "--"), name
                     select name;
        var sorted = from name in names
                     orderby name.Length,
                             name.Trim()
                     select name;
        var single = from name in names
                     orderby others.Where(x => x == name).Distinct().Concat(names).Count()
                     select name;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(List<string> names, List<string> others, string separator)
    {
        var ordered = from name in names
                      orderby name.Length,
                              others.Count(x => x == name),
                              name.Trim()
                      select name;
        var ranked = from name in names
                     orderby others.Where(x => x == name).Distinct().Count(),
                             name.Length
                     select name;
        var joined = from name in names
                     orderby name.Insert(0, separator)
                                 .Trim()
                                 .Replace(separator, "--"),
                             name
                     select name;
        var sorted = from name in names
                     orderby name.Length, name.Trim()
                     select name;
        var single = from name in names
                     orderby others.Where(x => x == name)
                                   .Distinct()
                                   .Concat(names)
                                   .Count()
                     select name;
    }
}
```

Example — with the maximum line length 80; the line of the clause has 87 characters, but the line in front of it breaks first and moves it, and the clause then fits on one line:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic registry, List<string> names, string section, int revision)
    {
        registry.FindModule(section, revision).Names = from name in names.Distinct()
                                                       orderby name.Length, name.Trim()
                                                       select name;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic registry, List<string> names, string section, int revision)
    {
        registry.FindModule(section,
                            revision).Names = from name in names.Distinct()
                                              orderby name.Length, name.Trim()
                                              select name;
    }
}
```

### FMT-BREAK-089 — An operator chain breaks in front of every operator

A chain of binary operators is a break point: the formatter MUST put every operator of the chain at the start of a line of its own, followed by its right operand, the form FMT-BREAK-017 gives a wrapped operator. A chain is a binary expression together with every binary expression of the same rank that is its left or right operand, directly and not through parentheses, and so on down. The ranks are `+` and `-`; `*`, `/`, and `%`; `<<`, `>>`, and `>>>`; `==` and `!=`; and `<`, `<=`, `>`, and `>=`; every other operator is a rank of its own: `&&`, `||`, `&`, `|`, `^`, and `??`. The `is` of a type test and `as` are no operator of a chain, so a call in front of them is wrapped instead; a comparison with a literal is FMT-BREAK-090's, and an operator directly in an index or an array size is FMT-BREAK-101's.

- **Another rank.** An operand whose operator has another rank is a chain of its own inside the outer one: `a && b || c && d` breaks at the `||`, and a `&&` only when its line is still longer than the maximum line length (FMT-BREAK-079).
- **Parentheses.** An operand in parentheses is no part of the chain around it, also when its operator has the same rank; the chain inside the parentheses is a break point of its own.
- **A number on the right.** An operator whose right operand is a number breaks like any other, also when it is the only one of its chain (`access.GetWidth(module) - 1`); only a comparison with one stays (FMT-BREAK-090).
- **A chain the author broke in part.** The formatter MUST break it at every operator once one of its lines is longer than the maximum (FMT-BREAK-077). A chain whose lines all fit keeps the author's line breaks, except in a `for` header, where FMT-BREAK-099 joins it or, when it cannot stand on one line, breaks it fully.

Why: The operands of one sum or one condition are peers, so each stands on its own line, and none is hidden at the end of one. Operators of one rank are read from left to right as one expression, so `-` stands with `+`; breaking only the last run of the same operator would split it at an arbitrary place. An operator that binds more tightly belongs to its operand and keeps it in one piece. An operator at the start of a line shows what still follows, so a short right operand makes no difference. The maintainer decided the ranks, that a chain breaks fully, and that an operator with a number on its right breaks.

Example — with the maximum line length 80:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, int width, int margin)
    {
        if (access.IsAvailable(module.Name, user) && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var size = width * 2 + margin * 2 - module.Padding * module.Scale + module.Border;
        var isShown = module.IsActive && user.IsActive || module.IsPublic && user.IsGuest;
        var label = module.DisplayName ?? module.FullName ?? module.Name ?? module.Owner.Name;
        var kinds = module.PublicKinds | module.InternalKinds | module.Kinds & user.Kinds;
    }
}
```

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, int width, int margin)
    {
        if (access.IsAvailable(module.Name, user)
            && access.Permits(user, module.Owner))
        {
            access.Clear();
        }

        var size = width * 2
                   + margin * 2
                   - module.Padding * module.Scale
                   + module.Border;
        var isShown = module.IsActive && user.IsActive
                      || module.IsPublic && user.IsGuest;
        var label = module.DisplayName
                        ?? module.FullName
                        ?? module.Name
                        ?? module.Owner.Name;
        var kinds = module.PublicKinds
                    | module.InternalKinds
                    | module.Kinds & user.Kinds;
    }
}
```

Example — with the maximum line length 80; the argument list of `Register` contains the `+` and breaks first; the `&&` stands behind the lambda's parameter list and breaks first; each line of `isPermitted` is too long by itself; the line break the author wrote in `hint` does not keep the other operators on their lines:

```csharp
using System;

class C
{
    void M(dynamic access, dynamic user, dynamic module, string text)
    {
        access.Register(module.Name, module.Priority + module.Offset, module.Owner, user);
        Subscribe((sender, message) => sender.IsActive && message.IsActive && user.IsActive);

        var isPermitted = user.IsAdministrator && module.IsActive && user.IsActive
                          || access.Permits(user, module.Owner, module.Priority, 1);
        var hint = text + module.Name
                   + module.Description.Replace("the module", module.Name) + module.Owner.Name;
    }

    void Subscribe(Func<dynamic, dynamic, bool> handler)
    {
    }
}
```

```csharp
using System;

class C
{
    void M(dynamic access, dynamic user, dynamic module, string text)
    {
        access.Register(module.Name,
                        module.Priority + module.Offset,
                        module.Owner,
                        user);
        Subscribe((sender, message) => sender.IsActive
                                       && message.IsActive
                                       && user.IsActive);

        var isPermitted = user.IsAdministrator
                          && module.IsActive
                          && user.IsActive
                          || access.Permits(user,
                                            module.Owner,
                                            module.Priority,
                                            1);
        var hint = text
                   + module.Name
                   + module.Description.Replace("the module", module.Name)
                   + module.Owner.Name;
    }

    void Subscribe(Func<dynamic, dynamic, bool> handler)
    {
    }
}
```

### FMT-BREAK-090 — A comparison with a literal is not broken because of its length

A comparison with `==`, `!=`, `<`, `<=`, `>`, or `>=` whose right operand is `null`, `true`, `false`, or a numeric literal, with or without a sign, is no break point and no part of a chain (FMT-BREAK-089): the formatter MUST NOT break the line in front of its operator because of the line's length. The left operand holds break points like any other expression, and the comparison stays behind its last line; a line whose left operand has none stays long. A comparison with any other right operand is a chain of FMT-BREAK-089, one with a string literal, a constant's name, or an expression in parentheses included, and so is one with the literal on the left.

Why: `== null` reads like `is not null`, behind which a call is wrapped, and a line that holds only `== false` makes the line above it hardly shorter. The maintainer decided the list of right operands, which is complete. A sign changes nothing about that reason, so `>= -1` is treated as `> 0` is.

Example — with the maximum line length 80; the first three comparisons have a literal on the right, the next two an expression and a string, and the left operand of the last one has no break point:

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<string> names, int width)
    {
        var isMissing = access.Find(module.Name, module.Owner, module.Priority) == null;
        var hasNames = names.Where(x => x.Length > 3).Select(x => x.Trim()).Distinct().Count() > 0;
        var isWide = width * module.Scale + module.Margin * module.Scale + module.Border >= -1;
        var isSame = access.Find(module.Name, module.Owner, 1) == access.Find(module.Id);
        var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner) == "first";
        var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
    }
}
```

```csharp
using System.Collections.Generic;
using System.Linq;

class C
{
    void M(dynamic access, dynamic module, List<string> names, int width)
    {
        var isMissing = access.Find(module.Name,
                                    module.Owner,
                                    module.Priority) == null;
        var hasNames = names.Where(x => x.Length > 3)
                            .Select(x => x.Trim())
                            .Distinct()
                            .Count() > 0;
        var isWide = width * module.Scale
                     + module.Margin * module.Scale
                     + module.Border >= -1;
        var isSame = access.Find(module.Name, module.Owner, 1)
                     == access.Find(module.Id);
        var isFirst = access.GetNameOfConfiguration(module.Name, module.Owner)
                      == "first";
        var isKnown = access.GetNameOfTheConfigurationOfTheModuleWithTheNumber(module) != null;
    }
}
```

### FMT-BREAK-091 — A conditional expression that is too long breaks in front of `?` and `:`

A conditional expression is a break point: the formatter MUST put its `?` and its `:` at the start of lines of their own, each followed by its branch (FMT-BREAK-018). Its condition and its branches lie inside it and MUST be broken only when their line is still longer than the maximum line length (FMT-BREAK-079). One that stands directly in an index or an array size is no break point (FMT-BREAK-101).

Why: The two branches are what the expression chooses between, so they stand one below the other; breaking a call inside one of them first would hide the choice.

Example — with the maximum line length 80; in `title`, the line of the `:` is still too long, and the argument list on it breaks as well; the argument list of `Register` contains the conditional expression and breaks first:

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        var label = isShort ? access.Get(module.Name, 1) : access.Get(module.FullName, 2);
        var entry = access.Get(module.Name, user) ? module.DefaultEntryOfTheUser : module.Entry;
        var title = isShort ? module.Name : access.GetTitleOf(module.Name, module.FullName, module.Owner, 1);

        access.Register(module.Name, isShort ? module.Name : module.FullName, module.Owner);
    }
}
```

```csharp
class C
{
    void M(dynamic access, dynamic user, dynamic module, bool isShort)
    {
        var label = isShort
                        ? access.Get(module.Name, 1)
                        : access.Get(module.FullName, 2);
        var entry = access.Get(module.Name, user)
                        ? module.DefaultEntryOfTheUser
                        : module.Entry;
        var title = isShort
                        ? module.Name
                        : access.GetTitleOf(module.Name,
                                            module.FullName,
                                            module.Owner,
                                            1);

        access.Register(module.Name,
                        isShort ? module.Name : module.FullName,
                        module.Owner);
    }
}
```

### FMT-BREAK-092 — A pattern chain breaks in front of every combinator

The chain of a binary pattern, as FMT-BREAK-017 defines it, is a break point: the formatter MUST put every `or` and every `and` of the chain at the start of a line of its own, the form FMT-BREAK-017 gives a wrapped chain. A parenthesized pattern is no break point itself; when the chain inside it breaks, the pattern gets its multi-line form (FMT-BREAK-022). A chain directly in an index or an array size is no break point (FMT-BREAK-101).

Why: The alternatives of a pattern are peers like the operands of a condition, and a chain wrapped at one combinator is wrapped at all of them wherever its line breaks come from.

Example — with the maximum line length 80, in an `is` expression, behind a `not` and in parentheses, in a `case` label, and in a switch-expression arm:

```csharp
enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic registry, dynamic module, object item, int value)
    {
        if (registry.GetKind(module, value) is ModuleKind.Published or ModuleKind.Internal)
        {
            return 0;
        }

        var isNumber = item is not (int or long or short or byte or uint or ulong or ushort);

        switch (value)
        {
            case > 1000000 and < 2000000 or > 3000000 and < 4000000 or 5000000 or 6000000:
                return 1;
        }

        return value switch
               {
                   1000000 or 2000000 or 3000000 or 4000000 or 5000000 or 6000000 => 2,
                   _ => 3
               };
    }
}
```

```csharp
enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic registry, dynamic module, object item, int value)
    {
        if (registry.GetKind(module, value) is ModuleKind.Published
                                            or ModuleKind.Internal)
        {
            return 0;
        }

        var isNumber = item is not
                            (
                                int
                                or long
                                or short
                                or byte
                                or uint
                                or ulong
                                or ushort
                            );

        switch (value)
        {
            case > 1000000
                 and < 2000000
                 or > 3000000
                    and < 4000000
                 or 5000000
                 or 6000000:
                return 1;
        }

        return value switch
               {
                   1000000
                   or 2000000
                   or 3000000
                   or 4000000
                   or 5000000
                   or 6000000 => 2,
                   _ => 3
               };
    }
}
```

### FMT-BREAK-093 — A collection expression and a delimited pattern break into one element per line

A collection expression, a list pattern, a positional pattern clause, a property pattern clause, and a complex element initializer (`{ key, value }` inside a collection initializer), each with two or more elements, are break points: the formatter MUST put every element and the closing delimiter on lines of their own, the form FMT-BREAK-022 gives each of them once it spans several lines; the opening delimiter stands where FMT-BREAK-022 puts it, so the brace of a property pattern a `case` label introduces stays on the label's line. A spread element, a slice pattern, and a `with(…)` element count as elements. One with a single element is FMT-BREAK-094's. An object initializer, a collection initializer, an anonymous object creation, and the initializer of a `with` expression need no break point: they always stand on several lines (FMT-BREAK-021).

Why: A line break anywhere inside one of these constructs already gives it one element per line, so the wrap writes no other form. The maintainer decided that list patterns and positional patterns break like a collection expression, so that no pattern is left that stays long.

Example — with the maximum line length 80; the property pattern stands behind the call in front of the `is` and breaks first (FMT-BREAK-080); the second element of the dictionary fits and stays; the argument list of `Register` contains the collection expression and breaks first:

```csharp
using System.Collections.Generic;

class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }

    public void Deconstruct(out string name, out int order)
    {
        name = Name;
        order = Order;
    }
}

class C
{
    void M(dynamic access, dynamic module, object item, string[] names)
    {
        string[] keys = ["configuration", "repository", "permission", "owner", .. names];
        var isOpen = access.Find(module, item) is Section { Order: 1, IsActive: true };
        var isKnown = names is ["configuration", "repository", "permission", "owner", ..];
        var isFirst = item is Section("the name of the section shown first", 1000000);
        var labels = new Dictionary<string, string>
                     {
                         { "configuration", "the settings that are read at the start" },
                         { "repository", "the list of modules" }
                     };

        Register("the module", ["configuration", "repository", "permission"], names);
    }

    void Register(string name, string[] keys, string[] names)
    {
    }
}
```

```csharp
using System.Collections.Generic;

class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }

    public void Deconstruct(out string name, out int order)
    {
        name = Name;
        order = Order;
    }
}

class C
{
    void M(dynamic access, dynamic module, object item, string[] names)
    {
        string[] keys = [
                            "configuration",
                            "repository",
                            "permission",
                            "owner",
                            .. names
                        ];
        var isOpen = access.Find(module, item) is Section
                                               {
                                                   Order: 1,
                                                   IsActive: true
                                               };
        var isKnown = names is [
                                   "configuration",
                                   "repository",
                                   "permission",
                                   "owner",
                                   ..
                               ];
        var isFirst = item is Section(
                                         "the name of the section shown first",
                                         1000000
                                     );
        var labels = new Dictionary<string, string>
                     {
                         {
                             "configuration",
                             "the settings that are read at the start"
                         },
                         { "repository", "the list of modules" }
                     };

        Register("the module",
                 ["configuration", "repository", "permission"],
                 names);
    }

    void Register(string name, string[] keys, string[] names)
    {
    }
}
```

Example — with the maximum line length 80, a property pattern that a `case` label introduces; the section then spans several lines, so it gets braces (FMT-PIPE-042):

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    int M(object item)
    {
        switch (item)
        {
            case Section { Name: "configuration", Order: 1000000, IsActive: true }:
                return 1;
        }

        return 2;
    }
}
```

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }

    public bool IsActive { get; set; }
}

class C
{
    int M(object item)
    {
        switch (item)
        {
            case Section {
                     Name: "configuration",
                     Order: 1000000,
                     IsActive: true
                 }:
                {
                    return 1;
                }
        }

        return 2;
    }
}
```

### FMT-BREAK-094 — A construct with a single element is not broken because of its length

A collection expression, an array initializer, a list pattern, a positional pattern clause, a property pattern clause, or a complex element initializer with one element is no break point: the formatter MUST NOT break it because of its line's length. A break point inside the element is one like any other; when it breaks, the construct spans several lines and gets its multi-line form (FMT-BREAK-022, FMT-BREAK-046).

Why: There is nothing to separate, as in an argument list with one argument (FMT-BREAK-083). The element of a collection expression would move to the right of its bracket, so its line would become no shorter, and a pattern with one property reads best on the line of its type. The maintainer decided it.

Example — with the maximum line length 80; the single elements of `names`, `titles`, and `isDefault` hold no break point, those of `keys` and `isKnown` do; in `isFirst`, the call in front of the pattern with one property breaks:

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, object item, int value)
    {
        string[] names = ["the name of the configuration that is read when the tool starts"];
        string[] titles = { "the name of the configuration that is read when the tool starts" };
        string[] keys = [access.GetNameOfConfiguration(module.Name, module.Owner, value)];
        var isDefault = item is Section { Name: "the name of the configuration that is read" };
        var isKnown = item is Section { Order: 1000000 or 2000000 or 3000000 or 4000000 };
        var isFirst = access.Find(module.Name, module.Owner, 1) is Section { Order: 1 };
    }
}
```

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

class C
{
    void M(dynamic access, dynamic module, object item, int value)
    {
        string[] names = ["the name of the configuration that is read when the tool starts"];
        string[] titles = { "the name of the configuration that is read when the tool starts" };
        string[] keys = [
                            access.GetNameOfConfiguration(module.Name,
                                                          module.Owner,
                                                          value)
                        ];
        var isDefault = item is Section { Name: "the name of the configuration that is read" };
        var isKnown = item is Section
                           {
                               Order: 1000000
                                      or 2000000
                                      or 3000000
                                      or 4000000
                           };
        var isFirst = access.Find(module.Name,
                                  module.Owner,
                                  1) is Section { Order: 1 };
    }
}
```

### FMT-BREAK-095 — An array initializer that is too long gets one element per line

An array initializer (FMT-BREAK-046) with two or more elements is a break point: the formatter MUST put every element of the initializer on a line of its own, also those the author wrote on other lines that fit, and its braces on the lines FMT-BREAK-046 gives them. A row of a multi-dimensional array is one element of the initializer around it, and a break point of its own inside it: a row that fits on its line stays on it. A row the author wrote over several lines whose lines are all within the maximum line length keeps the line breaks between its elements when the initializer around it breaks (FMT-BREAK-077), unless one of its own elements spans several lines (FMT-BREAK-108), with its braces on the lines FMT-BREAK-046 gives them. An array initializer whose lines are all within the maximum line length and whose elements each stand on one line keeps the author's rows (FMT-BREAK-021), except in a `for` header, where FMT-BREAK-099 joins it or, when it cannot stand on one line, gives it one element per line.

Why: An array over the limit is broken fully like every other construct (FMT-BREAK-079) and then looks like a collection expression with the same elements. Rows an author arranged are kept as long as they fit and no element spans several lines (FMT-BREAK-108); one row over the limit gives up the arrangement as a whole, since a table with some rows spread and others not reads as neither. The maintainer decided this. FMT-BREAK-077 shows an array whose long line holds a single element.

Example — with the maximum line length 80; one row of `codes` is too long, while every row of `rows` fits:

```csharp
class C
{
    void M()
    {
        string[] names = { "configuration", "repository", "permission", "owner", "user" };
        var keys = new[] { "configuration", "repository", "permission", "owner", "user" };
        int[] codes = {
                          100, 200, 300,
                          400000001, 400000002, 400000003, 400000004, 400000005, 6, 7
                      };
        int[] rows = {
                         100, 200, 300,
                         400, 500, 600
                     };
        int[,] table = { { 400000001, 400000002, 400000003 }, { 400000004, 400000005, 6 } };
    }
}
```

```csharp
class C
{
    void M()
    {
        string[] names = {
                             "configuration",
                             "repository",
                             "permission",
                             "owner",
                             "user"
                         };
        var keys = new[]
                   {
                       "configuration",
                       "repository",
                       "permission",
                       "owner",
                       "user"
                   };
        int[] codes = {
                          100,
                          200,
                          300,
                          400000001,
                          400000002,
                          400000003,
                          400000004,
                          400000005,
                          6,
                          7
                      };
        int[] rows = {
                         100, 200, 300,
                         400, 500, 600
                     };
        int[,] table = {
                           { 400000001, 400000002, 400000003 },
                           { 400000004, 400000005, 6 }
                       };
    }
}
```

### FMT-BREAK-096 — A base list breaks between its base types

A base list with two or more base types is a break point: the formatter MUST put every base type behind the first on a line of its own, with the first one behind the colon. The parameter list of a primary constructor breaks before the base list behind it (FMT-BREAK-081), which then starts a line of its own (FMT-BREAK-087) and breaks only when one of its lines is still longer than the maximum line length.

Why: It is a list whose elements align under the first one (FMT-INDENT-016), like the arguments of a call.

Example — with the maximum line length 80; the line of `IOrders` has 76 characters, and the base list of `LoggedOrderService` fits on the line it gets behind the broken parameter list:

```csharp
interface IOrderRepository;

interface IOrderService;

interface IOrderCache;

interface IOrderLog;

class Service(IOrderRepository orders)
{
    object _orders = orders;
}

class CachedOrderService() : Service(null), IOrderRepository, IOrderService, IOrderCache;

interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

interface IOrderStorage : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

class LoggedOrderService(IOrderRepository orders, int size) : Service(orders), IOrderLog, IOrderCache
{
    int _size = size;
}
```

```csharp
interface IOrderRepository;

interface IOrderService;

interface IOrderCache;

interface IOrderLog;

class Service(IOrderRepository orders)
{
    object _orders = orders;
}

class CachedOrderService() : Service(null),
                             IOrderRepository,
                             IOrderService,
                             IOrderCache;

interface IOrders : IOrderRepository, IOrderService, IOrderCache, IOrderLog;

interface IOrderStorage : IOrderRepository,
                          IOrderService,
                          IOrderCache,
                          IOrderLog;

class LoggedOrderService(IOrderRepository orders,
                         int size)
    : Service(orders), IOrderLog, IOrderCache
{
    int _size = size;
}
```

### FMT-BREAK-097 — A tuple type is not broken because of its length

A tuple type is no break point: the formatter MUST NOT break it because of its line's length. A break point behind it on the line breaks like any other. FMT-BREAK-100 joins the line breaks an author wrote inside it.

Why: A type reads as one word of its declaration, and a type argument list stays on its line as well (FMT-BREAK-083); the parameter list behind a return type usually makes the line short enough. The maintainer decided it.

Example — with the maximum line length 80; the argument list of `LoadLatestEntry` has one element, so the line of `entry` stays long; the author's line break in the type of `other` is joined (FMT-BREAK-100):

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        (string Repository,
         string Owner) other = access.LoadLatestEntry(2);
    }

    (string Repository, string Owner, int Revision) Find(dynamic access, int number)
    {
        return default;
    }
}
```

```csharp
class C
{
    void M(dynamic access)
    {
        (string Repository, string Owner, int Revision) entry = access.LoadLatestEntry(1);
        (string Repository, string Owner) other = access.LoadLatestEntry(2);
    }

    (string Repository, string Owner, int Revision) Find(dynamic access,
                                                         int number)
    {
        return default;
    }
}
```

### FMT-BREAK-098 — The pattern of a `case` label breaks before its `when` guard

When a break point in the pattern of a `case` label and one in the label's `when` clause stand on one line that is longer than the maximum line length, the formatter MUST break the one in the pattern first, although it stands in front (FMT-BREAK-080). The `when` then starts a line of its own (FMT-BREAK-028), and a break point in the clause MUST be broken only when that line is still longer than the maximum. Of several break points side by side in the pattern, the last one breaks first (FMT-BREAK-080).

- **A pattern without a break point.** The guard breaks on the label's line.
- **A `case` label only.** In a switch-expression arm, the `when` stays behind the pattern's last token (FMT-BREAK-041), so FMT-BREAK-080 alone decides: the guard breaks first.

Why: Behind a pattern on several lines, the `when` gets a line of its own in any case, on which a guard usually fits, so breaking the guard first would split it for nothing. The parameter list of a primary constructor and the base list behind it are the same situation (FMT-BREAK-081). The maintainer decided this order.

Example — with the maximum line length 80; the first two labels break in their patterns, whose guards then fit; the pattern of the third one has no break point; the arm breaks at its guard first, and at its pattern because the line is still too long:

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic access, dynamic user, dynamic module, object item)
    {
        switch (item)
        {
            case Section { Name: "configuration", Order: 100000 } when user.IsActive && user.IsKnown:
                return 1;

            case ModuleKind.Internal or ModuleKind.Published when access.Permits(user, module):
                return 2;

            case string name when access.Permits(user, module.Name) && access.Permits(user, name):
                return 3;
        }

        return item switch
               {
                   Section { Name: "configuration", Order: 100 } when user.IsActive && user.IsKnown => 1,
                   _ => 2
               };
    }
}
```

```csharp
class Section
{
    public string Name { get; set; }

    public int Order { get; set; }
}

enum ModuleKind
{
    None,
    Internal,
    Published
}

class C
{
    int M(dynamic access, dynamic user, dynamic module, object item)
    {
        switch (item)
        {
            case Section {
                     Name: "configuration",
                     Order: 100000
                 }
                when user.IsActive && user.IsKnown:
                {
                    return 1;
                }

            case ModuleKind.Internal
                 or ModuleKind.Published
                when access.Permits(user, module):
                {
                    return 2;
                }

            case string name when access.Permits(user, module.Name)
                                  && access.Permits(user, name):
                {
                    return 3;
                }
        }

        return item switch
               {
                   Section
                   {
                       Name: "configuration",
                       Order: 100
                   } when user.IsActive
                          && user.IsKnown => 1,
                   _ => 2
               };
    }
}
```

### FMT-BREAK-101 — An operator in an index or an array size is not broken because of its length

An operator that stands directly in an index or in the size of an array is no break point: the formatter MUST NOT break the line in front of it because of the line's length, however many operators the index or the size holds. The operators are those of the chains of binary operators (FMT-BREAK-089), the `?` and `:` of a conditional expression (FMT-BREAK-091), and the `or` and `and` of a pattern chain (FMT-BREAK-092). The list of an index is the one FMT-BREAK-014 names: that of an element access (`values[i]`), of a conditional element access (`values?[i]`), and of an index in an object or dictionary initializer (`[i] = value`). The size of an array is what stands in the brackets of an array creation (`new int[n]`, with several dimensions `new int[n, m]`), of a `stackalloc` array creation (`stackalloc int[n]`), and of a fixed-size buffer's declarator (`fixed int data[n];`).

- **Directly in an index or a size.** An operator stands directly in an index or a size when the innermost delimiters around it are the brackets of the index or the size. Parentheses around nothing but an expression or a pattern are not counted as delimiters, so neither they nor what else stands around the operator without delimiters of its own, such as a unary operator, a range's `..`, or another operator, make a difference. An operator between the parentheses of a call's arguments, between the braces of a block or an initializer, or between the brackets of a collection expression inside the index or the size does not stand directly in it, and is a break point like any other.
- **Other break points in the brackets.** A call's argument list, a method chain, and every other construct FMT-BREAK-077 names besides the operators is a break point in an index or a size as anywhere else. The comma between two sizes is none, as FMT-BREAK-077 names no list of sizes.
- **A conditional expression around a construct that breaks.** When a construct inside a conditional expression directly in an index or a size is broken, the conditional expression spans several lines, and its `?` and `:` start lines of their own (FMT-BREAK-018). An operator of a binary chain stays on the line on which its left operand ends.
- **Operators around the brackets.** An operator outside the brackets breaks like any other, also when its operands are element accesses.

This requirement decides only what the line's length does to the operator: a line break the author wrote next to such an operator stays, and is laid out as FMT-BREAK-017 and FMT-BREAK-018 state. In a `for` header, FMT-BREAK-099 joins that line break unless it has to stay, and breaks the line in front of no such operator of a binary chain because of a line break elsewhere in the index or the size.

Why: An index names one element and reads as one piece with the code in front of its bracket. A line break in it tears it apart, and the line hardly becomes shorter, because the code behind the index moves with it. A size stands in the same brackets behind the type it belongs to, and a line break tears it apart in the same way. The arguments of a call, the code between braces, and the elements of a collection expression have a layout of their own, whatever stands around them. The maintainer decided that an operator in an index or in the size of an array stays and that a call in it wraps.

Example — with the maximum line length 80; the operators in the index of the first two statements stay, so their lines stay long; the call in the index of `found` breaks; in `total` and `width`, the operators stand outside an index and break, the one with a number on its right included:

```csharp
class C
{
    void M(dynamic tokens, dynamic module, dynamic access, int column)
    {
        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
        var found = tokens[access.Find(module.Name, module.Owner, module.Revision) - 1];
        var total = tokens[module.Count - 1] + tokens[module.Owner.Count - 1] + column;
        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner) - 1;
    }
}
```

```csharp
class C
{
    void M(dynamic tokens, dynamic module, dynamic access, int column)
    {
        tokens[tokens.Count - 1] = module.DescriptionOfTheModuleAndOfEveryOwnerItHad;

        var entry = tokens[module.FirstPosition + module.Owner.Offset + module.Width + column];
        var found = tokens[access.Find(module.Name,
                                       module.Owner,
                                       module.Revision) - 1];
        var total = tokens[module.Count - 1]
                    + tokens[module.Owner.Count - 1]
                    + column;
        var width = access.GetWidthOfTheLongestLineOf(module.Name, module.Owner)
                    - 1;
    }
}
```

Example — with the maximum line length 80; a conditional expression, a pattern chain in parentheses behind a `?[`, operators in parentheses next to a range's `..`, and the index of a dictionary initializer stay, while the `+` behind the index of `chosen` breaks; the operators in a call's argument and in a lambda's block inside an index break:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void N(int[] values, List<int> names, int first, int second, object item)
    {
        var chosen = values[first > 0 ? names.Count - first : names.Count - second] + second;
        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
        var sizes = new Dictionary<int, string>
                    {
                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                    };
        var largest = values[Math.Abs(names.Count + names.Capacity + values.Length + first)];
        var counted = values[Count(() => { return names.Count + names.Capacity + first + second; })];
    }

    int Count(Func<int> count)
    {
        return count();
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    void N(int[] values, List<int> names, int first, int second, object item)
    {
        var chosen = values[first > 0 ? names.Count - first : names.Count - second]
                     + second;
        var kind = values?[(item is int or long or short or byte or uint or ulong) ? first : 1];
        var part = values[(names.Count - first - second)..^(names.Capacity - first - second)];
        var sizes = new Dictionary<int, string>
                    {
                        [names.Count + names.Capacity + first + second + values.Length] = "all"
                    };
        var largest = values[Math.Abs(names.Count
                                      + names.Capacity
                                      + values.Length
                                      + first)];
        var counted = values[Count(() =>
                                   {
                                       return names.Count
                                              + names.Capacity
                                              + first
                                              + second;
                                   })];
    }

    int Count(Func<int> count)
    {
        return count();
    }
}
```

Example — with the maximum line length 80; the operators in the sizes of `widths`, `table`, and `items` stay, so their lines stay long; the call in the size of `offsets` and the operator in a call's argument in that of `heights` break; the call in the index of `entry` breaks, and the conditional expression around it then has one branch per line:

```csharp
using System;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access)
    {
        var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];
        var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];
        var offsets = new int[access.Find(module.Name, module.Owner, module.Revision) + 1];
        var heights = new int[access.Sum(module.PublicMembers.Count + module.Revision) + 1];
        var entry = tokens[module.IsActive ? access.Find(module.Name, module.Owner, 1) : 0];
    }

    int N(int count, int width, int height, int border)
    {
        Span<int> items = stackalloc int[count * width + count * height + border + 1];

        return items[0];
    }
}
```

```csharp
using System;

class C
{
    void M(dynamic tokens, dynamic module, dynamic access)
    {
        var widths = new int[module.PublicMembers.Count + module.InternalMembers.Count + 1];
        var table = new int[module.DisplayNameOfTheOwner.Length + 1, module.FullName.Length + 1];
        var offsets = new int[access.Find(module.Name,
                                          module.Owner,
                                          module.Revision) + 1];
        var heights = new int[access.Sum(module.PublicMembers.Count
                                         + module.Revision) + 1];
        var entry = tokens[module.IsActive
                               ? access.Find(module.Name,
                                             module.Owner,
                                             1)
                               : 0];
    }

    int N(int count, int width, int height, int border)
    {
        Span<int> items = stackalloc int[count * width + count * height + border + 1];

        return items[0];
    }
}
```

Example — with the maximum line length 80, the size of a fixed-size buffer; the input below is kept as written:

```csharp
unsafe struct Block
{
    public fixed byte Content[HeaderLengthOfTheBlock + BodyLengthOfTheBlock + TrailerLength];

    const int HeaderLengthOfTheBlock = 4;
    const int BodyLengthOfTheBlock = 128;
    const int TrailerLength = 4;
}
```
