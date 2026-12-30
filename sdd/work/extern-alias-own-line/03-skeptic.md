Role: skeptic
Commit: 6d917e6528cb4ea02299e8be49be05448c17ee9d
Verdict: output question

The rule itself can proceed as drafted. One clause of RH5119-003, the indentation where the split line does not start like the block's first directive, is open (*Output questions*). No prompt or handover carried an intended fix.

## Premise

- Real, and reached: an analyzer reports in `dotnet build` and the IDE on any document, and the shape compiles (only CS0430 for the unknown alias). `scripts/apply-fix.sh --diagnostics-only` with RH5023, RH5103, RH5104, RH5114, and RH5404 over 25 extern alias fixtures reports no line start of an extern alias directive.
- The formatter owns the concern (FMT-BREAK-064, `MemberLineStartRewriter`), so FC-014 does not apply. `scripts/format.sh`, run twice over the same 25 fixtures, puts every extern alias directive node on its own line in the 17 files it formats (disabled text stays as written); the second pass changes 0 files. The 8 it refuses have a syntax error (7) or a comment that spans lines with code behind it (1: `/* h⏎   t */ extern alias X; extern alias Y;`, which the rule reports without a fix; the CLI reports that file as unsupported). FC-013 does not apply.
- No file under `src/` of this repository holds the shape (`grep -rn "extern alias" src --include=*.cs`: documentation comments, comments, and message texts only). `thoenissen/Scruffy` was not checked. The rule is still wanted: the maintainer chose option A of all three questions.
- P11 holds: RH5114 names another construct, and RH5114-001 keeps its boundary. No requirement of RH5114 changes.

## Mechanism and candidates

_N/A._ (new rule)

## Breaking inputs

Dispatch: `ExternAliasDirectiveSyntax`, held only by `CompilationUnitSyntax.Externs` and `BaseNamespaceDeclarationSyntax.Externs` (`NamespaceDeclarationSyntax`, `FileScopedNamespaceDeclarationSyntax`). Parsed with Roslyn 5.13.0, the token in front of such a node is one of: nothing, the `;` of an extern alias directive, the `;` of a file-scoped namespace's head, the `{` of a namespace, or, with a missing `{`, the last token of the namespace's name. A directive behind a using directive, behind `[assembly: …]`, or behind a stray `;` is CS0439 and is no node: the parser skips its text. `extern alias X extern alias Y;` (missing semicolon) gives no directive node either. So the two semicolons of RH5119-001 are the complete cause, not a list of examples, and RH5114's branch for a missing semicolon has no counterpart here.

No existing test pins an RH5119 value. "Sibling" names the RH5114 test with the same shape; the formatter rows are pinned in `HeaderElementLineStartTests`.

| Class or matrix | Candidate input | Expected | Pinned by |
|---|---|---|---|
| Parents | file; block namespace; nested namespace; file-scoped namespace; `extern alias A; namespace N; extern alias B;` | reported, fixed | none found |
| Picking an element, FC-026 | one; two; three directives; `extern alias X; extern alias X; extern alias X;` | second and later reported; one Fix All | none found |
| Boundary, FC-003 | gap of zero, one, several spaces; line break; `{` in front, on the line of `namespace` and on its own line | as RH5119-001 | none found |
| Syntax errors | `using System; extern alias X;` and `[assembly: System.CLSCompliant(true)] extern alias X;` | not reported, no node | none found |
| Syntax errors | `namespace N extern alias X;` (missing `{`) | not reported | none found |
| Skipped text, RH5119-004 | `extern alias X; ) extern alias Y;` no fix; `extern alias X; ) extern alias Y; extern alias Z;` fix for Z only; `extern alias X; extern alias Y; )` fix offered | as named | none found |
| Trivia in a gap, FC-004, FC-019 | `/* */` and `/** */` in the gap; `// b` behind the directive; a comment in front of the line's first directive | reported, no fix (SHARED-FIX-017) | none found |
| Trivia in a gap | `/* */` with a line break; `// c` and `/// c` ending the line in front | not reported | none found |
| Directives, FC-005, FC-020 | `#pragma` and `#if … #endif` on their own lines above the split line; a directive cannot stand in a gap on one line | reported, fixed, directives unchanged | none found |
| Shared conditions | a tab in the gap (SHARED-FIX-015) | reported, no fix | none found |
| FC-027 | the reported directive spans lines: `extern alias X; extern⏎    alias Y;` | the later line stays as written | none found |
| Indentation | the inputs of the output question, and `namespace⏎    N; extern alias X;` (four spaces under both options) | as answered | none found |
| Line endings | LF and CRLF; the last directive ends the file without a line break | detected line ending (SHARED-FIX-008) | none found |
| FC-013 | formatter output of each reported shape | not reported | none found |
| FC-007 | the opening-brace example: RH5204 reports the moved line | decided by answer 1A | none found |
| FC-046 | a long list of directives on one line: the analysis, and the fix registration, which must not grow quadratically; the RH5114 fix asks the tree for all its diagnostics once per diagnostic | linear | none found; RH5114 has no cost test |

