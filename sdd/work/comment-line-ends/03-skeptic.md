Role: skeptic
Commit: bf32f95b
Verdict: output question

The change is right in kind and size. The draft has one defect that breaks idempotency (a file whose only line breaks stand in a `/* */` comment) and one missed counterpart (RH8402). Both are repaired in the spec before the tests. The prompt carried no intended fix; the background text about "the recommended option for all five questions" matches `Maintainer answers` in `00-lead.md`, which I worked from.

`···` stands for three spaces, `·` for one space at the end of a line, `␍` for a `\r`.

## Premise

Real; the CLI and code fixes reach every reported case. Run on `bf32f95b`, whose formatter is that of `main`:

- `scripts/format.sh` on a class with `///` and `/** */` comments that hold whitespace at the end of a text line, inside a tag (`<see cref="C"···` / `/// />`), an attribute value, a CDATA section, an XML comment, a `cref`'s type arguments, an end tag (`</summary···` / `/// >`), and on a whitespace-only line of a `/** */`: every one is kept.
- Disabled text keeps whitespace at line ends, a whitespace-only line, a tab, `\r\n`, and `U+2028`; the nested directives between it lose theirs.
- `scripts/apply-fix.sh RH8305` on `/// <summary></summary>` writes `///·` as the middle line.

It is no bug: FMT-PIPE-002 and FMT-CLEAN-004 on `main` demand it. "Behavior change" is the right lane.

## Mechanism and candidates

For the defect in the draft (Output question 1): **the line ending is detected from line breaks that formatting can remove, while the draft now rewrites line breaks that the detection does not count.** Decided in `LineEndingUtilities.DetectEndOfLine`: it counts end-of-line trivia and documentation newlines and otherwise returns `Environment.NewLine`. Before this change nothing in such a file was rewritten, so the fallback only affected line breaks the formatter inserted.

Members of the class — the file holds no counted line break once it is formatted, because FMT-CLEAN-005 removes the final one. Each was formatted with `scripts/format.sh`; each output holds only the comment's `\r\n`:

| Input (`\r\n` file) | Today's output | Under the draft, second pass on Linux |
|---|---|---|
| `/* a␍⏎   b */␍⏎` | comment only, no final line break | `\r\n` becomes `\n` |
| the same without a final line break | unchanged | `\n` in the first pass |
| `/* a␍⏎   b */ using System;␍⏎` | one line behind the comment | `\r\n` becomes `\n` |
| `… namespace N;`, `… [assembly: System.CLSCompliant(true)]`, `… class C;` | the same | the same |
| `class C { } /* a␍⏎   b */␍⏎`, `System.Console.WriteLine(1); /* a␍⏎   b */␍⏎` | the same | the same |

The last column is derived from the detection, not run, because nothing is built. That the fallback applies is run: `/* a␍⏎   b */ enum E { A }` without a final line break gets `\n` for the line breaks the formatter inserts, next to the kept `\r\n`. On Windows the same holds with `\n` and `\r\n` exchanged. It violates FMT-PIPE-004 and FMT-CLEAN-005 (the output does not depend on a final line break), and `--check` on Linux reports a comment-only file that is formatted on Windows. A wholly commented-out file is the realistic member.

Members that hold: a `///` or `/** */` comment (its line breaks count), a `//` comment (its line break is trivia), disabled text (the line breaks of its directives count), a literal (never rewritten), and the node-level entry points (they detect in the whole document). `FormatNode` detects in the node alone, but its two callers, RH5401 and RH5419, offer the fix only where the result stands on one line, so no caller reaches the case there.

`02-spec-author.md` names the platform's line ending as a consequence under `Internal choices`; it is not internal, because it shows in the output and is not stable.

## Breaking inputs

