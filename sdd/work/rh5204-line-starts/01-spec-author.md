Role: spec author
Commit: 175db23
Verdict: shape question

The full draft is not written. The maintainer's decision on thoenissen/Reihitsu#1124 Q1 already settles that the change is a principle for declarations and statements: the line is checked whatever token it starts with. It does not say whether the rule also takes in lines that belong to no member and start no statement, which RH5204 skips today although some of them start with a keyword. The answers decide whether RH5204-001 names the principle "every line the scope depth places" or a set of constructs.

## Changed requirements

_None yet._ Planned once answered: RH5204-001 and RH5204-002 changed, RH5204-005 and RH5204-006 examples extended, one change doc, and probably the rule page unchanged.

## Examples for the tests

_None yet._

## Examples checked

- Every input and output block of the three questions: `scripts/compile-fixture.sh` compiles all six; `scripts/apply-fix.sh --diagnostics-only RH5204` reports nothing on `main`, LF and CRLF; `scripts/format.sh` moves each line in question to the column option A gives (it also changes unrelated layout, such as the wrapped argument).
- Option A was tried with a throwaway change of the analyzer outside the repository. For questions 1 and 2, the existing code fix writes the outputs shown and leaves the continuation line and the lambda body as written. It was not tried for question 3.
- The same throwaway analyzer reports nothing on `src/Reihitsu.Core`, `src/Reihitsu.Formatter`, and `src/Reihitsu.Cli` (306 files, LF and CRLF), nor on the formatter's output for five fixtures with misindented lines of every kind the issue names and those of questions 1 and 2. No disagreement with the formatter (SHARED-DIAG-010) was found there. The rest of `src/` was not measured: that run was killed for lack of memory.

## Output questions

Touched: RH5204-001 (questions 1 and 2), RH5204-002 (questions 1 and 3). The three are independent.

**1 · RH5204 · Indentation must use 4 spaces per scope level — using directives, extern aliases, and file attribute lists**

Input:
```csharp
using System;
  using System.Text;

  // for the assembly
  [assembly: CLSCompliant(false)]

class C
{
    void M()
    {
        N(1,
              2);
    }

    void N(int x, int y)
    {
    }
}
```

Before (`main`): not reported.

After, A (recommended): `using`, the comment, and the `[` are reported, and the fix moves the three lines. The wrapped argument `2` stays unreported in both options.
```csharp
using System;
using System.Text;

// for the assembly
[assembly: CLSCompliant(false)]

class C
{
    void M()
    {
        N(1,
              2);
    }

    void N(int x, int y)
    {
    }
}
```

After, B: not reported, as today; the rule checks only lines of namespaces, types, members, and statements.

The list is complete: using directives (also inside a namespace), extern aliases, `[assembly: …]` and `[module: …]` lists, and the comment lines above them.

Why A: each of these lines stands at a scope level like a member does, and the formatter already moves it there.

**2 · RH5204 · Indentation must use 4 spaces per scope level — the `while` of a `do` statement**

Input:
```csharp
class C
{
    void M(bool a)
    {
        do
        {
            a = false;
        }
          while (a);
    }
}
```

Before (`main`): not reported.

After, A (recommended): `while` is reported, and the fix moves the line. A comment line above `while` is reported in the same way.
```csharp
class C
{
    void M(bool a)
    {
        do
        {
            a = false;
        }
        while (a);
    }
}
```

After, B: not reported, as today.

Why A: a misplaced `else`, `catch`, or `finally` is already reported, and this `while` stands at its statement's level in the same way.

**3 · RH5204 · Indentation must use 4 spaces per scope level — a comment line at the end of the file**

Input:
```csharp
class C
{
}
  // end of file
```

Before (`main`): not reported.

After, A (recommended): the comment is reported, and the fix moves it.
```csharp
class C
{
}
// end of file
```

After, B: not reported, as today.

Why A: a comment line in front of code or of a closing brace is reported, and the formatter moves this one to the first column too.

## Internal choices

- Covered by the maintainer's decision, so not asked: every member and statement whatever its first token (`(x, y) = (y, x);`, `++x;`, `;`, a top-level statement), an attribute list on a member, an enum member, an accessor, or a local function, the line behind such a list (`[Obsolete]` above `int _a;` or `public int _a;`), and any comment line above one of these. Alternative: only the four line starts the issue lists.
- Unchanged by non-goal or RH5204-004: continuation lines (FMT-INDENT-034), tabs, literal lines, and lambda and anonymous-method bodies.

## Follow-up candidates

_None._
