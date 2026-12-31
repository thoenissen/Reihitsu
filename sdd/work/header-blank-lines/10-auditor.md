Role: auditor
Commit: 83c416197af043774d6e4e319ea62a26e5d1b9bd
Verdict: findings

## Scope

Full audit of `git diff origin/main` without `sdd/work/`. Head `83c416197af043774d6e4e319ea62a26e5d1b9bd`, `origin/main` `368f1a3869848f8912adb2e1e083044e32ba3164`: `git ls-remote` gives the same SHA, and it is the merge base. The working tree was clean, and the diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed. The prompt carried no intended fix or hoped-for verdict.

**How it was checked.** Every changed production file was traced. A disposable program outside the repository, deleted afterwards, ran the Release assemblies of this code (built by the cleaner, no `src/` change since):

- **Gaps, 83,794 generated files, each under LF and CRLF.** The four elements in their scopes (compilation unit; for the directives also the two namespace forms), ten kinds of comment or branch end behind the element, gaps of up to two entries (three for `class C;`) from 22 kinds of comment, directive, group, and blank line, several next elements each. Files the parser rejects: none. Results: a second formatter pass changes nothing; none of the four rules reports formatted code, with documentation comments parsed or not; the report and the fix are the same in both modes; every fix clears its diagnostic in one application and changes nothing but blank lines; formatting the fix result gives the same text as formatting the input. On the about 2,800 files of these with a plain `class C;` behind the element, under LF, no rule of the repository reports more after the fix than before it.
- **Where the formatter inserts a blank line and the rule is silent, or the fix inserts fewer:** all such files have documentation on the element's line with a blank line in the gap (answers 16 and 20), a blank line below a documentation comment that the formatter removes, a region directive's own blank line (answer 11), or `#line hidden`, behind which the compiler shows no diagnostic. Every withheld fix is SHARED-HEADER-005 or SHARED-HEADER-007.
- **Syntax errors:** about 400,000 random headers with broken syntax, comparing the report with the compiler's errors. They gave finding 1. In no input was an element silent without a compiler error behind it.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `src/Reihitsu.Analyzer/Base/HeaderElementBlankLineAnalyzerBase.cs`, `HasSyntaxError` (lines 53 to 75) | FC-001, FC-031, FC-017 | – | same requirement (SHARED-HEADER-006) | The rule reports an element although the parser skips text, or the compiler reports an error, in the gap behind it. See below | Test every error of the element and of the gap against the range, without stopping at the first later one, and treat skipped text in the gap's trivia as an error; correct the comment; add the rows below |

### Finding 1

SHARED-HEADER-006: an element "with text the parser skips or an invalid directive between it and the next element" MUST NOT be reported. The finding is high only as a broken requirement: the file does not compile, no code is damaged, and the report goes away with the error.

`[assembly: A]` / `#error E` / `using class C;` — `RH5052` is reported on the list. The errors are CS1029 in the gap, and CS1041 at `class`.

Two causes, both in `HasSyntaxError`:

- **It stops too early.** `element.GetDiagnostics().TakeWhile(… Start < nextToken.SpanStart)` relies on the comment "the diagnostics of a node are read on demand in source order". They are not in source order: a node, and skipped text, gives its own error before the errors of the trivia inside it. Where the parser attaches the skipped text to the element's last token, an error at the next token comes first, and `TakeWhile` ends before the error in the gap.
- **It reads only the position of errors.** When the only error about the skipped text is located at the first character of the next element, no error starts in the gap, although the gap holds the skipped text.

Members; a slash separates two lines, and the failing ones fail under LF and CRLF:

| Input | Rule | Result |
|---|---|---|
| `[assembly: A]` / `#error E` / `using class C;` | RH5052 | fails, stops too early |
| `[assembly: A]` / `}` / `using class C;` | RH5052 | fails, stops too early |
| `[assembly: A]` / `#endregion` / `using class C;` | RH5052 | fails, stops too early |
| `namespace N;` / `#error E` / `x extern alias X;` | RH5053 | fails, stops too early |
| `namespace N;` / `[assembly: A]` / `x extern alias X;` | RH5053 | fails, stops too early |
| `namespace N;` / `;` / `x extern alias X;` | RH5053 | fails, stops too early |
| `extern alias X;` / `(` / `[module: B] using System;` | RH5050 | fails, stops too early |
| `[assembly: A]` / `using class C;`, and `using namespace N;` | RH5052 | fails, position only |
| `namespace N;` / `x extern alias X;` | RH5053 | fails, position only |
| `[assembly: A]` / `using` / `class C;` (the next element on a line of its own), `[assembly: A]` / `using X;` / `class C;`, `[assembly: A]` / `}` / `class C;` | RH5052 | hold |
| `namespace N;` / `[assembly: A]` / `class C;`, `namespace N;` / `}` / `x extern alias X;` | RH5053 | hold |
| `using System;` / `#error E` or `}` / `using namespace N;`, `using class C;`, or `x extern alias X;` | RH5051 | hold; no failing input was found for RH5051 |
| an error in front of the element (`using namespace N;` / `class C;`, where CS1041 is at `namespace` but about the `using` in front), or in the next element (`using System;` / `[` / `class C;`) | all | reported, as SHARED-HEADER-006 asks |
| skipped text without any compiler error: `using System;` / `#pragma foo` / `)` / `class C;` (only the warning CS1633) | all | reported; the compiler reports no error, so this is no defect. A check on skipped text would make it silent, which the sentence quoted above allows |

`SyntaxErrorBehindTheElementSilencesTheRule` and `IncompleteListIsNotReported` have no row with skipped text and the next element on one line, so all of these are green today.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Where the blank lines go (`GapSeparationPoints.FindMissingBlankLines`) | the leading trivia of the next token, from the first trivia behind the element's line | the formatter (`BlankLineEditor`) calls the same code, from index 0 | yes: `CommentLineUtilities` leaves the same trivia out that the formatter treats as the element's line; checked by the sweep | holds |
| Behind a block, nothing in front of the last `#endif` (`FindLastEndIfLineIndex`); behind a head, nothing below the first whole group (`FindFirstWholeGroupLineIndex`) | all lines of the gap | the code on `main` | same bounds, traced; the inclusive and exclusive ends were adjusted together | holds |
| A comment directly below the element, and a region directive below a line that ends what stands above it (`IsCommentBelowElementOrRegionDirective`) | the line and the one above it | FMT-BLANK-011 and FMT-BLANK-013 | yes; places the formatter has already filled, so its output is the same | holds |
| Documentation on the element's line (`StartsDocumentationOnElementLine`) | trailing trivia of the element and leading trivia of the next token, read as one | `DocumentingCommentUtilities` | yes, in `Parse` and `None` | holds |
| Code on the element's line (`gapAnalysis.HasLineBreak`, `gap.HasLineBreak`) | the whole gap; line breaks inside comments counted by the first only | FMT-BREAK-007, FMT-BREAK-064, RH5030 | yes | holds |
| End of the scope (`nextToken` is none, or the `}` of the scope) | the next token | the formatter's `nextElement == null` | yes | holds |
| A syntax error in the element or the gap (`HasSyntaxError`) | the element's diagnostics up to the first later one, and those of the next token | SHARED-HEADER-006 | no | finding 1 |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Separation points; restoring and switching directives | `GapSeparationPoints`; `BlankLineEditor`, `BlankLineMemberSpacingRewriter`, and `HeaderElementGapUtilities` call it. `OrderingMoveSafety` reads `RestoreKeyword` for pairs of directives, another question | one owner |
| Which comments belong to the element's line | `CommentLineUtilities`, called | one owner |
| Whether a header element misses its blank line, and where the fix writes | `HeaderElementGapUtilities`, called by the analyzer base and the fix base | one owner |
| The blank line above a comment or a region directive | `BlankLineTriviaBoundaryRewriter`, `RegionDirectiveBlankLineUtilities`; `GapSeparationPoints` names the two places behind a header element for the rules | justified by answers 6, 11, and 14; parity shown by the sweep |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `HeaderElementBlankLineTestsBase`, `HeaderBlockBlankLineTestsBase`, all tests except the one below | report, span, exact fix text, one application, Fix All | any other diagnostic, text, or a second iteration | LF and CRLF, `Parse` and `None`, plus the raw text | adequate |
| `SyntaxErrorBehindTheElementSilencesTheRule`; the syntax-error tests of the four classes | no report at any syntax error of the element or the gap | a report | the same | too narrow: finding 1 |
| The four rule classes, their other tests | the element of the rule, its next elements, the last of one, two, and three | another element reported, another text | the same; Fix All per rule in one iteration | adequate |
| `RH5051…CostTests` | linear analysis and registration | ratio above 20 | `LinearCostVerifier`; the other three rules share the code | adequate |
| `HeaderElementBlankLineFormatterTestsBase` and its four classes | formatter output is not reported, SHARED-DIAG-010 | a report, another output | `VerifyFormatter`, exact output | adequate |
| `ExternAliasDirectiveBlankLineTests`, `FileAttributeListBlankLineTests` | FMT-BLANK-026 to FMT-BLANK-028 | any other text | `AssertRuleResult`: exact output, LF and CRLF, second pass, each phase alone | adequate |
| Existing tests with a changed expected value | only the new blank line is added | any other text | unchanged helpers | adequate |

