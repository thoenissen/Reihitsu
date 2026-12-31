Role: spec author
Commit: 9b3475b
Verdict: shape question

No spec, change doc, rule page, or resource text is written yet. The issue leaves open which rule reports each pair and whether a fix is offered; both are visible, and no requirement or maintainer answer decides them. The full draft follows the answers.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

All fixtures lay outside the repository; every fixture of *Output questions* is a whole file.

- **Inputs** (questions 1 to 5 and 7 to 9: one file each; question 6: one file): `scripts/compile-fixture.sh` — all compile. `scripts/apply-fix.sh --diagnostics-only` for RH6001 to RH6025 on the eight files of questions 1 to 5 and 7 to 9: the only diagnostic is RH6016 on the `.` of `global::System .String` in question 7, which its *Before* names. On the file of question 6, RH6001, RH6009, RH6010, and RH6024 ran and report nothing.
- **Marked code**: the marks are the proposed diagnostics; no code reports them yet. Each marked block, with its marks removed, is byte for byte the question's input.
- **Fix results**: proposed, not produced by a code fix. The result of every option was built from its marks and compiles (17 files). `scripts/format.sh` on them changes only the gaps the option leaves unreported and, in question 9, the line breaks it adds around `new C { X = 1 }`, `new { X = 1 }`, and the lambda block; it changes no gap an option corrects.
- **Statements in one line** (`n? [0]`, `new [] { 1 }`, `{}`, `yield return(a)`, `return!b`): run in a separate compiling fixture. Today RH6016 reports the `?`, RH6022 the space behind `new`, RH6010 the `}` of `{}`, and RH6001 the `return` of `yield return(a)`; `return!b` is not reported.

## Output questions

**1 · RH6006 · Opening parenthesis must be spaced correctly — a space in front of the parenthesis**

Input:
```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete ("old")]
    public D ()
        : base (1)
    {
    }

    int M (int a, object o)
    {
        var l = new List<int> ();
        var s = nameof (a);
        B b = new (2);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        if (p)
        {
            return a;
        }

        return M (a, l);
    }
}
```

Before (`main`): not reported.

After, A (recommended): RH6006 also reports the whitespace in front of a `(` that belongs to what stands in front of it — the arguments of a call, of an object creation, of `base`/`this`, of a base type, of a collection expression's `with(…)`, and of an attribute, and the parameters of a type or member, but not of a lambda. The list is complete, together with question 2.
```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete{|RH6006: |}("old")]
    public D{|RH6006: |}()
        : base{|RH6006: |}(1)
    {
    }

    int M{|RH6006: |}(int a, object o)
    {
        var l = new List<int>{|RH6006: |}();
        var s = nameof{|RH6006: |}(a);
        B b = new{|RH6006: |}(2);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        if (p)
        {
            return a;
        }

        return M{|RH6006: |}(a, l);
    }
}
```

The code fix deletes the reported whitespace:
```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete("old")]
    public D()
        : base(1)
    {
    }

    int M(int a, object o)
    {
        var l = new List<int>();
        var s = nameof(a);
        B b = new(2);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        if (p)
        {
            return a;
        }

        return M(a, l);
    }
}
```

After, B: only the arguments of a call, of an object creation, of `base`/`this`, of a base type, and of `with(…)` are reported; the parentheses of declarations and attributes are not. The fix is A's.
```csharp
using System;
using System.Collections.Generic;

class B
{
    public B(int a)
    {
    }
}

class D : B
{
    [Obsolete ("old")]
    public D ()
        : base{|RH6006: |}(1)
    {
    }

    int M (int a, object o)
    {
        var l = new List<int>{|RH6006: |}();
        var s = nameof{|RH6006: |}(a);
        B b = new{|RH6006: |}(2);
        var x = 2 * (a + 1);
        var p = o is ValueTuple<int, int> (1, 2);

        if (p)
        {
            return a;
        }

        return M{|RH6006: |}(a, l);
    }
}
```

After, C: the same places and fix as A, reported by a new rule, RH6026 "Opening parentheses must not be preceded by a space"; RH6006 stays as it is.

After, D: not reported.

In every option, the parenthesis behind `if` and `*` and the one of the pattern `ValueTuple<int, int> (1, 2)` are not reported, and whitespace on both sides (`M ( a)`) gives one diagnostic per side.

