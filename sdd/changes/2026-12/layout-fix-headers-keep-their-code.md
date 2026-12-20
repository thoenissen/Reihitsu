# Layout fixes keep the header around the code they lay out

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | RH5110-003 (changed), RH5110-005 (retired), RH5110-006 (wording follows RH5110-003), RH5403-003 (changed), RH5404-003 (changed), RH5417-003 (changed), FMT-STRUCT-018 and FMT-STRUCT-031 (wording: the RH5110 fix no longer formats a type's body or its semicolon; their behavior does not change), FMT-PIPE-035 (examples: the parts the RH5403 and RH5404 fixes pass; a sentence that points to FMT-PIPE-038; the sentence on a tab in a part names the RH5110 fix beside SHARED-FIX-013; the requirement does not change otherwise), FMT-PIPE-038 (added: the layout-only mode can keep every line break inside a part) |
| Depends on | [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) |

## What

- **RH5110 changes only the constraint clauses.** The fix puts each `where` clause of the declaration on a line of its own, in the column the formatter gives it, and lays out the constraints inside each clause as the formatter does (RH5110-003). Every other token of the declaration keeps its code. The code in front of the first clause keeps its spacing and its lines: attribute lists, modifiers, name, type parameters, parameters, and base list, an attribute list that holds several attributes included. The code behind the last clause keeps its code and its lines as well: a body, an expression body, or a semicolon. Both keep every line break, also one that formatting would join, such as a wrapped parameter list (FMT-PIPE-038). The gap in front of that code is laid out as the formatter lays it out: an expression body or a semicolon on the line the last clause ends on stays behind the clause and moves with it to the clause's new line, and a body on a later line starts where the formatter puts it — a blank line in front of its opening brace is removed and the brace stands in the declaration's column, as on `main` — and moves as one piece with that brace. So the fix no longer turns an expression body into a block body, lays out the members or statements of the body, removes a semicolon behind the closing brace, or turns an empty type into a semicolon declaration. One exception stays as on `main`: code in front of or behind the clauses that spans lines, and one of whose later lines would start left of the declaration's line once the code is placed, is laid out as formatting the declaration lays it out, so such an expression body still becomes a block body (FMT-PIPE-035, *A part that cannot keep its lines*).
- **RH5110 is withheld where the body's opening brace stands on the last clause's line.** The formatter starts a line with that brace, so it cannot stay behind a clause the fix moves; the clause is reported, and no code fix is offered.
- **RH5110 stays withheld where the formatter refuses the declaration**, wherever in it the refused shape stands, as on `main`: in a clause, in a gap the fix lays out, or in the code it keeps, such as a comment inside a variable declaration in the body (FMT-UNSUP-004).
- **RH5110-005 is retired.** It withheld the fix where a comment, a directive, or disabled text stood between a type's closing brace and its semicolon, because formatting the type removed that semicolon. The fix no longer touches the semicolon, so it is offered there and leaves the gap as written.
- **RH5403 keeps the statement's header and the code between its blocks.** The construct's own tokens are now only the braces of its own blocks. The header in front of the first block becomes a part and keeps its code (SHARED-FIX-013), such as `if (Q( a+1 ))` or `while ( a>0 )`, a lambda or an anonymous method in it included. So does the code between two blocks, such as `else` or `else if (Q( a+1 ))`, and the code behind the last block, such as the `while ( a>0 );` of a `do` statement. Only the gaps next to the braces are laid out, as before.
- **RH5404 keeps the declaration's header.** The code in front of the opening brace becomes a part and keeps its code: attribute lists, modifiers, keyword, name, type parameters, parameters, base list, and constraint clauses. An empty type still becomes a semicolon declaration behind its header as written.
- **A header keeps its tokens, not only its spacing.** Where formatting rewrites code in a header — splits an attribute list that holds several attributes (FMT-STRUCT-028), puts braces around an `if` or `else` body that is not a block (FMT-STRUCT-001), or removes a trailing comma in an initializer —, the RH5110, RH5403, RH5404, and RH5417 fixes keep that code as written, because it is not the code the diagnostic is about. A parameter list that spans lines in an RH5417 signature keeps its lines.
- **RH5417 keeps the member's signature and the accessors' code.** The construct's own tokens are now only the braces of the member's own bodies and of its accessor list. The signature in front of the first brace becomes a part, a constructor initializer and a lambda in it included. So does the code of each accessor in front of its body, or the whole accessor where it has no block body, and the initializer behind a property's accessor list. Each accessor still starts a line of its own.
- **A line break that formatting would join inside an RH5403, RH5404, or RH5417 header is still joined**, as inside every part of these fixes (FMT-PIPE-035). A wrap behind a base list's colon is joined, and so is a wrap between `where` and its type parameter. The RH5110 fix is the exception: the code around its clauses keeps every line break (FMT-PIPE-038), as the first bullet states. A line break the formatter moves across one token stays: behind the colon of a constructor initializer that ends the parameter list's line, the line break stays in place, where on `main` it moved in front of the colon.
- **New withholding for a rare class.** A header that spans lines is a part that spans lines. Where one of its lines has a tab in front of it, the RH5403, RH5404, and RH5417 fixes are withheld (SHARED-FIX-013, *Withholding*). This is the shared rule applied to the new parts. The RH5110 fix applies the same rule to the code in front of its first clause and to the code behind its last clause, a body included, where either spans lines. The initializer behind an RH5417 property's accessor list is a part as well, so the RH5417 fix is withheld where that initializer spans lines and has a tab in front of a line that moves, or where a line above it that moves, such as a comment line, has a tab in front of it (SHARED-FIX-013, *Withholding*); a one-line initializer on a line of its own with a tab in front of it leaves the fix offered.

What stays:

- Every result in which the header, the signature, or the code around the clauses already reads as the formatter writes it. The braces, members, statements, accessors, and clauses are placed in the same columns as on `main`.
- RH5404-004, the separation of members that share a line (SHARED-FIX-007, RH5110-006, RH5417-003), and the leading trivia of the formatted node (SHARED-FIX-006).
- The RH5110 result for a body on a later line behind a blank line or in another column than the declaration's: the blank line is removed and the body moves to the declaration's column, as on `main` (`class C<T> where T : class⏎⏎{` becomes `class C<T>⏎    where T : class⏎{`; a method's `{` and `}` in column 8 move to column 4). Only the code in front of the clause and inside the body keep their code where `main` changed them.
- RH5403 joins inside the header, as on `main`: `foreach (var x⏎    in xs)` becomes `foreach (var x in xs)`, `if (o is >⏎    1)` becomes `if (o is > 1)`, and `while (i > 0)⏎    ;` becomes `while (i > 0);` (`VerifyFixJoinsTheNewGapsOfTheStatementsHeader` holds). So does the RH5417 join of a colon that starts its line (`VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine` holds).
- RH5401, RH5408, RH5412 to RH5416, RH5418, and RH5419. Their diagnostic covers the declaration whose layout the fix gives, so formatting it is not formatting code the diagnostic is not about (RH5401-003, RH5408-005, SHARED-EMPTY-003).

The callers that reach the change are the four code fixes alone, applied in the IDE through the analyzer package (`sdd/policy.md`, *Supported inputs*). The formatter gains one requirement, FMT-PIPE-038: a variant of the layout-only mode in which the parts keep every line break, which only the RH5110 fix asks for. No other formatter requirement changes, and whole-document formatting and the CLI give the same output as before. The formatter's code changes as well: in the layout-only mode, a structural transform of the target must leave the code of a part alone also where the part is a run of the target's own tokens, as FMT-PIPE-035 already requires.

## Why

The maintainer's principle P9: a code fix changes only the code its diagnostic is about, and the layout of the code around it stays (SHARED-FIX-006). Earlier changes left two gaps. RH5110 still formatted the whole declaration that owns the clause. RH5403, RH5404, and RH5417 still laid out the header around the parts that keep their code. [A layout fix changes only its code](../2026-11/fix-layout-scope.md) and [Layout fixes keep the code of the parts inside the construct they lay out](layout-fix-parts-keep-their-code.md) left these out for scope and assigned them to thoenissen/Reihitsu#1140. The rule specs stated that wider scope, so narrowing it changes intended behavior and is not a bug fix.

The diagnostics of RH5403, RH5404, and RH5417 are about the lines of a body's braces and of the code between them. RH5110's diagnostic is about where the `where` keywords start. None of them is about the spacing of a header, the column of an attribute list, or the code of a lambda in a condition. Formatting that code hides the correction in an unrelated diff, can undo a layout the author chose, and makes decisions that belong to other rules: RH6001 and the spacing rules, RH5401 and RH5417 for a lambda's body, and RH5404 for a body on the clause's line. The layout-only mode of the formatter (FMT-PIPE-035) already keeps a run of tokens that is no single node, so the header of RH5403, RH5404, and RH5417 is one more part of the same kind.

## Visible output changes

Every change is a code-fix result. The "before" outputs were measured on `main` (93d1ebe for sections 1 to 11, 035a71b for sections 12 to 15, for the second input of section 1, for the second and third inputs of section 2, for the RH5110 and RH5417 inputs of section 11, and for the second and third inputs of section 15) with `scripts/apply-fix.sh`, under LF and CRLF alike. The "after" outputs are derived from the requirements, because the change is not built yet. Each was checked to compile and not to be reported again by its rule. Under each section, *Tests* names the existing tests whose expectation the section changes; a test not named keeps its expectation, apart from a retag.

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

The code in front of the clause and the body keep their lines also where formatting would join a line break inside them (FMT-PIPE-038):

```csharp
// input
using System;

class A : Attribute
{
}

class C
{
    void P<T>([A]
        int a, T b) where T : class
    {
        M(
            1, 2);
    }

    void M(int x, int y)
    {
    }
}
```

```csharp
// before
using System;

class A : Attribute
{
}

class C
{
    void P<T>([A] int a, T b)
        where T : class
    {
        M(1, 2);
    }

    void M(int x, int y)
    {
    }
}
```

```csharp
// after
using System;

class A : Attribute
{
}

class C
{
    void P<T>([A]
        int a, T b)
        where T : class
    {
        M(
            1, 2);
    }

    void M(int x, int y)
    {
    }
}
```

Tests (`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests`): `VerifyFixJoinsTheWrappedParameterListOfAnIndexerOfTheType` and `VerifyFixesOfTwoTypesJoinTheWrappedParameterListsOfTheirIndexers` join the wrapped parameter list of an indexer in the type's body today; each now keeps it, and its later line keeps its offset. `VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList` joins the line break behind `[A]` in the method's parameter list today; it now keeps it.

### 2. RH5110 · an expression body behind the clause on its line

```csharp
// input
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

An expression body that spans lines moves with the clause as one piece, while its later lines stay right of the declaration's line:

```csharp
// input
class C
{
    int M<T>() where T : class => Foo(1,
                                      2);

    int Foo(int a, int b) => a;
}
```

```csharp
// before
class C
{
    int M<T>()
        where T : class
    {
        return Foo(1,
                   2);
    }

    int Foo(int a, int b) => a;
}
```

```csharp
// after
class C
{
    int M<T>()
        where T : class => Foo(1,
                               2);

    int Foo(int a, int b) => a;
}
```

Where a later line of such a body would start left of the declaration's line once the body moves, the body is laid out as formatting the declaration lays it out, as on `main`, and the output does not change (RH5110-003, *Code that cannot keep its lines*; FMT-PIPE-035, *A part that cannot keep its lines*). Here `2);` would land in column 1, left of column 4:

```csharp
// input
class C
{
    int M<T>() where T : class => Foo(1,
        2);

    int Foo(int a, int b) => a;
}
```

```csharp
// before and after
class C
{
    int M<T>()
        where T : class
    {
        return Foo(1,
                   2);
    }

    int Foo(int a, int b) => a;
}
```

The same holds for code in front of the clause with a later line written left of the declaration's line, such as `void P<T>(int a,` with `int b)` in column 0: that code is laid out as on `main` (`int b)` under `int a`), and the body keeps its code.

Tests: none.

### 3. RH5110 · an opening brace on the clause's line — withheld

```csharp
// input
using System;

