# Formatter — Pipeline

| | |
|---|---|
| ID prefix | FMT-PIPE |
| Status | Active |
| Code owners | `ReihitsuFormatter`, `FormattingPipeline`, `IFormattingPhase`, `PreparationPhase`, `FormattingContext`, `RootConstructs`, `RootConstructsExtensions`, `TriviaFact`, `FluentChainBoundary`, `ReihitsuFormatterHelpers`, `LanguageVersionResolver`, `LineEndingUtilities`, `BlockWrapTriviaUtilities`, `KeptParts`, `KeptLinesAbove`, `KeptPartSkippingRewriter`, `KeptPartLayout`, `FormattingContextObserverScope` |
| Uses | CLI-021, CLI-025, CLI-026, CLI-028, PLAY-009, RH3208-003, RH5110-003, RH5111-006, RH5303-005, RH5403-003, RH6025-001, RH7101-006, RH7201-004, SHARED-ATTR-018, SHARED-BLANK-002, SHARED-BLANK-008, SHARED-CHAIN-001, SHARED-CHAIN-003, SHARED-COMMENT-006, SHARED-DIAG-001, SHARED-DOC-004, SHARED-FIX-001, SHARED-FIX-003, SHARED-FIX-005, SHARED-FIX-006, SHARED-FIX-007, SHARED-FIX-008, SHARED-FIX-009, SHARED-FIX-010, SHARED-FIX-011, SHARED-FIX-012, SHARED-FIX-013, SHARED-FIX-014, SHARED-FIX-015, SHARED-GEN-002, SHARED-LIMIT-003, SHARED-USING-009, SHARED-USING-010, SHARED-USING-012, FMT-BLANK-001, FMT-BLANK-011, FMT-BLANK-012, FMT-BLANK-013, FMT-BLANK-014, FMT-BLANK-018, FMT-BREAK-001, FMT-BREAK-002, FMT-BREAK-006, FMT-BREAK-007, FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-015, FMT-BREAK-016, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-019, FMT-BREAK-021, FMT-BREAK-022, FMT-BREAK-026, FMT-BREAK-027, FMT-BREAK-029, FMT-BREAK-031, FMT-BREAK-032, FMT-BREAK-033, FMT-BREAK-036, FMT-BREAK-042, FMT-BREAK-044, FMT-BREAK-046, FMT-BREAK-058, FMT-BREAK-073, FMT-BREAK-074, FMT-BREAK-075, FMT-BREAK-077, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081, FMT-BREAK-088, FMT-BREAK-095, FMT-BREAK-098, FMT-BREAK-099, FMT-BREAK-100, FMT-BREAK-101, FMT-BREAK-104, FMT-BREAK-106, FMT-CLEAN-001, FMT-CLEAN-004, FMT-CLEAN-005, FMT-CLEAN-007, FMT-CLEAN-008, FMT-CLEAN-010, FMT-CLEAN-011, FMT-CLEAN-012, FMT-CLEAN-013, FMT-DOC-001, FMT-DOC-003, FMT-DOC-005, FMT-DOC-006, FMT-DOC-008, FMT-DOC-009, FMT-DOC-010, FMT-DOC-011, FMT-DOC-012, FMT-DOC-013, FMT-DOC-014, FMT-DOC-016, FMT-DOC-017, FMT-DOC-018, FMT-DOC-019, FMT-DOC-020, FMT-EOL-001, FMT-EOL-002, FMT-EOL-003, FMT-EOL-004, FMT-EOL-005, FMT-EOL-006, FMT-INDENT-002, FMT-INDENT-003, FMT-INDENT-004, FMT-INDENT-006, FMT-INDENT-007, FMT-INDENT-008, FMT-INDENT-009, FMT-INDENT-010, FMT-INDENT-012, FMT-INDENT-018, FMT-INDENT-022, FMT-INDENT-023, FMT-INDENT-024, FMT-INDENT-028, FMT-INDENT-029, FMT-INDENT-030, FMT-INDENT-034, FMT-RAW-001, FMT-RAW-005, FMT-RAW-007, FMT-RAW-010, FMT-REGION-002, FMT-REGION-004, FMT-REGION-007, FMT-SPACE-002, FMT-SPACE-008, FMT-SPACE-042, FMT-SPACE-046, FMT-STRUCT-001, FMT-STRUCT-003, FMT-STRUCT-004, FMT-STRUCT-006, FMT-STRUCT-017, FMT-STRUCT-018, FMT-STRUCT-021, FMT-STRUCT-022, FMT-STRUCT-026, FMT-STRUCT-030, FMT-STRUCT-031, FMT-SWITCH-001, FMT-SWITCH-003, FMT-SWITCH-008, FMT-TAB-001, FMT-TAB-002, FMT-TAB-003, FMT-UNSUP-001, FMT-UNSUP-002, FMT-UNSUP-003, FMT-UNSUP-004, FMT-UNSUP-005, FMT-UNSUP-007, FMT-UNSUP-010, FMT-UNSUP-011, FMT-UNSUP-017, FMT-UNSUP-020, FMT-UNSUP-026, FMT-USING-003, FMT-USING-006, FMT-USING-010, FMT-USING-011, FMT-USING-013, RH5120-004, RH5120-009 |

This spec covers what holds for the formatter as a whole: the public entry points, the fixed phase order, and the invariants every phase must keep. What an individual phase decides is specified in that phase's own spec.

## Non-goals

- The decisions of a single phase — each phase has its own spec, or two for the indentation phase, listed in FMT-PIPE-001.
- File and directory walking, skipped file names, `--check`, `--dry-run`, and exit codes — those belong to the CLI specs.
- Configuration. The formatter applies one fixed style and reads no `.editorconfig`, rule set, or `reihitsu.json`. It takes two things from its caller: the maximum line length (FMT-PIPE-040), and whether a marker in the file header counts (FMT-PIPE-006). What a caller passes is the caller's (SHARED-FIX-014, CLI-026, CLI-028).
- Formatting of code with syntax errors or of generated code (see FMT-PIPE-005 and FMT-PIPE-006).
- Elastic trivia that a node passed to a node-level entry point already carries: whether a phase keeps or drops it is not decided (FMT-PIPE-034 decides only that no phase adds any).
- Node-level inputs that none of the repository's own callers passes (`sdd/policy.md`, *Supported inputs*). The node-level requirements decide the nodes a code fix passes. Their examples call the entry points directly with such nodes, and a node no caller passes is decided only as far as a requirement names it.

## Requirements

### FMT-PIPE-001 — Fixed phase order

The formatter MUST apply its phases in this order, each phase receiving the output of the one before it:

| # | Phase | Spec |
|---|---|---|
| 0 | `PrecheckPhase` | [unsupported-syntax.md](unsupported-syntax.md) (FMT-UNSUP) |
| 1.1 | `PreparationPhase/TabReplacement` | [tab-replacement.md](tab-replacement.md) (FMT-TAB) |
| 1.2 | `PreparationPhase/LineEndings` | [line-endings.md](line-endings.md) (FMT-EOL) |
| 2 | `StructuralTransformPhase` | [structural-transforms.md](structural-transforms.md) (FMT-STRUCT) |
| 3 | `RegionFormattingPhase` | [region-formatting.md](region-formatting.md) (FMT-REGION) |
| 4 | `DocumentationCommentFormattingPhase` | [documentation-comments.md](documentation-comments.md) (FMT-DOC) |
| 5 | `UsingDirectiveOrderingPhase` | [using-directives.md](using-directives.md) (FMT-USING) |
| 6 | `LineBreakPhase` | [line-breaks.md](line-breaks.md) with its area specs [line-breaks-statements.md](line-breaks-statements.md), [line-breaks-declarations.md](line-breaks-declarations.md), [line-breaks-attributes-accessors.md](line-breaks-attributes-accessors.md), [line-breaks-lists-expressions.md](line-breaks-lists-expressions.md), and [line-breaks-joins.md](line-breaks-joins.md) (FMT-BREAK) |
| 7 | `SwitchCaseBracePhase` | [switch-case-braces.md](switch-case-braces.md) (FMT-SWITCH) |
| 8 | `BlankLinePhase` | [blank-lines.md](blank-lines.md) (FMT-BLANK) |
| 9 | `HorizontalSpacingPhase` | [horizontal-spacing.md](horizontal-spacing.md) (FMT-SPACE) |
| 10 | `IndentationPhase` | [indentation.md](indentation.md) (FMT-INDENT) and [raw-string-alignment.md](raw-string-alignment.md) (FMT-RAW) |
| 11 | `CleanupPhase` | [cleanup.md](cleanup.md) (FMT-CLEAN) |

The first phase is the precheck phase, which decides whether the input is unsupported and changes nothing (FMT-UNSUP-002); when it refuses the input, no other phase runs (FMT-UNSUP-001). The preparation phase follows, whose two sub-phases, TabReplacement and LineEndings, run in this order. Each sub-phase is a phase of its own: it receives the output of the step before it and is reported to the pipeline observer and the trace under the name in the table. The preparation phase is not reported as a step of its own; every other phase is reported under its type name.

A phase MUST NOT compute the column of a token, a comment, or a line from a move or a replacement that a phase after it applies, neither by repeating that phase's rule nor by adjusting for its result: the tab width of FMT-TAB-001 and the raw-string move of FMT-RAW-001 are applied before or in the phase that measures them. The wrap by width is the one step that reads columns the later phases wrote and adds line breaks: it runs behind a complete run of the phases, and the phases then run again in this order (FMT-PIPE-042). This requirement specifies columns; FMT-PIPE-025 states the same rule for line breaks and blank lines.

Why: Later phases rely on the shape earlier phases produce — tabs and line endings are normalized before any other phase runs (FMT-PIPE-019); line breaks are decided before the switch-brace phase measures whether a section spans several lines (FMT-SWITCH-003, FMT-SWITCH-008); blank lines are decided after the line-break phase has put every statement, section, and brace on its line and after the switch-brace phase has inserted its blocks, so the blank-line phase counts them on the lines the output keeps; line breaks and blank lines are final before spacing and indentation measure columns; and raw strings are aligned in the phase that places their opening quotes. A phase may assume the phases before it ran; it must not assume anything about the phases after it. A phase that predicts a later one makes one decision in two places, and every difference between the prediction and the later phase is output that the next pass changes again (FMT-PIPE-004).

### FMT-PIPE-002 — User-authored content survives

