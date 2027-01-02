# Formatter — Structural transforms

| | |
|---|---|
| ID prefix | FMT-STRUCT |
| Status | Active |
| Code owners | `StructuralTransformPhase`, `ConfigurableStructuralTransforms`, `ControlFlowBraceTransform`, `ExpressionBodiedMethodTransform`, `ExpressionBodiedConstructorTransform`, `ExpressionBodiedOperatorTransform`, `ExpressionBodiedConversionTransform`, `ExpressionBodiedFinalizerTransform`, `ExpressionBodiedLocalFunctionTransform`, `ExpressionBodiedTransformUtilities`, `ExpressionBodyToBlockConverter`, `AccessorExpressionBodyTransform`, `GetOnlyMemberExpressionBodyTransform`, `DeclarationClosingBraceSemicolonRemovalTransform`, `EmptyTypeDeclarationSemicolonTransform`, `EnumTrailingCommaRemovalTransform`, `InitializerTrailingCommaRemovalTransform`, `TrailingCommaRemovalUtilities`, `FieldDeclarationSplitTransform`, `AttributeListSplitTransform`, `AttributeListMergeTransform`, `AttributeListShapeUtilities` |
| Uses | FMT-BLANK-005, FMT-BLANK-007, FMT-BLANK-008, FMT-BLANK-009, FMT-BLANK-011, FMT-BLANK-014, FMT-BLANK-016, FMT-BLANK-021, FMT-BLANK-026, FMT-BREAK-014, FMT-BREAK-027, FMT-BREAK-032, FMT-BREAK-036, FMT-BREAK-041, FMT-BREAK-044, FMT-BREAK-046, FMT-BREAK-056, FMT-BREAK-058, FMT-BREAK-062, FMT-BREAK-068, FMT-BREAK-073, FMT-BREAK-074, FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007, FMT-CLEAN-010, FMT-DOC-001, FMT-DOC-003, FMT-DOC-014, FMT-INDENT-004, FMT-INDENT-040, FMT-PIPE-001, FMT-PIPE-002, FMT-PIPE-003, FMT-PIPE-004, FMT-PIPE-008, FMT-PIPE-010, FMT-PIPE-011, FMT-PIPE-012, FMT-PIPE-013, FMT-PIPE-021, FMT-PIPE-024, FMT-PIPE-029, FMT-PIPE-034, FMT-PIPE-045, FMT-SPACE-003, FMT-SPACE-004, FMT-SPACE-008, FMT-SPACE-012, FMT-SPACE-017, FMT-SPACE-046, FMT-SWITCH-010, FMT-UNSUP-004, FMT-UNSUP-005, FMT-UNSUP-009, FMT-UNSUP-010, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-017, FMT-UNSUP-023, RH5110-003, RH5404-004, SHARED-ATTR-013, SHARED-ATTR-027, SHARED-BODY-001, SHARED-BRACE-002, SHARED-DIAG-010, SHARED-DOC-004, SHARED-EMPTY-004, SHARED-EMPTY-005, SHARED-EMPTY-006, SHARED-EMPTY-007, SHARED-EMPTY-008, SHARED-EMPTY-009, SHARED-EMPTY-010, SHARED-EMPTY-011, SHARED-EMPTY-012, SHARED-GETONLY-003, SHARED-GETONLY-007, SHARED-TRAIL-004 |

This spec covers the phase that rewrites syntax shape before any layout is decided, right after the tabs in whitespace are replaced (FMT-PIPE-001): braces for the unbraced bodies of `if`, `else`, `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, block bodies for expression-bodied functions, expression bodies for simple accessors and get-only members, semicolon declarations for empty types, removal of the semicolon behind a declaration's closing brace (FMT-STRUCT-031), removal of trailing commas, one field per declaration, one attribute per list on declarations (FMT-STRUCT-028), and the merge of attribute lists that name one target (FMT-STRUCT-029). Every rewrite produces equivalent code (FMT-PIPE-003) and is refused for a construct whose comments, directives, or disabled text it could not carry over (FMT-PIPE-002). The RH7101 code fix splits a field by formatting it with its type as context (FMT-PIPE-029), so the field split, laid out by the phases after this one, is also that fix's output.

## Non-goals

- Line breaks, spacing, and indentation of the rewritten code, apart from the separators and the field split's layout that FMT-STRUCT-026 names. The phase only builds the new shape; later phases lay it out (FMT-PIPE-001). Where FMT-BREAK-044 forbids a line break — inside an interpolation of a non-verbatim interpolated string before C# 11 — the brace transform braces no body in such an interpolation that holds a documentation comment, and any other transform that would write one there leaves that construct as written; that requirement states this phase's part and takes precedence over the requirements of this spec.
- Braces for a statement behind a label. A label holds no body: the statement it labels stands behind it as the author wrote it.
- Removing braces. A block the author wrote stays a block, whatever it holds.
- Braces for switch sections — FMT-SWITCH owns them.
- Expression-bodied properties, indexers, accessors, and lambdas. They are never turned into block bodies.
- Trailing commas in object initializers, anonymous object creations, collection expressions, switch expressions, and list patterns.
- Splitting event field declarations or local variable declarations with several declarators.
- A semicolon behind anything other than the closing brace of a type declaration, an enum, an extension block, or a block-scoped namespace: an empty statement behind a block or a local function is a statement of its own, and a declaration without a body keeps its semicolon.
- A blank line between two type declarations. Removing the semicolon between them writes none (FMT-STRUCT-031).
- Which language version applies — FMT-PIPE-008 decides it; this spec only names the version each transform needs.
- Where an attribute list stands — FMT-BREAK owns the placement of every attribute list, and the shape of the attribute lists of accessors, which follows the layout of their accessor list.

## Requirements

### FMT-STRUCT-001 — Unbraced bodies are braced

The formatter MUST wrap the unbraced body of an `if`, `else`, `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement in a block, whatever statement the body is. An `else` whose body is another `if` statement MUST NOT be wrapped, so an `else if` chain stays a chain and each `if` in it is braced on its own. FMT-STRUCT-003 and FMT-BREAK-044 state which bodies stay unbraced, and FMT-PIPE-045 states it for the layout-only mode.

The conditions, each with both sides:

- **The owners.** The statements named are all that hold a body, an `await foreach`, an `await using`, and a `foreach` that deconstructs its element included. The statement behind a label is not a body: `end: ;` stays as it is, while the body of a loop behind a label is braced.
- **Whatever statement the body is.** A `using` directly in a `using`, a `lock` directly in a `lock`, and a `fixed` directly in a `fixed` are bodies like any other and get braces, and so does an empty statement, whose `;` stays inside the block. The one exception is the `if` of an `else if`; an `if` that is the body of a loop, or a loop that is the body of an `else`, is braced.
- **Unbraced.** A body that is a block already stays that block.

Why: An unbraced body invites the classic error of adding a second statement that only looks guarded, behind a loop header as behind an `if`. One rule without exceptions gives every body one shape, and a nested `using`, `lock`, or `fixed` stands inside its owner's braces in the column its nesting gives it. An empty statement keeps its `;`, because the formatter removes no code the author wrote. The `else if` exception keeps the chain flat instead of nesting every further branch one level deeper. The maintainer decided each of these. For the body of an `if` or `else`, the analyzer rule RH5405 reports it when it is on one line, and RH5406 when it spans several lines; RH5407 reports it as well when the other branch of the same `if` statement has braces. The three rules also report a body that a directive keeps the formatter from bracing (FMT-STRUCT-003). No rule reports the missing braces of another statement's body: only the formatter adds them ([P11](../../README.md#the-formatter-may-do-more-than-the-analyzers-p11)).

Example:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            Foo();
        else if (b)
            Bar();
        else
            Baz();
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            Foo();
        }
        else if (b)
        {
            Bar();
        }
        else
        {
            Baz();
        }
    }
}
```

Example — the bodies of the other statements, a nested `using` and a nested `fixed` included:

```csharp
using System.IO;

class C
{
    unsafe void M(bool x, string s, int[] xs)
    {
        while (x)x = false;
        foreach (var c in s) x = false;
        lock (this) x = false;
        using (var m = new MemoryStream()) using (var n = new MemoryStream()) { }
        fixed (int* p = xs) fixed (int* q = xs) { }
        for (;;) x = false;
    }
}
```

```csharp
using System.IO;

class C
{
    unsafe void M(bool x, string s, int[] xs)
    {
        while (x)
        {
            x = false;
        }

        foreach (var c in s)
        {
            x = false;
        }

        lock (this)
        {
            x = false;
        }

        using (var m = new MemoryStream())
        {
            using (var n = new MemoryStream())
            {
            }
        }

        fixed (int* p = xs)
        {
            fixed (int* q = xs)
            {
            }
        }

        for (;;)
        {
            x = false;
        }
    }
}
```

Example — a body that is an `if` with its `else if`, another loop, or an empty statement, and the body of a `do`:

```csharp
class C
{
    void M(bool a, bool b, bool x, bool y, string s)
    {
        while (b) if (x) { } else if (y) { M(a, b, x, y, s); }
        while (a) while (b) x = false;
        while (a) ;
        do x = false; while (x);
        do ; while (x);
    }
}
```

```csharp
class C
{
    void M(bool a, bool b, bool x, bool y, string s)
    {
        while (b)
        {
            if (x)
            {
            }
            else if (y)
            {
                M(a, b, x, y, s);
            }
        }

        while (a)
        {
            while (b)
            {
                x = false;
            }
        }

        while (a)
        {
            ;
        }

        do
        {
            x = false;
        }
        while (x);

        do
        {
            ;
        }
        while (x);
    }
}
```

Example — a loop that is the body of an `else`, and an `if` with an `else` that is the body of a loop:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a) b = a; else while (b) b = false;
        while (a) if (b) b = false; else a = false;
    }
}
```

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            b = a;
        }
        else
        {
            while (b)
            {
                b = false;
            }
        }

        while (a)
        {
            if (b)
            {
                b = false;
            }
            else
            {
                a = false;
            }
        }
    }
}
```

Example — behind a label, the loop's body is braced, and the empty statement that the label itself labels is not a body:

```csharp
class C
{
    void M(bool a)
    {
    W: while (a) a = false;
    D: do a = false; while (a);
    end: ;
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        W: while (a)
        {
            a = false;
        }

        D: do
        {
            a = false;
        }
        while (a);
        end: ;
    }
}
```

### FMT-STRUCT-002 — Comments of a braced body stay with it

When the formatter braces a body under FMT-STRUCT-001, a comment on its own line above the body MUST move inside the new block in front of the statement, and a comment that trailed the statement MUST stay on the statement's line. A comment behind the body's header, on its line, is not the body's and MUST stay there (FMT-BREAK-036). A comment on a line of its own between the body of a `do` and its `while`, or between the body of an `if` and its `else`, leads that keyword and MUST stay in front of it, outside the block. No comment keeps a body unbraced, apart from the documentation comment in an interpolation that FMT-BREAK-044 states. The layout of these comments is kept as FMT-PIPE-013 states.

Why: Both comments describe the statement, so they belong inside the block with it. Dropping them would violate FMT-PIPE-002; leaving the leading one outside would make it describe the brace. A comment behind the header describes the condition, the loop, or the resource, and one above the `while` or the `else` describes what follows it.

Example:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            // leading
            Foo(); // trailing
        else
            Bar(); /* block */
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            // leading
            Foo(); // trailing
        }
        else
        {
            Bar(); /* block */
        }
    }
}
```

Example — the bodies of a `foreach` and of a `do`:

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs) // head
            // leading
            M(xs, a); // trailing
        do
            M(xs, a); /* block */
        // footer
        while (a);
    }
}
```

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs) // head
        {
            // leading
            M(xs, a); // trailing
        }

        do
        {
            M(xs, a); /* block */
        }

        // footer
        while (a);
    }
}
```

Example — a `/** */` comment behind the body of a `do` documents nothing and stays behind the body as an ordinary comment does (FMT-STRUCT-026):

```csharp
class C
{
    void M(bool a)
    {
        do a = false; /** d */ while (a);
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        do
        {
            a = false; /** d */
        }
        while (a);
    }
}
```

### FMT-STRUCT-003 — A body whose braces a directive could break is not braced

The formatter MUST NOT brace a body when at least one of these conditions holds:

- **A directive in front of the body.** A preprocessor directive of any kind stands between the header of the statement that owns the body, or its `else` or `do`, and the body's first token. A directive behind the body does not count here: it leads the token behind the body, such as the `while` of a `do`, and stays behind the new closing brace.
- **A conditional directive in the header.** An `#if`, `#elif`, `#else`, or `#endif` stands in the header of the statement that owns the body, behind the statement's first token, wherever its group starts and ends. The header of a body behind an `else` is the `else` alone, and that of the body of a `do` the `do` alone, so a conditional directive in the condition of the `if`, or in the condition behind the `do`, does not count for these bodies. Any other directive in the header, such as a `#pragma`, does not count.
- **A conditional directive inside the body.** An `#if`, `#elif`, `#else`, or `#endif` stands between two tokens of the body, at any depth, an argument list and the braces of a block, an initializer, or a lambda inside the body included. Any other directive there, such as a `#pragma`, does not count.
- **An `#if` directly behind a body that ends in an `if` without `else`, or in a `try`.** The body ends in such a statement when that statement is the body or lies in it and its last token is the body's last token, whether or not it has braces of its own; a `try` counts whatever clauses it has. The `#if` is directly behind the body when it stands between the body's last token and the next token. An `#elif`, `#else`, or `#endif` there, of a group that starts in front of the body, does not count, and neither does an `#if` nested in such a later branch; an `#if` behind the `#endif` of such a group counts. A body that ends in neither statement is braced, also with an `#if` behind it.
- **A conditional directive in front of a `while` whose body is an empty statement.** The body is the `;` of a `while (…) ;`, and a conditional directive stands directly in front of the `while` keyword, or in the statement that ends directly in front of it: in front of that statement's first token or between two of its tokens. When that statement is itself a `while (…) ;`, the statement in front of it counts in the same way, and so on up to and including the first statement that is not a `while (…) ;`. The `;` of any other owner does not count here, and neither does that of a `while` without such a directive. At a node-level entry point, only the directives in the formatted node count (FMT-PIPE-024).

No condition reads what a group contains, or which of its branches the build compiles. The conditions hold for every body FMT-STRUCT-001 names, and each body is decided on its own: a body inside or around an unbraced one is braced when no condition holds for it. A `#region` or `#endregion` inside the body stands inside a member, so the formatter refuses the input as a whole before it braces anything (FMT-UNSUP-023).

FMT-BREAK-073 and FMT-BREAK-074 decide the lines of an unbraced body of a loop, `using`, `lock`, or `fixed`, and FMT-INDENT-004 decides the column of every unbraced body.

Why: Bracing carries the body's leading trivia across the new brace only from its first comment's line on (FMT-PIPE-013), so a directive there would be dropped or end up on the wrong side of the brace. The other conditions protect the other builds of the file (FMT-PIPE-003, FMT-STRUCT-024): what cannot be formatted safely is not formatted. Adding braces is a service of the formatter, not a duty, so a body whose braces could change or break another build stays unbraced, whatever statement owns it. The formatter reads one build, and a conditional directive marks a place where another one has other code. In the header, that code can end the header earlier, or stand in place of the header's keyword, so the tokens of the body can be the rest of an expression there, which a brace would break. Inside the body, it can move the body's end, so a brace would stand in one branch only, or enclose a statement that stands behind the body there. Behind a body that ends in an `if` or a `try`, it can be an `else`, a `catch`, or a `finally`, which a closing brace would cut off its statement. In front of a `while (…) ;`, it can be a `do` whose footer the `while` is, and a footer takes no body; several nested `do` have their footers one behind the other, so each `while (…) ;` in such a row can be one. Where the group starts in front of the body and goes on behind it, no build holds both the body and the later branch. Whether the other build's code really does any of this is not read, because that needs a parser for that build (`sdd/policy.md`, *Special cases do not grow the source*); a body stays unbraced where braces would do no harm instead. The maintainer decided this principle and the conditions, for every owner.