[Obsolete]  class C<T> where T : class { int  _x  =  1; }

class E<T> where T : class {
    T _x;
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

class E<T>
    where T : class
{
    T _x;
}
```

After: the clauses are reported, and no code fix is offered (RH5110-003, decision 7 below). This holds also where the brace stands behind a comment on that line, and where the declaration shares its line with another member (SHARED-FIX-007).

Tests: `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass`, `VerifyFixOfNestedClassRemovesItsSemicolon`, and `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment` (`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests`) expect a fix today; each input has the body's `{` on the clause's line, so each becomes a test that no code fix is offered.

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

RH5404 still reports the enum `H`.

Tests (`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests`): `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass`, `VerifySpecificationExampleOfCommentBehindTheSemicolonIsFixed`, `VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix`, and `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` now keep the semicolon behind the closing brace (in the last one, the semicolon behind the nested class `I`); `VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine` keeps `enum E { A, B }` on its line; `FixSplitsACombinedFieldBehindARegionOfTheConstrainedType` keeps `private int _a, _b;`.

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

Tests (`RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests`): `VerifyNoFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon`, `VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `VerifySpecificationExampleOfLineCommentBehindTheBraceIsReportedWithoutCodeFix`, `VerifySpecificationExampleOfBlockCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `VerifySpecificationExampleOfDirectiveInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix`, and `VerifyBlockCommentInFrontOfTheSemicolonOfAnExtensionBlockIsReportedWithoutCodeFix` expect no code fix today; each now gets the fix, which moves the clause and leaves everything behind it as written. Their tag RH5110-005 becomes RH5110-003. The other tests tagged RH5110-005 keep their expectation and are only retagged: `VerifyFixIsOfferedForAClassWithoutBracesWithACommentInFrontOfItsSemicolon`, `VerifyFixIsOfferedForANestedClassWithoutBracesWithACommentInFrontOfItsSemicolon`, `VerifyFixIsOfferedForARecordWithoutBracesWithADirectiveInFrontOfItsSemicolon`, `VerifyFixIsOfferedForAClassWithoutBracesWithDisabledTextInFrontOfItsSemicolon`, and `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests.VerifySpecificationExampleOfKeptSemicolonOfANestedClassIsFixed`. The tests of section 4 that carry the tag are retagged too. The two tests of `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests` in `Reihitsu.Core.Test` that carry it test the utility, not the fix: they are retagged to the requirement the utility still serves, or removed with it if the utility loses its last caller.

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

Tests: `VerifyFixWritesTheSpaceInFrontOfTheInOfAForEachBehindADeconstruction` (`RH5403StatementMustNotBeOnSingleLineAnalyzerTests`) now keeps the header `foreach (var (c, d)in ps)` as written, under LF and CRLF.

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

A header of an `else if` that spans lines keeps its lines: in `else if (N(1,⏎                2)) { a--; }`, `main` aligns `2))` under `1`, and the fix now leaves it in its column, because the header is a part that moves with its first token, which keeps its column.

Tests: `FixOfAnElseIfWithAWrappedConditionKeepsTheAnchoredLineAndPutsTheBracesUnderTheElse` (`RH5403StatementMustNotBeOnSingleLineAnalyzerTests`) expects `2))` under `1` in column 19 today; it now stays in column 16, while the braces and the body stay under the `else`. The test pins FMT-PIPE-036's anchored line, which the formatter keeps doing when it formats the `if` itself; that coverage moves to a test of the formatter.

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

Tests: none; section 13 names the one RH5404 test whose header holds an attribute list.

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

Tests: none.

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

Tests (`RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests`): `VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere` now keeps `C(string s) :` with `this(1)` on the line below it, and still joins `where T : class`; `VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt` now keeps `C(string s) : // c` with `this(1)` on the line below it, where `main` writes `: // c` on a line of its own. `VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine` keeps its expectation.

