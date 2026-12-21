# A head's keywords, a range's `..`, and a declaration's `;` join the code next to them

| | |
|---|---|
| Status | Accepted |
| Date | 2026-12 |
| Affected requirements | FMT-BREAK-009, FMT-BREAK-015, FMT-BREAK-022, FMT-BREAK-024, FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-070, FMT-BREAK-071, FMT-BREAK-072, FMT-UNSUP-012, FMT-UNSUP-013, FMT-UNSUP-017, FMT-DOC-003, FMT-SPACE-001, FMT-SPACE-014, FMT-STRUCT-015, FMT-INDENT-034, RH5110-003, RH5401-003, RH5401-004, RH5419-003, RH5419-004, RH5113-001, RH5408-005, SHARED-GETONLY-003 |

## What

The line-break phase joins three more kinds of line break that leave a token alone on its line. Each join removes the line breaks, and the blank lines with them, and writes the minimal separator (FMT-BREAK-031); the spacing phase then decides the gap's spaces as on any line.

- **The keywords of a statement's or a directive's head (FMT-BREAK-070).** The second keyword of `yield return`, `yield break`, `goto case`, `goto default`, `extern alias`, `global using`, `using static`, and `using unsafe` joins the first, and what the head works on joins its last keyword: the label or the value of a `goto` (`goto L;`, `goto case 2;`), the alias of an extern alias directive, and the name a using directive imports or the name of its alias (`using⏎System.Text;`, `using⏎X = …`). A comment, a directive, or disabled text in these gaps is refused (FMT-UNSUP-017), on any line.
- **A range's `..` (FMT-BREAK-071).** The `..` of a range expression joins the last token of its left operand and the first token of its right operand, wherever the range stands — behind `=`, in parentheses, in an argument, in an element access, also behind a postfix `++`, `--`, or `!`. Behind the join, the spacing phase writes the range tight (FMT-SPACE-040). A comment, a directive, or disabled text on either side of the `..` is refused, on any line.
- **A spread element's or a slice pattern's `..` (FMT-BREAK-072).** The element or the pattern behind the `..` joins it: `..⏎xs` becomes `..xs`, `..⏎var rest` becomes `..var rest`, and the opening brace of a property pattern or the opening parenthesis of a parenthesized pattern spanning several lines joins it as well (`.. {`, `..(`), which FMT-BREAK-022 starts on a line of its own behind `is` and `not`. The list itself keeps its layout. A comment, a directive, or disabled text behind the `..` is refused, on any line.
- **A declaration's or a directive's `;` (FMT-BREAK-009, FMT-BREAK-051).** Besides the `;` of a field, an event field, a delegate, and a property with an initializer, the `;` that ends a using directive, an extern alias directive, a file-scoped namespace, a method, a constructor, a finalizer, an operator, or a conversion operator without a body, a type declared with a `;`, an accessor without a body, and the expression body of a property, an indexer, or an accessor joins the line of the token in front of it. A local function without a body is a statement, so FMT-BREAK-051 joins its `;`. The line break joined in front of an accessor's `;` does not decide the accessor list's layout (FMT-BREAK-024), so `int S { [Obsolete] get⏎; set; }` stays on one line. A comment in front of such a `;` is refused (FMT-UNSUP-017), on any line, also in front of a property's initializer's `;`, an accessor's `;`, and the `;` behind a property's, an indexer's, or an accessor's expression body; a directive or disabled text there stays supported, the join is refused across it (FMT-BREAK-001), and the `;` keeps its line below it, as in front of a statement's `;`.

The `;` behind the closing brace of a type, an enum, or a namespace is not joined: the formatter removes it (FMT-STRUCT-031). An empty statement's `;` keeps its line (FMT-BREAK-051). `else⏎if` is not a pair of keywords: the `if` is a statement of its own, and its line break stays.

## Why

