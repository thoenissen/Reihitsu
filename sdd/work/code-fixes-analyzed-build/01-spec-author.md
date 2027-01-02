Role: spec author
Commit: 9c46a201
Verdict: shape question

Only the shape question is written. No spec, change doc, or rule page is changed yet: the answer decides how SHARED-FIX-003 and every requirement derived from it are worded.

The issue says that the maintainer confirmed the principle and the outputs (a) to (e). That is a proposal here (`sdd/policy.md`, *Issue intake*), and `00-lead.md` holds no answer, so the principle is asked. Outputs (c) and (d) are rows 1 and 2; (e) is row 8. Outputs (a) and (b) need no row: the issue states that their fix is offered today and stays offered, which A and B keep. They were not run for this handover.

## Changed requirements

_None yet._ The requirements the answer touches:

| Rows | Requirements |
|---|---|
| all | SHARED-FIX-003 (*Build configurations*, the condition on excluded names, the examples for RH7004, RH7501, and RH4106), SHARED-FIX-009, SHARED-DIAG-008 (paragraph on fixes) |
| 1, 5 to 8 | RH2005-004, RH2005-006, RH2005-007, RH2005-008; RH2005-005 keeps row 8 |
| 2, 3 | SHARED-CASING-009 and its examples in `shared/casing.md` |
| 4, 9 | RH2001-009 (last of its three refusals), RH2001-010, and the excluded-name check of RH2001 |
| 10 | SHARED-TRAIL-002, SHARED-TRAIL-004 |
| 11, 12 | RH8201-003, RH8401-009 |
| 13 to 15 | SHARED-BRACE-004; SHARED-BRACE-003 keeps row 15 |
| 16, 17 | RH7004-007 and the RH7004 examples of SHARED-FIX-003 |
| 18 | RH7501 and its example in SHARED-FIX-003 |
| 19 to 22 | SHARED-ORDER-006, SHARED-ORDER-007, SHARED-ORDER-008, SHARED-ORDER-011, RH7309-005 |
| 23, 24 | SHARED-USING-009, which the formatter shares |
| 25, 26, 32 | SHARED-EMPTY-007, SHARED-EMPTY-004, SHARED-MODORDER-003, and the refusals of the single rules |
| 27, 28 | SHARED-FIX-012, RH3004-008 |
| 29, 30 | SHARED-FIX-018 |

## Examples for the tests

_None yet._ The code blocks of the table are the seed once the question is answered.

## Examples checked

- Every *Before*: `scripts/apply-fix.sh <rule> <fixture-dir>` on each input below; *no fix offered* and *fixed* are its status under LF and CRLF. Each row was run with the inputs shown, on the rule its block names, and not on every rule the row lists; the other rules share the check. The form of row 23 in which the group encloses the usings was run too, with the same status.
- That the directive is what withholds the fix: the same inputs without their conditional groups (row 27 without the comment, row 28 with the `#` of `# Title` removed) all get the fix. Rows 29 and 30 have no such control, because removing the group removes the region; row 31 is withheld by an active reference.
- Every input, and every *After* block, compiles in the analyzed build with `scripts/compile-fixture.sh`. The *After* blocks of outputs that change are written by hand, in the shape of the fix results without the directives, because that behavior is not built. Those of rows 22 and 30 are today's output.
- Every error named for the other build: the *After* text with the symbol defined, `scripts/compile-fixture.sh`. The matching inputs compile with the symbol defined. The behavior changes of rows 14 and 18 and the layout change of row 20 are read from the code, not run. The second results of rows 9 and 21 are described in words; they compile in the analyzed build too.
- `scripts/format.sh --force` on the *After* A results undoes none of the fixes' edits. It skips two files: row 27, and the second input of row 7, which it refuses as unsupported already today.

## Output questions

### 1 · Every code fix: does a build other than the analyzed one withhold it?

Principle: does a code fix look only at the build the code is analyzed in, with the symbols as they are currently defined?