### 11. RH5403, RH5404, RH5417, RH5110 · a header that spans lines, RH5110's body, or RH5417's initializer, with a tab in front of one of its lines — withheld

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

The RH5110 fix is withheld in the same way where the code in front of its first clause or the code behind its last clause spans lines and has a tab in front of a line that moves (RH5110-003):

```csharp
// input; the whitespace in front of U> and of T _x; is one tab
class C<T,
	U> where T : class
{
}

class D<T> where T : class
{
	T _x;
}
```

```csharp
// before
class C<T, U>
    where T : class;

class D<T>
    where T : class
{
    T _x;
}
```

After: both clauses are reported, and no code fix is offered. A tab in front of a line that keeps its column, such as a `#pragma` line in the body, leaves the fix offered, and the line keeps its tab.

The RH5417 fix is withheld in the same way where the initializer behind a property's accessor list spans lines and has a tab in front of a line that moves, and where a line above the initializer that moves has a tab in front of it (SHARED-FIX-013, *Withholding*; section 15):

```csharp
// input; the whitespace in front of 1,  2 and of // c is one tab
using System.Collections.Generic;

class C
{
    public List<int> P { get { return field; } } = new List<int>
    {
	1,  2
    };

    public int Q { get { return field; } }
	// c
    =  5;
}
```

