Role: skeptic
Commit: 1633751b75 (specs and code read at this head; no source changed since 0aabc44)
Verdict: output question

The change is right and the answered cases can go on. Two of the three questions in `02-spec-author.md` must not be asked as they stand: question 3 states a wrong code-fix result, and question 2 leaves out a formatter case and a new diagnostic. Corrected blocks are under *Output questions*.

No intended fix, cause, or hoped-for verdict was in the prompt.

## Premise

Real, on `main`. Callers: `scripts/format.sh` (whole-document formatting, the CLI) and the RH7201 to RH7207 fixes through `OrganizeUsingDirectivesInDocumentAsync`. 88 fixtures run with `scripts/apply-fix.sh RH7207` (LF and CRLF, same results) and `scripts/format.sh --force`; the 65 of the first set twice, the second pass changed nothing. For each of the four comment kinds behind `{`, the formatter writes `{ // v` and the fix writes `{ // v` with `using Microsoft.Win32;` in the brace's column.

The issue's sentence that a second formatter run moves `/// v` back is stale, as `02` says. Severity: no code is lost and the output is stable; the shape is rare (no hit in `src/`). It is a misplacement, not damage.

## Mechanism and candidates

The using phase puts the first position's comment behind whatever stood in front of the original first directive, and no phase behind it moves a comment off a line. Membership: the original first directive shares its line with the text that stays in front of it, and another directive that a comment leads takes the first position.

- **Text in front** (`CompilationUnitSyntax`, `BaseNamespaceDeclarationSyntax`, `SplitOriginalFirstHeaderTrivia`): the `{`, the `;` of a file-scoped namespace, the `;` of an extern alias directive, or a header that ends in a delimited comment. A header that ends in a `//` or `///` comment or in a preprocessor directive ends its line. No other token can stand there. The list in FMT-USING-013 is complete, and it is marked as explanation only.
- **Comment**: the four kinds, and its position: on lines above the directive; starting its line and ending on the directive's line; whole on the directive's line.

## Breaking inputs

Classes that reach the change: FC-003, FC-004, FC-005, FC-007, FC-010, FC-013, FC-016, FC-020, FC-021, FC-027, FC-030, FC-032. Matrices that apply: *Trivia in a gap*, *Parents of the handled node* (three scope kinds, a nested one), *Picking the last element* (the first one here).

Below, B is `using Microsoft.Win32;` and A is `using System;`. "none found" means that no existing test pins the cell.

| Candidate | Today | Existing test |
|---|---|---|
| `{` B, each comment kind above A, formatter and fix | fails | none found; `UsingDirectiveAdjacentDocumentationCommentTests` pins only `{ /// t` with B on the next line |
| `;` of a file-scoped namespace and of an extern alias directive, each kind | the fix fails for all four, the formatter for `///` and `/** */` | none found |
| `/* h */`, `/** h */`, and a two-line `/* */` in front of B at the top of a file, each kind above A; no fix offered | fails | none found; `ReihitsuFormatterUsingDirectivesTests` pins the other side `/* c */ using` without a comment above A |
| the same header behind `#nullable enable`, behind `#region U`, below `// Header`, below `{ /* a */`, and below `extern alias X;` | fails | none found |
| `// Header`, blank line, `/* h */` B, `// v`, A | holds: `/* h */` moves with B | none found; the split is FMT-USING-009's |
| `/** h */` behind the `;` of an extern alias directive, with `/// v` above A | fails: `extern alias X; /** h */ /// v` | none found |
| no space (`{using`, `;using`), three spaces behind the `;` | fails; `namespace N;   // v`. The whitespace must go | none found |
| two directives behind the `{`; two on A's line; three groups with an alias and a static directive | columns fail in the fix | none found |
| comment and B not in one column: `// v` in column 0 or 8, A in column 4 | the fix must follow the comment's column | none found |
| blank line between the comment and A; two comments with a blank line between them | that blank line stays in the fix | none found |
| `// v` above A and `/* w */` on A's line, behind `{` | the fix is offered today and must stay offered | none found |
| `// w` behind B on the `{` line | no fix; the formatter fails | none found |
| `/// w` behind B and `/// v` below it | holds: one comment that trails B, so nothing leads A | the FMT-USING-010 tests pin the run behind a directive |
| a comment between B and A on one line (`/* v */`, `/** v */`), or behind a multi-line comment that trails B | holds: it trails B | none found behind a `{` |
| `#pragma` between B and A | holds: not reordered, no fix | the SHARED-USING-009 tests |
| A already first | holds | none found behind a `{` |
| a namespace nested in a namespace, both blocks failing; the fix of one scope must not touch the other | fails; RH7207 needs two iterations | none found |
| `namespace N {` on one line | fails in the fix | none found |
| two and three directives | both needed | - |