Issues thoenissen/Reihitsu#2103, thoenissen/Reihitsu#2104, and thoenissen/Reihitsu#2108 each name a token the formatter leaves alone on a continuation line: the `return` or `break` of a `yield` statement, a range's `..`, and the `;` of a member or a directive. The phase already joins such a token in many gaps — a statement's `;`, a prefix or postfix operator, a relational pattern's value, a `foreach`'s `in`, a name's `.`, an array rank specifier, a query keyword — for one cause: a token alone on its line reads as the start of something new, which it is not. The maintainer answered each issue's question and its neighbours with the join (questions 1, 2, 4, 5, and 7), and declared the comments and directives in the joined gaps unsupported (questions 3, 6, and 8), as for the gaps joined before.

No analyzer rule reports a split `yield return`, a range's `..` on its own line, or the `;` of a method without a body on its own line. RH5113 reports the `;` of a field, an event field, a delegate, and a property with an initializer, and keeps its scope. The formatter does more than the analyzers here, which `sdd/README.md` (*The formatter may do more than the analyzers*) allows.

## Visible output changes

The formatter's output changes, and with it the output of the CLI and the Playground; their options and exit codes do not change, and the CLI reports the newly refused files with the reasons below. The results of the code fixes that format a node holding one of these gaps change as listed under each item. RH5113's rule page drops the clause that says the semicolon of an expression-bodied property is left where it is (question 14).

### `yield`, `goto`, and a directive's head keywords on two lines are joined (questions 1 and 2)

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        switch (x)
        {
            case 1:
                goto
                    case 2;
            case 2:
                goto

                    default;
            default:
                break;
        }

        yield
            return 1;
        yield
            break;
    }
}
```

Before: unchanged, except that the first two switch sections get braces, because each spans several lines:

```csharp
            case 1:
                {
                    goto
                        case 2;
                }

            case 2:
                {
                    goto

                        default;
                }

            default:
                break;
```

After:

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M(int x)
    {
        switch (x)
        {
            case 1:
                goto case 2;
            case 2:
                goto default;
            default:
                break;
        }

        yield return 1;
        yield break;
    }
}
```

```csharp
extern
    alias Foo;
global
    using System;
using
    static System.Math;
using
    X = System.Text;

class C
{
    double _a = Abs(Math.PI);
    X.StringBuilder _b = new X.StringBuilder();
}
```

Before: unchanged, except that `alias Foo;` moves to column 0 and blank lines separate the groups.

After:

```csharp
extern alias Foo;
global using System;

using static System.Math;

using X = System.Text;

class C
{
    double _a = Abs(Math.PI);
    X.StringBuilder _b = new X.StringBuilder();
}
```