- **A (recommended)** — Yes. A compile error, a changed run time, or an old name that only another build would show does not withhold a fix. A fix stays withheld where it would change, remove, or move a directive or excluded code. Moving code across a directive counts as moving the directive, and so does placing one of two new braces between a directive and its partner.
- **B** — Like A, but moving code across a directive is allowed as long as the directive and the excluded code themselves stay as written.
- **C** — No, as today. Every build has to stay intact.

Under A and B, a fix can break a build that is not active, without a warning, also with Fix All. Rows 10 and 16 show it for code people commonly write. Single rows can depart from the principle, such as `1A, row 10: C`.

A and B replace earlier answers of the maintainer: that the RH2001 fix is withheld next to an `#if` group (row 9), that missing braces are not added next to an `#if` (rows 13 and 14), that an `#if` in front of a type's fields or of the type blocks the reorder of its fields (row 20), that usings below an `#if` group are not reordered (row 23), and that no fix is offered in a file of row 27. B also replaces the one that members are not moved across an `#if` (row 19).

| Row | Rule · construct | Before (`main`) | After, A (recommended) | After, B | After, C |
|---|---|---|---|---|---|
| 1 | RH2005 · excluded code outside the type uses the field | no fix offered | fixed | fixed | as before |
| 2 | every renaming fix of the RH4### rules · excluded code uses the old name | no fix offered | fixed | fixed | as before |
| 3 | the same fixes · excluded code declares or uses the new name | no fix offered | fixed | fixed | as before |
| 4 | RH2001, auto-property to field · excluded code uses the property | no fix offered | fixed | fixed | as before |
| 5 | RH2005 · `required` in excluded code, or an active `required` of another member in a file with an `#if` | no fix offered | fixed | fixed | as before |
| 6 | RH2005 · excluded code of the type sets the field, in an attribute or in an assignment | no fix offered | fixed | fixed | as before |
| 7 | RH2005 · `#if` inside the declaration, and every modifier the fix touches stands on the same side of it | no fix offered | fixed | fixed | as before |
| 8 | RH2005 · the other side of row 7: the `#if` stands next to a `public` that is not the first modifier | no fix offered | as before | fixed | as before |
| 9 | RH2001 · `#if` group in front of the property or behind it | no fix offered | fixed | fixed | as before |
| 10 | RH5409, RH5410, RH5411, trailing comma · `#if` behind the last comma | no fix offered | fixed | fixed | as before |
| 11 | RH8201 · member that implements an interface member, with an `#if` in the file of the type or the interface | no fix offered | fixed | fixed | as before |
| 12 | RH8401 · `///` comment that documents nothing in this build, in a file with an `#if` | no fix offered | fixed | fixed | as before |
| 13 | RH5405, RH5406, RH5407, missing braces · `#if` in the header or inside the body | no fix offered | fixed | fixed | as before |
| 14 | RH5405, RH5406, RH5407 · `#if` directly behind a body that ends in an `if` without `else`, or in a `try` | no fix offered | fixed | fixed | as before |
| 15 | RH5405, RH5406, RH5407 · the other side of rows 13 and 14: the directive stands between the header and the body | no fix offered | as before | as before | as before |
| 16 | RH7004 · excluded code directly in front of the end of the block | no fix offered | fixed | fixed | as before |
| 17 | RH7004 · the other side of row 16: excluded code among the statements that move into the new block, or a group whose `#endif` the new closing brace would stand in front of | no fix offered | as before | as before | as before |
| 18 | RH7501 · `#if` group between the `break` and the closing brace | no fix offered | as before | fixed | as before |
| 19 | RH7102, RH7103, RH7109, RH7309, member order · `#if` group in a member the moved member is moved across | no fix offered | as before | fixed | as before |
| 20 | RH7102, RH7103, RH7109, RH7309 · `#if` group elsewhere in the type or in front of it, when fields change their order | no fix offered | fixed | fixed | as before |
| 21 | RH7102, RH7103, RH7107, RH7108, RH7109, RH7309 · `#pragma warning` or `#nullable` pair that is complete in this build, while an excluded directive in front of it or a group between its two directives makes it incomplete in another | no fix offered | fixed | fixed | as before |
| 22 | RH7107, RH7108, accessor order · a whole `#if` group in the body of an accessor | fixed, the group kept whole in its accessor | as before | as before | as before |
| 23 | RH7201 to RH7207, using order · `#if` group in front of the using block or around it | no fix offered | fixed | fixed | as before |
| 24 | RH7201 to RH7207 · the other side of row 23: `#if` group between two usings | no fix offered | as before | fixed | as before |
| 25 | RH5412 to RH5416 and RH5418, empty type · excluded code between the `}` and the `;` | no fix offered | as before | fixed | as before |
| 26 | every fix that would delete or rewrite the place of the directive: the braces of an empty type, a parameter or argument list, an attribute list, an accessor list · `#if` in that place | no fix offered | as before | as before | as before |
| 27 | every fix · the file holds, inside an `#if` group, a comment or string over several lines with an `#elif`, `#else`, or `#endif` line in it | no fix offered | fixed | fixed | as before |
| 28 | RH3004 · a string or comment over several lines inside the anonymous method, with a line that starts with `#` | no fix offered | fixed | fixed | as before |
| 29 | RH3201, RH7301, RH7302, RH7303, RH7306, RH7310 · the fix would change a directive line in excluded code that also holds the start of a string over several lines, such as `@"` | no fix offered | as before | as before | as before |
| 30 | the same rules · the other side of row 29: the excluded code holds no such string | fixed, the reported directive line changes | as before | as before | as before |
| 31 | every fix · the analyzed build itself would break | no fix offered | as before | as before | as before |
| 32 | RH7105, RH7106, modifier order · `#if` group between the modifiers | no fix offered | as before | fixed | as before |