```csharp
// before
using System.Collections.Generic;

class C
{
    public List<int> P
    {
        get
        {
            return field;
        }
    } = new List<int>
        {
            1,
            2
        };

    public int Q
    {
        get
        {
            return field;
        }
    }

        // c
        = 5;
}
```

After: both bodies are reported, and no code fix is offered. A one-line initializer on a line of its own with a tab in front of it leaves the fix offered, because a part on one line withholds nothing for its first line and nothing stands above it: `public int P { get { return field; } }⏎→=  5;` becomes the layout of section 15, ending in `} =  5;`.

Tests: none.

### 12. RH5403 · an embedded statement that is not a block, and a trailing comma in the header

```csharp
// input
class C
{
    bool Q(int[] xs) => xs.Length > 0;

    void M(int a)
    {
        if (a > 0) { a++; } else a--;
    }

    void N(int a)
    {
        if (a > 1) a++; else { a--; }
    }

    void O(int a)
    {
        if (a > 2) { a++; } else if (a < 0) a--;
    }

    void P(int a)
    {
        if (Q(new[] { 1, 2, })) { a++; }
    }
}
```

```csharp
// before
class C
{
    bool Q(int[] xs) => xs.Length > 0;

    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else
        {
            a--;
        }
    }

    void N(int a)
    {
        if (a > 1)
        {
            a++;
        }
        else
        {
            a--;
        }
    }

    void O(int a)
    {
        if (a > 2)
        {
            a++;
        }
        else if (a < 0)
        {
            a--;
        }
    }

    void P(int a)
    {
        if (Q(new[] { 1, 2 }))
        {
            a++;
        }
    }
}
```

