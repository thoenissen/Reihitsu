Role: spec author
Commit: 7ea0902 (production code as on 1787428)
Verdict: shape question

No spec, change doc, or rule page is written yet: the three output questions below decide what RH5104-001, RH5104-002, and the withheld-fix requirement say.

## Changed requirements

_None yet._ Planned after the answers: RH5104-001 and RH5104-002 changed; one new requirement (RH5104-008) when question 3 is answered with A or C; `Uses` gains SHARED-COMMENT-001 and SHARED-COMMENT-003.

## Examples for the tests

_None yet._

## Examples checked

Every input and every result of the questions compiles (`scripts/compile-fixture.sh`). Today's reports were taken twice: with `scripts/apply-fix.sh --diagnostics-only RH5104`, and by running the built analyzer on trees parsed with `None`, `Parse`, and `Diagnose`. Which declaration a comment documents was read from the compiler's symbol documentation and from CS1587.

| Input | `None` | `Parse` and `Diagnose` | The comment documents |
|---|---|---|---|
| `int _a; /// Number of items.` in front of `int _b;` | reported | not reported | `_b` |
| `A, /// tail` in front of the enum member `B` | reported | not reported | `B` |
| `int _c; /** c */ int _d;` | reported | not reported | `_d` |
| `/** <summary>M</summary> */ void M() { }` | reported | not reported | `M` |
| `void M() { } /// tail`, last member; its `/** tail */` twin | reported | not reported | nothing (CS1587) |
| `M(); /// tail` in a body | reported | not reported | nothing (CS1587) |
| `int _a; /// tail`, then `// note`, then `/// <summary>B</summary>` and `int _b;` | reported | not reported | nothing (CS1587) |
| a comment behind, or in front of, a multi-line `$"""` on the string's last or first line | not reported | not reported | – |

`None` is what `dotnet build` passes for a project without `GenerateDocumentationFile`, `Parse` and `Diagnose` what an editor or `dotnet format` passes (`sdd/policy.md`, *Supported inputs*).

## Output questions

**1 · RH5104 · Comments must be on their own line — a `///` behind code that documents the next member**

Input:
```csharp
class C
{
    int _a; /// Number of items.
    int _b;
}
```

The compiler reads this comment as the documentation of `_b`, not of `_a`.

Before (`main`): reported in a build without a documentation file, where the fix would move it above `_a`; not reported in the editor or in a build with a documentation file.

After, A (recommended): not reported anywhere.

After, B: reported everywhere, no fix offered:
```csharp
class C
{
    int _a; {|RH5104:/// Number of items.|}
    int _b;
}
```

The other side of the boundary, the same under A and B — a `///` or `/** */` that documents nothing is reported everywhere, as decided before:
```csharp
class C
{
    int _a;

    void M()
    {
        M(); {|RH5104:/// tail|}
    }

    void N() { } {|RH5104:/// tail|}
}
```

Why A: the comment is documentation, not a remark on the line, and in the editor two rules already report it: RH8303, whose fix moves it onto its own line above `_b`, and RH8401, whose fix turns it into `// Number of items.`, which RH5104 then reports; the cost of A is that a build without a documentation file loses the report.

Touches RH5104-001, RH5104-002, SHARED-COMMENT-001, SHARED-DOC-004. The answer holds for every member and enum member, and for `/** */` in the same place.

**2 · RH5104 · Comments must be on their own line — a documentation comment in front of its own member, on the same line**

Input:
```csharp
class C
{
    /** <summary>M</summary> */ void M() { }
}
```

Before (`main`): reported in a build without a documentation file; not reported in the editor or in a build with a documentation file.

After, A (recommended): not reported anywhere.

After, B: reported everywhere, and the fix gives:
```csharp
class C
{
    /** <summary>M</summary> */
    void M() { }
}
```

The other side of the boundary, unchanged under A and B — an ordinary comment there is reported everywhere:
```csharp
class C
{
    {|RH5104:/* M */|} void M() { }
}
```