Row 1, input (RH2005):
```csharp
public class C
{
    public int Value;
}

public class User
{
#if NEVER
    public int Read(C c) => c.Value;
#endif
}
```

Row 1, after A and B:
```csharp
public class C
{
    private int Value;
}

public class User
{
#if NEVER
    public int Read(C c) => c.Value;
#endif
}
```

With `NEVER`, the result of A and B reports CS0122.

Row 2, input (RH4106):
```csharp
public class C
{
    private int Value;

    public int Read()
    {
#if NEVER
        return Value;
#else
        return 0;
#endif
    }
}
```

Row 2, after A and B:
```csharp
public class C
{
    private int _value;

    public int Read()
    {
#if NEVER
        return Value;
#else
        return 0;
#endif
    }
}
```

With `NEVER`: CS0103.

Row 3, input (RH4106):
```csharp
public class C
{
    private int Value;

#if NEVER
    private int _value;
#endif

    public int Read() => Value;
}
```

Row 3, after A and B:
```csharp
public class C
{
    private int _value;

#if NEVER
    private int _value;
#endif

    public int Read() => _value;
}
```

With `NEVER`: CS0102.

Row 4, input (RH2001):
```csharp
class C
{
    private int Value { get; }

    int Read()
    {
#if NEVER
        return Value;
#else
        return 0;
#endif
    }
}
```

Row 4, after A and B:
```csharp
class C
{
    private readonly int _value;

    int Read()
    {
#if NEVER
        return Value;
#else
        return 0;
#endif
    }
}
```

With `NEVER`: CS0103.

Row 5, input (RH2005):
```csharp
public class C
{
    public int Value;
}

public class D
{
#if NEVER
    public required int Count { get; set; }
#endif
}
```

Row 5, after A and B:
```csharp
public class C
{
    private int Value;
}

public class D
{
#if NEVER
    public required int Count { get; set; }
#endif
}
```

Row 6, input (RH2005):
```csharp
using System;

public class MyAttribute : Attribute
{
    public int Value;

#if NEVER
    [My(Value = 1)]
#endif
    public void M()
    {
    }
}
```

