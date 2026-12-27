Role: auditor
Commit: 6e6390aec4dc6f6af34e439c113cbd06ee05f02d
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `6e6390a`, `origin/main` `09564af` (read again with `git ls-remote`), which is the merge base. The diff is what the handovers describe: one production file, one test file, two specs, one change doc, the work folder. `scripts/lane-check.sh behavior-change`: confirmed. The run edits nothing outside its scope.

Own runs: `scripts/apply-fix.sh RH8402`, 25 fixtures over 7 configuration runs, LF and CRLF arms. Every reported file was `fixed` in one iteration; no `not-converged`, `no-progress`, or `invalid-result`. One CRLF arm showed `line-ending-drift`, as RH8402-005 requires: its file has two U+2028 and one `\r\n`, so FMT-PIPE-007 detects `\n`. No test was re-run.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.EnsureHeaderIsSeparatedFromCode` (the `'\r'`/`'\n'` check), and `EndsWithLineBreak` in the same file | FC-015, FC-016 | – | same requirement (pre-existing code that the change newly exposes) | The fix writes a superfluous blank line when the line of the run's last comment ends in U+0085, U+2028, or U+2029. Details below | Ask `LineEndingUtilities.IsLineTerminator` in `EnsureHeaderIsSeparatedFromCode` and `LineEndingUtilities.EndsWithLineTerminator` instead of the private `EndsWithLineBreak`. This removes a copy and adds no special case. Add a fix test per Unicode terminator, for a newly reported header. Correct "The code fix is unchanged" in the change doc, and the RH8402 lines of `squad/deferred/line-start-and-line-terminator-copies.md` |

### Finding 1

Configured header of the spec, `H`; the file is `H` + ` extra` + U+2028 + `namespace N;`. `main` accepts it (prefix comparison); this change reports it, and the fix gives

```
// <copyright file="XLS.cs" company="Example">\n
// Copyright (c) Example.\n
// </copyright>\n
<U+2028>namespace N;
```

U+2028 already ends the header's line, so the added `\n` makes an empty line. RH8402-006 keeps the line break that ends the run's last line and everything behind it as they are, and has the fix write one only "when text follows the run's last comment on its line". No text follows here. RH8402-003, as this run writes it, names these three characters as line breaks, so analyzer and fix now answer "is this a line break" differently for the same file.

Medium and not high: nothing of the user is lost, the result compiles, the fix converges, and the characters are rare. It blocks because the run turns accepted files into reported ones that get this output.

Class, all members run:

| Member | Result |
|---|---|
| Header without a final line break; U+0085, U+2028, U+2029 behind ` extra` | **fails** (three of three); newly reported |
| The same behind `/* Copyright (c) Example. */ // note` (U+2028) and `/* n */` (U+0085); two U+2028 | **fails**; newly reported |
| The same behind an old header, `// Copyright (c) Old Corp.` | **fails**; also on `main` |
| Configured header that ends with U+2028: `namespace N;`, and an old or continued header in front of an LF | **fails**: U+2028 and a `\n`, so a blank line; also on `main` |
| Configured header that ends with U+2028, U+2028 behind ` extra` | **fails**: two superfluous line breaks |
| Header that ends with `\n`; the three Unicode terminators behind ` extra` or an old header | holds: one line break, no blank line |
| LF, CRLF behind the run | holds |
| Lone `\r` behind the run | holds by tracing; `apply-fix.sh` cannot test it |
| A file with a correct header and any of the six terminators | holds: not reported (`LineTerminatorBehindTheHeaderIsNotReported`) |

