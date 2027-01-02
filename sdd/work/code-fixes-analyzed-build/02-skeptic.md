Role: skeptic
Commit: 63d23020
Verdict: table checked

## Output questions

The spec author's two questions stay two questions, with the changes below. None is added as a question of its own: every find is a row of question 1 or 2, or a wording of their principle.

### Question 1: the principle does not decide its own rows

The opening question is the right principle. The definition of A is not: "Moving code across a directive counts as moving the directive", and "a fix stays withheld where it would change, remove, or move a directive or excluded code", contradict rows of the same table.

- **Row 22 against row 19.** An accessor fix moves an accessor with a whole `#if` group in its body, and moves one across another accessor that holds such a group. Both are offered today (run: RH7107, `SHARED-ORDER-006` shows the second). Row 22 keeps that under A, and row 19 withholds the same move of a member under A. Read strictly, A would take away the accessor fix and the RH7004 fix that moves a group whose code is active (run, offered today). Read as row 22 does, nothing keeps row 19 withheld: `SHARED-ORDER-008` refuses a whole group inside a member only because another build could compile other members there, which is the reason A drops.
- **Row 30 against "stays withheld where it would change a directive".** The fix changes a directive line in excluded code. A needs the exception that the reported directive itself may change. Row 29 then stays withheld for one reason only: the line may be text of an excluded string, so it may be excluded code and no directive. The question has to say so, because `SHARED-FIX-018` gives the other build as its reason and A drops that reason.

Recommended wording of A: "A fix stays withheld where it would change or remove a directive or excluded code, other than the directive its diagnostic reports, or where code would change its place relative to a directive: into a group, out of it, or from one side of it to the other. A whole group inside one member, accessor, or statement goes with it and is no obstacle. A line in excluded code that can be text of a string counts as excluded code." Row 19 is then split as below; every other row keeps its output.

### Question 2

Option B is a principle for the whole formatter, but its table holds four constructs, and the sentence behind the table says it is not complete. Either add the rows below, or word B as "the formatter follows too; its outputs are asked in a run of their own", so that the answer decides no output unseen. Recommended: the second, with the rows that question 1 adds (F1, F2) in the table in any case, because they belong to the class the table claims to cover.

Question 2 also has to say what a fix writes around the place it corrects (row M9). Recommended: as the formatter writes it, so as today.

## Question tables

Checked against: every use of `SyntaxTriviaUtilities.IsConditionalDirective`, `IsDirectiveOrDisabledTextTrivia`, `ContainsConditionalCompilationBoundary`, `CouldBracesChangeAnotherBuild`, `SplitsDirectivePair`, `ContainsUnbalancedConditionalDirectives`, `ExcludedCodeUtilities`, `UsingDirectiveOrderingSafety`, and `DisabledTextTrivia` in `src/Reihitsu.Analyzer.CodeFixes`, `src/Reihitsu.Core`, and `src/Reihitsu.Formatter`, and the withholding requirements of the specs. The claim "the rows are complete" is wrong. Most missing rows share one cause: the fix is withheld because it asks the formatter or a helper shared with it, so no directive is named in the code fix itself.

Every *Before* was run with `scripts/apply-fix.sh <rule> <dir>` under LF and CRLF, except where the row says otherwise; M1 and M2 were run for RH5412, M5b for RH7103, and M6 for RH7107 only, and the other rules share the check. Every input and every *After* block compiles with `scripts/compile-fixture.sh`, in the analyzed build and with the symbol defined. The *After* blocks are written by hand.

### Question 1, missing rows

