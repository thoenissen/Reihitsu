Role: skeptic
Commit: f278cb5 (no production code changed since `main`)
Verdict: proceed

## Premise

Real, and reached by two callers of the repository's analyzer and fix. Both were run, not derived.

**Build and `dotnet format`.** The spec author left `dotnet format` open, because SDK 11.0.101 carries Roslyn 5.12 and refuses the 5.13 build with CS9057. It was run against an export of this commit, outside the repository, in which only `RoslynVersion` was set to `5.12.0`. The program's `Directory.Build.props` adds the four assemblies as `Analyzer` items and `reihitsu.json` (`copyrightText`: `// Copyright (c) Example.`) as an `AdditionalFiles` item.

```csharp
#!/usr/bin/env dotnet
System.Console.WriteLine();
```

- `dotnet build a.cs`: succeeds with `a.cs(1,1): warning RH8402`.
- `dotnet format analyzers a.cs --diagnostics RH8402 --severity info`: `Formatted code file`, and the file is then

```csharp
// Copyright (c) Example.
#!/usr/bin/env dotnet
System.Console.WriteLine();
```

- `dotnet build a.cs` again: `a.cs(2,1): error CS9378: '#!' must be the first characters on the first line of the file`.

So the fix damages user code through an ordinary command, against the unchanged SHARED-FIX-003 (a compile error the code did not have). The issue's own statement, that this was never run, is settled.

**The rule cannot be satisfied today.** `#!`, header, note, `#:property X=1`, code builds with `dotnet build` and is reported at (1,1). `// Copyright (c) Example.` in front of `#:property X=1` builds and is not reported, which supports the boundary that only `#!` is an exception.

**Is the spec wrong instead?** Yes, for this case: RH8402-003 and RH8402-005 as they stand on `main` demand the broken output. The draft changes them; the maintainer answered the shape question (A).

## Mechanism and candidates

The analyzer compares, and the fix writes, at offset 0 of the text, while `#!` is the one construct that C# accepts at offset 0 only. Membership: the text starts with the two characters `#!`.

Dispatch: `StartsWithHeader` and `CopyrightHeaderTemplateResolver.NormalizeLineEndings(string, SourceText)` in the analyzer; `GetLeadingHeaderSpan`, `ScanLeadingTrivia`, and `EnsureHeaderIsSeparatedFromCode` in the fix. All of them take offset 0 as the start. `ScanLeadingTrivia` stops at the first directive, so today it stops at `#!` and never sees the comments behind it.

**Other fixes of the class.** Every public analyzer and code fix of the Release build (356 analyzers, 235 fixes) was run on 25 files, most of which start with `#!`: unsorted usings with and without an old header above them, blank lines, an unbraced `if`, types in the wrong order, a type declaration first, and others. Only the RH8402 fix put text in front of `#!`. The using, blank-line, brace, and end-of-file fixes that were offered keep it. Not inspected: the RH4001 fix, whose result renames the document. RH5601 changes a tab inside the `#!` line to spaces, which adds no compile error.

## Breaking inputs

The draft gives exactly one output for every row below. The outputs are derived from its requirements, not run, because the behavior is not built. "none found" means that no test pins it; no test of RH8402 has an input that starts with `#!`.

| Input behind `#!` (configured header as in the spec unless stated) | Class | Expected | Existing test |
|---|---|---|---|
| code; the header; another header; a note; blank line, then header; blank line, then code | FC-003 | the spec's examples | none found |
| the header with one character more on its last line | FC-003 | reported | none found |
| `#!` file with the header in front of `#!` | FC-003 | unchanged from today: not reported (the input has CS9378) | none found |
| blank line in front of `#!` | FC-002 | unchanged from today (the input has CS9378) | none found |
| `#:property` or `#pragma` first, no `#!` | FC-002 | unchanged: header in front | `FixInsertsHeaderInFrontOfDirective` pins an ordinary directive; `#:` none found |
| `#:property X=1`, then the configured header | FC-004 | reported; a header is inserted between `#!` and `#:property`, the one below stays | none found |
| `/* Copyright (c) Old Corp. */ System.Console.WriteLine();` on one line | FC-005 | reported, **no fix** (SHARED-FIX-017); see *Internal choices*, 1 | `FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine`, for a file without `#!` |
| an old header, then a `///` comment, in the documentation modes `Parse` and `None` | SHARED-DOC-008 | the `///` comment stays | without `#!`: `SpecificationExampleDocumentationCommentBehindOldHeaderIsKeptWhenDocumentationModeIsNone` |
| `#!` line ends in `\n`, the others in `\r\n`; header of several lines | FC-007, FC-017 | the spec's example; a second analysis reports nothing | none found |
| the reverse: `#!` line ends in `\r\n`, two others in `\n` | FC-007 | header in `\n`, `#!` line keeps `\r\n`, not reported again | none found |
| `#!x\r\n` + `System.Console.WriteLine();\n` | FMT-PIPE-007 | header in `\r\n`: the `#!` line's break counts and a tie gives `\r\n`. Without counting it the result would be `\n`, so this input tells the two apart | none found |
| the whole file is `#!x\r\n` | FC-003 | header in `\r\n` behind it, no line break added at the end | none found |
| the whole file is `#!x` | FC-003 | line break and header in `Environment.NewLine` | none found |
| `#!` line ended by a lone `\r`, U+0085, U+2028, U+2029 | RH8402-003 | the line ends there | none found |
| a configured header that ends with a line break: without a header, and with an old one | RH8402-006 | one line break behind the header | without `#!`: the `FixWithHeaderEndingInLineBreak...` tests |
| LF and CRLF for the spec's examples | FC-033 | same result per line ending | none found |

