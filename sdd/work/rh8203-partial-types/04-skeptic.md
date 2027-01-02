Role: skeptic
Commit: 3fd8150 (production code identical to base fdd8624)
Verdict: proceed

The run's prompt carried no intended fix or expected verdict. Every "today" below was observed with `scripts/apply-fix.sh --diagnostics-only RH8203 <dir>` under LF and CRLF with equal results, and the fixtures compile (`scripts/compile-fixture.sh`: 15 fixtures, 0 with errors; the cost inputs of row 18 and the RH1003 input at the end were not compiled on their own). "After" is derived from RH8203-001 and RH8203-004; where a one-part counterpart decides it, that counterpart was run.

## Premise

Real, and reached by a caller: every compiler or IDE run of the analyzer over a partial type.

- `OnDeclaration` reads the first comment of the reported part and, through `GetExpandedDocumentationOfAllParts`, the joined comments of all parts; either one makes the part reported, and a `cref` on either one silences it. That is cases 2 and 3 of the issue and the new reports of option A.
- `CanInheritDocumentation` reads `BaseList` of the reported part alone. That is case 1.
- Nothing in the rule asks `PartialTypeDocumentation.IsInMarkedPart`. That is the report inside a `[GeneratedCode]` part.

The issue's claim that SHARED-DOC-026 gives a partial type "one report" holds only for the rules that require documentation and RH8108. The maintainer's answer 1A is consistent with the rest of that requirement.

No conflict found:

- An accepted change doc (`2026-12/documentation-as-bound-and-rendered.md`) makes ten rules silent in a marked part and calls the other rules outside its decision, so RH8203 may join them.
- RH8001 to RH8010 judge the joined documentation and do not change.
- `CanInheritDocumentation` has one other caller, RH8201, which registers no type kind, so a changed answer for types does not reach it.
- RH8203 has no code fix and no formatter counterpart.

Every entry of the change doc is covered by a row of the question the maintainer answered, or by SHARED-DIAG-001 (entry 7, as well as constructors, operators, and the other kinds it does not show).

The *After* verdicts of entries 3 to 5 for hand-written parts agree with today's verdict on a type in one part with the same comments and base list (run for `A`, `B`, `E`, `F`, and `H` of entry 4, whose shapes entries 3 and 5 repeat).

## Mechanism and candidates

The rule takes three facts from the wrong set of parts: the `<inheritdoc>` from the reported part and all parts together, the base list from the reported part alone, and "generated" from no part. A declaration fails when one of these sets gives another answer than the right one: the part's own comments, the base lists of all parts, and the part with the type declarations around it.

Dispatch: `DocumentationAnalysisUtilities.DocumentableDeclarationKinds`. The first two facts concern the members of it that are a `TypeDeclarationSyntax` (class, struct, interface, record, record struct, union); the third concerns all 18 kinds.

## Breaking inputs

Classes that reach the change: FC-003, FC-015, FC-024, FC-046. Matrices that apply: *Parents of the handled node* (nesting: a part at the top, in a type, in a marked part, two levels deep) and *Cost on the analyzer path*. The others concern rewrites, the picking of list elements, expression types, or columns.

Besides the examples of the specs and the change doc, the tests must cover these. "None found" means no existing test for RH8203 on a partial *type*; `PartialMemberInheritdocTests` pins the comment shapes for members only, and `MarkedPartDocumentationTests` pins the marked-part shapes for other rules only.

| # | Input | Today | After | Existing test |
|---|---|---|---|---|
| 1 | `<inheritdoc/>` on part 1, part 2 `: object` (the symbol does not show that this list is written) | element | not reported | none found |
| 2 | `partial record` and `partial record struct` without a base list (the compiler adds `IEquatable<T>`) | element | element | none found |
| 3 | `C` without and `C<T>` with a base list in one namespace, each in two parts | `C`: element and name; `C<T>`: the element of the part without the list | `C` on its element only; neither part of `C<T>` | none found |
| 4 | partial union: `<inheritdoc/>` on part 1, part 2 `: I` | element | not reported | none found |
| 5 | three parts: `<summary>`, `<inheritdoc/>`, `<inheritdoc cref="object"/>` | name 1, element 2 | element 2 | none found |
| 6 | three parts, base list on the last one only, `<inheritdoc/>` on the first and the last | element 1 | not reported | none found |
| 7 | part 1 `<inheritdoc/>`, `// Note`, `<summary>` (a comment that documents nothing) / part 2 `<inheritdoc/>` | name 1, element 2 | element 2 | members only |
| 8 | one part with `<inheritdoc/>` and a later comment with `<inheritdoc cref="object"/>` / `<summary>` | element, name | element | members only |
| 9 | one part with `<inheritdoc cref="object"/>` and a later comment with `<inheritdoc/>` / `<inheritdoc/>` | not reported | element 2 only | members only |
| 10 | part 1 `<remarks>`, then a later comment with `<inheritdoc/>` and malformed XML / `<summary>` | not reported | not reported, as in one part | members only |
| 11 | `/** <inheritdoc/> */`, `<inheritdoc></inheritdoc>`, and a nested `<remarks><inheritdoc/></remarks>` on another part | every part with a comment | the top-level elements only | none found |
| 12 | inside a `[G]` part: constructor, static constructor, destructor, indexer, event, field-like event, operator, conversion operator, a member of an extension block, and a member two nested types deep | every element | not reported | none found |
| 13 | inside a `[G]` part: a nested type that carries another attribute (`[Serializable]`); and a hand-written part with another attribute next to a `[G]` part | element, element | not reported; element | none found |
| 14 | the defining part of a partial method in the `[G]` part, the implementing part hand-written, both with `<inheritdoc/>` | both elements | the implementing part's element only | none found |
| 15 | both parts of a nested partial type inside one non-partial `[G]` type; a `partial` type with one part that carries `[G]` | not reported | not reported | none found |
| 16 | an `<include>` that brings in `<inheritdoc/>`, with the parts in two files and the path relative to the part's file | not run | name of that part only | members only |
| 17 | parts in separate files, the order of the files exchanged | `01-spec-author.md`, `02-skeptic.md` | order changes nothing | the unjudged union only |
| 18 | cost: many parts of one type | 1,000 and 4,000 parts in one file finish (8 s and 16 s for the whole runner, LF and CRLF, startup included) | grows no faster, never with the square of the parts | none found |

