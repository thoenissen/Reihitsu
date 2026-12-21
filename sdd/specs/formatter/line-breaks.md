# Formatter — Line breaks

| | |
|---|---|
| ID prefix | FMT-BREAK |
| Status | Active |
| Code owners | `LineBreakPhase`, `BracePlacer`, `TokenGapNormalizer`, `LineBreakDetection`, `LineBreakTriviaUtilities` |
| Uses | FMT-BLANK-001, FMT-CLEAN-001, FMT-CLEAN-010, FMT-DOC-001, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-003, FMT-PIPE-004, FMT-PIPE-008, FMT-PIPE-021, FMT-PIPE-025, FMT-SPACE-001, FMT-SPACE-002, FMT-SPACE-003, FMT-SPACE-008, FMT-SPACE-009, FMT-SPACE-040, FMT-STRUCT-001, FMT-STRUCT-026, FMT-SWITCH-017, SHARED-CHAIN-003, SHARED-CHAIN-006 |

This spec covers `LineBreakPhase`, the phase of the pipeline that decides where lines break (its position in the phase order is FMT-PIPE-001): brace placement, one statement, one member, and one enum member per line, the line starts of extern alias directives, using directives, and file attribute lists, the layout of argument, parameter, attribute, and type-argument lists, the orderings of an `orderby` clause, initializers and patterns, the arms of switch expressions, assignments, operators, conditionals, chains, generic constraints, attribute lists, accessor lists, the lines that switch sections, their labels, and their first statements start, and `case … when` guards. The phase adds and removes line breaks and keeps the blank lines it finds (FMT-BREAK-030), and it changes tokens only where it shapes an accessor's attribute lists (FMT-BREAK-032). The columns the resulting lines start in are decided later by FMT-INDENT, and the spaces between tokens on a line by FMT-SPACE.

The requirements of the phase are divided by area between this spec and five area specs, which share the ID prefix FMT-BREAK and together are the spec of the phase, so "this spec" in a requirement means all six: [line-breaks-statements.md](line-breaks-statements.md) (braces of blocks, statements, and switch statements), [line-breaks-declarations.md](line-breaks-declarations.md) (members, enum members, extern alias and using directives, constructor initializers, and generic constraints), [line-breaks-attributes-accessors.md](line-breaks-attributes-accessors.md) (accessor lists, expression-bodied properties, and attribute lists), [line-breaks-lists-expressions.md](line-breaks-lists-expressions.md) (lists, `orderby` clauses, initializers, patterns, switch-expression arms, assignments, operators, conditionals, chains, base lists, and lambda return types), and [line-breaks-joins.md](line-breaks-joins.md) (the joins of a continuation, an attached part, a part of a type, and a semicolon onto the line in front of it). This spec holds the requirements every area relies on, and its non-goals hold for every area spec.

## Non-goals

- Indentation and alignment of the lines this phase produces — FMT-INDENT. Examples here show the final output, so they include its alignment.
- How many blank lines separate statements, members, comments, and directives — FMT-BLANK. This phase keeps the blank lines it finds (FMT-BREAK-030).
- Whether an `if`/`else` body gets braces, whether a member is expression-bodied, and whether an empty type becomes a semicolon declaration — FMT-STRUCT. Braces of switch sections — FMT-SWITCH.
- Starting a wrap because a line is long. The phase has no line-length limit: it only normalizes wraps the author made, apart from the shapes it always lays out over several lines (braces, object initializers, nested conditionals).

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

Why: Whitespace at the end of a line has one owner, the cleanup phase, which removes it in front of every line break (FMT-CLEAN-010). A second removal in this phase reaches only the tokens of the node it rewrites, so the phase's output would depend on where a node starts, and two components would own one decision. Whitespace that ends a line decides nothing in the phases between: the spacing phase leaves a gap with a line break as it is (FMT-SPACE-001), and the indentation phase places lines by their first token.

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