Harness facts for the tests: the parse options need the feature `FileBasedProgram`, otherwise the input has CS9314 and the test does not show the compile error the fix adds (FC-033). `#!x\r\n` + code + `\n`, `#!x\r\n`, and `#!x` were run on today's fix: it writes `\r\n`, `\r\n`, and the machine's `\n`, so the detection already counts the `#!` line's break.

Matrices: *Trivia in a gap* applies to the gap between the `#!` line and the first token, and the table holds its members (`#if` and `#pragma` behave like `#:property`). *Both sides of a removed token*, *Parents of the handled node*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *Cost*, and the tab matrices do not apply: no token, declaration, or node is rewritten, and one constant-time check is added.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| RH8402 analyzer | must change: the start of the comparison and the line break it compares with; the location and the message must stay |
| RH8402 code fix | must change: the start of the replaced span, and the line break behind a `#!` line without one |
| `CopyrightHeaderTemplateResolver` | may change: used by both sides (*Internal choices*, 2) |
| Fix All | must stay: `BatchFixer`, one diagnostic per file |
| Formatter, CLI | not involved: the RH8402 fix calls no formatter entry point, and the CLI skips the file as one with syntax errors (run by the spec author) |
| Other rules | not involved: with the header behind `#!`, no rule reports anything that it does not report for the same code in a file without `#!` |
| `Reihitsu.Core` | not involved; `LineEndingUtilities.IsLineTerminator` and `SourceText.Lines` already decide where the line ends |
| Rule page, README row, resource texts | must stay: `create-rule-doc` puts an exception into the rule's spec, not on the page |
| Tests | must change: none covers `#!` |

## Refuse option

- **Withhold the fix, keep the report** (option B of the issue): a check of two characters in the fix, a few lines. It was asked with the shape question and not chosen. It also leaves a report nobody can resolve. The requested change is the same cheap check used as an offset in both places, with no new type and no model of another component, so *Special cases do not grow the source* is not touched. The class is rare in the corpus (no hit), but `#!` is the documented first line of an executable file-based program.
- **Do not report such a file**: rejected in the change doc; the reason holds.
- **Declare the shape unsupported**: not an option. The precheck is not on the path of this fix, and the shape would delete no special case.
- **No change**: ruled out by the CS9378 result above.

## Output questions

_None._ The answer to question 1 decides every row of the table. The one visible change that the change doc does not list follows from it (*Internal choices*, 1).

## Internal choices

1. **The change doc misses one visible change: a fix that is offered today and withheld afterwards.** Input:

   ```csharp
   #!/usr/bin/env dotnet
   /* Copyright (c) Old Corp. */ System.Console.WriteLine();
   ```

   Today the fix is offered, writes the header in front of `#!`, and gives CS9378 (run). Afterwards the fix would replace the comment on a line of code, so SHARED-FIX-017 withholds it; the diagnostic stays. The same line at the start of a file without `#!` has no RH8402 fix today (run). The answered pattern — the line behind `#!` is treated as the first line of any other file — gives exactly this output, so it is no new question, but *What reaches the maintainer* wants it recorded with the answer. Recommendation: add it to the change doc as change 6.
2. **One owner for the start of the text.** The analyzer and the fix both need the position behind the `#!` line. Two copies would be one decision in two components. Recommendation: one shared helper in `CopyrightHeaderTemplateResolver`, which both already use; no visible difference. `Reihitsu.Core` has no helper that makes this decision.
3. **The rest of the spec author's choices** hold: the characters decide and not the parse options, the first line break behind `#!` is compared, and the rule page stays.
4. **Is the boundary a list?** No. RH8402-008 states it by its cause (`#!` has to be the first characters), and `#:` and `#pragma` are examples of the other side.

## Issue goals

- "The fix no longer produces a file with anything in front of `#!`": holds for a file that starts with `#!`. A file with something in front of `#!` already has CS9378 and keeps today's behavior. No visible difference to the goal's purpose.
- "RH8402 states the case, and a test covers it": keep.
- "`scripts/apply-fix.sh` does not compile file-based programs": a fact about tooling, no goal; the tests cover the case without the script.

## Architecture findings

_None._ The shared start position is a design choice of this change (*Internal choices*, 2), not a defect that exists.

## Follow-up candidates

_None._