Why A: the rule names the opening parenthesis, and `void N ()` is as wrong as `N ()`; one rule for both sides also matches the comma and the member-access dot.

---

**2 · RH6006 / RH6001 · a space between a keyword and its own parenthesis**

Input:
```csharp
class C
{
    void M(int a)
    {
        var t = typeof (C);
        var d = default (int);
        var s = sizeof (int);
        var c = checked (a + 1);
        var u = unchecked (a + 1);
    }
}
```

Before (`main`): not reported.

After, A (recommended): RH6006 "Opening parenthesis must be spaced correctly" reports the whitespace. The five keywords are a complete list.
```csharp
class C
{
    void M(int a)
    {
        var t = typeof{|RH6006: |}(C);
        var d = default{|RH6006: |}(int);
        var s = sizeof{|RH6006: |}(int);
        var c = checked{|RH6006: |}(a + 1);
        var u = unchecked{|RH6006: |}(a + 1);
    }
}
```

The code fix deletes the reported whitespace:
```csharp
class C
{
    void M(int a)
    {
        var t = typeof(C);
        var d = default(int);
        var s = sizeof(int);
        var c = checked(a + 1);
        var u = unchecked(a + 1);
    }
}
```

After, B: RH6001 "Keywords must be spaced correctly" reports the keyword; the fix result is A's.
```csharp
class C
{
    void M(int a)
    {
        var t = {|RH6001:typeof|} (C);
        var d = {|RH6001:default|} (int);
        var s = {|RH6001:sizeof|} (int);
        var c = {|RH6001:checked|} (a + 1);
        var u = {|RH6001:unchecked|} (a + 1);
    }
}
```

After, C: not reported.

Why A: `typeof (C)` is wrong for the same reason as `M (a)`, and RH6001 is so far only about a missing space. If question 1 is answered with C, A here means that new rule.

---

**3 · RH6007 · Opening square brackets must be spaced correctly — a space in front of the bracket**

Input:
```csharp
using System;

class C
{
    int this [int i] => i;

    int M(int [] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int [3];
        Span<int> g = stackalloc [] { 1 };

        return arr [0] + this [1];
    }
}
```

Before (`main`): not reported.

After, A (recommended): RH6007 also reports the whitespace in front of a `[` that belongs to what stands in front of it — an element access, an array type or array size, an indexer's parameters, a fixed-size buffer's size, and a function pointer's calling conventions. The list is complete.
```csharp
using System;

class C
{
    int this{|RH6007: |}[int i] => i;

    int M(int{|RH6007: |}[] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int{|RH6007: |}[3];
        Span<int> g = stackalloc [] { 1 };

        return arr{|RH6007: |}[0] + this{|RH6007: |}[1];
    }
}
```

The code fix deletes the reported whitespace:
```csharp
using System;

class C
{
    int this[int i] => i;

    int M(int[] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int[3];
        Span<int> g = stackalloc [] { 1 };

        return arr[0] + this[1];
    }
}
```

After, B: only element accesses are reported; types and declarations are not. The fix is A's.
```csharp
using System;

class C
{
    int this [int i] => i;

    int M(int [] arr, int[] n)
    {
        int[] c = [1, 2];
        var d = new int [3];
        Span<int> g = stackalloc [] { 1 };

        return arr{|RH6007: |}[0] + this{|RH6007: |}[1];
    }
}
```

After, C: the same places and fix as A, reported by a new rule, "Opening square brackets must not be preceded by a space"; RH6007 stays as it is.

After, D: not reported.

In every option, the space of `stackalloc []` and in front of a collection expression is not reported; `n? [0]` and `new [] { 1 }` stay with RH6016 and RH6022, which report them today.

Why A: the same reason as in question 1; the two answers should match.

---

**4 · RH6001 · Keywords must be spaced correctly — `when` directly followed by its condition**

Input:
```csharp
using System;
using System.Threading.Tasks;

class C
{
    async Task<int> M(int i, bool b, object o, Task<int> t)
    {
        switch (i)
        {
            case 1 when(b):
                return 1;
            case 2 when!b:
                return 2;
            case(3):
                return await(t);
        }

        try
        {
            b = o is(1);
        }
        catch (Exception) when(b)
        {
        }

        return i switch
               {
                   int when(b) => 10,
                   _ => 0
               };
    }
}
```

