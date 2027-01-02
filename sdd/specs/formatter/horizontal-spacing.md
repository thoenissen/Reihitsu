# Formatter — Horizontal spacing

| | |
|---|---|
| ID prefix | FMT-SPACE |
| Status | Active |
| Code owners | `HorizontalSpacingPhase`, `HorizontalSpacingRewriter`, `SpacingPolicy`, `ISpacingRule`, `AttributeListCloseBracketSpacingRule`, `LabelColonSpacingRule`, `NoSpaceSpacingRule`, `CommaSpacingRule`, `SingleSpaceSpacingRule`, `OperatorSpacingRule`, `ForLoopSemicolonSpacingRule`, `KeywordSpacingRule`, `AttributeTargetColonSpacingRule`, `ArrowSpacingRule`, `ConditionalOperatorSpacingRule`, `NameColonSpacingRule`, `WhenSpacingRule`, `DeclaredNameSpacingRule`, `AccessorListSpacingRule`, `RelationalPatternSpacingRule`, `PrefixKeywordSpacingRule`, `WithSpacingRule`, `LambdaReturnTypeSpacingRule`, `FunctionPointerCallingConventionSpacingRule`, `ForEachInSpacingRule`, `QueryKeywordSpacingRule`, `VerbatimIdentifierKeywordSpacingRule`, `CheckedOperatorSpacingRule`, `ArgumentListSpacingRule`, `KeywordParenthesisSpacingRule`, `AliasQualifierSpacingRule`, `OpeningBraceSpacingRule`, `ModifierTupleTypeSpacingRule`, `SwitchExpressionKeywordSpacingRule`, `RangeOperatorSpacingRule`, `WhenConditionSpacingRule`, `OpeningBracketSpacingRule`, `SpreadAndSliceSpacingRule`, `TrailingWhitespaceWriter`, `CommentSpaceWriter`, `CommaSpacingUtilities`, `LabelColonSpacingUtilities`, `UnaryOperatorSpacingUtilities` |
| Uses | FMT-BLANK-004, FMT-BLANK-022, FMT-BREAK-006, FMT-BREAK-015, FMT-BREAK-016, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-021, FMT-BREAK-024, FMT-BREAK-031, FMT-BREAK-034, FMT-BREAK-035, FMT-BREAK-037, FMT-BREAK-039, FMT-BREAK-040, FMT-BREAK-041, FMT-BREAK-044, FMT-BREAK-048, FMT-BREAK-052, FMT-BREAK-056, FMT-BREAK-057, FMT-BREAK-066, FMT-BREAK-070, FMT-BREAK-072, FMT-BREAK-104, FMT-BREAK-105, FMT-BREAK-106, FMT-DOC-003, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-003, FMT-PIPE-004, FMT-PIPE-010, FMT-PIPE-014, FMT-PIPE-017, FMT-PIPE-021, FMT-STRUCT-001, FMT-SWITCH-001, FMT-UNSUP-009, FMT-UNSUP-014, FMT-UNSUP-017, FMT-UNSUP-026, SHARED-BLANK-008, SHARED-COMMENT-001, SHARED-TOUCH-001, SHARED-TOUCH-002, SHARED-TOUCH-003, SHARED-TOUCH-004 |

This spec covers `HorizontalSpacingPhase`: the whitespace between two adjacent tokens on the same line, as decided by the ordered spacing rules of `SpacingPolicy`, how that decision is applied when a comment sits in the gap, the space between a comment and the code it touches, and the gaps the phase leaves alone.

## Non-goals

- Whitespace in a gap that contains a line break: indentation and continuation columns belong to [indentation.md](indentation.md) (FMT-INDENT), and whether a line break exists at all to [line-breaks.md](line-breaks.md) (FMT-BREAK).
- Whitespace at the end of a line and the final newline — [cleanup.md](cleanup.md) (FMT-CLEAN); tabs in whitespace, which are replaced before this phase runs — [tab-replacement.md](tab-replacement.md) (FMT-TAB).
- The text of literals, interpolated-string text, comments, and disabled text, which the phase never edits (FMT-PIPE-002).
- Token pairs no rule covers, such as a cast's closing parenthesis and the operand behind it. The phase only collapses their whitespace (FMT-SPACE-002).

## Requirements

### FMT-SPACE-001 — Only gaps on one line are changed

The formatter MUST change only the whitespace between two tokens that are on the same line. When the left token's trailing trivia or the right token's leading trivia contains a line break — an end-of-line trivia, or the line break that ends a single-line documentation comment (`///`) in front of the right token, which then starts its line (SHARED-BLANK-008) — the phase MUST leave the whole gap unchanged, including the whitespace between a token and a comment that ends the line. No line break inside the text of a comment stands between two tokens on one line: the formatter refuses an input with code on the closing line of a comment that spans several lines (FMT-UNSUP-026). One change is made in a gap with a line break: a comment that touches code gets its missing space (FMT-SPACE-046).

Why: A gap across a line break is indentation, which a later phase computes (FMT-PIPE-001). The whitespace in front of an end-of-line comment is the author's choice of comment position; rewriting it would fight hand-aligned trailing comments. A comment with no whitespace in front of it is aligned with nothing, only glued to the code. A `///` comment ends with its own line break, so the whitespace behind it is the indentation of the next line, even when no space is allowed in front of the token there.

Example:

```csharp
class C
{
    void M(int a)
    {
        M(a);    // trailing
        M(a); // near
    }
}
```

is left unchanged, and so is the gap broken by a `///` comment written behind code:

```csharp
class C
{
    string M(object o)
    {
        return o    /// stray
               .ToString();
    }
}
```

### FMT-SPACE-002 — Whitespace no rule covers is only collapsed

When no spacing rule applies to a token pair, the formatter MUST replace each run of whitespace between the two tokens by a single space and MUST NOT insert or remove a gap, except for the space a comment lacks (FMT-SPACE-046), which the token next to the comment decides, not the pair. A run of tabs, or of tabs and spaces, counts as a run and becomes one space. This holds for a gap the line-break phase joined as for one the author wrote on one line: the phase decides a gap by its two tokens, never by whether the gap held a line break before, so a joined pair that no rule covers keeps the separator the join wrote (FMT-BREAK-031). When several rules apply to one pair, the first rule in this order MUST decide: attribute close bracket (FMT-SPACE-003), a label's colon (FMT-SPACE-042 behind it, FMT-SPACE-047 in front of it), no-space (FMT-SPACE-004 to FMT-SPACE-007, and FMT-SPACE-045 for the gap behind a comment that follows an opening bracket or a `->`), comma (FMT-SPACE-008), single-space (FMT-SPACE-009), operator (FMT-SPACE-010), for-loop semicolon (FMT-SPACE-011), attribute-target colon (FMT-SPACE-016), keyword (FMT-SPACE-012), arrow (FMT-SPACE-017), conditional operator (FMT-SPACE-018), name colon (FMT-SPACE-019), `when` (FMT-SPACE-020), declared name (FMT-SPACE-021), accessor list (FMT-SPACE-022), relational pattern (FMT-SPACE-023), modifier and prefix keyword (FMT-SPACE-024), `with` (FMT-SPACE-025, FMT-SPACE-028), lambda return type (FMT-SPACE-026), function-pointer calling convention (FMT-SPACE-027), the `in` of a `foreach` statement (FMT-SPACE-029), a query clause's keyword (FMT-SPACE-030), a keyword in front of an identifier written with `@` (FMT-SPACE-031), the `checked` of an operator head (FMT-SPACE-032), an argument list or an element access (FMT-SPACE-034), a keyword's own parenthesis (FMT-SPACE-035), the alias qualifier (FMT-SPACE-036), an opening brace (FMT-SPACE-037), a declaration's modifier in front of a tuple type (FMT-SPACE-038), the `switch` of a switch expression (FMT-SPACE-039), a range operator (FMT-SPACE-040), the token behind `when` (FMT-SPACE-041), the opening bracket of a type, a declaration, or an attribute (FMT-SPACE-043), the `..` of a spread element or a slice pattern (FMT-SPACE-044). The `case` keyword (FMT-SPACE-033) may decide at any place in this order: every other rule that decides a pair with the `case` keyword on the left puts one space there as well (FMT-SPACE-009, FMT-SPACE-031), so its place changes no output.

Why: The phase only enforces a spacing it has a rule for. Where it has none — the space after a cast, for instance — both forms are acceptable and the author's choice is kept; only the clearly accidental double space or tab goes. A joined pair is decided like the same pair written on one line, so the output does not depend on where the author broke the line; a rule that applied to joined gaps only would keep that difference. A tab is collapsed even when it is alone, because a tab the phase kept would later be expanded to spaces and collapsed on the next run, and the output would never become stable (FMT-PIPE-004).

Example:

```csharp
class C
{
    void M(object o)
    {
        var s = (string)o;
        var t = (string) o;
        var u = (string)  o;
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        var s = (string)o;
        var t = (string) o;
        var u = (string) o;
    }
}
```

### FMT-SPACE-003 — One space after an attribute list

The formatter MUST put exactly one space after the closing bracket of an attribute list when the next token is on the same line, whatever that token is.

Why: An attribute written on the line of its target must stay visibly separate from it; `[In]int` reads as one word.

Example:

```csharp
using System.Runtime.InteropServices;

class C
{
    void M([In]int a, [In]  int b)
    {
    }
}
```

```csharp
using System.Runtime.InteropServices;

class C
{
    void M([In] int a, [In] int b)
    {
    }
}
```

### FMT-SPACE-004 — No space inside parentheses and brackets, before commas and semicolons

The formatter MUST remove the whitespace after `(` and `[`, and before `)`, `]`, `,`, and `;`. The `;` of an empty statement behind a label's colon is the exception: it gets one space from FMT-SPACE-042, which decides that pair before this rule.

Why: These delimiters belong to the token next to them. This rule takes precedence over the comma, operator, for-loop, and keyword rules, so `for (;;)` keeps its semicolons together and `return;` and `x++;` stay closed.

Example:

```csharp
class C
{
    int M(int[] values, int a)
    {
        M( values , a );

        return values[ a ] ;
    }
}
```

```csharp
class C
{
    int M(int[] values, int a)
    {
        M(values, a);

        return values[a];
    }
}
```

### FMT-SPACE-005 — Generic angle brackets and nullable question marks are tight

The formatter MUST remove the whitespace on both sides of the `<` and before the `>` of a type argument list, a type parameter list, or a function pointer's parameter list, and before the `?` of a nullable type. The whitespace after the closing `>` is not decided by this rule. In front of a function pointer's `<` stands the `*` of `delegate*` or the end of its calling convention (`managed`, `unmanaged`, or the `]` of a calling-convention list), and the `<` joins it: `delegate* < int, void >` becomes `delegate*<int, void>`, and `delegate* unmanaged[Cdecl] <int, void>` becomes `delegate* unmanaged[Cdecl]<int, void>`.

Why: `List<int>` and `int?` are type names; a space inside them makes them read as comparison or conditional operators. A function pointer's parameter list is written in angle brackets like a type argument list, and the maintainer chose to space it alike.

Example:

```csharp
using System.Collections.Generic;

class C
{
    void M(int? a)
    {
        List < int > list = null;
        int ? b = a;
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M(int? a)
    {
        List<int> list = null;
        int? b = a;
    }
}
```

Example — a function pointer's parameter list:

```csharp
unsafe class C
{
    delegate* < int, void > _f;
    delegate* unmanaged[Cdecl] < int, void > _g;
    delegate* managed <int> _h;
}
```

```csharp
unsafe class C
{
    delegate*<int, void> _f;
    delegate* unmanaged[Cdecl]<int, void> _g;
    delegate* managed<int> _h;
}
```

### FMT-SPACE-006 — Member-access symbols are tight

The formatter MUST remove the whitespace on both sides of the dot of a member access, member binding, qualified name, or explicit interface specifier, of the `?` that opens a conditional access, and of the `->` of a pointer member access. The dot of an explicit interface specifier is the one between the interface's name and the name of the member it implements: `void I . M()` becomes `void I.M()`, and `int I .P => 1;` becomes `int I.P => 1;`.

Why: A member access is one name path. Tightening only one side of `?.` or `->` would leave `x ?.Foo` or `p ->V`, which no analyzer rule accepts. A `?` of a conditional expression or of a nullable type is not a member-access symbol. The name of an explicitly implemented member is a name path too, and RH6016 reports a space on either side of its dot, so the maintainer chose to tighten it as a member-access dot.

Example:

```csharp
class C
{
    unsafe void M(C c, S* p)
    {
        var a = c . ToString();
        var b = c ?. ToString();
        var e = p -> V;
    }
}

struct S
{
    public int V;
}
```

```csharp
class C
{
    unsafe void M(C c, S* p)
    {
        var a = c.ToString();
        var b = c?.ToString();
        var e = p->V;
    }
}

struct S
{
    public int V;
}
```

Example — the dot of an explicit interface specifier:

```csharp
interface I
{
    void M();

    int P { get; }
}

class C : I
{
    void I . M()
    {
    }

    int I .P => 1;
}
```

```csharp
interface I
{
    void M();

    int P { get; }
}

class C : I
{
    void I.M()
    {
    }

    int I.P => 1;
}
```

### FMT-SPACE-007 — Unary operators are tight unless that would change the operator

The formatter MUST remove the whitespace between a prefix unary operator and its operand and between an operand and a postfix unary operator (including the null-forgiving `!`). It MUST NOT remove the whitespace after a prefix `-`, `+`, or `&` when the operand starts with the same symbol or with `--`, `++`, or `&&`; that whitespace is only collapsed (FMT-SPACE-002).

Why: A unary operator binds to its operand. Removing the space in `- -a` or `+ +a` would make the lexer read `--a` or `++a`, which changes the program (FMT-PIPE-003); `& &x` would become `&&x` and no longer parse.

Example:

```csharp
class C
{
    void M(int a, bool b, object o)
    {
        var x = - a;
        var y = ! b;
        var z = o !;
        var w = -  -a;
        var v = + +a;
    }
}
```

```csharp
class C
{
    void M(int a, bool b, object o)
    {
        var x = -a;
        var y = !b;
        var z = o!;
        var w = - -a;
        var v = + +a;
    }
}
```

### FMT-SPACE-008 — One space after a comma, except in compact comma forms

The formatter MUST put exactly one space after a comma. It MUST put no space after a comma of a rank-only array specifier (`int[,]`), of an unbound generic type (`Dictionary<,>`), or of an interpolation alignment clause (`{value,-10}`). FMT-SPACE-004 removes the space before every comma.

When a comment stands behind such a comma and the gap between the comma and the next token is on one line (FMT-SPACE-001), the comma is spaced like any other: the formatter MUST put exactly one space between the comma and the comment, and exactly one between the last such comment and the token behind it, unless that token takes no space in front of it. So `{a,/* c */5}` becomes `{a, /* c */ 5}`, and `int[,/* c */]` becomes `int[, /* c */]`, because the `]` takes none (FMT-SPACE-004). A comment the next token carries, as a `/** */` comment is, is no exception: FMT-SPACE-014 gives the same one space in front of it. In an interpolation of a non-verbatim interpolated string before C# 11, FMT-BREAK-044 decides the gap with such a comment instead. In a gap with a line break, the whitespace stays as written, as behind any other comma (FMT-SPACE-001), and only a comment that touches the comma gets its missing space (FMT-SPACE-046).

Why: A comma separates list elements and the space makes the boundary visible. In the compact forms the comma is part of a single type name or of a format specification, and a space there looks like a list where there is none. Analyzer and formatter share this decision (`CommaSpacingUtilities`), so the formatter never produces a comma the comma-spacing rule reports. A comment behind the comma breaks the compact form up, and the maintainer chose to space it as in an argument list, `M(a, /* c */ b)`; RH6002 does not report a side with a comment.

