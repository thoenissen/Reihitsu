Role: skeptic
Commit: 867c2ad7842279f404689e7a5c4bce3c056df6cc
Verdict: proceed narrower

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's "Required output" and its "Requirement" paragraph are proposals (`agent-filed`), and I checked them against the specs.

The issue reports two independent shapes. I call them **A**, a using directive followed by a file attribute list on its line, and **B**, stacked `using` statements on one line. Only A is a defect, and its whole-document output is an output question (below). B follows unchanged requirements, and its requested output contradicts one of them.

## Premise

**Caller.** The CLI's whole-document formatting reaches both shapes. `scripts/format.sh` runs `Reihitsu.Cli`. A also reaches the code fixes of RH7201–RH7207, which run the using phase alone on the block (FMT-PIPE-030).

**A is real.** Fixture `/tmp/sk2180/a/A.cs`:

```csharp
using System;[assembly:CLSCompliant(true)]
class C{}
```

`scripts/trace.sh /tmp/sk2180/a/A.cs --passes 2`: no phase breaks the line. Pass 1 output is `using System;[assembly: CLSCompliant(true)]` / `class C;`, and pass 2 is stable. CRLF gives the same result (fixture `t06` below).

**B reproduces, but every part of it follows a requirement.** Fixture `/tmp/sk2180/b/B.cs`:

```csharp
class C{void M(){using(var a=new System.IO.MemoryStream())using(var b=new System.IO.MemoryStream()){}}}
```

The trace gives `        using (var a = new System.IO.MemoryStream())using (var b = new System.IO.MemoryStream())`, then `            {` / `            }`, and is stable. Each part:

- **One line.** The line-breaks spec's *Non-goals* says: "Unbraced embedded statements (`while (a) Foo();`) … keep the line breaks the author wrote." The inner `using` is the outer one's unbraced embedded statement. FMT-BREAK-006, which the issue cites, covers only "a statement in a block or a switch section that follows another statement of the same list". An embedded statement is not in such a list.
- **No space behind `)`.** No FMT-SPACE rule covers the pair `)` + `using`. FMT-SPACE-012 spaces only *behind* the keyword. So FMT-SPACE-002 keeps the empty gap.
- **Block one level deeper.** FMT-INDENT-004 says "The formatter MUST indent the unbraced embedded statement of … `using` … one level deeper than its owner", and FMT-INDENT-002 says "the braces themselves stay at their owner's level". The inner `using` is at outer + 1, so its block is too.

**B's requested output contradicts FMT-INDENT-004.** I wrote the issue's target layout with a line break (`/tmp/sk2180/c/C1.cs`):

```csharp
class C
{
    void M()
    {
        using (var a = new System.IO.MemoryStream())
        using (var b = new System.IO.MemoryStream())
        {
        }
    }
}
```

`scripts/format.sh` gives this today:

```csharp
        using (var a = new System.IO.MemoryStream())
            using (var b = new System.IO.MemoryStream())
            {
            }
```

That is FMT-INDENT-004 applied literally. The repository's own formatted sources use the same layout: `tests/Reihitsu.Tooling.Test/Unit/TriviaFreeCommandArgumentTests.cs:101-102`, `tests/Reihitsu.Tooling.Test/Unit/LaneCheckCommandTests.cs:503-504`, and `tests/Reihitsu.Cli.Test/EndToEnd/CliMaxParallelismEndToEndTests.cs:256-257`. The related open issue thoenissen/Reihitsu#2232 (`agent-filed`) reports a maintainer-shown target for an embedded `if` of a `while`: on its own line, one level deeper than the `while`. That is consistent with FMT-INDENT-004, not with the aligned layout #2180 asks for.

## Mechanism and candidates

**Mechanism (A).** No formatter component decides whether these elements start their line when they share it with the token in front of them:

- an element of a file's or namespace's header that is not a member, namely an extern alias directive, a file attribute list, or a using directive whose predecessor is not a using directive;
- in front of them, the `;` of an extern alias, of a using directive, or of a file-scoped namespace head.