The formatter MUST preserve the text of every comment, preprocessor directive, disabled-text region, and literal. It MAY move such trivia, re-indent it, or normalize the whitespace and line breaks around it, but it MUST NOT delete it or change its text, except where a phase spec explicitly allows a normalization of that text (for example region names in FMT-REGION, the tabs in the text of a region directive in FMT-TAB-002, documentation comments in FMT-DOC, or the whitespace at the end of a directive's line in FMT-CLEAN-011).

The end of a line inside a comment or disabled text — the whitespace in front of its line break and the line break itself — is not part of that content: FMT-CLEAN-012, FMT-CLEAN-013, FMT-EOL-003, FMT-EOL-005, and FMT-EOL-006 normalize it. Inside a literal it is content and stays (FMT-CLEAN-004, FMT-EOL-004), and where disabled text can hold such a literal, all of it stays (FMT-PIPE-043), and so do the lines of the directives in the branches the build does not compile (FMT-PIPE-044).

Why: Formatting is non-destructive. A formatter that drops a comment, a `#if` branch the current build does not compile, or a character inside a string literal loses information the user cannot recover from the formatted file. When a phase cannot rewrite a span without losing such content, it leaves that span as it is. Whitespace at the end of a line, and which characters break the line, are invisible in a comment and in disabled text, so normalizing them takes nothing from what the author wrote there; what a removed space changes in the XML documentation file, FMT-DOC-006 states.

Example:

```csharp
class C{
    // keep  me
    void M(){
#if NEVER
   this   is   disabled   text
#else
        var s="a  b"; /* inline  comment */
#endif
    }
}
```

```csharp
class C
{
    // keep  me
    void M()
    {
#if NEVER
   this   is   disabled   text
#else
        var s = "a  b"; /* inline  comment */
#endif
    }
}
```

### FMT-PIPE-003 — Program meaning is unchanged

The formatter MUST NOT change what the formatted code compiles to. Phases that rewrite syntax (FMT-STRUCT, FMT-USING, FMT-SWITCH) MUST only produce equivalent code and MUST leave a construct unchanged when they cannot prove the rewrite equivalent.

Why: Users run the formatter over whole repositories without reviewing every line. A layout tool that can change behavior cannot be trusted at that scale. Code that another build configuration compiles from the text of a string or a comment is decided by FMT-PIPE-033, and so is the case it leaves open; the lines of an uncompiled branch that can be text of a string there are FMT-PIPE-043's and FMT-PIPE-044's.

### FMT-PIPE-004 — Idempotency

Formatting already formatted output MUST return it unchanged: running the formatter twice MUST give the same text as running it once. FMT-PIPE-027 requires the same of every phase that runs alone on the output.

Why: The CLI's `--check` mode, the analyzer code fixes that delegate to the formatter, and CI gates all assume that formatted code stays formatted. A non-idempotent result shows up as an endless diff.

### FMT-PIPE-005 — Code with syntax errors is left untouched

`FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST return their input unchanged — for the two node-in-document entry points, the document, whichever node of it is the target or the context — when the syntax tree contains any error-level diagnostic. `FormatNode` checks no syntax errors (FMT-PIPE-012), and neither does `OrganizeUsingDirectivesInDocumentAsync` (FMT-PIPE-030).

Why: Roslyn's error recovery invents missing tokens and attaches skipped text in unpredictable places. Rewriting trivia around them can move or lose code the user is in the middle of typing. This is the one reason the node-level entry points decline a code fix's input as a whole, apart from a shape refused as unsupported (FMT-UNSUP-001, SHARED-FIX-010); a fix they decline is not offered (SHARED-FIX-011).

Example:

```csharp
class C{void M(){int x=1}}
```

is returned unchanged, because the `;` after `1` is missing. The same document is returned unchanged by `FormatNodeInDocumentAsync` with the method `M` as target, and by `FormatNodeInDocumentWithContextAsync` with `M` as target and the class `C` as context.

What counts as an error is what the Roslyn version that parses the file reports, so the same file can be left untouched under one version and formatted under another. Roslyn 5.12 reports CS9378 for every `#!` line in a branch the build does not compile. A file with such a line is therefore a file with a syntax error under that version, like any other; a version that reports no error for the line does not make it one. The maintainer decided that the line gets no exception.

Example — under Roslyn 5.12, the file is returned unchanged, and without the `#!` line it is formatted:

```csharp
class C
{
#if NEVER
#!abc
#endif
    int   _a;
}
```

### FMT-PIPE-006 — Generated code is left untouched

`FormatDocumentAsync` and `FormatSyntaxTree` MUST return their input unchanged when the file's header marks the file as generated (SHARED-GEN-002). A marker that does not count there — in another casing, in a documentation comment, or anywhere else in the file — MUST NOT disable formatting. One exception: when the caller of `FormatSyntaxTree` states that the tree is not generated, the marker MUST NOT count, and the tree is treated as one without a marker; it is still returned unchanged for any other reason (FMT-PIPE-005, FMT-PIPE-033, FMT-UNSUP-001). The entry points that only code fixes call — `FormatNode` (FMT-PIPE-012), `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, and `OrganizeUsingDirectivesInDocumentAsync` (FMT-PIPE-030) — MUST NOT check the marker: they format their input whatever the file's header says.

Why: Generated files are rewritten by their generator; formatting them only produces churn. The formatter sees only the text, so a caller that knows more than the text does, such as the CLI with the user's `generated_code = false` (CLI-028), says so. Generated code can be formatted correctly; whole-document formatting skips it only because the result is not useful. Inside a code fix that reason does not apply: the analyzers decide where a fix runs (SHARED-DIAG-001), and a node-level entry point declines a fix's input only for a reason that prevents correct formatting (FMT-PIPE-005). A second check in the entry points would refuse the fix's formatting where the analyzer reported, so the fix would change nothing or leave its edit unformatted.

Example:

```csharp
// <auto-generated />
class C{void M(){int x=1;}}
```

is returned unchanged by `FormatDocumentAsync` and `FormatSyntaxTree`, while a marker inside the type does not count:

```csharp
class C{
// <auto-generated />
void M(){int x=1;}}
```

```csharp
class C
{
    // <auto-generated />
    void M()
    {
        int x = 1;
    }
}
```

Example — a marker in another casing does not count:

```csharp
// <Auto-Generated/>
class C{ int x; }
```

```csharp
// <Auto-Generated/>
class C
{
    int x;
}
```

`/// <auto-generated/>` and `/** <auto-generated/> */` in its place do not count either, and the output differs only in that line, which is kept as written. When the caller states that the tree is not generated, `FormatSyntaxTree` gives the same output for `// <auto-generated/>`, below that line.

Example — `FormatNodeInDocumentAsync` with the method `M` as target formats `M` in a file whose header marks it as generated:

```csharp
// <auto-generated />
class C
{
    void M(){int x=1;}
}
```

```csharp
// <auto-generated />
class C
{
    void M()
    {
        int x = 1;
    }
}
```

### FMT-PIPE-033 — Whole-document formatting leaves a file alone whose text another build compiles as code

`FormatDocumentAsync` and `FormatSyntaxTree` MUST return their input unchanged, and MUST NOT report it as unsupported (FMT-UNSUP-001), when the syntax tree holds a *hiding carrier*. A hiding carrier is a string literal or a delimited comment that meets all three conditions:

- **It spans lines.** It is a verbatim string, a raw string literal, an interpolated verbatim string, an interpolated raw string, or a `/* */` or `/** */` comment, and its text holds a line break. A `//` comment and a regular string cannot span lines and are never carriers.
- **It starts inside a conditional group.** Its first character stands behind an `#if`, `#elif`, or `#else` directive whose group's `#endif` stands behind that character. A carrier in code that no conditional group encloses is not one.
- **It holds a line that another build reads as a directive.** A line of its text after its first line starts, after whitespace, with `#`, optional whitespace, and the word `elif`, `else`, or `endif`. Any other line that starts with `#`, such as a Markdown heading `# Title`, `#if`, `#region`, or `#nullable`, does not count.

The node-level entry points do not check this: a code fix is not offered in a document that holds a hiding carrier (SHARED-FIX-012), so no caller passes them one. FMT-PIPE-005 and FMT-PIPE-006 apply as well; a document any of the three requirements leaves untouched is returned unchanged and not reported as unsupported, whichever applies. The CLI and the Playground name as skipped a document that this requirement alone leaves untouched, by this requirement's definition (CLI-021, PLAY-009).

Why: A build in which the carrier's branch is excluded does not see the carrier's opening: from the `#elif`, `#else`, or `#endif` line it holds onward, that build reads the text as code, and it can open a string or a comment of its own there whose content is the code behind the carrier. Formatting that code would change a string's value or a comment's text in the other build (FMT-PIPE-002, FMT-PIPE-003). Where that build's string or comment ends could only be found by reading the other build's text as a compiler would, which *Special cases do not grow the source* (`sdd/policy.md`) rules out, so the whole file is left as written. A carrier that holds none of these lines is skipped whole by every build that excludes its branch, and one that starts outside every conditional group is a carrier in every build, so neither can hide code; this keeps commented-out code with its directives, and raw strings that hold Markdown or generator templates, formattable wherever they stand outside every conditional group or hold no such line. A carrier inside a conditional group whose `#elif`, `#else`, or `#endif` lines close only groups that the carrier itself opens hides nothing either, but it counts: telling it apart means pairing directives inside the text, the class is rare, and the requirement only ever leaves such a file alone. The formatter returns the file as it returns a file with a syntax error (FMT-PIPE-005), unchanged and with no unsupported shape: the shape costs no special case in any phase, so declaring it would remove nothing. The CLI and the Playground name such a file as skipped when neither a syntax error nor a generated header leaves it alone first, as they name a file with a syntax error, so the user learns why it was left as written.

A string or a comment that only an excluded branch opens is not decided by this requirement, and the code behind it is formatted, although a build that compiles that branch reads the code as the content of its string or comment. This is a decided gap, not an oversight: in the build being formatted there is no carrier, only disabled text that holds an opening `@"`, `"""`, or `/*`, and finding where the string or comment it opens ends means reading the excluded text as a compiler would. The one cheap refusal, any disabled text that holds such an opening, would leave every file unformatted whose `#if DEBUG` branch holds an ordinary verbatim string, which is common code. The gap concerns the code behind the branch; inside it, the disabled text and the directive lines of a file with an opening of such a string stay as written (FMT-PIPE-043, FMT-PIPE-044).

Example — formatted in a build without `A`, the comment from `/*` through `*/` starts inside the `#if !A` group and holds the line `#else`; in a build with `A`, that line ends the first branch and the lines up to `//";` are the content of `s`. The document is returned unchanged, also the block's indentation that the formatter would correct elsewhere, and nothing is reported as unsupported (the CLI and the Playground name it as skipped, CLI-021, PLAY-009):

```csharp
using System;

class C
{
    void M()
    {
#if !A
        /*
#else
        var s = @"
        */
        Action a = delegate ()
            {
                Console.WriteLine(1);
            }; //";
#endif
    }
}
```

Example — the other side: the comment holds `#if` and `#endif` lines but starts in no conditional group, and the raw string's `#` line is a Markdown heading; neither is a hiding carrier, and the document is formatted:

```csharp
class C
{
    string M(string s)
    {
        /*
#if DEBUG
        Log();
#endif
        */
        var t = """
                # Title
                """;

        return s+t;
    }
}
```

```csharp
class C
{
    string M(string s)
    {
        /*
#if DEBUG
        Log();
#endif
        */
        var t = """
                # Title
                """;

        return s + t;
    }
}
```

Example — the decided gap: formatted in a build without `B`, the opening `@"` is disabled text, and line 8 is formatted to `        var x = a + b;`, although in a build with `B` that line is the content of `s`:

```csharp
class C
{
    int M(int a, int b)
    {
#if B
        var s = @"
#endif
            var x = a+b;
#if B
";
#endif
        return 0;
    }
}
```

### FMT-PIPE-007 — The file's predominant line ending is used

The formatter MUST detect the file's predominant line ending by counting every line break that formatting the whole file can change, wherever it stands: between tokens, at the end of a directive, inside a comment of any kind — `/* */` comments included —, and inside disabled text. It MUST use `\r\n` when it occurs at least as often as `\n`, and fall back to `Environment.NewLine` when the input contains none of these line breaks. Line breaks that always stay as written MUST NOT count, and the list of them is complete: those inside string literals (FMT-EOL-004), and, in a file in which some disabled text holds the opening of a string that can span lines, those inside the disabled text (FMT-PIPE-043) and those that end the line of an inactive directive (FMT-PIPE-044). In a file without such an opening, both count. The same line breaks count for every entry point: one inside other disabled text counts also where a node-level entry point leaves that text as written.

A line break of a single character MUST count as `\n`: a lone `\r`, and each of the Unicode terminators U+0085, U+2028, and U+2029, so a file whose line breaks are all one of these gets `\n`. Every line break the formatter writes MUST use the detected line ending, and FMT-EOL rewrites the existing line breaks between tokens, at the end of directives (apart from those FMT-PIPE-044 keeps), and inside comments to it, and those inside disabled text where FMT-PIPE-043 allows it.

Why: Mixed line endings produce whole-file diffs in version control. The majority wins because it is what the file's author most likely uses; a tie goes to `\r\n` so the decision is deterministic. A lone `\r` and the Unicode terminators are not line endings the formatter writes, so a file that uses them gets the one-character line ending it does write. The maintainer decided that every line break formatting can change counts, whether or not it stands in a comment: a comment's line is a line of the file like any other. It also keeps the formatter idempotent (FMT-PIPE-004): after one pass, every line break that counts is the same, so the next pass, on any machine, detects the line ending the first one wrote. Were a line break rewritten without being counted, a file whose only line breaks stand inside a `/* */` comment would change again. A line break that always stays says nothing about the line ending the rest of the file should have; the maintainer decided that this holds for the directive lines FMT-PIPE-044 keeps as well.

Example — the input has four `\r\n` line breaks and one `\n` (`␍` marks a `\r`); the missing final line break is FMT-CLEAN's doing:

```csharp
class C␍
{␍
void M(){}␍
  int x;
}␍
```

```csharp
class C␍
{␍
    void M()␍
    {␍
    }␍
␍
    int x;␍
}
```

Example — the input has two lone `\r` line breaks and one `\r\n` (`␍` marks a `\r`: at the end of a line it is the first half of a `\r\n`, inside a line it is a lone `\r`). The two lone `\r` count as `\n`, so `\n` outnumbers `\r\n`:

```csharp
class C␍{␍void M(){}␍
}
```

```csharp
class C
{
    void M()
    {
    }
}
```

Every line break of the result is `\n`. With a second `\r\n` behind the closing brace, the count is a tie and every line break of the result is `\r\n`. In a file whose line breaks are all a lone `\r`, every line break of the result is `\n`.

Example — the line breaks inside a comment count (`␍` marks a `\r`): five `\r\n` inside the `/* */` comment against four `\n` outside it, so every line break of the result is `\r\n`:

```csharp
class C
{
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */
    int _a;
}
```

```csharp
class C␍
{␍
    /* a␍
       b␍
       c␍
       d␍
       e␍
       f */␍
    int _a;␍
}
```

With one `\r\n` inside the comment, `\n` stays the line ending, and every line break of the result is `\n`:

```csharp
class C
{
    /* a␍
       b */
    int _a;
}
```

```csharp
class C
{
    /* a
       b */
    int _a;
}
```

Example — the line breaks inside disabled text count: six `\r\n` inside it against five `\n` outside it, the line breaks of the two directives included:

```csharp
class C
{
    int _a;
#if NEVER
    int _b;␍
    int _c;␍
    int _d;␍
    int _e;␍
    int _f;␍
    int _g;␍
#endif
}
```

```csharp
class C␍
{␍
    int _a;␍
#if NEVER␍
    int _b;␍
    int _c;␍
    int _d;␍
    int _e;␍
    int _f;␍
    int _g;␍
#endif␍
}
```

With `string _g = @"g";` in place of `int _g;`, FMT-PIPE-043 keeps the disabled text, so its line breaks do not count, and the file is left unchanged.

Example — the line breaks that end inactive directives do not count either in a file with such an opening: six `\r\n` at the end of the directive lines and one behind the `@"` against five `\n` outside the branch's text, and the file is left unchanged:

```csharp
class C
{
#if NEVER
    string _s = @"␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
";
#endif
    int _a;
}
```

Example — the other side: `"a"` is no opening, so the line breaks of the disabled text and of the directive lines count, seven `\r\n` against five `\n`:

```csharp
class C
{
#if NEVER
    string _s = "a";␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#endif
    int _a;
}
```

```csharp
class C␍
{␍
#if NEVER␍
    string _s = "a";␍
#pragma warning disable X␍
#pragma warning restore X␍
#nullable enable␍
#nullable disable␍
#region A␍
#endregion // A␍
#endif␍
    int _a;␍
}
```

Example — the line breaks inside a literal do not count: four `\r\n` inside it, three `\n` outside it, and the file is left unchanged:

```csharp
class C
{
    string _s = @"a␍
b␍
c␍
d␍
e";
}
```

Example — a file whose only line break stands inside a `/* */` comment behind its code; every line break the formatter writes is `\r\n`, on every machine:

```csharp
enum E { A } /* a␍
   b */
```

```csharp
enum E␍
{␍
    A␍
} /* a␍
   b */
```

Example — the Unicode terminators count like a lone `\r` (not shown as blocks because the characters are invisible; the input is written as a C# string): the input `"class C\u2028{\u2028void M(){}\u2028int x;\r\n}"` has three U+2028 line breaks and one `\r\n`, so `\n` outnumbers `\r\n`, and the result is the second block of the first example above, with every line break `\n`. The same holds with U+0085 or U+2029 in place of U+2028. With `\r\n` in place of the third U+2028, the count is a tie and every line break of the result is `\r\n`.

### FMT-PIPE-008 — Version-dependent rules follow the language version

Rules that depend on the C# language version MUST read it from these parse options:

- `FormatDocumentAsync` and `FormatSyntaxTree`: the parse options of the syntax tree they format — for a document, the tree its project parsed;
- `FormatNode`: the parse options of the tree that Roslyn reports as the given node's `SyntaxTree`, whether or not the node has a parent;
- `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync`: the parse options of the document's project.

Roslyn decides which tree a node passed to `FormatNode` reports, by how the node was obtained:

- A node inside a parsed tree reports that tree.
- A node returned by a `SyntaxFactory.Parse…` method called with parse options, or the root of a tree created by `CSharpSyntaxTree.Create` with parse options, reports a tree with those parse options.
- A node returned by an edit that produces a new root — `ReplaceNode`, `ReplaceToken`, `ReplaceTrivia`, `RemoveNode`, the `Insert…` methods, `NormalizeWhitespace`, and `WithLeadingTrivia`, `WithTrailingTrivia`, and `WithoutTrivia` — reports a new tree with the parse options of the edited node's tree, and so do the nodes inside it.
- These nodes report a tree with the default parse options: a node returned by a `SyntaxFactory.Parse…` method called without parse options, a node built with `SyntaxFactory`, a node returned by a generated `With…` or `Add…` method or by `WithAdditionalAnnotations` when the call changes the node, and every node inside such a node. A later edit of the previous kind keeps the default parse options. A `With…` call that changes nothing returns the node itself, which keeps its tree.

`Default`, `Latest`, and `LatestMajor` MUST resolve to the newest supported version (C# 15), and `Preview` or any newer version MUST be clamped to it. Without C# parse options, the newest supported version applies.

Why: The formatter must not produce syntax the project's compiler rejects, such as an expression-bodied property in a C# 5 project. Clamping keeps a new Roslyn `Latest` or `Preview` from switching on version-gated rules that were never reviewed for that version: the maximum names the newest version whose gates were reviewed. It does not mean that every construct of that version has a reviewed layout.

Example — the same input under C# 5 and under C# 6:

```csharp
class C
{
    int P { get { return 1; } }
}
```

C# 5:

```csharp
class C
{
    int P
    {
        get
        {
            return 1;
        }
    }
}
```

C# 6:

```csharp
class C
{
    int P => 1;
}
```

The node-level entry points keep accessor shapes (FMT-PIPE-011), so they show the version through another version-dependent rule, the semicolon body of an empty type (FMT-STRUCT-017). The class `Empty` as the target of `FormatNodeInDocumentAsync` in a C# 11 project, as the target of `FormatNodeInDocumentWithContextAsync` with the compilation unit as context in a C# 11 project, or given to `FormatNode` from a tree parsed as C# 11:

```csharp
class Empty
{
}
```

stays as it is. In a C# 12 project, or from a tree parsed as C# 12, the result is:

```csharp
class Empty;
```

Given to `FormatNode` without a parent, the class `Empty` from a tree parsed as C# 11 stays as it is after `ReplaceToken`, `WithoutTrivia`, or `NormalizeWhitespace`, and so does the compilation unit after `ReplaceNode` puts a changed class into it. Parsed with `SyntaxFactory.ParseCompilationUnit` or `SyntaxFactory.ParseMemberDeclaration` with C# 11 parse options, it stays as it is as well. The same class gets the C# 12 result after `WithIdentifier` with a new identifier token, after `WithAdditionalAnnotations`, or after `SyntaxFactory.CompilationUnit().AddMembers` puts it into a new compilation unit; parsed without parse options or built with `SyntaxFactory`, it gets the C# 12 result too, because the default parse options resolve to the newest supported version.

### FMT-PIPE-009 — Host-independent entry points

The formatter MUST expose its behavior through `ReihitsuFormatter` on Roslyn objects — `FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync`, `OrganizeUsingDirectivesInDocumentAsync` (FMT-PIPE-030), `SplitsFieldDeclaration` (FMT-PIPE-031), and `FormatDocumentationElementInDocumentAsync` (FMT-PIPE-032) — and MUST NOT read files, the console, or configuration itself. `FormatDocumentAsync` and `FormatSyntaxTree` MUST produce the same text for the same input and language version. A code fix MUST reach a formatter phase or structural transform only through these members: it MUST NOT run a phase, a transform, or another rewriter a phase runs, nor call a member of one, nor use `FormattingPipeline`. The rule is keyed on those types, not on a namespace: a formatter helper or utility class that is none of them stays callable, such as `ReihitsuFormatterHelpers` or a utilities class that a transform also calls, like `ExpressionBodiedTransformUtilities`, wherever it is declared.

Why: The CLI, the analyzer code fixes, and the Playground share one engine. Keeping file access and reporting out of the formatter means every host formats identically and a host-specific behavior can never leak into another host. A code fix that runs a phase or a transform on its own takes that component out of the pipeline, so the component has to lay out its own output for the fix, and a change to the pipeline's division of work cannot see the fix; through `ReihitsuFormatter`, every path a code fix takes into the formatter is one this spec names.

### FMT-PIPE-010 — Node-level entry points format only their target

`FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` MUST rewrite only the target node and keep the rest of the document as it is. The one exception is the whitespace between a target of `FormatNodeInDocumentWithContextAsync` that the split makes several fields of and another member on its line, which FMT-PIPE-029 replaces by a line break. Both MUST keep the target's leading trivia in every case, whether or not the target starts its line (FMT-PIPE-018). Both MUST keep the target's trailing trivia, apart from the whitespace FMT-PIPE-029 replaces behind the target. When that trivia ends in a line break, both MUST write that line break as the line ending FMT-PIPE-007 detects for the document, whatever line break the document has there: a lone `\r`, a `\n` in a document whose detected line ending is `\r\n`, or a `\r\n` in one whose detected line ending is `\n` (SHARED-FIX-008); and both MUST remove the whitespace directly in front of that line break, as document-level formatting removes it (FMT-CLEAN-001), whether it stands behind the result's last token or behind a `/* */` comment in the trivia, and whether or not formatting changed the target's last line. In a comment in that trailing trivia, when no code follows the trivia on its line — a line break or the end of the document ends it —, both MUST remove the whitespace at the end of each of its lines, as FMT-CLEAN-012 does, and write each line break inside a `/* */` comment as the detected line ending, as FMT-EOL-005 does. Whitespace in front of a comment and every other character of its text stay (FMT-PIPE-002). A missing space stays missing: a comment in the leading or trailing trivia that these entry points write back from the document and that touches the code next to it, as `// d` in `int N() => 1;// d` does, keeps touching the result, while a comment inside the result gets its space (FMT-SPACE-046). The same holds for a comment in the context in front of the target, also while the phases lay the context out (FMT-PIPE-017). A trailing trivia that does not end in a line break, because code follows the target on its line, is kept as it stands. `FormatNodeInDocumentAsync` MUST write each comment in it once: when formatting the target leaves such a comment behind a token inside the result — the target's original last token, behind which the formatting inserted tokens, such as the closing brace of the block FMT-STRUCT-001 wraps around a body — the comment stays there and MUST NOT be written again behind the result's last token, and the code behind the target keeps its line. No caller passes `FormatNodeInDocumentWithContextAsync` a target whose last token formatting leaves inside the result, so this requirement does not decide that case for it. Both format the target, or the context that holds it, as a root of its own (FMT-PIPE-023), and what the phases know of the document around that root is the facts FMT-PIPE-024 lists.

Why: These entry points serve code fixes, which change only the code their diagnostic is about (SHARED-FIX-006). Reformatting the surrounding document would turn a one-line fix into an unrelated diff. The target's leading trivia — the blank lines, comments, and documentation comments above it — is not part of what a fix formats (SHARED-FIX-006), and the code fixes are these entry points' only callers, so the entry points keep it rather than leave each fix to restore it. Keeping the trailing trivia means keeping the author's text behind the target, not copying it: a comment written twice changes that text (SHARED-FIX-003), and formatting the whole document writes it once. A comment that touches the target from outside has its own diagnostic and its own fix (RH6025-001), so the maintainer chose that the fix of another finding does not add the space. The line break that ends the trailing trivia ends the target's last line, which the code fix changes, so it gets the line ending the phases write into every other line of the target, as SHARED-FIX-008 requires for a fix's span and its trailing trivia; written back as the document has it, a foreign line break would leave the changed code with two line endings. The whitespace in front of that line break ends the same line: the formatter removes it from every line it formats, so a fix that writes it back leaves a line of the changed code that formatting the result changes again (SHARED-FIX-007), and the end of the target's last line reads the same whether a fix or document-level formatting produced it. A comment behind the target ends that same line, so the same reason decides its end.

Example — `FormatNodeInDocumentAsync` with the property `P` as target:

```csharp
class C
{
    int P { get { return 1; } }
    int Q { get { return 2; } }
}
```

```csharp
class C
{
    int P
    {
        get
        {
            return 1;
        }
    }
    int Q { get { return 2; } }
}
```

Example — `FormatNodeInDocumentAsync` with the `if` statement as target, whose body FMT-STRUCT-001 wraps in a block:

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
            M(a, b); // trail
        b++;
    }
}
```

```csharp
class C
{
    void M(bool a, int b)
    {
        if (a)
        {
            M(a, b); // trail
        }
        b++;
    }
}
```

The comment stays behind `M(a, b);` and is not repeated behind the closing brace; `b++;` stays on the line below the target.

Example — `FormatNodeInDocumentAsync` with the property `P` as target, in a document whose line breaks are `\r\n` except the one behind `P`, which is `\n` (`␍` marks a `\r`; the line breaks themselves are only for display). FMT-PIPE-007 detects `\r\n`:

```csharp
class C␍
{␍
    int P { get { return 1; } }
    int Q { get { return 2; } }␍
}␍
```

```csharp
class C␍
{␍
    int P␍
    {␍
        get␍
        {␍
            return 1;␍
        }␍
    }␍
    int Q { get { return 2; } }␍
}␍
```

The line break behind `P`'s closing brace is written back as `\r\n`. In a document whose line breaks are all a lone `\r`, FMT-PIPE-007 detects `\n`: every line break of the formatted `P`, the one behind its closing brace included, is `\n`, and the lines outside `P` keep their lone `\r`.

Example — not shown as blocks because the difference is trailing whitespace: `FormatNodeInDocumentAsync` with the method `GetValue` as target, whose expression body FMT-STRUCT converts to a block, in

```csharp
class C
{
    private int _value;

    public int GetValue() => _value; /* c */
}
```

when the line of `GetValue` ends in three spaces behind `/* c */`. The result is

```csharp
class C
{
    private int _value;

    public int GetValue()
    {
        return _value;
    } /* c */
}
```

without the three spaces: the space in front of `/* c */` stays, the spaces behind it go. The same holds without the comment, where the spaces stood behind `;`, and for a target whose last token formatting keeps as the result's last token, such as a property `int P { get { return 1; } }` followed by spaces: the spaces behind its closing brace go. With `// c` instead of `/* c */`, the spaces behind `// c` are part of the comment and go as well (FMT-CLEAN-012).

### FMT-PIPE-011 — Node-level entry points keep accessor shapes

`FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST NOT convert single-statement accessor blocks to expression bodies and MUST NOT convert get-only properties or indexers to expression-bodied members; only the document- and tree-level entry points apply those transforms (FMT-STRUCT).

Why: A code fix that reformats the member it changed must not also change the member's shape — that is a separate decision the user did not ask the fix to make. The example under FMT-PIPE-010 shows the accessor block kept.

### FMT-PIPE-012 — `FormatNode` skips the file-level guards and lays out the node at its depth

`FormatNode` MUST format the node it is given without checking for syntax errors or the generated-code marker. It MUST lay out the node at the depth its `indentLevel` argument gives when that is zero or greater, and otherwise at the depth the indentation phase gives the node's first token at its position in its tree: one level per enclosing scope (FMT-INDENT-002, FMT-INDENT-003) and one per unbraced embedded statement that the node is or lies in (FMT-INDENT-004), so an `else if` adds none. An object or collection initializer or an anonymous object that the node lies in MUST NOT add a level. A node without a parent has depth 0.

`FormatNode` MUST NOT read the code in front of the node or behind it, so a node that is part of a tree gets the result that the same node without a parent gets at the same depth.

Why: `FormatNode` receives freshly generated or detached subtrees that have no file header and whose tree diagnostics say nothing about the file they will be inserted into. The caller is responsible for passing a node that is safe to format, and it inserts the result where it decides, so the code around the node in the tree it came from says nothing about the result's surroundings. The depth is the indentation phase's own, so a node that the indentation phase places by its depth lands in the column document-level formatting gives it; a second depth rule would disagree with it. A node that the indentation phase aligns to an anchor outside the node instead — a member of an initializer (FMT-INDENT-022 to FMT-INDENT-024), a statement in a lambda block passed as an argument, an arm of a switch expression — lands where its depth puts it, not where the anchor would: no depth expresses the anchor's column, and `FormatNode` does not read the code around the node.

Example — `FormatNode` on the embedded statement of `if (a)`:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            Call(1,
            2);
    }
}
```

returns the statement one level deeper than the `if`, with `2` aligned under `1` (FMT-INDENT-012):

```csharp
            Call(1,
                 2);
```

The same holds for the embedded statement of `else` and of a loop. With `indentLevel: 0`, the result is `Call(1,` and `     2);` with five spaces; with `indentLevel: 3`, it is the block above.

Example — `FormatNode` on the assignment `P = Call(1,` / `2)` inside `var x = new D` / `{` / … / `};` in the body of `M`: the initializer adds no level, so `P` starts in column 8 and `2` in column 17. Document-level formatting puts `P` in column 20, four columns right of the initializer's brace, which `new` places in column 16 (FMT-INDENT-022).

Example — `FormatNode` on the property `Other`, whose documentation comment is written behind the closing brace of the property above it:

```csharp
class C
{
    public int Value { get; set; } /// <summary>Trailing summary.</summary>
    public int Other { get; set; }
}
```

returns the property with the comment in front of it and no line break in front of the comment, because the token in front of the node is not read; the result starts with `    /// <summary>`, followed by `    /// Trailing summary.`, `    /// </summary>`, and `    public int Other { get; set; }`.

### FMT-PIPE-013 — Wrapping code in a block keeps the comments' layout

When the formatter wraps code in braces or a block — the braces of a switch section (FMT-SWITCH), the braces of an unbraced body, such as that of an `if` or a loop (FMT-STRUCT-001), or the block body of an expression-bodied member (FMT-STRUCT) — it MUST keep the layout the author gave the comments that the wrapped code carries:

- the space between two comments on the same line;
- a comment's place on the line of its statement, whether the comment stands in front of the statement or behind it;
- the blank lines between the comments that lead a statement.

A comment on a line of its own above the statement stays on a line of its own, and a comment behind the statement stays behind it. When the wrap is the conversion of an expression body into a block, a comment in the trailing trivia of the body's `;` is behind the member, not behind the statement that block holds: it stands behind that block's closing brace (FMT-STRUCT-006), and the space between two such comments stays as well. The phases after the wrap decide for the wrapped comments what they decide for any other comment, such as collapsing a run of blank lines to one.

Why: A wrap adds braces; it is not a decision about the comments. The space between two comments, a comment written on its statement's line, and a blank line that groups comments are the author's layout, and the same comments keep it in code that needs no wrap. FMT-PIPE-002 lets a phase normalize the whitespace around comments; a wrap that loses this layout only because it rebuilt the trivia around the new braces is no such normalization.

Example — the comment in front of `Foo();` stays on its own line, and the comment behind `Foo();` stays on its line:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            // leading
            Foo(); // trailing
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            // leading
            Foo(); // trailing
        }
    }
}
```

### FMT-PIPE-014 — One treatment per syntax family

The formatter MUST lay out and space every member of a syntax family alike. Each of these is one family:

- every parameter list, the bracketed parameter list of an indexer included;
- every assignment operator: `=` and every compound assignment operator, such as `+=` and `??=`, and the `=` that gives a variable declarator, a property, an enum member, or a parameter its value;
- every arrow `=>`, whatever construct it belongs to;
- every colon that ends an attribute target, such as the colon of `return:`, `assembly:`, or `field:`;
- every closing bracket of an initializer-like block, such as the `}` of an object or collection initializer and the `]` of a collection expression.

This requirement does not override the layout a construct's own requirement chooses for it inside its family; it requires that no member of a family is left out of the treatment the requirements give that family. These choices stay as their requirements make them: a function-pointer parameter list is joined onto one line (FMT-BREAK-014), and so is an indexer's parameter list that no comment, directive, or parameter spanning lines keeps on several lines (FMT-BREAK-058); an array initializer keeps the author's layout between its elements, unless one of its lines is too long (FMT-BREAK-095), while an object or collection initializer is laid out over several lines (FMT-BREAK-021), and only the lines of a multi-line array initializer's braces are decided (FMT-BREAK-046); a collection expression written on one line that is not too long stays on it (FMT-BREAK-022); and the arrow of every expression-bodied member joins its expression, and the line of the token in front of it — a property's name, an accessor's keyword, the `]` of an indexer's parameter list, or the `)` of any other parameter list —, while behind a constraint clause or a constructor initializer it starts a line of its own (FMT-BREAK-026). Within those choices, an indexer's parameter list that stays on several lines is laid out as the parameter list of a method is, a compound assignment as an assignment with `=` is, the value of an enum member and the default value of a parameter as the initializer of a variable is, every attribute-target colon is spaced alike, a comment in front of a closing `]` is indented as one in front of a closing `}` is, and every arrow is spaced alike.

Why: A reader learns the layout of a construct once and expects it wherever the construct occurs. When the formatter lays out one member of a family and leaves another as it was written, the same shape stays formatted in one place and unformatted in the next, and the author cannot predict which. A construct's own requirement chooses its layout for reasons of its own, such as keeping literal data lists short; the family statement does not undo those reasons, it keeps a member from being left out because the treatment was written for its neighbors only.

Example — the parameter lists of a constructor and a method are laid out alike (FMT-BREAK-011, FMT-BREAK-012), and so are two assignments wrapped before and after their `=` (FMT-BREAK-016):

```csharp
class C
{
    C(int a
      , int b)
    {
    }

    void M(int a
           , int b)
    {
        a
            = b;
        b =
            a;
    }
}
```

```csharp
class C
{
    C(int a,
      int b)
    {
    }