Example — a directive in front of the body: the first two bodies are not braced, and the body of the `do`, with a directive behind it, is:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
#if DEBUG
            M(a, 1);
#else
            M(a, 2);
#endif

        while (a)
#pragma warning disable CS0618
            a = b > 2;
#pragma warning restore CS0618

        do
            a = b > 5;
#pragma warning disable CS0618
        while (a);
#pragma warning restore CS0618
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
#if DEBUG
            M(a, 1);
#else
            M(a, 2);
#endif

        while (a)
#pragma warning disable CS0618
            a = b > 2;
#pragma warning restore CS0618

        do
        {
            a = b > 5;
        }
#pragma warning disable CS0618
        while (a);
#pragma warning restore CS0618
    }
}
```

Example — a conditional directive inside the body: in an argument list, in front of an `else`, and inside a block. The first three outer bodies are not braced, while the bodies `M(a, 1);` and `M(a, 4);` inside them, next to no such directive, are. The `#pragma` in the last body does not count:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            M(a,
#if !X
              b
#else
              0
#endif
              );

        while (a)
            if (b > 1)
                M(a, 1);
#if !X
            else
#endif
                M(a, 2);

        while (a)
            lock (this)
            {
#if X
                M(a, 3);
#endif
                if (b > 2) M(a, 4);
            }

        while (a)
            lock (this)
            {
#pragma warning disable CS0618
                M(a, 5);
#pragma warning restore CS0618
            }
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            M(a,
#if !X
              b
#else
              0
#endif
              );

        while (a)
            if (b > 1)
            {
                M(a, 1);
            }
#if !X
            else
#endif
                M(a, 2);

        while (a)
            lock (this)
            {
#if X
                M(a, 3);
#endif
                if (b > 2)
                {
                    M(a, 4);
                }
            }

        while (a)
        {
            lock (this)
            {
#pragma warning disable CS0618
                M(a, 5);
#pragma warning restore CS0618
            }
        }
    }
}
```

Example — a conditional directive in the header: the first three bodies are not braced, whether the group ends in the body or in the header. The bodies of the `else` and the `do`, whose headers hold no directive, are braced, and so is the last one, whose header holds only a `#pragma`:

```csharp
class C
{
    void M(bool a, int b)
    {
        while (b > (1
#if !X
            + 1)) M(a,
#else
            + 2)) M(!a,
#endif
            b);

        while (b > (3
#if !X
            + 1
#else
            + 2
#endif
            )) M(a, b);

        if (a
#if X
            && b > 4
#endif
            ) M(a, b);
        else M(!a, b);

        do M(a, b); while (a
#if X
            && b > 5
#endif
            );

        while (a
#pragma warning disable CS0618
            && b > 6
#pragma warning restore CS0618
            ) M(a, b);
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        while (b > (1
#if !X
                    + 1))
            M(a,
#else
            + 2)) M(!a,
#endif
              b);

        while (b > (3
#if !X
                    + 1
#else
            + 2
#endif
            ))
            M(a, b);

        if (a
#if X
            && b > 4
#endif
            ) M(a, b);
        else
        {
            M(!a, b);
        }

        do
        {
            M(a, b);
        }
        while (a
#if X
            && b > 5
#endif
            );

        while (a
#pragma warning disable CS0618
               && b > 6
#pragma warning restore CS0618
            )
        {
            M(a, b);
        }
    }
}
```

Example — with `X`, the `)` behind the `#endif` ends the call of `Log`, and the `;` its statement, so braces around the `;` would leave the call without one:

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    bool Log(int a)
    {
        return a > 0;
    }

    void M(int a)
    {
        while (Next()
#if X
            ) Log(a
#endif
            );
    }
}
```

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    bool Log(int a)
    {
        return a > 0;
    }

    void M(int a)
    {
        while (Next()
#if X
            ) Log(a
#endif
            )
            ;
    }
}
```

Example — an `#if` directly behind a body that ends in an `if` without `else`, or in a `try`: that body is not braced, whatever the group contains, and the body of the inner `if`, which ends in neither, is:

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs)
            if (x > 0)
                M(xs, a);
#if X
            else
                a = false;
#endif

        if (a)
            if (xs.Length > 1)
                M(xs, a);
#if !X
        a = false;
#endif

        while (a)
            try
            {
                M(xs, a);
            }
            catch (System.IO.IOException)
            {
            }
#if X
            finally
            {
                a = false;
            }
#endif
    }
}
```

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs)
            if (x > 0)
            {
                M(xs, a);
            }
#if X
            else
                a = false;
#endif

        if (a)
            if (xs.Length > 1)
            {
                M(xs, a);
            }
#if !X

        a = false;
#endif

        while (a)
            try
            {
                M(xs, a);
            }
            catch (System.IO.IOException)
            {
            }
#if X
            finally
            {
                a = false;
            }
#endif
    }
}
```

Example — the other side: an `#if` behind bodies that end in neither statement, an `if` with an `else` included:

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs)
            M(xs, a);
#if X
        a = false;
#endif

        while (a)
            if (xs.Length > 1)
                M(xs, a);
            else
                a = false;
#if X
        M(xs, a);
#endif
    }
}
```

```csharp
class C
{
    void M(int[] xs, bool a)
    {
        foreach (var x in xs)
        {
            M(xs, a);
        }
#if X
        a = false;
#endif

        while (a)
        {
            if (xs.Length > 1)
            {
                M(xs, a);
            }
            else
            {
                a = false;
            }
        }
#if X
        M(xs, a);
#endif
    }
}
```

Example — a group that starts in front of the first loop: its `#else` behind the body does not count, so the body is braced. Behind the second loop, a further group starts behind the `#endif`, so the body is not braced:

```csharp
class C
{
    void M(bool a, int[] xs)
    {
#if !X
        foreach (var x in xs)
            if (x > 0)
                M(a, xs);
#else
        M(a, xs);
#endif

        a = xs.Length > 0;

#if !X
        while (a)
            if (xs.Length > 1)
                M(a, xs);
#endif
#if Y
            else
                a = false;
#endif
    }
}
```

```csharp
class C
{
    void M(bool a, int[] xs)
    {
#if !X
        foreach (var x in xs)
        {
            if (x > 0)
            {
                M(a, xs);
            }
        }
#else
        M(a, xs);
#endif

        a = xs.Length > 0;

#if !X
        while (a)
            if (xs.Length > 1)
            {
                M(a, xs);
            }
#endif
#if Y
            else
                a = false;
#endif
    }
}
```

Example — a `while (…) ;` behind a statement with a conditional directive in front of it: with `X`, the `while` is the footer of the `do`, so its `;` is not braced. The `;` of the `for` behind a directive, and that of the last `while`, with no directive in front of it, are braced:

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    void M()
    {
#if X
        do
#endif
            Next();
        while (Next());

#if X
        Next();
#endif
        for (; Next();) ;
        Next();
        while (Next()) ;
    }
}
```

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    void M()
    {
#if X
        do
#endif
        Next();

        while (Next())
            ;

#if X
        Next();
#endif
        for (; Next();)
        {
            ;
        }

        Next();

        while (Next())
        {
            ;
        }
    }
}
```

Example — two `while (…) ;` in a row: with `X`, both are footers of the nested `do`, so neither `;` is braced. The last two, behind a statement without a directive, are braced:

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    void Step()
    {
    }

    void M()
    {
#if X
        do
            do
#endif
                Step();
        while (Next());
        while (Next());

        Step();
        while (Next()) ;
        while (Next()) ;
    }
}
```

```csharp
class C
{
    bool Next()
    {
        return false;
    }

    void Step()
    {
    }

    void M()
    {
#if X
        do
            do
#endif
        Step();

        while (Next())
            ;

        while (Next())
            ;

        Step();

        while (Next())
        {
            ;
        }

        while (Next())
        {
            ;
        }
    }
}
```

### FMT-STRUCT-004 — Expression-bodied methods and local functions get a block body

The formatter MUST convert an expression-bodied method or local function to a block body with a single statement:

- an expression statement when the return type is `void`, or when the function is `async` and returns the non-generic `Task` or `ValueTask`, with or without a nullable annotation (`Task?`);
- a `throw` statement when the expression is a throw expression;
- a `return` statement otherwise, including `async` functions that return `Task<T>` or `ValueTask<T>`, with or without a nullable annotation, and non-`async` functions that return `Task`.

An `async` function whose return type is neither `void` nor written as `Task`, `ValueTask`, `Task<…>`, or `ValueTask<…>` keeps its expression body instead (FMT-STRUCT-025), and so does a local function where FMT-PIPE-045 adds no braces. This applies under every language version.

Why: The house style uses expression bodies only for properties, indexers, and accessors; the analyzer rules RH3202 and RH3208 report expression-bodied methods and local functions. The statement form follows what the expression means in the function: an `async Task` body awaits and returns nothing, while a non-`async` `Task` method returns the task it computes. `return throw …;` does not compile, so a throw expression always becomes a `throw` statement.

Example:

```csharp
using System;
using System.Threading.Tasks;

class C
{
    void Run() => Console.WriteLine();

    int Get() => 42;

    async Task RunAsync() => await Task.Delay(1);

    async Task<int> GetAsync() => await Task.FromResult(1);

    Task Start() => Task.CompletedTask;

    int Fail() => throw new InvalidOperationException();
}
```

```csharp
using System;
using System.Threading.Tasks;

class C
{
    void Run()
    {
        Console.WriteLine();
    }

    int Get()
    {
        return 42;
    }

    async Task RunAsync()
    {
        await Task.Delay(1);
    }

    async Task<int> GetAsync()
    {
        return await Task.FromResult(1);
    }

    Task Start()
    {
        return Task.CompletedTask;
    }

    int Fail()
    {
        throw new InvalidOperationException();
    }
}
```

### FMT-STRUCT-005 — Expression-bodied constructors, finalizers, and operators get a block body

The formatter MUST convert expression-bodied constructors, finalizers, operators, and conversion operators to a block body with a single statement. Constructors and finalizers MUST use an expression statement, conversion operators a `return` statement, and operators the statement form FMT-STRUCT-004 gives their return type — so a `void` compound-assignment operator uses an expression statement. A throw expression MUST become a `throw` statement in every case.

Why: The same style decision as FMT-STRUCT-004, reported by the analyzer rules RH3203, RH3205, RH3206, and RH3207. Constructors and finalizers produce no value; a conversion always does.

Example:

```csharp
class C
{
    private int _value;

    C(int value) => _value = value;

    ~C() => Release();

    public static explicit operator int(C c) => c._value;

    public void operator +=(int value) => _value += value;
}
```

```csharp
class C
{
    private int _value;

    C(int value)
    {
        _value = value;
    }

    ~C()
    {
        Release();
    }

    public static explicit operator int(C c)
    {
        return c._value;
    }

    public void operator +=(int value)
    {
        _value += value;
    }
}
```

### FMT-STRUCT-006 — The converted body keeps the expression's trivia

When the formatter converts an expression body under FMT-STRUCT-004 or FMT-STRUCT-005, an expression written on a later line than the arrow MUST join the created `return` keyword, also when blank lines stand between the arrow and the expression, a comment in the trailing trivia of the removed semicolon MUST follow the created closing brace, outside the block, as it followed the semicolon, and a directive or disabled text in front of the semicolon MUST travel into the created statement, in front of its `;` (FMT-STRUCT-007). The trailing trivia moves as a whole (FMT-STRUCT-026), so this holds for every comment in it and for every member the two requirements convert. The conversion does not carry a comment in the leading trivia of the token behind the semicolon: one on a line of its own below the member stays above the next member. The parser puts a documentation comment behind the semicolon into that leading trivia as well, so the documentation phase places it: a comment that documents the member behind it starts a new line (FMT-DOC-001), and one that documents nothing, such as one in front of the `}` of the type, stays behind the code in front of it, which is then the created closing brace (FMT-DOC-003). A member that keeps its expression body, such as a property, keeps the comment behind its semicolon. The layout of the comments the converted body carries is kept as FMT-PIPE-013 states. A comment, a directive, or disabled text between the token in front of the arrow and the arrow, or between the arrow and the expression, is a shape the formatter refuses as a whole (FMT-UNSUP-013, FMT-UNSUP-012), and so is a comment between the expression and the semicolon (FMT-UNSUP-017), so the conversion never meets one: the arrow it removes carries whitespace and line breaks at most, and the gap in front of the semicolon, which becomes the `;` of the created statement, carries no comment. A directive or disabled text between the expression and the semicolon travels inside the created statement, as FMT-STRUCT-007 states.

Why: The arrow and the semicolon disappear, so whatever trivia they carried needs a new owner. The line break after the arrow is layout only and has no meaning inside a `return` statement, and a blank line there separates nothing, so the join does not depend on it — the line-break phase joins every `return` and its value across line breaks and blank lines alike (FMT-BREAK-041); for a body converted to an expression statement the blank line disappears as well. A comment does carry meaning, and FMT-PIPE-002 forbids losing it. A comment behind the semicolon stands behind the whole member, not behind a statement, so it stands behind the whole member in the output as well, where the closing brace is the member's last token. A comment in front of the arrow or behind it had no single owner: the new opening brace, the line in front of the created statement, and the place behind `return` each needed a case of their own, and a comment on the arrow's line ended up directly in front of the brace, so the formatter refuses both places instead (FMT-UNSUP-012, FMT-UNSUP-013). A comment in front of the semicolon would stand in front of the `;` of the created statement, where the formatter refuses a comment (FMT-UNSUP-017), so the formatter refuses it in front of the semicolon of every expression body it converts as well; a directive there stays supported in a statement, so it travels with the semicolon (FMT-STRUCT-007). A comment that describes the body belongs above the member.

Example:

```csharp
class C
{
    int Get() => 42;

    int Other() =>
        Compute(1, 2);

    int Third() =>

        3;
}
```

```csharp
class C
{
    int Get()
    {
        return 42;
    }

    int Other()
    {
        return Compute(1, 2);
    }

    int Third()
    {
        return 3;
    }
}
```

Example — the comments behind the semicolon of `Get`, `Run`, and `Sum` follow the created closing brace; `// about Last` leads the next member and stays above it, and `P` keeps its expression body and the comment behind it:

```csharp
class C
{
    int Get() => 42; // why

    void Run() => Sum(1,
                      2); /* a */ // b

    int Sum(int a, int b) => a + b; /* c */ int _x;

    int P => _x; // p

    int Next() => 1;
    // about Last
    int Last() => 2;
}
```

```csharp
class C
{
    int Get()
    {
        return 42;
    } // why

    void Run()
    {
        Sum(1,
            2);
    } /* a */ // b

    int Sum(int a, int b)
    {
        return a + b;
    } /* c */

    int _x;

    int P => _x; // p

    int Next()
    {
        return 1;
    }

    // about Last
    int Last()
    {
        return 2;
    }
}
```

