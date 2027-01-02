Role: skeptic
Commit: 51aa5d8 (code identical to base fdd8624)
Verdict: table checked

## Output questions

No new question. One finding about the question handed over, for the lead to decide before it is asked.

**The principle of question 1 appears to be resolved on the side of A by unchanged requirements.** The handover says that no requirement covers rows 1 to 9 and that SHARED-DOC-026 leaves RH8203 out. Only its list of rules that *require* documentation does. Its scope paragraph goes on, for a class, struct, interface, record, record struct, or union:

- SHARED-DOC-026: "The rules that check a written element judge the comment of each part on its own, as SHARED-DOC-020 and the second paragraph of SHARED-DIAG-004 state; RH8030-001 names the one case in which another part keeps an empty summary from being reported."
- SHARED-DOC-025 names the rules that check a written element: "... RH8201 to RH8204 ...", so RH8203 is one.
- SHARED-DIAG-004, second paragraph, which RH8203 lists under *Uses*: such a rule "MUST report each part whose own text breaks the rule, located on that part, also when another part of the same declaration writes what this part omits", and a fact about the whole declaration "is still decided by the symbol".

Together they give exactly one output for rows 1 to 9, the one of column A, rows 5 and 9 included. Option B contradicts SHARED-DOC-026 and would need that requirement changed.

Against it: RH8203-001 and RH8203-004 each say that they do not cover the parts of a partial type (this limits those two requirements and demands no other output); SHARED-DIAG-004 names RH8203 by example only for a partial *member*, with a list it calls incomplete; and the issue names the output as an output question. `squad/maintainer.md`, *Ask unless an example decides it*, makes "resolved" depend on a requirement whose statement gives exactly one output. If the lead does not take the statements above as that, the question is asked with the corrections below.

Recommendation either way: A.

## Question tables