This holds for every join of the phase: a list element's interior wrap (FMT-BREAK-015), a list, its delimiters, and its separators (FMT-BREAK-011 to FMT-BREAK-014), an assignment's operator and value (FMT-BREAK-016), the branch behind a `?` or `:` that moves to the next line (FMT-BREAK-018), a chain's member names (FMT-BREAK-019, FMT-BREAK-020), an argument list's opening parenthesis and the token in front of it (FMT-BREAK-039), an element access, a conditional element access, or a null-forgiving operator and the token in front of it (FMT-BREAK-040), a binary operator that moves to the start of the next line and the operand behind it, a pattern combinator and the pattern behind it, and the type behind the `is` of a type test (FMT-BREAK-017), the gaps FMT-BREAK-041 joins, the gaps next to a query clause's keywords (FMT-BREAK-048), a relational pattern's operator and its value (FMT-BREAK-049), a prefix operator and its operand (FMT-BREAK-050), a statement's `;` and the token in front of it (FMT-BREAK-051), the gaps next to the `.` or `::` of a name (FMT-BREAK-052), a postfix `++` or `--` and its operand (FMT-BREAK-053), an array rank specifier and the token in front of it (FMT-BREAK-054), a declaration's type and the name it declares (FMT-BREAK-056), the `delegate`, `event`, `implicit`, `explicit`, `operator`, or `checked` keyword of a declaration head and the token behind it (FMT-BREAK-057), the keyword of a type declaration, a namespace, or a using declaration, or of a `ref` or `scoped` type, and the token behind it (FMT-BREAK-066), a recursive or list pattern and its designation (FMT-BREAK-067), the keywords of a `yield`, a `goto`, or a directive's head (FMT-BREAK-070), a range's `..` and its operands (FMT-BREAK-071), a spread element's or a slice pattern's `..` and what follows it (FMT-BREAK-072), the comma of an `orderby` clause and the tokens next to it (FMT-BREAK-073), the `?` of a nullable type, the `*` of a pointer type, or the `<` of a type argument list and the token in front of it (FMT-BREAK-074), a constraint clause's `where` keyword and its type parameter, its type parameter and its colon, two tokens of one of its constraints, and the colon and the first constraint of a wrapped clause (FMT-BREAK-037), a base list's colon and its first base type (FMT-BREAK-042), a constructor initializer's colon and its `this` or `base` keyword (FMT-BREAK-055), an accessor list and its accessors (FMT-BREAK-024), the arrow of an expression-bodied member and its expression, and the arrow and the token in front of it where that token ends no constraint clause or constructor initializer (FMT-BREAK-026), a `when` guard (FMT-BREAK-028), a declaration's or a directive's semicolon (FMT-BREAK-009), the token behind an attribute list (FMT-BREAK-027), and the gaps inside an attribute list behind its `[`, around its target's colon, and in front of its `]` (FMT-BREAK-068).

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

- *Structural transforms*: the brace transform of FMT-STRUCT-001 wraps no `if` or `else` body that stands there when an interpolation of a non-verbatim interpolated string that contains the body holds a documentation comment anywhere between its braces; such a body stays as written, at every depth of nesting, also when the comment stands nowhere near it. The condition is the comment in the interpolation, not a brace next to it: the separator FMT-STRUCT-026 writes between an inserted `{` or `}` and a comment behind it that leads the next token is a line break, and for a body nested in another body that next token depends on whether the outer body is wrapped, so the transform does not decide it brace by brace. Where no such interpolation holds a documentation comment, the body is braced as FMT-STRUCT-001 states, so `if (b) return 1;` is still braced there — also when only another interpolation of the same string holds one, and when the interpolation holds only ordinary comments. Any other transform that would write a line break there is not applied to that construct, which stays as written.
- *Documentation-comment phase*: it moves no documentation comment onto a new line there (FMT-DOC-001); the comment stays where it was written.
- *Switch-case brace phase*: it braces no switch there (FMT-SWITCH-017).
- *Blank-line phase*: since a blank line is written with a line break, it inserts no blank line there, and this takes precedence over every blank-line requirement that would insert one, such as the blank line in front of a `return` that is not the first statement of its block (FMT-BLANK-001), so `F(() => { var a = 1; return a; })` keeps its line.

This requirement is the one statement of the structural, documentation-comment, and blank-line parts. Every other requirement still applies inside the interpolation. The conditions are each needed:

- *Not verbatim*: an interpolation of a verbatim interpolated string that no interpolation of a non-verbatim one contains is laid out as the other requirements state, in every language version.
- *At any depth*: a token inside a verbatim interpolated string, a lambda, or a nested interpolated string that stands inside the interpolation of a non-verbatim one is covered as well; a token of a lambda or block that merely contains a non-verbatim interpolated string, outside its interpolations, is not.
- *C# 10 or earlier*: with C# 11 or later, the other requirements apply inside every interpolation.

This requirement only withholds line breaks; a line break the input already holds in such an interpolation is not its subject.

Why: Before C# 11, an interpolation of a non-verbatim interpolated string cannot contain a line break, at any depth (CS8967), and the parser does not report it as a syntax error, so a line break written there turns a compiling file into one that does not compile (FMT-PIPE-003). The interpolations of a verbatim interpolated string accept line breaks in every language version. Code that compiles before C# 11 already has each such interpolation on one line, so the phase never has to join one. In such an interpolation, a documentation comment is the only trivia that can lead a token on the line: an ordinary delimited comment trails the token in front of it, and a single-line comment, a directive, or disabled text would end the line. A `/** … */` comment there is a rare input, so the structural and documentation-comment phases leave the construct as written rather than model a layout for it; the brace transform refuses the whole interpolation by that one cheap check, instead of deciding each brace from the comment next to it.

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

Example — a delimited documentation comment inside the interpolation, under C# 10 and under C# 11:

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