All under LF and CRLF, with a second pass.

**Outputs of the answered cases hold.** 65 hand-written result files formatted with `scripts/format.sh`, twice: every answered output is stable. `--diagnostics-only` on them: RH5022, RH5114, and RH7207 report nothing; RH5020 reports only the extern alias case of question 3 below. RH5104 reports the comments on a line of code, as today.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `UsingDirectiveOrderingPhase` | must change, including the whitespace behind the token in front of the block: `OrganizeScope` writes back only the usings today |
| RH7201 to RH7207 fixes | output must change; provider code not involved. Which inputs get a fix changes under question 3, A |
| `ReportedCommentLineUtilities` (SHARED-FIX-017) | must stay |
| RH7201 to RH7207 analyzers, RH5020, RH5104, RH5114 and its fix | must stay |
| Line-break, blank-line, and indentation phases | must stay |
| Fix All | output follows; must stay in structure |
| Rule pages, CLI, Playground code | not involved |

## Refuse option

- **Withhold the fix and leave the comment as today**: offered to the maintainer as 1B, 2C, 3C, 4B and not chosen. It costs no production line. The requested change is one condition and one line break in one phase, plus the write to the token in front of the block; no new type. The class is rare, but the check is cheap, so *Special cases do not grow the source* does not stand against it.
- **Declare it unsupported** — a comment in front of the first using directive on that directive's line, from the token or line start in front of it through `using`, except where the comment stands on lines above: it deletes no existing special case (FMT-USING-009 is needed for headers on their own lines), so it is not declared. `02` is right.
- No simpler option.

## Output questions

**On the three questions of `02`**

- **Question 1** is undecided, and the outputs shown are right. FMT-USING-011's unchanged text would give B, but 2A changed that requirement for the reason that reaches input 2, so it is to be asked. Its neighbour is shown on one side only: with `using Microsoft.Win32;` on its own line in column 4, the fixes write output A today (run, both inputs). So 3A's reason ("the same output as the neighbour") gives A or B, depending on the neighbour's column. Replace the paragraph *The neighbour* by the one below. Recommendation A, as `02`.
- **Question 2** is undecided but incomplete. (a) The formatter has the same case behind a header's comment, which no answer decides; "Whole-document formatting writes the output of B in every case" is true only behind a `;`. (b) RH5020 does not report the input, but reports output A. In 3A the comment was reported before the fix too, so that answer did not weigh this. My recommendation is B.
- **Question 3** is undecided for input 2. For input 1, FMT-DOC-014 (unchanged) already asks for A: `/* v */` in the same place gets it. "The code fixes are not offered for these inputs, today and in both options" is wrong for A: the fix is withheld today only because the comment's line is joined to the `;` or `{`. In a scratch copy that writes the line break, `apply-fix.sh RH7207` offers the fix behind `{` and both `;`, for `/* v */`, `/** v */`, and both in two-line form; behind `/* h */` it stays withheld. Neighbour today: with `using Microsoft.Win32;` on its own line, the fix is offered.

**1 · replacement for the neighbour paragraph**

The neighbour, unchanged in both options: when `using Microsoft.Win32;` already stands on a line of its own, its column decides. In column 0, the fixes write the output of B today; in column 4, the output of A. Whole-document formatting gives the same text for A and B.

**2 · Formatter and RH7201 to RH7207 code fixes · a blank line above the comment**

Input 1 (code fixes):
```csharp
namespace N; using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

Input 2 (formatter; no code fix is offered):
```csharp
/* h */ using Microsoft.Win32;

// v
using System;