    void M(int a,
           int b)
    {
        a = b;
        b = a;
    }
}
```

### FMT-PIPE-015 — Columns are final after the indentation phase

The phases after `IndentationPhase` MUST NOT change the column of any token, comment, or directive, nor the indentation of a content line or the closing line of a multi-line raw string literal. They MAY remove whitespace that ends a line and line breaks at the end of the file (FMT-CLEAN-001, FMT-CLEAN-005, FMT-CLEAN-011, FMT-CLEAN-012, FMT-CLEAN-013).

Why: The indentation phase measures every anchor at its final column (FMT-INDENT-030). That holds only when no later phase moves text within a line; a later move would force the indentation phase to predict it, which FMT-PIPE-001 rules out.

Example — the indentation phase places `2` under `1` and moves the raw string under its opening quotes; the output of that phase already has every line in its final column, and the phases after it only remove the final line break:

```csharp
class C
{
void M()
{
var s = """
    a
    """;

    Call(1,
2);
}
}
```

```csharp
class C
{
    void M()
    {
        var s = """
                a
                """;

        Call(1,
             2);
    }
}
```

When a line of the input ends in spaces, the cleanup phase removes them, and no token moves. When the input has a tab in front of a trailing comment, such as `Call(1,`, a tab, `// c`, that tab is already four spaces when the indentation phase runs (FMT-PIPE-019), so the comment keeps the column the indentation phase left it in.

### FMT-PIPE-016 — No phase after the first sees or writes a tab in whitespace

Status: Retired — the tab rule is now an invariant of the preparation phase; FMT-PIPE-019 states it unchanged for tabs and extends it to line endings.

### FMT-PIPE-017 — Node-level targets take their columns from the indentation phase

`FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` MUST NOT change the column of a line after the last phase: every line they write back MUST end in the column the indentation phase gives it (FMT-PIPE-015), apart from the leading trivia they keep (FMT-PIPE-010, FMT-PIPE-018). The indentation phase MUST lay out the node they format — the target, or the context node — with the columns it gives that node at its depth, shifted by the node's offset: the column of the node's first token in the document, less the column the phase gives that token at the node's depth. The first token therefore stays in its column, a line placed by the depth keeps its place relative to the first token, and a line aligned to an anchor follows the anchor where the phase puts it. There are two exceptions, both for a target of `FormatNodeInDocumentAsync`, in which a line placed by the depth keeps its place relative to another column on the line of the target's first token instead. The first is the `if` of an `else if`, relative to the start of the line on which the `else` and the `if` stand (FMT-PIPE-036). The second is the statement behind a label, relative to the first label on the line on which the label and the statement stand (FMT-PIPE-041). This holds for every line written back, also for a line that starts inside a comment that began on an earlier line, for the lines aligned to an anchor on such a line (FMT-INDENT-030), and for the content, hole, and closing lines of a multi-line raw string literal (FMT-RAW-001, FMT-RAW-007). When the first token stands behind the last line of a multi-line comment, the phase does not place its line (FMT-INDENT-007), the token keeps its column, and the offset is zero.

The column of the first token in the document is the number of characters in front of it on its line, each one column, a tab included: both entry points keep the target's leading trivia in every case (FMT-PIPE-018), so every character in front of the node's first token is kept as it stands. A byte order mark at the start of the text counts as zero columns, as in the layout the phases compute; the raw-string move still counts it as FMT-RAW-005 states.

So a tab in the whitespace in front of the node, whether the node starts its line or not, counts as one column, and so does a tab inside a comment or a literal, which is kept (FMT-TAB-003). The leading trivia that FMT-PIPE-018 keeps is written back as it stands and is outside this requirement, and so are the lines of the context node outside the target, which `FormatNodeInDocumentWithContextAsync` does not write back.

The target of `FormatNodeInDocumentWithContextAsync` MUST keep its first token on the line and in the column it has in the document, also where the phases' layout of the context would put that token on another line or in another column, and every other line of the target MUST end in the column the indentation phase gives it when it lays the target out as if that token stood in that column: a line aligned to an anchor follows the anchor where it ends up (FMT-INDENT-030), and a line the indentation phase places by the depth stays where the context's depth places it (FMT-INDENT-002). The entry point writes back only the target and keeps everything in front of it as it stands (FMT-PIPE-010, FMT-PIPE-018), so the column of the target's first token in the document is the number of characters in front of it on its line, each one column, a tab included; a byte order mark at the start of the text counts as zero columns. The indentation phase takes that column, and the target's first token in the root, from the target-position fact (FMT-PIPE-024). Where the phases' layout leaves the target's first token in the root, and what they write in front of it on its line there, is not written back and decides no column of the result: the result's first line is the document's text in front of the target followed by the target's first line, and every other line of the target is laid out from the column the fact gives. The horizontal-spacing phase MUST leave every gap in front of the target's first token as written, so extra or missing whitespace there moves no token to which a line of the target is aligned, such as the anchor of a wrapped link behind a conditional access (RH5111-006). The code in front of the target that a code fix passes holds a tab only inside a comment, a literal, or disabled text, where the preparation phase keeps it (FMT-TAB-003), because every other tab withholds the fix (SHARED-FIX-015); this requirement does not decide the column of a line aligned to a token behind another tab.

This holds in each way the phases' layout of the context can differ from the document in front of the target, and the code fixes reach each of them:

- The target starts a later line of its context, and the context's layout gives that line another column or joins it to the line in front of it: the RH5111 fix of a variable declarator in its declaration — a local declaration, a field, or the initializer of a `for` statement, the first declarator on the line after its type included —, of a parameter in its parameter list, the first parameter on the line after `(` included, which the layout joins to `(`, and of an enum member in its enum.
- The target does not start its line, and the context's layout breaks the line in front of it: the RH5111 fix of a parameter behind another parameter and of an enum member behind `{` or behind the enum member in front of it, which the layout puts on a line of their own. The width of a gap in front of the target is no such difference, because the horizontal-spacing phase leaves it as written.
- The target does not start its line, and the phases move the line it starts on, such as the closing line of a multi-line raw string literal that the indentation phase moves under its opening quotes (FMT-RAW-001): the RH5111 fix of a variable declarator or a parameter behind that closing line.

A target whose first token the context's layout leaves on its line and in its column is laid out the same way, and its result is the context's layout: that covers a target that starts the context's first line, a target on a later line whose column the layout keeps, and a target that does not start its line and in front of which the phases change nothing on that line, such as the first parameter directly behind `(`, or a variable declarator behind its type or behind the sibling in front of it, with one space or several between them, in the RH5111 fix, and a local function behind its label, directly or behind any number of spaces, in the RH3208 fix.

Example — the first way: the RH5111 fix of the declarator `b`, which passes `b` as target and the local declaration as context. The context's layout puts `b` in column 12, as a continuation line of the declaration (FMT-INDENT-034); `b` keeps column 14, and `2` stands under `1` in column 24:

```csharp
class C
{
    static int Other(int x, int y)
    {
        return x + y;
    }

    void M()
    {
        int a = 1,
              b =
                  Other(1,
                        2);
    }
}
```

```csharp
class C
{
    static int Other(int x, int y)
    {
        return x + y;
    }

    void M()
    {
        int a = 1,
              b = Other(1,
                        2);
    }
}
```

Example — the first way, with lines aligned to keywords on the target's first line: the same fix with an object creation as the value puts the braces under `new` in column 18 and the member one level deeper (FMT-INDENT-022), and with a lambda as the value puts the block under `(` in column 18 (FMT-INDENT-028):

```csharp
using System;

class C
{
    int P { get; set; }

    void M()
    {
        C a = null,
              b =
                  new C
                  {
                      P = 1
                  };
        Action c = null,
              d =
                  () =>
                  {
                      M();
                  };
    }
}
```

```csharp
using System;

class C
{
    int P { get; set; }

    void M()
    {
        C a = null,
              b = new C
                  {
                      P = 1
                  };
        Action c = null,
              d = () =>
                  {
                      M();
                  };
    }
}
```

Example — the first way, for an enum member and a parameter: the RH5111 fix of `B`, with the enum as context, and of `c`, with the parameter list as context. `B` keeps column 6 and `+` stands under `1` in column 10 (FMT-INDENT-018); `string` keeps column 16 and `+` stands under `"x"` in column 27:

```csharp
enum E
{
    A = 1,
      B =
      1 +
      2
}

class C
{
    void M(int a,
                string c
               = "x" +
                 "y")
    {
    }
}
```

```csharp
enum E
{
    A = 1,
      B = 1
          + 2
}

class C
{
    void M(int a,
                string c = "x"
                           + "y")
    {
    }
}
```

Example — the second way: the RH5111 fix of the parameter `c`, with the parameter list as context. The context's layout puts `string c` on a line of its own; the line break is not written, `string` keeps column 18, and `+` stands under `"x"` in column 29:

```csharp
class C
{
    void M(int a,
           int b, string c
               = "x" +
                 "y")
    {
    }
}
```

```csharp
class C
{
    void M(int a,
           int b, string c = "x"
                             + "y")
    {
    }
}
```

Example — a target the layout leaves in its column, behind several spaces: the RH3208 fix of the local function `F`, which passes `F` as target and the labeled statement as context. The context's layout keeps the four spaces behind `L:`; `int` keeps column 14, `int b` stands under `int a` in column 20 (FMT-INDENT-012), and the block, which the depth places, starts in column 8 (RH3208-003):

```csharp
class C
{
    void M()
    {
        L:    int F(int a,
                    int b) => a + b;
    }
}
```

```csharp
class C
{
    void M()
    {
        L:    int F(int a,
                    int b)
        {
            return a + b;
        }
    }
}
```

Example — the third way: the RH5111 fix of the declarator `b`, with the local declaration as context. The phases move the literal's lines under its opening quotes, but only `b` is written back, so the closing line keeps column 12, `b` keeps column 17, and `+` stands under `"y"` in column 21:

```csharp
class C
{
    void M()
    {
        string a = """
            x
            """, b =
            "y" +
            "z";
    }
}
```

```csharp
class C
{
    void M()
    {
        string a = """
            x
            """, b = "y"
                     + "z";
    }
}
```

Example — the first way, with a join: the RH5111 fix of the first parameter `a` on the line after `(`, with the parameter list as context. The context's layout joins `int a` to `(`; the join is not written, `int` keeps column 8, and `+` stands under `1` in column 16:

```csharp
class C
{
    void M(
        int a
            = 1 +
              2)
    {
    }
}
```

```csharp
class C
{
    void M(
        int a = 1
                + 2)
    {
    }
}
```

Example — the second way, with a line break: the RH5111 fix of the enum member `A` behind `{`, with the enum as context. The context's layout puts `A` on a line of its own; the line break is not written, `A` keeps column 9, and `+` stands under `1` in column 13:

```csharp
enum E { A =
           1 +
           2 }
```

```csharp
enum E { A = 1
             + 2 }
```

Example — a target the layout leaves in its column, behind several spaces: the RH5111 fix of the declarator `a` behind its type and four spaces, with the local declaration as context. The context's layout keeps the four spaces between `int` and `a`; `a` keeps column 15, and `2` stands under `1` in column 25:

```csharp
class C
{
    static int Other(int x, int y)
    {
        return x + y;
    }

    void M()
    {
        int    a =
            Other(1,
                  2);
    }
}
```

```csharp
class C
{
    static int Other(int x, int y)
    {
        return x + y;
    }

    void M()
    {
        int    a = Other(1,
                         2);
    }
}
```

Example — the same with one space: the RH3208 fix of `F` one space behind its label. The context's layout leaves `int` in column 11, and `int b` stands under `int a` in column 17:

```csharp
class C
{
    void M()
    {
        L: int F(int a,
                 int b) => a + b;
    }
}
```

```csharp
class C
{
    void M()
    {
        L: int F(int a,
                 int b)
        {
            return a + b;
        }
    }
}
```

Why: A code fix formats only the code its diagnostic is about (FMT-PIPE-010), and the columns of that code have to be the columns the formatter gives it, so that formatting the result changes nothing in it (SHARED-FIX-007). When the node is formatted as if it started at another column and its lines are moved afterwards, the move reaches only lines that start with whitespace: the line behind a multi-line comment's last line and the lines of a raw string literal stay where the phases left them, while the lines aligned to them move, and a tab in the node's own leading whitespace counted as one column by the move but as four by the phases puts the node a few columns off. Laying out the node at its own column leaves nothing to move, so the indentation phase is the only owner of a line's final column for node-level targets too, as it is for documents (FMT-PIPE-001). Whitespace in front of the node that the entry point does not rewrite is counted as it stands, as the rules that report the code count it, so a fix's output is measured by its rule in the column the fix gave it (SHARED-FIX-001). The target of the context entry point stays where the document has it, because everything in front of it is written back as it stands; laying out its other lines from the column the context's layout would have given it put a line aligned to an anchor on the target's first line off that anchor, a result the next formatting moves again and that an alignment rule reports where one covers the line, such as RH5203 for a wrapped argument and RH5301 for the braces of an object initializer. Keeping the target's first token in place is the decision `FormatNodeInDocumentAsync` takes for its own target, whose first token keeps its column too.

Example — `FormatNodeInDocumentAsync` with the object creation `new List<int> …` as target, as the RH5303 fix formats it; `new` stands behind the last line of a multi-line comment, in column 24, and the braces and the element are laid out from it, as the indentation phase lays out an initializer behind a comment wherever it stands. The target holds neither the variable declaration nor its `=`, so the formatter formats it (FMT-UNSUP-003); document-level formatting returns this document unchanged and reports it as unsupported, because the comment stands behind the declaration's `=` (FMT-UNSUP-004), and so does formatting the equals-value clause `= /* a … List<int> …` as target (FMT-UNSUP-020):

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = /* a
                   b */ new List<int>
          {
            1
          };
    }
}
```

```csharp
using System.Collections.Generic;

class C
{
    void M()
    {
        var d = /* a
                   b */ new List<int>
                        {
                            1
                        };
    }
}
```

Example — with the `EqualsValueClauseSyntax` `= """ …` of `        var s = """` / `    a` / `    """;` as target, the content line and the closing marker move under the opening quotes in column 16, as in document-level formatting.

Example — in a class whose members are indented with two spaces, the RH3202 fix converts `  int Get() => 1;` and formats the method: the first token keeps column 2, and the lines placed by the depth keep their place relative to it, so the result is `  int Get()`, `  {`, `      return 1;`. The same fix on `  string S() => """` / `      a` / `      """;` gives `      return """` with the opening quotes in column 13, and the content line and the closing marker in column 13 under them.

Example — not shown as input blocks because the inputs contain tabs: the statement `Call(1,` / `2);` is indented with two tabs, as is the method around it, and is the target. The tabs belong to the target's leading trivia, which the entry point keeps (FMT-PIPE-018), so they count as one column each and `Call` stands in column 2: the output is `→→Call(1,` / `       2);`, the first line with its two tabs and the second with seven spaces, and the lines of the method outside the target keep their tabs. In `→→var d = new List<int>` with its braces out of place and the `EqualsValueClauseSyntax` as target, the two tabs stand in front of the target and are kept, so they count as one column each: `new` stands in column 10, and the braces are written with ten spaces in front of them.

### FMT-PIPE-036 — The `if` of an `else if` target is laid out from the start of its line

When the target of `FormatNodeInDocumentAsync` is the `if` statement of an `else` clause and the clause's `else` keyword stands on the line on which the `if` keyword stands, the indentation phase MUST give every line of the target that it places by the depth the column it gives that line when the `if` keyword stands in the line-start column (FMT-PIPE-024), the column of the first token or comment on the line on which the `else` and the `if` stand: such a line keeps its place relative to the start of that line, not relative to the target's first token (FMT-PIPE-017). Those lines are the target's braces, the statements of its body, and the `else` keyword of its own `else` clause with what that clause holds. When the `else` keyword starts its line, the line starts at the `else`, and those lines stand under it; when code stands in front of the `else` on its line — the closing brace of the `if` that owns the `else`, or that whole `if` — they stand under the token or comment that starts the line. The line-start column is counted as FMT-PIPE-017 counts the column of the first token: the number of characters in front of it on its line, each one column, a tab included. The rest of FMT-PIPE-017 holds as it stands: the `if` keyword keeps its column, a line aligned to an anchor follows the anchor, and a continuation line is measured from the line-start column (FMT-INDENT-034).

Both conditions decide:

- **The `if` statement of an `else` clause.** An `if` that does not start its line for another reason — behind another statement, or as the embedded statement of a loop — is no such target: its lines placed by the depth keep their place relative to its `if` keyword (FMT-PIPE-017). An `if` behind a label is no such target either; FMT-PIPE-041 decides it. Neither is another statement that an `else` clause holds on the `else`'s line, such as the `while` of `else while (y) { M(y, x); }`: its braces stand under the `while` keyword (FMT-PIPE-017).
- **On the line of its `else`.** The `else` keyword and the `if` keyword stand on one line, with or without a comment between them, whatever stands in front of the `else` on that line. An `if` that starts a line of its own below its `else`, such as one behind `else // c`, starts its line and keeps its column, and its lines placed by the depth keep their place relative to it (FMT-PIPE-017). An `if` behind the last line of a multi-line comment that began on the `else`'s line, as in `else /* a` ⏎ `b */ if (y) { M(y, x); }`, does not stand on the `else`'s line either: the comment trails the `else`, so the `if` is laid out like any target behind such a comment (FMT-PIPE-017), and its braces stand under its `if` keyword.

No caller passes `FormatNodeInDocumentWithContextAsync` the `if` of an `else if` as target, nor such an `if` or its `else` clause as context, so this requirement does not decide that entry point.

Why: The `if` of an `else if` stays at the level of the `if` that owns the `else` (FMT-INDENT-004), so whole-document formatting puts its braces and its body under the `else`, and under the closing brace of the owning `if` when the `else` stands behind it. Laid out from the `if` keyword, they stood five or more columns further right, the indentation rule reported them (RH5204), and formatting the result moved them again (SHARED-FIX-007). Everywhere else, apart from a statement behind a label (FMT-PIPE-041), a target that does not start its line keeps its lines placed by the depth under its first token: the maintainer decided that the braces of such an `if` belong under the `if` keyword, and for an `else if` at the start of the `else`'s line (change doc *A node-level `else if` target is laid out from the start of its line*).

Example — the RH5403 fix formats the `if` of the `else if`; its braces and its body stand under the `else`, in column 8:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else if (y) { M(y, x); }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else if (y)
        {
            M(y, x);
        }
    }
}
```

Example — with an `else` of its own, which is placed by the depth too and stands under the first `else`:

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (a > 0) { a--; } else { a++; }
    }
}
```

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (a > 0)
        {
            a--;
        }
        else
        {
            a++;
        }
    }
}
```

Example — the reported block is the trailing `else`'s block, so the fix formats the `if` of the `else if` in front of it; the `else if`, already laid out, keeps its braces in column 8, and the trailing `else` stands under the first `else`:

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (a > 0)
        {
            a--;
        }
        else { a++; }
    }
}
```

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (a > 0)
        {
            a--;
        }
        else
        {
            a++;
        }
    }
}
```

Example — the `else` stands behind the closing brace of the `if` that owns it; the line starts with that brace in column 8, and the braces stand in column 8 under it:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y) { M(y, x); }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        } else if (y)
        {
            M(y, x);
        }
    }
}
```

Example — the `else` stands behind the whole `if` that owns it, on one line; the line starts with that `if` in column 8, and the braces stand in column 8, not under the `else` in column 19:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x) { } else if (y) { M(y, x); }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x) { } else if (y)
        {
            M(y, x);
        }
    }
}
```

Example — a comment between `else` and `if` leaves them on one line, and the braces stand under the `else`:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else /* c */ if (y) { M(y, x); }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else /* c */ if (y)
        {
            M(y, x);
        }
    }
}
```

Example — a line aligned to an anchor on the condition's line follows the anchor: `2))` stands under `1` in column 19, and only the braces and the body are laid out from the `else`:

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (N(1,
                2)) { a--; }
    }

    bool N(int x, int y)
    {
        return x > y;
    }
}
```

```csharp
class C
{
    void M(bool x, int a)
    {
        if (x)
        {
            a++;
        }
        else if (N(1,
                   2))
        {
            a--;
        }
    }

    bool N(int x, int y)
    {
        return x > y;
    }
}
```

Example — the other side, an `if` behind another statement: the target is no `if` of an `else` clause, and its braces stand under its `if` keyword in column 13:

```csharp
class C
{
    void M(int a)
    {
        a++; if (a > 0) { a--; }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a++; if (a > 0)
             {
                 a--;
             }
    }
}
```

Example — the other side, an `if` on a line of its own below its `else`: the `if` keeps column 12, and its braces stand under it:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else // c
            if (y) { M(y, x); }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
            M(x, y);
        }
        else // c
            if (y)
            {
                M(y, x);
            }
    }
}
```

### FMT-PIPE-041 — A statement behind a label is laid out from the first label on its line

When the target of `FormatNodeInDocumentAsync` is the statement of a labeled statement and the label's colon stands on the line on which the target's first token stands, the indentation phase MUST give every line of the target that it places by the depth the column it gives that line when the target's first token stands in the column of the first label on that line (FMT-PIPE-024). The first label on the line is found from the target outward: each labeled statement whose statement stands on the line of its colon, as the second condition below states, counts, and the first label on the line is the label of the outermost one counted. Its column is counted as FMT-PIPE-017 counts the column of the first token. The lines placed by the depth are the target's braces, the statements of its blocks, and the keywords that continue it on a line of their own: the `else` of an `if` with what its clause holds, the `catch` and `finally` of a `try`, and the `while` of a `do`. They keep their place relative to that label, not relative to the target's first token (FMT-PIPE-017) and not relative to the start of the line. The rest of FMT-PIPE-017 holds as it stands: the target's first token keeps its column, a line aligned to an anchor follows the anchor, and a continuation line is measured from the line-start column (FMT-INDENT-034).

The conditions, each with both sides:

- **The statement of a labeled statement.** The target's parent is a labeled statement, whatever the target's kind. A statement that does not start its line for another reason is no such target, and its lines placed by the depth keep their place relative to its first token (FMT-PIPE-017). Examples are an `if` behind another statement, as in `a++; if (a > 0) { … }`, and the embedded statement of a loop on the loop's line, as in `while (b) if (a) { … }`. The `if` of an `else if` is FMT-PIPE-036's.
- **On the line of the label's colon.** The colon and the target's first token stand on one line, with or without a comment between them. A target below a label on a line of its own starts its line, and its first token is the line's first token, so it is laid out alike either way. A target behind the last line of a multi-line comment that began behind the colon, as in `L: /* a` ⏎ `b */ if (a) { … }`, does not stand on the colon's line: it is laid out like any target behind such a comment (FMT-PIPE-017), and its braces stand under its `if` keyword. The RH5403 fix is withheld there (RH5403-003).
- **The first label on the line.** Behind several labels on one line, as in `A: B: if (a) { … }`, the lines stand under `A`. A label on an earlier line is not on the target's line: for `A:` ⏎ `B: if (a) { … }`, they stand under `B`. What stands in front of the first label on its line does not move them, and they do not stand where that line starts: behind a `case` label, as in `case 1: K: if (a) { … }`, they stand under `K`, and behind another statement, as in `c++; L: if (a) { … }`, under `L`. The entry point writes back what stands in front of the target as it stands (FMT-PIPE-018); behind a token, such as a `case` label or another statement, whole-document formatting later gives such a label a line of its own, and the lines move with it. Behind a comment, as in `/* a */ L: if (a) { … }`, the entry point lays the lines out from `L` as well, but whole-document formatting keeps the label behind the comment and lays the statement out from its depth, so the RH3208 and RH5403 fixes are withheld for a statement behind a label with a comment directly in front of the label on its line (RH3208-003, RH5403-003).

`FormatNodeInDocumentWithContextAsync` gives a target behind a label the same columns when its context is the labeled statement of the first label on the target's line: that label is the context's first token, from which FMT-PIPE-017 lays out the context. The RH3208 fix formats a local function behind a label so (RH3208-003). It is withheld when a comment stands in the gap directly in front of the anchor RH3208-003 names, under the conditions RH3208-003 states, so no caller passes that entry point such a context, and this requirement does not decide the columns it gives one. No caller passes that entry point a labeled statement's statement as target with another context, so this requirement does not decide that case either.

Why: Whole-document formatting keeps a statement behind its label (FMT-SPACE-042) and indents the labeled statement like any other statement (FMT-INDENT-002). The statement's braces, its `else`, and the `while` of a `do` therefore stand under the label, and its body one level deeper. The RH5403 fix formats such a statement in place. Laid out from its first token, the braces stood three or more columns further right than whole-document formatting puts them, and formatting the result moved them again. The maintainer decided that the fix writes the layout whole-document formatting writes: braces under the label, not under the statement's keyword, and under the first label of the line when the line holds several or when something else stands in front of it (change doc *An unbraced embedded statement starts its own line, and a labeled statement is laid out from its label*). A label is the first element of its line, so its column is the column of the statement it labels. The block of a labeled local function is laid out from the same label (RH3208-003).

Example — the RH5403 fix formats the `if` and the `do` behind the labels; their braces, the `else`, and the `while` stand in column 8, the column of the line's first label:

```csharp
class C
{
    void M(bool a, int c)
    {
        L: if (a) { c++; } else { c--; }
        D: do { a = false; } while (a);
        A: B: if (a) { c++; }
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        L: if (a)
        {
            c++;
        }
        else
        {
            c--;
        }
        D: do
        {
            a = false;
        }
        while (a);
        A: B: if (a)
        {
            c++;
        }
    }
}
```

Example — a comment between the colon and the statement leaves them on one line, and the braces stand under the label:

```csharp
class C
{
    void M(bool a, int c)
    {
        K: /* k */ if (a) { c++; }
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        K: /* k */ if (a)
        {
            c++;
        }
    }
}
```

Example — the other side of the line start: behind a `case` label and behind another statement, the braces stand under the first label on the line, in columns 20 and 13, not where the line starts:

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1: K: if (a) { c++; }
                break;
        }

        c++; L: if (a) { c++; }
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        switch (c)
        {
            case 1: K: if (a)
                    {
                        c++;
                    }
                break;
        }

        c++; L: if (a)
             {
                 c++;
             }
    }
}
```

### FMT-PIPE-018 — The node-in-document entry points write back their target's leading trivia as in the document

`FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` MUST write back the target's leading trivia as it stands in the document, in every case, whether or not the target starts its line: its blank lines, its comments and directives in their columns, a documentation comment in its text and its columns, also one written behind the code in front of the target, and the whitespace in front of the target's first token. The blank-line requirements (FMT-BLANK-001, FMT-BLANK-011, FMT-BLANK-012, FMT-BLANK-013, FMT-BLANK-014), the documentation-comment requirements (FMT-DOC), and the columns the indentation phase gives those lines do not change it. The one exception is a target of `FormatNodeInDocumentWithContextAsync` that FMT-PIPE-029 moves off the line of another member in front of it: its leading trivia is written back as it stands, but the line break written in front of it puts what starts the new line where the context's depth places a member, not in the column the target's first token has in the document.

Writing that trivia back MUST NOT move a line of the target that the indentation phase lays out: the trivia written back puts the target's first token on its line and in its column in the document (in the exception above, in the column the line break gives it), and the indentation phase lays out the target's other lines from that column, which the first-token column gives it for a target of `FormatNodeInDocumentAsync` and the target-position fact for a target of `FormatNodeInDocumentWithContextAsync` (FMT-PIPE-017, FMT-PIPE-024), not from the column the token has in the root. Only for two targets of `FormatNodeInDocumentAsync` are the lines placed by the depth laid out from another column on that line instead: the `if` of an `else if`, from the line-start column (FMT-PIPE-036), and a statement behind a label, from the column of the first label on the line (FMT-PIPE-041); the target's first token still keeps its column in the document. What the phases do in the root with that trivia and with the code in front of the target — a blank line they add or remove in it, a comment or a directive they move, a line break they add or remove in front of the target's first token, the spacing they write there, or a move of the line that token stands on — is not written back and decides no line or column of the result. For a target that does not start its line, what stands in front of it on that line is outside the target and stays as in the document (FMT-PIPE-010). The write-back also restores the tabs and line endings the preparation phase rewrites in every root (FMT-PIPE-019).

Why: The entry points serve code fixes alone: `FormatNodeInDocumentAsync` the fixes that format the node they change, and `FormatNodeInDocumentWithContextAsync` those whose target starts a later line of the context, such as the RH5111 fix of an enum member, a parameter, or a declarator. A fix must not change the blank lines between the code it changes and its neighbours, nor the comments and documentation comments above it (SHARED-FIX-006), and keeping the trivia as it stands keeps them; one owner keeps it for every fix, so no fix restores it on its own. The phases lay out the whole context and may decide that trivia differently, but the entry point discards their decision; a line of the target laid out from the place the discarded decision gave the first token — the lines aligned to that token — would stand off it. Laying those lines out from the column the written-back trivia gives the first token makes the write-back agree with the layout, whatever the phases did with the trivia in the root, so no phase needs to leave the trivia alone for it; and the preparation phase can replace tabs and line endings in the whole root before any other phase reads it while a tab-indented file keeps its tabs in front of the target.

Example — the RH5111 fix of the enum member `B` with the enum as context; the two blank lines above it stay, where document-level formatting would collapse them to one, and `B` keeps its column:

```csharp
enum E
{
    A,


  B =
  2
}
```

```csharp
enum E
{
    A,


  B = 2
}
```

Example — the same with a comment line above `B`; no blank line is added above the comment, where document-level formatting would add one, and the comment and `B` keep their columns:

```csharp
enum E
{
    A,
      // b
  B =
  2
}
```

```csharp
enum E
{
    A,
      // b
  B = 2
}
```

Example — `FormatNodeInDocumentAsync` with the `if` statement as target, which the RH5403 fix formats; no blank line is added above `// c`, where document-level formatting would add one (FMT-BLANK-011), and the same holds without the comment, where document-level formatting would add one above the `if` (FMT-BLANK-001):

```csharp
class C
{
    void M(int a)
    {
        a = 1;
        // c
        if (a > 0) { a++; }
    }
}
```

```csharp
class C
{
    void M(int a)
    {
        a = 1;
        // c
        if (a > 0)
        {
            a++;
        }
    }
}
```

Example — `FormatNodeInDocumentAsync` with the property `Value` as target; the one-line documentation comment stays on its line, where document-level formatting would spread it over three lines, and the blank line between `{` and the comment stays, where document-level formatting would remove it:

```csharp
class C
{

    /// <summary>The value.</summary>
    public int Value
    {
        get;
        set;
    } = 1;
}
```