Checked on the sibling with using aliases (`scripts/apply-fix.sh RH5114`, LF and CRLF): the shapes above converge in one iteration, comments withhold the fix, and a file without any line break gets `\n`.

Not reachable, no test needed: a parent other than the three above; a missing semicolon; C# versions without file-scoped namespaces (Roslyn reports no syntax error for them, so no guard reacts).

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Analyzer | must change: the new RH5119; RH5114 must stay |
| Code fix, Fix All | must change: the new RH5119 fix; the RH5114 output must stay |
| Formatter phase | must stay (FMT-BREAK-064) |
| `Reihitsu.Core` | `EndsHeaderElement` already decides the token in front; its behavior must stay, and its XML summary, which lists the requirements it serves, gains RH5119-001. `UsingDirectiveOrderingUtilities.GetLineIndentation` takes a using directive only (*Internal choices*) |
| Resources, `Reihitsu.sln`, specs index, package README | must change; the last two are done |
| Rule page | done; it agrees with RH5119-001 |
| Tests | must change: new analyzer, code-fix, and formatter-output tests; RH5114's `NoDiagnosticForExternAlias…` tests must stay |
| RH5501, RH5503, RH5104, RH5204, CLI, Playground | not involved |

## Refuse option

- No rule: costs nothing, and contradicts the maintainer's three answers. The shape is rare.
- Diagnostic without a fix: saves the provider, one resource text, RH5119-003, and RH5119-004. Not recommended: the edit is one gap, every unsafe class is refused by the shared base or by one trivia check, and RH5114 offers the same fix.
- Declaring a shape unsupported: no option; it would delete no special case.

## Output questions

**1 · RH5119 (new rule) · Extern alias directives must be placed on separate lines — indentation of the moved line when the block's first directive stands elsewhere**

Input:
```csharp
extern alias
    X; extern alias Y;

class C
{
}
```
```csharp
extern alias X;
  extern alias Y; extern alias Z;

class C
{
}
```
```csharp
namespace N { extern alias X;
    extern alias Y; extern alias Z;

    class C
    {
    }
}
```

Before (`main`): not reported, no fix.

After, A (recommended): the indentation of the line on which the block's first extern alias directive starts, as the RH5114 fix writes it for using directives. RH5204 (indentation) accepts the moved line in the first two results and reports it in the third.
```csharp
extern alias
    X;
extern alias Y;

class C
{
}
```
```csharp
extern alias X;
  extern alias Y;
extern alias Z;

class C
{
}
```
```csharp
namespace N { extern alias X;
    extern alias Y;
extern alias Z;

    class C
    {
    }
}
```

After, B (the draft): the whitespace at the start of the line that is split. RH5204 reports the moved line in the first two results and accepts it in the third.
```csharp
extern alias
    X;
    extern alias Y;

class C
{
}
```
```csharp
extern alias X;
  extern alias Y;
  extern alias Z;

class C
{
}
```
```csharp
namespace N { extern alias X;
    extern alias Y;
    extern alias Z;

    class C
    {
    }
}
```

Both options give the same result for every other input, such as `extern alias X; extern alias Y;` in a file, in a namespace, and behind `namespace N;`.

Why A: extern alias and using directives of the same shape then get the same result.

Facts for the lead: the text of the chosen option 1A was "with the indentation of the line it splits, as the RH5114 fix does for using directives". For these inputs its two halves give different outputs, so the answer does not give exactly one. The spec author classed this as an internal choice; the output differs, so it is not one. The recorded line in `00-lead.md` holds only the first half. Evidence: the RH5114 fix on the using counterparts writes A in all three; `scripts/apply-fix.sh --diagnostics-only RH5204` on both options' results gives the diagnostics stated. Another member of the class is `extern alias X⏎    ; extern alias Y;`, which behaves like the first input. An answer A changes RH5119-003, its fourth example and its `Why:`, the last example of visible output change 1, and the second paragraph of the first decision in the change doc.

The texts and severity question of `02-spec-author.md` stays open; nothing found against its option A.

## Internal choices

- **Where the indentation is stated.** Under answer A, extend SHARED-USING-010 to the RH5119 fix and reference it from RH5119-003, and let the fix use the existing `GetLineIndentation` with a wider parameter type instead of a copy. Under answer B, RH5119-003 keeps its own statement. Recommended: as named per answer.
- **The guard of RH5119-004.** The spec names skipped text; RH5114's fix asks whether any syntax error touches the gap. No input was found where the two differ for an extern alias directive. Recommended: keep the spec's wording; it is the cause, and it is checkable on the gap's trivia without the tree's diagnostics.
- **RH5119-001 to RH5119-004 as boundaries.** Each is stated by its cause; no missed member was found except the indentation class above.

## Issue goals

None to drop. "Comments and CRLF in the gap included" reads as two things: a comment in the gap, and CRLF as the document's line ending; a CRLF in the gap itself is the not-reported side. No visible output changes.

## Architecture findings

One, if the answer is B: the indentation of a directive split off its line would be stated twice with different results, in SHARED-USING-010 (RH5114 fix) and in RH5119-003. The inputs of the output question show it. Under A there is one statement and one helper.

## Follow-up candidates

_None._