Row 6, after A and B:
```csharp
using System;

public class MyAttribute : Attribute
{
    private int Value;

#if NEVER
    [My(Value = 1)]
#endif
    public void M()
    {
    }
}
```

With `NEVER`: CS0617.

Row 7, input (RH2005):
```csharp
public class C
{
    public int A
#if NEVER
        , B
#endif
        ;
}
```
```csharp
public class C
{
    public
#if NEVER
        readonly
#endif
        int Total;
}
```

Row 7, after A and B:
```csharp
public class C
{
    private int A
#if NEVER
        , B
#endif
        ;
}
```

In the second input, `public` becomes `private` on its line in the same way.

Row 8, input (RH2005):
```csharp
public class C
{
    static
#if NEVER
        readonly
#endif
        public int Total;
}
```

Row 8, after B only:
```csharp
public class C
{
    private static
#if NEVER
        readonly
#endif
        int Total;
}
```

Row 9, input (RH2001):
```csharp
class C
{
#if DEBUG
    private int _trace;
#endif
    private int Value { get; }

    int Read() => Value;
}
```
```csharp
class C
{
    private int Value { get; }
#if X
    = 5;
#endif

    int Read() => Value;
}
```

Row 9, after A and B:
```csharp
class C
{
#if DEBUG
    private int _trace;
#endif
    private readonly int _value;

    int Read() => _value;
}
```

In the second input, the property becomes `private readonly int _value;` in the same way; with `X`, the `= 5;` behind it is a syntax error (CS1519).

Row 10, input (RH5409):
```csharp
enum E
{
    A,
#if DEBUG
    B,
#endif
}
```

Row 10, after A and B:
```csharp
enum E
{
    A
#if DEBUG
    B,
#endif
}
```

With `DEBUG`: CS1003, a comma is missing in front of `B`. Common in real code.

Row 11, input (RH8201):
```csharp
/// <summary>I</summary>
public interface I
{
    /// <summary>Runs</summary>
    void Run();
}

/// <summary>C</summary>
public class C :
#if FEATURE
    System.IDisposable
#else
    I
#endif
{
    /// <summary>Runs</summary>
    public void Run()
    {
    }

    /// <summary>Disposes</summary>
    public void Dispose()
    {
    }
}
```

Row 11, after A and B:
```csharp
/// <summary>I</summary>
public interface I
{
    /// <summary>Runs</summary>
    void Run();
}

/// <summary>C</summary>
public class C :
#if FEATURE
    System.IDisposable
#else
    I
#endif
{
    /// <inheritdoc/>
    public void Run()
    {
    }

    /// <summary>Disposes</summary>
    public void Dispose()
    {
    }
}
```

Row 12, input (RH8401):
```csharp
class C
{
    void M()
    {
        /// <summary>note</summary>
        M();
#if DEBUG
        M();
#endif
    }
}
```

Row 12, after A and B:
```csharp
class C
{
    void M()
    {
        // <summary>note</summary>
        M();
#if DEBUG
        M();
#endif
    }
}
```

Row 13, input (RH5406):
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            M(a, b
#if X
                + 1
#endif
             );
    }
}
```

Row 13, after A and B:
```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a, b
#if X
                + 1
#endif
             );
        }
    }
}
```

Row 14, input (RH5406):
```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
            if (b)
            {
                M(a, b);
            }
#if X
            else
            {
                M(b, a);
            }
#endif
    }
}
```

Row 14, after A and B:
```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
        {
            if (b)
            {
                M(a, b);
            }
        }
#if X
            else
            {
                M(b, a);
            }
#endif
    }
}
```

With `X`, the `else` then belongs to `if (a)` instead of `if (b)`, without an error.

Row 15, input (RH5405):
```csharp
class C
{
    void M(bool a, bool b)
    {
        if (a)
#if X
            M(b, a);
#else
            M(a, b);
#endif
    }
}
```

The braces would have to stand on different sides of a directive.

Row 16, input (RH7004):
```csharp
using System.IO;