Example:

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof(Dictionary< , >);
        int[ , ] r = new int[2,3];
        var s = $"{a , -10}|{a,  5}|{a,-3:N2}";
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof(Dictionary<,>);
        int[,] r = new int[2, 3];
        var s = $"{a,-10}|{a,5}|{a,-3:N2}";
    }
}
```

Example — a comment behind the comma, and on the other side one in front of it:

```csharp
class C
{
    void M(int a, object o, string s)
    {
        s = $"{a,/* c */ 5}|{a, /* d */5}|{a , 5}";
        o = typeof(int[,/* c */]);
        o = typeof(int[,  /* c */ ,]);
        o = typeof(int[/* c */ , ,]);
    }
}
```

```csharp
class C
{
    void M(int a, object o, string s)
    {
        s = $"{a, /* c */ 5}|{a, /* d */ 5}|{a,5}";
        o = typeof(int[, /* c */]);
        o = typeof(int[, /* c */,]);
        o = typeof(int[/* c */,,]);
    }
}
```

Example — a gap with a line break behind the comma:

```csharp
class C
{
    void M(object o)
    {
        o = typeof(int[,   // c
            ]);
        o = typeof(int[,// c
            ]);
        o = typeof(int[,/* c */
            ]);
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        o = typeof(int[,   // c
            ]);
        o = typeof(int[, // c
            ]);
        o = typeof(int[, /* c */
            ]);
    }
}
```

### FMT-SPACE-009 — One space before braces and around declaration colons

The formatter MUST put exactly one space before an opening or closing brace that does not belong to an interpolation, and on both sides of the colon of a base list, of a constructor initializer, or of a type-parameter constraint clause (`where T : class`). Braces of an interpolation MUST NOT get this space.

Why: A brace or a declaration colon separates two parts of a construct; gluing them hides the boundary. The colon of a constraint clause separates a type parameter from its constraints as a base-list colon separates a type from its base types, so it is spaced the same way, also where a join wrote it without a space (FMT-BREAK-031, FMT-BREAK-037). Interpolation braces are part of the string's text layout and keep the author's spacing (FMT-SPACE-002). The space after an opening brace is not decided by this rule; it is FMT-SPACE-037's, and behind the `{` of an accessor list FMT-SPACE-022's.

Example:

```csharp
class B
{
    public B(int a)
    {
    }
}

class C:B
{
    public C(int a)
        :base(a)
    {
    }

    string M(int a)
    {
        var values = new int[]{ a };

        return $"{a}";
    }

    void N<T>()
        where T:class
    {
    }
}
```

```csharp
class B
{
    public B(int a)
    {
    }
}

class C : B
{
    public C(int a)
        : base(a)
    {
    }

    string M(int a)
    {
        var values = new int[] { a };

        return $"{a}";
    }

    void N<T>()
        where T : class
    {
    }
}
```

### FMT-SPACE-010 — One space around binary and assignment operators

The formatter MUST put exactly one space on both sides of a binary operator, an assignment or compound assignment operator, the `=` of a variable, parameter, or property initializer, the `=` of a name-equals clause (using alias, attribute argument, anonymous-object member), the `=` of a `let` clause, the combinator of a binary pattern (`and`, `or`), and the `is` of an `is` pattern expression. The `is` of a type test (`o is string`) is a binary operator already.

Why: Operands run together with their operator (`a+b`) are hard to read, and extra spaces used for alignment break on the next edit. The rule decides the gap on both sides because either token of the pair may be the operator. A pattern combinator, the `is` of a pattern, and the `=` of a `let` clause are written like a binary operator and the `=` of a name-equals clause, and the joins of the line-break phase put them next to their operands with the minimal separator (FMT-BREAK-016, FMT-BREAK-017, FMT-BREAK-041, FMT-BREAK-031), so without this rule `x is 1 or⏎(2)` would become `x is 1 or(2)`.

Example:

```csharp
using X=System.String;

class A : System.Attribute
{
    public int N { get; set; }
}

class C
{
    [A(N=1)]
    void M(int a)
    {
        var x=a+1;
        x+=a;

        var b=a==1&&a<2;
        var q=a??1;
    }
}
```

```csharp
using X = System.String;

class A : System.Attribute
{
    public int N { get; set; }
}

class C
{
    [A(N = 1)]
    void M(int a)
    {
        var x = a + 1;
        x += a;

        var b = a == 1 && a < 2;
        var q = a ?? 1;
    }
}
```

Example — the `is` of a pattern, the combinators, and the `=` of a `let` clause get one space on both sides, also next to a parenthesis, a bracket, a literal, or a parenthesized expression:

```csharp
using System.Linq;

class C
{
    void M(object o, int[] arr)
    {
        var a = o is(1);
        var b = arr is[1 or(2), _];
        var c = (o)is"s";
        var d = o is(1)and(2);
        var e = from x in arr let y=x select y;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(object o, int[] arr)
    {
        var a = o is (1);
        var b = arr is [1 or (2), _];
        var c = (o) is "s";
        var d = o is (1) and (2);
        var e = from x in arr
                let y = x
                select y;
    }
}
```

### FMT-SPACE-011 — One space after a for-loop semicolon

The formatter MUST put exactly one space after each semicolon of a `for` header, unless the next token is `)` or another semicolon (FMT-SPACE-004).

Why: The three clauses of a `for` header are separate statements and need the same separation as a comma-separated list. An empty clause stays tight, so `for (;;)` is the canonical endless loop.

Example:

```csharp
class C
{
    void M(int a)
    {
        for (int i = 0;i < a;i++)
        {
        }

        for (; ;)
        {
        }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        for (int i = 0; i < a; i++)
        {
        }

        for (;;)
        {
        }
    }
}
```

### FMT-SPACE-012 — One space after statement keywords, `new`, and `operator`

The formatter MUST put exactly one space after `if`, `for`, `foreach`, `while`, `switch`, `catch`, `fixed`, `using`, `lock`, `return`, `throw`, `new`, and `operator`, with these exceptions, where it MUST put no space: `return` or `throw` directly before `;`; `new` before the `(` of a target-typed `new()` or of a `new()` constraint; and `new` before the `[` of an implicitly typed array `new[]`. A keyword used as an attribute target, such as `return` in `[return: A]`, is spaced by FMT-SPACE-016, which decides before this rule.

Why: Without the space, `if(x)` and `return(x)` look like calls to methods named `if` and `return`, and `operator+` like an identifier. The exceptions are the forms where the keyword and the next token make up a single construct.

Example:

```csharp
using System;

class C
{
    int M(int a, object o)
    {
        if(a > 0)
        {
            return(a);
        }

        lock(o)
        {
            throw new  Exception();
        }
    }

    public static C operator+(C a, C b)
    {
        return a;
    }
}
```

```csharp
using System;

class C
{
    int M(int a, object o)
    {
        if (a > 0)
        {
            return (a);
        }

        lock (o)
        {
            throw new Exception();
        }
    }

    public static C operator +(C a, C b)
    {
        return a;
    }
}
```

The same holds for the `fixed` statement:

```csharp
class C
{
    unsafe void M(int[] items)
    {
        fixed(int* p = items)
        {
        }
    }
}
```

```csharp
class C
{
    unsafe void M(int[] items)
    {
        fixed (int* p = items)
        {
        }
    }
}
```

and for a fixed-size buffer:

```csharp
unsafe struct S
{
    public fixed  int _b[4];
}
```

```csharp
unsafe struct S
{
    public fixed int _b[4];
}
```

The exceptions:

```csharp
class C<T>
    where T : new ( )
{
    [return : System.Obsolete]
    C<T> M()
    {
        C<T> c = new  ();
        var arr = new  [] { 1 };

        return c ;
    }

    void N()
    {
        try
        {
        }
        catch
        {
            throw ;
        }
    }
}
```

```csharp
class C<T>
    where T : new()
{
    [return: System.Obsolete]
    C<T> M()
    {
        C<T> c = new();
        var arr = new[] { 1 };

        return c;
    }

    void N()
    {
        try
        {
        }
        catch
        {
            throw;
        }
    }
}
```

### FMT-SPACE-013 — A comment the left token carries keeps its place

When the gap contains a comment in the left token's trailing trivia, the formatter MUST apply the rule's decision to the whitespace between the last such comment and the right token. Whitespace in front of the comment MUST only be collapsed to a single space; the phase MUST NOT remove it, and MUST insert it only where the comment touches code (FMT-SPACE-046). Three gaps are exceptions. Behind a comma that takes no space next to code, FMT-SPACE-008 puts one space on each side of the comment. Behind a label's colon, FMT-SPACE-042 makes every run of whitespace one space, in front of a comment as well. Behind an opening bracket or a `->`, whose rule allows no space, FMT-SPACE-045 puts one space behind the comment unless the token behind it takes no space in front of it.

Why: The rule answers for the distance to the next token, and the comment must survive (FMT-PIPE-002). Removing the space in front of a comment would glue it to code the author separated it from; inserting one is not the pair's question, but that of the comment and the token it touches.

Example:

```csharp
class C
{
    void M(int a)
    {
        var x = a  /* one */  + 1;
        var y = a/* two */  + 1;

        M(a /* three */ );
        M( /* four */ a);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        var x = a /* one */ + 1;
        var y = a /* two */ + 1;

        M(a /* three */);
        M( /* four */ a);
    }
}
```

### FMT-SPACE-014 — A comment the right token carries is not moved

When the right token carries a comment in its own leading trivia on the same line (a delimited documentation comment `/** */` written between two tokens), whitespace in front of that comment, and between two comments of the gap, MUST only be collapsed to a single space, as FMT-SPACE-013 states for a comment the left token carries: the phase MUST NOT remove it, and MUST insert it only where the comment touches code (FMT-SPACE-046). This holds also when the left token carries a comment of its own in the gap or is a comma, whether or not that comma takes a space next to code (FMT-SPACE-008). The gap behind a label's colon is the exception, where FMT-SPACE-042 also inserts a space between two comments. A gap with a line break outside the text of a comment keeps its whitespace (FMT-SPACE-001), so the spaces in front of a `/** */` comment that ends its line stay. In an interpolation of a non-verbatim interpolated string before C# 11, FMT-BREAK-044 leaves whitespace in front of the comments as written instead. When a spacing rule decides the token pair, the formatter MUST apply that decision to the whitespace between the comment and the right token, apart from a gap behind an opening bracket or a `->`, where FMT-SPACE-045 decides the whitespace behind the comment, and a gap behind a comma that takes no space next to code, where FMT-SPACE-008 does: it MUST remove that whitespace when the rule allows no space, and it MUST make it exactly the number of spaces the rule demands otherwise, inserting the space where the author wrote none.

Why: The comment documents nothing between two tokens (FMT-DOC-003), so the space in front of it is decided as in front of a `/* */` comment. The rules see only the token pair, not the comment. Applying a "no space before `,`" decision to the whitespace in front of the comment would glue the comment to the left token (`b/** x */,`). The whitespace after the comment is the part the rule actually answers for: leaving a space there would keep the pair wider than the rule allows (`/** x */ ,`), and leaving it out would keep it tighter than the rule demands (`/** sum */+b`). The decision is the same one FMT-SPACE-013 applies behind a comment the left token carries.

Example:

```csharp
using System;

class C
{
    [Obsolete /** why */ ]
    int M(bool c, int b)
    {
        var g = Math.Max(b /** x */, b);
        var h = Math.Max(b /** y */ , b);
        var d = b /** sum */+b;
        var e = b /** sum */   + b;
        var f = b  /** sum */+ b;

        return c ? b /** yes */:b;
    }
}
```

```csharp
using System;

class C
{
    [Obsolete /** why */]
    int M(bool c, int b)
    {
        var g = Math.Max(b /** x */, b);
        var h = Math.Max(b /** y */, b);
        var d = b /** sum */ + b;
        var e = b /** sum */ + b;
        var f = b /** sum */ + b;

        return c ? b /** yes */ : b;
    }
}
```

The two spaces in front of the comment in `f` become one; the rule for commas and brackets (FMT-SPACE-004), the operator rule (FMT-SPACE-010), and the conditional-operator rule (FMT-SPACE-018) decide the gap behind each comment. The comment in front of each comma stands on the argument's line, which FMT-UNSUP-009 does not refuse.

Example — several spaces in front of a comment and between two comments, no space in front of one, which touches the code there (FMT-SPACE-046), and a comment that ends its line:

```csharp
class C
{
    void N(int a, int b)
    {
        N(1,    /** x */ 2);
        N(1    /** p */    /** q */, 2);
        N(1 /* c */    /** r */, 2);
        N(1,/** z */ 2);
        a++;    /** e */
    }
}
```

```csharp
class C
{
    void N(int a, int b)
    {
        N(1, /** x */ 2);
        N(1 /** p */ /** q */, 2);
        N(1 /* c */ /** r */, 2);
        N(1, /** z */ 2);
        a++;    /** e */
    }
}
```

### FMT-SPACE-015 — Indentation after a single-line documentation comment is kept

Status: Retired — the line break that ends a `///` comment is a line break of the gap (SHARED-BLANK-008), so FMT-SPACE-001 leaves the whitespace behind the comment unchanged, and the line behind it is placed by the indentation phase.

### FMT-SPACE-016 — Attribute-target colons: no space before, one space after

The formatter MUST put no space in front of the colon that ends an attribute target and exactly one space behind it, whatever the target: a keyword such as `return`, `event`, or `assembly`, or an identifier such as `field`, `param`, or `type`. Every other colon in an attribute is decided by its own rule, such as the colon of a named attribute argument (FMT-SPACE-019).

Why: The target names what the attribute applies to and reads as one label with its colon, like a named argument; the space behind it separates the label from the attribute. FMT-PIPE-014 asks for every attribute-target colon to be spaced alike, and a rule keyed by the keyword list of FMT-SPACE-012 reached `return` only.

Example:

```csharp
using System;

[assembly:CLSCompliant(true)]

class C
{
    [field :NonSerialized]
    int _f;

    [return:Obsolete]
    int M()
    {
        return 1;
    }

    [method  :  Obsolete]
    void N([param :Obsolete] int a, [Obsolete(message:"x")] int b)
    {
    }
}
```

```csharp
using System;

[assembly: CLSCompliant(true)]

class C
{
    [field: NonSerialized]
    int _f;

    [return: Obsolete]
    int M()
    {
        return 1;
    }

    [method: Obsolete]
    void N([param: Obsolete] int a, [Obsolete(message: "x")] int b)
    {
    }
}
```

A comment in the gap follows FMT-SPACE-013 and FMT-SPACE-014: `[return /** x */ :Obsolete]` gives `[return /** x */: Obsolete]`, and with FMT-SPACE-046, `[return:/* x */Obsolete]` gives `[return: /* x */ Obsolete]`.

### FMT-SPACE-017 — One space on each side of every arrow

The formatter MUST put exactly one space on each side of every `=>`: the arrow of a lambda, of an expression body of a member, accessor, or local function, and of a switch-expression arm.

Why: The arrow separates a head from a body, and `x=>x` hides that boundary. FMT-PIPE-014 asks for every arrow to be spaced alike, whatever construct it belongs to.

Example:

```csharp
using System;

class C
{
    int _p;

    int A
    {
        get =>_p;
        set=>_p = value;
    }

    int P =>1;

    void M(int x)
    {
        Func<int, int> f = y=>y;
        Func<int, int> g = (int y)  =>y;
        var s = x switch
                {
                    1=>2,
                    _ =>3
                };
    }
}
```

```csharp
using System;

class C
{
    int _p;

    int A
    {
        get => _p;
        set => _p = value;
    }

    int P => 1;

    void M(int x)
    {
        Func<int, int> f = y => y;
        Func<int, int> g = (int y) => y;
        var s = x switch
                {
                    1 => 2,
                    _ => 3
                };
    }
}
```

### FMT-SPACE-018 — One space on each side of the conditional operator

The formatter MUST put exactly one space on each side of the `?` and the `:` of a conditional expression. A `?` that belongs to a nullable type (FMT-SPACE-005) or opens a conditional access (FMT-SPACE-006), and the `??` operator (FMT-SPACE-010), are not a conditional operator.

Why: `b?1:2` runs condition and branches together; the spaces show where each branch starts. A conditional laid out over several lines puts `?` and `:` at the start of their lines (FMT-BREAK-018), and the branch behind each operator needs the same space as on one line.

Example:

```csharp
class C
{
    int M(bool b, int? n, C c)
    {
        var r = b?1:2;
        var s = c?.M(b, n) ?? 0;

        return b ? -1:n.Value;
    }
}
```

```csharp
class C
{
    int M(bool b, int? n, C c)
    {
        var r = b ? 1 : 2;
        var s = c?.M(b, n) ?? 0;

        return b ? -1 : n.Value;
    }
}
```

### FMT-SPACE-019 — Name colons: no space before, one space after

The formatter MUST put no space in front of the colon of a name colon or an expression colon and exactly one space behind it: a named argument, a named attribute argument, a named tuple element, and the name of a property or positional subpattern. The colon of a `case` or `default` label, of a conditional expression (FMT-SPACE-018), of a base list, a constructor initializer, or a type-parameter constraint clause (FMT-SPACE-009), of an attribute target (FMT-SPACE-016), and of an interpolation's format clause is not a name colon.

Why: The name labels the value behind it and belongs to it, so the colon stays with the name and the space separates the label from the value — the form `name: value` the line-break phase's join examples already show (FMT-BREAK-015).

Example:

```csharp
class C
{
    void M(bool b, int c, object o)
    {
        M(b:b, c :1, o: o);

        var t = (A:1, B :2);
        var p = o is string { Length:1 };
        var q = $"{c:N2}";
    }
}
```

```csharp
class C
{
    void M(bool b, int c, object o)
    {
        M(b: b, c: 1, o: o);

        var t = (A: 1, B: 2);
        var p = o is string { Length: 1 };
        var q = $"{c:N2}";
    }
}
```

A comment in the gap follows FMT-SPACE-013 and FMT-SPACE-014: `M(b /** x */ :b)` gives `M(b /** x */: b)`, and with FMT-SPACE-046, `M(b:/* x */b)` gives `M(b: /* x */ b)`.

### FMT-SPACE-020 — One space in front of `when`

The formatter MUST put exactly one space in front of the `when` of a `case` guard, of a switch-expression arm, and of a `catch` filter. The space behind `when` is FMT-SPACE-041's.

Why: Without the space, `case (1, 2)when b:` glues the guard to the pattern. FMT-PIPE-014 asks for every `when` guard to be spaced alike, the filter of a `catch` clause included. A pattern that ends in an identifier or keyword already needs the space to stay two tokens; one that ends in `)`, `}`, `]`, or a literal does not, and would keep a gap a join leaves empty (FMT-BREAK-031).

Example:

```csharp
class C
{
    int M(object o, bool b)
    {
        switch (o)
        {
            case (1, 2)when b:
                break;

            case int i  when(i > 0):
                break;
        }

        return o switch
               {
                   "x"when b => 1,
                   _ => 0
               };
    }

    void N()
    {
        try
        {
        }
        catch (System.Exception e)when (e != null)
        {
        }
    }
}
```

```csharp
class C
{
    int M(object o, bool b)
    {
        switch (o)
        {
            case (1, 2) when b:
                break;

            case int i when (i > 0):
                break;
        }

        return o switch
               {
                   "x" when b => 1,
                   _ => 0
               };
    }

    void N()
    {
        try
        {
        }
        catch (System.Exception e) when (e != null)
        {
        }
    }
}
```

### FMT-SPACE-021 — One space between a type or pattern and the name it declares

The formatter MUST put exactly one space between a type and the name or designation a declaration declares behind it, and between a pattern and the designation behind it. These are all the declarations the rule covers:

- a parameter that has a type, in every parameter list: that of a method, a local function, a constructor or a primary constructor, an operator or a conversion operator, an indexer, a delegate, an anonymous method (`delegate(int? x) { }`), a lambda with explicitly typed parameters, and an extension block (`extension(string? s)`);
- a tuple element that has a name;
- every variable declaration, wherever it stands:
  - a field, including a `const` field and a fixed-size buffer (`fixed int _buf[4];`), and an event field (`event Action? E;`);
  - a local, including a `const` local, a `ref` local, and a `using` declaration (`using Stream? s = null;`);
  - the declaration of a `for` initializer (`for (int? i = 0; …)`), a `fixed` statement (`fixed (int* p = xs)`), and a `using` statement (`using (Stream? s = null)`);
- a declaration expression, such as `out int? w` or an element of `(int? a, int b) = t`, and a declaration pattern (`o is int[] d`);
- a `foreach` variable, a `catch` declaration, and the range variable of a `from` or `join` clause;
- the designation behind a recursive pattern (`o is { } r`) or a list pattern (`o is [1] f`);
- a member or a local function with a type in front of what it declares: behind the return type of a method, a local function, a delegate, or an operator, and behind the type of a property, an indexer, or an event declared with an accessor list, in front of its name, its `this`, its `operator` keyword, or the first token of its explicit interface specifier (`int? M()`, `int[] this[int i]`, `C? operator +(C a, C b)`, `int? I.M()`).

The gaps inside the type, such as the one in front of `?` (FMT-SPACE-005) or in front of an array rank specifier (FMT-SPACE-043), are not decided by this rule.

Why: A type that ends in `?`, `]`, `>`, `*`, or `)` reads as two tokens with its name also without a space, so a join leaves that gap empty (FMT-BREAK-031) and `int?a` would stay. A type that ends in an identifier or keyword already needs the space, so for it the rule only collapses the gap. FMT-PIPE-014 asks for every declared name to be spaced alike, so the rule covers every declaration that names a variable behind a type or pattern, not only the ones a join reaches. The return type of a method and the type of a property read with their name as a variable's type does, and FMT-BREAK-056 joins the line break behind them as behind a variable's type, so a member's type in front of its name is spaced as a variable's: without the rule, `int?⏎Get()` joined would stay `int?Get()`.

This requirement specifies the outcome only for the declarations it names.

Three other gaps in front of a declared name are outside this requirement:

- `var` in front of a parenthesized designation (`var (x, y)`), in a deconstruction, a `foreach`, or a pattern: FMT-SPACE-024 decides it.
- A name inside a parenthesized designation stands behind `(` or `,`: FMT-SPACE-004 and FMT-SPACE-008 decide it.
- The designation of a `var` pattern (`o is var v`): the `var` of a `var` pattern is a keyword token, not a type. In front of an identifier written with `@` (`o is var@v`), FMT-SPACE-031 decides the gap; in front of an identifier written without `@`, the gap always holds whitespace, because the two words would otherwise read as one, and FMT-SPACE-002 leaves exactly one space.

Example:

```csharp
class C
{
    void M(int?a, int[]b, (int, int)c, object o)
    {
        int?z = null;

        N(out int?w);

        var p = o is int[]d;
        var q = o is { }e && o is [1]f;

        foreach (int?g in new int?[0])
        {
        }

        try
        {
        }
        catch (System.Exception?h)
        {
        }

        var r = from int?i in new int?[0] select i;
    }
}
```

```csharp
class C
{
    void M(int? a, int[] b, (int, int) c, object o)
    {
        int? z = null;

        N(out int? w);

        var p = o is int[] d;
        var q = o is { } e && o is [1] f;

        foreach (int? g in new int?[0])
        {
        }

        try
        {
        }
        catch (System.Exception? h)
        {
        }

        var r = from int? i in new int?[0]
                select i;
    }
}
```

Example, for the members and statements that declare a variable:

```csharp
using System;
using System.IO;

unsafe struct C
{
    private int?_f;
    private event Action?E;
    private fixed int  _buf[4];

    void M(int[] xs)
    {
        fixed (int*p = xs)
        {
        }

        for (int?i = 0; i < 1; i++)
        {
        }

        using (Stream?s = null)
        {
        }

        using Stream?t = null;
    }
}
```

```csharp
using System;
using System.IO;

unsafe struct C
{
    private int? _f;

    private event Action? E;

    private fixed int _buf[4];

    void M(int[] xs)
    {
        fixed (int* p = xs)
        {
        }

        for (int? i = 0; i < 1; i++)
        {
        }

        using (Stream? s = null)
        {
        }

        using Stream? t = null;
    }
}
```

Example, for the members and the local function with a type in front of what they declare:

```csharp
using System;

interface I
{
    int? M();
}

delegate int?D();

class C : I
{
    int?I.M()
    {
        return 1;
    }

    public int[]P { get; set; }

    int[]this[int i] => null;

    public event Action?E
    {
        add
        {
        }
        remove
        {
        }
    }

    public static C?operator +(C a, C b)
    {
        return a;
    }

    void N()
    {
        (int, int)L()
        {
            return (1, 2);
        }
    }
}
```

```csharp
using System;

interface I
{
    int? M();
}

delegate int? D();

class C : I
{
    int? I.M()
    {
        return 1;
    }

    public int[] P { get; set; }

    int[] this[int i] => null;

    public event Action? E
    {
        add
        {
        }
        remove
        {
        }
    }

    public static C? operator +(C a, C b)
    {
        return a;
    }

    void N()
    {
        (int, int) L()
        {
            return (1, 2);
        }
    }
}
```

### FMT-SPACE-022 — One space inside a one-line accessor list

The formatter MUST put exactly one space behind the `{` of a property, indexer, or event accessor list and between two accessors of such a list when the next token is on the same line. FMT-SPACE-009 decides the space in front of the list's `}`. The braces of an initializer, an anonymous object, or a property pattern are not an accessor list.

Why: `{ get; set; }` is the one-line form of an auto-property (FMT-BREAK-024); `{get;set;}` hides where an accessor starts. The space behind any other `{` but an interpolation's is FMT-SPACE-037's.

Example:

```csharp
using System;

class C
{
    int P {get;set;}

    int Q {[Obsolete] get;private set;}

    int[] R = new[] {1, 2};
}
```

```csharp
using System;

class C
{
    int P { get; set; }

    int Q { [Obsolete] get; private set; }

    int[] R = new[] { 1, 2 };
}
```

### FMT-SPACE-023 — One space behind a relational pattern's operator

The formatter MUST put exactly one space between the operator of a relational pattern (`<`, `<=`, `>`, `>=`) and its operand. The space in front of the operator, and the operators of a binary expression (FMT-SPACE-010), are not decided by this rule.

Why: `x is >5` reads the operator and the bound as one token; the space makes the bound stand out as in the binary comparison `x > 5`.

Example:

```csharp
class C
{
    bool M(int x)
    {
        return x is >5 and <=  10;
    }
}
```

```csharp
class C
{
    bool M(int x)
    {
        return x is > 5 and <= 10;
    }
}
```

### FMT-SPACE-024 — One space behind a modifier or prefix keyword in front of its operand

The formatter MUST put exactly one space between each of these keywords and the token behind it:

- a lambda modifier: `static`, `async`;
- a modifier of an argument, a parameter, or an expression: `ref`, `out`, `in`, `readonly`, `scoped`, `this`, `params`;
- the `ref` and the `readonly` of a `ref` type;
- `await` and `stackalloc`;
- `var` in front of a parenthesized designation (`var (x, y)`);
- the `not` of a pattern;
- the `in` of a `foreach` statement and of a `from` or `join` clause.

A keyword whose next token is its own parenthesis, such as `typeof`, `sizeof`, `default`, `checked`, `unchecked`, `nameof`, or `__arglist`, is not one of these keywords (see FMT-SPACE-035 and, for `nameof` and `__arglist`, FMT-SPACE-034), `new` is decided by FMT-SPACE-012, and the `checked` of an operator head by FMT-SPACE-032. A modifier of a member or a local function is not decided by this rule either: in front of a type that starts with a tuple type, as in `static(int, int) F() => default;`, `public(int, int) G;`, and `public(int, int)[] A;`, FMT-SPACE-038 puts the space behind `static` and `public`, and in front of an identifier written with `@`, as in `public@T G;`, FMT-SPACE-031 does — while in `N(static(int v) => v)` and `static void E(this(int, int) t)` the lambda modifier and the parameter modifier get the space from this rule.

Each of these positions is decided as follows, wherever the token behind the keyword is a `(`, a `[`, or a `*`:

- A lambda modifier gets the space also in front of the lambda's return type: `static (int, int) () => (1, 2)`.
- A parameter modifier is also one of a function pointer's parameter: `delegate*<ref (int, int), void>`.
- The `ref` and the `readonly` of a `ref` type get the space wherever the type stands: as a lambda's return type (`ref (int, int) () => ref t`) and as a declaration's type, such as a local's, a `foreach` variable's, a field's, a property's, an indexer's, and the return type of a method, a local function, or a delegate, an interface member and an explicit interface implementation included (`ref (int, int) r = ref t;`, `ref readonly (int, int) M()`, `ref (int, int) F;`). The token behind the keyword is the `(` of a tuple type that starts the type the `ref` type holds; what the tuple type is built into does not matter (`ref (int, int)[] A;`). The `ref` of a ref type in front of a word, as in `ref int r` or `ref readonly int M()`, needs whitespace to stay two tokens, which FMT-SPACE-002 already makes one space. A keyword in front of the `ref` type is not this bullet's: in `scoped ref (int, int) q` and `public ref (int, int) M()`, `scoped` and `public` stand in front of `ref`, a word. The gap is decided alike whether the author wrote it on one line or the line-break phase joined it (FMT-BREAK-066): `ref⏎(int, int) w = ref t;` becomes `ref (int, int) w = ref t;`.
- The `ref` of a ref expression gets the space wherever the expression stands, in an argument as in a statement: `ref (b ? ref x : ref y)`, `return ref (x);`, `return ref *p;`.
- `var` in front of the designation of a deconstruction gets the space as in a pattern: `var (u, w) = t;`.
- The modifiers of a local function are modifiers of a declaration, like a member's, and are not this rule's: FMT-SPACE-038 gives `static(int, int) K()` and a member's `readonly` in `public readonly(int, int) M()` the space.
- The `this` and `base` of a constructor initializer and the `this` of an indexer declaration are not modifiers and are not decided by this rule: in `: this(a)` and `: base(a)`, FMT-SPACE-034 decides the gap in front of the `(`, and in `int this[int i]`, FMT-SPACE-043 decides the gap in front of the `[`.
- The `[` behind the `stackalloc` of an implicitly typed creation gets the space (`stackalloc [] { 1 }`): the keyword is an operand's prefix there, and no element type stands between them. Behind an element type, the `[` opens an array rank specifier, whose gap is FMT-SPACE-043's (`stackalloc int[3]`).

Why: Each of these keywords modifies or introduces the operand behind it and is not called with it: `await(t)` and `async(x) => x` read like calls to methods named `await` and `async`, and `not"x"` or `out*p` glue the keyword to an operand of another kind. A keyword followed by an identifier or another keyword needs the space anyway; one followed by `(`, `[`, `*`, `@`, a literal, or an operator does not, so a join leaves that gap empty (FMT-BREAK-031) and only this rule keeps the space a joined pair had before. The `ref` of a `ref` type belongs to the type in the syntax, but it reads as a modifier of the type behind it, as a parameter's `ref` does; the maintainer chose the space behind the `ref` and the `readonly` of a declaration's `ref` type as for a parameter, so `ref (int, int)` reads alike as a parameter's type, a lambda's return type, and a declaration's type.

Example:

```csharp
using System.Linq;
using System.Threading.Tasks;

static class C
{
    static void E(this(int, int) t, params(int, int)[] a)
    {
    }

    static async Task M(int a, int[] xs, object o, Task t)
    {
        N(async(x) => x, static(int v) => v);
        N(ref(a), in(a));
        await(t);

        var b = o is not"x" && o is not> 5;
        var c = o is var(u, w);

        foreach (var e in(xs))
        {
        }

        var q = from z in(xs) select z;
    }

    static unsafe void F(int* p)
    {
        N(out*p);

        var s = stackalloc[] { 1 };
    }
}
```

```csharp
using System.Linq;
using System.Threading.Tasks;

static class C
{
    static void E(this (int, int) t, params (int, int)[] a)
    {
    }

    static async Task M(int a, int[] xs, object o, Task t)
    {
        N(async (x) => x, static (int v) => v);
        N(ref (a), in (a));
        await (t);

        var b = o is not "x" && o is not > 5;
        var c = o is var (u, w);

        foreach (var e in (xs))
        {
        }

        var q = from z in (xs)
                select z;
    }

    static unsafe void F(int* p)
    {
        N(out *p);

        var s = stackalloc [] { 1 };
    }
}
```

`typeof(C)`, `default(int)`, and `nameof(a)` stay tight: FMT-SPACE-035 and FMT-SPACE-034 decide their gaps, not this rule.

Example — a lambda's return type, a function pointer's parameter, ref expressions, a deconstruction, and a local's `ref` type get the space, and a local function's modifier gets the space from FMT-SPACE-038:

```csharp
unsafe class C
{
    static (int, int) s_t;

    static ref int M(bool b, ref int x, ref int y)
    {
        var(u, w) = s_t;
        N(ref(int, int) () => ref s_t, static(int, int) () => (1, 2));

        delegate*<ref(int, int), void> f = null;
        ref var z = ref(b ? ref x : ref y);

        return ref(x);
    }

    static void L()
    {
        ref(int, int) r = ref s_t;

        static(int, int) K()
        {
            return default;
        }
    }
}
```

```csharp
unsafe class C
{
    static (int, int) s_t;

    static ref int M(bool b, ref int x, ref int y)
    {
        var (u, w) = s_t;

        N(ref (int, int) () => ref s_t, static (int, int) () => (1, 2));

        delegate*<ref (int, int), void> f = null;
        ref var z = ref (b ? ref x : ref y);

        return ref (x);
    }

    static void L()
    {
        ref (int, int) r = ref s_t;

        static (int, int) K()
        {
            return default;
        }
    }
}
```

Example — the `ref` and the `readonly` of a declaration's `ref` type get the space in front of a tuple type, in a field, a property, an indexer, a method, a local, a `scoped` local, a `foreach` variable, a local function, and a delegate, also where the tuple type is built into an array type and where the line-break phase joins a line break behind `ref` (FMT-BREAK-066):

```csharp
using System;

ref struct S
{
    static (int, int) s_t;
    static (int, int)[] s_a = new (int, int)[1];

    ref(int, int) _f;
    ref readonly(int, int) _g;
    ref(int, int)[] _h;

    ref(int, int) P => ref s_t;

    ref readonly(int, int) this[int i] => ref s_t;

    ref readonly(int, int) M()
    {
        ref(int, int) r = ref s_t;
        scoped ref(int, int) q = ref r;
        ref
            (int, int) w = ref s_t;

        foreach (ref(int, int) e in new Span<(int, int)>(s_a))
        {
        }

        static ref(int, int) L()
        {
            return ref s_t;
        }

        return ref r;
    }
}

delegate ref(int, int) D();
```

```csharp
using System;

ref struct S
{
    static (int, int) s_t;
    static (int, int)[] s_a = new (int, int)[1];

    ref (int, int) _f;
    ref readonly (int, int) _g;
    ref (int, int)[] _h;

    ref (int, int) P => ref s_t;

    ref readonly (int, int) this[int i] => ref s_t;

    ref readonly (int, int) M()
    {
        ref (int, int) r = ref s_t;
        scoped ref (int, int) q = ref r;
        ref (int, int) w = ref s_t;

        foreach (ref (int, int) e in new Span<(int, int)>(s_a))
        {
        }

        static ref (int, int) L()
        {
            return ref s_t;
        }

        return ref r;
    }
}

delegate ref (int, int) D();
```

### FMT-SPACE-025 — One space on each side of `with`

The formatter MUST put exactly one space on each side of the `with` of a `with` expression.

Why: `with` is a binary operator written as a word; `p.Q()with { X = 1 }` glues it to its left operand, which an identifier in front of it would not allow. The initializer behind it starts its own line (FMT-BREAK-021); where it shares the line, the space in front of its `{` is decided by FMT-SPACE-009.

Example:

```csharp
class C
{
    void M(P p, P[] ps)
    {
        var a = p.Q()with { X = 1 };
        var b = ps[0]with { X = 2 };
        var c = p!   with { X = 3 };
    }
}
```

```csharp
class C
{
    void M(P p, P[] ps)
    {
        var a = p.Q() with
                      {
                          X = 1
                      };
        var b = ps[0] with
                      {
                          X = 2
                      };
        var c = p! with
                   {
                       X = 3
                   };
    }
}
```

### FMT-SPACE-026 — One space between an explicit lambda return type and its parameter list

The formatter MUST put exactly one space between the explicit return type of a lambda and the `(` of its parameter list. A lambda without a return type is decided by its modifier (FMT-SPACE-024) or starts its line.

Why: `int(x) => x` and `List<int>(x) => x` read like a conversion and a constructor call; the space separates the return type from the parameter list, as the space between a method's return type and its name does.

Example:

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        N(int(x) => x, int[](x) => x, List<int>(x) => x, int?(x) => x, (int, int)(x) => x);
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        N(int (x) => x, int[] (x) => x, List<int> (x) => x, int? (x) => x, (int, int) (x) => x);
    }
}
```

### FMT-SPACE-027 — One space behind a function pointer's `*` in front of its calling convention

The formatter MUST put exactly one space between the `*` of a function-pointer type and the `managed` or `unmanaged` behind it. The gap in front of the `*` is not decided by this rule, and the gap in front of the calling-convention list's `[` is FMT-SPACE-043's.

Why: `delegate*unmanaged[Cdecl]` runs the pointer and its calling convention together; `delegate* unmanaged[Cdecl]<int, void>` is the form the C# documentation shows.

Example:

```csharp
unsafe class C
{
    void M(delegate*unmanaged[Cdecl]<int, void> f, delegate*managed<int> g)
    {
    }
}
```

```csharp
unsafe class C
{
    void M(delegate* unmanaged[Cdecl]<int, void> f, delegate* managed<int> g)
    {
    }
}
```

### FMT-SPACE-028 — No space between the `with` of a collection-expression element and its argument list

The formatter MUST remove the whitespace between the `with` keyword of a `with(…)` element of a collection expression and the `(` of its argument list, an empty argument list (`with()`) included. The gap never holds a comment, a directive, or disabled text: the formatter refuses an input that holds one there, such as `[with /* size */ (4)]` (FMT-UNSUP-014). The `with` of a `with` expression is FMT-SPACE-025's and keeps one space on each side.

Why: The `with(…)` element passes its arguments to the collection's constructor or factory, so it reads as a call, and the C# documentation writes it without a space: `[with(comparer), "a"]`. The repository already writes a keyword that takes an argument list in the same way where it has a rule for it — `new()` (FMT-SPACE-012). Without a rule, the gap is only collapsed (FMT-SPACE-002), so `with (comparer)` and `with(comparer)` would both stay.

Example:

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(string[] values)
    {
        HashSet<string> a = [with ( StringComparer.Ordinal ) , "x"];
        List<string> b = [with  (capacity: values.Length), .. values];
        List<string> c = [with ()];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    void M(string[] values)
    {
        HashSet<string> a = [with(StringComparer.Ordinal), "x"];
        List<string> b = [with(capacity: values.Length), .. values];
        List<string> c = [with()];
    }
}
```

### FMT-SPACE-029 — One space in front of a `foreach` statement's `in`

The formatter MUST put exactly one space between the `in` of a `foreach` statement, an `await foreach` statement included, and the token in front of it, whichever token that is: the loop variable's name, or the `)` that ends the deconstruction declaring the loop variables — a parenthesized designation (`var (a, b)`) or a tuple of declarations (`(int a, int b)`). This holds for a gap the line-break phase joined (FMT-BREAK-041) as for one the author wrote on one line. The gap never holds a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-017). The space behind the `in` is FMT-SPACE-024's, and the `in` of a `from` or `join` clause is not decided by this rule: a range variable's name always stands in front of it.

Why: `foreach (var (a, b)in ps)` glues the keyword to the deconstruction, which a loop variable's name in front of it would not allow; with the space, the header reads as variable, `in`, collection whichever form declares the variable. A name in front of the `in` needs the space anyway, so for it the rule only collapses a longer run to one space, as FMT-SPACE-002 already did; a `)` does not need it, so without this rule a join left that gap empty (FMT-BREAK-031) and a gap written on one line kept what the author wrote. The maintainer chose to write it in both cases, so that the output does not depend on whether the author broke the line in front of the `in`.

Example:

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;

class C
{
    async Task M(int[] xs, (int, int)[] ps, IAsyncEnumerable<(int, int)> s)
    {
        foreach (var x   in xs)
        {
        }

        foreach (var (a, b)in ps)
        {
        }

        foreach ((int c, int d)  in ps)
        {
        }

        await foreach (var (e, f)in s)
        {
        }
    }
}
```

```csharp
using System.Collections.Generic;
using System.Threading.Tasks;

class C
{
    async Task M(int[] xs, (int, int)[] ps, IAsyncEnumerable<(int, int)> s)
    {
        foreach (var x in xs)
        {
        }

        foreach (var (a, b) in ps)
        {
        }

        foreach ((int c, int d) in ps)
        {
        }

        await foreach (var (e, f) in s)
        {
        }
    }
}
```

Example — the `in` a join brings onto the line of a deconstruction gets the space too:

```csharp
class C
{
    void M((int, int)[] ps)
    {
        foreach (var (a, b)
            in ps)
        {
        }
    }
}
```

```csharp
class C
{
    void M((int, int)[] ps)
    {
        foreach (var (a, b) in ps)
        {
        }
    }
}
```

### FMT-SPACE-030 — One space on each side of a query clause's keyword

The formatter MUST put exactly one space between a keyword of a query clause and each token next to it inside the innermost query clause that holds both: the gaps FMT-BREAK-048 joins, written on one line or joined by it. It MUST also put exactly one space between the keyword that starts a query clause or a query continuation and the token in front of it, which is the last token of the clause in front: a gap between two clauses. The keywords and their sides inside a clause are FMT-BREAK-048's: the gap behind `from`, `join`, `let`, `where`, `orderby`, `select`, `group`, and a query continuation's `into`, and the gaps on both sides of `in`, `on`, `equals`, `by`, the `into` of a `join` clause, `ascending`, and `descending`. The keyword that starts a clause is the `from` of every `from` clause but the query's first, and the `join`, `let`, `where`, `orderby`, `select`, or `group` of its clause; the keyword that starts a query continuation is its `into`. A keyword counts by the clause it belongs to in the syntax tree, as in FMT-BREAK-048. The conditions, each with both sides:

- **Inside a clause or between two clauses, not in front of the query.** A gap between two clauses that stays on one line gets the space as a gap inside one does: `select F(x) into z`, and, in an interpolated string, where the clauses may share a line (FMT-BREAK-106), `where (x > 0) select x`, `let n = F(x) where n > 0`, and `from y in new[] { x } from z in ys`. The gap in front of a query's first `from` lies in front of the query, not between two of its clauses, and is not this rule's: the token in front of it belongs to the construct around the query, and the gap gets what another rule decides or, where none does, keeps what the author wrote, collapsed (FMT-SPACE-002). `(from` stays tight (FMT-SPACE-004), `= from` and `=> from` keep their one space (FMT-SPACE-010, FMT-SPACE-017), `$"{new[] {from x in xs select x }}"` gets the space behind the initializer's brace from FMT-SPACE-037, not from this rule, and `$"{from x in xs select x}"` keeps the interpolation's brace as written. A query nested behind a keyword of an outer clause (`from x in from y in ys select y`, `select (from y in ys select y)`) stands in a gap inside that outer clause, which this rule decides as any other.
- **Whatever the neighbour.** The rule holds whether the token next to the keyword is a word — an identifier, a keyword, or a literal such as `1` — or punctuation: in front of the operand behind the keyword, an opening parenthesis (`select (x, x)`, `group x by (x, x)`, `from (int, int) t`), a prefix operator (`where !b`, `select -x`), or the start of a string or character literal; behind the operand in front of the keyword, and behind the clause in front of a clause's keyword, a closing parenthesis, bracket, or brace (`on F(x) equals F(y)`, `orderby F(x) descending`, `on new { x } equals new { x = y }`, `where bs[0] select x`), the end of a literal (`where s == "a" select s`), or a postfix operator (`let n = arr[0]++ where n > 0`, `select s! into t`). A word neighbour has the space anyway, so for it the rule only collapses a longer run to one space, as FMT-SPACE-002 did.
- **Written on one line or joined.** The space is written for a gap the author wrote on one line (`where!b` becomes `where !b`) and for one FMT-BREAK-048 joined (`where⏎!b` becomes `where !b`) alike. A gap between two clauses is laid out by the line-break phase: every clause starts its own line (FMT-BREAK-104), and the `into` of a query continuation joins the clause in front of it (FMT-BREAK-105). Behind a line break, this phase leaves the gap unchanged (FMT-SPACE-001); a gap on one line — in front of an `into`, and between two clauses in an interpolated string — gets the space.
- **An earlier rule first.** Where a rule earlier in FMT-SPACE-002's order decides a pair, it decides: a comma behind `ascending` or `descending` gets no space in front of it (FMT-SPACE-004, `descending, -x`), and the space behind the `in` of a `from` or `join` clause is FMT-SPACE-024's, which is the same one space. No earlier rule decides a gap between two clauses: FMT-SPACE-007 decides only the gap between a postfix operator and its operand, not the gap behind the operator, and FMT-SPACE-009 only the gap in front of a brace.
- **The clause's own keyword.** The `in` of a `foreach` statement (FMT-SPACE-029, FMT-SPACE-024), of a parameter modifier, and of a type parameter's variance is no keyword of a query clause; in a query nested inside a clause's expression, the nested query's clauses are the innermost ones, so the gaps between them are the nested query's, and the gap in front of its first `from` is in front of a query: in `$"{from x in xs where (from y in ys select y).Any()select x}"`, the outer `select` gets the space, while `(from` stays tight.

The gaps inside a clause never hold a comment, a directive, or disabled text: the formatter refuses an input that holds one there (FMT-UNSUP-017). A gap between two clauses may hold a comment, which stays supported (FMT-UNSUP-017, *These gaps only*): the space is written between the comment and the keyword, as for every rule (FMT-SPACE-013, FMT-SPACE-014), and the whitespace in front of the comment is only collapsed, or inserted where the comment touches the clause in front of it (FMT-SPACE-046), so `select F(x)/*c*/into z` becomes `select F(x) /*c*/ into z`.

Why: A query keyword is a word that frames its clause, and the operand next to it is read as the clause's: `where!b`, `select(x, x)`, and `F(x)descending` glue the keyword to the operand, and `select(x, x)` reads like a call of a method named `select`. The keyword that starts a clause frames it from the front in the same way, and `where (x > 0)select x` glues it to the clause in front, so the maintainer chose to space the gap between two clauses as a gap inside one. A word neighbour needs the space anyway; punctuation does not, so a join left the gap empty (FMT-BREAK-031) and a gap written on one line kept what the author wrote. The maintainer chose to write the space in both cases, so that the output does not depend on whether the author broke the line next to the keyword, as for the `in` of a `foreach` statement (FMT-SPACE-029). The token in front of a query's first `from` belongs to the construct the query stands in — a parenthesis, an operator, an initializer's or an interpolation's brace — whose spacing other requirements decide or leave to the author.

Example:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs where!b select b;
        var c = from x in xs orderby F(x)descending , -x select(x, x);
        var d = from x in xs join y in ys on F(x)equals F(y) select-x;
        var e = from x in xs group x  by(x, x);
        var g = from(int, int) t in new[] { (1, 2) } select t;
    }

    static int F(int x)
    {
        return x;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs
                where !b
                select b;
        var c = from x in xs
                orderby F(x) descending, -x
                select (x, x);
        var d = from x in xs
                join y in ys on F(x) equals F(y)
                select -x;
        var e = from x in xs
                group x by (x, x);
        var g = from (int, int) t in new[] { (1, 2) }
                select t;
    }

    static int F(int x)
    {
        return x;
    }
}
```

Example — the tokens a join brings next to a keyword get the space too:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs
                where
                    !b
                select b;
        var c = from x in xs
                orderby F(x)
                    descending
                select
                    (x, x);
        var d = from x in xs
                join y in ys on F(x)
                    equals F(y)
                select
                    -x;
    }

    static int F(int x)
    {
        return x;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var a = from b in bs
                where !b
                select b;
        var c = from x in xs
                orderby F(x) descending
                select (x, x);
        var d = from x in xs
                join y in ys on F(x) equals F(y)
                select -x;
    }

    static int F(int x)
    {
        return x;
    }
}
```

Example — a gap between two clauses gets the space too, in front of an `into` and in an interpolated string, where the clauses may share a line (FMT-BREAK-106); every other clause starts its own line (FMT-BREAK-104); on the other side, the token in front of a query's first `from` keeps its gap, except behind an initializer's brace, where FMT-SPACE-037 writes the space:

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var i = from x in xs where (x > 0)select x;
        var j = from x in xs select F(x)into z select z;
        var l = from x in xs let n = F(x)where n > 0 select n;
        var v = from x in xs where bs[0]select x;
        var w = from x in xs.ToArray()join y in ys on x equals y select x;
        var m = from x in xs from y in new[] { x }from z in ys select z;
        var k = (from x in xs select x).ToArray();
        var u = $"{(new[] {from x in xs select x }).Length}";
        var s = $"{from x in xs where (x > 0)select x}";
    }

    static int F(int x)
    {
        return x;
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs, int[] ys, bool[] bs)
    {
        var i = from x in xs
                where (x > 0)
                select x;
        var j = from x in xs
                select F(x) into z
                select z;
        var l = from x in xs
                let n = F(x)
                where n > 0
                select n;
        var v = from x in xs
                where bs[0]
                select x;
        var w = from x in xs.ToArray()
                join y in ys on x equals y
                select x;
        var m = from x in xs
                from y in new[] { x }
                from z in ys
                select z;
        var k = (from x in xs
                 select x).ToArray();
        var u = $"{(new[] { from x in xs select x }).Length}";
        var s = $"{from x in xs where (x > 0) select x}";
    }

    static int F(int x)
    {
        return x;
    }
}
```

### FMT-SPACE-031 — One space between a keyword and an identifier written with `@` behind it

The formatter MUST put exactly one space between a keyword and the token directly behind it when that token is an identifier written with the verbatim prefix `@`. The pair is decided by the kinds of its two tokens in the syntax tree, not by a list of keywords: the left token is a keyword token — a reserved keyword, or a contextual keyword the parser gives its keyword kind, such as the `where` of a constraint clause, the `record` of a record declaration, the `when` of a `case` guard, or the `var` of a `var` pattern — and the right token is an identifier token whose text starts with `@`, whatever name it holds and whatever construct the two tokens belong to. The conditions, each with both sides:

- **A keyword token on the left.** `namespace@N`, `class@C`, `where@T`, `case@N.K.V`, `goto@L`, `when@b`, and `public@T` get the space, and so does the `var` of a `var` pattern, which the parser gives its keyword kind: `o is var@v`, `{ P: var@w }`, the arm `var@u => 1`, and `case var@t:` get the space. A word that reads as a contextual keyword but is an identifier token in the tree, such as `nameof`, `dynamic`, or the `var` of a declaration, is no keyword token and is not this rule's: the `var` of `var@z = 1;` is the type of the local it declares, and the space in front of the name is FMT-SPACE-021's. Punctuation in front of a verbatim identifier is no keyword either and keeps what its own rule decides: `(@x)` and `<@T>` stay tight (FMT-SPACE-004, FMT-SPACE-005).
- **The identifier directly behind the keyword.** The identifier is the next token behind the keyword. A keyword followed by its own parenthesis is followed by the `(`, not by the identifier, so this rule does not decide that gap: FMT-SPACE-035 decides it, and `typeof(@T)`, `default(@T)`, and `checked(@x + 1)` stay tight. A comment between the keyword and the identifier is trivia, so the identifier is still the next token, and the space is written between the comment and the identifier, as for every rule (FMT-SPACE-013, FMT-SPACE-014).
- **An identifier written with `@`.** An identifier written without `@` cannot stand directly behind a keyword without whitespace — the two would read as one word — so that gap always holds whitespace, which FMT-SPACE-002 makes one space; this rule does not decide it. A verbatim string literal such as `@"s"` is a literal token, not an identifier, and is not this rule's.
- **Written on one line or joined.** The space is written for a gap the author wrote on one line (`where@T : class`) and for one the line-break phase joined (`where⏎@T : class`, FMT-BREAK-037) alike, as every spacing rule decides a joined gap (FMT-SPACE-002).
- **An earlier rule first.** Where a rule earlier in FMT-SPACE-002's order decides the pair, it decides, and each such rule puts one space here too: `return @x` (FMT-SPACE-012), `await @t` (FMT-SPACE-024), and `select @x` (FMT-SPACE-030). No earlier rule puts no space between a keyword and an identifier: the rules that put none decide a parenthesis, a bracket, a generic angle bracket, a nullable `?`, a comma, a semicolon, a member-access symbol, a unary operator, or the colon of an attribute target or a name (FMT-SPACE-004 to FMT-SPACE-007, FMT-SPACE-016, FMT-SPACE-019), and the keyword rules only a semicolon, a parenthesis, or a bracket behind their keyword (FMT-SPACE-012, FMT-SPACE-028).

Why: Written without the `@`, every keyword needs a space in front of the identifier behind it to stay two words, and the `@` form still reads as a keyword and a name, as `return @x` already does. The `@` lets the pair lex without the space, so a join leaves the gap empty (FMT-BREAK-031) and a gap written on one line kept what the author wrote. The maintainer chose to space every keyword in front of such an identifier rather than the `where` of a constraint clause alone, so that the output does not depend on which keyword it is. The `var` of a `var` pattern is spaced like every other keyword, as the maintainer decided: a reader sees it as a keyword, and the `var` of a declaration already gets its space in front of the name it declares (FMT-SPACE-021).

Example:

```csharp
namespace@N
{
    class@C<@T>
        where@T : class
    {
        int M(int @x)
        {
            switch (x)
            {
                case@N.K.V:
                    goto@L;
            }

            @L:
            return@x;
        }
    }

    static class K
    {
        public const int V = 1;
    }
}
```

```csharp
namespace @N
{
    class @C<@T>
        where @T : class
    {
        int M(int @x)
        {
            switch (x)
            {
                case @N.K.V:
                    goto @L;
            }

            @L:
            return @x;
        }
    }

    static class K
    {
        public const int V = 1;
    }
}
```

Example — a joined gap gets the space too:

```csharp
class C<@T>
    where
        @T : class
{
    T _x;
}
```

```csharp
class C<@T>
    where @T : class
{
    T _x;
}
```

Example — the `var` of a `var` pattern gets the space, written on one line or joined, and the `var` of a declaration gets its space from FMT-SPACE-021:

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var@z = 1;
        var c = o is var@v;
        var d = o is @A { P: var@w };
        var e = o switch
                {
                    var@u => 1
                };
        var f = o is var
            @j;

        switch (o)
        {
            case var@t:
                break;
        }
    }
}
```

```csharp
class @A
{
    public int P { get; set; }
}

class C
{
    void M(object o)
    {
        var @z = 1;
        var c = o is var @v;
        var d = o is @A { P: var @w };
        var e = o switch
                {
                    var @u => 1
                };
        var f = o is var @j;

        switch (o)
        {
            case var @t:
                break;
        }
    }
}
```

Example — a keyword followed by its own parenthesis is not this rule's, FMT-SPACE-035 keeps it tight, and this input is left unchanged:

```csharp
class C
{
    void M<@T>(int @x)
    {
        var a = typeof(@T);
        var c = checked(@x + 1);
        var d = default(@T);
    }
}
```

### FMT-SPACE-032 — One space behind the `checked` of an operator head

The formatter MUST put exactly one space between the `checked` keyword of an operator declaration or a conversion operator declaration and the token behind it, whatever that token is: the operator token of an operator (`checked +`, `checked -`, `checked +=`), or the first token of a conversion's type, the `(` of a tuple type included (`checked (int, int)`). The conditions, each with both sides:

- **The `checked` of an operator head.** The rule decides the `checked` keyword that belongs to an operator declaration or a conversion operator declaration in the syntax tree. The `checked` of a checked expression and of a checked statement belongs to no operator head and is not this rule's: FMT-SPACE-035 decides the gap of `checked(a + 1)`, and the brace of `checked {` gets its space from FMT-SPACE-009.
- **Whatever follows.** The space is written in front of punctuation — an operator token, the `(` of a tuple type — as in front of a word. A word behind `checked`, such as `int` in `checked int`, needs whitespace anyway, which this rule makes one space; an identifier written with `@`, as in `checked @T`, gets the same one space from FMT-SPACE-031, which comes first.
- **Written on one line or joined.** The space is written for a gap the author wrote on one line (`checked+`) and for one the line-break phase joined (`checked⏎+`, FMT-BREAK-057) alike (FMT-SPACE-002).

The gap in front of `checked` is the `operator` keyword's, which gets its one space from FMT-SPACE-012.

Why: The `checked` of an operator head belongs to `operator checked` and is spaced as `operator` is: `operator +` already gets its space, so `operator checked+` glues the operator to the keyword where the unchecked form does not, and `checked(int, int)` without the space reads like a `checked` expression. The maintainer chose to space it whatever follows, the tuple type of a conversion included, not only in front of an operator token.

Example:

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked+(C a, C b)
    {
        return a;
    }

    public static C operator -(C a)
    {
        return a;
    }

    public static C operator checked-(C a)
    {
        return a;
    }

    public void operator +=(C b)
    {
    }

    public void operator checked+=(C b)
    {
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }

    public static explicit operator checked(int, int)(C c)
    {
        return default;
    }

    int M(int a)
    {
        return checked(a + 1);
    }
}
```

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked +(C a, C b)
    {
        return a;
    }

    public static C operator -(C a)
    {
        return a;
    }

    public static C operator checked -(C a)
    {
        return a;
    }

    public void operator +=(C b)
    {
    }

    public void operator checked +=(C b)
    {
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }

    public static explicit operator checked (int, int)(C c)
    {
        return default;
    }

    int M(int a)
    {
        return checked(a + 1);
    }
}
```

Example — a joined gap gets the space too:

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked
        +(C a, C b)
    {
        return a;
    }
}
```

```csharp
class C
{
    public static C operator +(C a, C b)
    {
        return a;
    }

    public static C operator checked +(C a, C b)
    {
        return a;
    }
}
```

### FMT-SPACE-033 — One space behind the `case` keyword

The formatter MUST put exactly one space between the `case` keyword of a `case` label or of a `goto case` statement and the token behind it, whatever that token is. The conditions, each with both sides:

- **The `case` keyword of a label or a `goto case` statement.** The rule decides the `case` keyword token of a `case` label, a constant label (`case 1:`) as a pattern label (`case > 9:`), and of a `goto case` statement (`goto case -2;`). The gap in front of `case` is not this rule's. The `default` of a `default` label and of a `goto default` statement is no `case` keyword and is not decided by this rule.
- **Whatever follows.** The space is written in front of a token that can follow `case` without whitespace — a string or character literal of any form (`"x"`, `@"y"`, `'c'`, `$"z"`, `"""r"""`), a parenthesis, a prefix operator such as `-` or `~`, a relational pattern's operator, or the `[` of a list pattern — as in front of a word. A word behind `case`, such as `null` or `int` in `case int n:`, needs whitespace anyway, which this rule makes one space as FMT-SPACE-002 did. Where another rule of FMT-SPACE-002's order also decides the pair, that rule puts one space here too, so which of the two decides changes nothing: the brace of a property pattern, `case { }` (FMT-SPACE-009), and an identifier written with `@`, `case @N.K.V` (FMT-SPACE-031). The relational pattern rule decides only the gap behind its operator (FMT-SPACE-023), so `case>9:` gets the space in front of `>` from this rule and the one behind it from FMT-SPACE-023.
- **Written on one line.** The rule decides a gap that stays on one line. A line break between a label's `case` and the token behind it is kept, and the gap is not this phase's (FMT-SPACE-001): the line-break phase joins no such gap of a label, so `case⏎"z":` keeps its line break. The gap behind the `case` of a `goto case` statement is joined by the line-break phase (FMT-BREAK-070), so it is always on one line when this rule decides it: `goto case⏎"x";` becomes `goto case "x";`.
- **A comment in the gap.** A comment between a label's `case` and the token behind it keeps its place, and the space is written between the comment and the token, as for every rule (FMT-SPACE-013, FMT-SPACE-014), and one space is put between the `case` and a comment that touches it (FMT-SPACE-046): `case/*a*/"x":` becomes `case /*a*/ "x":`, and `case /*b*/"y":` becomes `case /*b*/ "y":`. A comment or directive between the `case` of a `goto case` statement and its value is not supported: the formatter refuses the input (FMT-UNSUP-017), so this rule never decides such a gap.

Why: The `case` keyword introduces the label's constant or pattern, as `is` introduces the pattern behind it, and `is` already gets one space in front of any operand: `o is"z"` becomes `o is "z"` and `i is(1)` becomes `i is (1)` (FMT-SPACE-010), as `not"x"` becomes `not "x"` (FMT-SPACE-024). Without the space, `case"x":` and `case'c':` glue the keyword to the literal, `case(1):` reads like a call of a method named `case`, and `case>9:` became `case> 9:`, a relational pattern spaced on one side only. A word behind `case` needs the space to stay two tokens, a literal, a parenthesis, or an operator does not, so the gap kept what the author wrote. The maintainer chose to space every `case` keyword whatever follows, in a label and in `goto case`, rather than only in front of a string or character literal.

Example:

```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case"x":
                return 1;
            case@"y":
                return 2;
            case$"z":
                return 3;
            case"""r""":
                goto case"x";
        }

        switch (c)
        {
            case'c':
                return 4;
        }

        switch (i)
        {
            case(1):
                return 5;
            case-2:
                return 6;
            case>9:
                return 7;
            case~7:
                goto case-2;
        }

        switch (a)
        {
            case[1]:
                return 8;
        }

        return 0;
    }
}
```

```csharp
class C
{
    int M(string s, char c, int i, int[] a)
    {
        switch (s)
        {
            case "x":
                return 1;
            case @"y":
                return 2;
            case $"z":
                return 3;
            case """r""":
                goto case "x";
        }

        switch (c)
        {
            case 'c':
                return 4;
        }

        switch (i)
        {
            case (1):
                return 5;
            case -2:
                return 6;
            case > 9:
                return 7;
            case ~7:
                goto case -2;
        }

        switch (a)
        {
            case [1]:
                return 8;
        }

        return 0;
    }
}
```

Example — a comment in a label's gap keeps its place, the space is written behind it, and a label's gap with a line break is kept:

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case/*a*/"x":
                return 1;
            case /*b*/"y":
                return 2;
            case
                "z":
                return 3;
        }

        return 0;
    }
}
```

```csharp
class D
{
    int M(string s)
    {
        switch (s)
        {
            case /*a*/ "x":
                return 1;
            case /*b*/ "y":
                return 2;
            case
                "z":
                return 3;
        }

        return 0;
    }
}
```

### FMT-SPACE-034 — No space in front of an argument list or an element access's brackets

The formatter MUST remove the whitespace between the `(` of an argument list and the token in front of it — the argument list of an invocation, of an object creation, of a constructor initializer, or of a primary-constructor base type — and between the `[` of the bracketed argument list of an element access and the token in front of it. The conditions, each with both sides:

- **Whatever is invoked, created, or accessed.** The token in front of the `(` or the `[` is the last token of the invoked expression, of the created type, or of the accessed expression, whichever token that is: an identifier (`M (a)`, `arr [0]`), the `>` of a generic name (`M<int> ()`, `new List<int> ()`), the `)` or `]` of the expression in front (`F() (1)`, `j[0] [1]`), or the `this` or `base` of an element access (`this [0]`, `base [0]`). An invocation of `nameof` is an invocation like any other: `nameof (a)` becomes `nameof(a)`, and so is `__arglist (a)`, which the compiler parses as an invocation of the `__arglist` keyword.
- **Whatever constructor the arguments are passed to.** The argument list of a constructor initializer stands behind its `this` or `base` keyword (`: this (0)` becomes `: this(0)`, `: base (1)` becomes `: base(1)`), and that of a primary-constructor base type behind the last token of the base type's name (`class D(int a) : B (a);` becomes `class D(int a) : B(a);`). The colon in front of them is FMT-SPACE-009's.
- **Other argument lists decided alike.** The `(` of an implicit object creation (`new ()`) gets no space from FMT-SPACE-012, and the `(` of the `with(…)` element of a collection expression none from FMT-SPACE-028; both decide before this rule and give the same output. The `[` of a conditional element access stands behind its `?`, which FMT-SPACE-006 tightens (`n? [0]` becomes `n?[0]`); the `[` of an implicit element access (`["a"] = 1` in an object initializer) has no expression in front of it.
- **Written on one line or joined.** A line break in the gap is removed by the line-break phase, which writes no space there (FMT-BREAK-039, FMT-BREAK-040, FMT-BREAK-031); this rule removes the whitespace of a gap the author wrote on one line, so both give `M(a)` and `arr[0]`.

This requirement specifies the outcome only for the argument lists and the bracketed argument list it names.

Why: An argument list and an element access belong to the expression in front of them, and the line-break phase already joins them onto its line for that reason (FMT-BREAK-039, FMT-BREAK-040). A constructor initializer and a primary-constructor base type pass their arguments to a constructor exactly as an object creation does, and the line-break phase joins `base⏎(1)` to `base(1)` as it joins `new B⏎(1)`; the maintainer chose to write them tight like every other argument list. `M (a)` sets the arguments apart as if a parenthesized expression followed, and `arr [0]` the index as if a collection expression followed. Without this rule, a gap the author wrote on one line kept the author's space, while the same gap written across a line break came out tight, so the output depended on where the author broke the line.

Example:

```csharp
using System;
using System.Collections.Generic;

class C
{
    int this[int i] => i;

    int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
    {
        M (a, arr, j, f, n);

        var l = new List<int> ();
        var g = Array.Empty<int> ();
        var s = nameof (a);
        var e = arr [0] + j[0] [1] + this [a] + f (a);
        var c = n? [0];

        return arr [a];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    int this[int i] => i;

    int M(int a, int[] arr, int[][] j, Func<int, int> f, int[] n)
    {
        M(a, arr, j, f, n);

        var l = new List<int>();
        var g = Array.Empty<int>();
        var s = nameof(a);
        var e = arr[0] + j[0][1] + this[a] + f(a);
        var c = n?[0];

        return arr[a];
    }
}
```

and the argument lists of a constructor initializer and of a primary-constructor base type:

```csharp
class B
{
    public B(int a)
    {
    }

    public B() : this (0)
    {
    }
}

class D(int a) : B (a);

class E : B
{
    public E() : base (1)
    {
    }
}
```

```csharp
class B
{
    public B(int a)
    {
    }

    public B()
        : this(0)
    {
    }
}

class D(int a) : B(a);

class E : B
{
    public E()
        : base(1)
    {
    }
}
```

### FMT-SPACE-035 — No space between a keyword and the parenthesis it owns

The formatter MUST remove the whitespace between the keyword of an expression whose own syntax node holds the parenthesis behind the keyword and that `(`: the `typeof`, `default`, `sizeof`, `checked`, and `unchecked` keywords of their expressions, and the `__makeref`, `__reftype`, and `__refvalue` keywords. The conditions, each with both sides:

- **The keyword owns the parenthesis.** The `(` belongs to the keyword's expression, so `typeof (C)`, `default (int)`, `sizeof (int)`, `checked (a + 1)`, and `__makeref (a)` become `typeof(C)`, `default(int)`, `sizeof(int)`, `checked(a + 1)`, and `__makeref(a)`. When the `(` belongs to another node behind the keyword, the gap is not this rule's: in an operator head, `checked (int, int)` keeps its space, because the `(` opens the conversion's tuple type (FMT-SPACE-032), and a `checked` or `unchecked` statement has a block, whose brace is FMT-SPACE-009's. The `default` literal has no parenthesis.
- **Keywords that are invoked.** `nameof (a)` and `__arglist (a)` are invocations, which FMT-SPACE-034 decides with the same output.

Why: Each of these keywords owns its parenthesis as a method owns its argument list: `typeof(C)` names the type it takes as a call names its arguments, and `checked(a + 1)` evaluates the expression it encloses. The maintainer chose to write them as an invocation's argument list is written (FMT-SPACE-034), all alike, so that `default (int)` does not stay apart next to `typeof(C)`; `typeof (C)` sets the type apart as if a parenthesized expression followed.

Example:

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof (C);
        var u = typeof  (List<int>);
        var d = default (int);
        var c = checked (a + 1);
        var k = unchecked (a + 1);
        var s = sizeof (int);
        var r = __makeref (a);
        var y = __reftype (r);
        var v = __refvalue (r, int);
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M(int a)
    {
        var t = typeof(C);
        var u = typeof(List<int>);
        var d = default(int);
        var c = checked(a + 1);
        var k = unchecked(a + 1);
        var s = sizeof(int);
        var r = __makeref(a);
        var y = __reftype(r);
        var v = __refvalue(r, int);
    }
}
```

### FMT-SPACE-036 — No space on either side of the alias qualifier

The formatter MUST remove the whitespace on both sides of the `::` of an alias-qualified name, whichever alias stands in front of it: `global` or an extern alias.

Why: `global::System` is one name path, like a qualified name whose dots FMT-SPACE-006 tightens; the line-break phase already joins a name split at its `::` without a space (FMT-BREAK-052), and `global :: System` sets the alias apart from the name it qualifies.

Example:

```csharp
using X = global ::System.IO;

class C
{
    void M()
    {
        var s = global :: System.String.Empty;
        var t = typeof(global:: System.Int32);
    }
}
```

```csharp
using X = global::System.IO;

class C
{
    void M()
    {
        var s = global::System.String.Empty;
        var t = typeof(global::System.Int32);
    }
}
```

### FMT-SPACE-037 — One space behind an opening brace

The formatter MUST put exactly one space between an opening brace and the token behind it when that token is on the same line. The conditions, each with both sides:

- **Every opening brace but two kinds.** The rule holds whatever construct the brace opens: an initializer (`{1, 2}`), a property pattern (`o is {Length: 1}`), an anonymous object, a switch expression, a `switch` statement, or a block. The `{` of an accessor list is FMT-SPACE-022's, which writes the same space. The `{` of an interpolation is part of the string's layout and keeps the author's spacing, collapsed (FMT-SPACE-002, FMT-SPACE-009).
- **Unless an earlier rule decides the token behind it.** In front of a `;`, no space is written (FMT-SPACE-004), so `{ ; }` becomes `{; }`. An empty pair keeps the one space FMT-SPACE-009 writes in front of its `}` (`{}` becomes `{ }`).
- **The `{` side.** FMT-SPACE-009 already puts one space in front of the `}`, so with this rule a pair of braces on one line is spaced on both sides: `{1, 2}` becomes `{ 1, 2 }`, and `{1, 2 }` too.
- **On the same line.** A gap with a line break is not this phase's (FMT-SPACE-001): the elements of a multi-line initializer and the statements of a block start their own lines, which the line-break and indentation phases place. The code behind the `{` of a block, an anonymous object, a switch expression, or a `switch` statement stays on the brace's line where no line break may be written, inside an interpolation of a non-verbatim interpolated string before C# 11 (FMT-BREAK-044). There the space is also written behind a brace the formatter inserts itself, such as that of an `if` body (FMT-STRUCT-001).

Why: FMT-SPACE-009 spaced only the closing side, so `new int[] {1, 2}` became `new int[] {1, 2 }`, spaced on one side only. The maintainer chose `{ 1, 2 }`, the form a one-line accessor list already has (`{ get; set; }`, FMT-SPACE-022), first for initializers and property patterns, and then for every brace but an interpolation's: otherwise the formatter would keep, and even write, `{i++; }` in a one-line interpolation, which RH6009 reports.

Example:

```csharp
using System.Collections.Generic;

class P
{
    public int X { get; set; }
}

class C
{
    void M(object o, P t)
    {
        var a = new int[] {1, 2};
        var b = new byte[]{1,2};
        var c = new[]{1,2};
        int[] d = {1, 2 };
        System.Span<int> e = stackalloc int[] {1, 2};
        var f = new Dictionary<int, int>
                {
                    {1, 2}
                };
        var p = o is P{X:1};
        var q = t is {X: 1} r;
        var s = new int[] {};
    }
}
```

```csharp
using System.Collections.Generic;

class P
{
    public int X { get; set; }
}

class C
{
    void M(object o, P t)
    {
        var a = new int[] { 1, 2 };
        var b = new byte[] { 1, 2 };
        var c = new[] { 1, 2 };
        int[] d = { 1, 2 };
        System.Span<int> e = stackalloc int[] { 1, 2 };
        var f = new Dictionary<int, int>
                {
                    { 1, 2 }
                };
        var p = o is P { X: 1 };
        var q = t is { X: 1 } r;
        var s = new int[] { };
    }
}
```

Example — blocks, an anonymous object, and a switch expression that stay on one line, under C# 10:

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) i++; })}";
        var b = $"{new {X = 1 }.X}";
        var c = $"{i switch {1 => 2, _ => 3 }}";
        var d = $"{N(delegate {i++; })}";
        var e = $"{N(() => { ; })}";
        var f = $"{N(() => {})}";
        var g = $"{i}";
        var h = $"{ i}";
    }
}
```

```csharp
using System;

class C
{
    static int N(Action f)
    {
        return 1;
    }

    void M(int i)
    {
        var a = $"{N(() => { if (i > 0) { i++; } })}";
        var b = $"{new { X = 1 }.X}";
        var c = $"{i switch { 1 => 2, _ => 3 }}";
        var d = $"{N(delegate { i++; })}";
        var e = $"{N(() => {; })}";
        var f = $"{N(() => { })}";
        var g = $"{i}";
        var h = $"{ i}";
    }
}
```

### FMT-SPACE-038 — One space behind a declaration's modifier in front of a tuple type

The formatter MUST put exactly one space between a modifier of a member declaration or of a local function and the `(` directly behind it when that `(` opens a tuple type and is the first token of the declaration's type — the type of a field, a property, or an indexer, or the return type of a method, an operator, or a local function. The conditions, each with both sides:

- **A modifier of the declaration.** The left token is one of the declaration's modifiers, such as `public`, `static`, `readonly`, or `unsafe`, of a member or of a local function. The modifier of a lambda and of a parameter are FMT-SPACE-024's, which gives them the same space (`static (int, int) () => (1, 2)`, `this (int, int) t`). The `ref` or `ref readonly` of a type is no modifier of the declaration: FMT-SPACE-024 gives the space behind it (`ref (int, int) F;`, `ref readonly (int, int) M()`), and in `public ref (int, int) M()` the modifier `public` stands in front of `ref`, a word.
- **A type that starts with a tuple type behind it.** The right token is the `(` that opens a tuple type, and that `(` is the first token of the declaration's type: the type is the tuple type itself (`public(int, int) G;`), or an array, a nullable, or a pointer type built on it (`public(int, int)[] A;`, `public(int, int)? O;`, `static(int, int)[] K()`, `unsafe(int, int)* P;`). What the tuple type is built into does not matter, only that the type's first token is its `(`. A tuple type further inside the type does not stand behind the modifier: in `public List<(int, int)> L;` the modifier stands in front of `List`, a word, and the `(` behind `<` is FMT-SPACE-005's. A modifier in front of a word needs whitespace to stay two tokens, which FMT-SPACE-002 already makes one space, the member modifier `new` gets the space from FMT-SPACE-012, and a modifier in front of an identifier written with `@` gets it from FMT-SPACE-031.
- **Written on one line or joined.** The line-break phase joins a line break behind a modifier with the minimal separator (FMT-BREAK-041, FMT-BREAK-031), which in front of a `(` is none; this rule writes the space in a joined gap as in one the author wrote on one line.

Why: A modifier is a keyword in front of the declaration's type, and every other keyword in front of a type is separated from it, as `static int F()` is; `static(int, int) F()` glues the keyword to the type and reads like a call of a method named `static`. The maintainer chose the space for a member's and a local function's modifiers alike, as FMT-SPACE-024 already writes it behind a lambda's and a parameter's, whatever the type is built into (`this (int, int)[] t`). The gap is decided by the token in front of the type, so `public(int, int)[] A;` gets the space as `public(int, int) G;` does.

Example:

```csharp
class C
{
    public(int, int) G;

    public(int, int)[] A;

    public(int, int)? O;

    public(int, int) P { get; set; }

    static(int A,int B)M()
    {
        return default;
    }

    public static(int, int) operator +(C a, C b)
    {
        return default;
    }

    void N()
    {
        static(int, int) K()
        {
            return default;
        }

        static(int, int)[] L()
        {
            return default!;
        }
    }
}

struct S
{
    public readonly(int, int) M()
    {
        return default;
    }
}
```

```csharp
class C
{
    public (int, int) G;
    public (int, int)[] A;
    public (int, int)? O;

    public (int, int) P { get; set; }

    static (int A, int B) M()
    {
        return default;
    }

    public static (int, int) operator +(C a, C b)
    {
        return default;
    }

    void N()
    {
        static (int, int) K()
        {
            return default;
        }

        static (int, int)[] L()
        {
            return default!;
        }
    }
}

struct S
{
    public readonly (int, int) M()
    {
        return default;
    }
}
```

The blank lines between `G`, `A`, and `O` are removed by FMT-BLANK-022, not by this rule: the three are undocumented instance fields of one group.

### FMT-SPACE-039 — One space in front of a switch expression's `switch`

The formatter MUST put exactly one space between the `switch` keyword of a switch expression and the token in front of it, which is the last token of the governing expression, whatever token that is. The conditions, each with both sides:

- **Whatever ends the governing expression.** A token that needs no whitespace in front of `switch` gets the space as well as one that does: the `)` of an invocation, a parenthesized expression, or a tuple (`N(i)switch`), the `]` of an element access (`arr[0]switch`), the `}` of an initializer, an anonymous object, or another switch expression, a literal of any kind (`"x"switch`, `'c'switch`, `1.5switch`), the end of an interpolated string, a postfix `!`, `++`, or `--` (`s!switch`, `i++switch`), and the `..` of a range without a right operand (`r.End..switch`). An identifier or a keyword in front of `switch` needs whitespace to stay a token of its own, which this rule makes one space as FMT-SPACE-002 did (`i switch`).
- **A switch expression, not a statement.** The keyword of a `switch` statement is FMT-SPACE-012's.

Why: The space separates the keyword from the expression it switches on, whatever that expression ends with; `N(i)switch` glues the keyword to it, which an identifier in front of it would not allow. `when` (FMT-SPACE-020, FMT-SPACE-041) and `case` (FMT-SPACE-033) already get one space whatever stands next to them. The maintainer chose one space in front of every switch expression's `switch`, also behind a range's `..`, where it decides before FMT-SPACE-040.

Example:

```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    int M(int a, int[] arr)
    {
        var w = N(a)switch { 1 => 2, _ => 3 };

        return arr[0]switch { 1 => 2, _ => w };
    }
}
```

```csharp
class C
{
    int N(int x)
    {
        return x;
    }

    int M(int a, int[] arr)
    {
        var w = N(a) switch
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0] switch
               {
                   1 => 2,
                   _ => w
               };
    }
}
```

and behind every other token that can end the governing expression:

```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i)switch { _ => 1 };
        var b = arr[0]switch { _ => 1 };
        var c = "x"switch { _ => 1 };
        var d = $"x"switch { _ => 1 };
        var e = """x"""switch { _ => 1 };
        var f = 'c'switch { _ => 1 };
        var g = 1.5switch { _ => 1 };
        var h = s!switch { _ => 1 };
        var j = i++switch { _ => 1 };
        var k = i--switch { _ => 1 };
        var l = new[] { 1 }switch { _ => 1 };
        var m = i switch { _ => 1 }switch { _ => 1 };
        var n = r.End..switch { _ => 1 };
    }
}
```

```csharp
using System;

class C
{
    int N(int x)
    {
        return x;
    }

    void M(int i, string s, int[] arr, Range r)
    {
        var a = N(i) switch
                {
                    _ => 1
                };
        var b = arr[0] switch
                {
                    _ => 1
                };
        var c = "x" switch
                {
                    _ => 1
                };
        var d = $"x" switch
                {
                    _ => 1
                };
        var e = """x""" switch
                {
                    _ => 1
                };
        var f = 'c' switch
                {
                    _ => 1
                };
        var g = 1.5 switch
                {
                    _ => 1
                };
        var h = s! switch
                {
                    _ => 1
                };
        var j = i++ switch
                {
                    _ => 1
                };
        var k = i-- switch
                {
                    _ => 1
                };
        var l = new[] { 1 } switch
                {
                    _ => 1
                };
        var m = i switch
                {
                    _ => 1
                } switch
                {
                    _ => 1
                };
        var n = r.End.. switch
                {
                    _ => 1
                };
    }
}
```

### FMT-SPACE-040 — No space on either side of a range operator

The formatter MUST remove the whitespace on both sides of the `..` of a range expression, whichever of its operands are written: `s[ .. 1]` becomes `s[..1]`, `text[from .. to]` becomes `text[from..to]`, `s[^1 ..]` becomes `s[^1..]`, and `s[.. ^1]` becomes `s[..^1]`. The gap on one side of the range's `..` is not this rule's when the token on that side touches the `..` with a dot — the token in front of it ends with `.`, or the token behind it starts with `.` — because removing that gap would put three dots in a row, which the parser rejects; the gap on the other side is still removed. Such a neighbour is another `..` or a real literal written without its integer part. A spread element whose operand is a range without a left operand has such a gap between the two `..`, which FMT-SPACE-044 makes one space (`[.. ..5]` stays `[.. ..5]`, `[..  .. n]` becomes `[.. ..n]`). In a range whose right operand is such a range (`a[1 .. ..2]` becomes `a[1.. ..2]`) and in a range in front of a literal such as `.5` (`a[1 .. .5]` becomes `a[1.. .5]`), no rule decides the gap, so it keeps the author's spacing, collapsed (FMT-SPACE-002). The `..` of a spread element in a collection expression (`[.. items]`) and of a slice pattern (`[1, .. var rest]`) is no range operator, and the gap behind it is FMT-SPACE-044's. Behind a range without a right operand, the gap between the `..` and the `switch` of a switch expression that switches on the range is FMT-SPACE-039's, which decides before this rule and puts one space there (`r.End.. switch`).

Why: The range operator joins its two bounds into one value, as `from..to`, and the maintainer chose to write it tight. The `..` of a spread element and of a slice pattern stands in front of a whole element or pattern, not between two bounds, and the maintainer chose to write a space behind it: `[.. items]` (FMT-SPACE-044). A gap between the range's `..` and a dot is not removed because written tight, `[....5]` or `a[1...5]` holds a sequence the parser rejects (CS8635, unexpected character sequence `...`), so tightening it would turn a file that parses into one that does not (FMT-PIPE-021). The inputs other than the spread do not compile, but the formatter refuses only syntax errors, so it receives them.

Example:

```csharp
using System.Collections.Generic;

class C
{
    void M(string s, string text, int from, int to, int[] arr, List<int> items)
    {
        var a = s[ .. 1];
        var b = text[from .. to];
        var c = s[^1 ..];
        var d = s[.. ^1];
        var e = arr[0 .. 2];
        List<int> f = [.. items];
        var g = arr is [1, .. var rest];
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M(string s, string text, int from, int to, int[] arr, List<int> items)
    {
        var a = s[..1];
        var b = text[from..to];
        var c = s[^1..];
        var d = s[..^1];
        var e = arr[0..2];
        List<int> f = [.. items];
        var g = arr is [1, .. var rest];
    }
}
```

In a spread element whose operand is a range, the range is tightened, while the gap behind the spread's `..` is one space (FMT-SPACE-044):

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. ..5];
        List<int> b = [..  .. n];
        List<int> c = [.. 1 .. n];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. ..5];
        List<int> b = [.. ..n];
        List<int> c = [.. 1..n];
    }
}
```

A gap between the range's `..` and a neighbouring dot is kept, while the range's other gap is removed. The input parses but does not compile, because a range or a `double` is no `Index`:

```csharp
class C
{
    void M(int[] a)
    {
        var p = a[.. ..];
        var q = a[1 .. ..2];
        var r = a[.. .. 2];
        var t = a[1 .. .5];
    }
}
```

```csharp
class C
{
    void M(int[] a)
    {
        var p = a[.. ..];
        var q = a[1.. ..2];
        var r = a[.. ..2];
        var t = a[1.. .5];
    }
}
```

### FMT-SPACE-041 — One space behind `when`

The formatter MUST put exactly one space between the `when` keyword of a `case` guard, of a switch-expression arm, or of a `catch` filter and the token behind it, whatever that token is: a prefix operator (`when!b`, `when-i > 0`), a parenthesis (`when(b)`), a literal, or a word. A word behind `when` needs whitespace anyway, which this rule makes one space as FMT-SPACE-002 did, and an identifier written with `@` gets the same space from FMT-SPACE-031. The space in front of `when` is FMT-SPACE-020's.

Why: `when` introduces a condition, as `if` does, and `when(b)` reads like a call of a method named `when`, as `if(b)` would without FMT-SPACE-012; `when!b` glues the keyword to the condition. The neighbouring keywords of a pattern already get the space behind them whatever follows: `case` (FMT-SPACE-033), `is` (FMT-SPACE-010), and `not` (FMT-SPACE-024). The maintainer chose one space behind every `when` keyword, in a `case` guard, a switch-expression arm, and a `catch` filter.

Example:

```csharp
class W
{
    int M(int i, bool b)
    {
        switch (i)
        {
            case 2 when!b:
                return 8;
            case 3 when-i > 0:
                return 9;
        }

        try
        {
        }
        catch (System.Exception) when(b)
        {
        }

        return i switch
               {
                   int when(b) => 10,
                   _ => 0,
               };
    }
}
```

```csharp
class W
{
    int M(int i, bool b)
    {
        switch (i)
        {
            case 2 when !b:
                return 8;
            case 3 when -i > 0:
                return 9;
        }

        try
        {
        }
        catch (System.Exception) when (b)
        {
        }

        return i switch
               {
                   int when (b) => 10,
                   _ => 0,
               };
    }
}
```

### FMT-SPACE-042 — One space behind a label's colon in front of the statement on its line

The formatter MUST put exactly one space between the colon of a label and the first token of a statement that stands behind it on the same line. The conditions, each with both sides:

- **The colon of a label.** The rule decides the colon that ends a switch label — a `case` label, a pattern `case` label with or without `when`, and a `default` label — and the colon that ends the label of a labeled statement (`L:`, the target of `goto L;`). A colon that ends no label is not this rule's: a named argument's colon is a name colon (FMT-SPACE-019), and the colon of a conditional expression is FMT-SPACE-018's. The gap in front of a label's colon is FMT-SPACE-047's.
- **A statement behind it.** The rule decides the gap when the token behind the colon is the first token of a statement: the statement a labeled statement labels, whatever its kind — an expression statement, an empty statement, a declaration, an `if` statement, another labeled statement (`F:E:;` becomes `F: E: ;`) — and the first statement of a switch section behind the section's last label. It decides the `;` of an empty statement before the no-space rule does (FMT-SPACE-004), so `case 1:;` and `L:;` become `case 1: ;` and `L: ;`. The token behind a switch label that is not the section's last label is the next label's keyword, not a statement, and that gap is not this rule's; the line-break phase gives the next label its own line (FMT-BREAK-034). Behind a switch label, the line-break phase gives the section's first statement its own line, except an empty statement, which stays where it was written (FMT-BREAK-035); so in formatted code the rule writes the space behind a switch label only in front of an empty statement. That empty statement stays on the label's line only while its section has no block: once one section of the switch is multi-line, every section gets one (FMT-SWITCH-001), and `case 2:; break;` becomes `case 2:` with the `;` in a block on its own line, where no gap on one line is left behind the colon.
- **Written on one line.** The rule decides a gap that stays on one line. A line break between the colon and the statement is kept, and the gap is not this phase's (FMT-SPACE-001): `H:⏎M(x);` keeps the statement on its own line, and the line-break phase joins no such gap. A block behind a labeled statement's colon does not stay on the label's line: its `{` gets a line of its own, so `G:{ }` has no gap on one line for this rule.
- **A comment in the gap.** When comments stand between the colon and the statement on one line — carried by the colon (FMT-SPACE-013) or by the statement's first token, as a `/** */` comment is (FMT-SPACE-014) — the formatter MUST make every run of whitespace in the gap exactly one space, inserting it where the author wrote none: in front of the first comment, between two comments, and behind the last one. This is the exception to FMT-SPACE-013 and FMT-SPACE-014, which only collapse whitespace in front of a comment and insert it only where the comment touches code: `case 1:/* c */;` becomes `case 1: /* c */ ;`, `case 2:/** d */;` becomes `case 2: /** d */ ;`, `G:/* c */M(x);` and `F:  /* c */  M(x);` become `G: /* c */ M(x);` and `F: /* c */ M(x);`, and `D: /* c */ M(x);` stays. A gap that holds a line break is not on one line, so whitespace in it is kept as written, that in front of the comment included (FMT-SPACE-001), and only a comment that touches code gets its missing space (FMT-SPACE-046), also in front of the `;` of an empty statement: `L:⏎/* c */;` becomes `L:⏎/* c */ ;`. A `//` comment ends its line, so `H: // c⏎M(x);` stays, `H:// c⏎M(x);` becomes `H: // c⏎M(x);` with the statement on the next line, and so does a `///` comment there, which documents nothing (FMT-DOC-003).

Why: A label names the statement behind it, as the name of a named argument labels its value, and the form `name: value` already gets one space behind the colon (FMT-SPACE-019). Behind a labeled statement's colon, the gap kept what the author wrote, so `J:M(x);` and `K: M(x);` stood side by side; behind every label's colon, the no-space rule for `;` glued an empty statement to the label (`case 1:;`), the only statement behind a switch label that lost the space. The maintainer chose one space behind every label's colon in front of an empty statement, switch label and labeled statement alike, and one space behind a labeled statement's colon in front of any statement on its line, while a statement on the next line stays there. With a comment in the gap, the maintainer chose one space on each side of the comment, so the comment stands apart from the label and from the statement alike.

Example:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:; break;
            case int n when n > 9:  ; break;
            case 3:/* c */; break;
            default:  /* c */  /* d */; break;
        }

        goto L;
        L:;
        K:  M(x);
        J:M(x);
        I:if (x > 0) M(x);
        H:
        M(x);
        G:/* c */M(x);
        F: /* c */ M(x);
        E:// c
        M(x);
        D:C:;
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
            case 1: ;
                break;

            case int n when n > 9: ;
                break;

            case 3: /* c */ ;
                break;

            default: /* c */ /* d */ ;
                break;
        }

        goto L;
        L: ;
        K: M(x);
        J: M(x);
        I: if (x > 0)
        {
            M(x);
        }

        H:
        M(x);
        G: /* c */ M(x);
        F: /* c */ M(x);
        E: // c
        M(x);
        D: C: ;
    }
}
```

The `//` comment behind `E:` ends its line, so that gap holds a line break: the comment gets only the space it lacks (FMT-SPACE-046), and `M(x)` stays on the next line, as behind `H:`. The blank lines between the sections are FMT-BLANK-004's, the line of each `break` is FMT-BREAK-006's, and the braces of the `if` statement are FMT-STRUCT-001's; none of them is this rule's.

Example — a comment on the line below the label keeps its line and gets the space it lacks from FMT-SPACE-046, in front of an empty statement as in front of any other:

```csharp
class C
{
    void M(int a)
    {
        goto L;
        L:
        /* c */;
        J:
        /* c */M(a);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        goto L;
        L:
        /* c */ ;
        J:
        /* c */ M(a);
    }
}
```

### FMT-SPACE-043 — No space in front of the opening bracket of a type, a declaration, or an attribute

The formatter MUST remove the whitespace between the opening `(` or `[` of each of these lists and the token in front of it:

- an array rank specifier, in a type as in an array creation: `int[]`, `int[][]`, `(int, int)[]`, `int?[]`, `new int[3]`, `stackalloc int[3]`;
- the calling-convention list of a function pointer: `delegate* unmanaged[Cdecl]<int, void>`;
- the parameter list of an indexer declaration: `int this[int i]`;
- the size of a fixed-size buffer: `fixed int _b[4]`;
- the argument list of an attribute: `[Obsolete("x")]`;
- the parameter list of a method, a constructor, a destructor, a local function, an operator, a conversion operator, a delegate, and an anonymous method;
- the parameter list of a type declaration, whatever its keyword: a primary constructor's (`class K(int a)`, `struct S(int a)`, `record R(int X)`), an extension block's (`extension(string s)`), and a union's list of case types (`union U(int, string);`). An interface's parses but does not compile (CS9122), and is written alike: `interface I (int a)` becomes `interface I(int a)`.

The conditions, each with both sides:

- **The list the bracket opens decides.** The rule reads which list the `(` or the `[` opens in the syntax tree, not the token in front of it, which can be any token that ends the part in front: a name (`void N ()`), a keyword (`int []`, `this [int i]`, `delegate (int x)`, `extension (string s)`), an operator's symbol (`operator + (C a, C b)`), or the `>`, `)`, `]`, `?`, or `*` that ends a type or a type parameter list (`void M<T> (T t)`, `operator (int, int) (C c)`). A bracket that opens another construct is not this rule's: the tuple type of a conversion operator keeps the space behind `operator` (`operator (int, int)(C c)`, FMT-SPACE-012), and the tuple type of an array creation the space behind `new` (`new (int, int)[2]`, FMT-SPACE-012).
- **A parameter list, except a lambda's.** The parameter list of a lambda stands behind a modifier or a return type, which keep their one space (`static (x) => x`, FMT-SPACE-024; `int (x) => x`, FMT-SPACE-026).
- **An array rank specifier, not the brackets of an implicitly typed creation.** The `[` of `stackalloc [] { 1, 2 }` and of `new[] { 1 }` opens no rank specifier of an element type: `stackalloc` keeps its one space (FMT-SPACE-024), and `new[]` is tight by FMT-SPACE-012.
- **In front of the bracket.** The space between an operator declaration's `operator` keyword and its symbol is FMT-SPACE-012's (`operator +`), and the whitespace behind the opening bracket is FMT-SPACE-004's.
- **Written on one line or joined.** Where the line-break phase joins a line break in the gap, it writes no space there (FMT-BREAK-031), and this rule gives the gap the author wrote on one line the same output. A line break that phase does not join, such as the one in front of the size of a fixed-size buffer, stays (FMT-SPACE-001).
- **A comment in the gap.** Where the formatter does not refuse a comment in the gap, FMT-SPACE-013 applies: in a cast, `delegate* unmanaged /* c */ [Cdecl]<int, void>` becomes `delegate* unmanaged /* c */[Cdecl]<int, void>`. In front of an attribute's argument list, it refuses one (FMT-UNSUP-014).

This requirement specifies the outcome only for the lists it names.

Why: Each of these lists belongs to the name, the type, or the keyword in front of it, as an argument list belongs to the invoked expression (FMT-SPACE-034). Without this rule, the output depended on whether the author typed the space, and `void N⏎()` was joined to `void N()` while `void N ()` kept its gap. The maintainer chose the tight form for all of them, and kept the space of `stackalloc []`, behind `new` in front of a tuple type, and behind `operator`.

Example:

```csharp
using System;

class C
{
    int [] _a = new int [3];

    int this [int i] => i;

    [Obsolete ("x")]
    C (int x)
    {
    }

    ~C ()
    {
    }

    delegate void D (int x);

    void N ((int, int) [] t, int? [] n, params int [] xs)
    {
        Span<int> s = stackalloc int [3];
        Action<int> a = delegate (int x) { };
        int[] [] j = new int [2] [];
        var o = typeof(int []);

        void L (int y)
        {
        }
    }

    void M<T> (T t)
    {
    }

    public static C operator + (C a, C b)
    {
        return a;
    }

    public static implicit operator int (C c)
    {
        return 0;
    }

    public static explicit operator (int, int) (C c)
    {
        return default;
    }
}

static class E
{
    extension (string s)
    {
    }
}

record R (int X);

class K (int a)
{
    public int P => a;
}

struct S (int a)
{
    public int P => a;
}

union U (int, string);
```

```csharp
using System;

class C
{
    int[] _a = new int[3];

    int this[int i] => i;

    [Obsolete("x")]
    C(int x)
    {
    }

    ~C()
    {
    }

    delegate void D(int x);

    void N((int, int)[] t, int?[] n, params int[] xs)
    {
        Span<int> s = stackalloc int[3];
        Action<int> a = delegate(int x)
                        {
                        };
        int[][] j = new int[2][];
        var o = typeof(int[]);

        void L(int y)
        {
        }
    }

    void M<T>(T t)
    {
    }

    public static C operator +(C a, C b)
    {
        return a;
    }

    public static implicit operator int(C c)
    {
        return 0;
    }

    public static explicit operator (int, int)(C c)
    {
        return default;
    }
}

static class E
{
    extension(string s)
    {
    }
}

record R(int X);

class K(int a)
{
    public int P => a;
}

struct S(int a)
{
    public int P => a;
}

union U(int, string);
```

Example — a fixed-size buffer and a function pointer's calling convention:

```csharp
unsafe struct F
{
    public fixed int _b [4];
    public delegate* unmanaged [Cdecl]<int, void> _f;
}
```

```csharp
unsafe struct F
{
    public fixed int _b[4];
    public delegate* unmanaged[Cdecl]<int, void> _f;
}
```

Example — the other side: these gaps keep their space, and the code is left unchanged:

```csharp
using System;

class C
{
    void M()
    {
        Span<int> u = stackalloc [] { 1, 2 };
        var v = new (int, int)[2];
        Func<int, int> f = static (x) => x;
        Func<int, int> g = int (x) => x;
    }

    public static C operator +(C a, C b)
    {
        return a;
    }
}
```

Example — a comment in front of a calling-convention list in a cast:

```csharp
unsafe class D
{
    void P(void* p)
    {
        M((delegate* unmanaged /* c */ [Cdecl]<int, void>)p);
    }

    void M(void* x)
    {
    }
}
```

```csharp
unsafe class D
{
    void P(void* p)
    {
        M((delegate* unmanaged /* c */[Cdecl]<int, void>)p);
    }

    void M(void* x)
    {
    }
}
```

### FMT-SPACE-044 — One space behind the `..` of a spread element or a slice pattern

The formatter MUST put exactly one space between the `..` of a spread element in a collection expression and the first token of its expression, and between the `..` of a slice pattern and the first token of its pattern. The conditions, each with both sides:

- **A spread or a slice, not a range.** The `..` of a range expression is FMT-SPACE-040's and stays tight (`arr[..1]`).
- **Something behind it.** A slice pattern without a pattern has no such gap: in a list pattern, the token behind its `..` is the list's `,` or `]`, which FMT-SPACE-004 keeps tight (`[.., var last]`, `[2, ..]`).
- **Whatever follows.** The space is written in front of a word (`[.. items]`, `.. var rest`) as in front of punctuation (`.. (items)`, `.. [2, ..]`, `.. ^3..^1`). An expression that is a range is spread like any other, whether or not the range has a left operand: `[..1..n]` becomes `[.. 1..n]`, and `[.. ..5]` keeps its one space, without which the two `..` would not parse (FMT-SPACE-040).
- **Written on one line or joined.** The line-break phase joins a line break in the gap without a space (FMT-BREAK-072), and this rule writes the space there as in a gap the author wrote on one line (FMT-SPACE-002).

Why: The `..` of a spread element or a slice pattern stands in front of a whole element, while the `..` of a range joins two bounds into one value; the space tells the two apart, in `[.. 1..n]` within one element. The maintainer chose the space for every spread element and for a slice pattern with a pattern, so the output no longer depends on whether the author typed it.

Example:

```csharp
class C
{
    void M(int[] items, int[] arr)
    {
        int[] a = [.. items, ..arr, ..   arr, ..(items), ..new[] { 1 }];
        var b = arr is [1, ..var rest];
        var c = arr is [1, ..[2, ..]];
        var d = arr is [1, ..not null];
        var e = arr is [.., var last];
        var f = arr[..1];
    }
}
```

```csharp
class C
{
    void M(int[] items, int[] arr)
    {
        int[] a = [.. items, .. arr, .. arr, .. (items), .. new[] { 1 }];
        var b = arr is [1, .. var rest];
        var c = arr is [1, .. [2, ..]];
        var d = arr is [1, .. not null];
        var e = arr is [.., var last];
        var f = arr[..1];
    }
}
```

Example — the spread of a range:

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [..1..n];
        List<int> b = [..^3..^1];
        List<int> c = [.. ..5];
    }
}
```

```csharp
using System;
using System.Collections.Generic;