Members start their line (`MemberLineStartRewriter`, FMT-BREAK-007). A using directive behind another using directive starts its line (`UsingDirectiveOrderingPhase`, FMT-USING-003). The token behind an attribute list starts its line (`AttributeTargetFormattingRewriter`, FMT-BREAK-027). The gap *in front of* these header elements is decided by nobody, so it is kept as written.

**Dispatch.** `CompilationUnitSyntax` is `Externs` (`ExternAliasDirectiveSyntax`), then `Usings` (`UsingDirectiveSyntax`: plain, `static`, alias, `global`), then `AttributeLists` (`AttributeListSyntax`, `assembly:` / `module:`), then `Members` (`MemberDeclarationSyntax`, including `GlobalStatementSyntax`). `NamespaceDeclarationSyntax` and `FileScopedNamespaceDeclarationSyntax` hold `Externs`, `Usings`, and `Members`, without attribute lists.

Class matrix: the pair of neighbours × the scope. Fixtures are in `/tmp/sk2180/m`, `/tmp/sk2180/n`, and `/tmp/sk2180/t`. I formatted each with `scripts/format.sh <dir> --force`. A second run reported `Formatted 0 of 5 file(s)`, so every cell is stable.

| # | In front | Element | Scope | Input (first line) | Today | Result |
|---|---|---|---|---|---|---|
| g01 | extern alias | extern alias | file | `extern alias X;extern alias Y;` | unchanged | **fails** |
| g02 | extern alias | using | file | `extern alias X;using System;` | unchanged | **fails** |
| g03 | extern alias | attribute list | file | `extern alias X;[assembly:System.CLSCompliant(true)]` | `extern alias X;[assembly: System.CLSCompliant(true)]` | **fails** |
| g04 | extern alias | member | file | `extern alias X;class C{int f;}` | broken | holds |
| g05 | using | using | file | `using System;using System.Text;` | broken | holds |
| g06 | using | `assembly:` list | file | `using System;[assembly:CLSCompliant(true)]` | `using System;[assembly: CLSCompliant(true)]` | **fails** (reported) |
| n3 | using | `module:` list | file | `using System;[module:CLSCompliant(true)]` | unchanged apart from the space | **fails** |
| g20, g21, g22 | `global` / alias / `static` using | attribute list | file | `global using System;[assembly:…]` and similar | unchanged | **fail** |
| g26 | last of three usings, after reorder | attribute list | file | `using System.Text;using System;[assembly:…]` | `using System;` / `using System.Text;[assembly: …]` | **fails** |
| n1 | using | multi-line attribute list | file | `using System;[assembly:CLSCompliant(⏎true)]` | `using System;[assembly: CLSCompliant(true)]` | **fails** |
| n4 | using | attribute list, top-level statements | file | `using System;[assembly:CLSCompliant(true)]` / `Console.WriteLine();` | unchanged | **fails** |
| g07, g11, g13, g18 | using | member (type, namespace, file-scoped namespace, global statement) | file | `using System;class C…` | broken | holds |
| g08, g25 | attribute list | attribute list | file | `[assembly:…][module:…]` | broken | holds |
| g09, g12, g14, g19 | attribute list | member | file | `[assembly:…]class C…` | broken | holds |
| g10 | member | member | file | `class C{…}class D{…}` | broken | holds |
| g15 | `{` | using | block namespace | `namespace N{using System;class C…}` | broken | holds |
| g16 | extern alias | using | block namespace | `namespace N{extern alias X;using System;…}` | `    extern alias X;using System;` | **fails** |
| g17 | file-scoped namespace `;` | using | file-scoped namespace | `namespace N;using System;` | unchanged | **fails** |
| n2 | file-scoped namespace `;`, then extern alias | extern alias, then using | file-scoped namespace | `namespace N;extern alias X;using System;` | unchanged | **fails** |

