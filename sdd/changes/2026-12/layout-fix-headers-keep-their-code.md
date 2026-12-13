# Layout fixes keep the header around the code they lay out

| | |
|---|---|
| Status | Draft |
| Date | 2026-12 |
| Affected requirements | RH5110-003 (changed), RH5110-005 (retired), RH5110-006 (wording follows RH5110-003), RH5403-003 (changed), RH5404-003 (changed), RH5417-003 (changed), FMT-STRUCT-018 and FMT-STRUCT-031 (wording: the RH5110 fix no longer formats a type's body or its semicolon; the formatter does not change), FMT-PIPE-035 (examples: the parts the RH5403 and RH5404 fixes pass; the requirement does not change) |
| Depends on | [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

- **RH5110 changes only the constraint clauses.** The fix puts each `where` clause of the declaration on a line of its own, in the column the formatter gives it, and lays out the constraints inside each clause as the formatter does (RH5110-003). Every other token of the declaration keeps its code. The code in front of the first clause keeps its spacing and its lines: attribute lists, modifiers, name, type parameters, parameters, and base list. The code behind the last clause keeps its code as well: a body, an expression body, or a semicolon. Where that code starts on the line the last clause ends on, it stays behind the clause and moves with it to the clause's new line. Where it starts on a later line, its lines stay as written. So the fix no longer turns an expression body into a block body, puts a brace on its own line, lays out the members or statements of the body, removes a semicolon behind the closing brace, or turns an empty type into a semicolon declaration.
- **RH5110-005 is retired.** It withheld the fix where a comment, a directive, or disabled text stood between a type's closing brace and its semicolon, because formatting the type removed that semicolon. The fix no longer touches the semicolon, so it is offered there and leaves the gap as written.
- **RH5403 keeps the statement's header and the code between its blocks.** The construct's own tokens are now only the braces of its own blocks. The header in front of the first block becomes a part and keeps its code (SHARED-FIX-013), such as `if (Q( a+1 ))` or `while ( a>0 )`, a lambda or an anonymous method in it included. So does the code between two blocks, such as `else` or `else if (Q( a+1 ))`, and the code behind the last block, such as the `while ( a>0 );` of a `do` statement. Only the gaps next to the braces are laid out, as before.
- **RH5404 keeps the declaration's header.** The code in front of the opening brace becomes a part and keeps its code: attribute lists, modifiers, keyword, name, type parameters, parameters, base list, and constraint clauses. An empty type still becomes a semicolon declaration behind its header as written.
- **RH5417 keeps the member's signature and the accessors' code.** The construct's own tokens are now only the braces of the member's own bodies and of its accessor list. The signature in front of the first brace becomes a part, a constructor initializer and a lambda in it included. So does the code of each accessor in front of its body, or the whole accessor where it has no block body. Each accessor still starts a line of its own.
- **A line break that formatting would join inside a header is still joined**, as inside every part (FMT-PIPE-035). A wrap behind a base list's colon is joined, and so is a wrap between `where` and its type parameter. A line break the formatter moves across one token stays: behind the colon of a constructor initializer that ends the parameter list's line, the line break stays in place, where on `main` it moved in front of the colon.
- **New withholding for a rare class.** A header that spans lines is a part that spans lines. Where one of its lines has a tab in front of it, the RH5403, RH5404, and RH5417 fixes are withheld (SHARED-FIX-013, *Withholding*). This is the shared rule applied to the new parts.

What stays:

- Every result in which the header, the signature, or the code around the clauses already reads as the formatter writes it. The braces, members, statements, accessors, and clauses are placed in the same columns as on `main`.
- RH5404-004, the separation of members that share a line (SHARED-FIX-007, RH5110-006, RH5417-003), and the leading trivia of the formatted node (SHARED-FIX-006).
- RH5401, RH5408, RH5412 to RH5416, RH5418, and RH5419. Their diagnostic covers the declaration whose layout the fix gives, so formatting it is not formatting code the diagnostic is not about (RH5401-003, RH5408-005, SHARED-EMPTY-003).

The callers that reach the change are the four code fixes alone, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*). The formatter does not change.

## Why

The maintainer's principle P9: a code fix changes only the code its diagnostic is about, and the layout of the code around it stays (SHARED-FIX-006). Earlier changes left two gaps. RH5110 still formatted the whole declaration that owns the clause. RH5403, RH5404, and RH5417 still laid out the header around the parts that keep their code. [A layout fix changes only its code](../2026-11/fix-layout-scope.md) and [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) left these out for scope and assigned them to thoenissen/Reihitsu#1140. The rule specs stated that wider scope, so narrowing it changes intended behavior and is not a bug fix.

The diagnostics of RH5403, RH5404, and RH5417 are about the lines of a body's braces and of the code between them. RH5110's diagnostic is about where the `where` keywords start. None of them is about the spacing of a header, the column of an attribute list, or the code of a lambda in a condition. Formatting that code hides the correction in an unrelated diff, can undo a layout the author chose, and makes decisions that belong to other rules: RH6001 and the spacing rules, RH5401 and RH5417 for a lambda's body, and RH5404 for a body on the clause's line. The layout-only mode of the formatter (FMT-PIPE-035) already keeps a run of tokens that is no single node, so the header of RH5403, RH5404, and RH5417 is one more part of the same kind.

## Visible output changes

Every change is a code-fix result. The "before" outputs were measured on `main` (93d1ebe) with `scripts/apply-fix.sh`, under LF and CRLF alike. The "after" outputs are derived from the requirements, because the change is not built yet. Each was checked to compile and not to be reported again by its rule.

### 1. RH5110 · the code in front of the clause and the body

```csharp
// input
using System.Collections.Generic;

class C
{
    void  M<T>( List<T>  items ) where T : class
    {
        var count = 0;
        foreach (var item in items)
        {
            count++;
        }
        if (count > 0)
        {
            count--;
        }
    }
}
```

```csharp
// before
using System.Collections.Generic;

class C
{
    void M<T>(List<T> items)
        where T : class
    {
        var count = 0;

        foreach (var item in items)
        {
            count++;
        }

        if (count > 0)
        {
            count--;
        }
    }
}
```

```csharp
// after
using System.Collections.Generic;

class C
{
    void  M<T>( List<T>  items )
        where T : class
    {
        var count = 0;
        foreach (var item in items)
        {
            count++;
        }
        if (count > 0)
        {
            count--;
        }
    }
}
```

### 2. RH5110 · code behind the clause on its line

```csharp
// input
using System;

[Obsolete]  class C<T> where T : class { int  _x  =  1; }

class D
{
    int M<T>() where T : class => 1+2;

    void N()
    {
        int L<T>() where T : class => 1+2;
    }
}
```

```csharp
// before
using System;

[Obsolete]
class C<T>
    where T : class
{
    int _x = 1;
}

class D
{
    int M<T>()
        where T : class
    {
        return 1 + 2;
    }

    void N()
    {
        int L<T>()
            where T : class
        {
            return 1 + 2;
        }
    }
}
```

```csharp
// after
using System;

[Obsolete]  class C<T>
    where T : class { int  _x  =  1; }

class D
{
    int M<T>()
        where T : class => 1+2;

    void N()
    {
        int L<T>()
            where T : class => 1+2;
    }
}
```

RH5404 still reports the body of `C`.

### 3. RH5110 · an opening brace on the clause's line

```csharp
// input
class C<T> where T : class {
    int _x;
}
```

```csharp
// before
class C<T>
    where T : class
{
    int _x;
}
```

```csharp
// after
class C<T>
    where T : class {
    int _x;
}
```

### 4. RH5110 · an empty type, a semicolon behind the closing brace, and a nested type

```csharp
// input
using System;

[Obsolete]  public  sealed  class E<T> where T : class
{
}

class F<T> where T : class
{
    T _x;
};

class G<T> where T : class
{
    enum H { A, B }
}
```

```csharp
// before
using System;

[Obsolete]
public sealed class E<T>
    where T : class;

class F<T>
    where T : class
{
    T _x;
}

class G<T>
    where T : class
{
    enum H
    {
        A,
        B
    }
}
```

```csharp
// after
using System;

[Obsolete]  public  sealed  class E<T>
    where T : class
{
}

class F<T>
    where T : class
{
    T _x;
};

class G<T>
    where T : class
{
    enum H { A, B }
}
```

### 5. RH5110 · a comment in front of the semicolon behind the closing brace — the fix is offered

```csharp
// input
class D<T> where T : class
{
    T _x;
} // c
;
```

Before: the clause is reported, and no code fix is offered (RH5110-005).

```csharp
// after
class D<T>
    where T : class
{
    T _x;
} // c
;
```

### 6. RH5403 · the header, a lambda in it, and the code behind the block of a `do` statement

```csharp
// input
using System;

class C
{
    bool Q(Func<int> f) => f() > 0;

    void M(int a)
    {
        if (Q(() => { return  1; })) { a++; }
        while ( a>0 ) { a--; }
        do { a--; } while ( a>0 );
    }
}
```

```csharp
// before
using System;

class C
{
    bool Q(Func<int> f) => f() > 0;

    void M(int a)
    {
        if (Q(() =>
              {
                  return 1;
              }))
        {
            a++;
        }
        while (a > 0)
        {
            a--;
        }
        do
        {
            a--;
        }
        while (a > 0);
    }
}
```

```csharp
// after
using System;

class C
{
    bool Q(Func<int> f) => f() > 0;

    void M(int a)
    {
        if (Q(() => { return  1; }))
        {
            a++;
        }
        while ( a>0 )
        {
            a--;
        }
        do
        {
            a--;
        }
        while ( a>0 );
    }
}
```

RH5417 still reports the body of the lambda.

### 7. RH5403 · the header of an `else if`

```csharp
// input
class C
{
    bool Q(int x) => x > 0;

    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else if (Q( a+1 )) { a--; }
    }
}
```

```csharp
// before
class C
{
    bool Q(int x) => x > 0;

    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else if (Q(a + 1))
        {
            a--;
        }
    }
}
```

```csharp
// after
class C
{
    bool Q(int x) => x > 0;

    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else if (Q( a+1 ))
        {
            a--;
        }
    }
}
```

The same holds where the reported block is the `if`'s and the `else if` follows it: `if (a > 0) { a++; } else if (Q( a+1 ))` becomes `if (a > 0)`, the block, and `else if (Q( a+1 ))`, where `main` writes `else if (Q(a + 1))`.

### 8. RH5404 · the header

```csharp
// input
using System;

[Obsolete]  public  sealed  class A<T>  :  IDisposable where T:class { public void Dispose() { } }

enum  E  :  int { One, Two }

[Obsolete]  public  class B { }
```

```csharp
// before
using System;

[Obsolete]
public sealed class A<T> : IDisposable
    where T : class
{
    public void Dispose() { }
}

enum E : int
{
    One,
    Two
}

[Obsolete]
public class B;
```

```csharp
// after
using System;

[Obsolete]  public  sealed  class A<T>  :  IDisposable where T:class
{
    public void Dispose() { }
}

enum  E  :  int
{
    One,
    Two
}

[Obsolete]  public  class B;
```

RH5110 still reports the constraint clause of `A`.

### 9. RH5417 · the signature and an accessor's modifiers

```csharp
// input
using System;

class C
{
    int _x;

    public  int  M( int  a ,int b ) { return a; }

    public int N(Func<int> f  =  null) { return  1; }

    public  int  P { get { return _x; }  private  set { _x = value; } }
}
```

```csharp
// before
using System;

class C
{
    int _x;

    public int M(int a, int b)
    {
        return a;
    }

    public int N(Func<int> f = null)
    {
        return  1;
    }

    public int P
    {
        get
        {
            return _x;
        }
        private set
        {
            _x = value;
        }
    }
}
```

```csharp
// after
using System;

class C
{
    int _x;

    public  int  M( int  a ,int b )
    {
        return a;
    }

    public int N(Func<int> f  =  null)
    {
        return  1;
    }

    public  int  P
    {
        get
        {
            return _x;
        }
        private  set
        {
            _x = value;
        }
    }
}
```

### 10. RH5417 · a constructor initializer, a lambda in it, and a colon that ends the parameter list's line

```csharp
// input
using System;

class B
{
    public B(Func<int> f)
    {
    }
}

class C : B
{
    public C() : base(() => {
        return  1; }) { int a = 0; }

    C(string s) :
        this() { }
}
```

```csharp
// before
using System;

class B
{
    public B(Func<int> f)
    {
    }
}

class C : B
{
    public C()
        : base(() =>
               {
                   return 1;
               })
    {
        int a = 0;
    }

    C(string s)
        : this()
    {
    }
}
```

```csharp
// after
using System;

class B
{
    public B(Func<int> f)
    {
    }
}

class C : B
{
    public C() : base(() => {
        return  1; })
    {
        int a = 0;
    }

    C(string s) :
        this()
    {
    }
}
```

The line break behind the colon is one the formatter moves in front of the colon, across one token, so it stays (FMT-PIPE-035, *Joins inside a part*). A wrap that the formatter joins inside the signature is still joined, as before: a colon that already starts its line joins the keyword behind it (`C(int a)⏎        :⏎⏎        base()` becomes `C(int a)⏎        : base()`), and `where⏎            T : class` becomes `where T : class`.

### 11. RH5403, RH5404, RH5417 · a header that spans lines with a tab in front of one of its lines — withheld

```csharp
// input; the whitespace in front of IDisposable is one tab
using System;

class A :
	IDisposable { public void Dispose() { } }
```

```csharp
// before
using System;

class A : IDisposable
{
    public void Dispose() { }
}
```

After: the type is reported, and no code fix is offered (SHARED-FIX-013, *Withholding*). Without the tab, the result is the one `main` gives: the wrap behind the colon is joined.

## Decisions

### Cases decided by the answered pattern P9

The lead decided the cases of sections 1 to 10 by the maintainer's answered pattern P9: "a code fix changes only the code its diagnostic is about; the layout of code around it stays" (maintainer, 2026-10-19, recorded on thoenissen/Reihitsu#1140). Its reason gives exactly one output for each of them: only the clauses, the braces, the statements, and the accessors' lines change, and the rest keeps its code. These cases are rare shapes: none of them occurs in the corpus (`src/`, thoenissen/Scruffy), and none damages code on `main`. The pull request lists them under its review notes.

- **Code behind the last constraint clause on its line** stays behind the clause (section 2). The alternatives were to keep an expression body as an expression body but lay it out, which no rule states, and to keep `main`'s result, which turns the body into a block.
- **A lambda or an anonymous method in a header** keeps its code with the header (section 6). RH5417 still reports its body.

### A rare class: a header that spans lines with a tab in it

A header becomes a part, so SHARED-FIX-013's withholding for a part that spans lines with a tab in front of one of its lines applies to it (section 11). RH5601 reports such a tab, so the input is rare. Withholding is the shared rule's cheap check. Measuring the tab only for a header would be a special case for one kind of part.

### RH5110-005 is retired

The withholding existed only because formatting the whole declaration removed its semicolon and left what stood in front of it outside the formatted code. The fix no longer touches the semicolon, so the special case is deleted, together with the RH5110 mentions in FMT-STRUCT-018 and FMT-STRUCT-031.

### RH5110's withholding for an unsupported shape names a shape inside a clause

RH5110-003 keeps withholding the fix for a shape the formatter refuses inside a clause, such as FMT-UNSUP-009's comma. A refused shape elsewhere in the declaration is not decided by this change; that case is raised as an output question for a rare shape.

## Alternatives considered

- **No change: report that the outputs are specified, and close the issue.** Rejected: the issue's purpose is P9, and both earlier change docs left exactly this narrowing to it.
- **Withhold the fix where formatting the construct would change code outside it.** Rejected: it withholds working fixes for code people commonly write, such as a generic method whose body has no blank line in front of an `if`. Telling those inputs apart would mean predicting what the formatter writes.
- **Keep the RH5110 declaration as the layout-only target, with the code in front of and behind the clauses as parts.** Rejected for the output, not as a way to build it: the gap in front of a part is the formatter's (FMT-PIPE-035). So a body on the clause's line would move its brace to a line of its own, which section 2 decides against.
