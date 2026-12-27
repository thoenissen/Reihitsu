Role: auditor
Commit: 049a34455a3658c017de180f81ea5302a08884d1
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Head `049a3445`, base `origin/main` = `2803b10e` (confirmed with `git ls-remote`, contained in the branch). Full audit, the run's first. The diff is what the handovers describe: 3 production files, 1 test file, the RH8402 spec, the ledger, the change doc. `scripts/lane-check.sh behavior-change`: confirmed.

Method: static tracing of the diff and its counterparts (`ReihitsuCodeFixProviderBase`, `LineEndingUtilities`, `DocumentationAnalysisUtilities`, `ConfigurationManager`'s rules in RH0001, RH5020, SHARED-FIX-003, SHARED-FIX-017). No test was run by this role, because no finding turned on one; the green results are the cleaner's (427 passed) and the spec checker's (368 passed).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Does the file start with a `#!` line, and where does the header start (`GetHeaderStart`) | characters 0 and 1; then the first line of `SourceText.Lines`, line break included | the parser's shebang directive trivia, whose full span ends behind the same line break | `SourceText.Lines` and the parser both end the line at `\r\n`, `\n`, `\r`, U+0085, U+2028, U+2029. `# !` and `#!` behind white space are CS9378 in the input and stay outside, as RH8402-008 states | holds |
| Which trivia the fix scans (`FullSpan.Start >= headerStart`) | leading trivia of the first token behind the `#!` line | `headerStart` of the analyzer's comparison | same helper, same text. For a file without `#!` the start is 0, so every trivia passes and the result is the old one. A file that ends on its `#!` line leaves no trivia, so the span is empty at the end of the file | holds |
| Is a line break needed in front of the header (`EnsureHeaderIsSeparated`, first condition) | the one character in front of the replaced span | `EndIncludingLineBreak` of the first line | true only when the file ends on its `#!` line; never for a start of 0 | holds |
| Is a line break needed behind the header (second condition) | the character at the end of the replaced span | RH8402-005, RH8402-006 | unchanged except for the parameter; prefixing the line break does not touch the header's end that the condition reads | holds |
| Which line break the comparison uses | first line break of the text behind the `#!` line | the line ending the fix writes, detected on the whole file | the fix's own first line break is the first one behind the `#!` line, so a corrected file is not reported again, whatever ends the `#!` line | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Where the header stands | `CopyrightHeaderTemplateResolver.GetHeaderStart` only (`rg "GetHeaderStart\|'#'\|ShebangDirective\|== '!'" src`); the method of the same name in `CommentPositionUtilities` answers another question about statements | one owner |
| What ends a line | `LineEndingUtilities.IsLineTerminator`, `SourceText.Lines`; no new copy | one owner, reused |
| Line ending the header is written in | `LineEndingUtilities.DetectEndOfLine` on the whole tree | unchanged |
| Withholding for a comment on a line of code | `ReihitsuCodeFixProviderBase` (SHARED-FIX-017) | unchanged; no private guard added |

## Assertion adequacy
Every fix test goes through the batch verifier: exact text, diagnostic at (1,1), no second report on the fixed text, and Fix All. Compiler errors count except where noted.

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixWritesHeaderBehindTheShebangLine` (9 rows) | text behind `#!` treated as any other file's; the `#!` line kept | header in front, old header or blank line left, a changed `#!` line | LF and CRLF, exact text | adequate |
| `FixWithHeaderEndingInLineBreakWritesOneLineBreakBehindTheHeaderBehindTheShebangLine` | one line break behind the header | a doubled or lost line break | LF and CRLF | adequate |
| `HeaderBehindTheShebangLineIsNotReported` | the analyzer accepts the header there | any diagnostic | LF and CRLF | adequate |
| `FixIsWithheldForAnOldHeaderOnTheLineOfTheCodeBehindTheShebangLine` | reported, no fix | the file changes or the diagnostic is missing; the second file proves that Fix All ran | LF and CRLF | adequate; it uses the delimited header, while the spec example stands under the `//` header. The base class compares the comment's line, which both headers remove, so the two do not differ |
| `FixKeepsTheLineBreakOfTheShebangLineInAFileWithMixedLineEndings` | detection counts the `#!` line's break; the comparison does not use it | comparing with the file's first line break reports the result again; the tie row fails when the break is not counted | exact text, header of three lines | adequate |
| `FixWritesHeaderBehindTheLineTerminatorOfTheShebangLine` | every single-character terminator ends the line | header at another position | LF and CRLF for the other lines | adequate |
| `FixPutsALineBreakBehindAShebangLineThatEndsTheFile` | a line break in front of the header, `Environment.NewLine` | header on the `#!` line | exact text | adequate |
| `FixWritesHeaderAtTheEndOfAFileThatHoldsOnlyAShebangLine` | no extra line break on either side | a doubled line break | LF and CRLF | adequate |
| `DocumentationCommentBehindOldHeaderBehindTheShebangLineIsKept` | same result in `Parse` and `None` | the comment replaced with the old header | exact text | adequate |
| `FixWritesHeaderBehindTheShebangLineInAProjectThatIsNoFileBasedProgram` | the characters decide | header in front | compiler errors ignored, as the input has CS9314 | adequate |
| `FixInsertsHeaderInFrontOfAShebangLineThatDoesNotStartTheFile` | `#!` elsewhere is no `#!` line | header behind it | compiler errors ignored, as the input has CS9378 | adequate |
| `FixInsertsHeaderInFrontOfAFileBasedProgramDirective` | `#:` is not `#!` | header behind `#:` | LF and CRLF | adequate |

Visible output (check 10): every expected value is decided by the recorded answer (batch 1, A), by RH8402-005 for the line ending, or by the answered pattern recorded as decision 1 and change 6. The rule page is unchanged.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — traced above; both sides of each boundary hold.
- FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — nothing in front of `headerStart` is touched. Behind it, every directive (`#:`, `#pragma`, `#if` with disabled text), `///`, and `/** */` ends the scan as in a file without `#!`; `//` and `/* */` are the run RH8402-006 names; a comment on the line of code withholds the fix.
- FC-006 — the header now stands behind `#!`. A configured header cannot itself bring `#!` or code: RH0001-006 requires a comment header, and RH8402-001 checks nothing otherwise.
- FC-007 — one application silences the diagnostic for every row. RH5020 does not report the header below `#!`: it follows a directive, and no token stands in front of it.
- FC-008, FC-009 — one diagnostic per file, unchanged `BatchFixer`; the edit is never empty for a reported file.
- FC-010 to FC-014, FC-028, FC-029, FC-030, FC-038 to FC-043 — the fix calls no formatter entry point, no phase changes, and no shape is declared unsupported.
- FC-015, FC-016 — one owner; `#!` is the only construct that must be the file's first characters, and `#:`, `#define`, and `#pragma` accept a comment in front. The skeptic's run over all fixes found no sibling.
- FC-017, FC-033, FC-034, FC-035 — tests compile as file-based programs with `FileBasedProgram`, use the reported shape, cover LF and CRLF, and 28 of the 31 cases were red before the production change; the other 3 pin unchanged boundaries.
- FC-018, FC-022 to FC-027, FC-036, FC-045, and the matrices *Both sides of a removed token*, *Parents of the handled node*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor token*, *A directive in the span an ordering fix moves*, *Tab width* — no token, node, name, type, or column is read or rewritten.
- FC-031 — every changed summary and comment read against its code; they agree.
- FC-032 — the last compiled change (`85c11ee`) precedes the cleaner's build and tests.
- FC-037 — no text-only claim is made.
- FC-044 — two characters and a line end are read; nothing is modelled.
- FC-046 — constant work per file besides the line table that was built before; no walk, no recursion.

## Architecture findings

_None._

## Hints

- `GetHeaderStart` implements RH8402-008, but its type, `CopyrightHeaderTemplateResolver`, is a code owner of RH0001. The type already implemented RH8402-002 on `main`, a type may have one owning spec only, and the shared position was the lead's decision 2.
- `GetHeaderStart` is not tested with a file of one character. The length check in front of the index covers it by reading; `EmptyFile` covers length 0.

## Follow-up candidates

_None new._ The candidate in `00-lead.md` (the CLI skips a file that starts with `#!`) is close to the register entry `squad/deferred/file-based-app-directive-skipped-as-syntax-error.md`, which records the same skip for a file that starts with `#:`; the cause, parsing without `FileBasedProgram`, is the same.