```csharp
// after
class C
{
    bool Q(int[] xs) => xs.Length > 0;

    void M(int a)
    {
        if (a > 0)
        {
            a++;
        }
        else a--;
    }

    void N(int a)
    {
        if (a > 1) a++; else
        {
            a--;
        }
    }

    void O(int a)
    {
        if (a > 2)
        {
            a++;
        }
        else if (a < 0) a--;
    }

    void P(int a)
    {
        if (Q(new[] { 1, 2, }))
        {
            a++;
        }
    }
}
```

RH5405 still reports `a--;` in `M` and `O` and `a++;` in `N`.

Tests: none.

### 13. RH5404, RH5417, RH5110 · an attribute list that holds several attributes

```csharp
// input
using System;

[Obsolete, Serializable] public class A { public int X; }

class D
{
    [Obsolete, CLSCompliant(false)] public int M() { return 1; }
}

[Obsolete, Serializable] class C<T> where T : class
{
    T _x;
}
```

```csharp
// before; RH5404 on A, RH5417 on M, RH5110 on C
using System;

[Obsolete]
[Serializable]
public class A
{
    public int X;
}

class D
{
    [Obsolete]
    [CLSCompliant(false)]
    public int M()
    {
        return 1;
    }
}

[Obsolete]
[Serializable]
class C<T>
    where T : class
{
    T _x;
}
```

```csharp
// after
using System;

[Obsolete, Serializable] public class A
{
    public int X;
}

class D
{
    [Obsolete, CLSCompliant(false)] public int M()
    {
        return 1;
    }
}

[Obsolete, Serializable] class C<T>
    where T : class
{
    T _x;
}
```

Tests: `FixOfSingleLineUnionSplitsItsAttributeListAsTheFormatterDoes` (`RH5404ElementMustNotBeOnSingleLineAnalyzerTests`) expects `[Serializable]`, `[Obsolete]`, and `union U(int, string)` on three lines today; it now keeps `[Serializable, Obsolete] union U(int, string)` on one line, with the braces and the member below it.

### 14. RH5417 · a parameter list that spans lines

```csharp
// input
class C
{
    public int M(int a,
                    int b) { return a; }
}
```

```csharp
// before
class C
{
    public int M(int a,
                 int b)
    {
        return a;
    }
}
```

```csharp
// after
class C
{
    public int M(int a,
                    int b)
    {
        return a;
    }
}
```

Tests: none.

### 15. RH5417 · the initializer behind a property's accessor list

```csharp
// input
class C
{
    public int P { get { return field; } set { field = value; } }  =  5;
}
```

```csharp
// before
class C
{
    public int P
    {
        get
        {
            return field;
        }
        set
        {
            field = value;
        }
    } = 5;
}
```

```csharp
// after
class C
{
    public int P
    {
        get
        {
            return field;
        }
        set
        {
            field = value;
        }
    } =  5;
}
```