```csharp
class C
{

    /// <summary>The value.</summary>
    public int Value { get; set; } = 1;
}
```

On the other side, a documentation comment written behind the code in front of the target, as in `int _a; /** Doc */` followed by the target, a property `int P` written over several lines, on the next line, stays behind `int _a;`: the entry point writes the target's leading trivia back as it stands, so it neither moves the comment onto a line of its own (FMT-DOC-001) nor removes the whitespace in front of it.

### FMT-PIPE-035 — The layout-only mode lays out a target around parts that keep their code

`FormatNodeInDocumentAsync` MUST offer a layout-only mode, in which its caller passes, besides the target, the target's parts: runs of whole tokens inside the target, each from its first through its last token and taking every token between them, no two of which share a token. A part may hold the tokens of one node, such as an argument, a statement, or a member, or a run of tokens that is no single node, such as the head of an object creation from `new` through the token in front of its initializer's opening brace. In that mode the entry point MUST format the target as it does otherwise (FMT-PIPE-010, FMT-PIPE-017, FMT-PIPE-018), except that each part keeps its own code and the target's own tokens are laid out around the parts as they are kept. In particular:

- **A part's code.** A part's code is its tokens, from its first through its last token, and the trivia between them. It MUST stay as written — the spacing between its tokens, its line breaks, the blank lines, comments, and directives inside it, and every construct nested in it — also where formatting the target otherwise would change it, apart from the joins and the columns the next bullets state and the whitespace at the end of a line, which the cleanup phase removes inside a part as everywhere else, that of a comment's lines included (FMT-CLEAN-001, FMT-CLEAN-011, FMT-CLEAN-012); disabled text inside a part stays as written (FMT-PIPE-043), and so does a directive line that FMT-PIPE-044 keeps. The trivia in front of a part's first token and behind its last token is not the part's code: it belongs to the gap around the part, which the phases lay out, apart from the lines above the part, which stay with the part where the caller asks for it (FMT-PIPE-037).
- **Joins inside a part.** A line break inside a part that the line-break phase removes by a join (FMT-BREAK-031) MUST be removed as the phase removes it, the blank lines of its gap with it, and the joined gap gets the spaces FMT-SPACE gives it (FMT-SPACE-002): `out⏎var v` becomes `out var v` (FMT-BREAK-015), `x⏎+= 1` becomes `x += 1` (FMT-BREAK-016), `s⏎.Length` becomes `s.Length` (SHARED-CHAIN-003), and the argument list `P(⏎1, 2)` of a call inside a part becomes `P(1, 2)` (FMT-BREAK-012). A line break that the phase moves is no join, although FMT-BREAK-031 counts the gap it leaves as joined. Whether a rule of the phase joins or moves a line break is read from what that rule does to the part, not from the kinds of its tokens, and it is decided for each line break the rule removes from a gap of the part, by looking from that gap to each side, in this order:

  1. **Move.** Where the rule writes a line break into the gap on the other side of a single token next to the removed gap, on either side, so that this token goes from the end of one line to the start of the next or back, the rule moves the line break, which MUST stay in the gap it is written in, and the other gap gets none. This holds whatever the rule writes on the other side of the removed gap: a rule that moves the line breaks of one construct in a single pass writes the next of them across the run of tokens between two moved line breaks, however many tokens that run holds, and each line break it moves across one token is still a move. It holds for every rule of the phase that moves a line break across a token, whatever the token's kind; for example, the line break behind a binary operator or a pattern combinator that FMT-BREAK-017 moves to the start of the next line, so `b +⏎a` keeps its line break behind `+`, and `s.Length +⏎s.Length +⏎c` keeps both of its line breaks, although the line break behind the first `+` has the three tokens `s.Length` on its other side up to the line break the rule writes in front of the second `+`, and so does `o is int or⏎System.String or⏎long`; the line break in front of a comma that starts a line, which FMT-BREAK-012 moves behind the comma, so `F(s.Length⏎, s.Length⏎, c)` keeps both of its line breaks in front of the commas; and the line break behind the `?` or the `:` of a conditional expression that FMT-BREAK-018 moves in front of it, so `a ?⏎b :⏎c` and `a ?⏎s.Length :⏎c` keep their line breaks behind `?` and `:`.
  2. **Join.** Otherwise, where the rule writes no line break into a gap of the part on either side from which only tokens on one line separate the removed gap — no gap between the two holds a line break, before the rule or after it —, the rule joins the line break, as in `o is⏎string`, which becomes `o is string` (FMT-BREAK-017).
  3. **Neither.** Otherwise the rule writes a line break into such a gap two or more tokens away, and into the gap one token away on neither side: the line break is neither moved across one token nor joined, the part MUST NOT keep its code, and the entry point lays it out as *A part that cannot keep its lines* states. The chain layout does so with a line break behind a link operator of two tokens, `?.` or `!.`, or of three, `!?.`, which it moves in front of the operator (FMT-BREAK-019): `.FirstOrDefault()?.⏎ToString()` inside a part lays the part out as the other mode lays it out, because the only line break the rule writes near the removed one stands in front of the `?`, two tokens away, while `.FirstOrDefault().⏎ToString()`, whose line break moves across the single token `.`, keeps its line break behind the `.`.

  A line break the phase would write into a part, where the part has none, is not written. So where a rule joins the line breaks between the elements of a construct inside a part only when no element spans several lines, as for an index list (FMT-BREAK-014) or an `orderby` clause (FMT-BREAK-075), it MUST judge each element as the part keeps it, once its joins are made: a line break the element keeps counts, and one the phase would only write does not, apart from the exception below, also where formatting the document writes it and therefore keeps the construct wrapped. `orderby xs.Count(z => { return true; }),⏎-y` inside a part becomes one line, and so does `this[xs.Count(z => { return true; }),⏎2]`; where the block is written over several lines, the line break behind the comma stays.

  The exception is the line break FMT-BREAK-027 writes behind an attribute list that has to stand on a line of its own: it counts although the part does not get it, because the phase reads the lines of an element with the element's attribute lists already placed. Inside an element, only the attribute lists of a local function are placed like that, whatever their specifier; a list of a lambda, a parameter, or a type parameter stays on its line, so none is written behind it. An element that holds such a local function on one line is therefore judged as one that spans several lines, and the construct is not joined: `orderby xs.Count(z => { [A] bool F() => true; return F(); }),⏎-y` inside a part keeps its line break, and so does an index list with that element. Where FMT-BREAK-044 withholds that line break, in an interpolation of a non-verbatim interpolated string before C# 11, there is none to count: `orderby $"{xs.Count(z => { [A] bool F() => true; return F(); })}".Length,⏎-y` inside a part is joined in C# 10 and keeps its line break in C# 11.

  Where the caller asks that the parts keep every line break, the phase removes none from a part, and none of the three cases applies (FMT-PIPE-038).
- **The shape around the parts.** Where a phase decides from the lines of a part whether a construct of the target stays on one line or puts each of its elements on a line of its own — an argument list, an attribute argument list, or a parameter list (FMT-BREAK-012, FMT-BREAK-013), a bracketed argument list (FMT-BREAK-014), or a conditional expression (FMT-BREAK-018) — it MUST decide on the part as the result writes it: a part that still spans lines once its joins are made spans lines, and a part on one line does not, also where formatting it would break it over several lines, such as a lambda whose block body is written on one line.
- **Where a part starts.** A part that starts a line of the result starts in the column the indentation phase gives that line. A part behind other code on its line follows that code as the result writes it, with the gap the phases write in front of the part. A token of the target behind a part, on the part's last line, follows the part as it is kept, and so does every line the indentation phase lays out from such a token: with the target `[1+2]` of an assignment kept as a part, the opening brace behind `[1+2] = ` stands two columns further left than behind the formatted `[1 + 2] = `, and the elements and the closing brace are laid out from the brace's column (FMT-INDENT-023).
- **The later lines of a part.** Every later line of a part, other than a line the next bullet places, MUST start the part's shift further right than it is written — the number of columns the part's first token moves, negative for a move to the left — so that the part's lines keep their columns relative to each other; a line that a join removes is no later line. A line is classified by the string literals and comments it starts inside, and a raw string literal decides for every line inside it. A line that starts inside a raw string literal moves by the shift with the literal — a content line, the line of its closing quotes, and a line that starts in one of its interpolation holes alike, also where the line starts in a hole of another interpolated string that stands in such a hole, at any depth —, also where the literal's closing quotes do not stand in the column of its opening quotes, and a content line that holds only whitespace loses at most the whitespace it has. Inside a raw string literal, a line keeps its column only where it starts in the text of a string literal nested in one of the holes that is not itself a raw string literal, such as a verbatim string, where it starts inside a comment that spans lines, or where it is a comment line in column 0, as SHARED-FIX-007 (*Moved code*) classifies it. Outside every raw string literal of the part, a line that starts inside another string literal that spans lines — a verbatim string, or an interpolated string, also where the line starts at a hole or at the closing quote — or inside a comment that spans lines, and a line of disabled text, MUST keep its column. A blank line is written empty, and a comment line in column 0 and the line of a directive other than `#region` and `#endregion` keep their column, as SHARED-FIX-007 (*Moved code*) classifies these lines. A `#region` or `#endregion` line that FMT-PIPE-044 keeps keeps its column too. A line that keeps its column keeps the whitespace in front of it as written. Inside a part, this bullet and the next are the only rules that decide the column of a later line: no other rule of the indentation phase that places a kind of line applies to it — not the alignment of a raw string literal under its opening quotes (FMT-RAW-001, FMT-RAW-007), not the column 0 of a directive (FMT-INDENT-009), and not the column of a token that starts a line in an interpolation hole. With the statement `var s = """⏎    text⏎    """;` as a part whose first token does not move, `text` and the closing quotes keep their columns, where the formatter otherwise aligns them under the opening quotes; an indented `#pragma` line inside a part keeps its column; with the argument `$"a{⏎x}b"` as a part that moves right, `x` keeps its column; and with the argument `$$"""⏎    a{{F($"x{⏎  y}z")}}b⏎    """` as a part that moves right, `y` moves with the raw string, although it starts in a hole of the non-raw `$"x{…}z"`, because that string stands in a hole of the raw string. These are the columns the indentation phase gives the part's lines: no step after it moves a line (FMT-PIPE-017).
- **A line laid out from a token a join moves.** A join moves the tokens behind the joined line break onto the line in front of it; such a token that moves by another number of columns than the part's first token is a *joined token* here. A later line of a part *hangs from* the token the indentation phase lays it out from, its anchor (FMT-INDENT-030): the phase gives the line that token's column, as it aligns an argument with the first argument of its list (FMT-INDENT-012) or a link of a chain with its anchor (FMT-INDENT-029), or a column measured from it, as it aligns an operator that starts a line with the left operand it continues (FMT-INDENT-018), the block of a lambda with the lambda's anchor (FMT-INDENT-028), and the lines inside that block with its opening brace. A later line that hangs from a joined token, or from a token on a line this bullet places, MUST move by as many columns as the token it hangs from, and not by the part's shift, so that it keeps the offset to that token it is written with, also where that offset is not the one the indentation phase gives; its code stays as written. A line of a raw string literal that starts on a line this bullet places moves with that line, as the previous bullet moves it with the part's first line. With the argument `Inner(⏎"a",⏎"b")` as a part, the join puts `"a"` behind `Inner(`, and `"b"`, written under `"a"`, stays under it; written one column right of `"a"`, it stays one column right of it. With `Inner(⏎"a",⏎"b"⏎    +"x")`, `+"x"` stays four columns right of `"b"`; with `s⏎.Trim()⏎.ToUpper()`, `.ToUpper()` stays under `.Trim()`; and a lambda written under `"a"` stays under it, with its block and the lines inside the block.
- **A part that cannot keep its lines.** A part that spans lines, one of whose later lines would, by the shift or by the previous bullet, start left of the indentation of the line on which the target's first token stands — the column of the first token or comment on that line —, MUST NOT keep its code: the entry point lays it out as it lays out the target in its other mode, as if the caller had not passed it as a part, apart from the braces that FMT-PIPE-045 leaves out. Only the lines that move count: a line that keeps its column, a blank line, and an empty content line of a raw string literal do not. A content line of a raw string literal that holds only whitespace moves with the literal, so it counts, and it starts where its whitespace ends after the shift. A line that would start left of column 0 starts left of that indentation also where the target's line starts in column 0. A later line that starts in exactly that column keeps its code, apart from one in the embedded statement of a target that FMT-PIPE-045 names, which loses its code in further cases (RH5120-009). A part from which the line-break phase removes a line break that it moves across one token on neither side and does not join is laid out in the other mode as well (*Joins inside a part*, case 3); a removed line break with a move across one token on one side is no such line break, whatever the phase writes on its other side.
- **Blank lines between parts.** The blank lines in a gap between the last token of one part and the first token of the next, with no token of the target between them, as between two statements or two members, MUST stay as written: the entry point inserts none and removes none there. The blank lines of every other gap, such as one between a part and a comma, a `?`, a `:`, or a brace, are the phases'.

The whitespace that a code fix passes in front of a line of a part, or in front of a part's first token on its line, holds a tab only inside a comment, a literal, or disabled text, because every other tab withholds the fix (SHARED-FIX-015, or SHARED-FIX-009 where a conditional directive keeps the tab). Such a tab counts as one column, as every character does, and the indentation the compiler strips from a raw string literal in a part, tabs included, is written as FMT-RAW-010 states, also where the literal does not move. This requirement specifies the outcome only for the targets and parts that the code fixes pass under SHARED-FIX-013 and that the RH5110 fix passes (FMT-PIPE-038).

Why: The code fixes of the layout rules lay out a construct whose diagnostic is about where its parts start and where its delimiters go, not about the code inside a part (SHARED-FIX-013). A part is a run of tokens rather than a node, because not every part a rule names is a node: the head of an object creation, from `new` through the token in front of the initializer's opening brace, is a part of RH5303 (RH5303-005) but no node of its own. Two decisions of that layout depend on the parts: whether the construct stays on one line or is wrapped, which the line-break phase owns, and the column of a line laid out from a token behind a part, which the indentation phase owns. Only those phases can make them on the parts as kept; a step after the pipeline that wrote the parts back into a layout made for the formatted parts would have to predict both (FMT-PIPE-001, FMT-PIPE-025). A line break that a join removes is not the author's layout worth keeping: formatting the document removes it anyway, and a list or a conditional wrapped only by such a line break is laid out as the one line it becomes, as whole-document formatting lays it out. The exception is a construct inside a part that only a line break the phase does not write there would keep wrapped: the part shows its elements on one line each, so it is joined as any other construct with such elements, and the maintainer chose the same result for an `orderby` clause as for an index list. A construct with an attributed local function on one line in an element stays wrapped instead: the phase has to know the place of the attribute lists to give a document its final layout in the first pass (FMT-PIPE-004), code with such an element is rare, and joining it would need the phase to predict which of its own line breaks the part gives back. A rule that moves the line breaks of one construct in a single pass, such as the operators of a wrapped sum whose operands are member accesses, `s.Length +⏎s.Length +⏎c`, moves each of them across one token, although the next line break it writes lies across a longer operand; that is code people commonly write, so a move across one token on either side decides, before anything the rule writes further away. A line break that the phase moves across more than one token, such as one behind a `?.` link in a chain that otherwise starts its links on their lines, is rare; keeping it would need the entry point to model each such move, while laying the part out as formatting lays it out reads nothing beyond what the phase did. A part moves as one piece: one shift for all its lines needs no mapping from the written lines to the formatter's lines. A part whose lines would land left of the line its construct starts on — typically the block body of a lambda written under the statement that holds it — is laid out as formatting lays it out, because keeping it would put the body left of its own statement, which formatting the document then moves again. A line inside a string literal or a comment cannot move without changing it (SHARED-FIX-003), while the lines of a raw string literal all move together, which keeps its value. The raw string literal moves as one piece with every line inside it whose text a move does not change, the lines of an interpolated string in one of its holes included, so each such line has one owner of its column. A content line of a raw string literal that holds only whitespace is text of the literal, not a blank line of the code (SHARED-FIX-007 counts a blank line only outside a string literal), so it moves with the literal and counts where it would start left of the construct's line. The blank lines between two statements or two members are the author's layout, as the blank lines between a node and its neighbours are (SHARED-FIX-006). A join changes where a token stands relative to the part's first token, so a later line laid out from that token cannot keep its column relative to both: it keeps its offset to the token it hangs from, which is the layout the author wrote around that token — an argument stays in line with the argument above it, an operator line keeps its indent under the operand it continues, and a lambda's block stays under its lambda — rather than a shift that would cut it off from that token. This is the part's own rule applied to the piece a join moves: the lines keep their columns relative to each other, relative to the token they hang from.

Example — `FormatNodeInDocumentAsync` in the layout-only mode, with the argument list of `M` as target and its three arguments as parts:

```csharp
class C
{
    void N(int a, int b, int c, int x)
    {
        M(
            1+2,
            a+b
                + c,
            x
            += 1);
    }

    void M(int p, int q, int r)
    {
    }
}
```

```csharp
class C
{
    void N(int a, int b, int c, int x)
    {
        M(1+2,
          a+b
              + c,
          x += 1);
    }

    void M(int p, int q, int r)
    {
    }
}
```

`1+2` keeps its spacing. The second argument moves two columns to the left, and `+ c` moves with it. The line break inside the third argument is joined, and the joined gap gets its space. The list is wrapped because the second argument still spans lines. In the other mode, the result is `M(1 + 2,⏎  a + b⏎  + c,⏎  x += 1);`, with `+ c` under `a`.

Example — the layout-only mode with the argument list of `Q` as target and its two arguments as parts. The lambda is written on one line, so the list stays on one line:

```csharp
using System;

class C
{
    void N()
    {
        Q(
            x => { return x; }, 1);
    }

    void Q(Func<int, int> f, int i)
    {
    }
}
```

```csharp
using System;

class C
{
    void N()
    {
        Q(x => { return x; }, 1);
    }

    void Q(Func<int, int> f, int i)
    {
    }
}
```

In the other mode, the lambda's block is laid out over several lines (FMT-BREAK-002), and the list gets one argument per line (FMT-BREAK-013).

Example — the layout-only mode with the assignment `[1+2] = { … }` as target, and its target `[1+2]` and the elements `1` and `2` as parts:

```csharp
using System.Collections.Generic;

class X
{
    public List<int> this[int i]
    {
        get
        {
            return null;
        }
    }
}

class C
{
    void M()
    {
        var x = new X
                {
                    [1+2] =
                    {
                        1,
                        2
                    }
                };
    }
}
```

```csharp
using System.Collections.Generic;

class X
{
    public List<int> this[int i]
    {
        get
        {
            return null;
        }
    }
}

class C
{
    void M()
    {
        var x = new X
                {
                    [1+2] = {
                                1,
                                2
                            }
                };
    }
}
```

In the other mode, the target becomes `[1 + 2]`, the brace stands two columns further right, and the elements and the closing brace with it.

Example — the layout-only mode with the argument list of `GetOrAdd` as target and its two arguments as parts. The lambda moves five columns to the left, and its brace would start in column 3, left of `return` in column 8, so the lambda is laid out as in the other mode, its code formatted:

```csharp
using System.Collections.Concurrent;

class C
{
    int N(ConcurrentDictionary<string, int> d, string key)
    {
        return d.GetOrAdd(key, k =>
        {
            return  k.Length;
        });
    }
}
```

```csharp
using System.Collections.Concurrent;

class C
{
    int N(ConcurrentDictionary<string, int> d, string key)
    {
        return d.GetOrAdd(key,
                          k =>
                          {
                              return k.Length;
                          });
    }
}
```

Example — the two sides of that boundary, with the argument list of `M` as target and its arguments as parts. The second argument moves three columns to the left. Its second line, `c` in column 11, then starts in column 8, the column of `M`, and the argument keeps its code:

```csharp
class C
{
    void N(int a, int b, int c)
    {
        M(a, b +
           c, 3);
    }

    void M(int x, int y, int z)
    {
    }
}
```

```csharp
class C
{
    void N(int a, int b, int c)
    {
        M(a,
          b +
        c,
          3);
    }

    void M(int x, int y, int z)
    {
    }
}
```

With `c` one column further left, in column 10, it would start in column 7, so the argument is laid out as in the other mode:

```csharp
class C
{
    void N(int a, int b, int c)
    {
        M(a, b +
          c, 3);
    }

    void M(int x, int y, int z)
    {
    }
}
```

```csharp
class C
{
    void N(int a, int b, int c)
    {
        M(a,
          b
          + c,
          3);
    }

    void M(int x, int y, int z)
    {
    }
}
```

Example — the layout-only mode with the argument list of `Outer` as target and its two arguments as parts. The first argument moves nine columns to the right; the join inside it puts `"a"` behind `Inner(`, eleven columns right of where it is written, and `"b"`, written under `"a"`, stays under it in column 27 instead of moving nine columns to column 25:

```csharp
class C
{
    static string Outer(string a, string b) => a + b;

    static string Inner(string a, string b) => a + b;

    static string Use()
    {
        return Outer(
            Inner(
                "a",
                "b"),
            "c");
    }
}
```

```csharp
class C
{
    static string Outer(string a, string b) => a + b;

    static string Inner(string a, string b) => a + b;

    static string Use()
    {
        return Outer(Inner("a",
                           "b"),
                     "c");
    }
}
```

Example — the layout-only mode with the argument list of `Outer` as target and its two arguments as parts. The first argument moves nine columns to the right, and the join puts `"a"` eleven columns to the right. The lambda written under `"a"` moves eleven columns with it, and so do its block and the line inside the block, so the lambda stays under `"a"` and its block under its `(`; `return  1;` keeps its spacing:

```csharp
using System;

class C
{
    static string Outer(string a, Func<int> b) => a;

    static string Inner(string a, Func<int> b) => a;

    static string Use()
    {
        return Outer(
            Inner(
                "a",
                () =>
                {
                    return  1;
                }),
            () => 2);
    }
}
```

```csharp
using System;

class C
{
    static string Outer(string a, Func<int> b) => a;

    static string Inner(string a, Func<int> b) => a;

    static string Use()
    {
        return Outer(Inner("a",
                           () =>
                           {
                               return  1;
                           }),
                     () => 2);
    }
}
```

By the part's shift, the lambda and its block would stand two columns left of `"a"`; in the other mode, the result is the same columns with `return 1;`.

Example — the layout-only mode with the `if` statement as target and the statements of its blocks, its header, and the `else` between its blocks as parts, as the RH5403 fix passes them. The binary-operator rule moves both line breaks of the sum in front of their operators in one pass (FMT-BREAK-017). Each of them moves across its single `+`, so each is a move, although the operand `s.Length` between them holds three tokens (*Joins inside a part*, case 1): the statement keeps its code, both line breaks behind the `+` included, and `return  r;` follows it with no blank line in front of it:

```csharp
class C
{
    int M(bool a, string s, int c)
    {
        if (a) { c++; } else {
            var r = s.Length +
                s.Length +
                c;
            return  r;
        }
        return 0;
    }
}
```

```csharp
class C
{
    int M(bool a, string s, int c)
    {
        if (a)
        {
            c++;
        }
        else
        {
            var r = s.Length +
                s.Length +
                c;
            return  r;
        }
        return 0;
    }
}
```

Example — the layout-only mode with the `if` statement as target and the statements of its blocks, its header, and the `else` between its blocks as parts, as the RH5403 fix passes them. The chain layout moves the line break behind `?.` in front of the `?`, across two tokens (FMT-BREAK-019), so the statement that holds it is laid out as in the other mode; `return  r;` keeps its code, and the blank line in front of it is the blank-line phase's, because the gap is no longer one between two parts:

```csharp
using System.Linq;

class C
{
    object M(bool b, string[] l)
    {
        if (b) { b = !b; } else {
            var r = l
                .Where(x => x != null)
                .FirstOrDefault()?.
                ToString();
            return  r;
        }

        return 0;
    }
}
```

```csharp
using System.Linq;

class C
{
    object M(bool b, string[] l)
    {
        if (b)
        {
            b = !b;
        }
        else
        {
            var r = l.Where(x => x != null)
                     .FirstOrDefault()
                     ?.ToString();

            return  r;
        }

        return 0;
    }
}
```

With `!.` in place of `?.`, under `#nullable enable` and with `string?[] l`, the result is the same, with `!.ToString();` on its own line. With `.` in place of `?.`, the chain layout moves the line break across the single token `.`, so the statement keeps its code, the line break behind the `.` included; the join of `l⏎.Where` (SHARED-CHAIN-003) moves `.Where` behind `l`, and `.FirstOrDefault()`, which hangs from `.Where`, stays under it:

```csharp
using System.Linq;

class C
{
    object M(bool b, string[] l)
    {
        if (b)
        {
            b = !b;
        }
        else
        {
            var r = l.Where(x => x != null)
                     .FirstOrDefault().
                ToString();
            return  r;
        }

        return 0;
    }
}
```

Example — a content line of a raw string literal that holds only whitespace, with the argument list of `M` as target and its two arguments as parts. The second argument moves three columns to the left, from column 13 to column 10. The line between `a` and `b` holds eleven spaces; after the shift it holds eight, so it starts in column 8, the column of `M`, and the argument keeps its code:

```csharp
class C
{
    void N()
    {
        M(1, """
            a
           
            b
            """);
    }

    void M(int i, string s)
    {
    }
}
```

```csharp
class C
{
    void N()
    {
        M(1,
          """
         a
        
         b
         """);
    }

    void M(int i, string s)
    {
    }
}
```

With ten spaces on that line, it would start in column 7, so the argument is laid out as in the other mode, its lines aligned under the opening quotes (FMT-RAW-001); the line between `a` and `b` then holds eight spaces:

```csharp
class C
{
    void N()
    {
        M(1,
          """
          a
        
          b
          """);
    }

    void M(int i, string s)
    {
    }
}
```

With that line empty, it does not count, and the argument keeps its code as with eleven spaces, the line staying empty.

Example — a line in a hole of a non-raw interpolated string that stands in a hole of a raw string literal, with the argument list of `Q.M` as target and its two arguments as parts. The first argument moves ten columns to the right, and every line of the raw string moves with it, `y}z")}}b` included, from column 2 to column 12:

```csharp
class C
{
    static string F(string s) => s;
    void N(int y)
    {
        Q.M(
  $$"""
    a{{F($"x{
  y}z")}}b
    """,
  2);
    }
}

static class Q
{
    public static void M(string s, int i)
    {
    }
}
```

```csharp
class C
{
    static string F(string s) => s;
    void N(int y)
    {
        Q.M($$"""
              a{{F($"x{
            y}z")}}b
              """,
            2);
    }
}

static class Q
{
    public static void M(string s, int i)
    {
    }
}
```

Example — a comment line in column 0 inside a hole of a raw string literal, with the `if` statement as target and the statements of its blocks, its header, and the `else` between its blocks as parts, as the RH5403 fix passes them. The statement `var s = …` moves four columns to the right, and every line of the raw string with it, except `// c`, which keeps column 0:

```csharp
class C
{
    static string F(int s) => "";

    string N(bool b, int y)
    {
        if (b) { b = !b; } else {
        var s = $$"""
            a{{F(
// c
            y)}}b
            """;
        return  s;
        }

        return "";
    }
}
```

```csharp
class C
{
    static string F(int s) => "";

    string N(bool b, int y)
    {
        if (b)
        {
            b = !b;
        }
        else
        {
            var s = $$"""
                a{{F(
// c
                y)}}b
                """;
            return  s;
        }

        return "";
    }
}
```

Example — the layout-only mode with the type declaration as target and its two members as parts, as the RH5404 fix passes them. The target's line starts in column 0. The first member moves six columns to the left, and the lines of its raw string literal, written behind two spaces, would start left of column 0, so the member is laid out as formatting lays it out, and the literal keeps its value:

```csharp
namespace N;

class E { string _s = """
  a
    b
  """; int _y; }
```

```csharp
namespace N;

class E
{
    string _s = """
                a
                  b
                """;
    int _y;
}
```

### FMT-PIPE-037 — The layout-only mode keeps the lines above a part with the part

In the layout-only mode (FMT-PIPE-035), where the caller asks for it, the lines above each part MUST stay with the part: each keeps its text as written, and moves with the part as the part's own later lines move, so that the part and the lines above it keep their columns relative to each other. The lines above a part are the lines in front of the line of the part's first token that start inside that token's leading trivia, where that trivia starts at the start of a line. In particular:

- **Which lines.** The token in front of a part ends its line with its trailing trivia, so the leading trivia of the part's first token starts at the start of the next line and holds the lines between that line and the part's first line: the comment lines, the documentation comments, the directive lines, the blank lines, and the lines of disabled text above the part. Where that leading trivia starts behind code instead — the compiler gives a `///` comment written behind the code in front of the part to the part's first token — the part has no lines above it: that comment, and every line of the trivia behind it, belong to the gap in front of the part, which the phases lay out, as they move such a comment onto a line of its own where it documents the part's declaration (FMT-DOC-001) and leave it behind the code in front where it documents nothing (FMT-DOC-003). The line of the part's first token is the part's first line and no line above it, also where a comment stands in front of the token on that line: such a comment is in the gap in front of the part, which the phases lay out, and the lines above the part move by the part's shift, the number of columns the part's first token moves (FMT-PIPE-035, *The later lines of a part*), not by the columns that comment moves. A comment in front of a token of the target, such as one in front of the closing brace of a type body, is in the gap in front of that token and above no part.
- **Text.** Every line above a part MUST keep its text as written, from its first character that is not whitespace through the end of the last comment, documentation comment, directive, or disabled text on the line: a documentation comment is not rewritten, as FMT-DOC-005, FMT-DOC-008, FMT-DOC-009, FMT-DOC-016, and FMT-DOC-020 rewrite it elsewhere, so `/// <summary>x</summary>` stays on one line, and a comment keeps its text. The whitespace at the end of the line is not kept: it is removed behind a comment as FMT-CLEAN-001 removes it behind a part's own lines, and inside a comment or a documentation comment as FMT-CLEAN-012 removes it, so the spaces behind `/* c */` and those at the end of `// c` on a line above a part both go, and `///` followed by one space becomes `///`. A line of disabled text keeps the whitespace at its end (FMT-PIPE-043). A directive line above a part, other than a `#region` or `#endregion` line, MUST lose the whitespace at its end as FMT-CLEAN-011 removes it, a comment on it included; at the end of a `#region` or `#endregion` line it is not removed (FMT-PIPE-028), nor at the end of a line FMT-PIPE-044 keeps.
- **Columns.** A line above a part MUST keep its column, with the whitespace in front of it as written, where FMT-PIPE-035 (*The later lines of a part*) keeps the column of such a line of a part: a comment line in column 0 and the line of a directive other than `#region` and `#endregion`, as SHARED-FIX-007 (*Moved code*) classifies these lines, a later line of a comment that spans lines, and a line of disabled text; and so MUST a `#region` or `#endregion` line that FMT-PIPE-044 keeps. Every other line above a part that holds text MUST start the part's shift (FMT-PIPE-035, *The later lines of a part*) further right than it is written: a comment line whose first comment starts in another column than column 0, a line of a `///` comment whose marker does not start in column 0, the first line of a comment that spans lines, and a `#region` or `#endregion` line. These are the only rules that decide the column of a line above a part: no rule of the indentation phase that places a comment, a documentation comment, or a directive line applies to it — not FMT-INDENT-006, FMT-INDENT-008, FMT-INDENT-009, or FMT-INDENT-010. These are the columns the indentation phase gives these lines: no step after it moves a line (FMT-PIPE-017).
- **Blank lines.** This requirement does not decide the blank lines above a part: between two parts they stay as written, and in every other gap, such as one between an opening brace or a comma and the part, the phases decide them, as FMT-PIPE-035 (*Blank lines between parts*) states.
- **A line that would land left of the target's line.** Where a line above a part that moves would, by the part's shift, start left of the indentation of the line on which the target's first token stands, as FMT-PIPE-035 (*A part that cannot keep its lines*) measures it, none of the lines above that part MUST stay with it: they belong to the gap in front of the part, which the phases lay out, and the part keeps its own code. A line that keeps its column and a blank line do not count, and a line that would start in exactly that column stays with the part. Where a part itself does not keep its code (FMT-PIPE-035, *A part that cannot keep its lines*, and *Joins inside a part*, case 3), the lines above it do not stay with it either.
- **A `///` comment whose markers do not line up.** Where two lines above a part follow each other, with no other line between them, and each holds a `///` comment, the lines above that part MUST stay with it only when on each of the two lines the `///` marker is the first text on the line and both markers start in the same column. Otherwise none of the lines above that part MUST stay with it: they belong to the gap in front of the part, which the phases lay out, as for a line that would land left of the target's line, and the part keeps its own code. So such a pair hands the lines above its part to the phases where its markers start in different columns — wherever they start, column 0 included, and whichever of the lines stands left of the other — and where a comment, such as `/* a */`, stands in front of the marker on either line, in whichever column the markers start. A `///` line with no `///` line directly above or below it is compared with nothing and stays with the part as *Columns* states, a `/* */` comment in front of its marker included. Two `///` comments with another line between them, such as a `//` comment line or a blank line, are not compared with each other, and the lines of one `///` comment whose markers each start their line, all in one column, stay with the part as *Columns* states.

Where the caller does not ask for it, the lines above a part belong to the gap in front of the part, which the phases lay out (FMT-PIPE-035, *A part's code*).

This requirement decides the lines above every part other than the target's first token, whose leading trivia is the target's and stays as FMT-PIPE-017 states. A part with a line above it that holds text — a comment, a documentation comment, a directive, or disabled text — starts a line in the result, with its first token or with a comment in front of that token: a caller whose layout joins a part onto the line in front of it withholds its fix, or its rule does not report the construct, where a comment or a directive stands in front of that part, so no caller that asks for the lines above its parts has the phases join such a part. A part with only blank lines above it may be joined; this requirement does not decide those lines (*Blank lines*). The whitespace in front of a line above a part holds a tab only inside a comment or disabled text or on a directive line that FMT-PIPE-044 keeps, because every other tab withholds the caller's fix (SHARED-FIX-015, or SHARED-FIX-009 where a conditional directive keeps the tab), one in front of the `///` marker of a line of a documentation comment included, on a later line as on the first. Such a directive line, and a line that starts inside such text, keeps its column, with the whitespace in front of it as written (*Columns*).

Why: A comment, a documentation comment, or a directive on its own lines above a part goes with that part: it describes or controls the code below it, not the construct around it, and the diagnostics of the layout rules are about where the construct's parts and delimiters start, not about those lines. Keeping them as written and moving them with the part applies the rule the part's own lines follow (FMT-PIPE-035), so every line of the piece the author wrote — the lines above and the part — follows one rule, and a comment keeps its place relative to the code it describes. A directive line above a part keeps its column where it would keep it inside the part, and a `#region` or `#endregion` line moves with it, as the lines of moved code do (SHARED-FIX-007, *Moved code*). A `///` comment written behind the code in front of the part is no line above it, because it does not stand above the part: it stands on the line of the code in front, so keeping it with the part would leave it there, while the lines above a part are kept whatever comments they hold, a `/* */` comment in front of a `///` comment on a line included, where no `///` line stands directly above or below that line. A comment in front of the part's first token on the part's first line does not decide the part's shift, because the shift is the part's own, and the lines above the part follow the part. A line above a part that would land left of the line its construct starts on would be moved again by formatting the document; laying out only the lines above that part, instead of the part as well, keeps the part's code, which the diagnostic is not about. The lines of a `///` comment that spans lines are one piece of trivia, which starts at its first marker, and the indentation phase places the markers of its later lines from that start, while the lines above a part move by the part's shift; the two agree only where every marker is the first text on its line and all markers start in one column, and making them agree otherwise would need the entry point to take the phase's placement apart. Lines of one `///` comment whose markers do not line up so are rare, so the lines above such a part are laid out as the phases lay them out, as for a line that would land left, which keeps the part's code. The condition reads the markers on consecutive lines — their columns and whether text stands in front of them —, not the trivia the compiler makes of them. Whitespace that ends a line is no layout the author chose: the layout rules report it, and the cleanup phase removes it behind the part's own lines as behind every other line. The caller decides whether the lines above its parts stay with them, because a rule that judges the column of a comment above an element, such as RH5303 (RH5303-005), reports that comment's line as part of what its fix corrects.

Example — `FormatNodeInDocumentAsync` in the layout-only mode, with the class declaration as target and its members and its header as parts, as the RH5404 fix passes them, the lines above the parts included. The member `int _b;` moves six columns to the left, and `// c`, the documentation comment, and `#region R` move with it; `//  int _old;` keeps column 0, and the `#pragma` line keeps its column:

```csharp
class K { int _a;
            // c
          /// <summary>x</summary>
//  int _old;
          #region R
          #pragma warning disable CS0169
          int _b;
          #endregion
}
```

```csharp
class K
{
    int _a;
      // c
    /// <summary>x</summary>
//  int _old;
    #region R
          #pragma warning disable CS0169
    int _b;

    #endregion
}
```

`#endregion` stands in front of the closing brace, above no part, and is laid out as the phases lay it out, with the blank line in front of it. In the other mode, `// c` and `#region R` start in column 4, the documentation comment spans three lines, and `//  int _old;` and the `#pragma` line move to columns 4 and 0.

Example — the first line of a comment that spans lines moves with the part, four columns to the left, and its later line keeps its column:

```csharp
class K { int _a;
            /* c
               d */
        int _b; }
```

```csharp
class K
{
    int _a;
        /* c
               d */
    int _b;
}
```

Example — a comment in front of the part's first token on the part's first line. `/* d */` is in the gap in front of the part, and the phases lay out its line; `int` moves six columns to the left, from column 18 to column 12, and `// c` moves with it by the same six columns:

```csharp
class K { int _a;
            // c
          /* d */ int _b; }
```

```csharp
class K
{
    int _a;
      // c
    /* d */ int _b;
}
```

Example — the other side: a `///` comment written behind `int _a;` and a comment in front of the closing brace are above no part, and the phases lay them out:

```csharp
class K { int _a; /// <summary>x</summary>
    int _b;
        // c
}
```

```csharp
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;

    // c
}
```

Example — the `///` markers of one documentation comment above `int _b;` start in columns 12, 10, and 14, so the lines above the part are laid out as the phases lay them out; `int _b;` keeps its code:

```csharp
class K { int _a;
            /// <summary>
          /// x
              /// </summary>
          int _b; }
```

```csharp
class K
{
    int _a;
    /// <summary>
    /// x
    /// </summary>
    int _b;
}
```

On the other side of the condition, with the three markers all in column 12, the lines above move with `int _b;` by its shift of six columns to the left and start in column 6, with the `/// x` line alone in column 0 and the other two in column 12, the markers start in different columns and the lines above are again laid out as the phases lay them out, and with `/* a */` in front of the first marker and all three markers in one column, the first marker is not the first text on its line, so the lines above are laid out as the phases lay them out as well.

Example — a line above a part that would land left of the target's line. The declaration of `K` starts on a line indented four columns. `// c` would start in column 2, so the lines above `int _b` are laid out as the phases lay them out, and `int _b = 1+2;` still keeps its code; `// d` starts in column 4, exactly that indentation, and stays as written:

```csharp
namespace N
{
    class K { int _a;
  // c
        int _b = 1+2;
    // d
        int _c = 3+4; }
}
```

```csharp
namespace N
{
    class K
    {
        int _a;
        // c
        int _b = 1+2;
    // d
        int _c = 3+4;
    }
}
```

### FMT-PIPE-038 — The layout-only mode can keep every line break inside a part

In the layout-only mode (FMT-PIPE-035), where the caller asks for it, every line break inside a part MUST stay in the gap it is written in, with the blank lines of that gap: the line-break phase removes no line break from a part, neither by a join nor by a move, so a part keeps all of its lines. In particular:

- **No join.** A line break that FMT-PIPE-035 (*Joins inside a part*) would remove by a join stays: `out⏎var v` keeps its line break, and so does the argument list `P(⏎1, 2)` of a call inside a part.
- **No other mode for a move.** A line break that the phase moves across two or more tokens stays as well, and the part keeps its code: `.FirstOrDefault()?.⏎ToString()` keeps its line break behind `?.`, where FMT-PIPE-035 (*Joins inside a part*, case 3) lays the part out as the other mode lays it out. A line break the phase moves across one token stays, as it does under FMT-PIPE-035.
- **The rest of the mode.** Everything else FMT-PIPE-035 states holds as written: every later line of a part moves by the part's shift, because no token of a part is a joined token and no line hangs from one; and a part one of whose later lines would start left of the indentation of the line on which the target's first token stands is laid out as in the other mode (*A part that cannot keep its lines*). The lines above a part stay with it only where the caller asks for that as well (FMT-PIPE-037).

Where the caller does not ask for it, a part's line breaks are joined and moved as FMT-PIPE-035 states. The RH5110 fix asks for it (RH5110-003); the fixes that lay out a construct around the parts inside it (SHARED-FIX-013) do not.

No caller that asks for it has a construct of the target whose shape a phase decides from the lines of a part (FMT-PIPE-035, *The shape around the parts*): the own tokens of the RH5110 fix's target are those of its constraint clauses, and every list it holds lies inside a part or inside a clause, so this requirement does not decide that case.

Why: FMT-PIPE-035 joins inside a part because its callers' parts are pieces of the construct whose layout the diagnostic is about — the arguments of a list, the statements of a block, the header of a statement —, and a construct of the target wrapped only by a line break that formatting removes anyway is laid out as the one line it becomes. A caller whose parts are the code around what it lays out has no such construct: the RH5110 fix lays out only the constraint clauses of a declaration, and its parts are the whole header in front of them and the whole body behind them, which can hold every member of a type. A join there formats code the diagnostic is not about, arbitrarily far from the clause (SHARED-FIX-006). Keeping every line break needs nothing beyond putting the phase's changes to a part back, as FMT-PIPE-035 does for every other gap of a part; no line break has to be told apart as a join or a move.

Example — `FormatNodeInDocumentAsync` in the layout-only mode, keeping every line break inside a part, with the class declaration as target and the code in front of its `where` clause and the code behind the clause as parts, as the RH5110 fix passes them:

```csharp
using System;

class C<T> :
    IDisposable where T : class
{
    int this[int a,
             int b] => a;

    public void Dispose()
    {
    }
}
```

```csharp
using System;

class C<T> :
    IDisposable
    where T : class
{
    int this[int a,
             int b] => a;

    public void Dispose()
    {
    }
}
```

Without the request, the line break behind the base list's `:` is joined (FMT-BREAK-042), and so is the line break inside the indexer's parameter list (FMT-BREAK-058): the result holds `class C<T> : IDisposable` and `int this[int a, int b] => a;`.

### FMT-PIPE-019 — After the preparation phase, no phase sees or writes a tab in whitespace or a foreign line ending

The preparation phase MUST replace the tabs in the whitespace of the code, between directive tokens, and in the text of a `#region` or `#endregion` (FMT-TAB-001, FMT-TAB-002) and rewrite every line break FMT-EOL covers to the detected line ending (FMT-PIPE-007, FMT-EOL-001, FMT-EOL-002, FMT-EOL-003, FMT-EOL-005, FMT-EOL-006), and a later phase MUST NOT write a tab into that whitespace or text or another line ending into those line breaks. So every phase after the preparation phase receives and returns:

- the whitespace of the code and between directive tokens without a tab, so it counts every character of it as one column, and the text of a `#region` or `#endregion` without a tab;
- every end-of-line trivia, the line break that ends a directive, every line break inside a comment, and, where FMT-PIPE-043 lets it be normalized, every line break inside disabled text as the detected line ending, also where the phase writes a new one.

The whitespace inside the text of a documentation comment, of a comment, or of a literal, and inside disabled text, and the text of any other directive, keep their tabs (FMT-TAB-002, FMT-TAB-003) and are outside this requirement. The whitespace in front of the `///` of every line of a `///` comment is whitespace of the code (FMT-TAB-001), so no later phase receives a tab there. The line breaks inside a literal (FMT-EOL-004) and inside disabled text that FMT-PIPE-043 keeps as written keep their characters and are outside this requirement too, and so is the whole line of a directive that FMT-PIPE-044 keeps, its tabs and its line break included.

Why: All layout is computed in spaces and on lines. A tab that survives into a later phase has a width that each phase has to agree on, and a phase that counts it differently from the phase that finally replaces it places a token where the next pass moves it (FMT-PIPE-004). A line break of another kind is a line to the tree but can fuse with a line break a phase writes next to it — a lone `\r` followed by a written `\n` is one line break in the text where the tree holds two — so a phase that numbers lines through the text works on wrong lines. Normalizing both first leaves every later phase one form to rely on, and a phase that writes another form is a defect a check of that phase's output finds, not a difference a final pass repairs.

Example — not shown as an input block because the input contains tabs: in

```csharp
class C
{
    void M()
    {
        Call(1,
             2);
    }
}
```

when the indentation of every line is written with tabs, the output of the TabReplacement sub-phase holds four spaces for each of those tabs, every later phase receives that text without a tab, and the result is the block above.

Example — in a file whose line breaks are `\n`, wrapping the statement below in braces (FMT-STRUCT) writes the line break behind the opening brace as `\n` (FMT-STRUCT-026), and the line break behind the comment, which the author wrote, is `\n` as well, so the output of every phase holds only `\n`:

```csharp
class C
{
    void M(bool a)
    {
        if (a)
            // leading
            Foo();
    }
}
```

```csharp
class C
{
    void M(bool a)
    {
        if (a)
        {
            // leading
            Foo();
        }
    }
}
```

Under `\r\n` line endings, the output of every phase holds only `\r\n`.

### FMT-PIPE-020 — The layout does not depend on the input's line endings

`FormatDocumentAsync` and `FormatSyntaxTree` MUST give a file the same output as they give its copy in which every line break that FMT-EOL rewrites (FMT-EOL-001, FMT-EOL-002, FMT-EOL-003, FMT-EOL-005, FMT-EOL-006) is already the line ending the formatter detects for the file (FMT-PIPE-007). This covers every line terminator FMT-EOL-001 lists, mixed in any proportion. The copy keeps the line breaks inside literals, inside disabled text that FMT-PIPE-043 keeps as written, and at the end of the directive lines FMT-PIPE-044 keeps, as the file has them. This requirement does not cover the node-level entry points, which keep the document around their target as it stands (FMT-PIPE-010).

Why: A line ending is a property of the file, not of its code. A file saved with other line breaks than its author's usual ones must not get another layout, and a layout that depends on them is changed again by the next pass, once the first pass has written the detected line ending (FMT-PIPE-004).

Example — the class below saved with a lone `\r` after every line (`␍` marks a lone `\r`; the file holds no other line break, and the block's own line breaks are only for display):

```csharp
class C␍
{␍
    #region A␍
    int a;␍
    #endregion␍
␍
    #region B␍
    int b;␍
    #endregion␍
}␍
```

FMT-PIPE-007 detects `\n` for it, and the result is the result of the same class saved with `\n`, with every line break `\n`:

```csharp
class C
{
    #region A

    int a;

    #endregion // A

    #region B

    int b;

    #endregion // B
}
```

The same holds when every line break is U+0085, U+2028, or U+2029 (not shown as blocks because the characters are invisible), and for a file whose line breaks mix `\r\n`, `\n`, and lone `\r`.

### FMT-PIPE-021 — Every phase returns a tree its text parses back to

Every phase, each sub-phase of the preparation phase included, MUST return a tree whose text, parsed again with the parse options of the syntax tree the formatter was given — its language version and its preprocessor symbols, as they stand, not as FMT-PIPE-008 resolves them — gives the same tree:

- the same nodes in the same structure, and the same tokens with the same kinds, texts, and values at the same places — a token's value is what the parser gives its text, such as the string a raw-string text token stands for;
- no token the parser has to add or skip, so no syntax error;
- every comment, documentation comment, preprocessor directive, and disabled-text span as trivia of the same token, on the same side of it — leading or trailing.

Whitespace and line breaks need only stand at the same places: the parser may give a line break or whitespace to the other of the two tokens around it, and may join two neighbouring runs of whitespace into one. The one exception is two `///` comments that stand directly below each other because a phase removed what the source had between them, a blank line or a token such as the `;` behind a type's `}`, or because the reorder of using directives put them there and the first does not start its line, so that FMT-USING-010 neither joins nor separates them: the tree MUST keep them as two comments, each laid out by its own line (FMT-DOC-003, FMT-DOC-014), although the parser reads the text as one. Two `///` comments that the reorder of using directives joins (FMT-USING-010) are no such case.

This requirement covers the tree that `FormatDocumentAsync` and `FormatSyntaxTree` pass through the phases; it does not cover the node that `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` pass through them.

Why: Every phase after the one that wrote a tree, the documentation phase, which reads the text, and the trace, which prints the text and parses it again between passes, have to see the program the tree is. A tree whose text is another program — two tokens that read as one, or a token inside a comment — is formatted correctly only as long as a later phase happens to repair it, and a token pair that no spacing rule covers is never repaired (FMT-SPACE-002). Ownership of a comment decides what the phases do with it: a comment that trails a token stays at the end of that token's line (FMT-BREAK-001), while a comment that leads one starts its own line; a tree whose comment the parser gives to another token is formatted one way in memory and another way once its text is read. Which token holds a line break or whitespace decides nothing a phase relies on, and the line-break phase writes a line break in front of the token it moves, where the parser gives it to the token before (FMT-BREAK-001, FMT-BREAK-029). Such two `///` comments are left as two, because the second is laid out by its own line: joined to a comment behind a brace or another comment, it would count as a later line of that comment and keep its written column instead of the one of the block. The text is parsed with the options the tree came with: with only the language version, a project symbol such as `DEBUG` would be missing, and the code under `#if DEBUG` would read back as disabled text.

Example — in the class below, the structural-transform phase converts `Get` and braces both `if` bodies (FMT-STRUCT-001, FMT-STRUCT-004):

```csharp
class C
{
    int Get() => 42;

    void M(bool a)
    {
        if (a)
            Foo(); // trailing
        else
            Bar();
    }
}
```

The phase's output MUST NOT read `int Get(){return42;}`, where `return42` parses as one identifier, and MUST NOT put the inserted `}` directly behind `// trailing`, where it is part of the comment. It reads `int Get() {return 42;}`, with the author's space behind `)` kept (FMT-CLEAN-010), and a line break stands between `// trailing` and the inserted `}` (FMT-STRUCT-026).

Example — the same tree where the parser gives the whitespace and the line break to the other token: the line-break phase moves the `{` of `if (a) {` onto its own line by writing the line break in front of `{`, behind the space that ends `if (a) `; parsed again, the space and the line break are both trivia of `)`. The tree is the same. A tree in which `// leading` stands behind an inserted `{` on the brace's line, as leading trivia of the statement after it, is not the same: parsed again, the comment trails the brace.

Example — a token's value: in `var s = $"""`, followed by the lines `a {Call(1,`, `2)} b`, and `""";`, each starting in column 0, the closing quotes strip no indentation, and the text token in front of the hole stands for `a `. When the indentation phase moves the literal's lines under its opening quotes, every line gains the same indentation, the closing line included, and the moved text token still stands for `a `, as its new text does when it is parsed again; a token that kept its new text, indentation included, as its value would not be the same token.

### FMT-PIPE-034 — No phase adds elastic trivia

Every phase, each sub-phase of the preparation phase included, MUST NOT add elastic trivia — the trivia Roslyn marks as elastic: the zero-width markers it gives a token built without explicit trivia, and whitespace or a line break built as elastic. Elastic trivia stands in a phase's output only where the phase keeps trivia its input carries that is already elastic. This holds for everything the phase builds: a token it creates, such as an inserted brace, a token a list builder creates on its own, such as the comma between two elements of a separated list built from the elements alone, a token it rebuilds with new text, a node or trivia it creates, and a token inside a directive or a documentation comment it rewrites. It holds for every entry point.

For every input this repository's callers pass to `FormatDocumentAsync` and `FormatSyntaxTree` (`sdd/policy.md`, *Supported inputs*), the tree these entry points pass through the phases is parsed from text and carries no elastic trivia, so no phase output of these two entry points carries any for such an input, on any token, also on a token inside a directive or a documentation comment. A node that `FormatNode`, `FormatNodeInDocumentAsync`, or `FormatNodeInDocumentWithContextAsync` receives may already carry elastic trivia, such as a node a code fix built through `SyntaxFactory`; this requirement decides only that the phases add none to it, not whether they keep or drop the elastic trivia the node brings along.

Why: An elastic marker is whitespace to the spacing phase but no character of the text, so a tree that carries one is spaced differently from its own text wherever no spacing rule decides the gap (FMT-SPACE-002): the spacing phase collapses the marker as whitespace and writes a space the text does not hold. That is the difference between a phase's tree and its text that FMT-PIPE-021 rules out, and that its comparison, which does not compare whitespace, cannot see. Every phase after the one that wrote a tree, the documentation phase, which reads the text, and the trace, which prints the text and parses it again, have to see the same program and the same layout. FMT-STRUCT-026 states the rule for the tokens the structural transforms create; this requirement states it for every phase. Whether an elastic marker changes the output depends on whether a spacing rule happens to cover its gap, so a phase that adds one gives correct output only by luck.

Example — the line-break phase merges the two `param:` lists of a setter in an accessor list on the declaration's line (FMT-BREAK-032):

```csharp
class C
{
    int P { get; [param: A] [param: B] set; }
}
```

The comma the merge writes between `A` and `B`, and every other token and trivia the phase builds, carries no elastic trivia, and neither does any phase output after it. The output is unchanged: the spacing phase writes the space behind each comma (FMT-SPACE-008).

```csharp
class C
{
    int P { get; [param: A, B] set; }
}
```

The attribute-list code fixes merge lists with the same shared merge without running a phase (SHARED-ATTR-018); a merge a code fix writes is no phase output, and this requirement does not decide its trivia.

### FMT-PIPE-022 — Every phase keeps the annotations it does not own

Every phase MUST return each annotation that its input carries on a node or a token of the code on that node or token, for every one its output still holds — also where the phase changes the token's text, the trivia around it, or the node's children, or moves it into a node the phase creates. This holds for the start token, the content tokens, and the closing token of a multi-line raw string literal that the indentation phase moves (FMT-RAW-001), and for every node and token inside its holes. A node or token the phase removes takes its annotations with it, and one the phase creates carries none of the input's, also where it replaces a removed token of the same kind, such as the `;` of a converted expression body. This requirement covers the nodes and tokens of the code only: trivia, and the nodes and tokens inside structured trivia — documentation comments and directives — are outside it. The annotations a phase adds itself are outside it too, and so is a node or token the phase writes more than once, such as the modifiers each field of a split declaration repeats (FMT-STRUCT-021).

Why: A caller marks the nodes it needs to find again with annotations, and the node-level entry points take nodes of the code as targets. `FormatNodeInDocumentWithContextAsync` finds its target in the phases' output through an annotation on the target's first token (FMT-PIPE-018), and a code fix may carry annotations of its own through the formatter. A phase that rebuilds an element instead of editing it drops them: the caller then finds nothing, or a node in another place, and an entry point that cannot find its target cannot format it.

Example — an annotation on the token `Call` inside the interpolation hole of the literal below stays on that token after the indentation phase moves the literal's content lines, its hole line, and its closing line under the opening quotes, and so does an annotation on the text token that holds the content `a `:

```csharp
class C
{
    void M()
    {
        var s = $"""
            a {Call(1,
            2)} b
            """;
    }
}
```

```csharp
class C
{
    void M()
    {
        var s = $"""
                 a {Call(1,
                         2)} b
                 """;
    }
}
```

### FMT-PIPE-023 — Node-level entry points format a detached root

`FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST give the pipeline a root without a parent — the node, the target, or the copy of the context that marks the target, without the members FMT-PIPE-039 leaves out — as the root of a tree of its own. A phase MUST NOT read a token, a trivia, a node, or the text of the document outside that root, neither through the root's ancestors or its neighbouring tokens nor through the text of the tree the root came from; what a phase needs from there MUST come from the facts FMT-PIPE-024 lists. So the output of a node-level entry point MUST NOT depend on whether a phase changes the root before another phase reads it: a target that holds a tab in its whitespace, which the preparation phase replaces (FMT-PIPE-019), MUST get the output the same target with spaces gets.

Why: A root that is still part of its document has two answers to every read across its boundary: the document's neighbour while no phase has changed the root, and none once a phase has returned a changed copy. Which answer a phase gets would depend on whether an earlier phase changed something, such as a tab the preparation phase replaces (FMT-PIPE-019), and the same code would be formatted in two ways. A detached root gives one answer, and the facts say what the document holds.

Example — `FormatNode` on the statement `Call(1, 2);`:

```csharp
class C
{
    void M()
    {
        var a = 1;

        Call(1, 2);
    }
}
```

returns `        Call(1, 2);`, without a line break in front of it, and returns the same when the statement holds a tab after the comma instead of the space. `FormatNodeInDocumentAsync` with the same statement as target keeps the blank line above it in both cases, as it writes the target's leading trivia back as it stands (FMT-PIPE-018), and returns the document as it is, the tab replaced by one space.

Example — `FormatNodeInDocumentAsync` with the `if` of the `else if` as target keeps `// note` behind its condition, with and without a tab in the target's condition:

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
        }
        else if (y) // note
        {
        }
    }
}
```

```csharp
class C
{
    void M(bool x, bool y)
    {
        if (x)
        {
        }
        else if (y) // note
        {
        }
    }
}
```

The braces stand under the `else`, which starts the line of the `if`: the indentation phase lays out the lines of the `if` of an `else if` that it places by the depth from the start of that line (FMT-PIPE-036).

### FMT-PIPE-024 — Node-level input facts are plain values

The node-level entry points MUST give the phases the facts in the table below about the document around their root, and no other, besides the line ending (FMT-PIPE-007), the language version (FMT-PIPE-008), and the transforms and rewrites they skip (FMT-PIPE-011, FMT-PIPE-028). Every fact MUST be a plain value — a kind, a flag, a number, the kind and text of a trivia, or an annotation that marks a token of the root — and MUST NOT hold a node, a token, or a trivia of the document.

| Fact | Value | `FormatNode` | `FormatNodeInDocumentAsync` | `FormatNodeInDocumentWithContextAsync` |
|---|---|---|---|---|
| Depth | The number of levels of the root, as FMT-PIPE-012 states it for a root without an explicit `indentLevel` | the node, or its `indentLevel` | the target | the context |
| First-token column | The column of the root's first token in the document (FMT-PIPE-017), or none when the root is the document's root | none | the target | the context |
| Line-start column | The column, in the document, of the first token or comment on the line on which the root's first token stands, counted as FMT-PIPE-017 counts the column of the first token; it equals the first-token column when the root starts its line | none | the target | the context |
| Depth anchor | The column from which the lines the indentation phase places by the depth are laid out instead of the first-token column, or none: the line-start column when the root is the `if` statement of an `else` clause whose `else` keyword stands on the line on which the root's first token stands (FMT-PIPE-036), and the column of the first label on that line when the root is the statement of a labeled statement whose label's colon stands on that line (FMT-PIPE-041) | none | the target | none |
| Target position | For the target of a context: the column of the target's first token in the document as FMT-PIPE-017 counts it, and the target marked in the root by an annotation on its first token (FMT-PIPE-022) | none | none | the target |
| Documentation boundary | Whether the root is something other than a compilation unit; when it is, one line break in front of a single-line documentation comment that leads the root is kept while the root's leading blank lines are removed | yes | yes | yes |
| Chain continuation | Whether the root's parent continues the root's member-access chain (SHARED-CHAIN-001), so that the root is not the outermost node of its chain | none | the target | none |
| One-line property | Whether the root is an accessor or an accessor list of a property, indexer, or event declaration that stands on one line apart from its attribute lists; it counts only while the root itself holds no line break, in its text or its leading trivia | none | the target | the context |
| List element | Whether the root is, or lies inside, an element of an argument, attribute-argument, parameter, type-parameter, function-pointer-parameter, tuple, attribute, or type-argument list, where the root's first token does not stand inside a construct, nested in that element, that lays out its own lines: behind the opening delimiter of one of the constructs SHARED-COMMENT-006 names, up to its closing one, or in the clauses of a query behind its first `from` clause. A construct between the root and the element whose delimiters stand behind the root, such as a switch expression whose switched-on expression holds the root, does not deny the fact, and neither does the root's own construct | none | the target | the context |
| Joined construct | Whether the root is, or lies inside, the header of a `for` statement or a tuple, whose line breaks FMT-BREAK-099 or FMT-BREAK-100 joins, with no block, no initializer FMT-BREAK-021 always lays out over several lines, and no switch expression between the root and that header or tuple | none | the target | the context |
| `for` header | Whether the joined construct is a `for` header: whether the root is, or lies inside, the header of a `for` statement, with none of the braces the joined-construct fact names between the two; a tuple between them makes no difference | none | the target | the context |
| Index or array size | Whether the root stands directly in an index or an array size, as FMT-BREAK-101 defines it for an operator | none | the target | the context |
| Interpolated string | Whether the root lies, at any depth, inside an interpolated string; no construct between the two denies the fact, a lambda's block among them | none | the target | the context |
| Element-access arguments | Whether the root is a bracketed argument list that holds an index, as FMT-BREAK-014 defines it | none | the target | the context |
| Case-label pattern | Whether a `case` label introduces the root as its pattern, directly or through `and`, `or`, and `not` patterns | none | the target | the context |
| Assigned collection initializer | Whether the root is a collection initializer on the right of an assignment | none | the target | the context |
| Followed by disabled text | Whether disabled text lies, in the document, in the leading trivia of the token behind the root's last token, the end-of-file token included | none | the target | the context |
| Followed by an `#if` | Whether an `#if` stands, in the document, between the root's last token and the next token, the end-of-file token included (FMT-STRUCT-003). An `#if` nested in a later branch of a group that starts in front of the root's last token does not count | none | the target | the context |
| String opening in disabled text | Whether some disabled text of the document, wherever it stands, holds the opening of a string that can span lines, as FMT-PIPE-043 defines it | none | the document | the document |