Example — a documentation comment behind the semicolon: the first one documents `Last` and moves onto a new line above it, the second one documents nothing and stays behind the code:

```csharp
class C
{
    int First() => 1; /** about Last */
    int Last() => 2; /** stray */
}
```

```csharp
class C
{
    int First()
    {
        return 1;
    }

    /** about Last */
    int Last()
    {
        return 2;
    } /** stray */
}
```

### FMT-STRUCT-007 — Directives that cannot survive keep the expression body

The formatter MUST keep the expression body of a member covered by FMT-STRUCT-004 or FMT-STRUCT-005 when a conditional directive in the span from the arrow to the semicolon has its partner outside that span, or when a `#region` or `#endregion` lies in that span. A balanced conditional group, or another directive between the expression and the semicolon, MUST NOT block the conversion; it travels inside the created statement. A directive or disabled text in front of the arrow or between the arrow and the expression is a shape the formatter refuses as a whole (FMT-UNSUP-013, FMT-UNSUP-012), so the conversion never meets one. A `#region` or `#endregion` in the span from the arrow to the semicolon stands behind the member's first token, inside the member, so the formatter refuses the input as a whole before it converts anything (FMT-UNSUP-023): the formatter never meets the region clause, which stays because the analyzer rules decide by it (SHARED-BODY-001).

Why: Splitting a conditional group orphans the half that stays behind, and a region cannot keep both endpoints in place while the span is rebuilt. The decision is `ExpressionBodyRewriteUtilities.BlocksRewrite` in `Reihitsu.Core`, which the analyzer rules of FMT-STRUCT-004 and FMT-STRUCT-005 consult too, so an analyzer never reports a member whose fix would be refused; it also holds the case of a directive between the arrow and the expression, and of a `#region` or `#endregion` in the arrow's leading trivia, which those rules do not report (SHARED-BODY-001), although the formatter refuses the input before it converts anything; the same holds for a region directive anywhere in the span, which the formatter refuses as one inside a member (FMT-UNSUP-023), and for which the analyzer rules still decide by this predicate, so they do not report a member whose region the conversion would split.

Example — a balanced group between the expression and the semicolon does not block the conversion:

```csharp
class C
{
    int Get() => 42
#if DEBUG
        + 1
#endif
        ;
}
```

```csharp
class C
{
    int Get()
    {
        return 42
#if DEBUG
        + 1
#endif
            ;
    }
}
```

### FMT-STRUCT-008 — Other expression bodies are kept

The formatter MUST NOT convert expression-bodied properties, indexers, accessors, or lambdas to block bodies.

Why: For these members the expression body is the canonical form — FMT-STRUCT-009 and FMT-STRUCT-012 produce it. A lambda body is part of an expression, not a member body, and is out of the phase's reach.

Example:

```csharp
using System;

class C
{
    int P => 1;

    int this[int i] => i;

    Func<int> F = () => 1;
}
```

is left unchanged.

### FMT-STRUCT-009 — Single-statement accessors get an expression body

From C# 7 on, the formatter MUST convert a block-bodied `get`, `set`, or `init` accessor whose block holds exactly one statement to an expression-bodied accessor when the statement has an expression form: for a getter, a `return` with a value or a `throw` with an operand; for a setter or initializer, an expression statement or a `throw` with an operand. A `throw` statement MUST become a throw expression. Below C# 7 the accessor MUST keep its block.

Why: A one-line accessor reads best as one line. Expression-bodied accessors and throw expressions only exist from C# 7 on, so older projects keep the block (FMT-PIPE-008).

Example:

```csharp
using System;

class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value;
        }
        set
        {
            _value = value;
        }
    }

    int Init
    {
        get
        {
            return _value;
        }
        init
        {
            throw new NotSupportedException();
        }
    }
}
```

```csharp
using System;

class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value;
    }

    int Init
    {
        get => _value;
        init => throw new NotSupportedException();
    }
}
```

The property `Value` above is left unchanged under C# 6.

### FMT-STRUCT-010 — Accessors without an expression form keep their block

The formatter MUST keep the block of an accessor that holds more than one statement, no statement, a statement with attributes, or a statement without an expression form for that accessor kind — such as a rethrow without an operand, a `return` in a setter, `yield return`, a declaration, or a compound statement. Event `add` and `remove` accessors MUST keep their blocks.

Why: An expression body can only hold what an expression can express; any other statement would change meaning or not compile. Event accessors are outside the style rule.

Example:

```csharp
using System;

class C
{
    int Value
    {
        get
        {
            throw;
        }
        set
        {
            return;
        }
    }

    event EventHandler Changed
    {
        add
        {
            _handler += value;
        }
        remove
        {
            _handler -= value;
        }
    }
}
```

is left unchanged.

### FMT-STRUCT-011 — A throw operand keeps its meaning

When a `throw` statement becomes a throw expression under FMT-STRUCT-009 or FMT-STRUCT-012, the formatter MUST wrap its operand in parentheses when the operand's top-level node is a conditional, assignment, lambda, or query expression, and MUST leave every other operand bare.

Why: A throw expression parses its operand only down to the null-coalescing level. A bare conditional or assignment would bind the throw expression inside it and not compile, a bare lambda would not parse, and a bare query draws a precedence warning. Tighter operands, including `??`, re-parse unchanged and need no pair.

Example:

```csharp
class C
{
    int Value
    {
        get
        {
            throw _flag ? new A() : new B();
        }
        set
        {
            throw _a ?? _b;
        }
    }
}
```

```csharp
class C
{
    int Value
    {
        get => throw (_flag ? new A() : new B());
        set => throw _a ?? _b;
    }
}
```

### FMT-STRUCT-012 — Comments decide whether an accessor block can go

The formatter MUST keep an accessor's block when a comment, directive, or disabled text lies in trivia the conversion would delete or join onto the accessor's line: after the accessor keyword, on either side of the opening brace, before the statement, after `return`, before the returned expression, before the statement's semicolon, or before the closing brace. A comment that trailed the statement's semicolon or the closing brace MUST follow the new semicolon instead, with the line break FMT-UNSUP-005 asks for between a comment that spans several lines and code behind the removed closing brace; when both carry a comment, the block MUST be kept. A single-line comment that trails the returned expression before the semicolon MUST also keep the block. A comment, a directive, or disabled text after `return` or before the returned expression — both in the gap behind `return` — and a comment before the statement's semicolon, the single-line comment that trails the returned expression included, are shapes the formatter refuses as a whole before it converts anything (FMT-UNSUP-017): behind `return` the phase meets none of them, and before the statement's semicolon only a directive or disabled text. The clauses for what the phase never meets in these places stay, because the get-only member rules decide by the same predicate which getter blocks this requirement keeps (SHARED-GETONLY-003, SHARED-GETONLY-007).

Why: The deleted tokens leave no place for a comment between them; moving it would change what it describes, and a single-line comment in front of the new semicolon would comment the semicolon out. A trailing comment describes the whole accessor and can follow it, but two of them cannot share one line end without reordering the author's lines.

Example:

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            // cached
            return _value;
        }
        set
        {
            _value = value; // store
        }
    }
}
```

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            // cached
            return _value;
        }
        set => _value = value; // store
    }
}
```

With a comment behind both the statement and the closing brace, the block is kept:

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value; // a
        } // b
        set
        {
            _value = value;
        }
    }
}
```

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value; // a
        } // b
        set => _value = value;
    }
}
```

When a comment that spans several lines trails the statement or the closing brace and code stands behind the removed brace, a line break stands between the comment and that code (FMT-UNSUP-005), so the code starts the next line; the get-only property is converted by the same rule (FMT-STRUCT-015):

```csharp
class C
{
    private int _value;

    int Value
    {
        get { return _value; }
        set { _value = value; /* stored
            as given */
        } }

    int Count { get { return _value; /* read
        only */
    } } int Size => 1;
}
```

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value;
        set => _value = value; /* stored
            as given */
    }

    int Count => _value; /* read
        only */

    int Size => 1;
}
```

### FMT-STRUCT-013 — Directives that cannot survive keep the accessor block

The formatter MUST keep an accessor's block when a conditional directive inside the block has its partner outside it, or when a `#region` or `#endregion` lies anywhere in the block. A balanced conditional group wholly inside the expression MUST NOT block the conversion. A region directive in an accessor's block stands inside the property or indexer, behind its first token, so the formatter refuses the input as a whole before it converts anything (FMT-UNSUP-023): the formatter never meets the region clause, which stays because the get-only member rules decide by the same predicate which getter blocks this requirement keeps (SHARED-GETONLY-007).

Why: These are the hazards of FMT-STRUCT-007 in the opposite direction. Removing the braces would orphan half of a conditional group, and a region cannot keep both endpoints in place while the accessor is rebuilt. The formatter refuses a region inside a member before this phase runs, but the decision is shared with the get-only member rules, which analyze the code without that refusal; stating the region clause here keeps their report and the formatter's conversion one decision.

Example:

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value;
#if DEBUG
        }
#else
        }
#endif
        set
        {
            _value = value;
        }
    }
}
```

```csharp
class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value;
#if DEBUG
        }
#else
        }
#endif
        set => _value = value;
    }
}
```

### FMT-STRUCT-014 — Get-only properties and indexers become expression-bodied members

From C# 6 on, the formatter MUST convert a property or indexer whose accessor list holds a single getter — block-bodied under the rules of FMT-STRUCT-009 to FMT-STRUCT-013, or already expression-bodied — to an expression-bodied member. A getter that throws MUST only be converted from C# 7 on. Below C# 6 the accessor list MUST be kept.

Why: `int P => x;` is the shortest equivalent of a get-only property. Expression-bodied properties and indexers need C# 6 and throw expressions need C# 7 (FMT-PIPE-008). The block-bodied getter is converted with exactly the rules of the accessor-level transform, so the member-level transform does not depend on it and still applies under C# 6, where FMT-STRUCT-009 does not.

Example:

```csharp
using System;

class C
{
    private int _value;

    int Value
    {
        get
        {
            return _value;
        }
    }

    int this[int index]
    {
        get
        {
            return index;
        }
    }

    int Fail
    {
        get
        {
            throw new NotSupportedException();
        }
    }
}
```

```csharp
using System;

class C
{
    private int _value;

    int Value => _value;

    int this[int index] => index;

    int Fail => throw new NotSupportedException();
}
```

Under C# 6, `Value` and the indexer are converted the same way and `Fail` keeps its accessor list unchanged.

### FMT-STRUCT-015 — Get-only members that keep their accessor list

The formatter MUST keep the accessor list of a property or indexer when the getter is an auto-accessor, carries an attribute or a modifier, cannot be converted under FMT-STRUCT-009 to FMT-STRUCT-013, or when the property has an initializer. It MUST also keep it when a comment, directive, or disabled text lies in trivia the conversion would delete or join onto the signature's line — after the signature, around the braces, or in front of `get` — when a directive or disabled text stands before the getter's semicolon, or when a directive in the accessor list would be split as in FMT-STRUCT-013. A comment, directive, or disabled text between `get` and the arrow of an expression-bodied getter, or behind the arrow, in front of its expression, is a shape the formatter refuses as a whole (FMT-UNSUP-013, FMT-UNSUP-012), and so is a comment before the getter's semicolon — the `;` of an accessor's expression body or of the `return` or `throw` statement of a getter block — on the expression's line or on a line of its own (FMT-UNSUP-017). A comment trailing the getter's semicolon or the closing brace MUST follow the member's new semicolon, with the line break of FMT-UNSUP-005 as in FMT-STRUCT-012; when both carry a comment, the accessor list MUST be kept.

Why: An attribute on the getter would change its target on the member, and a modifier such as `readonly` would be lost. An auto-accessor has no expression to lift. The comment rules are those of FMT-STRUCT-012, applied to the accessor list.

Example:

```csharp
class C
{
    private int _value;

    int Auto { get; }

    int Attributed
    {
        [Obsolete]
        get => _value;
    }

    int Modified
    {
        readonly get => _value;
    }

    int Commented // note
    {
        get => _value;
    }
}
```

is left unchanged, while a trailing comment follows the member's semicolon unless the closing brace carries one too:

```csharp
class C
{
    private int _value;

    int Value
    {
        get => _value; // a
    }

    int Other
    {
        get => _value; // a
    } // b
}
```

```csharp
class C
{
    private int _value;

    int Value => _value; // a

    int Other
    {
        get => _value; // a
    } // b
}
```

### FMT-STRUCT-016 — Node-level formatting keeps accessor shapes

The formatter MUST apply FMT-STRUCT-009 to FMT-STRUCT-015 only through the document- and tree-level entry points, as FMT-PIPE-011 requires. Every other requirement of this spec MUST apply through every entry point.

Why: Accessor and get-only member shapes are a separate decision a code fix did not ask for (FMT-PIPE-011). The other transforms only canonicalize the construct the fix is already rewriting.

### FMT-STRUCT-017 — Empty types use a semicolon declaration

The formatter MUST replace the empty brace body of a class, struct, or interface with a semicolon from C# 12 on, of a record class from C# 9 on, of a record struct from C# 10 on, and of a union declaration from C# 15 on, also when a semicolon follows the closing brace. Such a semicolon is removed by FMT-STRUCT-031, and the declaration MUST be converted as the same declaration written without it, so it ends with exactly one semicolon; a comment that followed the removed semicolon on its line MUST follow the new semicolon. Where FMT-STRUCT-031 keeps the semicolon, or disabled text lies behind the closing brace, FMT-STRUCT-018 keeps the braces. An empty enum MUST keep its braces.

Why: `class C;` says "no members" without two lines of braces; the analyzer rules RH5412 to RH5416 and RH5418 report the braced form. Each kind is gated by the version that allows its semicolon form (FMT-PIPE-008); an enum has no such form. A semicolon behind the closing brace leaves the body in place — the compiler accepts it as the declaration's end — and behind the new semicolon it would be a second one, which does not compile. A union declaration has a semicolon form from the version that introduces it, C# 15, and its case-type list already says what the type holds, so an empty body adds nothing to it either.

Example:

```csharp
class Empty
{
}

struct EmptyStruct
{
}

interface IEmpty
{
}

record EmptyRecord(int Value)
{
}

record struct EmptyRecordStruct
{
}

enum E
{
}
```

```csharp
class Empty;

struct EmptyStruct;

interface IEmpty;

record EmptyRecord(int Value);

record struct EmptyRecordStruct;

enum E
{
}
```

Under C# 11, only the two records are converted.

Example — a union declaration:

```csharp
union U(int, string)
{
}

union V<T>(T, string) where T : class { }
```

```csharp
union U(int, string);

union V<T>(T, string)
    where T : class;
```

FMT-STRUCT-018 keeps the braces of a union whose empty body holds a comment or a directive, as it keeps a class's.

Example — a semicolon behind the closing brace:

```csharp
class A
{
};

class B { };

class C
{
}
;

class D
{
}; // note
```

```csharp
class A;

class B;

class C;