The initializer keeps its code; the gap in front of it, behind the accessor list's closing brace, is laid out as before.

An initializer that spans lines moves as one piece with its `=`, so its later lines keep their offset to it:

```csharp
// input
using System.Collections.Generic;

class C
{
    public List<int> P { get { return field; } } = new List<int>
                                                       {
                                                           1,  2
                                                       };
}
```

```csharp
// before
using System.Collections.Generic;

class C
{
    public List<int> P
    {
        get
        {
            return field;
        }
    } = new List<int>
        {
            1,
            2
        };
}
```

```csharp
// after
using System.Collections.Generic;

class C
{
    public List<int> P
    {
        get
        {
            return field;
        }
    } = new List<int>
            {
                1,  2
            };
}
```

Where a later line of the initializer would start left of the member's line once the `=` moves behind the closing brace, the initializer cannot keep its lines and is laid out as formatting lays it out (FMT-PIPE-035, *A part that cannot keep its lines*), as on `main`:

```csharp
// input
using System.Collections.Generic;

class C
{
    public List<int> P { get { return field; } } = new List<int>
    {
        1,  2
    };
}
```

Before and after: the "before" of the previous input, `1,` and `2` on lines of their own.

Tests: none.

## Decisions

### Cases decided by the answered pattern P9

The lead decided the cases of sections 1, 2, 4 to 10, and 12 to 15 by the maintainer's answered pattern P9: "a code fix changes only the code its diagnostic is about; the layout of code around it stays" (maintainer, 2026-10-19, recorded on thoenissen/Reihitsu#1140). Its reason gives exactly one output for each of them: only the clauses, the braces, the statements, and the accessors' lines change, and the rest keeps its code. These cases are rare shapes: none of them occurs in the corpus (`src/`, thoenissen/Scruffy), and none damages code on `main`. The pull request lists them under its review notes.

- **An expression body or a semicolon behind the last constraint clause on its line** stays behind the clause (section 2). The alternatives were to keep an expression body as an expression body but lay it out, which no rule states, and to keep `main`'s result, which turns the body into a block.
- **A lambda or an anonymous method in a header** keeps its code with the header (section 6). RH5417 still reports its body, and no longer gets it laid out as a side effect of the RH5403 fix; the RH5417 fix offers nothing for a lambda's body, so formatting the document or an edit by hand removes that diagnostic, which is a supported end state (`sdd/policy.md`, *Code-fix coverage*).

### A header keeps the code the formatter rewrites

The new requirements make the header a part, and a part keeps its code, its tokens included (FMT-PIPE-035). So an attribute list that holds several attributes stays one list, a body of an `if` or `else` that is not a block gets no braces, and a trailing comma in an initializer in a header stays (sections 12 and 13). No requirement changes for this; the sections list the outputs the requirements already give. The alternative was to lay out a header whose code a structural rewrite changes as formatting lays it out, as on `main`; it would add a third exception to SHARED-FIX-013 beside the tab and the fallback left of the target, for a rare shape.

### RH5110 is withheld where the body's opening brace stands on the last clause's line

Decided by the lead as a rare shape (section 3): no occurrence in the corpus, and no damage either way. The gap in front of the code behind the last clause is the formatter's, as the gap in front of every part is (FMT-PIPE-035), and the formatter starts a line with that brace (FMT-BREAK-002), so the brace cannot stay behind a clause the fix moves. Keeping it there would need a gap no entry point keeps, new machinery for a rare class (`sdd/policy.md`, *Special cases do not grow the source*). An expression body and a semicolon on the clause's line stay behind it under the same gap rule, so only the brace needs the withholding; the check reads only whether the brace stands on the line the last clause ends on.

### The gap in front of RH5110's body is laid out as the formatter lays it out

Decided by the lead as a rare shape: a body on a later line behind a blank line, or with its opening brace in another column than the declaration's, moves to the line and column the formatter gives it, as on `main`; its code is kept, and it moves as one piece with its brace. Other rules report the blank line and the misplaced brace, and this is the gap rule every SHARED-FIX-013 fix follows, so it needs nothing new. The alternative, keeping those lines as written, needs the kept gap the previous decision refuses. A body on the next line in the declaration's column, the common case, gives the same result either way.

### RH5110-005 is retired

The withholding existed only because formatting the whole declaration removed its semicolon and left what stood in front of it outside the formatted code. The fix no longer touches the semicolon, so the special case is deleted, together with the RH5110 mentions in FMT-STRUCT-018 and FMT-STRUCT-031.