An attribute list cannot follow an attribute list's owner here, a using cannot follow a member, and an extern alias cannot follow a using without a compiler error. I left those orders out.

## Breaking inputs

**Failure classes that reach a change for A:**

- FC-016: the sibling shapes, meaning every failing row above, not just g06.
- FC-027: every enclosing scope, meaning the file, a block namespace, and a file-scoped namespace.
- FC-004, FC-019, FC-021: comments in the gap that is split.
- FC-010 and FC-033: idempotency under CRLF.
- FC-013: the relevant rules are RH5114, RH5501, and RH5503. None reports the shape today, and none would report the split output either. So this is not a SHARED-DIAG-010 conflict, but see *Follow-up candidates* for P11.
- FC-030: the RH7201–RH7207 fixes format only the using block.
- FC-040: a `/** */` comment in front of a file attribute list.

**Matrix *Trivia in a gap*, on the gap `using System;` → `[assembly: …]` (fixtures `/tmp/sk2180/t`):**

| Cell | Input | Today | Note |
|---|---|---|---|
| none | g06 | fails | the reported cell |
| `/* */` on the line | n5 `using System;/* c */[assembly:CLSCompliant(true)]` | unchanged (`[assembly: …]` spaced) | FMT-USING-006 keeps a comment that trails a directive on the directive's line. The sibling for members, `using System;/* c */class C`, gives `using System;/* c */` ⏎ `class C` (t01). |
| `/** */` on the line | t03 `using System;/** c */[assembly:CLSCompliant(true)]` | `using System;` ⏎ ⏎ `/** c */[assembly: CLSCompliant(true)]` | Already starts a line: the documentation phase moves the comment. Its position is undecided under FMT-DOC (see `documentation-comments.md` line 30). It holds for this issue and is a FC-040 cell to keep unchanged. |
| directive (`#pragma`) on its own line | t04 | already broken | holds |
| `//` at end of line | t08 `using System; // c` ⏎ `[assembly:…]` | already broken | holds |
| CRLF | t06, the same as g06 | fails | |

The `/* */` cell also applies to extern alias: t05 `extern alias X;/* c */using System;` is unchanged.

**Matrix *Parents of the handled node*.** The parent axis is the scope column of the class table above. The form axis is covered by n1 (a multi-line list) and the single-line rows.

**Matrix *Picking the last element*** applies if the change picks the first using, or the element behind the last directive. Cover g26: three directives, the reorder changes the last one, and the attribute list follows.

**Code-fix cell.** `scripts/apply-fix.sh RH7203 /tmp/sk2180/fx` on `using System.Text;` ⏎ `using System;[assembly:CLSCompliant(true)]` gives `using System;` ⏎ `using System.Text;[assembly:CLSCompliant(true)]` under LF and CRLF, in 1 iteration. Today the fix keeps the block's ending as FMT-USING-007 requires.

**Tests that already pin cells:**

| Cell | Test |
|---|---|
| g04 | `OneLineClassBodyMembersFullPipelineTests.SeparatesTypeFollowingExternAlias` |
| g07 | `OneLineClassBodyMembersFullPipelineTests` line 415 (`using System; class A { int a; }`) |
| g08 | `AttributeListStructuralTransformTests` DataRow "Assembly", structural phase only |
| FMT-USING-007 block ending with a member behind it | `UsingDirectiveRequirementTests.BlockEndingWithoutBlankLineIsKept` |
| RH5114 is silent on `extern alias First; extern alias Second; using System;` | `RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzerTests.NoDiagnosticForExternAliasDirectives` |

I found no test for any failing cell (g01–g03, g06, n1–n5, g16, g17, g20–g22, g26) or for the comment cells.

**For B**, in case the lead keeps any part of it: these fixtures in `/tmp/sk2180/c/C2.cs` all show the same three effects as B. That is, the embedded statement stays on its owner's line, there is no space behind `)`, and a block sits at owner + 1. All of it is per spec.