class D; // note
```

### FMT-STRUCT-018 — An empty body with trivia keeps its braces

The formatter MUST keep the braces of an empty type declaration when anything other than whitespace and line breaks lies after the declaration header, before or after the opening brace, or before the closing brace. It MUST also keep them where a semicolon stays behind the closing brace or another build configuration can read one there:

- **A kept semicolon.** FMT-STRUCT-031 keeps the semicolon that follows the closing brace, in either of the two cases it names.
- **Disabled text behind the brace.** Disabled text lies between the closing brace and the next token that stays: in the brace's trailing trivia, in the leading trivia of that token, or in the trivia of a semicolon between them that FMT-STRUCT-031 removes. The next token that stays is the token behind the closing brace, or, where that token is a semicolon FMT-STRUCT-031 removes, the token behind that semicolon.
- **Outside the formatted node.** At the node-level entry points that see the document — `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` —, both cases MUST also be read where the semicolon, the next token that stays, or the disabled text lies outside the formatted node, as it does when the formatted node is the empty type itself. The braces stay in their result wherever whole-document formatting keeps them. `FormatNode` reads nothing behind the node it formats (FMT-PIPE-012): there, what follows the node's last token is decided as at the end of a file (FMT-PIPE-024).

Anything else behind the closing brace — a comment or a directive, also between the brace and a semicolon that follows it — MUST NOT keep the braces, apart from the semicolon that FMT-STRUCT-031 (*Inside the formatted node*) keeps where a code fix formats the declaration itself: everywhere else FMT-STRUCT-031 removes that semicolon, and FMT-STRUCT-017 converts the declaration as it converts it without the semicolon.

Why: The braces are the only place such a comment or directive can stay; removing them would delete it. Behind a semicolon declaration, a semicolon that stays behind the closing brace, or that another build reads there — the semicolon FMT-STRUCT-031 keeps, or one in disabled text — would be a second one, and the build that reads it would no longer compile (FMT-PIPE-003). The formatter neither evaluates conditions nor reads disabled text, so any disabled text behind the closing brace keeps the braces, also where another build compiles a declaration there rather than a semicolon; an empty type followed by disabled text is rare, and it stays as written (`sdd/policy.md`, *Special cases do not grow the source*). A comment or a directive behind the closing brace is not inside the declaration: once the semicolon is gone it stands behind the declaration's end, where it stays when the braces become a semicolon, as behind an empty type written without the semicolon. The maintainer decided that the semicolon goes and the type is converted there too. The analyzer code fixes keep the braces in the same places, and they convert such a declaration too, leaving what lies between the closing brace and the semicolon behind it as written (SHARED-EMPTY-006), except where that gap holds a documentation comment, disabled text, a conditional directive of a group that reaches beyond it (SHARED-EMPTY-007, SHARED-EMPTY-008), or a region directive (SHARED-EMPTY-010), where removing the semicolon would put the containing declaration's closing brace at the start of a line (SHARED-EMPTY-009), where the line where the declaration's chain starts does not begin with a member and removing the semicolon would put what stands behind it at the start of a line (SHARED-EMPTY-011), or where a documentation comment stands behind the semicolon on its line (SHARED-EMPTY-012). A code fix that formats the empty type itself through the formatter, such as the RH5404 fix, formats a node whose next token lies behind it in the document; reading that token there gives the fix the result whole-document formatting gives, and the fix still corrects what it was offered for. The maintainer decided that such a fix keeps the braces rather than being withheld. `FormatNode` has no document to read: its caller inserts the result where it decides, so the code behind the node in the tree it came from says nothing about the result's surroundings (FMT-PIPE-012), and none of the repository's code fixes formats an empty type through it.

Example:

```csharp
class Commented // note
{
}

class Inside
{
    // reserved
}

class Directive
{
#if DEBUG
#endif
}
```

is left unchanged.

Example — a comment between the closing brace and a semicolon does not keep the braces:

```csharp
class Behind
{
} /* note */;
```

```csharp
class Behind; /* note */
```

Example — parsed without a symbol `X`, another build can read a semicolon behind the closing brace, and the braces stay: `A`, `B`, `E`, and `H` keep the semicolon FMT-STRUCT-031 keeps, and disabled text behind the brace of `C` holds a semicolon that the build defining `X` reads there:

```csharp
class A
{
}
#if X
;
#else
;
#endif

class B
{
}
#if X
class D
#endif
;

#if X
class F
#else
class E
{
}
#endif
;

class G
{
#if X
    int _x = 1
#else
    class H
    {
    }
#endif
    ;
}

class C
{
}
#if X
;
#endif
```

is left unchanged.

Example — parsed without a symbol `X`, a conditional group between the attribute lists, inside the declaration, keeps the semicolon (FMT-STRUCT-031, *Another build*), so the braces stay, although nothing in the body would keep them:

```csharp
[System.Obsolete]
#if !X
[System.Serializable]
#endif
class E
{
}
;
```

is left unchanged.

Example — the next token that stays, parsed without a symbol `X`. FMT-STRUCT-031 removes both semicolons in the groups of `#if !X`. No disabled text lies between `A`'s brace and `class B`, so `A` is converted, while the disabled text of `#if X` behind `B`'s removed semicolon keeps `B`'s braces:

```csharp
class A
{
}
#if !X
;
#endif

class B
{
}
#if !X
;
#endif
#if X
;
#endif
```

```csharp
class A;

#if !X
#endif

class B
{
}
#if !X
#endif
#if X
;
#endif
```

Example — `FormatNodeInDocumentAsync` with the empty type `C` as target, parsed without a symbol `X`. The disabled text behind the closing brace lies outside the formatted node and keeps the braces:

```csharp
class C<T> where T : class
{
}
#if X
;
#endif
```

```csharp
class C<T>
    where T : class
{
}
#if X
;
#endif
```

`FormatNode` with the same class, attached to the same document, returns `class C<T>⏎    where T : class;`: it does not read the disabled text behind the node, and its caller decides what follows the node (FMT-PIPE-012).

### FMT-STRUCT-019 — Enums have no trailing comma

The formatter MUST remove the comma after the last member of an enum and keep the comma's trivia, such as a trailing comment, on the last member. The comma's trivia is its leading and its trailing trivia: a comment written on the last member's line in front of the comma stays behind the last member whichever token's trivia carries it — the last member's trailing trivia, as for `/* c */`, or the comma's leading trivia, as for `/** c */`, because the parser puts no documentation comment into trailing trivia. It MUST keep the comma when a conditional directive lies between it and the closing brace. This holds for every kind of conditional directive, also where the only ones in that gap are `#elif`, `#else`, and `#endif` and the trailing-comma code fix removes the comma (SHARED-TRAIL-004): the formatter keeps it there, so formatting does not clear that diagnostic, and neither does a code fix that formats a node holding the list through the formatter.

Why: The analyzer rule RH5409 reports the trailing comma; without it, the last member reads as the end of the list. A conditional directive in that gap means a different member may be last in another configuration, where the comma is still needed. The formatter keeps the comma in front of every conditional directive by the maintainer's decision, also where the trailing-comma fix shows from the kinds of the directives that no build needs it. SHARED-DIAG-010 does not cover the trailing-comma rules: their fix removes the comma from the text itself and does not lay the code out as the formatter does, so the rules report a comma that the formatter keeps, and their fix removes it.

Example:

```csharp
enum Color
{
    Red,
    Green,
}

enum Size
{
    Small,
    Large, // largest
}

enum Mode
{
    A,
#if DEBUG
    B,
#endif
}

enum Level
{
    Low,
#if DEBUG
    Trace,
#else
    High,
#endif
}
```

```csharp
enum Color
{
    Red,
    Green
}

enum Size
{
    Small,
    Large // largest
}

enum Mode
{
    A,
#if DEBUG
    B,
#endif
}

enum Level
{
    Low,
#if DEBUG
    Trace,
#else
    High,
#endif
}
```

In a build that does not define `DEBUG`, the comma behind `A` in `Mode` stands in front of an `#if` and the comma behind `High` in `Level` in front of an `#endif`; the formatter keeps both, although the RH5409 code fix removes the one behind `High` (SHARED-TRAIL-004).

Example — `/** largest */` is the comma's leading trivia and `/* largest */` the last member's trailing trivia; both stay behind the last member:

```csharp
enum Size
{
    Small,
    Large /** largest */,
}

enum Mode
{
    A,
    B /* last */,
}
```

```csharp
enum Size
{
    Small,
    Large /** largest */
}

enum Mode
{
    A,
    B /* last */
}
```

### FMT-STRUCT-020 — Array and collection initializers have no trailing comma

The formatter MUST remove the comma after the last element of an array initializer or a collection initializer under the same trivia and directive rules as FMT-STRUCT-019. Object initializers, anonymous object creations, and collection expressions MUST keep their trailing comma.

Why: The analyzer rules RH5410 and RH5411 report these two initializer kinds only; the other comma-separated lists are not part of the style rule.

Example:

```csharp
using System.Collections.Generic;

class C
{
    int[] _numbers = new[] { 1, 2, 3, };

    List<int> _list = new List<int>
                      {
                          1,
                          2,
                      };

    Point _point = new Point
                   {
                       X = 1,
                       Y = 2,
                   };

    int[] _expression = [1, 2, 3,];
}
```

```csharp
using System.Collections.Generic;

class C
{
    int[] _numbers = new[] { 1, 2, 3 };
    List<int> _list = new List<int>
                      {
                          1,
                          2
                      };
    Point _point = new Point
                   {
                       X = 1,
                       Y = 2,
                   };
    int[] _expression = [1, 2, 3,];
}
```

### FMT-STRUCT-021 — One field per declaration

The formatter MUST split a field declaration with several declarators in a class, struct, record, interface, or union declaration into one field declaration per declarator, in source order, each repeating the original attributes, modifiers, and type, and each keeping its own initializer. Event field declarations and local variable declarations MUST NOT be split.

Every field MUST repeat the attributes, modifiers, and type together with the whitespace and line breaks the author wrote between them and behind the type, the first field and every later field alike: a line break behind the type, between two modifiers, or between the last modifier and the type stands in every field the split creates. What a field repeats is only this head. A later field does not repeat the trivia that belongs to a token in front of its declarator other than the head — the declaration's leading trivia, which stays on the first field (FMT-STRUCT-022), and the trivia of the `,` in front of the declarator, which the split removes, together with the declarator's own leading trivia — so a line break written behind a `,` stands in no field. Inside a field declaration with several declarators the head holds no comment, directive, or disabled text below its first token's leading trivia (FMT-UNSUP-004, FMT-UNSUP-010), so the trivia it repeats is whitespace and line breaks only. Whether a repeated line break stays is decided by the line-break phase as for a field written alone (FMT-BREAK), and the column of the line it starts by the indentation phase (FMT-INDENT); this requirement decides only that the split carries it to every field.

Why: One field per line keeps each field's attributes, documentation, and diff history separate; the analyzer rule RH7101 reports combined fields. Repeating the attributes and modifiers keeps every field exactly what it was. The head is repeated as written, line breaks included, so that every field keeps the shape the author gave the declaration and is laid out as the same field written on its own: a line break behind the type stands in every repetition of that type, where the line-break phase joins it as in a field written alone (FMT-BREAK-056), and the fields of one declaration do not differ from each other. A line break behind a `,` separated two declarators that are now separate fields, so it has nothing left to separate.

Example:

```csharp
using System;

class C
{
    private int _x, _y = 1, _z;

    [NonSerialized]
    private static readonly string _a = "a", _b = "b";
}
```

```csharp
using System;

class C
{
    private int _x;
    private int _y = 1;
    private int _z;

    [NonSerialized]
    private static readonly string _a = "a";
    [NonSerialized]
    private static readonly string _b = "b";
}
```

Example — line breaks inside and behind the head are repeated in every field, behind the type and between two modifiers; a line break behind a `,` is not. The same output holds under CRLF line endings and for the RH7101 code fix (FMT-PIPE-029); the repeated line break behind the type and the one between two modifiers are joined in every field, as in a field written alone (FMT-BREAK-056, FMT-BREAK-041):

```csharp
using System;
using System.Collections.Generic;

class C
{
    private Dictionary<string, List<int>>
        _map1, _map2 = new();

    private static
        readonly int _g = 1, _h;

    [NonSerialized]
    private int _x,
        _y;
}
```

```csharp
using System;
using System.Collections.Generic;

class C
{
    private Dictionary<string, List<int>> _map1;
    private Dictionary<string, List<int>> _map2 = new();

    private static readonly int _g = 1;
    private static readonly int _h;

    [NonSerialized]
    private int _x;
    [NonSerialized]
    private int _y;
}
```

Example — a static field of a union declaration:

```csharp
union U(int, string)
{
    public static int A = 1, B = 2;
}
```

```csharp
union U(int, string)
{
    public static int A = 1;
    public static int B = 2;
}
```

### FMT-STRUCT-022 — Split fields keep their comments and directives

When the formatter splits a field under FMT-STRUCT-021, the declaration's leading trivia MUST stay on the first generated field, a comment inside a declarator's initializer value MUST stay in that value in the declarator's field, and the trivia behind the declaration's `;` MUST stay behind the last field.

These are the only places of a split declaration that can hold a comment. The formatter refuses an input with a comment anywhere else in a field declaration — among its attributes and modifiers, in its type, at a declarator's name, at an `=` or in front of a value, at a `,` between declarators, or in front of the `;` (FMT-UNSUP-004) — so no split field carries one there. FMT-UNSUP-004 states which comments around a value count as inside it. A declaration with a documentation comment is not split (FMT-STRUCT-030), so the leading trivia that stays on the first field holds no documentation comment.

The declaration's leading trivia stays on the first field also when it holds a preprocessor directive — a `#region`, the `#if` or `#else` of a group that holds the whole declaration, or the `#endif` of a group in front of it whose code is all active. The leading trivia is the only place of a split declaration that can hold a directive or disabled text: the formatter refuses an input with one anywhere else in a field declaration with several declarators, also inside an initializer value (FMT-UNSUP-010), and no directive or disabled text can stand behind the `;`, because it always belongs to the leading trivia of the token behind it.

The formatter MUST NOT split a field declaration whose leading trivia — the leading trivia of its first token — holds disabled text, and MUST leave it as written. This holds whatever the disabled text holds: an attribute list or a modifier of the declaration in another build, a whole member of its own, or the declaration's own `#if` branch for another build, where the declaration stands in the active `#else`. A directive in that trivia without disabled text — a region, a group around the declaration, the `#endif` of a group whose code is active — does not stop the split.

Why: Each comment keeps describing the code it was written next to. A comment in front of the declaration stays in front of it, where its first field now begins; a comment in a value stays in the value it describes; and a comment behind the declaration stays behind its end, which is now the last field's. A documentation comment documents every field of the declaration, so keeping it on the first field would leave the others undocumented, and the declaration is not split instead (FMT-STRUCT-030). A directive in front of the declaration stays in front of its first field, so a region still opens in front of the same code, and a conditional group that held the declaration holds all of its fields; a group that ends in front of the declaration still ends there. Disabled text is code of another build, and in front of the declaration it can be part of it: an attribute list or a modifier that another build compiles onto the declaration would, after a split, apply to the first field alone in that build, a change of what the code compiles to that FMT-PIPE-003 and FMT-STRUCT-024 forbid. Telling such disabled text from a whole member of its own needs the disabled text parsed, which is no cheap check; a combined field directly behind inactive code is rare, so every declaration with disabled text in its leading trivia stays whole, and the split decides it from the trivia kind alone.

Example:

```csharp
class C
{
    // The coordinates
    private int _x = Offset(/* horizontal */ 1), _y; // vertical
}
```

```csharp
class C
{
    // The coordinates
    private int _x = Offset(/* horizontal */ 1);
    private int _y; // vertical
}
```

Example — a region in front of the declaration, and a group that holds the whole declaration:

```csharp
class C
{
    #region Fields

    private int _x, _y;

    #endregion // Fields

#if !RELEASE
    private int _p, _q = 1;
#endif
}
```

```csharp
class C
{
    #region Fields

    private int _x;
    private int _y;

    #endregion // Fields

#if !RELEASE
    private int _p;
    private int _q = 1;
#endif
}
```

Example — disabled text in the declaration's leading trivia keeps it whole; in a build that does not define `DEBUG` and `NETSTANDARD`, each group in front of a declaration is disabled text, while `D` is defined at the top of the file, so the group in front of `_m, _n` holds no disabled text:

```csharp
#define D
using System.Diagnostics;

class C
{
#if DEBUG
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
#endif
    private int _a, _b;

#if NETSTANDARD
    static
#endif
    private int _c, _d;

#if D
    private int _x;
#endif
    private int _m, _n;
}
```

```csharp
#define D
using System.Diagnostics;

class C
{
#if DEBUG
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
#endif
    private int _a, _b;

#if NETSTANDARD
    static
#endif
    private int _c, _d;

#if D
    private int _x;
#endif
    private int _m;
    private int _n;
}
```

### FMT-STRUCT-023 — A field with directives is not split

Status: Retired — a directive or disabled text inside a field declaration with several declarators, outside the leading trivia of its first token, is a shape the formatter refuses as a whole (FMT-UNSUP-010), so the split never meets it; a directive in the leading trivia stays on the first field, and the declaration is split, while disabled text in the leading trivia keeps the declaration whole (FMT-STRUCT-022).

### FMT-STRUCT-024 — A rewrite that cannot be completed safely is not applied

The formatter MUST NOT apply a rewrite of this phase when its result would not compile, would leave a declaration without documentation that applied to it in the input, or would put a comment next to other code than the code it was written next to. It MUST leave the construct as it was written instead. This holds for every transform of the phase, whether or not a requirement of its own names the case; FMT-STRUCT-007, the comment clauses of FMT-STRUCT-012, and FMT-STRUCT-030 are instances of it. It adds to FMT-PIPE-002 and FMT-PIPE-003 and does not replace them: a rewrite that would drop a comment, drop or misplace a directive or disabled text, or change what the code compiles to, is refused by those requirements, as FMT-STRUCT-003 and FMT-STRUCT-018 refuse it. A rewrite that keeps each comment next to the code it was written next to, such as one that moves a comment onto its own line in front of the same code, is not refused by this requirement.

Why: A structural rewrite only changes the shape of code the author wrote, so it is worth applying only when nothing else changes. A result that does not compile, a declaration that lost its documentation, or a comment that now describes other code is a regression the author has to find and repair by hand, which costs more than the canonical shape gains. A code fix is withheld in the same situations.

Example — a conditional group whose `#if` stands in front of the member and whose `#else` stands between the arrow and the semicolon would be split by the conversion (FMT-STRUCT-007), so `M` keeps its expression body:

```csharp
class C
{
#if DEBUG
    int M() => 1
#else
    int M() => 0
#endif
        ;
}
```

### FMT-STRUCT-025 — An `async` function of an unknown task type keeps its expression body

The formatter MUST keep the expression body of an `async` method or local function whose return type is neither `void` nor written as `Task`, `ValueTask`, `Task<…>`, or `ValueTask<…>`, either as a simple name or as the last part of a qualified name, with or without a nullable annotation (`Task?`, `Task<int>?`). This covers an alias of a task type and a custom task-like type alike. An `async` function whose return type is written in one of these forms MUST be converted as FMT-STRUCT-004 states.

Why: Under `async`, the statement form depends on whether the task type carries a result, which a nullable annotation does not change: an expression statement for a task without one, a `return` statement for a task with one, and the wrong choice does not compile (CS1997 for a `return` with a value in an `async` function whose task has no result). The formatter sees only syntax, so behind an alias or a custom task-like type it cannot tell which form compiles, and a rewrite it cannot prove equivalent is not applied (FMT-PIPE-003, FMT-STRUCT-024).

Example:

```csharp
using T = System.Threading.Tasks.Task;
using V = System.Threading.Tasks.ValueTask<int>;

class C
{
    async T RunAsync() => await T.Delay(1);

    async V GetAsync() => await Compute();

    async MyTask StartAsync() => await Prepare();
}
```

is left unchanged. A task type written by its qualified name is converted:

```csharp
class C
{
    async System.Threading.Tasks.Task RunAsync() => await Prepare();

    async System.Threading.Tasks.Task<int> GetAsync() => await Compute();
}
```

```csharp
class C
{
    async System.Threading.Tasks.Task RunAsync()
    {
        await Prepare();
    }

    async System.Threading.Tasks.Task<int> GetAsync()
    {
        return await Compute();
    }
}
```

A nullable annotation does not hide the task type:

```csharp
using System.Threading.Tasks;

class C
{
    async Task? RunAsync() => await Task.Delay(1);

    async Task<int>? GetAsync() => await Task.FromResult(1);
}
```

```csharp
using System.Threading.Tasks;

class C
{
    async Task? RunAsync()
    {
        await Task.Delay(1);
    }

    async Task<int>? GetAsync()
    {
        return await Task.FromResult(1);
    }
}
```

### FMT-STRUCT-026 — The phase writes only the separators its text needs

A structural transform MUST NOT write whitespace, a line break, or indentation next to a token it creates, nor into the trivia it carries over, except a separator without which its output would not parse back to its tree (FMT-PIPE-021), would hold a shape the formatter refuses (FMT-UNSUP-005), or would lose a blank line behind a braced body (FMT-STRUCT-033). These separators are decided:

- one space between a token the transform creates and the token after it when the two would otherwise read as one token, such as `return` before `42`, before `a`, or before an identifier that starts with a Unicode escape (`\u0061`); no space where they read as two tokens without it, such as `{` before `return`, `)` before `{`, `return` before `(`, before a string, before a verbatim identifier or string (`@a`, `@"s"`), or before a comment;
- a line break between a single-line comment and a token the transform creates behind it, such as `// trailing` before an inserted `}`;
- the line break of FMT-UNSUP-005 between a delimited comment that spans several lines and the token the transform puts behind it, such as an inserted `}`, or the code behind a removed one (FMT-STRUCT-012, FMT-STRUCT-015): the output parses back without it, but it would be code the formatter refuses;
- a line break between a token the transform creates and a comment behind it that leads the next token, such as an inserted `{` before the comment `// leading` above the braced statement, or an inserted `}` before a comment `// about Bar` that leads the next statement — a comment written on the line of the code in front of the brace is not behind the brace, as stated below;
- a line break between a token the transform creates and a preprocessor directive behind it, such as an inserted `}` before `#if`;
- a line break between an inserted `}` and a blank line directly behind the braced body, whatever follows the blank line: the line break that ends the body's line stays on the body, in front of the `}`, so without a line break of its own the `}` would take the one that ends the blank line.

No other line break follows a token the transform creates: none behind an inserted `{` that the braced statement follows without a leading comment, and none behind an inserted `}` whose next token follows the body without a blank line, a leading comment, or a directive between the two, whatever token it is, such as `else`, the `while` of a `do`, the first token of the next statement, or the enclosing block's `}`. The enclosing block's `}` is the `}` that follows in the transform's output, also when the transform inserted it itself, as around a nested unbraced `if` or loop; the blank line, comment, or directive behind the outer `}` decides the line break behind the outer `}` only.

The accessor and get-only-member transforms (FMT-STRUCT-009, FMT-STRUCT-014) write no whitespace next to the `=>` they create, as for every token they create; the spacing phase puts one space on each side of it (FMT-SPACE-017), so the final output reads `get => _value;` and `int P => _value;`.

A token a structural transform creates MUST carry no elastic trivia — the zero-width markers Roslyn gives a token built without explicit trivia. This holds for every created token, also for the `(` and `)` the accessor transform writes around a `throw` operand (FMT-STRUCT-011). Its trivia is exactly what this requirement allows: the separators above and the trivia it carries over. FMT-PIPE-034 states that no phase, this one or a later one, adds elastic trivia.

The trivia a transform carries over keeps what the author wrote:

- The whitespace in front of and between the comments the transform carries over — the comments that lead or trail a braced statement, and the comments behind a `;` or `}` it removes that it puts behind a token it creates, such as those behind a converted expression body's `;`, which FMT-STRUCT-006 puts behind the created `}`, or those behind the `;` or `}` of an accessor's block body, which stand behind the created `;` — stays as the author wrote it; the transform writes none there and drops none.
- The trailing trivia of a braced statement stays on the statement, its line break included, so a line break ends the statement's line in front of the inserted `}` exactly when the author wrote one or a separator above stands there.
- A documentation comment written behind the code in front of an inserted brace, on that code's line, stays behind that code, together with every comment behind it on the line, and the brace goes behind them: `if (a) M(a); /** x */ M(a);` keeps `/** x */` behind `M(a);` in front of the inserted `}`, and `if (a) /** y */ M(a);` keeps `/** y */` behind the `)` in front of the inserted `{`. The parser puts the comment into the leading trivia of the token behind it, but it documents nothing there and is placed like a `/* */` comment (FMT-DOC-003, FMT-DOC-014). A line break stands behind a `///` comment in either place. FMT-BREAK-044 states the interpolations in which such a body is not braced at all.
- The trailing trivia of the `;` that a converted expression body ends with moves to the created `}`, its line break included.

The transform MAY drop the line breaks in front of the first comment that leads a braced statement, and the whitespace and line breaks of a token it removes when no carried comment stands next to them, such as the line break behind a removed `=>` or the whitespace in front of an expression that has no comment in front of it.

The field split (FMT-STRUCT-021) writes no separator beyond those above: no whitespace, line break, or indentation in front of a field it creates, which the indentation phase indents (FMT-INDENT) and the line-break phase puts on a line of its own (FMT-BREAK). For example, `private int _x, _y;` becomes `private int _x;private int _y;` in the phase's output, not indented.

Why: The phases after this one, the trace, and the documentation phase read the text of this phase's tree, so the text has to be that tree (FMT-PIPE-021). Every other piece of layout is decided again by the phase that owns it — line breaks by FMT-BREAK, spaces by FMT-SPACE, columns by FMT-INDENT — so a transform that writes it makes one decision in two places (FMT-PIPE-001), and the two can disagree. A wrap is not a decision about the comments it carries (FMT-PIPE-013): the gaps the author left around them are what the phases see in code that needs no wrap, and the spacing phase keeps whitespace in front of a comment as it finds it and inserts only the space a comment lacks (FMT-SPACE-046). The blank line behind a braced body is the author's, and no later phase can tell that it stood there once the `}` has taken its line break, so the transform that inserts the `}` has to keep it. An elastic marker is whitespace to the spacing phase but no character of the text, so a tree that carries one is spaced differently from its own text wherever no spacing rule decides the gap: the spacing phase collapses the marker as whitespace and keeps a space the text does not hold, the difference FMT-PIPE-021 rules out between a phase's tree and its text. The indentation of a field the split creates, and the line break in front of it, are decided by the indentation and line-break phases, in every entry point, also for the RH7101 fix (FMT-PIPE-029); no comment stands between two of the fields (FMT-UNSUP-004), so none of them depends on where a comment ends.

Example — the transform's output for the class of FMT-PIPE-021's first example holds `int Get() {return 42;}` followed by the line break the author wrote behind `;`, with the author's space behind `)` kept for the cleanup phase to remove (FMT-CLEAN-010), the author's line break between `// trailing` and the inserted `}` behind it, and no line break behind either inserted `}` of `M`. The final output is unchanged by this requirement:

```csharp
class C
{
    int Get()
    {
        return 42;
    }

    void M(bool a)
    {
        if (a)
        {
            Foo(); // trailing
        }
        else
        {
            Bar();
        }
    }
}
```

Example — in

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            // leading
            Foo();
        if (a)
            /* x */ /* y */ Foo();
        if (a)
            Foo();
#if DEBUG
        Bar();
#endif
        if (a)
            Foo();
        // about Bar
        Bar();
    }
}
```

the transform's output has a line break behind the first inserted `{`, in front of `// leading`, and keeps the line break the author wrote behind that comment; it has a line break behind the second inserted `{`, in front of `/* x */`, and keeps `/* x */ /* y */ Foo();` on one line with the spaces the author wrote; it has no line break behind the third inserted `{`, and a line break between the third inserted `}` and `#if DEBUG`; and it has a line break between the fourth inserted `}` and `// about Bar`, so the comment keeps leading `Bar();`. The final output keeps the comments where the author put them (FMT-PIPE-013):

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            // leading
            Foo();
        }

        if (a)
        {
            /* x */ /* y */ Foo();
        }

        if (a)
        {
            Foo();
        }
#if DEBUG
        Bar();
#endif

        if (a)
        {
            Foo();
        }

        // about Bar
        Bar();
    }
}
```

Example — the whitespace in front of carried trailing comments stays as written, and the spacing phase puts the missing space in front of `// y` (FMT-SPACE-046):

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            Foo();    // x
        if (a)
            Foo();// y
        if (a)
            Foo(); /* a */ // b
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            Foo();    // x
        }

        if (a)
        {
            Foo(); // y
        }

        if (a)
        {
            Foo(); /* a */ // b
        }
    }
}
```

The same holds for the comments behind the `;` of a converted expression body:

```csharp
class C
{
    int A() => 1;    // x

    int B() => 2;// y
}
```

```csharp
class C
{
    int A()
    {
        return 1;
    }    // x

    int B()
    {
        return 2;
    } // y
}
```

Example — nested unbraced `if` statements:

```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            if (b)
                Foo();
        // about Bar
        Bar();
    }
}
```

The transform's output has no line break between the inner inserted `}` and the outer inserted `}` behind it, and a line break between the outer inserted `}` and `// about Bar`. The same holds when the inner `if` has an unbraced `else` body. With a group `#if DEBUG` instead of the comment, the body of the outer `if` is not braced, because an `#if` stands directly behind a body that ends in an `if` without `else` (FMT-STRUCT-003): the transform inserts only the inner `}`, with a line break between it and `#if DEBUG`.

Example — a blank line behind the body. In

```csharp
class C
{
    void Foo()
    {
    }

    void M(bool a)
    {
        if (a)
            Foo();

        else
            Foo();
        Foo();
    }
}
```

the transform's output has a line break behind the first inserted `}`, so the blank line in front of `else` is still there, and none behind the second, in front of the last `Foo();`. The final output has no blank line in front of `else` (FMT-BLANK-008) and one in front of the last `Foo();` (FMT-BLANK-005).

Example — a created `return` and the expression behind it: `int A() => a;` gives `return a;` in the transform's output, `int B() => \u0061;` gives `return \u0061;`, `int C() => @a;` gives `return@a;`, `int D() => @"s";` gives `return@"s";`, and `int E() => (a);` gives `return(a);`. The final output of each has one space behind `return` (FMT-SPACE-012).

Example — an unbraced `else` body, and an `if` nested in another, whose comment over several lines ends the file without a final line break, in a program with top-level statements. The transform's output has a line break between the comment and the inserted `}` behind it, and none between the inner inserted `}` and the outer one:

```csharp
if (args.Length > 0)
    System.Console.Write(2);
else
    System.Console.Write(3); /* a
               b */ /* c */
```

```csharp
if (args.Length > 0)
{
    System.Console.Write(2);
}
else
{
    System.Console.Write(3); /* a
               b */ /* c */
}
```