### RH5110 stays withheld for a shape the formatter refuses anywhere in the declaration

Decided by the lead as a rare shape: a comment or a directive the formatter refuses is rare, and nothing is damaged either way. The fix is withheld wherever in the declaration the refused shape stands, as on `main`: in a clause, in a gap the fix lays out, and in the code it keeps (SHARED-FIX-010). This was first decided the other way, to offer the fix where the shape stands only in the code the fix keeps. Building it showed that the formatter refuses the whole target of the layout-only mode, its parts included, so offering the fix would need a precheck that refuses only outside the parts, and phases that run on a refused shape inside a part; a phase that moved such trivia out of a part onto a token of the target would leave it twice, and showing that none does is more than a cheap check (`sdd/policy.md`, *Special cases do not grow the source*). No visible output changes: the fix stays withheld for these inputs, as on `main`.

### The code around RH5110's clauses keeps every line break

RH5110-003 keeps the code in front of the first clause and the code behind the last one with their lines, also where formatting would join a line break inside them (section 1). The layout-only mode joins such line breaks inside every part (FMT-PIPE-035), which suits the parts of the RH5403, RH5404, and RH5417 fixes: they are pieces of the construct whose layout the diagnostic is about. The parts of the RH5110 fix are the whole code around the clauses, a type's every member included, so a join there formats code far from the clause. The formatter therefore gains FMT-PIPE-038, a variant of the mode in which the parts keep every line break, and the RH5110 fix asks for it. It changes no other caller's output.

### A rare class: a header that spans lines with a tab in it

A header becomes a part, so SHARED-FIX-013's withholding for a part that spans lines with a tab in front of one of its lines applies to it (section 11). The code around RH5110's clauses is laid out in the same mode, so the RH5110 fix applies the same check to it, its body included; without it, the formatter would count the tab as one column and write it as a space or lay the line out (section 11). RH5601 reports such a tab, so the input is rare. Withholding is the shared rule's cheap check. The initializer behind an RH5417 property's accessor list is a part too, so the same check reads its lines and the lines above it (section 11). Measuring the tab only for a header would be a special case for one kind of part.

### Code around RH5110's clauses that cannot keep its lines is laid out as on `main`

Decided by the lead as a rare shape: no constraint clause stands on its declaration's line in the corpus, and nothing is damaged. Where the code in front of the first clause or behind the last one spans lines and a later line of it would start left of the declaration's line, that code is laid out as formatting lays it out, the fallback every part of the layout-only mode has (FMT-PIPE-035, *A part that cannot keep its lines*), so a wrapped expression body that moves with the clause still becomes a block body, as on `main` (section 2). The alternative, keeping such a body as an expression body with its later line moved left of the declaration, would put code left of the declaration it belongs to, which formatting the document moves again.

### RH5403-003 no longer names `catch` and `finally` blocks

RH5403 reports no block of a `try` statement and no block of a switch section (SHARED-BLOCK-001), so a `try` statement is never the construct the fix lays out. The requirement's list of a statement's own blocks drops the `catch` and `finally` clauses, and its examples of code between two blocks drop `catch (Exception e)`. This changes no output.

## Alternatives considered

- **No change: report that the outputs are specified, and close the issue.** Rejected: the issue's purpose is P9, and both earlier change docs left exactly this narrowing to it.
- **Withhold the fix where formatting the construct would change code outside it.** Rejected: it withholds working fixes for code people commonly write, such as a generic method whose body has no blank line in front of an `if`. Telling those inputs apart would mean predicting what the formatter writes.
- **RH5110 joins inside the code around its clauses, as the RH5403, RH5404, and RH5417 fixes join inside their parts.** Rejected: the parts of RH5110 hold a type's every member, so the fix would join a wrapped parameter list or argument list anywhere in the type's body, code the diagnostic is not about, where a wrapped list is code people commonly write.
- **Offer RH5110 where the formatter refuses a shape only in the code the fix keeps.** Rejected: the formatter refuses the layout-only target as a whole, and narrowing that refusal for a rare input needs more than a cheap check (decisions above).
- **Keep the code behind RH5110's last clause on its lines, the gap in front of it included.** Rejected: the gap in front of a part is the formatter's (FMT-PIPE-035), and keeping it would need a capability no entry point has. The fix is withheld for a brace on the clause's line instead, and lays the gap out otherwise (decisions above).