Before (`main`): not reported.

After, A (recommended): `when` joins the keywords RH6001 reports in front of a `(`, in a `case` guard, a switch-expression arm, and a `catch` filter. Nothing else is added.
```csharp
using System;
using System.Threading.Tasks;

class C
{
    async Task<int> M(int i, bool b, object o, Task<int> t)
    {
        switch (i)
        {
            case 1 {|RH6001:when|}(b):
                return 1;
            case 2 when!b:
                return 2;
            case(3):
                return await(t);
        }

        try
        {
            b = o is(1);
        }
        catch (Exception) {|RH6001:when|}(b)
        {
        }

        return i switch
               {
                   int {|RH6001:when|}(b) => 10,
                   _ => 0
               };
    }
}
```

The code fix inserts one space behind the keyword:
```csharp
using System;
using System.Threading.Tasks;

class C
{
    async Task<int> M(int i, bool b, object o, Task<int> t)
    {
        switch (i)
        {
            case 1 when (b):
                return 1;
            case 2 when!b:
                return 2;
            case(3):
                return await(t);
        }

        try
        {
            b = o is(1);
        }
        catch (Exception) when (b)
        {
        }

        return i switch
               {
                   int when (b) => 10,
                   _ => 0
               };
    }
}
```

After, B: `when` is reported in front of any token, so `when!b` is reported too; the fix writes `when !b`.
```csharp
using System;
using System.Threading.Tasks;

class C
{
    async Task<int> M(int i, bool b, object o, Task<int> t)
    {
        switch (i)
        {
            case 1 {|RH6001:when|}(b):
                return 1;
            case 2 {|RH6001:when|}!b:
                return 2;
            case(3):
                return await(t);
        }

        try
        {
            b = o is(1);
        }
        catch (Exception) {|RH6001:when|}(b)
        {
        }

        return i switch
               {
                   int {|RH6001:when|}(b) => 10,
                   _ => 0
               };
    }
}
```

After, C: as A, and also `case`, `await`, `is`, `not`, `and`, `or`, and the `in` of a `foreach` in front of a `(`. The list is complete.
```csharp
using System;
using System.Threading.Tasks;

class C
{
    async Task<int> M(int i, bool b, object o, Task<int> t)
    {
        switch (i)
        {
            case 1 {|RH6001:when|}(b):
                return 1;
            case 2 when!b:
                return 2;
            {|RH6001:case|}(3):
                return {|RH6001:await|}(t);
        }

        try
        {
            b = o {|RH6001:is|}(1);
        }
        catch (Exception) {|RH6001:when|}(b)
        {
        }

        return i switch
               {
                   int {|RH6001:when|}(b) => 10,
                   _ => 0
               };
    }
}
```

After, D: not reported.

Why A: `when(b)` holds a condition and reads like a call exactly as `if(b)` does; RH6001 does not report `return!b` either, and the other keywords are rarely followed by a parenthesis.

---

**5 · New rule · a keyword glued to the expression in front of it**

Input:
```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, bool b)
    {
        var p = Q()with
                    {
                        X = 2
                    };

        return arr[0]switch
               {
                   (1)when b => p.X,
                   _ => 0
               };
    }
}
```

Before (`main`): not reported.

After, A (recommended): a new rule, RH6026 "Keywords must be preceded by a space", reports the `switch` of a switch expression, the `with` of a `with` expression, and every `when`. The list is complete.
```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, bool b)
    {
        var p = Q(){|RH6026:with|}
                    {
                        X = 2
                    };

        return arr[0]{|RH6026:switch|}
               {
                   (1){|RH6026:when|} b => p.X,
                   _ => 0
               };
    }
}
```

The code fix puts one space in front of the keyword:
```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, bool b)
    {
        var p = Q() with
                    {
                        X = 2
                    };

        return arr[0] switch
               {
                   (1) when b => p.X,
                   _ => 0
               };
    }
}
```

After, B: the same places and fix as A, reported by the existing RH6001 "Keywords must be spaced correctly".