static class RangeEnumeration
{
    public static IEnumerator<int> GetEnumerator(this Range range)
    {
        for (var i = range.Start.Value; i < range.End.Value; i++)
        {
            yield return i;
        }
    }
}

class C
{
    void M(int n)
    {
        List<int> a = [.. 1..n];
        List<int> b = [.. ^3..^1];
        List<int> c = [.. ..5];
    }
}
```

### FMT-SPACE-045 — One space behind a comment that follows an opening bracket or a `->`

When a comment stands on the line of a `(`, a `[`, the `<` of a type argument list, a type parameter list, or a function pointer's parameter list, or the `->` of a pointer member access, directly behind that token, the formatter MUST put exactly one space between the last such comment and the token behind it, also where the author wrote no space there. It MUST instead write no space there when the token behind the comment itself takes no space in front of it, such as a `)`, a `]`, a `,`, or a `;` (FMT-SPACE-004).

What decides is which of the two tokens asks for the missing space, not what the bracket opens:

- **Only the token in front of the comment asks for none.** The bracket or the `->` is tight against the token that follows it, and here the comment follows it, so the token behind the comment gets one space: `M(/* c */ a)`, `(/* c */ a, 2)`, `if (/* c */ a > 1)`, `[/* c */ Obsolete]`, `p->/* c */ V`. The `..` of a range without a left operand starts its expression behind the bracket and gets the space too, as it does behind a comma: `b[/* c */ ..2]`.
- **The token behind the comment asks for none.** It closes the list or ends the part in front of it, and the comment does not change that: `M(/* c */)`, `for (/* c */;;)`, `typeof(int[/* c */,])`.
- **Another token in front of the comment.** A comma that takes no space next to code is FMT-SPACE-008's: `{a,/* d */ 3}` becomes `{a, /* d */ 3}`. Every other pair is FMT-SPACE-013's: `typeof /* c */ (int)` becomes `typeof /* c */(int)`, because the `(` takes no space in front of it.

The whitespace in front of the comment and between two comments is only collapsed, as FMT-SPACE-013 states: `M( /* c */ a)` keeps the space behind its `(`. A gap with a line break keeps its whitespace (FMT-SPACE-001); a comment in it that touches the code behind it gets the space from FMT-SPACE-046.

A `/** */` comment behind one of these tokens documents nothing and stays there (FMT-DOC-003), so this requirement decides the gap behind it as well, although the parser puts the comment into the trivia of the token behind it. The whitespace in front of it is only collapsed as well (FMT-SPACE-014). In an interpolation of a non-verbatim interpolated string before C# 11, FMT-BREAK-044 decides the gap with such a comment instead.

Why: The bracket is tight because it belongs to the code it encloses. A comment behind it already separates the two, and the maintainer chose one space between that comment and the code: the first argument or parameter then reads like every later one (`M(a, /* c */ b)`), and the output does not depend on how the author typed it. A closing bracket, a comma, and a semicolon belong to what stands in front of them, whether that is a comment or code.

Example:

```csharp
using System;
using System.Collections.Generic;

class A : Attribute;

class C
{
    [/* c */ Obsolete]
    int M(/* c */ [A] int a, int b = 0)
    {
        return a;
    }

    int N(/* c */int a)
    {
        return a;
    }

    int this[/* c */ int a] => a;

    void O</* c */ T>(int a, int[] b, Func<int, int> f)
    {
        O<int>(/* name */a, b, f);
        M(/* c */   a);
        M( /* c */ a);
        M(/* one *//* two */a);
        N(b[/* c */ a]);
        N((/* c */ a + 1) * 2);
        O</* c */ int>(1, b, /* c */ static (int x) => x);
        O<int>(1, [/* c */ 1, 2], f);

        var t = (/* c */ a, 2);
        var u = b[/* c */ ..2];
        var v = f is (/* c */{ });

        if (/* c */ a > 1)
        {
            M(1);
        }
    }

    void P(Func<int, int> f)
    {
        P(/* lead */ static (int x) => x + 1);
        P(/* lead */static (int x) => x + 1);
    }
}
```

```csharp
using System;
using System.Collections.Generic;

class A : Attribute;

class C
{
    [/* c */ Obsolete]
    int M(/* c */ [A] int a, int b = 0)
    {
        return a;
    }

    int N(/* c */ int a)
    {
        return a;
    }

    int this[/* c */ int a] => a;

    void O</* c */ T>(int a, int[] b, Func<int, int> f)
    {
        O<int>(/* name */ a, b, f);
        M(/* c */ a);
        M( /* c */ a);
        M(/* one *//* two */ a);
        N(b[/* c */ a]);
        N((/* c */ a + 1) * 2);
        O</* c */ int>(1, b, /* c */ static (int x) => x);
        O<int>(1, [/* c */ 1, 2], f);

        var t = (/* c */ a, 2);
        var u = b[/* c */ ..2];
        var v = f is (/* c */ { });

        if (/* c */ a > 1)
        {
            M(1);
        }
    }

    void P(Func<int, int> f)
    {
        P(/* lead */ static (int x) => x + 1);
        P(/* lead */ static (int x) => x + 1);
    }
}
```

Example — the `->` of a pointer member access and the `<` of a function pointer:

```csharp
unsafe struct S
{
    public int V;

    static int M(S* p, void* o)
    {
        var f = (delegate*</* c */int, void>)o;

        return p->/* c */ V;
    }
}
```

```csharp
unsafe struct S
{
    public int V;

    static int M(S* p, void* o)
    {
        var f = (delegate*</* c */ int, void>)o;

        return p->/* c */ V;
    }
}
```

Example — the other side: the token behind the comment takes no space in front of it, or the token in front of the comment is none of these:

```csharp
class C
{
    int M(int a = 0, int b = 0)
    {
        M(/* c */ );
        M(a /* c */ );
        M(a, /* c */b);

        for (/* c */ ; ; )
        {
            var s = $"{a,/* d */ 3}";
            var t = typeof(int[/* c */ ,]);
            var u = typeof /* c */ (int);
        }
    }
}
```

```csharp
class C
{
    int M(int a = 0, int b = 0)
    {
        M(/* c */);
        M(a /* c */);
        M(a, /* c */ b);

        for (/* c */;;)
        {
            var s = $"{a, /* d */ 3}";
            var t = typeof(int[/* c */,]);
            var u = typeof /* c */(int);
        }
    }
}
```

Example — in a gap with a line break, whitespace stays, and the comment that touches the `a` gets its space from FMT-SPACE-046:

```csharp
class C
{
    void M(int a)
    {
        M(
          /* c */a);
        M(/* c */
          a);
        M(// c
          a);
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        M(
          /* c */ a);
        M(/* c */
          a);
        M(// c
          a);
    }
}
```

Example — a `/** */` comment behind an opening parenthesis; the label is FMT-SPACE-042's:

```csharp
class C
{
    int M(/** c */int a)
    {
        M(/** d */a);
        L: /** e */M(1);

        return M( /** f */  1);
    }
}
```

```csharp
class C
{
    int M(/** c */ int a)
    {
        M(/** d */ a);
        L: /** e */ M(1);

        return M( /** f */ 1);
    }
}
```

### FMT-SPACE-046 — A comment that touches code gets one space

The formatter MUST insert exactly one space on each side on which a comment touches code (SHARED-TOUCH-001), unless SHARED-TOUCH-002 or SHARED-TOUCH-003 lets the comment touch the token there. Behind a comma, there is no such exception (SHARED-TOUCH-004).

- **Missing spaces only.** This requirement inserts a space and never removes or widens one. Whitespace that is there is decided as in every other gap (FMT-SPACE-013, FMT-SPACE-014, FMT-SPACE-045): `M( /* c */ a)` stays, and `s /* c */ .Trim()` becomes `s /* c */.Trim()` because of its `.`.
- **Every gap, also one with a line break.** The space is inserted in front of a comment that ends its line and behind a comment that starts one, although the rest of such a gap stays as written (FMT-SPACE-001): `M(a);// c` becomes `M(a); // c`, and `/* c */M(a);` becomes `/* c */ M(a);`.
- **Between two comments.** The gap between two comments is not changed: `b/* m *//* n */)` becomes `b /* m *//* n */)`.
- **A comment that documents a declaration.** It is no ordinary comment (SHARED-COMMENT-001), so the gap between it and its declaration is not this requirement's: `/** d */int _b;` stays. A comment that starts with `/***` documents nothing (SHARED-TOUCH-001): `/*** d ***/int _b;` becomes `/*** d ***/ int _b;`.
- **Only in the code that is formatted.** Around the target of a node-level entry point, a missing space stays missing (FMT-PIPE-010), and in front of a target inside a context it is missing in the layout too, so no line of the target is aligned to a space that is not written (FMT-PIPE-017).

The code behind an inserted space moves one column to the right, and a line that becomes too long by it is wrapped like any other.

Why: A comment glued to code is hard to read, and RH6025 reports it, so the formatter writes the space the rule asks for. The spacing rules decide a pair of tokens and never saw the comment between them; the space a comment needs is decided by the token it touches, so it is decided here for every gap alike. How far a comment is set off is still the author's choice.

Example:

```csharp
using System;// a

/* b */class C// c
{
    int _x;// d

    ~/* e */C()
    {
    }

    int M(int a, int b)
    {
        int x = 1;// f
        int y = 2;    // wide
        x = a/* g */+ b;
        M(a/* h */, b);
        M(a,/* i */b);
        M(a,// j
          b/* k */);
        M( /* l */ a, b/* m *//* n */);
        /* o */M(a, b);
        int[] v = new[] {/* p */1/* q */};

        switch (x)
        {
            case 1/* r */:// s
                M(a, b);
                break;
        }

        return x;
    }
}
```

```csharp
using System; // a

/* b */ class C // c
{
    int _x; // d

    ~/* e */ C()
    {
    }

    int M(int a, int b)
    {
        int x = 1; // f
        int y = 2;    // wide
        x = a /* g */ + b;
        M(a /* h */, b);
        M(a, /* i */ b);
        M(a, // j
          b /* k */);
        M( /* l */ a, b /* m *//* n */);
        /* o */ M(a, b);

        int[] v = new[] { /* p */ 1 /* q */ };

        switch (x)
        {
            case 1 /* r */: // s
                M(a, b);
                break;
        }

        return x;
    }
}
```

Example — whitespace that is there, and a comment that documents a declaration:

```csharp
class C
{
    int _a;

    /** documents */int _b;

    void M(int a, string s)
    {
        s = s /* c */ .Trim();
        M(a /* c */ , s);
        s = $"{a /* c */ :N2}";
    }
}
```

```csharp
class C
{
    int _a;

    /** documents */int _b;

    void M(int a, string s)
    {
        s = s /* c */.Trim();
        M(a /* c */, s);
        s = $"{a /* c */ :N2}";
    }
}
```

### FMT-SPACE-047 — No space in front of a label's colon

The formatter MUST put no space between the colon of a label and the token in front of it on the same line, whatever that token is. The conditions, each with both sides:

- **The colon that ends a label.** The rule decides the colon token that ends a switch label — a `case` label, a pattern `case` label with or without `when`, and a `default` label — and the one that ends the label of a labeled statement (`L:`, the target of `goto L;`). A colon that ends no label is not this rule's, also inside a label: in `case Z > 0 ? 2 : 7 :`, the first colon is the conditional expression's and keeps its spaces (FMT-SPACE-018), and the second one loses the space in front of it. The colon of an interpolation's format clause ends no label either, so `{x :N2}` keeps its space (FMT-SPACE-002).
- **Written on one line.** The rule decides a gap that stays on one line. A line break between the label and its colon is kept, and so is the other whitespace of that gap (FMT-SPACE-001); only a comment that touches the label gets its missing space (FMT-SPACE-046): `case 3// c⏎:` becomes `case 3 // c⏎:`. The line-break phase joins no such gap.
- **A comment in the gap.** The comment keeps its place, and the rule decides the whitespace between the last comment and the colon, as for every rule (FMT-SPACE-013, FMT-SPACE-014): `G /* c */ : M(x);` becomes `G /* c */: M(x);`. The whitespace in front of the comment and between two comments is only collapsed to one space, and a comment that touches the label gets the space it lacks there (FMT-SPACE-046): `F/* c */: M(x);` becomes `F /* c */: M(x);`.

The gap behind the colon is FMT-SPACE-042's. The code behind the colon moves to the left with it, and lines aligned to that code move as well.

Why: A label reads like a name with its colon, as in `name: value`, where the colon stays with the name (FMT-SPACE-019). Until the gap was decided, it kept what the author wrote, so `case 3:` and `case 4 :` could stand side by side. The maintainer chose no space in front of every label's colon, and chose to treat a comment there as in front of a named argument's colon.

Example:

```csharp
class C
{
    const int Z = 1;

    void M(object o, int x)
    {
        switch (o)
        {
            case 3 :
                M(o, x);
                break;

            case string s :
                break;

            case > 5 when x < 9 :
            case Z > 0 ? 2 : 7  :
                break;

            case 4 : ;
                break;

            default :
                break;
        }

        goto K;
        K :M(o, x);
        J : I :;
        H :
        M(o, x);
    }
}
```

```csharp
class C
{
    const int Z = 1;

    void M(object o, int x)
    {
        switch (o)
        {
            case 3:
                M(o, x);
                break;

            case string s:
                break;

            case > 5 when x < 9:
            case Z > 0 ? 2 : 7:
                break;

            case 4: ;
                break;

            default:
                break;
        }

        goto K;
        K: M(o, x);
        J: I: ;
        H:
        M(o, x);
    }
}
```

The space behind the colon of `K`, `J`, and `I` is FMT-SPACE-042's.

Example — a comment in the gap; the spaces behind the colons of `D` and `B` are FMT-SPACE-042's:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 7 /* c */ :
                break;

            case 8/* c */:
                break;

            case 9  /* c */  /* d */  :
                break;

            case 10 /** e */ :
                break;
        }

        goto G;
        G /* c */ : M(x);
        F/* c */: M(x);
        E /* c *//* d */ : M(x);
        D /* c */ :/* d */M(x);
        B :/* c */M(x);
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
            case 7 /* c */:
                break;

            case 8 /* c */:
                break;

            case 9 /* c */ /* d */:
                break;

            case 10 /** e */:
                break;
        }

        goto G;
        G /* c */: M(x);
        F /* c */: M(x);
        E /* c *//* d */: M(x);
        D /* c */: /* d */ M(x);
        B: /* c */ M(x);
    }
}
```

Example — arguments aligned to the code behind the colon follow it:

```csharp
class C
{
    void M(int a, int b)
    {
        goto L;
        L : M(a,
              b);
    }
}
```

```csharp
class C
{
    void M(int a, int b)
    {
        goto L;
        L: M(a,
             b);
    }
}
```

Example — a gap that holds a line break, and a colon that ends no label:

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1
                :
                break;

            case 2 // c
                :
                break;
        }

        goto L;
        L
            : M(x);
        K
            /* c */ : M(x);

        var y = x > 0 ? 1 : 2;
        var s = $"{x :N2}";
    }
}
```

is left unchanged.
