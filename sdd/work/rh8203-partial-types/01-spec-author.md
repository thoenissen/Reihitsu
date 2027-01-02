Role: spec author
Commit: 859c355e (code identical to base fdd8624)
Verdict: shape question

No spec or change doc is written yet: the answer to question 1 decides whether RH8203 judges a partial type part by part or as one documentation, and the whole draft follows from it.

## Changed requirements

None yet. After the answer: RH8203-001, RH8203-002, and RH8203-004, which leave the parts of a partial type uncovered today, and SHARED-DIAG-004 or SHARED-DOC-026, whichever of the two principles is chosen, with a change doc in either case.

## Examples for the tests

None yet. The rows below are the seed.

## Examples checked

Every *Before* cell was run on the code of `main`:

- All rows with the parts in separate files: one scratch project outside the repository (`net11.0`, `GenerateDocumentationFile` on, the built `Reihitsu.Analyzer.dll` as analyzer), `dotnet build`. Files named `*.g.cs` stand for the generated-file rows.
- The rows without a generated file also with both parts in one file, under LF and CRLF: `scripts/apply-fix.sh --diagnostics-only RH8203 <fixture-dir>` over 31 fixtures, 0 analyzer failures, 0 parse errors. The reports are the same as in separate files, except for the include rows: the runner has no included file next to the fixture, so those come from the build alone.
- `scripts/compile-fixture.sh <fixture-dir>`: 31 compiled, 0 with errors.
- Type kinds: row 1 was run for class, struct, interface, record, record struct, and union, with the same two reports for each.
- Parts in the opposite order were not run, except where a row says so (rows 4 and 5 are each other's reverse).

The *After* cells are derived from the principle of each option; nothing is built.

## Output questions

**1 · RH8203 · Inheritdoc must be used with inheriting class — a partial type**

Principle: when a type that inherits nothing is written in several parts, is each part judged by its own comment, or is the type judged once by the comments of all its parts?

- **A (recommended)** — part by part: every hand-written part whose own comment holds `<inheritdoc/>` is reported, and a part whose comment holds none never is. Partial methods and properties already work this way.
- **B** — once per type: the comments of the hand-written parts count as one comment, and only the first `<inheritdoc>` in it is judged, so the type gets at most one report.

Both options share two points: a base list on any part, generated or not, counts for the whole type, and nothing is reported in generated code.

In the table, "element n" is a report on the `<inheritdoc/>` of part n, and "name n" a report on the type's name in part n. `[G]` stands for a part marked `[GeneratedCode]`.

| Row | Part 1 / part 2 | Before (`main`) | After, A (recommended) | After, B |
|---|---|---|---|---|
| | **No part has a base list** | | | |
| 1 | `<summary>` / `<inheritdoc/>` | name 1, element 2 | element 2 | element 2 |
| 2 | `<inheritdoc/>` / `<inheritdoc/>` | element 1, element 2 | element 1, element 2 | element 1 |
| 3 | `<inheritdoc/>` / no comment | element 1 | element 1 | element 1 |
| 4 | `<inheritdoc/>` / `<inheritdoc cref="object"/>` | element 1 | element 1 | element 1 |
| 5 | `<inheritdoc cref="object"/>` / `<inheritdoc/>` | not reported | **element 2 (new report)** | not reported |
| 6 | `<include>` that brings in `<inheritdoc/>` / `<summary>` | name 1, name 2 | name 1 | name 1 |
| 7 | `<inheritdoc/>` in a second comment behind a blank line / `<summary>` | name 1, name 2 | name 1 | name 1 |
| 8 | `<inheritdoc/>` / malformed XML (`a & b`) | element 1 | element 1 | element 1 |
| 9 | part 1 as in row 6 or 7 / malformed XML | not reported | **name 1 (new report)** | not reported |
| | **A part has a base list** | | | |
| 10 | `<inheritdoc/>` / no comment, `: Base` | element 1 | not reported | not reported |
| 11 | `<summary>` / `<inheritdoc/>`, `: Base` | name 1 | not reported | not reported |
| 12 | `<inheritdoc/>` / `<inheritdoc/>`, `: Base` | element 1 | not reported | not reported |
| 13 | `<inheritdoc/>` / `: Base` on a part in a generated file or `[G]` | element 1 | not reported | not reported |
| | **Part 2 is generated, no base list** | | | |
| 14 | `<summary>` / `[G]` `<inheritdoc/>` | name 1, element 2 | not reported | not reported |
| 15 | `<summary>` / `<inheritdoc/>` in a generated file | name 1 | not reported | not reported |
| 16 | `<inheritdoc/>` / `[G]` `<inheritdoc/>` | element 1, element 2 | element 1 | element 1 |
| 17 | `<inheritdoc/>` / `[G]` `<summary>` | element 1, name 2 | element 1 | element 1 |
| 18 | no comment / `[G]` `<inheritdoc/>` | element 2 | not reported | not reported |
| 19 | a method with `<inheritdoc/>` that inherits nothing, inside the `[G]` part | its element | not reported | not reported |
| | **Neighbour, unchanged** | | | |
| 20 | a union with `<param>` on one part / `<inheritdoc/>` | not reported | not reported | not reported |

The type kinds are complete: class, struct, interface, record, record struct, and union behave alike, and no other type can be partial. The rows cover where an `<inheritdoc>` can come from (first comment, later comment, include), what another part can hold (a comment without it, one with it, one with `cref`, malformed XML, nothing), where the base list is, and both ways a part is generated. Rows 14 and 15 give the same result under both options when the generated part has a base list; today only name 1 is reported then.

Row 1, before:
```csharp
/// <summary>H</summary>
public partial class {|RH8203:H|}<T> { }

/// {|RH8203:<inheritdoc/>|}
public partial class H<T> { }
```

Row 1, after, A and B:
```csharp
/// <summary>H</summary>
public partial class H<T> { }

/// {|RH8203:<inheritdoc/>|}
public partial class H<T> { }
```

Row 2, before and after A:
```csharp
/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }
```

Row 2, after B:
```csharp
/// {|RH8203:<inheritdoc/>|}
public partial class C { }

/// <inheritdoc/>
public partial class C { }
```

Row 5, after A (before and after B: not reported):
```csharp
/// <inheritdoc cref="object"/>
public partial class C { }

/// {|RH8203:<inheritdoc/>|}
public partial class C { }
```

Row 9, after A (before and after B: not reported):
```csharp
/// <remarks>R</remarks>

/// <inheritdoc/>
public partial class {|RH8203:C|} { }

/// <remarks>a & b</remarks>
public partial class C { }
```

Row 10, before (after, A and B: not reported):
```csharp
public class Base { }

/// {|RH8203:<inheritdoc/>|}
public partial class Derived { }

public partial class Derived : Base { }
```

Row 14, before (after, A and B: not reported):
```csharp
using System.CodeDom.Compiler;

/// <summary>Service</summary>
public partial class {|RH8203:Service|} { }

/// {|RH8203:<inheritdoc/>|}
[GeneratedCode("Generator", "1.0")]
public partial class Service { }
```

Why A: each `<inheritdoc/>` has to be replaced where it stands, so every one is marked at once, and a partial type behaves like a partial method.

For the run, not for the question:

- Requirement IDs: RH8203-001, RH8203-002, RH8203-004 (parts of a partial type not covered), SHARED-DIAG-004 (second paragraph: independent text is judged part by part, facts about the declaration by the symbol), SHARED-DOC-026 (title "one report", but its rule list leaves RH8203 out), SHARED-DIAG-001, SHARED-DOC-019.
- Rows 10 to 13 follow from the last sentences of SHARED-DIAG-004's second paragraph, rows 14 to 19 for the reports in the generated part from SHARED-DIAG-001, row 20 from SHARED-DOC-019. What is open is the principle: rows 2, 5, and 9 differ between the options, and no requirement covers rows 1 to 9 today. The issue names the output as an output question.
- The rows come from `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.OnDeclaration`, `DocumentationAnalysisUtilities.DocumentableDeclarationKinds`, `CanInheritDocumentation`, and `IsUnjudgedUnion`, and `XmlDocumentationExpander.GetExpandedDocumentationOfAllParts`.
- The issue's text for case 2 covers the report on the hand-written part alone; row 14 also drops the one on the element in the `[GeneratedCode]` part. Rows 5, 9, and 19 are not in the issue.

## Internal choices

- Under A, write the partial type into RH8203-001 and RH8203-004, as "a part gets the verdict of a type declared in one part with the same leading trivia and with a base list when any part has one", and name RH8203 next to the partial type in SHARED-DIAG-004; the alternative is a new requirement in the shared spec, which a single rule would use.
- Leave `documentation/rules/RH8203.md` unchanged: what is reported in the normal case, and how to fix it, stays the same.
- Include row 19 in the run: it is the same missing check for a part marked `[GeneratedCode]` in the same rule; the alternative is a follow-up.

## Follow-up candidates

- **Other rules report inside a part of a partial type that is marked `[GeneratedCode]`** (against SHARED-DIAG-001). Run with `scripts/apply-fix.sh --diagnostics-only`: RH8201 and RH8202 each report the member below. Other rules were not run. It damages no user code by reporting; whether a fix there counts as damage was not examined. Corpus: no hit for `[GeneratedCode(` in this repository's `src/`; `thoenissen/Scruffy` was not searched. No output question: the requirement decides it.

  ```csharp
  using System.CodeDom.Compiler;

  /// <summary>S</summary>
  public partial class C { }

  /// <summary>S</summary>
  [GeneratedCode("G", "1")]
  public partial class C
  {
      /// <summary>S</summary>
      /// <value>V</value>
      public override string ToString() => "";
  }
  ```