- `while (x) using (…) { }`
- `while(x)x=false;` gives `while (x)x = false;`
- `using(…)x=false;` gives `using (…)x = false;`
- `lock(this)lock(this){}`
- `fixed(…)fixed(…){}`
- `foreach(…)foreach(…){}`

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| Formatter, whole-document formatting (A) | must change, subject to the output question |
| Formatter, the line breaks, spacing, and indentation of embedded statements (B) | must stay in this run: the current output follows the line-breaks non-goal, FMT-SPACE-002, and FMT-INDENT-004 |
| Code fixes RH7201–RH7207 (via FMT-PIPE-030) | must stay: FMT-USING-007 keeps the block's ending, which the `apply-fix` run above shows. If A's decision lands in the using phase, these fixes' output changes too, and that change would be visible and in question. |
| RH5114 analyzer and fix | must stay. The spec reports only a using behind a using in the same list, and a test pins silence for extern aliases. |
| RH5501 / RH5503 analyzer and fix | must stay. They compare the token *behind* the list (SHARED-ATTR-004). |
| Specs | `using-directives.md` (FMT-USING-003 and FMT-USING-007), and/or `line-breaks.md` (FMT-BREAK-007 or FMT-BREAK-027 scope): a clarification so that one requirement decides the header-element line start |
| `Reihitsu.Core` | not involved |
| Rule docs | not involved |
| Node-level entry points | not involved: no entry point decides this gap (question 10 does not apply) |
| Tests | new formatter regression tests for the failing cells |

## Refuse option

**Refuse option.** The formatter leaves the shape as written, which is today's output.

- **Cost.** Zero lines.
- **What it gives up.** The trivia-free gap stays open. Under `sdd/policy.md`, *Formatter completeness*, this is a gap of ordinary syntax without comments, so it is core formatter work, not a rare input. The issue's measurement found it in 6 files.
- **Rarity.** People rarely write it by hand, but it appears wherever the tokens are written without line breaks.
- **Cost of the change.** It looks small: the decision is a line start in front of a token, of the same kind `MemberLineStartRewriter.EnsureMembersStartOnSeparateLines` already makes for members. That method uses `SyntaxTokenNavigationUtilities.GetPreviousToken` (`src/Reihitsu.Core`), `TokenGapUtilities.HasLineBreakBetween`, and `TokenGapNormalizer.NormalizeGapBeforeToken`, which keeps a comment on the preceding line. I found no `Reihitsu.Core` helper that already decides header-element line starts.

**Declaring a shape unsupported** is not an option. No special case exists that a declaration would delete, and a shape that deletes nothing is not declared.

**Simpler option for B.** Make no change in this run (see *Issue goals*).

## Output questions

**1 · shape · Formatter: an extern alias, a using directive, or a file attribute list that shares a line with the directive in front of it.**

FMT-USING-003 says "The formatter MUST place every using directive on a line of its own". Read literally, that sentence decides g02, g06, g16, g17, g20–g22, g26, n1–n4, and n5. But FMT-USING-007 keeps an empty block ending, and its code-fix output (FMT-PIPE-030) keeps `using System.Text;[assembly: …]` today. FMT-USING-003's *Why* ties it to RH5114, which looks only at a using behind a using. FMT-BREAK-027 covers the attribute lists "of a type, member, accessor, or other declaration", so it does not clearly cover a file list. FMT-BREAK-007 covers members only. No requirement decides the extern-alias cells (g01, g03). The two readings give different whole-document output, so I do not pick one.

The list of header elements is complete: extern alias directives, using directives of every kind, and file attribute lists (`assembly:` and `module:`). They are covered in the file, a block namespace, and a file-scoped namespace.

Input:
```csharp
extern alias X;extern alias Y;using System;[assembly: CLSCompliant(true)]
class C
{
}
```

Before (`main`): unchanged, apart from spacing.

After, A (recommended):
```csharp
extern alias X;
extern alias Y;
using System;
[assembly: CLSCompliant(true)]
class C
{
}
```

After, B: unchanged, as today. Only a member, a using directive behind another using directive, and the code behind an attribute list start a line.