class C
{
    void M()
    {
        using var s = new MemoryStream();
        s.Flush();
#if DEBUG
        s.Close();
#endif
    }
}
```

Row 16, after A and B:
```csharp
using System.IO;

class C
{
    void M()
    {
        using (var s = new MemoryStream())
        {
            s.Flush();
        }
#if DEBUG
        s.Close();
#endif
    }
}
```

With `DEBUG`: CS0103.

Row 17, input (RH7004):
```csharp
using System.IO;

class C
{
    void M()
    {
        using var s = new MemoryStream();
#if DEBUG
        s.Flush();
#endif
        s.Close();
    }
}
```
```csharp
#define DEBUG
using System.IO;

class C
{
    void M()
    {
        using var s = new MemoryStream();
#if DEBUG
        s.Flush();
#endif
    }
}
```

Row 18, input (RH7501):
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
                    break;
#if DEBUG
                    A();
#endif
                }
        }
    }

    void A()
    {
    }
}
```

Row 18, after B only:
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
#if DEBUG
                    A();
#endif
                }
                break;
        }
    }

    void A()
    {
    }
}
```

With `DEBUG`, the second `A()` never runs before the fix and runs after it.

Row 19, input (RH7103):
```csharp
class C
{
    void M()
    {
#if DEBUG
        M();
#endif
    }

    static void N()
    {
    }
}
```

Row 19, after B only:
```csharp
class C
{
    static void N()
    {
    }

    void M()
    {
#if DEBUG
        M();
#endif
    }
}
```

A group in the moved member itself withholds the fix under A, B, and C.

Row 20, input (RH7109):
```csharp
#if INTEROP
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
#endif
class C
{
    private int _a;
    private readonly int _c;
}
```

Row 20, after A and B:
```csharp
#if INTEROP
[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
#endif
class C
{
    private readonly int _c;
    private int _a;
}
```

With `INTEROP`, the memory layout of `C` changes.

Row 21, input (RH7103):
```csharp
#if NEVER
#pragma warning disable CS0169
#endif
class C
{
    void M()
    {
    }

    static void N()
    {
#pragma warning disable CS0168
        int x;
#pragma warning restore CS0168
    }
}
```
```csharp
#define DEBUG
class C
{
    private int _a;

    int P
    {
        set
        {
            _a = value;
        }
        get
        {
#pragma warning disable CS0168
            int x;
#if DEBUG
#pragma warning restore CS0168
#endif
            return _a;
        }
    }
}
```

In the second input, the `get` accessor moves in front of the `set` accessor with its group and pair whole.

Row 21, after A and B:
```csharp
#if NEVER
#pragma warning disable CS0169
#endif
class C
{
    static void N()
    {
#pragma warning disable CS0168
        int x;
#pragma warning restore CS0168
    }

    void M()
    {
    }
}
```

Row 22, input (RH7107):
```csharp
class C
{
    private int _a;

    int P
    {
        set
        {
            _a = value;
        }
        get
        {
#if DEBUG
            M();
#endif
            return _a;
        }
    }

    void M()
    {
    }
}
```

The `get` accessor moves in front of the `set` accessor, today and under every option.

Row 23, input (RH7203):
```csharp
#if DEBUG
using System.Diagnostics;
#endif
using System.Linq;
using System;

class C
{
}
```

Row 23, after A and B:
```csharp
#if DEBUG
using System.Diagnostics;
#endif
using System;
using System.Linq;

class C
{
}
```

Row 24, input (RH7203):
```csharp
using System.Linq;
#if DEBUG
using System.Diagnostics;
#endif
using System;

class C
{
}
```

Row 24, after B only:
```csharp
using System;
using System.Linq;
#if DEBUG
using System.Diagnostics;
#endif

class C
{
}
```

Row 25, input (RH5412):
```csharp
class B
{
}
#if X
class R;
#endif
;
```

Row 25, after B only:
```csharp
class B;
#if X
class R;
#endif
```

Row 26, input (RH5412):
```csharp
class A
{
#if DEBUG
    int _x;
#endif
}
```

Row 27, input (RH6024):
```csharp
#define A
using System;

class C
{
    int M(int a, int b)
    {
#if A
        /*
#else
        var s = @"
        */
        Console.WriteLine(1); //";
#endif
        return a+b;
    }
}
```

Row 27, after A and B:
```csharp
#define A
using System;

class C
{
    int M(int a, int b)
    {
#if A
        /*
#else
        var s = @"
        */
        Console.WriteLine(1); //";
#endif
        return a + b;
    }
}
```

Row 28, input (RH3004):
```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = delegate () { return @"
# Title
"; };
    }
}
```

Row 28, after A and B:
```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = () => @"
# Title
";
    }
}
```

Row 29, input (RH7302):
```csharp
class C
{
#if NEVER
    #region fields
    string _s = @"C:\temp";
    #endregion // fields
#endif
}
```

Row 30, input (RH7302):
```csharp
class C
{
#if NEVER
    #region fields
    string _s = "C";
    #endregion // fields
#endif
}
```

The region becomes `#region Fields` / `#endregion // Fields`, today and under every option.