The facts about the construct the root stands in — from the one-line property to the assigned collection initializer in the table — MUST be decided for a context exactly as for a target: a context can itself stand inside a `for` header, a tuple, or a list element, as the member-access chain around an assignment behind a `?.` and the parameter list of a lambda do, which the RH5111 fix passes. Two rows hold none for a context because no caller passes one they would describe: a context never continues the chain around it, since the RH5111 fix passes the outermost node of the chain, and the depth anchor is excluded as FMT-PIPE-036 and FMT-PIPE-041 state.

These decisions MUST read the facts instead of the neighbour or the ancestor they would read if the root were part of the document:

- the blank-line phase decides the root's leading blank lines from the documentation boundary, as if no token stood in front of the root;
- the documentation phase decides a documentation comment that leads the root as one that no code stands in front of;
- the rule of SHARED-CHAIN-001 that only the outermost node of a chain is laid out as a chain decides, for every node of the root, whether that node is the outermost node of its chain; where the rule would read whether the root's parent continues the root's chain, it reads the chain-continuation fact instead. No caller passes `FormatNodeInDocumentAsync` an assignment that is the part of a conditional access behind its `?`, the one root for which the rule would read further above the root, so this requirement does not decide that case. The line-break phase lays out, and the indentation phase aligns, a chain only at the node the rule names;
- the line-break phase, from the other construct facts, keeps the attribute lists of an accessor of a one-line property on the property's line while the root holds no line break, joins the interior wraps of a root inside a list element, the line break in front of the opening brace of a one-line array initializer among them (FMT-BREAK-015, FMT-BREAK-046) — for a line inside the root, the constructs inside the root and the root itself decide by their delimiters, as in the document —, joins the line breaks of a root inside a `for` header or a tuple (FMT-BREAK-099, FMT-BREAK-100), breaks a construct of a root inside a `for` header that cannot stand on one line, apart from the operators directly in an index or an array size (FMT-BREAK-099, FMT-BREAK-101), writes and removes no line break between two clauses of a query in a root inside an interpolated string, apart from the joins of a `for` header or a tuple (FMT-BREAK-106), may join the root's list when it holds an index (FMT-BREAK-014), keeps the opening brace of a recursive pattern and the opening parenthesis of a parenthesized pattern a `case` label introduces on the label's line, and keeps the opening brace of an assigned collection initializer on the assignment's line;
- the structural phase decides whether disabled text behind an empty type keeps its braces (FMT-STRUCT-018) from the followed-by-disabled-text fact, where the next token that stays behind the type's closing brace lies behind the root's last token, as it does when the root is the empty type itself;
- the structural phase decides whether an `#if` directly behind a body that ends in an `if` without `else`, or in a `try`, keeps the body without braces (FMT-STRUCT-003) from the followed-by-an-`#if` fact, where the body's last token is the root's last token. It does not read the followed-by-disabled-text fact for this: that fact counts a later branch of a group that starts in front of the body, which FMT-STRUCT-003 does not count, and misses an `#if` whose code the build compiles, which FMT-STRUCT-003 counts;
- the indentation phase lays out the root from the depth and the first-token column — the lines it places by the depth from the depth-anchor column instead, when that fact gives one (FMT-PIPE-036, FMT-PIPE-041) —, measures a continuation line whose construct starts on the root's first line from the line-start column (FMT-INDENT-034), lays out the lines of the target the target position marks as if that target's first token stood in that fact's column, and aligns the comments that lead the root as if no token stood in front of the root. The indentation phase alone reads the column of the target position: where the earlier phases leave the target's first token in the root, and what they write in front of it or in its leading trivia there, is not written back and decides no column of the result (FMT-PIPE-017, FMT-PIPE-018);
- the horizontal-spacing phase takes the first token the entry point writes back from the target position's mark, or, where the root is the target, from the presence of the first-token column. It leaves every gap in front of that token as written (FMT-PIPE-017) and puts no missing space next to a comment into that token's leading trivia (FMT-PIPE-010);
- the preparation phase, the cleanup phase, and, for the lines of a part and above it, the indentation phase leave the line of an inactive directive in the root as written (FMT-PIPE-044) when the string-opening fact holds or when disabled text inside the root holds such an opening. `FormatNode` gives no such fact, so for it the root alone decides.

No fact describes the code in front of the root beyond the column at which its line begins, the string-opening fact, which holds for the document as a whole and does not say where the opening stands, and the depth anchor, which holds the column of that line's start for the `if` of an `else if` whose `else` keyword stands on that line, and the column of the first label on that line for the statement of a labeled statement whose label's colon stands on it: the node-in-document entry points write back the target's leading trivia as it stands in the document (FMT-PIPE-018), so what the phases decide for the root's leading trivia is not written back, and the caller of `FormatNode` decides what stands in front of the node (FMT-PIPE-012). The line-start column is a document fact, not a column a phase would give that line: the node-in-document entry points keep everything in front of the root as written, so that line begins where the document has it. The statement in front of a root that starts with a `while (…) ;` is no fact either, so for the `;` of that `while`, FMT-STRUCT-003 counts only the directives that stand in the root, those in front of its first token included.

What follows the root's last token MUST be decided as at the end of a file, apart from the followed-by-disabled-text fact, the followed-by-an-`#if` fact, and the string-opening fact: the node-in-document entry points write back the target's trailing trivia from the document (FMT-PIPE-010), and the caller of `FormatNode` decides what follows the node. Code of another build is the one exception, for three reasons: another build configuration can read a semicolon in the disabled text behind the root behind an empty type at the end of the root, and converting that type would give that build a second one (FMT-STRUCT-018); another build configuration can hold an `else`, a `catch`, or a `finally` behind an `#if` that follows the root, as the continuation of the statement a body at the end of the root ends in, and a closing brace in front of it would cut it off (FMT-STRUCT-003); and an opening in any disabled text of the document decides whether the lines of inactive directives in the root stay as written (FMT-PIPE-044). `FormatNode` gets none of these facts, so for it the root is followed by nothing, as at the end of a file.

Why: A fact that holds a node or trivia of the document carries positions in a tree the root no longer belongs to, and a rule that forbids reading them cannot be enforced. The values in the table are what the phases use: where the root stands and where its first line begins, whether the root is the `if` of an `else if` on its `else`'s line or a statement on its label's line, and, for the construct the root stands in, the one answer each line-break decision takes from the root's ancestors. The string-opening fact is the one answer that comes from the whole document: a string can open in front of the root and run over a directive line inside it, and a phase that sees only the root would change that line. A decision that got no fact would decide as if the root were a construct of its own: a target inside an argument would get its interior wraps kept rather than joined. The same holds for a context: its target is laid out as a part of it, so a context in a `for` header that got no fact would keep the wraps inside the target that formatting the document joins. A directive in the statement in front of the root would decide the braces of a `while (…) ;` at its start, but no code fix passes such a root, and a case no caller reaches is not supported (`sdd/policy.md`, *Supported inputs*). Any other fact about the code in front of the root would decide nothing that reaches the result: the node-in-document entry points have the indentation phase lay out the target's other lines from the column the written-back trivia leaves its first token in (FMT-PIPE-017), and the caller of `FormatNode` decides what stands around the node (FMT-PIPE-012).

Example — `FormatNodeInDocumentAsync` with the statement `Call(1,  2);` as target, behind `var a = 1;` without a blank line: the target's leading trivia is written back as it stands, so no blank line is inserted, where document-level formatting inserts one (FMT-BLANK-001):

```csharp
class C
{
    void M()
    {
        var a = 1;
        Call(1,  2);
    }
}
```

```csharp
class C
{
    void M()
    {
        var a = 1;
        Call(1, 2);
    }
}
```

`FormatNode` with the same statement returns `        Call(1, 2);`: its caller decides what stands in front of the node.

Example — `FormatNodeInDocumentWithContextAsync` with the assignment `.Value = Sum(…)` as target and the conditional access `module?.Value = Sum(…)` around it as context: the context lies inside the header of a `for` statement, so every line break in the target is joined (FMT-BREAK-099), as formatting the document joins it. In the second statement no construct of the table stands around the context, so the line break between the arguments stays:

```csharp
class Module
{
    public int Value;
}

class C
{
    void M(Module module, int limit)
    {
        for (var index = 0; index < limit; module?.Value
                                               = Sum(index,
                                                     limit))
        {
        }

        module?.Value
            = Sum(1,
                  limit);
    }

    int Sum(int first, int second)
    {
        return first + second;
    }
}
```

```csharp
class Module
{
    public int Value;
}

class C
{
    void M(Module module, int limit)
    {
        for (var index = 0; index < limit; module?.Value = Sum(index, limit))
        {
        }

        module?.Value = Sum(1,
                            limit);
    }

    int Sum(int first, int second)
    {
        return first + second;
    }
}
```

Example — `FormatNodeInDocumentAsync` with each switch expression as target, one after the other: the first and the second are elements of an argument list, so the line breaks in front of `switch` and behind `checked` are joined, as formatting the document joins them, and the arms and braces, which stand behind the root's own opening delimiter, are placed as in the document. The third stands inside the braces of an anonymous object, so the line break in front of its `switch` stays:

```csharp
class C
{
    void M(object o)
    {
        Use(o
            switch {
                _ => 1 });
        Use(checked
            ((int)o) switch {
                _ => 1 });
        Use(1, new { A = o
            switch {
                _ => 1 } });
    }

    void Use(params object[] values)
    {
    }
}
```

```csharp
class C
{
    void M(object o)
    {
        Use(o switch
            {
                _ => 1
            });
        Use(checked((int)o) switch
            {
                _ => 1
            });
        Use(1, new { A = o
            switch
                         {
                             _ => 1
                         } });
    }

    void Use(params object[] values)
    {
    }
}
```

Example — `FormatNodeInDocumentAsync` with the `&&` chain of `a` and then that of `c` as target, as the RH5302 fix passes them: the first lies inside an interpolated string, so the clauses of its query stay on their line (FMT-BREAK-106); the second does not, so each clause starts its own line (FMT-BREAK-104):

```csharp
using System.Linq;

class C
{
    void M(int[] xs, bool b)
    {
        var a = $"{(from x in xs where x > 0 select x).Any() && b &&
            xs.Any()} items";
        var c = (from x in xs where x > 0 select x).Any() && b &&
            xs.Any();
    }
}
```

```csharp
using System.Linq;

class C
{
    void M(int[] xs, bool b)
    {
        var a = $"{(from x in xs where x > 0 select x).Any() && b
                   && xs.Any()} items";
        var c = (from x in xs
                 where x > 0
                 select x).Any() && b
                && xs.Any();
    }
}
```

### FMT-PIPE-025 — No phase decides a line break or a blank line from a later phase's

A phase MUST NOT decide whether two tokens with text stand on one line, or where a blank line stands, from the line positions or the blank lines that a phase after it gives the output, neither by predicting them with a copy of that phase's rule nor by adjusting for its result. Two phases MAY base their decisions on one shared statement of a condition read from the syntax each of them receives — such as which pairs of statements a blank-line requirement separates; that is one rule in one place, not a prediction.

Whether two tokens with text stand on one line is decided by the phases up to and including the switch-brace phase, before the blank-line phase (FMT-PIPE-001). The blank-line phase adds and removes only blank lines, between lines those phases have already broken, so it decides each blank line on the lines the output keeps. The phases after it MUST NOT change whether two tokens with text stand on one line and MUST NOT add or remove a blank line between them. The line breaks the wrap by width adds behind a complete run of the phases are the one exception: the phases then run again on the wrapped document, so each of them again decides on the lines the output keeps (FMT-PIPE-042). The line breaks the cleanup phase removes in front of the end-of-file token and at the end of a node-level root (FMT-CLEAN-005, FMT-CLEAN-007, FMT-CLEAN-008) are outside this requirement: the end-of-file token has no text, and nothing stands behind a root's last token.

Why: A phase that predicts a later phase's line breaks or blank lines makes one decision in two places, as FMT-PIPE-001 states for columns, and every difference between the prediction and the later phase is output that the next run changes again (FMT-PIPE-004). With the blank-line phase in front of the line-break phase, a blank line that depends on where a line breaks had to be decided before the line broke: the blank-line phase wrote the line break that ends a statement's or a section's line itself, a decision FMT-BREAK-006 and FMT-BREAK-033 give the line-break phase, and the switch-brace phase, which inserts its blocks after both layout phases, had to carry blank lines that the blank-line phase had decided before the blocks existed. A shared statement of a condition is not such a prediction: both phases read the same rule from the syntax in front of them, so they cannot disagree.

Example — sections on one line get their own lines from the line-break phase and the blank line behind `break` from the blank-line phase, in one run:

```csharp
class C
{
    void M(int x)
    {
        switch (x) { case 1: break; case 2: break; }
    }
}
```

```csharp
class C
{
    void M(int x)
    {
        switch (x)
        {
            case 1:
                break;

            case 2:
                break;
        }
    }
}
```

### FMT-PIPE-026 — Whether a comment starts its line is final after the line-break phase

A phase after `LineBreakPhase` MUST NOT change whether a comment starts its line (SHARED-BLANK-002): it MUST NOT move a comment that shares a line with code onto a line of its own, and MUST NOT move a comment that starts its line behind code.

Why: Whether a comment starts its line decides the blank line in front of it (FMT-BLANK-011, FMT-BLANK-018) and the column it is indented to (FMT-INDENT). The blank-line phase decides that blank line once, on the lines it finds; a comment that a later phase moved onto a line of its own would get its blank line only in the next run (FMT-PIPE-004). A documentation comment written behind code that documents a declaration is moved by the documentation phase (FMT-DOC-001), before the line-break phase; any other stays behind that code (FMT-DOC-003).

Example — the comment behind the condition stays behind it (FMT-BREAK-036), and the output is stable in one run:

```csharp
class C
{
    void M(bool a, bool b)
    {
        while (b)
        {
            if (a) // why
            {
                A();
            }
        }
    }
}
```

is kept unchanged.

### FMT-PIPE-027 — No phase changes the formatter's output

Every phase, each sub-phase of the preparation phase included, MUST leave the output of `FormatDocumentAsync` and `FormatSyntaxTree` unchanged when it runs alone on it: the output's text, parsed with the parse options of the syntax tree the formatter was given and formatted with the line ending FMT-PIPE-007 detects in it, gives a tree that the phase MUST return with the same text.

