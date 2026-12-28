Role: spec author
Commit: 92aca77
Verdict: shape question

The full spec diff is not written yet: the three answers below decide which directives, entry points, and rules it covers. Every "Before" was run on this commit with `scripts/format.sh` or `scripts/apply-fix.sh`, except where marked.

The issue recommends an option. The recommendations here rest on the specs and runs named below, not on the issue.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

- Question 1, both inputs: `format.sh`, twice, gives the "Before" and is stable. Inputs and outputs compile (`compile-fixture.sh`). The first input also compiles with its branch compiled.
- Question 2, input: as above; the `#endif` that closes the branch was checked with a separate fixture. The RH5404 result was run with `apply-fix.sh`.
- Question 3: RH5601, RH5602, and RH7301 were run with `apply-fix.sh`; each one reports and changes the string. RH5604 was not run: `apply-fix.sh` rewrites the line endings of its fixtures. Its entry is read from RH5604-001 and RH5604-005.

## Output questions

In all three, `···` is three spaces at the end of a line and `→` a tab. An "opening" is `@"`, `@$"`, or `"""` in code the build does not compile; the list is complete and is the one the formatter already uses to leave the line ends of uncompiled code alone.

**1 · Formatter · region lines in uncompiled code that can be part of a string**

Input, where the build that defines `NEVER` reads the region lines as text of `_s`:
```csharp
class C
{
#if NEVER
    string _s = @"
#region   Na me
x
#endregion
";
#endif
    int _a;
}
```

Before (`main`), which changes the value of `_s` in that build:
```csharp
class C
{
#if NEVER
    string _s = @"
#region Na me
x
#endregion // Na me
";
#endif
    int _a;
}
```

After, A (recommended): the input unchanged, a tab in the name included. In a file with an opening, every region line in uncompiled code stays as written.

After, B: as before.

The price of A is that ordinary regions in the uncompiled code of such a file stay as written too. Regions in compiled code are formatted as today. Input:
```csharp
class C
{
#if NEVER
    #region   Fields
    string _s = @"C:\temp";
    #endregion
#endif

    #region   Methods

    void M()
    {
    }

    #endregion
}
```