C# 10 — the comment of `x` stays behind `var a = 1;`. Every `if` of `y`, `z`, `u`, and `v` stays unbraced, because its interpolation holds a documentation comment: in `y` and `z` the comment stands next to a brace the transform would insert, in `u` next to the closing brace of the inner body, and in `v` next to no brace at all. The `if` of `t`, whose interpolation holds only an ordinary comment, and of `w`, where only another interpolation of the string holds one, is braced, with the spacing that FMT-SPACE-002 and FMT-SPACE-009 give inside the interpolation:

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
        var t = $"a {F(() => { if (b) {return 1; /* c */ }return 2; })} b";
        var w = $"a {F(() => { if (b) {return 1; }return 2; })} {/** d */ 1} b";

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
                           var a = 1;

                           /** d */ return a;
                       })} b";
        var y = $"a {F(() =>
                       {
                           if (b)
                           {
                               /** d */ return 1;
                           }

                           return 2;
                       })} b";
        var z = $"a {F(() =>
                       {
                           if (b)
                           {
                               return 1;
                           }

                           /** d */ return 2;
                       })} b";
        var u = $"a {F(() =>
                       {
                           if (b)
                           {
                               if (!b)
                               {
                                   return 1;
                               }
                           }

                           /** d */ return 2;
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

### FMT-BREAK-063 — A line break a join removes counts by the construct around it

Where a construct is laid out by whether it, or one of its elements, spans several lines, a line break that a join of this phase removes inside that construct MUST count by the construct's kind, whichever requirement of this phase makes the join:

- **It does not count** for a list FMT-BREAK-012 lays out — an argument list, a parameter list, and an attribute argument list —, for a bracketed argument list that holds an index and an angle-bracket list FMT-BREAK-014 joins, for an indexer's parameter list FMT-BREAK-058 joins, for a conditional expression (FMT-BREAK-018), for an array initializer (FMT-BREAK-046), for a constraint clause (FMT-BREAK-037), for an `orderby` clause (FMT-BREAK-073), and for the pattern of a `case` label, whose `when` guard FMT-BREAK-028 places. The construct is judged on the lines it has once the join is made, so a construct that spans several lines only because of the removed line break is laid out as the line it becomes: a list stays single-line, a conditional expression keeps `?` and `:` on its line, an array initializer keeps its braces on the line, a constraint clause and an `orderby` clause stay unwrapped, and a `when` guard stays on its label's line. For a list this holds wherever the join stands inside an element: directly in the element, inside a nested list at every depth, and inside a construct nested in the element whose lines FMT-BREAK-015 does not join, such as an interpolation hole, a query clause after the first, or an array or `stackalloc` initializer, in a chain or not.
- **It counts** for a construct FMT-BREAK-022 decides — a collection expression, a list pattern, a property pattern clause, a parenthesized pattern, a positional pattern clause, and a complex element initializer: one that spans several lines only because of the removed line break gets one element per line, and the join is made inside its element. Such a construct nested in a construct of the first bullet passes the count on: it spans several lines, so a list FMT-BREAK-012 lays out around it becomes one element per line (FMT-BREAK-013), a conditional expression around it gets one branch per line, and an array initializer around it puts its braces on lines of their own.

The joins this covers are every join of this phase. Among them are a wrap inside a list element (FMT-BREAK-015), the line breaks around an assignment operator (FMT-BREAK-016, FMT-BREAK-047), a split member access (FMT-BREAK-020, SHARED-CHAIN-003, SHARED-CHAIN-006, FMT-BREAK-061), the line break behind an attribute list that FMT-BREAK-027 keeps on its owner's line (FMT-BREAK-062), the line breaks inside an attribute list behind its `[`, around its target's colon, and in front of its `]` (FMT-BREAK-068), the line break in front of the opening parenthesis of an argument list (FMT-BREAK-039) and in front of its closing parenthesis (FMT-BREAK-059), the line break in front of an element access or a null-forgiving operator (FMT-BREAK-040), the continuations of FMT-BREAK-041, a lambda's return type (FMT-BREAK-045), a query clause's keyword (FMT-BREAK-048), a relational pattern's value (FMT-BREAK-049), a prefix operator's operand (FMT-BREAK-050), a name split at its `.` or `::` (FMT-BREAK-052), a postfix `++` or `--` (FMT-BREAK-053), an array rank specifier (FMT-BREAK-054), a nullable type's `?`, a pointer type's `*`, or a type argument list's `<` (FMT-BREAK-074), a line break next to the comma of an `orderby` clause (FMT-BREAK-073), a declaration's type and the name it declares (FMT-BREAK-056), the keyword of a type declaration, a namespace, or a using declaration, or of a `ref` or `scoped` type (FMT-BREAK-066), a pattern's designation (FMT-BREAK-067), and the join of a nested single-line list behind its opening delimiter (FMT-BREAK-012) or of a nested index or angle-bracket list onto one line (FMT-BREAK-014).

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