Already pinned, no new test: a partial union whose other part holds a `param` or `paramref` element, in one and in two files (`VerifyNoDiagnosticForInheritdocOnPartialUnionWhose...`); the constructor and interface-member lookups, which read the symbol (a constructor whose type has the base list on the other part was run and is right today).

Fixtures of the rows whose text is not exact:

```csharp
/// <inheritdoc/>
public partial class C { }

public partial class C : object { }
```

```csharp
/// <remarks>R</remarks>

/// <inheritdoc/>
/// <remarks>a & b</remarks>
public partial class A { }

/// <summary>A</summary>
public partial class A { }
```

```csharp
using System.CodeDom.Compiler;

/// <summary>C</summary>
public partial class C
{
    /// {|RH8203:<inheritdoc/>|}
    public partial void Run() { }
}

[GeneratedCode("G", "1")]
public partial class C
{
    /// <inheritdoc/>
    public partial void Run();
}
```

The corpus holds the common neighbour: `thoenissen/Scruffy`, `Scruffy.Data/Entity/Migrations/20260222153844_Update91.cs`, has `<inheritdoc />` and the base list on the hand-written part, and a `.Designer.cs` part without either. It is not reported before or after.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer RH8203 | must change |
| Other analyzers, RH8201 included | must stay |
| Code fix, Fix All | not involved; RH8203 has none |
| Formatter, CLI, Playground | not involved |
| `Reihitsu.Core` | not involved; the helpers for a part's own documentation and for a marked part are in `Reihitsu.Analyzer.Core` |
| `documentation/rules/RH8203.md`, resource texts | must stay; every statement holds after the change |
| Tests | must change |

## Refuse option

Report nothing for a type in several parts, as SHARED-DOC-019 does for some unions: one condition. It removes every false report, but also the correct ones, such as an `<inheritdoc/>` on both parts of a type without a base list, and it contradicts answer 1A. Not recommended. The requested change is small too: `XmlDocumentationExpander.GetOwnDocumentation` and `PartialTypeDocumentation.IsInMarkedPart` already make two of the three decisions, and no helper yet answers whether any part of a type has a base list. The code runs in analysis only, so the limit on special cases does not apply. Declaring a shape unsupported is no option: no formatter entry point is involved.

Simpler still: _None._

## Output questions

_None._

## Question tables

_N/A._ No new output question; the table of question 1 was completed in `02-skeptic.md` and answered.

## Internal choices

Question 12: both changed requirements state the boundary by its cause — the verdict of a type in one part with the same leading trivia, and "in generated code" as SHARED-DOC-026 names it. What another part may hold is listed only to illustrate it. No member is missed.

Question 14 for the entries of `03-spec-author.md`:

- **A paragraph in RH8203-004 instead of a new requirement:** no; the verdict per part is the same wherever it stands.
- **The marked part in RH8203-001 as a reference to SHARED-DIAG-001:** no; SHARED-DIAG-001 demands the same output without it.
- **SHARED-DOC-026 keeps its text:** no; its sentence about rules that check a written element already covers RH8203.

Mine:

- **The union exception in RH8203-001.** Its paragraph on parts says that each part with `<inheritdoc/>` MUST be reported "whatever the other parts carry", while the paragraph before it and RH8203-004 except a union with a parameter element on any part. Recommended, not blocking: name the exception in that sentence as well. Visible output: no; both readings are settled by the explicit exception in RH8203-004, by SHARED-DOC-019, and by existing tests.

## Issue goals

- Lane `bug-fix` and "one documentation and one report": dropped. No requirement covered the output, and the answer gives each part its own report. Visible output: decided by answer 1A.
- Case 2 asks only that the hand-written part is not reported; the run also drops the report in the generated part, which SHARED-DIAG-001 demands.
- "Check them in separate files": done in `01-spec-author.md`; kept as rows 16 and 17.

## Architecture findings

_None._ Which part is generated has one owner, `PartialTypeDocumentation`, and so does the documentation of one part, `XmlDocumentationExpander`; a private copy of either in the rule would be one.

## Follow-up candidates

The candidate of `01-spec-author.md` about RH8201 and RH8202 is wider than these two rules: RH1003 reports in a marked part as well (run), so the cause is not in the documentation rules. The compiler hides reports in a type marked with `[GeneratedCode]`, but not in a marked part of a type with several parts, and a rule is silent there only when it asks itself. Other rules were not run.

```csharp
using System.CodeDom.Compiler;

/// <summary>C</summary>
public partial class C { }

/// <summary>C</summary>
[GeneratedCode("G", "1")]
public partial class C
{
    /// <summary>M</summary>
    /// <param name="name">N</param>
    /// <returns>R</returns>
    public string M(string name)
    {
        return {|RH1003:"User: " + name + ", Id: " + name|};
    }
}
```

Facts for the filter: a report damages no user code; `no corpus hit` — no C# file of `thoenissen/Scruffy` names the attribute, and none in this repository's `src/` applies it. No output question: SHARED-DIAG-001 decides it. No open issue besides thoenissen/Reihitsu#2606 names `GeneratedCode`.