After, C: the new rule reports only `switch`; `with` and `when` are not reported.
```csharp
record P(int X)
{
    P Q()
    {
        return this;
    }

    int M(int[] arr, bool b)
    {
        var p = Q()with
                    {
                        X = 2
                    };

        return arr[0]{|RH6026:switch|}
               {
                   (1)when b => p.X,
                   _ => 0
               };
    }
}
```

After, D: not reported.

Why A: the three keywords all follow an expression or a pattern and are glued to it in the same way; RH6001 is about the parenthesis behind a keyword, which is a different gap.

---

**6 · New rule of question 5 · more than one space in front of the keyword** (only when question 5 is answered with A or C)

Input:
```csharp
class C
{
    int M(int i, int[] arr)
    {
        var a = i  switch
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0]  switch
               {
                   1 => a,
                   _ => 0
               };
    }
}
```

Before (`main`): not reported.

After, A (recommended): anything other than exactly one space on the line is reported.
```csharp
class C
{
    int M(int i, int[] arr)
    {
        var a = i  {|RH6026:switch|}
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0]  {|RH6026:switch|}
               {
                   1 => a,
                   _ => 0
               };
    }
}
```

The code fix leaves one space:
```csharp
class C
{
    int M(int i, int[] arr)
    {
        var a = i switch
                {
                    1 => 2,
                    _ => 3
                };

        return arr[0] switch
               {
                   1 => a,
                   _ => 0
               };
    }
}
```

After, B: only a missing space is reported; two spaces are not.

Why A: the formatter writes exactly one space, and the rules for the `operator` keyword, colons, and binary operators already ask for exactly one.

---

**7 · RH6016 · Member access symbols must be spaced correctly — the `::` of an alias**

Input:
```csharp
using X = global ::System.IO;

class C
{
    void M()
    {
        var a = global :: System.String.Empty;
        var b = global::System .String.Empty;
    }
}
```

Before (`main`): only the `.` of `global::System .String` is reported; no `::` is.

After, A (recommended): RH6016 also reports a `::` with whitespace on either side.
```csharp
using X = global {|RH6016:::|}System.IO;

class C
{
    void M()
    {
        var a = global {|RH6016:::|} System.String.Empty;
        var b = global::System {|RH6016:.|}String.Empty;
    }
}
```

The code fix deletes the whitespace on both sides:
```csharp
using X = global::System.IO;

class C
{
    void M()
    {
        var a = global::System.String.Empty;
        var b = global::System.String.Empty;
    }
}
```

After, B: the same places and fix for `::`, reported by a new rule "Alias qualifiers must be spaced correctly"; RH6016 stays as it is.

After, C: `::` is not reported.

Why A: `global::System.String` is one name path, and RH6016 already reports its dots.

---

**8 · New rule · spaces around the range operator `..`**

Input:
```csharp
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from .. to];
        var b = s[1 ..];
        var c = s[.. ^1];
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }
}
```

Before (`main`): not reported.

After, A (recommended): a new rule, RH6027 "Range operators must be spaced correctly", reports a range's `..` with whitespace on either side. The `..` of a spread element and of a slice pattern is not reported.
```csharp
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from {|RH6027:..|} to];
        var b = s[1 {|RH6027:..|}];
        var c = s[{|RH6027:..|} ^1];
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }
}
```

The code fix deletes the whitespace on both sides:
```csharp
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from..to];
        var b = s[1..];
        var c = s[..^1];
        List<int> f = [..items];
        var g = arr is [1, ..var rest];
    }
}
```

After, B: the new rule covers every `..`: a range's must have no space, and a spread's or a slice's exactly one space behind it.
```csharp
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from {|RH6027:..|} to];
        var b = s[1 {|RH6027:..|}];
        var c = s[{|RH6027:..|} ^1];
        List<int> f = [{|RH6027:..|}items];
        var g = arr is [1, {|RH6027:..|}var rest];
    }
}
```

The code fix then writes:
```csharp
using System.Collections.Generic;

class C
{
    void M(string s, int from, int to, List<int> items, int[] arr)
    {
        var a = s[from..to];
        var b = s[1..];
        var c = s[..^1];
        List<int> f = [.. items];
        var g = arr is [1, .. var rest];
    }
}
```

After, C: not reported.

Why A: a range joins two bounds into one value, while a spread or a slice only shares the symbol and has the opposite spacing.

---

**9 · RH6009 · Opening braces must be spaced correctly — a missing space behind the brace**

