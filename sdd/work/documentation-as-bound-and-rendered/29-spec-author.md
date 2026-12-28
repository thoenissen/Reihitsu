Role: spec author
Commit: b4da26c
Verdict: spec written

Repair round 1, the answer of batch 4. The prompt carried the answer to carry out; it carried no hoped-for verdict. The change doc stays `Accepted`: entry 8 holds the answered outputs and rows that follow from them.

## Changed requirements
- SHARED-DOC-026 — A partial type has one documentation and one report — changed: a part is also generated code when the attribute is written on a type declaration around it, at any depth. Stated for RH8001 to RH8010 and RH8108, and through RH8101-001 for malformed XML; new example.
- RH8101-001 — An undocumented parameter is reported — changed through SHARED-DOC-026, to which it already refers for which part is generated; its normative text is as before, and it has a new example.

Read and left alone, because they refer to generated code without saying which part it is: SHARED-DOC-002, SHARED-DOC-022, SHARED-DOC-025, RH8030-001, RH8203. No requirement, `Uses` row, or code owner was added or removed. The rule pages already say that documentation in generated code does not count.

Change doc: `Affected requirements`, one bullet in *What*, entry 8, one decision, one rejected alternative. The bullet and the decision of entry 7 now say "these ten rules" instead of "the rules this change touches", since this answer touches more rules.

## Examples for the tests
SHARED-DOC-026 (the new example), RH8101-001 (the new example), and entry 8 of the change doc.

## Examples checked
Not compiled and not run, because this part of the round may not build: the three examples above, and the two inputs under *Output questions*. `scripts/apply-fix.sh`, `scripts/compile-fixture.sh`, and `scripts/test.sh --project architecture` were not run either.

- *Before* in entry 8: the rows of `Generic`, `Documented`, and `Undocumented` are the outputs recorded in batch 4. The rows of `Described`, `Malformed` (RH8001, RH8108, RH8101), and `Generated` are read from the code and have to be checked on `main`.
- *After* needs code that is not written yet. A test has to compile each example.

## Output questions

The list in the answer is complete and leaves out rules that the same decision reaches. The specs and the change doc do not extend it. Tests for the listed rules do not need the answer, but the implementer does: `PartialTypeDocumentation` decides for all these rules together, so changing it there also gives option A in both questions.

**1 · RH8035 · Non-private unions must be documented, and RH8036 for private unions — a part inside a marked part**

Input:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <summary>Text</summary>
    public partial union Figure { }                 // 1

    public partial union Shape { }                  // 2
}

/// <summary>Outer</summary>
public partial class Outer
{
    public partial union Figure(int, string);       // 3

    public partial union Shape(int, string);        // 4
}
```

Before (`main`): `Figure` not reported; RH8035 on 2.

After, A (recommended): RH8035 on 3 and on 4, as RH8001 reports classes after batch 4.

After, B: as on `main`.

The list of rules, RH8035 and RH8036, is complete.

Why: a union is documented by the same rule as a class, and the report on 2 stands in code that a generator rewrites.

Touches SHARED-DOC-026, RH8035-002, RH8036-002.

**2 · RH8030 · Element documentation must have summary text — malformed XML in a part inside a marked part**

Input:

```csharp
using System.CodeDom.Compiler;

[GeneratedCode("Generator", "1.0")]
public partial class Outer
{
    /// <remarks>a & b</remarks>
    public partial class Nested { }                 // 1
}

/// <summary>Outer</summary>
public partial class Outer
{
    /// <summary></summary>
    public partial class Nested { }                 // 2
}
```

Before (`main`): RH8001 on 1; RH8030 not reported.

After, A (recommended): RH8030 on the `<summary>` of 2. RH8001 is not reported, as batch 4 decides.

After, B: nothing is reported.

The list of rules, RH8030, is complete.

Why: with B, nobody is told about the empty summary; when the attribute is on the nested part itself, RH8030 already reports it.

Touches SHARED-DOC-026 and RH8030-001, which already says that malformed XML in a part in generated code changes nothing. The answer's words "malformed XML in it changes nothing" point to A as well, but RH8030 is not in its list.

## Internal choices
- "Inside a marked part" is stated as the attribute on a type declaration around the part, at any depth. Alternative: only the directly containing declaration, which would treat `Deep` in the example differently without a reason.
- SHARED-DOC-026 names the rules it decides and leaves every other rule unspecified for such a part. When both questions are answered with A, the sentence that limits the rules can go.

## Follow-up candidates
_None._
