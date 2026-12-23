Role: spec author
Commit: 84627cc74
Verdict: shape question

No spec, change doc, or rule page is written yet: the four questions below decide which fixes, which tabs, and which documents the requirement names. Everything under *Before (`main`)* was run, LF and CRLF alike; `→` stands for one tab in every block. The issue's text says the maintainer decided the rule, but the issue is `agent-filed`, so question 1 asks for it as outputs.

## Changed requirements

_None yet._

## Examples for the tests

_None yet._

## Examples checked

No requirement example exists yet. The inputs of the questions were run on `main`:

- Questions 1 and 2: `scripts/apply-fix.sh` for RH5103, RH5602, RH6003, RH4115, RH7004, and RH5601.
- Question 3: `scripts/apply-fix.sh` for RH5102, RH7004, RH5404, RH5110, and RH3004. The *After* of RH5102 is what `scripts/format.sh` gives for the same file today. The *After* of RH7004 for the raw string is the intended text, not a run.
- Question 4: `apply-fix.sh` puts one document in a project, so a throwaway program outside the repository ran the RH4109 provider over a two-document project.
- `scripts/compile-fixture.sh`: the inputs of questions 1 to 3 compile. The two files of question 4 were not compiled with it.

## Output questions

**1 · All rules with a code fix — which fixes a tab in the code withholds**

"A tab in the code" is a tab that RH5601 (Tab characters must not be used) reports: in indentation, between two tokens, at the end of a line, on a blank line, or inside a directive.

Input, RH5103 (Code must not contain multiple statements on one line); the tabs stand on a line the fix does not touch:

```csharp
class C
{
    void M(int a, int b)
    {
        a++; a += 2;
→→b++;
    }
}
```

Before (`main`): the fix is offered and gives

```csharp
class C
{
    void M(int a, int b)
    {
        a++;
        a += 2;
→→b++;
    }
}
```

After, A (recommended): no fix offered; the diagnostic stays. RH5601's own fix is still offered, and once no tab is left in the code, the RH5103 fix is offered again.

After, B: no fix offered for RH5103, but a fix that writes no line break and no indentation stays offered in the same document.

After, C: as today for this input; only a tab on a line the fix changes withholds a fix.

The same options on the neighbouring inputs:

| Input | Before (`main`) | A | B | C |
|---|---|---|---|---|
| RH5103, `→→a++; b++;` | offered; writes `→→a++;`, then `b++;` behind eight spaces | none | none | none |
| RH5103, `→int _x;` or `int→_x;` in another member | offered | none | none | offered |
| RH5103, a tab after `int _x;`, on a blank line, or in `#define→FEATURE` | offered | none | none | offered |
| RH5103, the only tab in `string _x = "a→b";` or in `// a→b` | offered | offered | offered | offered |
| RH5103, the only tabs in disabled text, or in front of the second and third line of a `///` comment (RH5601 reports neither) | offered | offered | offered | offered |
| RH4115 (Local variable names should be in camelCase), `→→int Local = a;` | offered: `→→int local = a;` | none | offered | none |
| RH6003 (Semicolons must be spaced correctly), `a++ ;` with a tab in another member | offered: `a++;` | none | offered | offered |
| RH6003, `a++→;` | offered: `a++;` | none | offered | none |
| RH5602 (Code must not contain trailing whitespace), `a++;→` | offered: `a++;` | none | offered | none |

Under A the list of fixes is complete: every code fix of every rule except RH5601's. Under B the rules named are examples; the boundary is whether the fix writes a line break or indentation.

Cost of A: in a project indented with tabs, no fix but RH5601's is offered until the tabs are replaced, renames included. This repository's `src/` holds no tab; `thoenissen/Scruffy` holds tabs in four files, all inside strings, so neither loses a fix.

Why A: one rule without a list of exceptions, and the only option that lets every fix ignore tabs; it is also what the issue records as decided.

**2 · All rules with a code fix — a tab in a document where RH5601 is turned off**

Input, RH5103:

```csharp
#pragma warning disable RH5601
class C
{
→int _x;
#pragma warning restore RH5601

    void M(int a, int b)
    {
        a++; b++;
    }
}
```

The same question arises for a project with `dotnet_diagnostic.RH5601.severity = none` in its `.editorconfig`; that form was not run.

Before (`main`): the fix is offered; it writes `a++;` and `b++;` on lines of their own and keeps the tab.

After, A (recommended): no fix offered. A tab counts wherever RH5601 would report it if it were on.

After, B: the fix is offered as today, because RH5601 reports nothing here.

Neighbour: the same file without the two `#pragma` lines has no fix under either option (question 1, A).