```csharp
if (args.Length > 0)
    if (args.Length > 1)
        System.Console.Write(2); /* a
               b */
```

```csharp
if (args.Length > 0)
{
    if (args.Length > 1)
    {
        System.Console.Write(2); /* a
               b */
    }
}
```

Example — documentation comments behind a braced statement and behind the `)` in front of it, in the final output:

```csharp
class C
{
    void M(bool a)
    {
        if (a) M(a); /** x */ M(a);
        if (a) /** y */ M(a); /// z
        else M(a);
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            M(a); /** x */
        }

        M(a);

        if (a) /** y */
        {
            M(a); /// z
        }
        else
        {
            M(a);
        }
    }
}
```

### FMT-STRUCT-027 — A removed comma's comment on a line of its own stays there

When the formatter removes a trailing comma under FMT-STRUCT-019 or FMT-STRUCT-020, a comment behind that comma that stands on a line below the line the last element ends on, because the comma stood on a later line, MUST stay on a line of its own and lead the closing brace. A comment of the comma on the line the last element ends on stays behind the last element, as FMT-STRUCT-019 states. A comment, a directive, or disabled text between the last element and a comma on a later line is a shape the formatter refuses (FMT-UNSUP-009), so no comment leads the comma on a line of its own.

Why: A line break already ends the last element's line, so a comment behind it starts a new line, and in the text that line belongs to the closing brace (FMT-PIPE-021). Joining it to the last element's line would move a comment between lines, and behind a `//` comment it is not possible at all. The closing brace's leading comment is then laid out like any other comment in front of a closing brace, in one pass, which is what a second pass gives today.

Example — the array initializer spans several lines, so its braces take lines of their own as well (FMT-BREAK-046):

```csharp
enum E { A,
B
    , // comma
}

class C
{
    int[] _a = new[] { 1,
2
, // comma
};
}
```

```csharp
enum E
{
    A,
    B

    // comma
}

class C
{
    int[] _a = new[]
               {
                   1,
                   2

                   // comma
               };
}
```

### FMT-STRUCT-028 — A declaration's attribute list holds one attribute

The formatter MUST split an attribute list that holds several attributes into one list per attribute, in the order the attributes were written, when the list belongs to the compilation unit (`assembly:`, `module:`), a type, a delegate, a member, an enum member, or a local function. Each created list MUST keep the original list's target specifier; the first created list MUST keep the original list's leading trivia, and the last one its trailing trivia.

Between its brackets, a created list MUST hold none of the whitespace and line breaks that separated two attributes of the original list: everything between the end of one attribute and the start of the next — the comma, and the whitespace, line breaks, and blank lines in front of it and behind it — is dropped with the comma. `[A,⏎ B]`, `[A⏎ , B]`, and `[A,⏎⏎ B]` all become `[A][B]` in this phase's output, and `[A]⏎[B]` in one pass of the formatter. The first created list MUST also hold nothing between its `[` and its attribute: whitespace and line breaks behind the original list's `[` are dropped, so `[⏎ A, B]` becomes `[A][B]` as well. Whitespace and line breaks in front of the original list's `]`, as in `[A, B⏎]`, are outside this requirement.

The formatter MUST NOT split such a list when a comment or a preprocessor directive lies between its brackets (`[A /* c */, B]`), or when its specifier names no target the compiler knows (`[unknown: A, B]`). A list without a comment or directive between its brackets is split also when a comment stands in front of it or behind it, and a list with a known specifier that is not the default target of its declaration (`[method: A, B]`, `[return: A, B]`) is split like one without a specifier. So is a list whose specifier names the parameter or the type-parameter target: on these owners, `[param: A, B]` and `[typevar: A, B]` are split like `[return: A, B]`.

The split writes nothing between the lists it creates (FMT-STRUCT-026); each of them starts its own line by FMT-BREAK-027. The attribute lists of a parameter, a type parameter, or a lambda are never split (FMT-STRUCT-029), and the attribute lists of an accessor are shaped by FMT-BREAK-032. A line break in the original list's target specifier is held by every created list, as the specifier is; the line-break phase removes it (FMT-BREAK-068).

Why: On a declaration every attribute gets a line of its own, so a change to one attribute changes exactly one line; the attribute list-shape rules report a list with several attributes (SHARED-ATTR-013). How many attributes a list holds depends on no layout, so it is decided with the other shape rewrites, before any layout (FMT-PIPE-001), and the line-break phase only places the lists. A comment between the brackets belongs to no single attribute, so no created list could take it without moving it next to other code (FMT-STRUCT-024). A list whose specifier names no known target applies to nothing the formatter can lay out, so it is left as written. A line break or whitespace between two attributes only separated them; once each attribute has brackets of its own, it has nothing left to separate, and kept inside a created list it would leave a line break inside the brackets, or whitespace behind `[` that the spacing phase does not reach because the attribute holds it, so a second pass would change the output (FMT-PIPE-004, FMT-SPACE-004); a line break behind `[` separates nothing either and would stay inside the first created list. The maintainer decided that on a declaration the target a list names does not matter: a `param:` or `typevar:` list there starts its own line like every other list of the declaration (FMT-BREAK-027), so it holds one attribute like every other list. Only the lists of a parameter, a type parameter, or a lambda keep several attributes, because they stay on that node's line (FMT-STRUCT-029).

Example:

```csharp
[assembly: A, B]

class C
{
    [method: A, B] [C] void M() { }

    [A, B] int P { get; set; }
}
```

```csharp
[assembly: A]
[assembly: B]

class C
{
    [method: A]
    [method: B]
    [C]
    void M()
    {
    }

    [A]
    [B]
    int P { get; set; }
}
```

The lists `[A /* c */, B]` and `[unknown: A, B]` on a method stay one list each.

Example — a `param:` or `typevar:` list on a method is split like every other list of the method, also where a line break stands between its attributes; the list of the method's parameter is not split (FMT-STRUCT-029) (the input compiles):

```csharp
using System;

class A : Attribute;
class B : Attribute;
class F : Attribute;

class C
{
    [param: A, B] [typevar: F, A] void M<T>([param: A, B] int a) { }

    [param: A,
        B] void N() { }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class F : Attribute;

class C
{
    [param: A]
    [param: B]
    [typevar: F]
    [typevar: A]
    void M<T>([param: A, B] int a)
    {
    }

    [param: A]
    [param: B]
    void N()
    {
    }
}
```

Example — a union declaration is a type, so its list is split as a struct's is:

```csharp
[A, B] union U(int, string);
```

```csharp
[A]
[B]
union U(int, string);
```

Example — the line breaks between two attributes are dropped with the comma, and those behind the original `[` with it:

```csharp
class C
{
    [A,
     B] void M() { }

    [A
     , B] void N() { }

    [A,

     B] void O() { }

    [
        A, B] void P() { }
}
```

```csharp
class C
{
    [A]
    [B]
    void M()
    {
    }

    [A]
    [B]
    void N()
    {
    }

    [A]
    [B]
    void O()
    {
    }

    [A]
    [B]
    void P()
    {
    }
}
```

### FMT-STRUCT-029 — The lists of one target on a parameter or a lambda are merged

The formatter MUST merge the attribute lists of a parameter, a type parameter, or a parenthesized lambda — the lambda's own lists, in front of its parameter list — that name the same target into the first of them. The first list MUST keep its place, its specifier, and its leading trivia, and MUST hold the attributes of every merged list in the order they were written; the other lists of the target are removed. Lists of another target between them do not keep them apart, and the lists of each target of one parameter are merged on their own. A list without a specifier names the parameter or type parameter itself, or on a lambda the lambda's method target, which `method:` names as well; `param:` names the parameter, `typevar:` the type parameter, and any other known specifier the target it names, such as `property:` on a record parameter or `return:` on a lambda. A `type:` list and a list whose specifier names no target the compiler knows name no target and MUST NOT be merged.

On every other owner — the compilation unit, a type, a delegate, a member, an enum member, or a local function — the formatter MUST NOT merge attribute lists, whatever their specifier, `param:` and `typevar:` included: `[param: A] [param: B] void M(int a)` keeps both lists, and a list with several attributes there is split by FMT-STRUCT-028. The lists of an accessor are shaped by FMT-BREAK-032. A lambda's own lists are merged by target as a parameter's are, whatever their target.

The formatter MUST NOT merge the lists of a target when a comment or a preprocessor directive lies between the opening bracket of the first of them and the end of the trivia behind the last of them, leads the token behind one of them, or when a directive leads the first of them. A comment in front of the first list does not block the merge. A list of a parameter, a type parameter, or a lambda MUST NOT be split.

The merge writes no whitespace (FMT-STRUCT-026): the space behind the merged list and behind each of its commas is the spacing phase's (FMT-SPACE-003, FMT-SPACE-008), and the merged list stays on the parameter's line by FMT-BREAK-027.

The merge MUST keep a line break the author wrote in the stretch it rewrites, which runs from the `[` of the first list of the target to the token behind the last of them. A line break directly behind that `[` stays where it is. When none stands there and a line break lies anywhere else in the stretch — between two attributes of the first list or in front of its `]`, behind the first list, inside, behind, or in front of a removed list, or behind the last list — the merge's output MUST hold one line break between the merged list and the token behind the last list. Any other line break in the stretch MAY be dropped, blank lines included. The merged list's `]` MUST directly follow its last attribute: whitespace, a line break, or a blank line the author wrote in front of the first list's `]` is not kept in front of it, on every owner, so the merge's output reads `[A, B]` and one pass gives the final layout (FMT-PIPE-004). A comment, a directive, or disabled text there keeps the lists from being merged, as stated above. When no line break lies in the stretch, the merge's output holds none there. A line break in front of the first list, or behind the token behind the last list, is not in the stretch and stays where the author wrote it. The line-break phase then joins the attribute lists onto the parameter's or the lambda's line (FMT-BREAK-027), and the line break it removes there does not wrap the parameter list (FMT-BREAK-062), the type parameter list (FMT-BREAK-014), or a list around the lambda (FMT-BREAK-062).

Why: A parameter's attributes stay on its line, so that a parameter list keeps one parameter per line; there a second list of the same target only repeats the brackets. The compiler applies every list of one target alike, so merging them changes nothing, while merging lists of different targets would move an attribute to another target, and the compiler ignores a `type:` list on a parameter, so merging it would start applying its attributes. Whether lists are merged is decided by the node they are attached to, not by what their specifier names: on a declaration every list starts its own line (FMT-BREAK-027), where a second list of one target is a line of its own rather than repeated brackets, and the maintainer decided that a `param:` or `typevar:` list there is laid out like every other list of the declaration. A comment or directive in the stretch the merge rewrites would be dropped or moved next to other code (FMT-STRUCT-024). The merge decides no line layout: every line break is the line-break phase's to keep or remove, so the merge leaves one where the author wrote one, and the line-break phase joins it as it joins the line break behind any parameter's attribute list (FMT-BREAK-027, FMT-BREAK-062). `([A]⏎ [B] int x, int y)` and `([A,⏎ C] [B] int x, int y)` are therefore laid out as `([A]⏎ int x, int y)` is, whose list has nothing to merge. The whitespace or line break in front of the first list's `]` separated it from that list's last attribute; the merged attributes lose the trivia behind them, so the `]` no longer starts a line, and its old indentation, kept in front of it, would stand inside the brackets as a run of spaces (`[A, B      ]`) that the spacing phase removes only in a second pass (FMT-SPACE-004, FMT-PIPE-004). This holds on an indexer parameter and a type parameter as on any other parameter: `int this[[A⏎ ] [B] int i, int j]` is joined onto one line by FMT-BREAK-058 in the same pass. A lambda's own lists stand on the lambda's line as well (FMT-BREAK-027), so there too a second list of one target only repeats the brackets, and they are merged by the same target; no attribute rule reports a lambda's own lists (SHARED-ATTR-027).

Example:

```csharp
record R([A] [property: B] [C] [property: D] int Id);

class C<[A] [B] T>
{
    void M([A] [B] int a, [A] /* c */ [B] int b, [param: A] [B] int c, [type: A] [B] int d) { }
}
```

```csharp
record R([A, C] [property: B, D] int Id);

class C<[A, B] T>
{
    void M([A, B] int a, [A] /* c */ [B] int b, [param: A, B] int c, [type: A] [B] int d)
    {
    }
}
```

Example — the own lists of a lambda are merged by target: a list without a specifier and a `method:` list name the lambda's method target, and `return:` lists its return value; a list of another target between them does not keep them apart:

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A] [B] (int x) => x;
        Func<int, int> m = [A] [method: B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
        Func<int, int> v = [return: A] [B] [return: B] (int x) => x;
    }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> g = [A, B] (int x) => x;
        Func<int, int> h = [A, B] (int x) => x;
        Func<int, int> m = [A, B] (int x) => x;
        Func<int, int> t = [return: A] [B] (int x) => x;
        Func<int, int> u = [return: A, B] (int x) => x;
        Func<int, int> v = [return: A, B] [B] (int x) => x;
    }
}
```

Example — the line break the merge keeps in the stretch it rewrites is joined by the line-break phase, and does not wrap the parameter list (FMT-BREAK-062); whitespace, a line break, or a blank line in front of the first list's `]` does not stay in front of it:

```csharp
class C
{
    void P([A]
           [B] int x, int y) { }

    void Q([A] [B]
           int x, int y) { }

    void S([A,
            C] [B] int x, int y) { }

    void U([A
           ] [B] int x, int y) { }

    void V([A

           ] [B] int x, int y) { }
}
```

```csharp
class C
{
    void P([A, B] int x, int y)
    {
    }

    void Q([A, B] int x, int y)
    {
    }

    void S([A, C, B] int x, int y)
    {
    }

    void U([A, B] int x, int y)
    {
    }

    void V([A, B] int x, int y)
    {
    }
}
```

Example — the whitespace and the line break in front of the first list's `]` leave the merged list in one pass, on a type parameter and an indexer parameter too:

```csharp
class C<[A
         ] [B] T, U>
{
    int this[[A
              ] [B] int i, int j] => 0;
}
```

```csharp
class C<[A, B] T, U>
{
    int this[[A, B] int i, int j] => 0;
}
```

Example — on a method, `param:` and `typevar:` lists are not merged, while the `param:` lists of its parameter are (the input compiles):

```csharp
using System;

class A : Attribute;
class B : Attribute;
class F : Attribute;

class C
{
    [param: A] [param: B] [typevar: F] [typevar: A] void O<T>([param: A] [param: B] int a) { }
}
```

```csharp
using System;

class A : Attribute;

class B : Attribute;

class F : Attribute;

class C
{
    [param: A]
    [param: B]
    [typevar: F]
    [typevar: A]
    void O<T>([param: A, B] int a)
    {
    }
}
```

### FMT-STRUCT-030 — A documented field is not split

The formatter MUST NOT split a field declaration under FMT-STRUCT-021, and MUST leave it as one declaration, when the declaration has a documentation comment (SHARED-DOC-004), `///` or `/** */`, in its leading trivia.

A comment among the attributes, the modifiers, or the type that every generated field repeats needs no condition here: the formatter refuses an input that holds one before any phase runs (FMT-UNSUP-004), so the split never meets it.

Why: A documentation comment documents every field of the declaration, and the split keeps the declaration's leading trivia on the first field only (FMT-STRUCT-022), so every other field would lose its documentation. Repeating it on every field would put a copy next to fields it was not written next to, the result FMT-STRUCT-024 refuses.

Example — neither of these declarations is split:

```csharp
class C
{
    /// <summary>
    /// The coordinates
    /// </summary>
    public int X, Y;

    /** <summary>The sizes</summary> */
    public int Width, Height;
}
```

Example — the other side of the condition: an ordinary comment in front of the declaration and a comment inside the first declarator's value do not keep a declaration from being split:

```csharp
class C
{
    // The coordinates
    public int X, Y;

    private int _first = Offset(/* c */ 1), _second;
}
```

```csharp
class C
{
    // The coordinates
    public int X;
    public int Y;

    private int _first = Offset(/* c */ 1);
    private int _second;
}
```

### FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed

The formatter MUST remove the semicolon token that follows the closing brace of a type declaration — a class, struct, interface, record, record struct, union, or extension block —, of an enum, or of a block-scoped namespace. This holds whether the semicolon stands on the brace's line or on a line of its own, whatever the declaration holds, whatever comment or directive lies between the brace and the semicolon, and in every C# version — except in two cases, where it MUST stay: another build configuration can read the semicolon differently (*Another build*, below), or a code fix formats the declaration itself and a comment, a directive, or disabled text lies in front of the semicolon (*Inside the formatted node*, below). The output is the output of the same code without the semicolon, where the semicolon's text is removed as follows:

- **What goes with it.** The whitespace and line breaks directly in front of the semicolon go with it, blank lines included: back to the closing brace, or back to the comment or directive nearest in front of it. What stood behind the semicolon on its line — whitespace, code, a comment, and the line break that ended the line — then follows the brace or that comment or directive. The blank lines behind the semicolon's line stay in front of the next token.
- **What stays.** Every comment and directive between the brace and the semicolon stays where it was written, in its order, behind the same closing brace. A directive keeps its line, and a conditional group that held only the semicolon stays, empty.
- **A comment or directive that ends its line.** When the comment or directive nearest in front of the semicolon ends before the semicolon's line — a line break lies between it and the semicolon —, exactly one line break stays behind it: what stood behind the semicolon on its line follows on the next line, never on the comment's or the directive's line, and with nothing behind the semicolon that one line break ends the line as the semicolon's line break did. This holds for every comment kind: a single-line comment (`//`, `///`) and a directive always run to the line break that ends their line, and a delimited comment (`/* */`, `/** */`, on one line or several) ends its line when the semicolon stands on a later line, whether the comment stands on a line of its own or behind the closing brace. A delimited comment that ends on the semicolon's line (`/* c */ ;`, `} /* note */;`) has no line break behind it, so what stood behind the semicolon follows on its line.
- **The end of the file.** Whether the file ends with a line break is not this requirement's: FMT-CLEAN-005 and FMT-CLEAN-007 decide it for the output, as for the same file without the semicolon. A semicolon that ends the file gives the same output whether or not a line break followed it.

The conditions decide:

- **Behind the closing brace.** The semicolon is the declaration's own semicolon token, and the declaration has braces. The semicolon of a declaration without a body — `class C;`, `record R(int A);`, a file-scoped `namespace N;` — has no closing brace in front of it and stays.
- **A token, not disabled text.** A semicolon inside a conditional group that the syntax tree's preprocessor symbols exclude is disabled text, not a token, and stays as written (FMT-PIPE-002). Parsed without a symbol `X`, a semicolon behind `#if X` stays, and one behind `#if !X` is removed.
- **Another build.** The semicolon MUST stay where another build configuration can read the closing brace as the end of other code, compile other code between the closing brace and the semicolon, or compile other code in the semicolon's place. Three places decide, each by where conditional directives (`#if`, `#elif`, `#else`, `#endif`) and disabled text stand: the leading trivia of an extension block's first token, the declaration itself, and the gap between the brace and the semicolon — the brace's trailing trivia and the semicolon's leading trivia — with the conditional groups that reach into it. The semicolon stays when
  - the declaration is an extension block, and a conditional directive stands in the leading trivia of its first token, whichever conditional directive it is and whatever its branches hold. Another build can then compile an unfinished expression in front of the block and read the block as the end of it, such as `extension(C) { }` behind `new`, which creates an object of a type named `extension`; the semicolon behind the brace ends that code. In front of every other declaration, a conditional directive does not keep the semicolon;
  - a conditional directive stands inside the declaration: in the trivia of a token of the declaration behind its first token, up to the closing brace, the closing brace's leading trivia included. A conditional group that opens or closes there lets another build compile only part of the declaration's tokens, together with other tokens of its own, so that build can pair the closing brace with another opening brace — of an initializer, a lambda body, a member, or another type that a branch opens — and read the semicolon as the end of that code. This holds whether the other branch holds disabled text or only excludes the analyzed build's code (`#if !X`), and whichever token's trivia holds the directive: an attribute list's, the opening brace's, a member's, or the closing brace's. A directive in the leading trivia of the declaration's first token stands in front of the declaration and is not inside it, and neither is a directive that belongs to no conditional group, such as `#pragma` or `#region`; or the gap holds
  - disabled text, which another build compiles between the brace and the semicolon, such as a declaration that the semicolon ends there;
  - an `#elif`, `#else`, or `#endif` directive whose `#if` stands in front of the gap, so another build compiles the semicolon behind other code than this declaration; or
  - the `#if` of a conditional group whose `#endif` stands behind the semicolon and that has an `#elif` or `#else` directive, so another build compiles another branch in the semicolon's place.

  With no conditional directive inside the declaration, and none in the leading trivia of an extension block's first token, it is removed as stated above when a conditional group opens and closes in the gap and holds no disabled text (`}⏎#if X⏎#endif⏎;`), when the gap holds the `#if` of a group without `#elif` and `#else` whose `#endif` stands behind the semicolon (`}⏎#if !X⏎;⏎#endif`), and when a directive belongs to no conditional group, such as `#pragma`. No condition is evaluated, no disabled text is read, and no build's pairing of braces is computed. A semicolon that stays keeps its place: one that begins its line keeps its line, which FMT-INDENT-040 places, and one on the brace's line stays behind the brace on that line.
- **An empty type.** An empty type loses a semicolon this requirement removes too, and FMT-STRUCT-017 then converts it as it converts the same declaration written without the semicolon; a comment or a directive between the closing brace and the semicolon does not keep its braces. A semicolon this requirement keeps, in either of its two cases, keeps the braces, and so does disabled text behind the closing brace (FMT-STRUCT-018).
- **Inside the formatted node.** At a node-level entry point, two facts decide: whether the semicolon is the formatted node's last token, so that the formatted node is the declaration that owns it, and what lies in the gap between the closing brace and the semicolon, in the brace's trailing trivia or the semicolon's leading trivia.
  - Where the semicolon is the last token and the gap holds a comment, a directive, or disabled text, the semicolon MUST stay, and so does everything in the gap: the declaration is laid out as one whose semicolon another build can read is. A semicolon on the brace's line stays there, one that begins its line is placed as FMT-INDENT-040 states, a comment on a line of its own gets the column of that semicolon's line and the blank line FMT-BLANK-011 writes, a directive keeps its line, and what stands behind the semicolon stays behind it.
  - Where the semicolon is the last token and the gap holds only whitespace and line breaks, the semicolon goes, unless *Another build* keeps it.
  - Where a token of the formatted node stands behind the semicolon, as behind a type nested in the formatted declaration, the semicolon goes or stays as stated above, whatever the gap holds.

  A document has no such case: whole-document formatting decides every semicolon as stated above. Of the code fixes, only the RH5110 fix formats a declaration that still owns a semicolon behind such a gap (RH5110-003): the RH5404 fix is withheld there (RH5404-004), and the empty-type fixes remove the semicolon before they format the declaration (SHARED-EMPTY-005, SHARED-EMPTY-006).

Why: The declaration ends at its closing brace; the semicolon behind it declares nothing, and on a line of its own it reads like an empty statement. The compiler accepts it as the declaration's own token, so where every build that compiles the semicolon compiles it directly behind this closing brace and reads that brace as the end of this declaration, and a build that does not compile it compiles nothing in its place, removing it changes nothing the code compiles to (FMT-PIPE-003), in any configuration: a conditional group keeps its directives and its other code. The maintainer decided that the semicolon goes whatever comment or directive lies between it and the brace, in the shapes in which no other build reads it differently, among them a group of one branch that the gap opens (`}⏎#if !X⏎;⏎#endif`), whose other build compiles nothing in its place. Where another build reads it differently, removing it would change what that build compiles — `}⏎#if X⏎class D⏎#endif⏎;` would leave `class D` without its semicolon, and so would `#if X⏎class D⏎#else⏎…⏎}⏎#endif⏎;` across the branches — so it stays (FMT-PIPE-003). The gap alone does not show which code the closing brace ends: a conditional group that opens or closes inside the declaration lets another build read the brace as the end of other code, as in `class A⏎{⏎    int _x;⏎#if X⏎    int[] _a =⏎    {⏎#endif⏎}⏎;⏎#if X⏎}⏎#endif`, where the build that defines `X` reads `}⏎;` as the end of a field initializer, so removing the semicolon breaks that build. Which opening brace another build pairs the declaration's closing brace with is known only by reconstructing that build, so the formatter refuses the class by its cause: every conditional directive inside the declaration keeps the semicolon, also where every build pairs the braces alike (`{⏎#if DEBUG⏎    int _x;⏎#endif⏎};`). A semicolon behind a type's closing brace is rare, and one behind a declaration that holds a conditional directive rarer still; it stays as written (`sdd/policy.md`, *Special cases do not grow the source*). Without a conditional directive behind the declaration's first token, every build that compiles that token compiles the same tokens up to the closing brace. Those tokens can still be the end of other code when the build compiles other code in front of them, so what the declaration's own text can be decides. The keyword of a class, struct, interface, record struct, enum, or namespace is reserved for a declaration, so the brace ends this declaration in every build that compiles it. `record` and `union` are names elsewhere, but where the same text is a method or a local function, its closing brace needs no semicolon, and no expression ends with it: a pattern of a type named `record` or `union` has no name in front of its braces (CS8525). An extension block has no name, so its text is also the end of an object creation of a type named `extension`, as in `#if X⏎static object _o = new⏎#endif⏎extension(C)⏎{⏎};`, where the build that defines `X` needs the semicolon (CS1002 without it). Whether another build compiles such code in front of the block would show only by reading disabled text, so every conditional directive in front of an extension block's first token keeps the semicolon. A semicolon behind an extension block below such a directive is rare, and it stays as written (`sdd/policy.md`, *Special cases do not grow the source*). The formatter tells the gaps between the brace and the semicolon apart only by where the directives stand and whether disabled text is present, not by evaluating a condition or reading disabled text (`sdd/policy.md`, *Special cases do not grow the source*), so it also keeps a semicolon where the other build would read only a semicolon of its own there (`}⏎#if X⏎;⏎#else⏎;⏎#endif`); that class is rare, and it stays as written. These are the gaps that withhold the empty-type fixes (SHARED-EMPTY-007), except the group of one branch, which withholds the fixes and not the removal; those fixes need no condition on the declaration of their own, since a conditional directive inside an empty type's braces keeps them (FMT-STRUCT-018), and one in its header keeps them where a semicolon follows, through the semicolon this requirement keeps (SHARED-EMPTY-004). Every comment between the brace and the semicolon keeps its place behind the same closing brace, so FMT-STRUCT-024 does not refuse the removal; a comment on a line of its own then stands in front of whatever follows, as it would had the author not written the semicolon. Code or a comment joined to the line of a `//` comment would become part of that comment, and text joined to a directive's line would become part of the directive — a `#warning` message, a `#pragma` argument — so either would change the code (FMT-PIPE-003); the one line break behind such a comment or directive keeps it as it was. A delimited comment that ends its line keeps its line the same way: the maintainer decided that it is laid out as without the semicolon, so a comment the author wrote on a line of its own does not take the next declaration onto its line. The file's final line break is the cleanup phase's decision for every file, so the removal leaves it to FMT-CLEAN-005 and FMT-CLEAN-007 instead of deciding it for one shape. The line breaks in front of the semicolon go with it, as they go when FMT-STRUCT-017 drops such a semicolon with the braces; the transform writes no blank line of its own (FMT-STRUCT-026), and the blank line above a comment on its own line is FMT-BLANK-011's. RH3108 reports the semicolon wherever formatting the document removes it; the formatter still does more than that rule's code fix, which is not offered behind a comment or a directive. Where a code fix formats the declaration itself, a removed semicolon would leave the comment, directive, or disabled text in front of it behind the declaration's new last token, outside the code the fix formats (FMT-PIPE-010); laying that text out there, or closing a conditional group around the semicolon, would mean predicting what formatting the document does outside the declaration. The shape is rare, and the semicolon declares nothing, so it stays as written there (`sdd/policy.md`, *Special cases do not grow the source*); formatting the document removes it. With nothing but whitespace in the gap, nothing can be left behind, so the semicolon goes.

Example:

```csharp
class G
{
    int _x;
}
;

class H
{
    int _y;
};

class D
{
    int _x;
}; // note

class F
{
    int _x;
}
; // note

enum E
{
    A
}
;

class O
{
    struct S
    {
        int _x;
    }
    ;
}
```

```csharp
class G
{
    int _x;
}

class H
{
    int _y;
}

class D
{
    int _x;
} // note

class F
{
    int _x;
} // note

enum E
{
    A
}

class O
{
    struct S
    {
        int _x;
    }
}
```

Example — an extension block and a block-scoped namespace:

```csharp
namespace N
{
    static class X
    {
        extension(int i)
        {
            public int P => i;
        };
    }
}
;
```

```csharp
namespace N
{
    static class X
    {
        extension(int i)
        {
            public int P => i;
        }
    }
}
```

Example — empty types that FMT-STRUCT-017 leaves braced: an enum, and a type whose body holds a comment (FMT-STRUCT-018). Under C# 11, `class C⏎{⏎};` gives `class C⏎{⏎}` the same way:

```csharp
enum Empty
{
};

class Inside
{
    // reserved
};
```

```csharp
enum Empty
{
}

class Inside
{
    // reserved
}
```

Example — the blank line between `A`'s brace and its semicolon goes with the semicolon, and the blank line behind `B`'s semicolon stays; the blank line between `A` and `B` in the output is FMT-BLANK-021's:

```csharp
class A
{
    int _x;
}

;
class B
{
    int _x;
}
;

class C
{
    int _x;
}
```

```csharp
class A
{
    int _x;
}

class B
{
    int _x;
}

class C
{
    int _x;
}
```

Example — a comment or a directive between the closing brace and the semicolon stays, and the semicolon goes. Parsed without a symbol `X`, `E`'s semicolon is a token, and the groups of `C` and `E` let no other build read it differently (*Another build*); the blank line above `// c` and above `// about G` is FMT-BLANK-011's, the blank line in front of each `#if` is FMT-BLANK-026's, and `// about G` then stands in front of `G`:

```csharp
class A
{
    int _x;
}
// c
;

class B
{
    int _x;
} // c
;

class C
{
    int _x;
}
#if X
#endif
;

class D
{
    int _x;
} /* note */;

class E
{
    int _x;
}
#if !X
;
#endif

class F
{
    int _x;
}
// about G
;
class G
{
    int _x;
}
```

```csharp
class A
{
    int _x;
}

// c

class B
{
    int _x;
} // c

class C
{
    int _x;
}

#if X
#endif

class D
{
    int _x;
} /* note */

class E
{
    int _x;
}

#if !X
#endif

class F
{
    int _x;
}

// about G
class G
{
    int _x;
}
```