`using⏎unsafe P = int*;` and `global using⏎unsafe P = int*;` give `using unsafe P = int*;` and `global using unsafe P = int*;`; before, both stayed as written (the answered pattern of question 2: `using unsafe` is a keyword pair of the directive's head).

Code fixes: a fix that formats a statement or a member holding such a gap through the formatter writes the joined line in its result. RH7207 moves the using directives it reorders with their text as written, so its result keeps `using⏎    static System.Math;` and does not change. The switch-case brace phase no longer braces a section whose only multi-line statement was such a `goto`.

### A comment or directive between those keywords is refused (question 3)

```csharp
using System.Collections.Generic;

class C
{
    IEnumerable<int> M()
    {
        yield // c
            return 1;
        yield /* c */ break;
    }
}
```

Before: unchanged.

After: the input unchanged, and the file is refused:

```text
error: <path>(7,15): unsupported syntax: a comment or directive between the keywords of yield return, yield break, goto case, or goto default. The file was left unchanged.
```

A comment or a directive between the keywords of a using directive or an extern alias directive, or in front of a using alias's name (`extern /* c */ alias Foo;`, `using /* c */ static System.Math;`, `using /* c */ X = System.Text;`), is refused alike, with its own reason (question 10). Every code fix whose formatted node holds such a comment is no longer offered on that code (SHARED-FIX-010).

### A range's `..` on its own line or wrapped is joined tight (question 4)

```csharp
using System;

class C
{
    void M(int[] xs, int i, int j)
    {
        var r = 1
            ..
            2;
        var a = 1
            ..2;
        var b = 1..
            2;
        var c = ..
            2;
        var d = 1
            ..;
        var e = (1
            ..
            2);
        var f = xs[i++
            ..j];
        Range g = i!
            ..j;
    }
}
```

Before: unchanged, except that `..j];` in `f` stands under `i++`.

After:

```csharp
using System;

class C
{
    void M(int[] xs, int i, int j)
    {
        var r = 1..2;
        var a = 1..2;
        var b = 1..2;
        var c = ..2;
        var d = 1..;
        var e = (1..2);
        var f = xs[i++..j];
        Range g = i!..j;
    }
}
```

The rows `f` and `g` are the answered pattern of question 4 ("in every wrapped position"): a range inside an element access was joined before only where no postfix operator ended its left operand. Ranges inside an argument list or an element access without such an operator (`N(1⏎..⏎2)`, `xs[1⏎..⏎2]`) were joined before and keep their output.

Code fixes: a fix that formats an expression holding such a range through the formatter writes the joined range in its result. No rule reports the inputs above.

### A spread element's and a slice pattern's `..` joins what follows (question 5)

```csharp
class C
{
    void M(int[] xs, int[] o)
    {
        int[] g = [1, ..
            xs];
        var h = o is [1, ..
            var rest];
    }
}
```

Before:

```csharp
class C
{
    void M(int[] xs, int[] o)
    {
        int[] g = [
                      1,
                      ..
                          xs
                  ];
        var h = o is [
                         1,
                         ..
                             var rest
                     ];
    }
}
```

After:

```csharp
class C
{
    void M(int[] xs, int[] o)
    {
        int[] g = [
                      1,
                      ..xs
                  ];
        var h = o is [
                         1,
                         ..var rest
                     ];
    }
}
```

Code fixes: RH5305 formats the collection expression it reports; on `g`, its result before was

```csharp
        int[] g = [
                      1,
                      ..
            xs
                  ];
```

and after is the formatted `g` above. RH5306 does not report the list pattern `h`.

### A comment or directive next to a range's or a spread's `..` is refused (question 6)

```csharp
class C
{
    void M(int[] xs)
    {
        var r = 1 /* c */ ..2;
        var s = 1.. // c
            2;
        int[] t = [.. /* c */ xs];
    }
}
```

Before: `1 /* c */..2` loses the space in front of the `..`; the rest unchanged.

After: the input unchanged, and the file is refused:

```text
error: <path>(5,19): unsupported syntax: a comment or directive next to the .. of a range. The file was left unchanged.
```

A comment next to a range's `..` inside an element access (`xs[i /* c */ ..j]`), which the formatter kept before, is refused alike (the answered pattern of question 6: a range in an element access is a range like any other). A comment behind the `..` of a spread element or a slice pattern (`[.. /* c */ xs]`) is refused with its own reason (question 10). Every code fix whose formatted node holds such a comment — such as RH5305 on the collection expression that holds it — is no longer offered on that code (SHARED-FIX-010).

### A declaration's or a directive's `;` on its own line is joined (question 7)

```csharp
extern alias Foo
    ;
using System
    ;

namespace N
    ;

abstract class C
{
    public abstract void M()
        ;

    public extern C()
        ;

    extern ~C()
        ;

    public static extern C operator -(C c)
        ;

    public static extern implicit operator int(C c)
        ;

    public abstract void G<T>()
        where T : class
        ;

    public int P => 1
        ;

    public int this[int i] => i
        ;

    public event Action E
    {
        add => M()
            ;
        remove => M()
            ;
    }

    void L()
    {
        static extern void X()
            ;
    }
}

interface I
{
    void N()
        ;
}

partial class D
{
    partial void O()
        ;
}

record R(int X)
    ;

record struct S(int Y)
    ;

class F : D
    ;
```

Before: unchanged, except that the first `;` moves to column 0.

After:

```csharp
extern alias Foo;
using System;

namespace N;

abstract class C
{
    public abstract void M();

    public extern C();

    extern ~C();

    public static extern C operator -(C c);

    public static extern implicit operator int(C c);

    public abstract void G<T>()
        where T : class;

    public int P => 1;

    public int this[int i] => i;

    public event Action E
    {
        add => M();
        remove => M();
    }

    void L()
    {
        static extern void X();
    }
}

interface I
{
    void N();
}

partial class D
{
    partial void O();
}

record R(int X);

record struct S(int Y);

class F : D;
```

The `;` of an accessor without a body in an accessor list laid out over several lines joins its keyword alike; before, it kept its line (the answered pattern of question 7, whose reason holds for every `;` that ends a declaration):

```csharp
using System;

class C
{
    int B
    {
        [Obsolete]
        get
            ;
        set;
    }
}
```

Before: unchanged. After: `get;` on one line.

Code fixes:

- RH5401 and RH5419 report a property or an indexer whose `=>` stands below its name or its `]`. Where its `;` stands on a line of its own, no fix was offered, because the formatter kept the `;` there; the fix is now offered: `int P⏎    => 1⏎    ;` gives `int P => 1;`, and `int this[int i]⏎    => i⏎    ;` gives `int this[int i] => i;`.
- RH5110 lays out the gap in front of the code behind the last constraint clause as the formatter does (RH5110-003). A `;` on a line of its own below the clause now joins it: `public abstract void M<T>() where T : class⏎        ;` gave `public abstract void M<T>()⏎        where T : class⏎        ;` and now gives `public abstract void M<T>()⏎        where T : class;`; `class D<T> where T : class⏎    ;` now gives `class D<T>⏎    where T : class;`.
- Every other fix that formats a member holding such a `;` through the formatter writes the joined `;`. RH7207 moves a using directive with its text as written, and its result does not change.

### A comment in front of a declaration's or a directive's `;` is refused (question 8)

```csharp
using System // c
    ;

abstract class C
{
    public abstract void M() // c
        ;

    public abstract void O() /* c */;

    public int P => 1 /* c */;

    public int Q
    {
        get => 1 /* c */;
    }
}

delegate void D() // c
    ;
```

Before: unchanged.

After: the input unchanged, and the file is refused:

```text
error: <path>(1,14): unsupported syntax: a comment in front of the ; of a declaration or a directive. The file was left unchanged.
```

A comment in front of the `;` of a local function without a body (`static extern void X() /* c */;`), formatted on `main`, is refused as a statement's `;` (question 10).

A directive or a conditional group in front of such a `;` stays supported: the join is refused across it, and the `;` keeps its line below it:

```csharp
abstract class C
{
    public abstract void M()
#if DEBUG
        ;
#else
        ;
#endif
}
```

Before and after: unchanged.

Code fixes, each no longer offered on such code (SHARED-FIX-010):

- RH5401 and RH5419 on a property or an indexer whose expression body ends in a comment in front of its `;`: `int Q⏎    => 2 /* c */;` gave `int Q => 2 /* c */;`; now no fix is offered, and the diagnostic stays.
- RH3209 and RH3210 on a getter whose expression ends in a comment in front of its `;`: `public int A { get => _value /* c */; }` gave `public int A => _value /* c */;`; now no fix is offered, and the diagnostic stays (SHARED-GETONLY-006). The formatter, which converted the getter alike, refuses the file.
- RH5110 on a declaration whose `;` behind the last clause has a comment in front of it.

RH5113's fix removes the gap in front of a field's, an event field's, a delegate's, or a property's `;` without formatting (RH5113-003), and a `;` whose gap holds a comment is not reported (SHARED-JOIN-001); its output does not change.

### The operand behind a directive's or a `goto`'s head is joined (question 9)

```csharp
extern alias
    Foo;
using
    System.Text;
using static
    System.Math;
using unsafe
    P = int*;

class C
{
    void N(int x)
    {
        switch (x)
        {
            case 1:
                goto case
                    2;
            case 2:
                goto
                    L;
            default:
                break;
        }

    L:
        return;
    }
}
```

Before: unchanged, except that `Foo;` moves to column 0, blank lines separate the using groups, the `case 1:` and `case 2:` sections get braces, and the label moves to the statements' column.

After: `extern alias Foo;`, `using System.Text;`, `using static System.Math;`, `using unsafe P = int*;`, `goto case 2;`, `goto L;`, and the sections stay without braces; the label moves as before.

A comment or a directive in these gaps is refused, on any line:

```text
error: <path>(<line>,<column>): unsupported syntax: a comment or directive in front of the name of an extern alias or a using directive. The file was left unchanged.
```

for `extern alias /* c */ Foo;`, `using // c⏎System.Text;`, and `using static /* c */ System.Math;`, and

```text
error: <path>(<line>,<column>): unsupported syntax: a comment or directive in front of the label or the value of a goto statement. The file was left unchanged.
```

for `goto /* c */ L;` and `goto case /* c */ 2;`. In front of the name of a using alias (`using unsafe /* c */ P = int*;`), the reason is the one of question 10, row 1. Every code fix whose formatted node holds such a comment is no longer offered on that code (SHARED-FIX-010). The two reason texts were not shown with question 9; the maintainer chose them with question 16, A: each names the gap the user sees, as the answered reasons of question 10 do.

### The reasons of the newly refused gaps (question 10)

| Gap | Reason |
|---|---|
| between the keywords of a using directive or an extern alias directive, or in front of a using alias's name | `a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias` |
| behind the `..` of a spread element or a slice pattern | `a comment or directive behind the .. of a spread element or a slice pattern` |
| in front of the `;` of a local function without a body | `a comment in front of the ; of a statement` (the reason a local function with an expression body gives today) |

### A comment in front of the `;` of a property's initializer or of an accessor without a body is refused (question 11)

```csharp
class C
{
    int P { get /* c */; set; }

    int Q { get; } = 5 /* c */;
}
```

Before: `P`'s accessor list is spread over lines, each accessor on its own; `Q` unchanged.

After: the input unchanged, and the file is refused:

```text
error: <path>(3,17): unsupported syntax: a comment in front of the ; of a declaration or a directive. The file was left unchanged.
```

Every code fix that formats the property holding the comment is no longer offered on that code (SHARED-FIX-010). Among them is RH5408, on a simple auto-property spread over lines whose initializer ends in a comment in front of its `;`:

```csharp
using System.Collections.Generic;

class C
{
    public Dictionary<int, string> Value
    {
        get;
        set;
    } = new Dictionary<int, string>() /* note */;
}
```

Before: RH5408 is reported, and its fix gave `public Dictionary<int, string> Value { get; set; } = new Dictionary<int, string>() /* note */;`.

After: RH5408 is reported, and no code fix is offered (RH5408-005); the formatter refuses the file with the reason above.

### A slice's wrapped property or parenthesized pattern joins the `..` (question 12)

```csharp
class C
{
    void M(int[] o)
    {
        var d = o is [1, ..
            {
                Length: 2
            }];
        var e = o is [1, ..
            (
                not null)];
    }
}
```

Before:

```csharp
class C
{
    void M(int[] o)
    {
        var d = o is [
                         1,
                         ..
                {
                    Length: 2
                }
                     ];
        var e = o is [
                         1,
                         ..
                (
                    not null
                )
                     ];
    }
}
```

After:

```csharp
class C
{
    void M(int[] o)
    {
        var d = o is [
                         1,
                         .. {
                                Length: 2
                            }
                     ];
        var e = o is [
                         1,
                         ..(
                               not null
                           )
                     ];
    }
}
```

The space between `..` and `{` and the tight `..(` are today's spacing of the same patterns written on one line (`.. { Length: 2 }`, `..(not null)`), which no requirement of this change touches; question 12 showed `.. (`, and the maintainer confirmed the tight `..(` with question 17, A. Behind `is` and `not`, the brace and the parenthesis keep their own line, as before.

### An attributed accessor's `;` on its own line keeps the list on one line (question 13)

```csharp
using System;

class C
{
    int S { [Obsolete] get
        ; set; }
}
```

Before:

```csharp
using System;

class C
{
    int S
    {
        [Obsolete]
        get
            ;
        set;
    }
}
```

After:

```csharp
using System;

class C
{
    int S { [Obsolete] get; set; }
}
```

### RH5113's rule page no longer says the semicolon of an expression-bodied property is left in place (question 14)

`documentation/rules/RH5113.md`, *Description*:

Before:

```text
An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration, and that body is allowed to wrap onto its own line, so the semicolon is left where you put it.
```

After:

```text
An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration.
```

What RH5113 reports and fixes does not change.

### A comment in front of the `;` of a kept expression body is refused (question 15)

A comment in front of the `;` of a property's, an indexer's, or an accessor's expression body (`int P => 1 /* c */;`, `get => _v /* c */;`), which the formatter kept supported before, is refused as shown under question 8. RH3209, RH3210, RH5401, and RH5419 no longer offer their fix on such a member, as listed there.

## Decisions

The maintainer answered the first batch (questions 1–8) with A each, the second batch (questions 9–15) with 9A, 10A, 11A, 12B, 13A, 14A, and 15A, and the third batch (questions 16 and 17) with 16A and 17A. Five cases follow an answered pattern; the lead decided each and lists it in the pull request's review notes.

### `yield`, `goto`, and directive heads are joined

The maintainer answered question 1 with A and question 2 with A: `yield⏎return`, `yield⏎break`, `goto⏎case`, `goto⏎default`, `extern⏎alias`, `global⏎using`, `using⏎static`, and `using⏎X =` are joined, also across a blank line. `using⏎unsafe` follows the answered pattern of question 2 (lead's decision 4): its reason, a keyword pair of the directive's head, gives exactly the join.

### What a directive's or a `goto`'s head works on is joined

The maintainer answered question 9 with A: the gap behind a directive's or a `goto`'s head is joined — `extern alias Foo;`, `using System.Text;`, `using static System.Math;`, `using unsafe P = int*;`, `goto case 2;`, `goto L;` — and the list is complete. A comment or a directive there is refused, in this work.

### A comment between those keywords is declared unsupported

The maintainer answered question 3 with A: a comment, a directive, or disabled text between the keywords that question 1 and question 2 join is refused, on any line, in this work. With question 9's gaps, two more reasons name the gap. Neither text was shown with question 9; the maintainer answered question 16 with A: `a comment or directive in front of the name of an extern alias or a using directive` for the name behind an extern alias's or a using directive's head, and `a comment or directive in front of the label or the value of a goto statement` for a `goto`'s label or value. A comment in front of a using alias's name keeps the reason of question 10, row 1.

### The reasons of the newly refused gaps

The maintainer answered question 10 with A: the directive keyword pairs, the spread's and the slice's `..`, and a bodyless local function's `;` each give the reason shown in the table above.

### A range's `..` is joined tight in every wrapped position

The maintainer answered question 4 with A: both sides of a range's `..` are joined, behind `=`, in parentheses, and wherever else the range stands; the spacing phase writes the range tight (FMT-SPACE-040). A range whose left operand ends in a postfix `++`, `--`, or `!` inside an element access (`xs[i++⏎..j]`, `i!⏎..j`) follows the answered pattern "every wrapped position" (lead's decision 5): the range reads as one operand there too.

### A spread element's and a slice pattern's `..` joins what follows

The maintainer answered question 5 with A: the gap behind the `..` is joined; the list's own layout does not change. The maintainer answered question 12 with B: a slice's property pattern or parenthesized pattern spanning several lines joins the `..` with its opening delimiter, an exception to FMT-BREAK-022's rule that the delimiter starts its own line; behind `is` and `not` it keeps its own line. The space between the `..` and the joined pattern is decided by the unchanged spacing requirements, as for a pattern written on one line: `..xs`, `.. {`, `..(`. Question 12 showed `.. (` for a parenthesized pattern; the maintainer answered question 17 with A: it joins tight, `..(`, and the `{` keeps today's `.. {` (FMT-SPACE-002; thoenissen/Reihitsu#2358 proposes a space behind every spread's and slice's `..` and is not part of this change). The exception reaches the opening delimiter that is the first token of the slice's pattern, reached from it through the left operands of `and` and `or` patterns, and not through `not`: `.. {⏎Length: 2⏎} or null` and `.. {⏎Length: 2⏎} and not null` keep `.. {` with the combinator below the closing brace, while in `.. not⏎{` the brace keeps its own line below the `not`, and the brace of an `or`'s right operand starts its own line. These cells follow the answered pattern of question 12 (lead's decision 16): the answer's reason, the `..` and its pattern are one element and a `..` alone on its line is the shape the change removes, gives exactly this output, and a `not` keeps the brace behind it on its own line as behind `is`.

### A comment next to a range's or a spread's `..` is declared unsupported

The maintainer answered question 6 with A: a comment, a directive, or disabled text next to a range's `..`, and behind the `..` of a spread element or a slice pattern (the gaps question 5 joins), is refused, on any line, in this work. A comment next to a range's `..` inside an element access (`xs[1 /* c */ ..2]`) follows the answered pattern (lead's decision 7): an element access holds a range like any other place.

### Every declaration's and directive's `;` is joined

The maintainer answered question 7 with A, every row: using directives, extern alias directives, a file-scoped namespace, a method, a constructor, a finalizer, an operator, and a conversion operator without a body, a type declared with a `;`, the `;` behind an expression body the formatter keeps, and an extern local function. RH5401 and RH5419 then offer their fix on such a property or indexer. The `;` of an accessor without a body in an accessor list over several lines follows the answered pattern (lead's decision 6): the answer's reason, a `;` alone on a line reads as an empty statement wherever it ends a declaration, gives exactly the join. The maintainer answered question 13 with A: the line break joined in front of an attributed accessor's `;` does not decide the list's layout, so a list written on one line stays on one line (`int S { [Obsolete] get; set; }`).

### A comment in front of such a `;` is declared unsupported; a directive is not

The maintainer answered question 8 with A: a comment in front of the `;` of a declaration or a directive is refused, on any line, also for a delegate; a directive or a conditional group there stays supported, the join stops at it, and the `;` keeps its line below it — the rule the maintainer chose for a statement's `;`. The maintainer answered question 11 with A: a comment in front of a property initializer's `;` or a bodyless accessor's `;` is refused with the same reason. Every code fix that formats such a property is then no longer offered on it, as the question showed, RH5408's on a property whose initializer ends in such a comment included; the fix already asks the formatter before it is offered (SHARED-FIX-010), so RH5408-005 only states it. The maintainer answered question 15 with A: a comment in front of the `;` of a property's, an indexer's, or an accessor's kept expression body is refused, and RH3209, RH3210, and RH5401 no longer offer their fix on such code.

### RH5113's rule page

The maintainer answered question 14 with A: the page's sentence on an expression-bodied property ends at "rather than the declaration", since the formatter now joins that `;`; RH5113-001's *Why* drops the same clause. RH5113's scope does not change.

### One requirement per join

Each join is one requirement with its own reason: FMT-BREAK-070 for a head's keywords and what they work on, FMT-BREAK-071 for a range's `..`, FMT-BREAK-072 for a spread's or a slice's `..`. FMT-BREAK-009 is widened to every declaration's and directive's `;`, and FMT-BREAK-051 to a local function without a body, which is a statement. FMT-BREAK-009 is the one owner of the gap in front of an accessor's `;`; FMT-BREAK-024 lays out the list around it. The refused gaps are rows of FMT-UNSUP-017, which already states every gap the line-break phase joins.

## Special cases

### Deleted

None. No phase holds a guard for these gaps today, because none of them was joined; with the comments in them refused, the three new joins and the widened `;` join are written without a refusal of their own for a comment. FMT-UNSUP-017 no longer exempts a comment in front of the `;` of a property's, an indexer's, or an accessor's expression body.

### Checked and kept

- The refusal of a join across a directive or disabled text (FMT-BREAK-001): a directive in front of a declaration's or a directive's `;` stays supported, so the widened `;` join still stops there, as it does in front of a statement's `;`.
- FMT-UNSUP-004's refusal of a comment in front of a field's or an event field's `;`: it is a declaration's comment as well, and keeps its own reason.
- The empty-type conversion's refusal to move a comment in front of the `;` it creates (FMT-STRUCT-017): `class D // c⏎{⏎}` keeps its braces, so no phase writes the newly refused shape (FMT-UNSUP-005).
- The removal of the `;` behind a type's, an enum's, or a namespace's closing brace (FMT-STRUCT-031): that `;` is removed, not joined.
- FMT-BREAK-022's exception for a pattern a `case` label introduces: a slice's pattern is a second exception beside it, decided by whether the delimiter is the first token of the slice's pattern behind the `..`, not a widening of the `case` rule; it reaches through the left operands of `and` and `or`, not through `not`, where the `case` rule reaches through all three.

## Alternatives considered

- **Keep `yield`, `goto`, and directive keyword pairs as written (questions 1 and 2, B and C)** — rejected by the maintainer: the pairs are one keyword of their statement or directive, and a keyword alone at the start of a line is the shape the run removes.
- **Refuse the join across a comment between the keywords, and keep it supported (question 3, B)** — rejected by the maintainer: every other joined keyword gap refuses the comment, so a comment never decides whether a head is laid out.
- **Treat a range's `..` as a binary operator that starts a continuation line, or keep it as written (question 4, B and C)** — rejected by the maintainer: the range is written tight and reads as one operand.
- **Keep a spread's or a slice's `..` alone on its line (question 5, B)** — rejected by the maintainer.
- **Keep a comment next to a `..` supported and refuse the join there (question 6, B)** — rejected by the maintainer, as for the other joined operator gaps.
- **Join only some of the `;` rows, or keep the `;` behind a kept expression body on its own line (question 7, B and C)** — rejected by the maintainer: a `;` alone on a line reads as an empty statement wherever it ends a declaration.
- **Keep a comment in front of such a `;` supported, or refuse a directive there as well (question 8, B and C)** — rejected by the maintainer: a conditional group that closes in front of the `;` is the one way to write a member's conditional tail, as for a statement's `;`.
- **Keep the operand behind a directive's or a `goto`'s head as written (question 9, B)** — rejected by the maintainer: `using⏎X = …` was joined, and `using`, `goto`, or `alias` alone at the end of a line is the same shape.
- **One reason for the keyword pairs of statements and directives, and the range's reason for a spread's or a slice's `..` (question 10, B)** — rejected by the maintainer: each reason names the construct the user sees.
- **Keep a comment in front of a property initializer's or a bodyless accessor's `;` supported (question 11, B)** — rejected by the maintainer: one rule for every declaration's `;` needs no list of exceptions.
- **Keep the opening delimiter of a slice's wrapped pattern on its own line, as behind `is` (question 12, A)** — rejected by the maintainer: it leaves the `..` alone on its line, the shape the change removes.
- **Give the gaps behind a directive's or a `goto`'s head the reasons of question 10, row 1, and of question 3 (question 16, B)** — rejected by the maintainer: those reasons name keywords the shape does not have between them.
- **Write a space between a slice's `..` and a joined `(`, `.. (` (question 17, B)** — rejected by the maintainer: it would change the spacing of a slice's `..`, which this change does not touch.
- **Let the joined line break in front of an attributed accessor's `;` lay the list out over several lines (question 13, B)** — rejected by the maintainer: a line break the phase joins no longer shows and does not decide the layout (FMT-BREAK-024).
- **Keep RH5113's page as it is (question 14, B)** — rejected by the maintainer: it would tell the user the semicolon stays where it was written.
- **Keep a comment in front of a kept expression body's `;` supported (question 15, B)** — rejected by the maintainer, with the fixes it withholds.
- **Three change docs, one per issue** — rejected: the three joins share one cause and one phase.