| Row | Rule · construct | Before (`main`) | After, A | After, B | After, C |
|---|---|---|---|---|---|
| M1 | RH5412 to RH5416 and RH5418, empty type · excluded code behind the type: an `#if` group that follows it, or the `#else` branch of the group it stands in | no fix offered | fixed | fixed | as before |
| M2 | the same rules · `#if` inside the header of a type with a `;` behind its `}` | no fix offered | fixed | fixed | as before |
| M3 | RH7501 · `#if` group in front of the `break` | no fix offered | fixed | fixed | as before |
| M4 | RH7101, combined fields · excluded code directly in front of the declaration | no fix offered | fixed | fixed | as before |
| M5a | RH7102, RH7103, RH7109, RH7309 · whole `#if` group inside the body of a moved or a crossed member (today's row 19, and its sentence about the moved member) | no fix offered | fixed (recommended) | fixed | as before |
| M5b | the same rules · the other side: `#if` group around a member or between the members | no fix offered | as before | fixed | as before |
| M6 | RH7107, RH7108 · the other side of row 22: `#if` group around an accessor | no fix offered | as before | fixed | as before |
| M7 | RH8401 · comment without XML with an `#if` group directly next to it, also where it stands above a declaration | no fix offered | fixed | fixed | as before |
| M8 | RH7207 · usings in the right order below an `#if` group, where only the blank lines between the groups are missing | not reported | as before | as before | as before |
| M9 | RH5404 and every fix that formats what it corrects · code next to the reported place that the formatter keeps for another build, here the `;` behind the `}` | fixed, the `;` stays | as before | as before | as before |
| M10 | RH2001 · `#if` between the modifiers of the property, or behind its last modifier | no fix offered | as before | as before | as before |
| M11 | RH3004 · `#if` group inside the anonymous method | no fix offered | as before | as before | as before |
| M12 | RH7004 · the other side of row 17: a group among the moved statements whose code is active | fixed, the group kept whole in the new block | as before | as before | as before |
| M13 | every renaming fix · a project built for several target frameworks, where the rename breaks only the build of another framework | no fix offered (read from the code, not run) | as before (recommended) | as before | as before |

M1 and M5a are common code, like rows 10 and 16. M1 is withheld also where the group behind the type holds a whole unrelated type. The same type with an active group behind it is fixed today.

M1, input (RH5412), and after A and B:
```csharp
class A
{
}

#if X
class B
{
    int _x;
}
#endif
```
```csharp
class A;

#if X
class B
{
    int _x;
}
#endif
```

M2, input (RH5412), and after A and B:
```csharp
class A
#if X
    : System.Object,
#else
    :
#endif
    J
{
};

interface J;
```
```csharp
class A
#if X
    : System.Object,
#else
    :
#endif
    J;

interface J;
```

M3, input (RH7501), and after A and B:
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
                    break;
                }
        }
    }

    void A()
    {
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
Unlike in row 18, the `break` does not pass the group, and no build changes.

M4, input (RH7101), and after A and B:
```csharp
class C
{
#if X
    private int _c;
#endif
    private int _a, _b;
}
```
```csharp
class C
{
#if X
    private int _c;
#endif
    private int _a;
    private int _b;
}
```
With an attribute list instead of `_c` in the group, `X` gives it to `_a` alone. The split is the formatter's (`FMT-STRUCT-022`), so F2 is its neighbour in question 2.

M5a, the crossed member is row 19's input. Input with the group in the moved member (RH7103), and after A and B:
```csharp
class C
{
    void M()
    {
    }

    static void N()
    {
#if DEBUG
        N();
#endif
    }
}
```
```csharp
class C
{
    static void N()
    {
#if DEBUG
        N();
#endif
    }

    void M()
    {
    }
}
```
The sentence below row 19, that a group in the moved member withholds the fix under B too, does not follow from B either: the group stays as written. RH7309 withholds the fix the same way for a group in a method of the region that moves (run; without the group the fix is offered).

M5b, input (RH7103):
```csharp
class C
{
    void M()
    {
    }

#if DEBUG
    void O()
    {
    }
#endif

    static void N()
    {
    }
}
```
After B, `N` stands in front of `M`.

M6, input (RH7107), and after B only:
```csharp
class C
{
    private int _a;

    int P
    {
#if !X
        set
        {
            _a = value;
        }
#endif
        get
        {
            return _a;
        }
    }
}
```
```csharp
class C
{
    private int _a;

    int P
    {
        get
        {
            return _a;
        }
#if !X
        set
        {
            _a = value;
        }
#endif
    }
}
```

M7, input (RH8401); after A and B, `/// note` becomes `// note`:
```csharp
class C
{
#if X
    void N()
    {
    }
#endif

    /// note
    void M()
    {
    }
}
```

M8, input (RH7207, run: no diagnostic; without the group it is reported and fixed):
```csharp
#if DEBUG
using System.Diagnostics;
#endif
using System;
using System.Linq;
using Microsoft.CodeAnalysis;

class C
{
}
```
The analyzer asks the same helper as the fix, so the change behind row 23 would start to report this input unless the two are separated. See *Internal choices*.

M9, input (RH5404), and after, today and under every option:
```csharp
class A
#if X
    : System.Object
#endif
{ int _x; };
```
```csharp
class A
#if X
    : System.Object
#endif
{
    int _x;
};
```
Without the group, the fix removes the `;`. The draft says for no row whether A removes it.

M10, input (RH2001). The result would hold a directive between the modifiers of a field, which the formatter refuses as unsupported (run on the hand-written result), so the fix is withheld for that reason under every option. It is the other side of row 9, whose `#if` may hold a modifier in front of the property:
```csharp
class C
{
    private
#if X
        static
#endif
        int Value { get; set; }

    int Read() => Value;
}
```

M11, input (RH3004). The fix rebuilds the anonymous method, its directive lines included, so this belongs to row 26, whose list does not name it. The reader of A would expect it fixed, because row 28 is:
```csharp
using System;

class C
{
    void M()
    {
        Action f = delegate ()
                   {
                       M();
#if DEBUG
                       M();
#endif
                   };
    }
}
```

M12, input (RH7004):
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
        s.Close();
    }
}
```

M13: Roslyn holds such a project as one project per framework, and the rename is checked by compiling every project it changes (`CasingRenameSafetyUtilities.ChangesProjectsUnsafelyAsync`). Each framework is then an analyzed build of its own and a build with other symbols at the same time, so the principle does not say which it is. The row needs one sentence: every framework the project is built for counts as an analyzed build.

### Question 1, wrong or incomplete rows

| Row | Correction |
|---|---|
| 3 | RH2001 is missing beside the RH4### fixes: `private int Value { get; }` with `private int _value;` in an excluded branch is not fixed today, and is fixed under A and B. |
| 12 | The construct is a comment that holds XML, such as `/// <summary>`, whether or not it documents something. `/// note` is fixed today in a file with an `#if` elsewhere (run). Its other side is M7. |
| 19 | Replace by M5a and M5b. Under the draft's wording of A, M5a stays "no fix offered"; that contradicts row 22. |
| 23, 24 | For RH7207, the rows hold for usings in the wrong order only; M8 is the rest. |
| 26 | Add RH3004 (M11) and RH2001 (M10) to the list, or say that the list is an example. |
| 29 | Add RH2001 and the RH4### fixes: a rename whose result changes such a line is withheld too (`SHARED-FIX-018`, read, not run). State why it stays withheld under A (above). |
| text behind the table | "The rows are complete" holds only with the rows above. The list of replaced answers should be checked again for M1, M4, and M5a. |