Example — a comment on the semicolon's line in front of it, inside a namespace:

```csharp
namespace N
{
    class A
    {
        int _x;
    }
    /* c */ ;
}
```

```csharp
namespace N
{
    class A
    {
        int _x;
    }

    /* c */
}
```

Example — code or a comment behind a semicolon on its line follows a comment or a directive that ends its line on the next line. The blank line above `// c`, `// d`, and `/* g */` is FMT-BLANK-011's, and the ones in front of and behind `#pragma` are FMT-BLANK-026's:

```csharp
class A
{
    int _x;
}
// c
; class B
{
    int _x;
}
// d
; /* e */ class C
{
    int _x;
}
#pragma warning disable CS0169
; // f

class D
{
    int _x;
}
/* g */
; class E
{
    int _x;
}
```

```csharp
class A
{
    int _x;
}

// c
class B
{
    int _x;
}

// d
/* e */ class C
{
    int _x;
}

#pragma warning disable CS0169

// f

class D
{
    int _x;
}

/* g */
class E
{
    int _x;
}
```

Example — both sides of a delimited comment that ends its line: a comment on several lines, a documentation comment, a comment behind the closing brace, and a comment followed by a `//` comment on the semicolon's line keep their line, and a comment on the semicolon's line keeps what stood behind the semicolon on its line. `/** c */` then documents `C`, as it would without the semicolon. The blank lines in front of `D` and `F`, which stand behind a comment on the line of the closing brace in front of them, are FMT-BLANK-021's:

```csharp
class A
{
    int _x;
}
/* a
   b */
; class B
{
    int _x;
}
/** c */
; class C
{
    int _x;
} /* d */
; class D
{
    int _x;
}
/* e */
; // f
class E
{
    int _x;
}
/* g */ ; class F
{
    int _x;
}
```

```csharp
class A
{
    int _x;
}

/* a
   b */
class B
{
    int _x;
}

/** c */
class C
{
    int _x;
} /* d */

class D
{
    int _x;
}

/* e */
// f
class E
{
    int _x;
}

/* g */ class F
{
    int _x;
}
```

Example — the same for an empty type, at top level and inside a namespace (FMT-STRUCT-017 then converts both types):

```csharp
class A
{
}
/* g */
; class B
{
}

namespace N
{
    class C
    {
    }
    /* h */
    ; class D
    {
    }
}
```

```csharp
class A;

/* g */
class B;

namespace N
{
    class C;

    /* h */
    class D;
}
```

Example — not shown as blocks because the difference is the final line break: `class A⏎{⏎    int _x;⏎}⏎#if X⏎#endif⏎;` gives `class A⏎{⏎    int _x;⏎}⏎#if X⏎#endif` without a final line break, whether or not a line break follows the semicolon — the output of the same file without the semicolon (FMT-CLEAN-007). `class A⏎{⏎    int _x;⏎}⏎// c⏎;` gives `class A⏎{⏎    int _x;⏎}⏎⏎// c` without a final line break, whether or not one follows the semicolon (FMT-CLEAN-005, FMT-CLEAN-006).

Example — parsed without a symbol `X`, a semicolon in the group of `#if X` is disabled text and stays:

```csharp
class A
{
    int _x;
}
#if X
;
#endif
```

is left unchanged.

Example — parsed without a symbol `X`, another build can read the semicolon differently, and it stays: disabled text in the gap of `A`, which holds the declaration the semicolon ends in the build that defines `X`, and of `B`, which holds a semicolon of its own; the `#if` of a group with an `#else` behind the semicolon of `C`; and an `#endif` in the gap of `E` whose `#if` stands in front of `E`:

```csharp
class A
{
    int _x;
}
#if X
class D
#endif
;

class B
{
    int _x;
}
#if X
;
#else
;
#endif

class C
{
    int _x;
}
#if !X
;
#else
;
#endif

#if X
class F
#else
class E
{
    int _x;
}
#endif
;
```

is left unchanged. The classes `C` and `E` of the example with a comment or a directive above are the other side: a group that opens and closes in the gap without disabled text, and a group of one branch that the gap opens.

Example — parsed without a symbol `X`, a conditional directive inside the declaration keeps the semicolon. The build that defines `X` reads the closing brace of `A` and of the empty `D` as the end of a field initializer, the one of `B` as the end of a lambda body, and the one of `C` as the end of a lambda body in another class, each with the semicolon behind it; the `#endif` stands in the closing brace's leading trivia in `A` and `D`, in front of a member in `B`, and in front of the opening brace in `C`. `E` keeps its semicolon on the brace's line, although every build pairs its braces alike:

```csharp
class A
{
    int _x;
#if X
    int[] _a =
    {
#endif
}
;
#if X
}
#endif

class B
{
#if X
    void M()
    {
        System.Action a = () =>
        {
#endif
    int _y;
}
;
#if X
    }
}
#endif

#if X
class Outer
{
    void M()
    {
        System.Action a = () =>
#else
class C
#endif
{
    int _y;
}
;
#if X
    }
}
#endif

class D
{
#if X
    int[] _a =
    {
#endif
}
;
#if X
}
#endif

class E
{
#if DEBUG
    int _x;
#endif
};
```

```csharp
class A
{
    int _x;
#if X
    int[] _a =
    {
#endif
}
;

#if X
}
#endif

class B
{
#if X
    void M()
    {
        System.Action a = () =>
        {
#endif
    int _y;
}
;

#if X
    }
}
#endif

#if X
class Outer
{
    void M()
    {
        System.Action a = () =>
#else
class C
#endif
{
    int _y;
}
;

#if X
    }
}
#endif

class D
{
#if X
    int[] _a =
    {
#endif
}
;

#if X
}
#endif

class E
{
#if DEBUG
    int _x;
#endif
};
```

Every semicolon stays, and `D` keeps its braces too (FMT-STRUCT-018); the only change is the blank line in front of each `#if X` that follows a semicolon, which separates the conditional group from the declaration in front of it (FMT-BLANK-026).

Example — parsed without a symbol `X`, a conditional directive in front of an extension block keeps the semicolon: the build that defines `X` reads the block of `S` as the end of `new extension(C) { };`:

```csharp
class @extension
{
    public @extension(object c)
    {
    }
}

static class S
{
#if X
    static object C = null;
    static object _o = new
#endif
    extension(C)
    {
    };
}

class C
{
    int _x;
}
```

is left unchanged.

Example — the other side, parsed without a symbol `X`: a member stands between the conditional group and the first extension block of `T`, and only `#pragma` in front of the second one, so both semicolons go:

```csharp
static class T
{
#if X
    static int _a;
#endif
    static int _b;

    extension(C)
    {
    };

#pragma warning disable CS0169
    extension(D)
    {
    };
}

class C
{
    int _x;
}

class D
{
    int _x;
}
```

```csharp
static class T
{
#if X
    static int _a;
#endif
    static int _b;

    extension(C)
    {
    }

#pragma warning disable CS0169
    extension(D)
    {
    }
}

class C
{
    int _x;
}

class D
{
    int _x;
}
```

Example — the other side for a class: parsed without a symbol `X`, the `#if` in front of `A` stands in the leading trivia of the declaration's first token, the attribute list's bracket, and `#pragma` belongs to no conditional group, so both semicolons go:

```csharp
#if !X
[System.Obsolete]
class A
{
    int _x;
}
;
#endif

class B
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}
;
```

```csharp
#if !X
[System.Obsolete]
class A
{
    int _x;
}
#endif

class B
{
#pragma warning disable CS0169
    int _x;
#pragma warning restore CS0169
}
```

Example — an empty type with a comment or a directive between the closing brace and the semicolon loses the semicolon and is converted as it is without it (FMT-STRUCT-017):

```csharp
class A
{
}
// c
;

class B
{
} // c
;

class C
{
} /* note */;

class D
{
}
#if X
#endif
;
```

```csharp
class A;

// c

class B; // c

class C; /* note */

class D;
#if X
#endif
```

Example — `FormatNodeInDocumentAsync` with each of the classes `A` to `F` as target, one after another, parsed without a symbol `X`. A comment or a directive in front of the declaration's own semicolon keeps both, and keeps the braces of the empty `D`; `E` and `F` are the other side, with only whitespace in front of the semicolon and with the semicolon of a nested type, behind which a token of the target stands:

```csharp
class O
{
    class A { int _x; } /* c */; // d

    class B
    {
        int _x;
    }
        // c
        ;

    class C
    {
        int _x;
    }
#if !X
        ;
#endif

    class D { } /* c */;

    class E
    {
        int _x;
    }
    ; // c

    class F
    {
        class G
        {
            int _x;
        }
        // c
        ;
    }
}
```

```csharp
class O
{
    class A
    {
        int _x;
    } /* c */; // d

    class B
    {
        int _x;
    }

    // c
    ;

    class C
    {
        int _x;
    }
#if !X
    ;
#endif

    class D
    {
    } /* c */;

    class E
    {
        int _x;
    } // c

    class F
    {
        class G
        {
            int _x;
        }

        // c
    }
}
```

Formatting the document would also remove the semicolons behind `A` to `D` and turn `D` into a semicolon declaration.

### FMT-STRUCT-032 — Trivia between the closing brace and the semicolon keeps the semicolon

Status: Retired in the change that added it — the maintainer decided that the semicolon behind a declaration's closing brace is removed whatever lies between the brace and the semicolon (FMT-STRUCT-031), so no comment, directive, or disabled text keeps it. A later change keeps the semicolon where another build configuration can read it differently, a condition FMT-STRUCT-031 states itself (*Another build*).

### FMT-STRUCT-033 — A blank line behind a braced body stays behind the closing brace

When the formatter braces a body (FMT-STRUCT-001), the gap behind the inserted `}` MUST be laid out as the same gap behind a `}` the author wrote there. The gap holds everything the author wrote between the line break that ends the line of the body, with the comments behind the body on that line, and the next token the author wrote, every blank line included. So a blank line MUST NOT be lost, or move to the other side of a directive, because the formatter inserted the `}`.

This holds whatever token stands behind the body: the next statement of a block, a switch section, or a file with top-level statements, a `break`, an `else`, the `while` of a `do`, the next switch section, the enclosing block's `}`, a declaration behind the top-level statements, or the end of the file. Where several inserted `}` follow each other, as around nested unbraced bodies, the gap is the one behind the outermost of them.

Which blank lines of the gap stay, go, or are added is decided by the requirements that decide it behind a `}` the author wrote, such as FMT-BLANK-005 and FMT-BLANK-016 in front of a statement, FMT-BLANK-007 to FMT-BLANK-009 in front of a closing brace or a chained keyword, FMT-BLANK-014 for several blank lines, and FMT-BLANK-026 in front of a switch section or a declaration. A blank line none of them removes stays. At a node-level entry point, a gap behind the target is not formatted (FMT-PIPE-010).

Why: Braces say nothing about the blank lines behind them, and a blank line there is the author's separator. The same code therefore gets the same blank lines whether the author, a code fix such as that of RH5405 (SHARED-BRACE-002), or the formatter writes the braces, and applying the fix and formatting in either order ends in one layout.

Example — in front of a directive between two statements. The first blank line stays above `#if X`, and no second one is written behind `#endif`. Without a blank line above the directive, one is written below it (FMT-BLANK-005). Blank lines on both sides of the directive both stay:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

#if X
        F();
#endif
        F();

        if (a) F();
#pragma warning disable CS0168
        F();

        if (a) F();

#pragma warning restore CS0168

        F();
    }
}
```

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }

#if X
        F();
#endif
        F();

        if (a)
        {
            F();
        }
#pragma warning disable CS0168

        F();

        if (a)
        {
            F();
        }

#pragma warning restore CS0168

        F();
    }
}
```

Example — in front of a chained keyword and a closing brace, the blank line above the directive stays (FMT-BLANK-009):

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

#pragma warning disable CS0168
        else F();

        do F();

#pragma warning restore CS0168
        while (a);

        if (a) F();

#pragma warning disable CS0168
    }
}
```

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }

#pragma warning disable CS0168
        else
        {
            F();
        }

        do
        {
            F();
        }

#pragma warning restore CS0168
        while (a);

        if (a)
        {
            F();
        }

#pragma warning disable CS0168
    }
}
```

Without the directives, the blank lines in front of `else`, `while`, and `}` go (FMT-BLANK-007, FMT-BLANK-008):

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a) F();

        else F();

        do F();

        while (a);

        if (a) F();

    }
}
```

```csharp
class C
{
    void F()
    {
    }

    void M(bool a)
    {
        if (a)
        {
            F();
        }
        else
        {
            F();
        }

        do
        {
            F();
        }
        while (a);

        if (a)
        {
            F();
        }
    }
}
```

Example — in a switch: in front of the last `break` of a section that stays without braces (FMT-SWITCH-010), with and without a directive, and in front of the next section:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int b)
    {
        switch (b)
        {
            case 1:
#pragma warning disable CS0168
                F();
                if (a) F();

#pragma warning restore CS0168
                break;

            case 2:
#pragma warning disable CS0168
                F();
                if (a) F();

                break;

            case 3:
                for (;;) F();

#pragma warning restore CS0168
            case 4:
                break;
        }
    }
}
```

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, int b)
    {
        switch (b)
        {
            case 1:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }

#pragma warning restore CS0168
                break;

            case 2:
#pragma warning disable CS0168
                F();

                if (a)
                {
                    F();
                }

                break;

            case 3:
                {
                    for (;;)
                    {
                        F();
                    }
                }

#pragma warning restore CS0168

            case 4:
                break;
        }
    }
}
```

Example — between top-level statements, where the formatter inserts no blank line behind a closing brace, the author's stays:

```csharp
if (args.Length == 0) return;

Run();
if (args.Length == 1) Run();

/* c */ Run();
if (args.Length == 2) Run();

#pragma warning disable CS0168
Run();
if (args.Length == 3) Run();

#pragma warning restore CS0168
static void Run()
{
}
```

```csharp
if (args.Length == 0)
{
    return;
}

Run();
if (args.Length == 1)
{
    Run();
}

/* c */ Run();
if (args.Length == 2)
{
    Run();
}

#pragma warning disable CS0168
Run();
if (args.Length == 3)
{
    Run();
}

#pragma warning restore CS0168
static void Run()
{
}
```

Example — in front of a type behind the top-level statements. The blank line below the directive is FMT-BLANK-026's:

```csharp
if (args.Length == 0) return;

#pragma warning restore CS0168
class T
{
    int _x;
}
```

```csharp
if (args.Length == 0)
{
    return;
}

#pragma warning restore CS0168

class T
{
    int _x;
}
```

Example — at the end of the file (FMT-CLEAN-007):

```csharp
if (args.Length == 0) return;

#pragma warning restore CS0168
```

```csharp
if (args.Length == 0)
{
    return;
}

#pragma warning restore CS0168
```

Example — nested bodies and an `else if`:

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, bool b)
    {
        while (a) if (b) F();

#pragma warning disable CS0168
        F();

        if (a) F();
        else if (b) F();

#pragma warning restore CS0168
        F();
    }
}
```

```csharp
class C
{
    void F()
    {
    }

    void M(bool a, bool b)
    {
        while (a)
        {
            if (b)
            {
                F();
            }
        }

#pragma warning disable CS0168
        F();

        if (a)
        {
            F();
        }
        else if (b)
        {
            F();
        }

#pragma warning restore CS0168
        F();
    }
}
```