Input:
```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X {get; set; }

    void M(object o)
    {
        var a = new int[] {1, 2 };
        int[] b = {1, 2 };
        var c = new Dictionary<int, int>
                {
                    {1, 2 }
                };
        var d = o is C {X: 1 };
        var e = new C {X = 1 };
        var f = new {X = 1 };
        Func<int> g = () => {return 1; };
        var h = $"{a}";
    }
}
```

Before (`main`): not reported.

After, A (recommended): RH6009 also reports a `{` with no space between it and the token behind it on the same line, for every brace except the ones of an interpolation.
```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X {|RH6009:{|}get; set; }

    void M(object o)
    {
        var a = new int[] {|RH6009:{|}1, 2 };
        int[] b = {|RH6009:{|}1, 2 };
        var c = new Dictionary<int, int>
                {
                    {|RH6009:{|}1, 2 }
                };
        var d = o is C {|RH6009:{|}X: 1 };
        var e = new C {|RH6009:{|}X = 1 };
        var f = new {|RH6009:{|}X = 1 };
        Func<int> g = () => {|RH6009:{|}return 1; };
        var h = $"{a}";
    }
}
```

The code fix inserts one space behind the brace:
```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X { get; set; }

    void M(object o)
    {
        var a = new int[] { 1, 2 };
        int[] b = { 1, 2 };
        var c = new Dictionary<int, int>
                {
                    { 1, 2 }
                };
        var d = o is C { X: 1 };
        var e = new C { X = 1 };
        var f = new { X = 1 };
        Func<int> g = () => { return 1; };
        var h = $"{a}";
    }
}
```

After, B: only the braces of an initializer and of a property pattern are reported; those of accessor lists, anonymous objects, and blocks are not. The fix is A's.
```csharp
using System;
using System.Collections.Generic;

class C
{
    public int X {get; set; }

    void M(object o)
    {
        var a = new int[] {|RH6009:{|}1, 2 };
        int[] b = {|RH6009:{|}1, 2 };
        var c = new Dictionary<int, int>
                {
                    {|RH6009:{|}1, 2 }
                };
        var d = o is C {|RH6009:{|}X: 1 };
        var e = new C {|RH6009:{|}X = 1 };
        var f = new {X = 1 };
        Func<int> g = () => {return 1; };
        var h = $"{a}";
    }
}
```

After, C: the places and fix of B, reported by a new rule "Initializer braces must be spaced correctly"; RH6009 stays as it is.

After, D: not reported.

In every option, more than one space behind the brace is not reported, `{}` stays with RH6010, which reports it today, and a brace that misses the space on both sides (`new byte[]{1, 2 }`) gets one diagnostic and a fix for both sides; under C, each of the two rules reports its own side.

Why A: RH6010 already reports the missing space in front of every such `}`, so `{1, 2}` is reported on one side only today.

### Where the pairs occur

Not part of the message; for the lead. A Roslyn count over `src/` (1086 files) and a fresh clone of `thoenissen/Scruffy` (1062 files). **No file of either corpus holds a wrong gap for any pair above**, so every pair is a rare shape as written wrongly; the constructs themselves, spaced correctly on one line, occur as follows:

| Question | Construct | `src/` | Scruffy | A file that holds it |
|---|---|---|---|---|
| 1 | invocation `(` | 18,800 | 128,498 | `src/Reihitsu.Playground/Program.cs` |
| 1 | object creation `new C(` | 943 | 975 | `src/Reihitsu.Playground/PlaygroundComplexityCounter.cs` |
| 1 | constructor initializer | 506 | 325 | `src/Reihitsu.Formatter/SyntaxNotSupportedException.cs` |
| 1 | primary-constructor base type | none | none | — |
| 1 | parameter list / attribute arguments | 4,767 / 627 | 2,381 / 1,196 | `src/Reihitsu.Playground/PlaygroundHighlighting.cs` / `src/Reihitsu.Formatter/Properties/AssemblyInfo.cs` |
| 2 | `typeof(` | 11 | 332 | `src/Reihitsu.Playground/PlaygroundVersion.cs` |
| 2 | `default(` | 18 | 2 | `src/Reihitsu.Core/GetOnlyMemberExpressionBodyRewriteUtilities.cs` |
| 2 | `sizeof(`, `checked(`, `unchecked(` | none | none | — |
| 3 | element access `[` | 1,367 | 127 | `src/Reihitsu.Playground/PlaygroundComplexityMargin.razor.cs` |
| 3 | array type or size `[` | 216 | 70 | `src/Reihitsu.Cli/Program.cs` |
| 4 | `when (` | 5 | 7 | `src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs` |
| 4 | `when` in front of a prefix operator or literal | none | none | — |
| 5 | `switch` behind a token other than an identifier | 30 | 2 | `src/Reihitsu.Playground/PlaygroundComplexityCounter.cs` |
| 5 | `with` / `when` behind a token other than an identifier | 14 (`with`, behind any token) / 13 | none / 7 | `src/Reihitsu.Cli/Program.cs` / `src/Reihitsu.Tooling/LaneCheckCommand.cs` |
| 7 | `::` | none | none | — |
| 8 | range `..` (gaps) | 7 | 7 | `src/Reihitsu.Tooling/FixtureRunner.cs` |
| 8 | spread or slice `..` | 39 | 6 | `src/Reihitsu.Playground/PlaygroundHighlighter.cs` |
| 9 | array initializer / property pattern `{` | 16 / 288 | 40 / 3 | `src/Reihitsu.Cli/Abstractions/DefaultFileSystem.cs` / `src/Reihitsu.Playground/PlaygroundComplexityCounter.cs` |
| 9 | accessor list `{` | 185 | 1,357 | `src/Reihitsu.Playground/PlaygroundHighlighting.cs` |

### Numbers

`main` ends at RH6025, so the next free rule IDs are RH6026 and up; the IDs shown in the questions are provisional and close up in the order the answers create rules.

| Question | New rules under each option |
|---|---|
| 1 | A 0, B 0, C 1, D 0 |
| 2 | A 0 (question 1's rule), B 0, C 0 |
| 3 | A 0, B 0, C 1, D 0 |
| 4 | 0 under every option |
| 5 | A 1, B 0, C 1, D 0 |
| 6 | 0 under every option |
| 7 | A 0, B 1, C 0 |
| 8 | A 1, B 1, C 0 |
| 9 | A 0, B 0, C 1, D 0 |

All recommendations: 2 new rules (RH6026, RH6027). The most any set of answers needs: 6 (RH6026 to RH6031). Each new rule starts its requirements at `-001`; an extended rule takes the next free number of its own prefix.

## Internal choices

- **Every reported pair gets a code fix with Fix All**, and no question offers "reported without a fix": each fix only inserts or deletes whitespace inside one gap, so it can be delivered comprehensively (`sdd/policy.md`, *Code-fix coverage*). Each question shows the fix result, so the answer covers it. Alternative: ask it as a question of its own.
- **Comments and line breaks are not asked.** A gap with a comment next to the token is not reported (SHARED-SPACING-001), and a line break in the gap belongs to the layout rules, as for every spacing rule today. Alternative: none that agrees with the shared spec.
- **A range's `..` next to another dot** (`a[1 .. .5]`, `[.. ..5]`): the side the formatter keeps (FMT-SPACE-040) is not reported, and neither is the space between a range's `..` and a `switch` behind it (`r.End.. switch`, FMT-SPACE-039). Otherwise formatted code would raise the rule.
- **Pairs of the formatter's list that no question names**: the modifier in front of a tuple type (`public(int, int)`, FMT-SPACE-038) and the label's colon (`J:M(x);`, FMT-SPACE-042) are neither in the issue nor on a boundary a question draws. The label's colon stays in the deferred register. Alternative: add them to the batch.
- **Rule pages** of the extended rules (RH6001, RH6006, RH6007, RH6009, RH6016) change under each option that extends them, because their descriptions state the narrower check.

## Follow-up candidates

_None._ The deferred entries `space-in-front-of-declaration-bracket-not-reported.md` and `tight-spread-operator-not-reported.md` are answered by questions 1, 3, and 8, whatever option is chosen; the first one's recommendation ("not reported") rested on RH6006 and RH6007 being about the whitespace behind the bracket only, which questions 1 and 3 put in question. `missing-space-behind-label-colon-not-reported.md` and `positional-pattern-parenthesis-gap.md` are untouched by this run.