Failure classes that reach the change: FC-010 and FC-033 (line endings), FC-003, FC-007, FC-012 (formatter against the RH8402 fix), FC-013, FC-015 (three places trim a comment's line end), FC-020, FC-022, FC-028, FC-046. Of *Matrices for every change*, *Trivia in a gap* meets its condition only for the gap behind a node-level target (FMT-PIPE-010); no token is removed, no node type is newly handled, and no declaration is moved. *Cost on the analyzer path* applies to the changed line comparison of SHARED-FIX-017.

Candidates, each under LF and CRLF, two passes:

1. **Comment positions (FMT-CLEAN-012).** `//` on its own line, behind code, at the end of the file with and without a line break; `/* */` first, middle, whitespace-only, and last line; whitespace in front of a closing `*/` (stays); `/** */`; `///` documenting, documenting nothing, and without an end tag. None found for the new output.
2. **Positions inside `///` XML.** Behind text, behind a start tag, inside a start tag, inside an end tag, an attribute value, a CDATA section, an XML comment, a `cref` with type arguments. None found. Fixture, `···` at the end of every line of the comment:
   ```csharp
   class C
   {
       /// <summary>···
       /// See <see cref="C"···
       /// /> and <c a="x···
       /// y">z</c>···
       /// <![CDATA[ q···
       /// r ]]>···
       /// <!-- n···
       /// o -->···
       /// <see cref="G{T,···
       /// U}"/>···
       /// </summary···
       /// >···
       int _a;
   }

   class G<T, U>;
   ```
3. **Whitespace characters.** Every character `EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` lists, at the end of a `//`, a `///`, and a disabled line; `U+FEFF` directly behind a word in a comment goes (behind a directive's identifier it stays, pinned by `ByteOrderMarkDirectlyBehindAnIdentifierStays`).
4. **Line breaks (FMT-EOL-005, FMT-EOL-006).** `\r\n` in an LF file, `\n` in a CRLF file, lone `\r`, `U+0085`, `U+2028`, `U+2029`, each in a `/* */` comment and in disabled text; the detection does not count them (`KeptLineBreaksInsideLiteralsCommentsAndDisabledTextAreTheSameInTheCopy` pins today's side and changes); every member of the table above.
5. **Disabled text (FMT-PIPE-043).** `@"`, `$@"`, `@$"`, `"""`, `$"""` each keep it; `"c"` does not; the opening only in active code, in an active comment, or in a directive does not count; the opening inside a disabled `//` comment does; the opening in one group and the whitespace in another; `#else` and nested groups with a disabled `#region` line between the pieces; a whitespace-only disabled line stays as an empty line; the whitespace in front of the next directive stays. None found.
6. **Node-level entry points.** The gap behind the target (FMT-PIPE-010): none, `// c···`, `/* c */···`, `/* c···⏎ d */`, `/** c */`, a directive on the next line, and code behind the trivia on its line (kept as it stands); a comment and disabled text inside the target; a comment above it (stays); a comment inside a part and above a part (FMT-PIPE-035, FMT-PIPE-037); the same for `FormatNodeInDocumentWithContextAsync` and the field split. `FormatNodeInDocumentAsyncCleansTheDirectiveLinesInsideTheTargetOnly` is the pattern; none found for comments.
7. **SHARED-FIX-017, RH5404.** Run today: offered for `int _b; // one···`, `int _b; /* one···⏎    two */`, `int _b; /// one···`, and for `// one···` next to a second line with `// one`; not offered for `int _b; /* one */···`. The first four have to stay offered although the line now changes; the last stays withheld. The RH5602 fix on the last line is withheld today as well and stays so.
8. **RH8305.** `<summary></summary>` and `<summary> </summary>`; `/// <summary>x</summary>···`, whose whitespace behind the end tag stays (Internal choices).
9. **Cost.** One long `/* */` comment, one long `///` comment, and many short comments (`CleanupPhaseDirectiveLineEndCostTests` is the pattern; `CommentOnChangedLineCheckCostTests` pins the comparison).

Checked and clean: RH8301, RH8302, RH8303, RH8305, RH8307, RH8401, RH5020, and RH5602 report nothing on a bare `///` line between text or as a summary's only line (`apply-fix.sh --diagnostics-only`). RH3201 reports a bare `//` as it reports `//·`.

Existing tests that pin the old output and change instead of gaining a sibling: `WhitespaceCleanupTests.TabsAndSpacesInsideCommentsLiteralsAndDisabledTextAreKept`, `FinalLineBreakTests.WhitespaceOnALastDocumentationLineWithoutContentStays`, `EndOfFileWhitespaceTests.SpacesInsideASingleLineCommentThatEndsTheFileAreKept`, `DirectiveLineEndWhitespaceTests` (`WhitespaceAtTheEndOfACommentIsRemovedOnADirectiveLineOnly`, `WhitespaceBehindSkippedTextAndInactiveDirectivesIsRemovedAndDisabledTextKeepsIt`, `LinesThatOnlyLookLikeDirectivesKeepTheirWhitespace`), `ReihitsuFormatterLineEndingIndependenceTests.KeptLineBreaksInsideLiteralsCommentsAndDisabledTextAreTheSameInTheCopy`, `CleanupPhaseWholeFileTests.KeepsDisabledTextAndLiteralsWhileCleaningTheCodeAroundThem`, `ReihitsuFormatterDocumentationElementTests.EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation`, and the test of an empty summary in `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests`, which is the regression test the issue's comment asks for. I read the last two; the others are found by name.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `CleanupPhase` | Must change (FMT-CLEAN-012, FMT-CLEAN-013) |
| Line-ending phase | Must change (FMT-EOL-005, FMT-EOL-006) |
| Line-ending detection | Must change for a file whose only line breaks stand in `/* */` comments (Output question 1); otherwise must stay |
| Documentation-comment phase | Must change (FMT-DOC-006, FMT-DOC-008, FMT-DOC-011) |
| Node-level write-back (`TargetWriteBackUtilities`) | Must change (FMT-PIPE-010) |
| Using-directive entry point | Must stay: RH7201 today keeps `using System.Text;···` as well, so the reason of answer 5A (a fix already cleans the other lines it formats) does not reach it |
| `ReportedCommentLineUtilities` (SHARED-FIX-017) | Must change |
| RH8402 analyzer, code fix, spec, and rule page | Missed by the draft; open (Output question 2) |
| RH5602, RH5604, RH8301 analyzers and fixes | Must stay; the formatter does more (P11) |
| `LineEndingUtilities.NormalizeLineEndings` for RH5604's fix | Must stay |
| Fix All | Not involved beyond the fixes themselves |
| CLI, Playground | No code change; `--check` reports more files |

## Refuse option

- **Leave disabled text as written.** It would drop FMT-CLEAN-013, FMT-EOL-006, FMT-PIPE-043, the search for the openings, and the fact that a whole document is formatted. The class is rare (no corpus hit, `01-spec-author.md`). Answers 3A and 4A decided against it, so it is not open.
- **Leave documentation comments that no phase lays out as written.** Answer 1A decided against it.
- **For the comment-only file:** leaving the comment's line breaks alone where nothing else counts does not help. With `enum E { A }` behind the comment, the first pass writes counted line breaks and the second pass then rewrites the comment.
- **Declaring a shape unsupported:** no option. Neither class costs a special case that a declaration would delete; I agree with row 1 of *Decisions taken*.

## Output questions

**1 · Formatter — a file whose only line breaks stand inside a `/* */` comment**

Input, every line break `\r\n`, no line break at the end of the file, formatted on Linux:
```csharp
/* a␍
   b */ enum E { A }
```

Before (`main`):
```csharp
/* a␍
   b */ enum E
{
    A
}
```

After, A (recommended) — the comment's own line breaks decide when the file has no others; the result is the same on every machine:
```csharp
/* a␍
   b */ enum E␍
{␍
    A␍
}
```

After, B — the line ending of the machine that formats:
```csharp
/* a
   b */ enum E
{
    A
}
```

The other side of the boundary: as soon as the file has one line break outside such comments, that one decides, under A and B alike.

Under B, a file that holds nothing but the comment, `/* a␍⏎   b */␍⏎`, keeps `\r\n` in the first run on Linux and gets `\n` in the second.

Why A: a formatted file has to stay as it is when it is formatted again, on any machine.

For the lead: for a file without code that the formatter breaks, FMT-PIPE-004 and FMT-CLEAN-005 already demand A. Only the line breaks the formatter inserts, and a comment that mixes both kinds (A: the more frequent kind, a tie gives `\r\n`), are open. Whatever the answer, B as drafted cannot ship (escalation 2).

**2 · RH8402 · Files must start with configured copyright header — a header line that ends in a space**

Configured header, whose second line is `//` and one space: `"copyrightText": "// Copyright (c) Example.\n// \n// Licensed under MIT."`

Input:
```csharp
// Copyright (c) Example.
//·
// Licensed under MIT.
namespace N;
```

Before (`main`): the formatter keeps the space, and RH8402 does not report the file. On the same file with a bare `//`, RH8402 is reported at the start of the file, and its fix writes the space back.

The formatter now writes the bare `//` (answer 1A):
```csharp
// Copyright (c) Example.
//
// Licensed under MIT.
namespace N;
```

| File | After, A (recommended) | After, B |
|---|---|---|
| second line `//`, as formatted | not reported | reported; the fix writes `//·`, and the next format removes it again |
| second line `//·` | not reported | not reported |
| second line `// x` | reported; the fix writes `//` | reported; the fix writes `//·` |

A — RH8402 ignores whitespace at the end of the header's lines, in the file and in the configuration, and its fix writes none. B — RH8402 stays as it is; the project has to remove the space from its configuration. The rows are complete.

Why A: otherwise the formatter and the RH8402 fix undo each other, and the rule page tells users to write the header "exactly as it should appear".

For the lead: B follows the unchanged RH8402-003 (compared character by character), but it is a visible effect of this change that no answer covers and the change doc does not list. A changes RH8402-002, RH8402-003, RH8402-005, and the rule page. This repository's `reihitsu.json` configures no header; I did not check `thoenissen/Scruffy`.

## Internal choices

- **Answer 2A changes the XML documentation file; the change doc says the opposite.** Built with `GenerateDocumentationFile`: with `///·` as the blank line, the compiler strips the space behind every `///`; with a bare `///` in the same comment it strips none, so every other line of that comment, the lines of a `<code>` sample included, starts with one more space in the XML file. The formatter already caused this for `///···`. Answer 2A decides the output, so I do not reopen it, but it was given on the reason that the space is invisible. Recommendation: correct "neither says anything to a reader" (change doc) and "carries no meaning" (FMT-CLEAN-012, FMT-DOC-006), and put this one sentence into the next batch as information.
- **RH8305 leaves the whitespace behind the end tag.** `/// <summary>x</summary>···` ends as `/// </summary>···`, and the next format removes it. FMT-PIPE-032 demands it unchanged ("nothing outside the element"), so nothing is in question, but the change doc does not say so. Recommendation: one sentence there and in the PR.
- **Rows 2 and 3 of *Decisions taken*** follow answer 5A by its reason; I found no second output for either.
- **SHARED-FIX-017 excepts only whitespace that is part of the comment**, so `int _b; /* one */···` keeps withholding the fix while `// one···` does not. Excepting all whitespace at the end of the line would be the simpler comparison, but it would newly offer fixes, the RH5602 fix on that line included. Keep the draft.
- **Boundaries stated as lists.** FMT-CLEAN-012 names its cause. The openings of FMT-PIPE-043 are complete for the cause it states: `$@"` and `$"""` hold a listed opening, and a regular string cannot hold a line break in its text. No restatement needed.

## Issue goals

- **"Whitespace at the end of a `///` line belongs to the documentation-comment phase"** — changed to the cleanup phase; no visible difference beyond answer 1A.
- **"FMT-PIPE-007 is updated"** — kept, and it needs more than the draft gives it (Output question 1).
- **Line terminators in disabled text always normalized** — narrowed by answers 4A and 5A.
- **"The three ownerships may be split into separate PRs"** — dropped; no visible difference.

## Architecture findings

- **The end of a comment's line is trimmed in three places:** the cleanup phase, the write-back behind a node-level target (FMT-PIPE-010), and the documentation-comment phase (FMT-DOC-011). The spec states the rule once (FMT-CLEAN-012); the code needs one shared helper for "the text of a comment without whitespace at its line ends", or the copies drift (FC-015). Recommendation: require that in the implementer's task; no new type is needed.

## Follow-up candidates

_None._
