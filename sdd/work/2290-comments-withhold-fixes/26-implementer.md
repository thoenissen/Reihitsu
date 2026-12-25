Role: implementer
Commit: none, the merge of da0ea35 is in progress and its files are staged
Verdict: blocked only by order: `src/` is resolved and builds; the tests wait for `27-test-implementer.md`

Decision 25, worklist items 1 to 3. Adds to `09-implementer.md` and `22-implementer.md`. No test and no spec was touched. The prompt carried no intended fix and no hoped-for verdict.

## Changes

Only what this step changed on top of the automatic merge.

| File | What changed | Requirement |
|---|---|---|
| `RH5114...CodeFixProvider.cs` | The conflict is resolved to our side: the gap is replaced by a line break and the indentation, without code for comments | SHARED-FIX-017 |
| `Core/CommentLineUtilities.cs`, now `Core/ReportedCommentLineUtilities.cs`, and its two calls in `ReihitsuCodeFixProviderBase.cs` | Renamed. #2486 added a `CommentLineUtilities` in `Reihitsu.Core`; a file in the namespace of ours binds to ours and does not compile | |
| `RH7004...CodeFixProvider.cs` | One of the two conditions #2486 added is deleted, see *Deleted special cases*; the summary follows | SHARED-FIX-017, decision 4 |

Why no comment reaches the gap of RH5114: the two directives share a line, so every comment between them does too, one that spans lines cannot stand there, and a `/** */` in front of a using directive documents nothing. RH5104 therefore reports each of them, and the fix always splits that line.

## For the spec author

- **Code owner to rename:** `sdd/specs/shared/code-fixes.md` (*Code owners*) and the SHARED-FIX row of `sdd/specs/README.md` have to name `ReportedCommentLineUtilities`. The architecture tests do not catch the old name, because the class in `Reihitsu.Core` has it. The SHARED-COMMENT owner `CommentLineUtilities` is that class and stays.
- RH7004-007 stays true: no fix is offered for a comment behind the declaration, now because of SHARED-FIX-017 unless the declaration is the last statement of its block.

## Policy owners

- Which comment documents a declaration: `DocumentingCommentUtilities`, one owner for both sides. #2486 changed `IsDocumentingComment` only for a comment in trailing trivia; the RH5104 fix reads the parsed tree, where no documentation comment is trailing.
- Which comments RH5104 reports: `GetReportedCommentSpans`, not changed by #2486, whose `src/` diff does not touch RH5104.
- Which comments belong to the line in front: `CommentLineUtilities` in `Reihitsu.Core`. It answers another question than `ReportedCommentLineUtilities`, so neither replaces the other.

## Production diff size

Staged against `origin/main` (da0ea35): 11 files changed, 780 insertions(+), 122 deletions(-). No new type.

## Deleted special cases

- RH5114: the code for comments in the gap, as in `09`, in the form #2486 gave it.
- RH7004: the refusal for a documentation comment that the parser gave to the token behind the declaration. If the declaration is the last statement, that token is the closing brace, and the condition that remains covers it. Otherwise the fix changes the comment's line and is withheld, or the declaration stands in an interpolation and the condition below refuses it.

Kept, because an input still reaches them. Rows marked *run* were run below; the others are read from the code.

| Comment handling of #2486 | Input that reaches it |
|---|---|
| RH7004, comment held by the closing brace | `P(); /// note` as the last statement: its line is only re-indented (*run*) |
| RH3102, comment behind the empty statement | `; /// note` in a lambda inside an interpolated string over several lines (*run*) |
| Blank line in front of a statement, RH5030 | `a++; /// note` above the statement: the comment's line does not change (*run*) |
| Blank line, statement on the line of the comment | the same interpolated string |
| Braces around a body | `if (a) /// note` above the body, or `b; /// note` below the header |
| RH5203 | `M(a, /// note` above the argument that moves |
| RH3201 | excepted from SHARED-FIX-017 (*run*) |

## Checks run

- Release builds of `Reihitsu.Analyzer.Package` (with Core, Formatter, Analyzer, CodeFixes), `Reihitsu.Cli`, `Reihitsu.Tooling`, and `Reihitsu.Playground`: 0 warnings, 0 errors.
- `scripts/format.sh` over the four changed files.
- `scripts/apply-fix.sh`, LF and CRLF, on ad-hoc fixtures:

| Rule | Input | Result |
|---|---|---|
| RH5114 | `using System; /** a */ using System.IO;` | no fix; the pair without a comment is split |
| RH5002 | `a++; /// note` above `if` | blank line below the comment |
| RH5002 | `a++; /** same */ if (a > 1) { }` | no fix |
| RH5002 | `/// own line` above `if` | blank line above the comment |
| RH7004 | `/// note` behind the declaration with a statement below it, behind the last statement, and behind the declaration in an interpolation | no fix for any |
| RH7004 | `/// own` on its own line below the declaration | fixed |
| RH3102 | `; /// note`, also in an interpolation; `;` above `/// own` | no fix; fixed |
| RH5104 | `a =` / `1; /// one`; `M(a, /** x */ 2);`; `/** d */ a =` / `2; // two` | above each statement; `// two` below `/** d */` |
| RH3201 | empty `///` and `/** */` behind and in front of code | removed |
| RH5030 | `} /// note` | blank line below it |

No test ran: the analyzer tests hold conflicts, and the prompt limits the builds to `src/`.

## Disputed tests or scope

_None._ For the test implementer: tests of #2486 whose fix changes the line of such a comment expect a fix that is now withheld (decisions 16 and 25).

## Architecture findings

_None._

## Follow-up candidates

_None._