`CopyrightHeaderTemplateResolver.NormalizeLineEndings` holds the third copy of the same set: it leaves a U+2028 inside or at the end of the configured header as written, although RH8402-002 and RH8402-005 normalize every line break of it. The change does not reach it, so it is not required here. `LineEndingUtilities.WriteLineBreaks` would replace it, and would settle the rows with a header that ends in U+2028 for both analyzer and fix; the lead decides whether to take it along (`squad/findings.md`, *Scope*).

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Header is followed by a line break or the end of the file (`StartsWithHeader`, equality) | The file's first N lines without the last line's terminator, N being the header's line count; white space at line ends removed | RH8402-003 | Same span: whole last line, by characters. A file with fewer lines is unequal | holds |
| Header brings its own line break (`StartsWithHeader`, prefix) | The first N lines, N counting the empty line behind the final break | RH8402-003, third bullet | The prefix includes the break, so only the next line is free; a file without the break is reported | holds |
| Header ends with a line break: `LineEndingUtilities.EndsWithLineTerminator` in the analyzer | Last character, five terminators | `EndsWithLineBreak` in the code fix: `\r`, `\n` | Differ for U+0085, U+2028, U+2029 | finding 1 |
| Line break behind the replaced run (`EnsureHeaderIsSeparatedFromCode`) | One character, `\r`, `\n` | `StartsWithHeader` through `SourceText.Lines`; `ScanLeadingTrivia` through `EndOfLineTrivia`: all terminators | Differ for the same three | finding 1 |
| Fix withheld for code on the header's line | Base class, SHARED-FIX-017 | RH8402-003 example, answer 2A | Withheld for a header in the run; offered where the header goes above an unchanged line (answer 3A) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| File starts with the header | `StartsWithHeader` only | one owner |
| What is a line terminator, in RH8402 | `LineEndingUtilities.IsLineTerminator` (analyzer); private copies in the code fix (`EnsureHeaderIsSeparatedFromCode`, `EndsWithLineBreak`) and in `CopyrightHeaderTemplateResolver.NormalizeLineEndings` | finding 1 |
| White space at line ends | `LineEndingUtilities.TrimLineEnds` | one owner |
| Which comments the fix may remove | RH8402-006, named by SHARED-FIX-003 | one statement, one reference |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TextBehindTheHeaderOnItsLastLineIsReportedAndReplaced` | Reported, exact fixed text | Prefix comparison | `VerifySpecificationFileFixInBothLineEndings`: exact text, LF and CRLF, fixed state without a diagnostic | adequate for LF and CRLF; no Unicode terminator (finding 1) |
| `CommentOnTheLineBehindTheHeaderIsNotReported` | Next line is free | Comparison beyond the last line | exact diagnostics | adequate |
| `LineTerminatorBehindTheHeaderIsNotReported` | Six terminators end the header | A set of only `\r` and `\n`, in either branch | exact diagnostics | adequate |
| `InvisibleCharacterBehindTheHeaderOnItsLastLineIsReported` | U+FEFF, U+001A are text | Treating them as white space | exact diagnostics | adequate |
| `FixWithHeaderEndingInLineBreakReplacesAHeaderWithoutALineBreakDirectlyBehindIt`, `HeaderEndingInLineBreakIsNotReported`, `HeaderEndingInTwoLineBreaksNeedsTheBlankLine` | The prefix branch | Equality there, or dropping the final break | as above | adequate |
| `CodeBehindADelimitedHeaderOnItsLineIsReportedWithoutAFix`, `CodeBehindADelimitedHeaderThatSpansLinesIsReportedWithoutAFix` | Reported, fix withheld | A changed file, or no diagnostic | `VerifyFixIsWithheld`: second file proves that Fix All ran | adequate |
| `CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced`, `DelimitedHeaderAtTheEndOfItsLineIsNotReported` | Comment removed, documentation comment kept; white space ignored | Exact text differs | as above | adequate |
| `FixKeepsAHeaderLineWithoutTheWordCopyrightBelowTheHeader`, `FixReplacesAHeaderLineWithoutTheWordCopyrightTogetherWithAnOldHeader`, `FixReplacesANoteTogetherWithTheOldHeader` | RH8402-005 and RH8402-006 on each side of the word | Exact text differs | as above | adequate |
| `TextBehindTheHeaderOnItsLastLineIsReportedWhenDocumentationModeIsNone` | Same verdict and text in mode `None` | A verdict from trivia | documentation mode set on the project | adequate |
| `FixIsWithheldForAnOldDelimitedHeaderFollowedByCodeOnItsLine` | Unchanged | – | extracted helper, same input and assertions | adequate |

Every expected value is decided: by answers 1A, 2A, and 3A, by unchanged requirements, or (documentation comment on the header's line) by answer 2A as decision 5 and change 3 of the change doc record.

## Failure classes dismissed

- FC-001, FC-002, FC-003 — checked: whole last line, both sides of the boundary, tested.
- FC-004, FC-005, FC-019, FC-020, FC-021 — the fix's span is unchanged; `#pragma`, `#region`, `#if false`, `///`, and `/** */` on the next line were kept; removed comments are answer 1A.
- FC-007, FC-008, FC-009 — one iteration everywhere, one diagnostic per file, no `no-progress`.
- FC-017, FC-033, FC-034, FC-035 — see the table above; the issue's own shape is a test, expected values come from the spec.
- FC-031 — summary, returns text, and inline comment describe the new code; no `TODO`, no tracker number.
- FC-032 — the lead's Release build is of this head; the later commits of the run are Markdown.
- FC-037 — not a text-only change, no such claim.
- FC-046 — reads the first N lines once; linear in the header.
- FC-006, FC-018, FC-022 to FC-030, FC-036, FC-044, FC-045 — no syntax is rewritten, renamed, or bound; the rule compares characters.
- FC-010 to FC-014 — no formatter phase changes; a content rule (SHARED-DIAG-010).
- FC-038 to FC-043 — no unsupported shape is declared or checked.
- Matrices: of those for every change, only *Trivia in a gap* and *Cost on the analyzer path* apply; both walked above.

## Architecture findings

_None beyond finding 1, whose cause is a private copy of a shared predicate: `EnsureHeaderIsSeparatedFromCode` and `EndsWithLineBreak` against `LineEndingUtilities`; the input that shows them disagreeing is in *Finding 1*. The narrow fix removes both copies and needs no new structure._

## Hints

- A configured header that is itself a documentation comment (`/// <copyright>Example</copyright>`, `/** Copyright Example */`; RH0001 accepts both) and is followed by text on its line is newly reported, and the fix writes the header above it, so it stands there twice, although it contains the word `copyright` (run). RH8402-005 decides this output, because a documentation comment is never part of the run, and it is the output of answer 3A. The change doc shows it only for headers without the word; one line under `Review notes` would tell the maintainer.
- The change doc's `Decisions` paragraph for answer 2A still does not name the kept documentation comment (`09-spec-checker.md`, note).

## Follow-up candidates

- Cleanup, only if the lead leaves it out of the repair: the copy in `CopyrightHeaderTemplateResolver.NormalizeLineEndings`, already in `squad/deferred/line-start-and-line-terminator-copies.md`. That entry says "no output difference was checked"; there is one: a configured header with U+2028 keeps it in the written header. No damage to user code, `no corpus hit`.
