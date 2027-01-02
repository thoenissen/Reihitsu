# Shared — Expression bodies reported for a block body

| | |
|---|---|
| ID prefix | SHARED-BODY |
| Status | Active |
| Code owners | `ExpressionBodyAnalyzerBase<TNode>`, `ExpressionBodyToBlockCodeFixProviderBase<TNode>`, `ExpressionBodyCodeFixUtilities`, `ExpressionBodyRewriteUtilities` |
| Uses | FMT-STRUCT-004, FMT-STRUCT-005, FMT-STRUCT-006, FMT-STRUCT-007, FMT-STRUCT-025, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-017, SHARED-COMMENT-001, SHARED-DIAG-008, SHARED-FIX-003, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-009, SHARED-FIX-010, SHARED-FIX-017 |

This spec covers what the rules share that report an expression-bodied member so that it gets a block body — RH3202 (methods), RH3203 (constructors), RH3205 (operators), RH3206 (conversion operators), RH3207 (finalizers), and RH3208 (local functions): which members are left alone because the formatter cannot convert them, where the diagnostic is, and what the code fix produces. Each rule's spec states which kind of member it reports. "The member" below is the declaration the rule reports, a local function included.

## Non-goals

- Which kind of member a rule reports — the rule's own spec.
- Expression-bodied properties, indexers, accessors, and lambdas, which stay expression-bodied (FMT-STRUCT-008).
- The statement the block body contains and how the trivia of `=>` and `;` is carried over — the formatter's FMT-STRUCT requirements own that; this spec only references them.

## Requirements

### SHARED-BODY-001 — A member the formatter cannot convert is not reported

The rule MUST NOT report a member whose expression body the formatter keeps under FMT-STRUCT-007 because a `#region` or `#endregion` lies between `=>` and the `;`, nor a member with a directive or disabled text between `=>` and its expression, which the formatter refuses as a whole (FMT-UNSUP-012), nor a member with a `#region` or `#endregion` in the leading trivia of `=>`, which the formatter refuses as a whole as well (FMT-UNSUP-013). A member with a comment between `=>` and its expression, or between the token in front of `=>` and `=>`, is reported; its fix is withheld while the formatter refuses the member (FMT-UNSUP-012, FMT-UNSUP-013, SHARED-FIX-010). So is a member with a comment between its expression and the `;`, which the formatter refuses as a whole (FMT-UNSUP-017); a directive other than `#region` and `#endregion`, or disabled text, there does not keep the member from being reported. That holds for a conditional directive as well, whether its whole group stands between `=>` and the `;` or only a part of it, as when `#endif` stands behind the `;`, although the formatter keeps the expression body in the second case (FMT-STRUCT-007, SHARED-DIAG-008); SHARED-FIX-009 withholds the fix. A conditional directive in front of `=>` — `#if`, `#elif`, `#else`, or `#endif` in the trailing trivia of the token in front of `=>` or in the leading trivia of `=>` — does not by itself keep the member from being reported: a member whose conditional group closes directly in front of `=>`, such as a group around its signature or around a constraint clause, and a member whose group chooses the `=>` and closes behind the `;` are reported, and their fix is withheld because the formatter refuses the member (FMT-UNSUP-013, SHARED-FIX-010).

Why: A diagnostic whose fix the formatter then refuses would never converge: the fix would run and leave the code as it was. A conditional group that the conversion would split is the exception: a `#pragma` in the same place leaves the member reported, so the only reason to stay silent would be that the directive is conditional, and that is never one (SHARED-DIAG-008). The formatter decides a directive or disabled text between `=>` and the expression through FMT-UNSUP-012, before any conversion. A directive between `=>` and the expression stands where the created `return` cannot share its line, so no fix could convert the member, and the rule leaves it alone for a directive of every kind. A region directive in the leading trivia of `=>` cannot keep both endpoints in place while the span is rebuilt, and the formatter refuses such a member through FMT-UNSUP-013 before any conversion. A comment between `=>` and the expression, in front of `=>`, or in front of the `;` can be moved above the member by the author, after which the fix converts it.

Example — RH3202, a conditional group around the signature that closes in front of `=>`, parsed without `NET8_0`:

```csharp
class C
{
#if NET8_0
    public int M(int a)
#else
    public int M(long a)
#endif
        {|RH3202:=> 1|};
}
```

is reported, and no code fix is offered: `#endif` stands in the leading trivia of `=>`, where the formatter refuses the member (FMT-UNSUP-013). The same holds for a group around a constraint clause (`T M<T>()⏎#if NET7_0_OR_GREATER⏎where T : INumber<T>⏎#endif⏎=> default;`) and for a group that chooses the `=>` (`int M()⏎#if DEBUG⏎=> 1;⏎#else⏎=> 0;⏎#endif`). The same group written around the whole member is reported in the active branch, and no code fix is offered either, because the directives stand next to the member (SHARED-FIX-009):