Why A: the shared rule for comments excludes a comment that documents a declaration, and the same source gives the same diagnostics whatever the project setting; no other rule was found to report this line, so B is the choice if the line itself should be flagged.

Touches RH5104-001, RH5104-002, SHARED-COMMENT-001.

**3 · RH5104 · Comments must be on their own line — the fix for a `///` behind the last member**

Input:
```csharp
class C
{
    void M() { } {|RH5104:/// tail|}
}
```

The comment documents nothing here. Moved above the line, it becomes the documentation of `M`, or is appended to the documentation `M` already has.

Before (`main`): not reported in the editor, so no fix there.

After, A (recommended): reported, no fix offered.

After, B: the fix moves the comment as written; it now documents `M`:
```csharp
class C
{
    /// tail
    void M() { }
}
```

After, C: the fix moves the comment and writes it as an ordinary comment (`/** tail */` becomes `/* tail */`):
```csharp
class C
{
    // tail
    void M() { }
}
```

The other side of the boundary, the same under A, B, and C — where the moved comment still documents nothing, the fix is offered and the comment keeps its text:
```csharp
class C
{
    void M()
    {
        M(); {|RH5104:/// first|}
    } {|RH5104:/// second|}
}
```
```csharp
class C
{
    void M()
    {
        /// first
        M();
    /// second
    }
}
```

Why A: a fix that only moves a comment should not change the documentation of a member; RH8401 already reports this `///` and its fix writes `// tail`, after which this fix is offered.

Touches RH5104-004, SHARED-FIX-003 (*Documentation*). That bullet does not decide it: it forbids making a comment document a declaration it did not document, but exempts a comment the fix's own rule reports. The withheld class, by its cause: the comment is a `///` or `/** */` comment, and at the start of the line it would be in front of the first token of a declaration that takes documentation.

### Decided already, for the change doc

These follow the recorded answers thoenissen/Reihitsu#1117 Q2, Q3, and Q5 and need no question:

- `///` and `/** */` that document nothing, sharing a line with code: reported in every documentation mode, one diagnostic per `///` line (SHARED-COMMENT-003).
- A comment outside a multi-line interpolated string that shares a line with it is reported. Behind the string, no fix is offered (RH5104-006 as it stands). In front of the string, the line starts outside the literal, so the fix is offered (RH5104-004 as it stands); the issue names only the first case, and the answer "only comments inside an interpolation are" exempt gives this output as well:
```csharp
class C
{
    void M(string s)
    {
        var x = 1;
        M($"""
          {x}
          """ {|RH5104:/* c */|});
        M(
            {|RH5104:/* d */|} $"""
                    {x}
                    """);
    }
}
```

## Internal choices

- `/** */` that documents nothing is covered in this run together with `///`, although the issue names only `///`: SHARED-COMMENT-001 treats every kind alike and thoenissen/Reihitsu#1117 Q2 decided it. Alternative: leave it to thoenissen/Reihitsu#1077, which would write a requirement known to be incomplete.
- The exemption for interpolated strings is stated by the comment's position: it lies between the first and the last token of an interpolated string that spans several lines, whichever enclosing one. Alternative: "a token of the interpolated string", the wording the issue asks to replace.
- The issue's constraint on the shared string-line helper does not apply: RH5104 does not use it, and thoenissen/Reihitsu#951 is closed.
- The third goal of the issue (blank line below a `/* */` line) is dropped: its comment of 2026-10-25 and RH5104-005 already settle it.
- The rule page stays unchanged: it already says that a comment must not share a line with code.

## Follow-up candidates

_None._ RH8303 also reports a `///` that documents nothing, such as `M(); /// tail`, and its fix moves it below that statement; open issue thoenissen/Reihitsu#1341 covers RH8303 for such comments. Until it is done, both rules report that line in the editor and their fixes move the comment to different places.