**Visible output is decided:** every changed expected value follows from answers 1 to 20 or the confirmed decisions 6 to 8: the formatter's from answers 1 to 3 and 9, the rules' and fixes' from answers 5 to 8 and 10 to 16, 18, and 20, the pages' from answers 5 and 17. The empty statement behind a file attribute list (`CodeBehindEmptyStatementTests`) is a top-level statement and follows from answer 2.

## Failure classes dismissed

Traced or run, and they hold:

- FC-002, FC-003, FC-005, FC-019, FC-020, FC-021 — both sides of every boundary, each comment and directive kind, on the element's line and below it, in the sweep; matrix *Trivia in a gap* covered.
- FC-004 — only line breaks are inserted; the text without blank lines is unchanged in every file.
- FC-007, FC-008, FC-009, FC-030 — converges in one application; insertions of two gaps never overlap; no action without a place; the fix calls no formatter.
- FC-010, FC-011, FC-012, FC-013, FC-014 — stable second pass, no loop, no report on formatted code, a formatter counterpart for each rule.
- FC-015, FC-016, FC-044 — one owner, see *Policy ownership*; all four elements share it.
- FC-026 and the matrix *Picking the last element* — the element is taken from its list, and the fix finds the token by the end of the diagnostic.
- FC-027 — compilation unit and both namespace forms, elements over several lines.
- FC-032 — the assemblies used are of the audited code. FC-033, FC-034, FC-035 — the issue's inputs are tests as written, and the expected values were written from the specs.
- FC-046 — one pass over the gap; the next token is found by position. A file-scoped namespace occurs once per compiling file. Nested namespaces add no walk per level: each action reads its own gap.

Cannot reach the change:

- FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 — no token, name, literal, expression, or type is rewritten or read.
- FC-028 — no node-level entry point formats a compilation unit or a namespace.
- FC-037 — no text-only proof is claimed.
- FC-038 to FC-043 — no shape is declared or checked.

FC-001, FC-017, and FC-031 are finding 1; no other guard, assertion, or comment of the diff fails them.

## Architecture findings
_None._ The finding of `03-skeptic.md` is resolved. Finding 1 is local to one method.

## Hints
_None._

## Follow-up candidates
_None._