class C
{
    int x;
}
```

Before (`main`), input 1:
```csharp
namespace N; // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Before (`main`), input 2:
```csharp
/* h */ // v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A, input 1: no blank line. RH5020 (*Comments should be preceded by a blank line*) then reports the comment, which it does not do on the input.
```csharp
namespace N;
// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A, input 2:
```csharp
/* h */
// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, B (recommended), input 1: the author's blank line stays.
```csharp
namespace N;

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, B, input 2:
```csharp
/* h */

// v
using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Input 1 stands for the `;` of an extern alias directive too. Behind a `{`, and behind a comment on the line of the `{`, no blank line is written in either option. Behind a `;`, whole-document formatting writes the blank line in either option.

The neighbours, unchanged in both options: when `using Microsoft.Win32;` already stands on the line below `namespace N;` or below `/* h */`, the blank line is lost today, as in A.

Why B: the author's blank line stays, and the fix does not cause a diagnostic that was not there before.

For the lead: what speaks for A is the same output as the neighbours. The two inputs may be answered differently. B is one cheap condition (the phase already records which comments had a blank line above them).

**3 · Formatter and RH7201 to RH7207 code fixes · a comment that starts the directive's own line**

Input 1:
```csharp
namespace N; using Microsoft.Win32;
/** v */ using System;

class C
{
    int x;
}
```

Input 2:
```csharp
/* h */ using Microsoft.Win32;
/* v */ using System;

class C
{
    int x;
}
```

Before (`main`), input 1, formatter (code fixes: not offered):
```csharp
namespace N; /** v */

using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

Before (`main`), input 2, formatter (code fixes: not offered):
```csharp
/* h */ /* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A (recommended), input 1, formatter:
```csharp
namespace N;

/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A, input 1, code fixes, which are then offered:
```csharp
namespace N;
/** v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, A, input 2, formatter (code fixes: still not offered):
```csharp
/* h */
/* v */ using System;

using Microsoft.Win32;

class C
{
    int x;
}
```

After, B: both as today, and no code fix is offered.

The complete list: input 1 stands for `/** */` behind a `{` and both kinds of `;`, input 2 for `/* */` and `/** */` in both places. Each holds also for a comment that starts above the directive and ends on its line:
```csharp
/* v1
   v2 */ using System;
```
Behind the `;` of an extern alias directive, the formatter writes no blank line above the comment, and RH5020 reports it, as it does today for `/* v */` there. With `/* v */` instead of `/** v */`, the formatter already gives the output of A for input 1; only the code fixes change, from not offered to offered, also behind a `{`. The neighbour: when `using Microsoft.Win32;` already stands on a line of its own below `namespace N;`, the code fixes are offered today and write the output shown for A.

Why A: the comment started its line in front of its directive, and `/* v */` already keeps that place behind a `;` and a `{`.

## Internal choices

- **FMT-USING-011, *Behind an opening brace*, is a list of one token.** Its cause is the line break of FMT-USING-013: once it is written, the line of the original first directive no longer starts the block. If question 1 is answered A, state it by that cause and drop the brace from the title, the text, and from SHARED-USING-010, FMT-PIPE-030, and the change doc. If B, the brace is a real boundary and stays. Recommended: wait for the answer.
- **"on a line of its own above the directive's line"** in FMT-USING-013 leaves a comment open that starts above and ends on the directive's line. Under 3A, write "starts its line in the source"; under 3B, "ends on a line above the directive's line".
- **Change 4 of the change doc, behind a `;`:** "`// v` starts the next one" is not the output. FMT-BLANK-011 puts a blank line there: `namespace N; /* h */`, blank line, `// v` (run). FMT-USING-013 has no example of it either. Add it to both; the output follows from the unchanged requirement.
- **FMT-USING-011's `Why:`** says that formatting the fix's result "changes nothing in the block". That holds only where the comment stands in the formatter's column; with `// v` in column 0 or 8, formatting moves the lines. Recommended: limit the sentence.
- **FMT-USING-013, last sentences of `Why:`** — "They leave the blank line above a comment to the author" and "give the same output here" contradict each other once the source has a blank line. Keep only the one that the answer to question 2 supports.
- **Which blank line the first position keeps** is stated nowhere for the neighbour whose first directive starts its line. FMT-USING-010 covers only a directive that continues a group. Recommended: one sentence next to the answer to question 2.

## Issue goals

- "Done when" lists three tokens and two comment kinds. Widen it to the header's comment (answered, 4A) and all four kinds. Visible, already answered.
- "after one run": keep. The stale statement about a second run is dropped; nothing visible.
- The issue's `bug-fix` lane is a proposal; the lead's decision 1 stands.

## Architecture findings

_None._ The line break in the using phase is no prediction: the line-break phase sees an ended line. The fixes run the using phase alone, so the break cannot sit in the line-break phase.

## Follow-up candidates

- **The fixes of RH7201 to RH7207 drop the blank line above the comment that takes the first position when the first directive starts its line.** `namespace N;` / `using Microsoft.Win32;` / blank line / `// v` / `using System;` becomes `namespace N;` / `// v`, and RH5020 reports it afterwards. The formatter does the same below `/* h */` or `// h`. Damages no code; no corpus hit named. The same question as 2, with the options "as today" and "the blank line stays".
- The candidate of `02` (columns when the first directive starts its line in column 0): confirmed by a run; same class, damages no code.
- RH5020 reports `/* v */ using System;` below `extern alias X;` or below a directive of the same group in the formatter's output. Known: FMT-BLANK-018 states it, and `squad/deferred/glued-comment-in-front-of-statement-rh5020.md` holds the case for statements. Extend that entry; no new issue.