Cost of A: a project that uses tabs on purpose and turned RH5601 off loses every fix for good, and nothing tells the user why. Cost of B: every fix keeps handling tabs, so the tab handling cannot be deleted.

Why A: only then can the fixes stop handling tabs, which is the purpose of the change.

**3 · RH5102 · Arguments should either all be on one line or each on its own line — a tab in front of a later line of a string**

RH5601 does not report these tabs, so they do not withhold a fix under question 1.

Input, a verbatim string:

```csharp
class C
{
    void N(int a, string s, int b)
    {
    }

    void M()
    {
        N(1, @"x
→y",
                     3);
    }
}
```

Before (`main`): no fix offered. With spaces in place of the tab, the fix is offered.

After, A (recommended) — the call becomes:

```csharp
        N(1,
          @"x
→y",
          3);
```

After, B: no fix offered.

Input, a raw string — the same call with:

```csharp
        N(1, """
→→x
→→""",
                     3);
```

Before (`main`): no fix offered. With spaces in place of the tabs, the fix is offered.

After, A (recommended) — the string moves with its argument, its indentation is written as spaces, and its value stays `x`:

```csharp
        N(1,
          """
          x
          """,
          3);
```

After, B: no fix offered.

The other rules checked:

| Input | Before (`main`) | A | B |
|---|---|---|---|
| RH5404 (Element must not be on a single line) and RH5110 (Generic type constraints should be on their own line with proper indentation), verbatim or raw string | none | offered | none |
| RH7004 (Using declarations should not be used) and RH3004 (Use lambda syntax), verbatim string | offered; the line keeps its tabs | offered | offered |
| RH7004 and RH3004, raw string with the lines `→→a` and `→→"""` | none | offered | none |

For RH7004, A moves each line of the raw string four columns with its statement: `    →→a` and `    →→"""`; the value stays the same.

The rows are examples; the option covers every fix that today withholds itself for such a tab. The two kinds of string may be answered separately (3A for one, 3B for the other).

Why A: the tab is the author's text or is stripped by the compiler, and the fix can keep the string's value; it is also outcome 3 of the issue. Tab-led lines of verbatim SQL strings occur in `thoenissen/Scruffy` (`UserLoginRepository.cs:54-57`).

**4 · RH4109 · Public field names should be in PascalCase — a tab in another file the rename changes**

Input, `A.cs`:

```csharp
class A
{
    public int count;
}
```

and `B.cs`:

```csharp
class B
{
→int M(A a)
→{
→→return a.count;
→}
}
```

Before (`main`): the fix is offered; it renames the field to `Count` in both files and keeps the tabs of `B.cs`.

After, A (recommended): as today; only a tab in the file that holds the diagnostic, `A.cs`, withholds the fix.

After, B: no fix offered, because `B.cs` holds a tab in its code.

Neighbour: with the tab in `A.cs` and none in `B.cs`, no fix is offered under either option (question 1, A). The option covers every fix that changes more than one file: the naming rules, RH2001 (Private auto-implemented properties should not be used), and any other that renames across files.

Why A: a rename only replaces a name in the other file, so its tabs do not matter, and the user would not see which file blocks the fix.

## Internal choices

Recommendations for the full draft; none changes an output beyond the answers above.

- The rule becomes one new requirement in `shared/code-fixes.md`, next to SHARED-FIX-012, stated by its cause (a tab RH5601-001 reports). Alternative: a sentence in each rule's spec.
- A Fix All leaves a document that holds such a tab unchanged and fixes the others in its scope, as SHARED-FIX-012 states for its own case. Alternative: none that agrees with question 1, A.
- The tab conditions this makes unreachable leave SHARED-FIX-007, SHARED-FIX-013, SHARED-STMT-007, SHARED-BRACE-003, SHARED-ATTR, RH3004, RH3005, RH5110, and RH7004, with their examples. RH5202's own handling of tabs inside raw strings stays, because that is what RH5202 reports.
- A formatter requirement about tabs stays: the CLI and whole-document formatting still receive them.
- No rule page changes for a withheld fix; whether `general-notes.md` or `RH5601.md` names the new general rule is settled in the full draft, because under question 1, A it affects every rule in the normal case of a tab-indented file.

Facts for that draft:

- RH5601's Fix All on a tab-indented file leaves the tabs in front of the second and later lines of a `///` comment (run on `main`). RH5601 does not report them, so they do not block the other fixes afterwards.
- RH5601 and its fix use the same two checks to exclude tabs in literals, comments, and disabled text, so a tab that blocks can be removed by its fix. The exception is a document SHARED-FIX-012 already excludes from every fix.

## Follow-up candidates

_None._