No row is to be dropped: a code fix reaches every one.

### Question 2, missing rows

*Before* was run with `scripts/format.sh --force`, except F4 and F5, which are read from the code.

| Row | Construct | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| F1 | empty type with excluded code behind it (M1) | braces kept | as before | `class A;` as in M1 |
| F2 | combined fields below excluded code (M4) | not split | as before | split as in M4 |
| F3 | `switch` section with an `#if` group inside | no braces added | as before | section braced; without the group it is today |
| F4 | `switch` section that declares a local or a label, with an `#if` elsewhere in the `switch` | no braces added | as before | section braced |
| F5 | `while (…) ;` behind a statement that holds an `#if` | no braces added | as before | braces added, as without the `#if` |
| F6 | `;` behind the `}` of a type that holds an `#if`, or with excluded code in front of the `;` | `;` kept | as before | `;` removed |

F3, input; F6, input:
```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                M(1);
#if X
                M(2);
#endif
                break;

            case 3:
                {
                    M(1);
                    break;
                }
        }
    }
}
```
```csharp
class A
{
    int _x;
#if X
    int _y;
#endif
};
```

With F6, B of question 2 also touches a diagnostic: RH3108 does not report a `;` that the formatter keeps for another build (run on this input: no diagnostic).

## Internal choices

The spec author's entries:

- **Retire SHARED-FIX-009 and SHARED-FIX-012, or reword them:** `no`. Where the remaining text stands changes no output; rows 27 and M1 to M13 decide the outputs.
- **Another project of the solution is not another build:** `yes` under the alternative, as the entry itself says: a rename that breaks a dependent project would be offered instead of withheld. It needs no question for ordinary projects, because the unchanged part of SHARED-FIX-003 (a compile error the code did not have) demands today's output. It does not resolve a project built for several frameworks, so that part moves to row M13.
- **Rows 21, 25, 27, 28, and 29 are rare shapes in the table:** `no`. It is about how the question is asked.

My own:

- **Whether RH7207's analyzer keeps reading conditional directives when its fix stops:** `yes`. Input M8: not reported today; reported, and fixed by blank lines, when the shared helper is loosened for both. It is row M8. Recommended: as before, because the work changes no diagnostic.
- **Whether the fixes of M1 and M4 decide apart from the formatter:** `no`. They format through the formatter, which question 2 A keeps as it is, so the fix needs a way to ask for the analyzed build alone. How it does so changes no output beyond rows M1, M4, F1, and F2.