Row 31, input (RH2005):
```csharp
public class C
{
    public int Value;
}

public class User
{
#if NEVER
    public int Zero() => 0;
#else
    public int Read(C c) => c.Value;
#endif
}
```

Row 32, input (RH7105):
```csharp
class C
{
    static
#if X
        unsafe
#endif
        private void N()
    {
    }
}
```

Row 32, after B only:
```csharp
class C
{
    private static
#if X
        unsafe
#endif
        void N()
    {
    }
}
```

The rows are complete for the checks the code fixes make today: they come from every place in the code fixes, and in the shared code they call, that reads a conditional directive, excluded code, or text another build could read differently. Fix All follows the single fix in every row. No diagnostic changes.

Why A: a fix is judged like the diagnostic it corrects, in the build the user sees, and it still never touches a directive or excluded code. Under B, row 8 would be fixed, which the issue asks to keep withheld.

### 2 · Whole-document formatting: does it change as well?

Principle: does `reihitsu-format` keep protecting the builds that are not active?

- **A (recommended)** — Yes, formatting stays as it is. Where answer 1 is A or B, a fix then does more than the formatter in the rows below. Formatting the result does not undo the fix.
- **B** — No, the formatter judges the analyzed build alone too, in a change of its own.

| Row | Construct | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| 1 | missing braces, `#if` in the header, inside the body, or directly behind it (question 1, rows 13 and 14) | no braces added | as before | braces added as in question 1, rows 13 and 14 |
| 2 | last comma in front of an `#if` (question 1, row 10) | comma kept | as before | comma removed as in question 1, row 10 |
| 3 | usings below an `#if` group (question 1, row 23) | order kept | as before | sorted as in question 1, row 23 |
| 4 | file that holds a comment or string with directive lines inside an `#if` group (question 1, row 27) | file left unchanged and named as skipped | as before | file formatted |

The rows cover the constructs where a fix would start to do more than the formatter, not every place where the formatter protects another build.

Why A: formatting runs over whole repositories without anyone reviewing each line, while a fix is applied to code the user is looking at.

## Internal choices

- SHARED-FIX-009 and SHARED-FIX-012 would be retired rather than reworded under A or B: the new rule leaves nothing for them to decide. What remains of SHARED-FIX-009, deciding by where a directive stands, moves into SHARED-FIX-003. Alternative: keep SHARED-FIX-009 with a narrower text. No output differs.
- Another project of the same solution is not another build configuration. A rename keeps compiling the projects it changes and those that depend on them, as today. Alternative: compile only the project of the diagnostic. That would change output: a rename that breaks a dependent project would be offered. The recommendation keeps today's behavior, which *compile error that the code did not have* in SHARED-FIX-003 demands.
- Rows 21, 25, 27, 28, and 29 are rare shapes. They stand in the table because the principle covers them, not as questions of their own.

## Follow-up candidates

_None._