After, A:
```csharp
class C
{
#if NEVER
    #region   Fields
    string _s = @"C:\temp";
    #endregion
#endif

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

After, B (as before):
```csharp
class C
{
#if NEVER
    #region Fields
    string _s = @"C:\temp";
    #endregion // Fields
#endif

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

With `"C"` in place of `@"C:\temp"`, the file has no opening, and both regions are formatted as today under A and B.

Why A: it keeps the value of the string, and it uses the condition under which the formatter already leaves the line ends of uncompiled code alone.

Touches FMT-PIPE-003, FMT-PIPE-043, FMT-REGION-002, FMT-REGION-004, FMT-REGION-006, FMT-REGION-007, FMT-TAB-002. It reverses the example of FMT-TAB-002 on region lines in such a string, which records an earlier maintainer decision.

**2 · Formatter and code fixes · every other directive line in the same place** (only if 1A)

Input:
```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
#if→FOO
→#nullable enable
#endif
";
#endif···
    int _a;
}
```

Before (`main`):
```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X
#if    FOO
    #nullable enable
#endif
";
#endif
    int _a;
}
```

After, A (recommended): every directive line in uncompiled code of a file with an opening stays as written, from the start of the line through its line break.
```csharp
class C
{
#if NEVER
    string _s = @"
#pragma warning disable X···
#if→FOO
→#nullable enable
#endif
";
#endif
    int _a;
}
```

After, B: as before; only region lines stay as written.

What A covers, complete:

| Line in a file with an opening | Before (`main`) | A | B |
|---|---|---|---|
| Spaces or a tab at the end of a directive line in uncompiled code | removed | kept | removed |
| A tab in front of the `#` or between the words | four spaces | kept | four spaces |
| A line break of another kind than the file's | rewritten | kept | rewritten |
| The `#if`, `#elif`, `#else`, and `#endif` that open, divide, and close the uncompiled branch itself, such as the last `#endif···` above | formatted | formatted | formatted |
| The same lines when a code fix formats the code around them, such as the RH5404 fix on `class C { int _a; … }` | changed in the same way; a region line only by its tabs and line break | kept, region lines too | changed as before |

Why A: these changes alter the string exactly as the region lines do. The lines of the fourth row are read as directives by the build being formatted, and a string that runs over them is a gap the formatter already accepts.

Touches FMT-CLEAN-011, FMT-TAB-001, FMT-TAB-002, FMT-EOL-001, FMT-PIPE-007, FMT-PIPE-028, FMT-PIPE-033, FMT-PIPE-043, SHARED-FIX-003.

**3 · RH5601 (tabs), RH5602 (trailing whitespace), RH5604 (mixed line endings), RH7301 (`#endregion` repeats the region name) · the lines the formatter then keeps** (only if 1A)

Input, with every line today's rules report:
```csharp
class C
{
#if NEVER
    string _s = @"
#region Na{|RH5601:→|}me
x
{|RH7301:#endregion|}
#pragma warning disable X{|RH5602:···|}
";
#endif
    int _a;
}
```

| Rule, on a line the formatter keeps | Before (`main`) | A (recommended) | B | C |
|---|---|---|---|---|
| RH5601, RH5602, RH5604 | reported; the fix changes the string | not reported | not reported | as before |
| RH7301 | reported; the fix changes the string | reported, no fix offered | not reported | as before |

In this input, the tab withholds the fixes of RH5602 and RH7301 until it is replaced, as a tab does in every file; "the fix changes the string" describes the same lines without the tab.

The list of rules is complete for the changes the formatter makes on such lines. If question 2 is answered B, RH5602 and RH5604 stay as today, and so does RH5601 on lines other than region lines. An ordinary region in the uncompiled code of a file with an opening gets the same answer: `#region Fields` … `#endregion` next to `@"C:\temp"` is reported by RH7301 without a fix under A, and not at all under B.

Why A: a layout report on a line the formatter keeps would stay forever, while a missing region name in ordinary uncompiled code is still worth telling the author, who can write it by hand.

Touches RH5601-001, RH5601-004, RH5602-001, RH5602-004, RH5604-001, RH5604-005, RH7301-001, RH7301-004, SHARED-DIAG-010, SHARED-FIX-003. SHARED-DIAG-010 already asks layout rules to be silent on a shape the formatter keeps, and the first two conditions of SHARED-FIX-003 hold in every build, so C contradicts both.

## Internal choices

- The cause a requirement would name: the directive is inactive in the syntax tree, and disabled text of the input holds an opening as FMT-PIPE-043 defines it. The alternative, only the directives behind the first opening of the file, is rejected: it splits the `#region` in front of an ordinary verbatim string from its `#endregion` behind it, for little gain.
- For a code fix, the opening would be looked for in the whole document, not in the formatted node alone, since the string can open in front of the node. The alternative, keeping every inactive directive line at node level without looking for an opening, changes more output than the damage asks for.
- A `/*` in uncompiled code would not count as an opening, as in FMT-PIPE-043: changing a comment does not change what the other build compiles to.
- A change doc is required if 1A is chosen. If 1B is chosen, the case is recorded as a decided gap, a clarification without a change doc.
- The indentation of these directive lines and the blank lines around them need no rule: neither was changed in the runs.

## Follow-up candidates

- The fixes of RH7302, RH7306, and RH7310 change region lines in such a string as well, which SHARED-FIX-003 forbids (what the other build does at run time changes). Run with `apply-fix.sh` on the input of question 1 with other names: RH7302 writes `#region   na me` as `#region   Na me`, RH7306 removes `Implementation` from the name, and RH7310 deletes `#region Empty` and `#endregion // Empty` from the string. Damages user code: yes, the value of a literal in the build that compiles the branch. Corpus: not searched. The diagnostics would stay and the fixes be withheld, as RH7301 in 3A.