Both sides of the boundary: under A, a comment written behind a directive stays on that directive's line, and the line break comes after it. For example, `using System; /* c */[assembly: CLSCompliant(true)]` gives `using System; /* c */`, then a line break, then `[assembly: CLSCompliant(true)]`; under B it is unchanged. Under either option, an element that already follows a line break is not changed, and a member behind a directive starts its line as today.

Why A: every other element of a file's header already starts its own line, so these elements read as a list in which each starts its line.

Blank lines are not part of this question. The issue assigns them to a separate blank-line issue, and the formatter today adds none between the using block and the file's attribute lists (t04, t08).

The RH7201–RH7207 code fixes keep the block's ending under either option (*Surfaces*).

## Internal choices

**Which component owns the header-element line start.** One option is the line-break phase, next to the member line start. The other is the using phase. With the line-break phase, the RH72xx fixes keep their output. With the using phase, the fixes' output changes (visible; see *Surfaces*), and FMT-USING-007 conflicts with it. I recommend the reading that leaves the code fixes unchanged. Spec ownership (FMT-USING-003 versus FMT-BREAK-007/027) is the lead's and the spec author's to decide.

## Issue goals

- **The goal for B** (stacked `using` statements on separate, aligned lines, a space behind `)`, and the block at the outer level): drop it from this run.
  - All three parts follow unchanged requirements: the line-breaks non-goal for unbraced embedded statements, FMT-SPACE-002, and FMT-INDENT-004.
  - The aligned layout contradicts FMT-INDENT-004 and the repository's own sources.
  - Dropping it changes no visible output. Doing it is a behavior change that needs output questions, so it becomes a follow-up candidate (below).
- **"Requirement" paragraph.** "a statement starts its own line" misreads FMT-BREAK-006, which covers only statements of a block's or a switch section's list. Do not carry it forward.
- **"Required output"** includes blank lines that the issue itself puts out of scope. Keep that exclusion.
- **"Done when"**: narrow it to A's class (every failing row of the matrix, not only g06), with regression tests.

The PR should link the issue as `Refs #2180` if B is dropped, or `Closes #2180` if the lead judges A to be the issue's purpose. That is the lead's call.

## Architecture findings

_None._ The cause of A is a decision that no component owns. It is not two owners, a prediction, or a rule stated twice.

## Follow-up candidates

1. **Unbraced embedded statements in trivia-free input (B).** This is a behavior change of the line-breaks non-goal and possibly of FMT-INDENT-004. It overlaps thoenissen/Reihitsu#2232 (the embedded `if` of a `while` on its own line), so the issue manager should check whether to extend #2232. It carries these output questions:

   (a) Should the line-break phase start the unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do` on its own line?

   Input:
   ```csharp
   while (x)x = false;
   ```
   Today:
   ```csharp
   while (x)x = false;
   ```
   A:
   ```csharp
   while (x)
       x = false;
   ```
   B: as today.

   (b) Should a `using` statement whose embedded statement is another `using` statement stay at the outer `using`'s column (the aligned stacked-using layout #2180 proposes)? Today and under FMT-INDENT-004, the inner `using` and its block sit one level deeper. The same question applies to `lock` and `fixed`.

   (c) If (a) is B: should there be one space between `)` and an embedded statement on the same line? `while (x)x = false;` versus `while (x) x = false;`.

2. **P11, own gap of RH5501 and RH5503.** "Assembly/Module attributes must be on their own line", yet they report only the token *behind* the list. A list that shares its line with the directive in front of it (`using System;[assembly: A]`) is the rule's construct with a form skipped, so it is a behavior change of those rules if wanted.
3. **P11, RH5114.** "Using directives must be placed on separate lines" is silent on a using behind an extern alias or behind a file-scoped namespace head. A test pins the silence for extern aliases (`NoDiagnosticForExternAliasDirectives`). Extern alias line starts (g01, g03) are a different construct, which makes them a new-rule candidate.