```csharp
class C
{
#if NET8_0
    public int M(int a) => 1;
#else
    public int M(long a) {|RH3202:=> 1|};
#endif
}
```

Example — RH3203, a directive between `=>` and the expression:

```csharp
class C
{
    private int _value;

    public C(int value) =>
#if DEBUG
        _value = value;
#else
        _value = 0;
#endif
}
```

is not reported. Neither is a region that the semicolon splits:

```csharp
class C
{
    private int _value;

    public C(int value) => _value = value
    #region R
        ;
    #endregion
}
```

Example — RH3202, a comment between the expression and the semicolon:

```csharp
class C
{
    int M() {|RH3202:=> 1|} /* c */;
}
```

is reported, and no code fix is offered: the formatter refuses the member (FMT-UNSUP-017).

Example — RH3202, a conditional group that only partly lies between `=>` and the `;`, parsed without `X`:

```csharp
class C
{
    int F() {|RH3202:=> 1
#if X
        + 1;
#else
        + 2|};
#endif
}
```

is reported, and no code fix is offered (SHARED-FIX-009); the formatter keeps the expression body (FMT-STRUCT-007). Parsed with `X`, `=> 1`, the `#if` line, and `+ 1` are reported.

A member with a balanced group between the expression and the semicolon is reported, and no code fix is offered (SHARED-FIX-009), although the formatter converts it (FMT-STRUCT-007):

```csharp
class C
{
    private int _value;

    public C(int value) {|RH3203:=> _value = value|}
#if DEBUG
        + 1
#endif
        ;
}
```

### SHARED-BODY-002 — The diagnostic covers the expression body

The rule MUST report one diagnostic per member, on its expression body: from the `=>` token to the end of the expression, excluding the semicolon.

Why: The arrow and the expression are what the fix replaces; the signature of the member stays.

Example — RH3205:

```csharp
class C
{
    public static C operator +(C a, C b) {|RH3205:=>
        a|};
}
```

### SHARED-BODY-003 — The fix converts only the body, as the formatter does

The code fix MUST replace the expression body and its semicolon with exactly the block body that FMT-STRUCT-004 or FMT-STRUCT-005 produces, with the trivia FMT-STRUCT-006 carries over. That block body is the node the fix replaces, and it is laid out as the formatter lays it out (SHARED-FIX-007). The rest of the member MUST stay as written (SHARED-FIX-006): everything in front of `=>`, such as its documentation comment, its attributes, its modifiers, its signature, its constructor initializer, and its constraint clauses, with the whitespace and comments between their tokens. The whitespace between the last token in front of `=>` and `=>` goes with the removed arrow, so none is left at the end of that token's line; a comment, a directive, or disabled text there withholds the fix, because the formatter refuses the member (FMT-UNSUP-013, SHARED-FIX-010). The fix does not format the member, as formatting the whole document would. Where SHARED-BODY-004 or SHARED-BODY-005 applies, no code fix is offered instead. The line breaks and blank lines around the member are not decided here: SHARED-FIX-006, SHARED-FIX-007, and the rule's own spec state them.

Why: One owner for the conversion keeps the fixes and the formatter from drifting apart. A fix that built the block itself would have to repeat the statement choice for `void`, `async`, conversion, and throw expressions and the transfer of the trivia of `=>` and `;`. The diagnostic is about the expression body only; the layout of the signature, the attributes, and the documentation comment is the author's, and the formatter and the layout rules correct it on their own.

Example — RH3203:

```csharp
using System;

class C
{
    private static int s_count;

    static C() {|RH3203:=> s_count = 1|};

    public C(string text) {|RH3203:=> throw new ArgumentException(text)|};
}
```

```csharp
using System;

class C
{
    private static int s_count;

    static C()
    {
        s_count = 1;
    }

    public C(string text)
    {
        throw new ArgumentException(text);
    }
}
```

Example — RH3207, an expression on the line after `=>`:

```csharp
class C
{
    ~C() {|RH3207:=>
        Release()|};

    private void Release()
    {
    }
}
```

```csharp
class C
{
    ~C()
    {
        Release();
    }

    private void Release()
    {
    }
}
```

Example — RH3202, only the body is converted; the spacing of the signature stays:

```csharp
class C
{
    private int _value;

    public int  GetValue( ) {|RH3202:=> _value|};
}
```

```csharp
class C
{
    private int _value;

    public int  GetValue( )
    {
        return _value;
    }
}
```

Example — RH3202, a comment behind the semicolon that documents the next member (SHARED-COMMENT-001), which FMT-STRUCT-006 puts behind the closing brace:

```csharp
class C
{
    int Get() {|RH3202:=> 42|}; /// <summary>The value</summary>
    int _value;
}
```

```csharp
class C
{
    int Get()
    {
        return 42;
    } /// <summary>The value</summary>
    int _value;
}
```

A comment that documents nothing withholds the fix there:

```csharp
class C
{
    int Get() {|RH3202:=> 42|}; // why
}
```