- **Output of a run that formatted.** The requirement covers the output of an input the formatter formats. An input with a syntax error, or one left alone because of a generated-code marker in its file header, is returned unchanged (FMT-PIPE-005, FMT-PIPE-006), and so is an input the formatter refuses as unsupported (FMT-UNSUP-001); its output is not formatted output, and the requirement does not cover it. `class C{void M(){int x=1;}}` is formatted, and no phase changes its output; `class C{void M(){int x=1}}` comes out unchanged, and the requirement says nothing about a phase run alone on it.
- **Document and tree entry points.** The requirement covers `FormatDocumentAsync` and `FormatSyntaxTree`. It does not cover the output of `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync`: their phases receive a detached root and the facts of FMT-PIPE-024, not a parsed text. A method that a code fix formats with `FormatNodeInDocumentAsync` is covered once the document that holds it is formatted with `FormatDocumentAsync`.
- **An `orderby` clause and a `for` header that are too long.** The line breaks between the orderings of a clause that is one ordering per line only because of its length (FMT-BREAK-088), and those the wrap by width writes in a `for` header, behind a `;` and inside a part (FMT-BREAK-099), are the two exceptions: the line-break phase run alone knows no length and joins them (FMT-BREAK-075, FMT-BREAK-099). Every other line break the wrap by width writes is covered.
- **Text, not tree.** The phase's output is compared with the formatter's output as text. A phase that returns the same text with a run of whitespace or a line break given to the other of the two tokens around it (FMT-PIPE-021) changes nothing.

Why: FMT-PIPE-004 compares the text of two whole passes. Two phases that undo each other in every pass — one removes a blank line and a later one writes it back, one strips the indentation of a line and a later one restores it — give the same text in every pass and meet FMT-PIPE-004, although the formatter's own rules disagree about that output: the two phases own one decision, which FMT-PIPE-001 and FMT-PIPE-025 rule out, and an analyzer code fix that applies the rule of one of them writes the output the other one reverts. Running every phase alone on the output finds such a pair, because the phase that undoes the change is not there to repair it. The node-level entry points run the same phases as the document entry points; a phase run alone on their output text would receive neither their root nor their facts, so it would check another input than the one they format.

Example — the blank line above the comment that leads `using System.Linq;` is kept by the using phase (FMT-USING-010) and asked for by the blank-line phase (FMT-BLANK-011), so neither phase changes this output when it runs alone on it:

```csharp
using System;

// About Linq
using System.Linq;

class C;
```

Example — the line-break phase keeps `2);` on a line of its own, and the indentation phase keeps it in the column of the first argument (FMT-INDENT-012), so neither phase changes this output when it runs alone on it:

```csharp
class C
{
    void M()
    {
        Call(1,
             2);
    }
}
```

### FMT-PIPE-028 — Node-level entry points apply no region requirement

`FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST NOT apply any of the region phase's requirements (FMT-REGION) to the code they format — not the form of a `#region` line, not the comment or the space behind an `#endregion`, and not the whitespace at the end of a region directive line. Only `FormatDocumentAsync` and `FormatSyntaxTree` apply them. This requirement exempts region directives from the region phase and from nothing else: the preparation phase runs for these entry points as for every entry point (FMT-PIPE-019), and what it does to a directive, it does to a region directive at node level too. A region directive that FMT-PIPE-044 keeps stays as written at node level as well.

Why: These entry points serve code fixes, and a code fix changes only the code its diagnostic is about (SHARED-FIX-006). A region's name, its line form, and its `#endregion` comment are what the region rules and whole-document formatting decide; a fix for an unrelated diagnostic that rewrote them would hand the user a second edit nobody asked for, also to a user who does not use the region rules. The preparation phase is not part of the region requirements: it runs before every phase for every entry point, so that no later phase sees what it removes (FMT-PIPE-019), and the node-level entry points share it as a whole.

Example — `FormatNodeInDocumentAsync` with the class `C` as target:

```csharp
class C
{
    #region    fields

    int P { get { return 1; } }

    #endregion
}
```

```csharp
class C
{
    #region    fields

    int P
    {
        get
        {
            return 1;
        }
    }

    #endregion
}
```

Example — not shown as an input block because the input contains tabs: `FormatNodeInDocumentAsync` with the class `C` as target, in a class that holds `#region`, a tab, `bar`, the property `int P { get { return 1; } }`, and `#endregion`, a tab, `// Stale`, lays out the property as in the example above and applies no region requirement: `#region` keeps the whitespace in front of `bar`, and the `#endregion` keeps its stale comment. The preparation phase still runs, so the tab behind each keyword becomes four spaces (FMT-TAB-002):

```csharp
class C
{
    #region    bar

    int P
    {
        get
        {
            return 1;
        }
    }

    #endregion    // Stale
}
```

`FormatDocumentAsync` with the same input writes `#region bar` and `#endregion // bar`, as the region phase decides.

### FMT-PIPE-029 — The context entry point writes back every field the split makes of its target

When the target of `FormatNodeInDocumentWithContextAsync` is a field declaration that the structural phase splits in the context (FMT-STRUCT-021), the entry point MUST write back, in place of the target, every field the split makes of it, in source order, and nothing else of the context (FMT-PIPE-010). The first of these fields stands in for the target in FMT-PIPE-017 and FMT-PIPE-018: it keeps the target's leading trivia as it stands in the document, and its first token keeps the line and the column the target's first token has there. The last keeps the target's trailing trivia (FMT-PIPE-010), apart from the whitespace in front of another member behind it (below). Every other line of the fields — the lines of the later fields, and the line breaks and blank lines between two of the fields — is written as the phases lay out the context, and ends in the column FMT-PIPE-017 gives the target's other lines: a later field's first line, which the indentation phase places by the depth, stands where the context's depth places a member. A tab in front of the target's first token counts as one column (FMT-PIPE-017), and a later field's indentation is written as the phases write it, in spaces.

The fields MUST NOT share a line with another member of the context, as SHARED-FIX-007 requires of a member a fix changes:

- When another member stands in front of the target on the target's first line, the first field MUST start the next line instead of keeping the target's line and column: the whitespace between that member and the target MUST be replaced by a line break and the indentation the phases lay out there, so the first field's line — the target's leading trivia and then its first token — starts where the context's depth places a member.
- When another member stands behind the target on the target's last line, that member MUST start the next line: the whitespace between the last field and that member MUST be replaced by a line break and the indentation the phases lay out there, and the member keeps everything else as it stands, its leading trivia included.
- What stands in such a gap stays with the token whose trivia it is. A comment in the trailing trivia of the token in front of the gap — the last token of the other member in front, or of the target — stays where it stands, behind that token, and only the whitespace behind the comment is replaced. A documentation comment behind the target is leading trivia of the token behind the gap and goes with its member onto the next line: it starts the other member's line. A documentation comment in front of the target, also one written behind the code of the member in front, is a documentation comment of the target (SHARED-DOC-004), and the split refuses a documented declaration (FMT-STRUCT-030), so no target this requirement covers has one.
- The gap gets exactly one line break and no blank line, also where document-level formatting writes a blank line there (SHARED-FIX-006). No whitespace is left at the end of a line.
- Whether another member stands on the target's first or last line is a result of the phases, read from the context as they lay it out; the entry point does not decide it again from the gap in the document (FMT-PIPE-001). It is a question only where nothing in the gap starts a line in the document: no line break in the gap separates the token in front of it — the last token of the other member in front, or of the target — from the token behind it — the target's first token, or the first token of the member behind the target. The line breaks that count are those SHARED-BLANK-008 counts: an end-of-line, and the line break that ends a `///` comment or a directive. Neither the target nor the member behind it stands on the closing line of a comment that spans several lines, behind its `*/`, when the context holds both: the formatter refuses such a context (FMT-UNSUP-026). Where something in the gap starts a line — the first token behind the gap, or a comment or documentation comment in front of it — the target's leading trivia and the trivia behind the target stay as they stand (FMT-PIPE-018, FMT-PIPE-010), also where the token behind the gap does not start its line, such as `private` in `_y;⏎    /** q */ private int _q;`. Where the question arises, the first field, or the member behind the target, starts the next line exactly when, in the context as the phases lay it out, its first token or a documentation comment in its leading trivia starts a line, and keeps its place when neither does. Two phases start such a line: the documentation-comment phase starts the line of a documentation comment written behind code that documents the member behind it (FMT-DOC-001), and the line-break phase starts a member's line where the gap holds no line break (FMT-BREAK-007). So a gap whose comments each start and end on one line, such as `_p; /* c */ private int _x, _y;`, puts both on one line; a gap that holds a documentation comment puts the member it documents on the next line. The first field keeps its place where the gap the phases lay out holds a line break that the gap in the document does not, and an ordinary comment stands between that line break and the field: the structural phase removes the `;` behind the closing brace of a type in front of the target (FMT-STRUCT-031), so a line break in front of that `;` comes to stand in the gap, the line-break phase has no line to start there, and the comment, not the field, starts the line. With no comment behind the `;` and the line break directly in front of the field, the field starts its line in that layout, and so starts the next line in the document. See the examples below.

A target behind or in front of a token that is not a member, such as the `{` or the `}` of its type, keeps its line.

This requirement decides the input the RH7101 code fix passes (`sdd/policy.md`, *Supported inputs*): a field declaration with more than one declarator that the split does not refuse (FMT-STRUCT-030), as target, and the class, struct, record, interface, or union declaration whose member it is, as context, where the formatter does not refuse the input FMT-PIPE-039 gives the phases (FMT-UNSUP-002). The phases receive the context without the members FMT-PIPE-039 leaves out; a combined field declaration among the members that reach them, or in a type nested in one of them, is split in the root like the target and is not written back.

Why: The RH7101 fix replaces one declaration by several, a change the structural phase makes only to a member of a type, so the fix needs the type as context. Writing back the split fields, and only them, leaves every other member of the type as it stands and keeps the blank lines and comments above the declaration (SHARED-FIX-006), while the phases lay out the fields the fix creates as document-level formatting lays them out (SHARED-FIX-007). The blank lines between two of the fields are inside the code the fix changes, not between it and a neighbour, so they are the phases' decision. A later field is a line the context's depth places, like any line of a target that the indentation phase places by the depth (FMT-PIPE-017). A member that would share its line with another member after the fix is the one place where the fix changes what stands around the declaration, because SHARED-FIX-007 gives each member a fix changes a line of its own and has the other member start on the next line. A comment in that gap stays with the code it was written behind, and a documentation comment goes with the member it documents, as document-level formatting places both: the target's leading trivia is written back as it stands (FMT-PIPE-018), and the other member's leading trivia is code the fix does not change (SHARED-FIX-006). The gap gets no blank line, because the blank lines between the changed code and its neighbours are not the fix's to change (SHARED-FIX-006). Whether another member shares the target's line is decided by the phases, by more than one of them: the documentation-comment phase moves a documentation comment that is written behind code and documents a member, and that member with it, before the line-break phase decides whether a gap needs a line break (FMT-DOC-001, FMT-BREAK-007). The entry point reads that decision from the context the phases have laid out instead of predicting it from the gap in the document by a rule of its own (FMT-PIPE-001): a prediction restates one phase's rule and misses what an earlier phase changed, so it would move a member document-level formatting leaves, or leave one it moves. Read from the phases' result, the fix moves exactly the members document-level formatting moves. Where something in the gap already starts a line in the document, the entry point keeps the gap's trivia as it stands (FMT-PIPE-010, FMT-PIPE-018), even where document-level formatting moves a documentation comment in it: what starts that line does not share a line with the member, and the trivia is code the fix does not change (SHARED-FIX-006). A documentation comment that starts its line counts like the token behind it, because the phases start the line of that comment, not of the token: asking the question there would write a second line break into a gap that already has one.

Example — `FormatNodeInDocumentWithContextAsync` with the field `_x, _y` as target and the class as context; the comment in front of the declaration stays on the first field, and the other field of the class and the field of `D` stay as they are:

```csharp
class C
{
    // The coordinates
    private int _x, _y;
    private int _a, _b;

    class D
    {
        private int _c, _d;
    }
}
```

```csharp
class C
{
    // The coordinates
    private int _x;
    private int _y;
    private int _a, _b;

    class D
    {
        private int _c, _d;
    }
}
```

Example — the target off its member column: the first field keeps the target's column, and the later field stands where the class's depth places a member:

```csharp
class C
{
      private int _x, _y;
}
```

```csharp
class C
{
      private int _x;
    private int _y;
}
```

Example — the target behind another member on its line: the first field starts the next line:

```csharp
class C
{
    private int _p; private int _x, _y;
}
```

```csharp
class C
{
    private int _p;
    private int _x;
    private int _y;
}
```

Example — a member behind the target on its line, and a comment in each gap: `/* c */` stays behind `_p;` and `/* d */` behind `_y;`, and each field and `_q` start a line of their own:

```csharp
class C
{
    private int _p; /* c */ private int _x, _y; /* d */ private int _q;
}
```

```csharp
class C
{
    private int _p; /* c */
    private int _x;
    private int _y; /* d */
    private int _q;
}
```

Example — a first field that keeps its place: the phases remove the `;` of `D`, and `/* d */` starts the line in their layout, so the field stays behind the `;` in the document. Its first token keeps its column, and the attribute's second argument stays aligned with the first (FMT-PIPE-017):

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ; /* d */ [System.Obsolete("a",
                               false)]
    private int _x, _y;
}
```

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ; /* d */ [System.Obsolete("a",
                               false)]
    private int _x;
    [System.Obsolete("a",
                     false)]
    private int _y;
}
```

Example — the other side: without `/* d */`, the field starts its line in the phases' layout, so it starts the next line:

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ; [System.Obsolete("a",
                       false)]
    private int _x, _y;
}
```

```csharp
class C
{
    class D
    {
        int a;
    } // c
    ;
    [System.Obsolete("a",
                     false)]
    private int _x;
    [System.Obsolete("a",
                     false)]
    private int _y;
}
```

Example — a comment that spans lines in a gap, with code behind its `*/`: the member that shares a line with the target reaches the phases with it (FMT-PIPE-039), so the context holds the shape, and the entry point returns the document unchanged and reports it as unsupported (FMT-UNSUP-026):

```csharp
class C
{
    private int _p; /* a
       b */ private int _x, _y; /** c
       d */ private int _q;
}
```

Example — a documentation comment behind the target: it goes with the member behind it, and no blank line is written above it, where document-level formatting writes one:

```csharp
class C
{
    private int _x, _y; /** Q. */ private int _q;
}
```

```csharp
class C
{
    private int _x;
    private int _y;
    /** Q. */ private int _q;
}
```

Example — the other side of the condition: `_q`'s first token already starts its line in the document, so the documentation comment stays where it stands, although document-level formatting moves it onto a line of its own; a `///` comment behind `_y;` stays the same way:

```csharp
class C
{
    private int _x, _y; /** c
       d */
    private int _q;
}
```

```csharp
class C
{
    private int _x;
    private int _y; /** c
       d */
    private int _q;
}
```

Example — a documentation comment that starts its line in front of the member behind the target, with that member behind it on that line: the gap holds a line break, so the question does not arise, and `/** q */ private int _q;` stays as it stands:

```csharp
class C
{
    private int _x, _y;
    /** q */ private int _q;
}
```

```csharp
class C
{
    private int _x;
    private int _y;
    /** q */ private int _q;
}
```

Example — a target on two lines with a member behind its last line: the member starts the next line:

```csharp
class C
{
    private int _x,
                _y; private int _q;
}
```

```csharp
class C
{
    private int _x;
    private int _y;
    private int _q;
}
```

Example — a tab in front of the target (shown as `→`): the first field keeps the tab, and the later field stands at the member column, indented with spaces:

```csharp
class C
{
→private int _x, _y;
}
```

```csharp
class C
{
→private int _x;
    private int _y;
}
```

### FMT-PIPE-039 — A split target's context reaches the phases without the members off the target's lines

When the target of `FormatNodeInDocumentWithContextAsync` is a field declaration that the structural phase splits in the context (FMT-PIPE-029), the entry point MUST give the phases the context without every member of the type other than the target and the members that share a line with the target. A member shares a line with the target when it stands directly in front of or directly behind the target and nothing in the gap between the two starts a line in the document, as FMT-PIPE-029 counts the line breaks of that gap. A member left out is left out whole, with its leading and trailing trivia. The type's own tokens — its attribute lists, its modifiers, its keyword, its name, its type parameter list, its parameter list, its base list, its constraint clauses, its braces, and a `;` behind them — reach the phases together with the target.

The precheck runs on that input (FMT-UNSUP-002), so:

- a shape the formatter refuses in a member left out, also in a type nested in it, MUST NOT refuse the input;
- a shape the formatter refuses in the target, in a member that shares a line with it, or among the type's own tokens refuses the input as before (FMT-UNSUP-001);
- leaving out a member MUST NOT make the input hold the shape of FMT-UNSUP-026. Where a member left out stands in the document between a delimited comment that reaches the phases and spans several lines and the next token with text that reaches them, that token does not stand on the comment's closing line in the input: a line break stands between the two there. This holds whether the document's line break behind the `*/` belonged to the member left out, or the member's own code stands behind the `*/`. Where no member left out stands between the two, the input holds there what the document holds, and code behind the `*/` refuses it.

The facts of FMT-PIPE-024 are still those of the context as it stands in the document, and FMT-PIPE-029 writes the fields back as it states, so the fields written back are the same whatever the members left out hold.

Why: Of the context, FMT-PIPE-029 writes back only the fields the split makes of the target. Their layout is decided from the target, the facts about the context's place in the document (FMT-PIPE-017, FMT-PIPE-024), and, where another member shares the target's line, from the phases' layout of that member and of the gap (FMT-PIPE-029); a member on a line of its own decides none of it. Formatting such a member anyway made a shape the formatter refuses anywhere in the type refuse the split of every combined field of the type, although the shape has nothing to do with the field, and the maintainer wants the RH7101 fix not to depend on the rest of the type. Leaving the member out, rather than letting the phases see a shape they no longer guard against, keeps the precheck's contract: it runs on exactly what the phases receive, and no phase receives a refused shape (FMT-UNSUP-001, FMT-UNSUP-002). A member that shares a line stays, because whether it, or the first field, starts the next line is the phases' decision, read from their layout of it, which FMT-PIPE-029 does not predict. The type's own tokens stay, because the structural phase splits only a member of a type (FMT-STRUCT-021), and standing in for them with tokens the document does not hold would be a type the formatter makes up; a refused shape among them, next to a combined field, is rare. A comment behind the type's `{` is one of the type's own, but the line break behind it can belong to a member left out; without that line break, the next token kept would stand behind the `*/`, and the entry point would refuse a shape that the document does not hold between the two, because of a member that has nothing to do with the field.

Example — `FormatNodeInDocumentWithContextAsync` with the field `_a, _b` as target and the class as context: the comment behind the `+` in `M` is a shape the formatter refuses (FMT-UNSUP-011), but `M` stands on lines of its own and is left out, so the input is not refused, and the fields are written back as they are for a class whose `M` holds no comment:

```csharp
class C
{
    private int _a, _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

```csharp
class C
{
    private int _a;
    private int _b;

    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

Example — a conditional group that holds the target and ends in front of a member left out: the `#endif` stands in the leading trivia of `int`, which does not reach the phases, and the fields are written back with the target's leading trivia, `#if !RELEASE` included (FMT-PIPE-018):

```csharp
class C
{
#if !RELEASE
    private int _a, _b;
#endif
    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

```csharp
class C
{
#if !RELEASE
    private int _a;
    private int _b;
#endif
    int M(int x)
    {
        return x + /* c */ 1;
    }
}
```

Example — the other side: in

```csharp
class C
{
    private int _p = 1 + /* c */ 2; private int _x, _y;
}
```

`_p` shares the line of the target `_x, _y` and reaches the phases, so the input is refused for the comment behind the `+` (FMT-UNSUP-011), and the document is returned unchanged. With `_p` on a line of its own, it is left out, and the fields are written back:

```csharp
class C
{
    private int _p = 1 + /* c */ 2;
    private int _x, _y;
}
```

```csharp
class C
{
    private int _p = 1 + /* c */ 2;
    private int _x;
    private int _y;
}
```

Example — the type's own tokens: in

```csharp
class /* c */ C
{
    private int _a, _b;
}
```

the comment behind the keyword `class` is refused (FMT-UNSUP-017), the class's keyword and name reach the phases with the target, and the document is returned unchanged.

Example — a line break that belongs to a member left out: the line break behind `/** e */` is in the leading trivia of `_a`, which is left out with it, while `/* p` … `q */` stays with the `{`. The target `_b, _c` does not stand behind the `*/` in the document, so the input is not refused, and the fields are written back:

```csharp
class C
{ /* p
     q */ /** e */
    private int _a;
    private int _b, _c;
}
```

```csharp
class C
{ /* p
     q */ /** e */
    private int _a;
    private int _b;
    private int _c;
}
```

Example — the code of a member left out behind the `*/`: the document holds the shape of FMT-UNSUP-026, and document-level formatting refuses it, but the code there is that of `_a`, which is left out, so the input is not refused, and the fields are written back:

```csharp
class C
{ /* p
     q */ private int _a;
    private int _b, _c;
}
```

```csharp
class C
{ /* p
     q */ private int _a;
    private int _b;
    private int _c;
}
```

Example — the other side: in

```csharp
class C
{ /* p
     q */ private int _b, _c;
}
```

no member left out stands between the comment and the target, whose code stands behind the `*/` in the document as well, so the input is refused (FMT-UNSUP-026), and the document is returned unchanged.

### FMT-PIPE-030 — The using entry point organizes one scope's using block

`OrganizeUsingDirectivesInDocumentAsync` MUST rewrite the using block of the scope it is given — a compilation unit, a namespace, or a file-scoped namespace of the document — as the using-directive phase rewrites it (FMT-USING), with the document's line ending (FMT-PIPE-007) and language version (FMT-PIPE-008), and MUST change nothing else of the document: not the directives of a namespace nested in the scope, not the code after the block, and not the text of a comment in the block, whose whitespace at the end of a line stays because no cleanup phase runs (FMT-CLEAN-012). The one exception is the whitespace behind the token in front of the block, which the line break of FMT-USING-013 replaces, with the blank line that requirement keeps. A documentation comment that trails the block's last directive and documents nothing belongs to the block, although the parser gives it to the token behind the block (FMT-USING-006). It MUST run no other phase, so the phase's output is the block's final layout, the scope's indentation in front of a directive that the phase moves onto a line of its own included (FMT-USING-003, SHARED-USING-010). The phase MUST read the scope where it stands in the document, not a copy of it as a root of its own (FMT-PIPE-023 does not apply to this entry point): the indentation SHARED-USING-010 takes is that of the document line on which the block's first directive starts, also when the scope does not start that line; FMT-USING-011 states the exception where FMT-USING-013 writes its line break. It checks neither syntax errors (FMT-PIPE-005) nor the generated-code marker (FMT-PIPE-006).

This requirement decides the input the RH7201–RH7207 code fixes pass (`sdd/policy.md`, *Supported inputs*): the scope of the reported directive, whose block holds at least two directives and may be reordered (SHARED-USING-009) and holds no line break other than the document's line ending (SHARED-USING-012).

Why: The seven fixes produce the block the phase produces (RH7201-004), and their result must be what FMT-USING specifies, so the phase's output is theirs; formatting the block through every phase would insert a blank line above a comment that leads a directive where the author wrote none, which FMT-USING-010 keeps as written under SHARED-FIX-006. A using block is a list, not a node, so no node-level entry point can take it as its target. An entry point of its own names the path from the fixes into the formatter (FMT-PIPE-009), so a change to the phase is seen as a change to the fixes. The parser gives the whitespace behind the token in front of the block to that token; no phase behind this one would remove it from the end of the line (FMT-CLEAN-010).

Example — `OrganizeUsingDirectivesInDocumentAsync` with the namespace as scope, as the RH7203 fix passes it; `using System;`, which shared the line of `System.Linq`, comes first, each directive stands on a line of its own at the scope's indentation, and the class is not formatted:

```csharp
namespace N
{
    using System.Linq; using System;

    class C{ }
}
```

```csharp
namespace N
{
    using System;
    using System.Linq;

    class C{ }
}
```

Example — the same with the namespace `B` as scope, which does not start its line: the first directive starts a line without indentation, so `using System.Linq;`, moved onto a line of its own, gets none, and the code behind the block stays on its line:

```csharp
namespace A { namespace B { using System.Linq; using System; class C { } } }
```

```csharp
namespace A { namespace B { using System;
using System.Linq; class C { } } }
```

### FMT-PIPE-031 — The formatter answers whether it splits a field declaration

`SplitsFieldDeclaration` MUST return whether the structural phase splits the field declaration it is given: true exactly when the declaration has more than one declarator, is a member of a class, struct, record, interface, or union declaration (FMT-STRUCT-021), has no disabled text in its leading trivia (FMT-STRUCT-022), and has no documentation comment (FMT-STRUCT-030). Whether the formatter refuses the declaration, or the type around it, as unsupported is not part of the answer: `FindUnsupportedSyntax` answers that (FMT-UNSUP-007).

This requirement decides the input the RH7101 code fix passes (`sdd/policy.md`, *Supported inputs*): the field declaration of a diagnostic.

Why: The RH7101 fix splits a declaration only through formatting it (FMT-PIPE-029), so it must not be offered where formatting does not split it (SHARED-FIX-005); RH7101-006 is the case where formatting does not split a declaration the rule reports. The split states its own applicability once; the fix asks the formatter instead of keeping a copy of the split's conditions, which could drift apart from them. A declaration with a comment that FMT-UNSUP-004 refuses, or with a directive or disabled text that FMT-UNSUP-010 refuses, never reaches the split, because the precheck refuses every input that holds it; a condition for it here would put a guard for a refused shape back into the phase, and would state a second time what SHARED-FIX-010 already decides for the fix through the type it formats. Disabled text in the declaration's leading trivia is no refused shape: the split itself keeps such a declaration whole, so the answer carries that condition.

Example — in

```csharp
class C
{
    private int _a, _b;
    private int _c,
#if DEBUG
                _d,
#endif
                _e;
}
```

the method returns true for `_a, _b` and for `_c, _d, _e`; `FindUnsupportedSyntax` returns the directive `#if DEBUG` of `_c, _d, _e` for that declaration and for the class (FMT-UNSUP-010), and null for `_a, _b`.

Example — in a build that does not define `DEBUG`, in

```csharp
class C
{
    #region Fields

    private int _a, _b;

    #endregion // Fields

#if DEBUG
    [System.Obsolete]
#endif
    private int _c, _d;
}
```

the method returns true for `_a, _b`, whose leading trivia holds only a directive, and false for `_c, _d`, whose leading trivia holds disabled text (FMT-STRUCT-022); `FindUnsupportedSyntax` returns null for both declarations and for the class.

Example — in

```csharp
class C
{
    /// <summary>
    /// The coordinates
    /// </summary>
    public int X, Y;

    // The sizes
    public int Width, Height;

    private /* c */ int _first, _second;

    private int _g = /* c */ 1, _h;
}
```

the method returns false for `X, Y`, and true for `Width, Height`, for `_first, _second`, and for `_g, _h`; `FindUnsupportedSyntax` returns the comment `/* c */` of `_first, _second` for that declaration and for the class.

### FMT-PIPE-032 — The documentation entry point lays out one documentation element

`FormatDocumentationElementInDocumentAsync` is given a document and one XML element of a single-line (`///`) documentation comment in that document. It MUST replace the element's text, from the start of its start tag through the end of its end tag, with the text the documentation-comment phase gives that element when it formats the comment: a summary spans at least three lines (FMT-DOC-008), content that starts on the line on which the start tag ends and continues below it is moved off that line or collapsed onto it (FMT-DOC-009), an end tag behind the last content line starts a line of its own (FMT-DOC-016), an inline element nested in it and every element inside a `<code>` element keep their line breaks (FMT-DOC-017, FMT-DOC-018), the moved lines take the indentation of the start tag's line (FMT-DOC-019), an element nested in it that starts directly behind another one starts a line of its own when one of the two spans lines (FMT-DOC-020), an element already in a canonical shape is left as it is (FMT-DOC-010), a summary without content gets one bare `///` line (FMT-DOC-008), and the content is kept, with the nested elements that need it rebuilt in the same run and without whitespace at the end of the element's lines (FMT-DOC-011).

In one point the text MUST differ from the phase's: where a line takes the indentation of the line on which the element's own start tag begins (FMT-DOC-019, FMT-DOC-020), that line is read as it is written, not as the phase would lay it out. The two differ where the phase would put an end tag at the start of that line or start a new line in front of the element.

The entry point MUST change nothing outside the element: the text in front of its start tag and behind its end tag on their lines, whitespace at the end of the end tag's line included, the `///` separator in front of the start tag, the comment's other lines and elements, the declaration's other documentation comments and the blank lines between them, the documented code, and the rest of the document stay as they are written, also where the formatter would lay them out differently. It MUST run no other phase and no other requirement of the documentation-comment phase on the document: it does not move the comment (FMT-DOC-001), does not start a new line in front of the element or of the one behind it (FMT-DOC-020), does not normalize the separator of a line outside the element (FMT-DOC-005), and decides no line's column (FMT-INDENT), so its output is the element's final text in that document.

The element MUST be laid out where it stands in the document, not as a copy in a root of its own (FMT-PIPE-023 does not apply to this entry point):

- Each line the element's new text has after its first line MUST start with the spaces and tabs that stand in front of the `///` on the line of the element's start tag, followed by `///` and what the phase writes behind it (FMT-DOC-011, FMT-DOC-019). A byte order mark or other text in front of that `///` is not repeated.
- Each line break in the element's new text MUST be the document's line ending (FMT-PIPE-007).

It checks neither syntax errors (FMT-PIPE-005) nor the generated-code marker (FMT-PIPE-006), refuses no input as unsupported (FMT-UNSUP-002), and returns the document, not a formatting result object.

This requirement decides the input the RH8305, RH8307, and RH8310 code fixes pass (`sdd/policy.md`, *Supported inputs*): an element the rule reports, at the top level of the comment or nested inside another element, closed by its own end tag, in a `///` documentation comment of a declaration that starts its own line and that FMT-DOC-013 does not leave as written, in a document without syntax errors. An element of a comment written behind code (FMT-DOC-003), of a comment that holds an element without an end tag of its own (FMT-DOC-013), or of a delimited comment (FMT-DOC-012), and an element without an end tag of its own, are not passed, and this requirement does not decide them.

Why: The RH8305, RH8307, and RH8310 fixes must give the reported element the formatter's layout and change nothing else (SHARED-FIX-006, SHARED-FIX-007). Every node-level entry point formats a node and everything in it, and keeps the leading trivia of a root child as written (FMT-PIPE-010), so none of them lays out one element of a comment, while a code fix may not call the phase that does (FMT-PIPE-009). An entry point of its own names the path from the fixes into the formatter, and leaves the element's layout, the column of its added lines included, to the formatter alone instead of to a copy of that decision in the fixes, so a change to the phase is seen as a change to the fixes. Taking the column of the element's own line keeps the element's lines together where the author indented the comment's lines differently, without deciding the column of any line the fix does not rewrite. An element the entry point has laid out is in a canonical shape, so formatting the document later leaves its text as it is (FMT-DOC-010) and only the indentation phase may move its lines with the rest of the comment. The entry point leaves everything in front of the element where it stands, so the element's lines fit the line it stands on; reading that line as the phase would lay it out would mean predicting the layout of other elements, for lines the entry point does not write.

Example — `FormatDocumentationElementInDocumentAsync` with the `<remarks>` element as the element, as the RH8307 fix passes it; the summary, which the phase would also lay out, the `///Text` line, and the class stay as written:

```csharp
/// <summary>Total</summary>
/// <remarks>Sum
/// more</remarks>
///Text
public class C { int A(int a) => a; }
```

```csharp
/// <summary>Total</summary>
/// <remarks>
/// Sum
/// more
/// </remarks>
///Text
public class C { int A(int a) => a; }
```

Example — the same with the `<summary>` element of a member, as the RH8305 fix passes it; the lines the element gains start with the spaces in front of the `///` of its own line, and the comment's other line keeps its column:

```csharp
class C
{
        /// <summary>Runs</summary>
    /// <remarks>Remarks</remarks>
    void M()
    {
    }
}
```

```csharp
class C
{
        /// <summary>
        /// Runs
        /// </summary>
    /// <remarks>Remarks</remarks>
    void M()
    {
    }
}
```

Example — the same with a `<summary>` element that is indented behind the `///`, as the RH8305 fix passes it; its first line and its end tag take that indentation (FMT-DOC-019), and its second line keeps its own:

```csharp
class C
{
    ///   <summary>Runs
    /// now</summary>
    ///<remarks>Remarks</remarks>
    void M()
    {
    }
}
```

```csharp
class C
{
    ///   <summary>
    ///   Runs
    /// now
    ///   </summary>
    ///<remarks>Remarks</remarks>
    void M()
    {
    }
}
```

Example — the same with the `<remarks>` element of a comment, as the RH8307 fix passes it; the nested `<para>` elements each get a line of their own, while the `<remarks>` element stays behind the summary's end tag and `<example>` behind its own, although the phase starts a new line in front of both (FMT-DOC-020):

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary><remarks><para>First
    /// line</para><para>Second</para></remarks><example>E</example>
    void M()
    {
    }
}
```

```csharp
class C
{
    /// <summary>
    /// Runs
    /// </summary><remarks>
    /// <para>
    /// First
    /// line
    /// </para>
    /// <para>Second</para>
    /// </remarks><example>E</example>
    void M()
    {
    }
}
```

Example — the same with the `<para>` element nested in a `<remarks>` element, as the RH8310 fix passes it; the text beside the start tag of the `<remarks>` element, which the phase would move, and the `<note>` element behind the `<para>` element stay as written:

```csharp
class C
{
    /// <remarks>Text
    /// <para>First
    /// line</para><note>Note</note>
    /// </remarks>
    int A;
}
```

```csharp
class C
{
    /// <remarks>Text
    /// <para>
    /// First
    /// line
    /// </para><note>Note</note>
    /// </remarks>
    int A;
}
```

Example — the same with the `<example>` element, which starts behind an end tag that the phase would move; its lines take the indentation of the line as written:

```csharp
class C
{
    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><example>Third line.
    ///   Fourth line.</example>
    int A;
}
```

```csharp
class C
{
    ///   <remarks>
    ///       First line.
    ///       Second line.</remarks><example>
    ///       Third line.
    ///   Fourth line.
    ///       </example>
    int A;
}
```

### FMT-PIPE-040 — The formatting entry points take a maximum line length

`FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST accept a maximum line length, a whole number of 1 or more, from their caller, and MUST use 150, the default of SHARED-LIMIT-003, when the caller passes none. The formatting context of the run (`FormattingContext`), from which every phase reads what the caller passed, and every copy of it that the run makes, such as the one that carries the parts of the layout-only mode (FMT-PIPE-035), MUST carry the value.

- **Whole documents.** `FormatDocumentAsync` and `FormatSyntaxTree` MUST wrap a line longer than the value as FMT-BREAK-077 states. An input they return unchanged (FMT-PIPE-005, FMT-PIPE-006, FMT-PIPE-033, FMT-UNSUP-001) is not wrapped either.
- **Nodes.** With the value 2147483647, the one every code fix passes (SHARED-FIX-014), `FormatNode`, `FormatNodeInDocumentAsync`, and `FormatNodeInDocumentWithContextAsync` MUST NOT wrap a line because of its length. No caller passes them another value, and what a smaller one gives is not decided (`sdd/policy.md`, *Supported inputs*).

Why: The longest line is a project's choice, so the caller passes it, and the formatter reads no configuration itself (FMT-PIPE-009). The CLI takes the value from `reihitsu.json` or its option (CLI-025, CLI-026), and the code fixes pass the largest length, so that they never wrap. A host without a configuration file, such as the Playground, passes none and gets the default.

Example — this input:

```csharp
class C
{
    void M()
    {
        var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
    }

    int Compute(int first, int second, int third, int fourth, int fifth) => first;
}
```

formatted with the maximum line length 81 or 150, or without one, keeps the call's line of 81 characters:

```csharp
class C
{
    void M()
    {
        var result = Compute(first: 1, second: 2, third: 3, fourth: 4, fifth: 5);
    }

    int Compute(int first, int second, int third, int fourth, int fifth)
    {
        return first;
    }
}
```

With the maximum line length 80, the call is wrapped:

```csharp
class C
{
    void M()
    {
        var result = Compute(first: 1,
                             second: 2,
                             third: 3,
                             fourth: 4,
                             fifth: 5);
    }

    int Compute(int first, int second, int third, int fourth, int fifth)
    {
        return first;
    }
}
```

### FMT-PIPE-042 — A document wrapped by width is laid out by the phases again

When the wrap by width (FMT-BREAK-077) breaks a line, `FormatDocumentAsync` and `FormatSyntaxTree` MUST lay out the document that holds the new line breaks as the phases lay out a document whose author wrote those line breaks, and MUST repeat the wrap and the layout until no line longer than the maximum line length has a break point left. The output is therefore the text the phases give for the wrapped document, with every requirement that depends on where a line breaks applied to the new lines. Two constructs differ: the phases join the orderings of an `orderby` clause and the line breaks of a `for` header when an author wrote those line breaks, and keep the ones the wrap wrote (FMT-BREAK-088, FMT-BREAK-099); when a gap next to a comment in a `for` header gets a line break because of the wrap, from the wrap itself or from a phase that lays out what the wrap broke, the phases of the next run join the header's other line breaks once more, as FMT-BREAK-099 states.

The wrap MUST measure the lines as a complete run of the phases leaves them, with their final spaces and columns, and MUST NOT compute a length ahead of the phases, apart from the lower bound the next paragraph allows. It runs only between two runs of the phases and is no phase itself. A requirement that states what is final behind a phase, or what a phase must not take from a later one (FMT-PIPE-001, FMT-PIPE-015, FMT-PIPE-025, FMT-PIPE-026), holds within each run.

When a line that is longer than the maximum breaks, or waits for a break in front of it (FMT-BREAK-077), the wrap MAY conclude that a part of it, code that shares a line once the breaks chosen so far are made, stays longer than the maximum in every column the phases can give it, and MAY then break that part in the same run, at the break point the order of FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-081, and FMT-BREAK-098 names. The wrap MUST NOT conclude from such a bound that a line fits, and MUST leave every part for which the bound decides nothing to the measurement behind the next run. The output MUST be the one the wrap gives without the bound.

What holds for the document a phase returns also holds for the one the wrap returns: its tree is the one its text parses back to (FMT-PIPE-021), it keeps the annotations of its input (FMT-PIPE-022), it adds no elastic trivia (FMT-PIPE-034), its line breaks are the file's line ending (FMT-PIPE-007), and it holds no shape the formatter refuses (FMT-UNSUP-005).

The repetition ends because every line break the wrap writes stays, apart from those of an `orderby` clause or a `for` header that fits on one line again and those of a `for` header with a new line break next to a comment, of which each header has only as many as it has comments (FMT-BREAK-077).

Why: Whether a line is too long depends on the spaces and the columns, which the last phases decide, while the line breaks it needs are decided by an earlier one, and the braces of a switch and the blank lines depend on those line breaks in turn. Computing the width inside the line-break phase would repeat the rules of the later phases, which FMT-PIPE-001 and FMT-PIPE-025 rule out; laying the wrapped document out again keeps each decision with its phase. A part that is too long in every column is too long in the one the phases give it, so breaking it early decides nothing the phases could decide otherwise, and it saves a run of the phases for each level of nested constructs. Formatting the output again finds the same lines and the same layout, so it changes nothing (FMT-PIPE-004); in a `for` header, whose line breaks the next run joins first, it does so because only the header's code, its length, and the line breaks that have to stay decide the layout (FMT-BREAK-099). The phases of a repeated run read the wrapped document like any other, so the requirements that keep one phase's output safe for the next have to hold for the wrap as well.

Example — with the maximum line length 80, the wrapped call makes the first section span several lines, so every section of the switch gets braces (FMT-SWITCH-001), as it does when the author wraps the call:

```csharp
class C
{
    void M(dynamic registry, dynamic module, int kind)
    {
        switch (kind)
        {
            case 1:
                registry.Register(module.Name, module.Owner, module.Kind, module.Id);
                break;

            case 2:
                registry.Clear();
                break;
        }
    }
}
```

```csharp
class C
{
    void M(dynamic registry, dynamic module, int kind)
    {
        switch (kind)
        {
            case 1:
                {
                    registry.Register(module.Name,
                                      module.Owner,
                                      module.Kind,
                                      module.Id);
                }
                break;

            case 2:
                {
                    registry.Clear();
                }
                break;
        }
    }
}
```

### FMT-PIPE-043 — The line ends of disabled text are normalized only where no string can run over them

The formatter MUST normalize the line ends of disabled text — the whitespace at the end of its lines (FMT-CLEAN-013) and its line breaks (FMT-EOL-006) — when both conditions hold, and MUST leave all disabled text of its input as written otherwise:

- **A whole document.** `FormatDocumentAsync` or `FormatSyntaxTree` formats the input. The node-level entry points keep disabled text as written, wherever it stands in the code they format.
- **No opening of a string that can span lines.** No disabled text of the input holds the opening of a verbatim or a raw string literal: the characters `@"`, `@$"`, or `"""`. The list is complete: every string literal that can hold a line break in its text starts with one of them or, as `$@"` and `$"""` do, holds one of them in its opening. The characters decide, wherever in the disabled text they stand: also for a string that ends on its line, such as `@"C:\temp"`, and inside what the other build reads as a comment. An opening in active code, in a comment, or in a directive does not count, and neither does a regular string, which ends on its line.

The conditions are decided once, for the input as a whole: one opening in one branch keeps the disabled text of every branch. The lines of the directives in the uncompiled branches are FMT-PIPE-044's, on the same opening. The conditions decide nothing about comments and code, whose line ends are normalized either way (FMT-CLEAN-001, FMT-CLEAN-012, FMT-EOL-001, FMT-EOL-005).

Why: In the build that compiles the branch, the end of a line inside a verbatim or a raw string is part of the string's value, so changing it changes that build (FMT-PIPE-003, FMT-EOL-004). Where such a string ends can only be found by reading the text as a compiler would, and a string opened in one conditional group can end behind a later one, so the refusal takes the whole file and looks for the openings alone. The maintainer chose it over normalizing such text. FMT-PIPE-033 formats the active code of a file that holds such an opening, and this requirement does not change that. A code fix changes the code its diagnostic is about and does not work out what another build compiles (SHARED-FIX-009), so it leaves disabled text alone; the maintainer decided this. Which of its line breaks count for the file's line ending, FMT-PIPE-007 states.

Example — `···` stands for three spaces at the end of a line. The disabled text of both groups stays as written because of the `@"` in the first, while the comment loses the whitespace:

```csharp
class C
{
    // one···
#if NEVER
    string _s = @"a···
b
c";
    int _b;···
#endif
    int _c;
#if OTHER
    int _d;···
#endif
}
```

```csharp
class C
{
    // one
#if NEVER
    string _s = @"a···
b
c";
    int _b;···
#endif
    int _c;
#if OTHER
    int _d;···
#endif
}
```

Line breaks of another kind than the file's inside that disabled text stay as well.

Example — a verbatim string on one line keeps the disabled text too:

```csharp
class C
{
    int _a;
#if NEVER
    string _s = @"C:\temp";···
#endif
}
```

is left unchanged.

Example — the other side: the verbatim string stands in active code, and the disabled text holds a regular string, so the disabled text loses the whitespace, and the literal keeps it:

```csharp
class C
{
    string _s = @"a···
b";
#if NEVER
    string _t = "c";···
#endif
}
```

```csharp
class C
{
    string _s = @"a···
b";
#if NEVER
    string _t = "c";
#endif
}
```

Example — a code fix: the RH5404 fix formats `C`, and the disabled text in it stays as written, while the comment loses the whitespace:

```csharp
class C { int _a;
    // one···
    int _b;
#if NEVER
    int _d;···
#endif
}
```

```csharp
class C
{
    int _a;
    // one
    int _b;
#if NEVER
    int _d;···
#endif
}
```

### FMT-PIPE-044 — Directive lines in uncompiled code stay as written where a string can run over them

When some disabled text of the document holds the opening of a string that can span lines, as FMT-PIPE-043 defines it — the characters `@"`, `@$"`, or `"""` —, the formatter MUST leave every line of an inactive directive as written, from the first character of the line, the whitespace in front of the `#` included, through the line break that ends it. The conditions are:

- **An inactive directive.** The compiler reads the line as a directive and marks the directive as not active, because the line stands in a branch the build does not compile. The keyword does not matter: `#region` and `#endregion`, `#pragma`, `#nullable`, `#define`, and the `#if`, `#elif`, `#else`, and `#endif` of a group nested in such a branch alike. The `#if`, `#elif`, `#else`, and `#endif` that open, divide, and close the uncompiled branch itself are active where their group stands in compiled code, so they are formatted as every active directive.
- **An opening anywhere in the document.** The opening decides for the document as a whole, as in FMT-PIPE-043: it does not matter in which branch it stands, whether it stands in front of the directive or behind it, whether its string ends on its line, or whether the directive stands inside that string.
- **Every entry point.** In contrast to the disabled text of FMT-PIPE-043, these lines are normalized at node level too when no opening stands in the document. So `FormatNodeInDocumentAsync` and `FormatNodeInDocumentWithContextAsync` MUST look for the opening in the whole document, not only in the code they format, and give the phases the answer as a fact (FMT-PIPE-024); `FormatNode`, which does not read the code around its node (FMT-PIPE-012), looks in the node. In the layout-only mode, such a line inside a part or above it keeps its column as well, a `#region` or `#endregion` line included (FMT-PIPE-035, FMT-PIPE-037).

On such a line, this requirement takes precedence over every requirement that rewrites a directive's line: the tabs (FMT-TAB-001, FMT-TAB-002), the line break (FMT-EOL-001, FMT-EOL-002), the whitespace at its end (FMT-CLEAN-011), and the text of a region directive (FMT-REGION-002, FMT-REGION-004, FMT-REGION-007). In a document without an opening, it decides nothing, and an inactive directive is formatted as those requirements state.

Why: In the build that compiles the branch, such a line can be text of a string, so every change to it changes the string's value there (FMT-PIPE-003). Whether it is can only be found by reading the text as a compiler would, so the refusal is the one FMT-PIPE-043 makes for disabled text: the opening alone decides, for the whole document. The maintainer decided that what cannot be evaluated is not touched, and that the rule stops at documents with an opening. The price is that ordinary regions in the uncompiled code of such a document stay as written too. A code fix that formats the code around such a line changes the string in the same way as the formatter, and the string can open in front of the code the fix formats, so the whole document is searched there as well. The directives that open, divide, and close the branch are read as directives by the build being formatted; a string that runs over them is the gap FMT-PIPE-033 records.

Example — the region lines are text of `_s` in a build with `NEVER`:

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

is left unchanged, and so it is with a tab in place of the space between `Na` and `me`.

Example — every other directive; `···` stands for three spaces at the end of a line and `→` for a tab. The `#endif` that closes the branch loses the spaces, and the nested `#if` and `#endif` stay as written:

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

A line break of another kind than the file's at the end of one of the four directive lines inside the string stays as well.

Example — an opening on one line keeps the ordinary region in the uncompiled branch, while the region in compiled code is formatted:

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

Example — the other side: a regular string is no opening, so both regions are formatted:

```csharp
class C
{
#if NEVER
    #region   Fields
    string _s = "C";
    #endregion
#endif

    #region   Methods

    void M()
    {
    }

    #endregion
}
```

```csharp
class C
{
#if NEVER
    #region Fields
    string _s = "C";
    #endregion // Fields
#endif

    #region Methods

    void M()
    {
    }

    #endregion // Methods
}
```

Example — a code fix: the RH5404 fix formats `C` with its members as parts. `M` moves to the left, and the directive lines inside the string stay as written, those of the region in their column too:

```csharp
class C { int _a;
              void M()
              {
#if NEVER
                  var s = @"
          #region   Na me···
          #nullable enable···
          #endregion
          ";
#endif
                  M();
              }
}
```

```csharp
class C
{
    int _a;
    void M()
    {
#if NEVER
                  var s = @"
          #region   Na me···
          #nullable enable···
          #endregion
          ";
#endif
        M();
    }
}
```

Example — a code fix with the opening in front of the code it formats: the RH5404 fix formats `D` alone, and the `#pragma` line in it stays as written:

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif
}

class D { int _a;
#if NEVER
#pragma warning disable X···
#endif
    int _b;
}
```

```csharp
class C
{
#if NEVER
    string _s = @"C:\temp";
#endif
}

class D
{
    int _a;
#if NEVER
#pragma warning disable X···
#endif
    int _b;
}
```

### FMT-PIPE-045 — The layout-only mode adds no braces when the target's embedded statement is a part

In the layout-only mode (FMT-PIPE-035), when the target is a `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` statement and its caller passes the target's embedded statement as a part, the entry point MUST NOT add braces anywhere in the target, neither when its parts keep their code nor when one cannot and is laid out as in the other mode. So it puts none around that statement, around a body without braces inside the target (FMT-STRUCT-001), or around the statements of a switch section (FMT-SWITCH-001), and it gives an expression-bodied local function no block body (FMT-STRUCT-004). Besides the cases FMT-PIPE-035 states for every part, that statement does not keep its code where its later lines are not written from it, as RH5120-009 states. The embedded statement starts its own line (FMT-BREAK-073), as does the `while` of a `do` behind it (FMT-BREAK-074), and everything else in a part that cannot keep its code is laid out as the other mode lays it out. When the caller does not pass the target's embedded statement as a part of its own, every construct MUST get its braces as these requirements state, apart from one that lies inside a part that keeps its code.

Why: The caller that passes the embedded statement as a part, the RH5120 fix, changes the line the statement starts on and not its braces (RH5120-004), and the condition for keeping the statement's code is that rule's (RH5120-009). Whether a part's lines can be kept decides how its code is laid out, not whether it gets braces, so both cases end in the same shape. The maintainer decided that such a statement is laid out like formatted code, and that the fix adds no braces anywhere. No other caller passes the embedded statement of one of these targets as a part, so no other fix changes.

Example — the layout-only mode with the `while` statement as target, and its header and its embedded statement as parts. The later line of the call would start left of the `while`, so the call is laid out:

```csharp
class C
{
    void M(bool a, int c)
    {
        while ( a ) N(c,
            c+1);
    }

    void N(int x, int y)
    {
    }
}
```

```csharp
class C
{
    void M(bool a, int c)
    {
        while ( a )
            N(c,
              c + 1);
    }

    void N(int x, int y)
    {
    }
}
```

In the other mode, the header becomes `while (a)`, and the call stands in braces.

Example — the layout-only mode with the `foreach` statement as target, and its header and its embedded statement as parts. The braces of the `switch` would start left of the `foreach`, so the `switch` is laid out, and neither its section nor the body of the `if` gets braces:

```csharp
class C
{
    void M(int c, int[] xs)
    {
        foreach (var x in xs) switch (x)
        {
            case 1:
                if (c > 0)
                    c--;
                c++;
                break;
        }
    }
}
```

```csharp
class C
{
    void M(int c, int[] xs)
    {
        foreach (var x in xs)
            switch (x)
            {
                case 1:
                    if (c > 0)
                        c--;
                    c++;
                    break;
            }
    }
}
```