Checked against `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.OnDeclaration` (the part's first comment and the joined expansion, each: no `<inheritdoc>`, plain, `cref`; the expansion also discarded), `DocumentationAnalysisUtilities.CanInheritDocumentation`, `DocumentableDeclarationKinds`, and `IsUnjudgedUnion`, `XmlDocumentationExpander.GetExpandedDocumentationOfAllParts`, and the generated-part predicate of `PartialTypeDocumentation` (`GetGeneratedPartPredicate`, `GetMarkedParts`).

**Opening question:** it is the principle behind rows 1 to 9. Rows 10 to 20 do not depend on it; both options give the same output there. The "two points both options share" need a third: what the comment of a generated part holds, a `cref` or malformed XML included, does not change the verdict on a hand-written part (N5, N6).

**The table is not complete.** Missing rows, every *Before* observed. "Later/included" is an `<inheritdoc/>` in a second comment behind a blank line or from an `<include>`:

| Row | Part 1 / part 2 | Before (`main`) | After, A | After, B |
|---|---|---|---|---|
| N1 | later/included / later/included | name 1, name 2 | name 1, name 2 | name 1 |
| N2 | later/included / `<inheritdoc/>` | name 1, element 2 | name 1, element 2 | name 1 |
| N3 | `<inheritdoc/>` / later/included | element 1, name 2 | element 1, name 2 | element 1 |
| N4 | `<inheritdoc cref="object"/>` / later/included | not reported | **name 2 (new report)** | not reported |
| N5 | generated part with `<inheritdoc cref="object"/>` / `<inheritdoc/>` | not reported | **element 2 (new report)** | **element 2 (new report)** |
| N6 | generated part with malformed XML / later/included | not reported | **name 2 (new report)** | **name 2 (new report)** |
| N7 | nested partial type: `<summary>` / `<inheritdoc/>` on the part inside a containing type's `[G]` part | name 1, element 2 | not reported | not reported |
| N8 | row 19, the other declarations in the `[G]` part: nested class, enum, delegate, field, property, and the implementing part of a partial method | its element | not reported | not reported |
| N9 | other side of row 19: a hand-written defining part with `<inheritdoc/>`, whose implementing part lies in the `[G]` part of the type | element of the defining part | as before | as before |
| N10 | other side of the class: a `partial` type with one part, `<inheritdoc/>` | element | as before | as before |

- N1 to N3 show where the options differ besides row 2; the table has the later/included form only next to a part without an `<inheritdoc>`. N4 is row 5 with the plain element in the later/included form. Row 5 also holds when its `cref` element is later/included (both observed: not reported); one sentence under the table is enough.
- N5 and N6 are new reports under **both** options, and the message names new reports only for A. N5 and N6 were observed with the generated part first, for a part marked `[G]` and for one in a `*.g.cs` file. N5 with the generated part second (run for the `*.g.cs` form only) is reported on element 1 today and stays.
- N7 corrects "both ways a part is generated": there are three (SHARED-DOC-026) — a generated file, the attribute on the part, the attribute on a type declaration around it.
- N9: the attribute stands on the type's part, not on the member, so "nor either part when one of them carries the attribute" (RH8203-004) does not apply.

Rows to drop because no caller reaches them: none. Row 20 may be left out of the message: SHARED-DOC-019 decides it with an example for RH8203, and nothing changes.

Rows 1, 2, 5, 7, 8, 9 were run again with the results the handover states, as was row 14 with a base list on the `[G]` part (name 1 only). A malformed comment that holds the `<inheritdoc/>` itself (`/// <inheritdoc/>` and `/// <remarks>a & b</remarks>` in one comment) is reported on its element today and under both options; it needs no row.

### Commands and fixtures

`scripts/compile-fixture.sh <dir>`: 19 compiled, 0 with errors. `scripts/apply-fix.sh --diagnostics-only RH8203 <dir>`: 0 analyzer failures, 0 parse errors, LF and CRLF equal. The `<include>` forms of N1, N4's counterpart for row 5, and the generated-file forms of N5 and N6: a scratch `net11.0` project with `GenerateDocumentationFile`, the built `Reihitsu.Analyzer.dll`, and explicit `Compile` order, `dotnet build`. N2 to N4 were run with the later comment only, not with `<include>`.

N1 (N2, N3, and N4 replace one of the two comments by the one their row names):
```csharp
/// <remarks>R</remarks>

/// <inheritdoc/>
public partial class {|RH8203:C|} { }

/// <remarks>R</remarks>

/// <inheritdoc/>
public partial class {|RH8203:C|} { }
```

N5, before (after, A and B: `<inheritdoc/>` of the second part is reported):
```csharp
using System.CodeDom.Compiler;

/// <inheritdoc cref="object"/>
[GeneratedCode("G", "1")]
public partial class C { }

/// <inheritdoc/>
public partial class C { }
```

N6, before (after, A and B: the name of the second part is reported):
```csharp
using System.CodeDom.Compiler;

/// <remarks>a & b</remarks>
[GeneratedCode("G", "1")]
public partial class C { }

/// <remarks>R</remarks>

/// <inheritdoc/>
public partial class C { }
```

N7, before (after, A and B: not reported):
```csharp
using System.CodeDom.Compiler;

/// <summary>O</summary>
public partial class O
{
    /// <summary>N</summary>
    public partial class {|RH8203:N|} { }
}

[GeneratedCode("G", "1")]
public partial class O
{
    /// {|RH8203:<inheritdoc/>|}
    public partial class N { }
}
```

N8 and N9, before (after, A and B: only the element of the defining part of `A` is reported):
```csharp
using System.CodeDom.Compiler;

/// <summary>O</summary>
public partial class O
{
    /// {|RH8203:<inheritdoc/>|}
    public partial void A();

    /// <summary>B</summary>
    public partial void B();
}

[GeneratedCode("G", "1")]
public partial class O
{
    /// <summary>A</summary>
    public partial void A() { }

    /// {|RH8203:<inheritdoc/>|}
    public partial void B() { }

    /// {|RH8203:<inheritdoc/>|}
    public class Nested { }

    /// {|RH8203:<inheritdoc/>|}
    public enum En { X }

    /// {|RH8203:<inheritdoc/>|}
    public delegate void D();

    /// {|RH8203:<inheritdoc/>|}
    public int F;

    /// {|RH8203:<inheritdoc/>|}
    public int P { get; set; }
}
```

## Internal choices

Question 14 for the spec author's entries:

- **Partial types written into RH8203-001 and RH8203-004, or a new shared requirement:** no. Both places state the same verdict per part, and the output follows the verdict, not its place. SHARED-DOC-026 already holds the principle, so a new shared requirement would restate it.
- **`documentation/rules/RH8203.md` unchanged:** no, under A. Each statement of the page holds for every row, and `general-notes.md` already says that code marked with `[GeneratedCode]` is not analyzed. Under B it is not internal: the second `<inheritdoc/>` of row 2 would stay unreported against the page's "only allows `<inheritdoc/>` on declarations that actually inherit", so the page would need a sentence.
- **Row 19 in the run or as a follow-up:** yes, the diagnostic differs: `/// <inheritdoc/>` on a method in the `[G]` part is not reported when it is in the run, and its element is reported when it is not. It is not an open output question: SHARED-DIAG-001 demands "not reported" for "code marked with `[GeneratedCode]`". Only the scope is left, which the lead decides. If it is taken, it covers every declaration kind of N8, not the method alone, with N9 as the boundary.

None of my own.