is reported, and no code fix is offered: the fix would change a line that the comment shares with code (SHARED-FIX-017).

The documentation comment and the attribute on the member's line stay as written as well; SHARED-FIX-006 shows that for RH3203.

### SHARED-BODY-004 — No fix for an `async` member of an unknown task type

The rule MUST report an `async` member whose expression body the formatter keeps under FMT-STRUCT-025, and its code fix MUST NOT be offered for it. A member whose return type FMT-STRUCT-025 recognizes, a nullable-annotated `Task?` or `Task<int>?` included, is converted by the fix as SHARED-BODY-003 states.

Why: The member still has the expression body the rule asks to replace, so the report is correct, and the author, who knows what the alias or the custom task type stands for, can write the block body by hand. The fix produces the formatter's block body (SHARED-BODY-003), and the formatter cannot tell which statement compiles behind such a return type; a fix offered there would change nothing. Unlike FMT-STRUCT-007, the obstacle is not in the code the fix rewrites but in what the return type means, which is why the member is still reported.

Example — RH3202, a type alias:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    async T RunAsync() {|RH3202:=> await T.Delay(1)|};
}
```

no code fix is offered. The same holds for RH3208:

```csharp
using T = System.Threading.Tasks.Task;

class C
{
    void M()
    {
        async T RunAsync() {|RH3208:=> await T.Delay(1)|};
    }
}
```

no code fix is offered.

### SHARED-BODY-005 — No fix where the new braces would split a directive pair

The code fix MUST NOT be offered for a reported member when the block body's braces — the opening brace in place of `=>` and the closing brace in place of the `;` — would split a pair of directives across a brace, as SHARED-FIX-003 (*Comments and directives in place*) defines the split and the partners: one directive of the pair stands inside the span from the expression's first token through the `;` — between two of its tokens — and its partner stands outside that span. The diagnostic is still reported, and the formatter still converts the member (FMT-STRUCT-007).

A pair that lies wholly inside the span, a pair that lies wholly outside it — such as a `#pragma warning disable` above the member and its `restore` below it — and a directive inside the span that has no partner, such as a `#pragma warning disable` that no later directive ends, keep the fix. Whether a directive outside the span is the partner of one inside it is decided by SHARED-FIX-003 alone: a `#pragma warning restore CS0618` below the member ends the effect of a `#pragma warning disable CS0618` inside the span and withholds the fix, while a `#pragma warning restore CS0219` there ends no effect of it and keeps the fix. A region directive in the span is decided by SHARED-BODY-001, a conditional one by SHARED-FIX-009; a directive in front of the expression's first token by FMT-UNSUP-012 and FMT-UNSUP-013.

Why: The block body's braces are new, and the `;` of the expression body is replaced by the closing brace, so a directive pair with one directive inside the span and the other outside it would have one new brace between the two, which SHARED-FIX-003 forbids. The formatter may convert such a member, because the directives that can stand there change no code the build produces (FMT-STRUCT-007); the fix is held to SHARED-FIX-003. Which directives are partners is SHARED-FIX-003's definition, the one every fix that adds braces uses, so this requirement states no rule of its own for it; a directive without a partner forms no pair, so braces around it split nothing.

Example — RH3202, a `#pragma warning` pair split by the closing brace:

```csharp
class C
{
    int Foo(int a, int b)
    {
        return a + b;
    }

    int M() {|RH3202:=> Foo(1,
#pragma warning disable CS0618
        2)|};
#pragma warning restore CS0618
}
```

The diagnostic is reported, and no code fix is offered. The same holds with `#pragma warning disable CS0618` above the member and `#pragma warning restore CS0618` between `Foo(1,` and `2);`, and for `#nullable disable` inside the span with `#nullable restore` below the member. Without the `#pragma warning restore` line, the `disable` has no partner, and the fix is offered:

```csharp
class C
{
    int Foo(int a, int b)
    {
        return a + b;
    }

    int M()
    {
        return Foo(1,
#pragma warning disable CS0618
                   2);
    }
}
```

With `#pragma warning restore CS0219` in place of `#pragma warning restore CS0618`, the `restore` names another warning and ends no effect of the `disable`, so no pair is split, and the fix is offered; the `restore` stays below the member:

```csharp
class C
{
    int Foo(int a, int b)
    {
        return a + b;
    }

    int M()
    {
        return Foo(1,
#pragma warning disable CS0618
                   2);
    }
#pragma warning restore CS0219
}
```

Example — RH3202, a pair wholly outside the span:

```csharp
class C
{
    int Foo(int a, int b)
    {
        return a + b;
    }

#pragma warning disable CS0618
    int M() {|RH3202:=> Foo(1, 2)|};
#pragma warning restore CS0618
}
```

```csharp
class C
{
    int Foo(int a, int b)
    {
        return a + b;
    }

#pragma warning disable CS0618
    int M()
    {
        return Foo(1, 2);
    }
#pragma warning restore CS0618
}
```
