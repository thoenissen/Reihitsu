Role: auditor
Commit: 1557d03f9bec042fb49b5566809c3b9c4978a516
Verdict: findings

## Scope

Repair delta: `git diff 83c416197af043774d6e4e319ea62a26e5d1b9bd HEAD` without `sdd/work/`, at full depth. Head `1557d03f9bec042fb49b5566809c3b9c4978a516`; `origin/main` is `368f1a3869848f8912adb2e1e083044e32ba3164` (`git ls-remote` gives the same) and is the merge base. The working tree was clean, and the diff is what the handovers describe. The prompt carried no intended fix or hoped-for verdict. The repair changed requirements of the specs, and the diff of those requirements was audited with it; it reaches no unrelated surface.

**Previous finding:** #1 — `closed`. Every member its table lists holds: the rows are tests, and the validator's run of the analyzer tests on this code passed. A member it did not name fails and is finding 2.

**How it was checked.** Every changed production file was traced. A disposable program outside the repository, deleted afterwards, ran the Release assemblies of this code next to those of `origin/main`, built in a temporary directory:

- **Gaps with skipped text:** 60,000 random gaps in the header, between members, in namespaces of both forms, and in front of switch sections, LF and CRLF; 46,136 parse without an error, 39,219 of them hold skipped text. A second formatter pass changes nothing in any of them. No rule of RH5050 to RH5053 reports over skipped text. Comparing the output with `main`'s gave findings 3 and 4.
- **Syntax errors:** about 590,000 random broken headers. In two of the three runs, the fix of about a third of the reported elements was applied (about 29,000 in the larger run), and the rule run again. This gave finding 2. The other reports with an error positioned at the element are about the next element, or about code in front (decision 14, SHARED-HEADER-006).

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 2 | high | `src/Reihitsu.Analyzer/Core/HeaderElementGapUtilities.cs`, `IsBlankLineMissing`; its callers `HeaderElementBlankLineAnalyzerBase.OnScope` and the fix base in `Reihitsu.Analyzer.CodeFixes/Base` | FC-001, FC-007, FC-017 | #1 | same requirement (SHARED-HEADER-001, -004, -006) | The rule reports over skipped text, also where the blank line exists, and the fix breaks a line of the next element and never clears the diagnostic. See below | Refuse by the cause in `IsBlankLineMissing`: miss nothing when the two tokens are not adjacent (`lastToken.FullSpan.End != nextToken.FullSpan.Start`), because an empty token between them then holds text |
| 3 | high | `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTriviaBoundaryRewriter.cs`, `StartsMemberHeaderElementOrSwitchSection`, `case UsingDirectiveSyntax` | FC-002, FC-003, FC-017 | – | PR-introduced (FMT-BLANK-011, FMT-BLANK-026, decision 17) | Between two using directives, the blank line above a comment next to skipped text is no longer written, although the specs except that gap. See below | Count a using directive only when it is the first of its block, as the case above does for a top-level statement; add the rows below |
| 4 | medium | `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-010, against FMT-BLANK-026 in `sdd/specs/formatter/blank-lines.md` | FC-013 | – | PR-introduced | FMT-BLANK-026 now keeps a comment without its blank line, and RH5020-001 and RH8303-001 report it. SHARED-DIAG-010 forbids that for a layout rule and lists its exceptions; this is none of them. See below | Name the exception in SHARED-DIAG-010, and RH8303 next to RH5020 in the *Why* of FMT-BLANK-026 and in visible output change 15 |

### Finding 2

`using System;` / `partial int x;` (a slash separates two lines). The compiler reads a declaration that lacks its type and its name: two empty tokens directly behind the `;`, and `partial int x` as skipped text on the second one. `GetNextToken` passes over empty tokens, so the rule takes the last `;` as the first token of the next element. `HoldsSkippedText` and `HasSyntaxError` read only the trivia and the errors of the two outer tokens, so neither sees the text in between.

- RH5051 reports the using directive.
- The fix writes `using System;` / `partial int x` / `;`. The diagnostic stays, so every further application breaks in the same place again.
- `using System;` / (blank) / `partial int x;` is reported as well, although the blank line exists (SHARED-HEADER-001), and gets the same fix.

The file does not compile, and only a line break is inserted, so no code changes its meaning. It is high as a fix that does not converge and as a broken requirement. The code is the same at `83c41619`; the first audit named no failing input for RH5051 and compared reports only with the errors of the outer tokens.

| Input behind the element | Result |
|---|---|
| `partial int x;`, `partial` / `int x;`, `partial` / `var x = 1;`, `partial readonly int x;`, `partial` / `string s = "a";` behind `using System;` | fail: reported, `;` moved to a line of its own, reported again |
| `partial public int X;`, `partial List<int> x = new();` | fail: broken at `public` and at `new` |
| with a blank line above; with `// c`, `#error E`, or `#endregion` in front of `partial` or of `int` | fail in the same way; the error of the directive does not silence the rule either |
| `partial` / `int x` / `class C;` | fails: the blank line goes above `class C;`, two lines below its place |
| behind `extern alias X;` (RH5050) and `[assembly: A]` (RH5052) in a file | fail |
| RH5053, and RH5050 and RH5051 inside a namespace | hold: there `partial int x;` is a field |
| `partial x;`, `partial void M();`, `partial class`, `partial const int X = 1;`, `where` / `async` / `: x`, `[ "a"`, `= 1;`, `++;`, `::` | hold: no empty token with text stands between the two, and the fix converges |

All members found start with a top-level `partial` in front of what reads as a variable. The suggested check does not touch the holding rows; the rows of decision 14 have no text between the two tokens.

### Finding 3

`using System;` / `#pragma foo` / `) // note` / `// c` / `#nullable enable` / `using System.Text;` / (blank) / `class C;` compiles apart from warnings. `main` writes a blank line above `// c`; this code leaves the file unchanged, and RH5020 then reports the comment. FMT-BLANK-011 and FMT-BLANK-026 say that this gap "is not one of these gaps", and the change doc says "Between two using directives, the output does not change".

The using phase writes the blank line only where no directive stands below the comment. Otherwise FMT-BLANK-011's own code has to, and there the new predicate answers `true` for every using directive. The one test of this gap has no directive below the comment. 210 combinations, LF and CRLF, against `main`:

| Axis | Members |
|---|---|
| Around the skipped text | `) // note`, `) /* n */`, `/* n */ )`, or a blank line above the `#pragma`: fail; `)` alone or on two lines, without that blank line: hold (`main` writes nothing there either, the registered candidate) |
| Comment | `// c`, `/* c */`, `/// c`: all fail |
| Below the comment | `#nullable enable`, with and without a blank line above it, `#pragma warning disable X`, `#pragma foo`, an `#if` group, a region pair: fail; nothing: holds |

72 of 210 differ from `main`, the same under LF and CRLF; every one is a missing blank line.

### Finding 4

`using System;` / `#pragma foo` / `)` / `// c` / `class C;`, formatted: unchanged, and RH5020 reports `// c`. With `/// <summary>` in place of `// c`, RH8303 reports. `main` writes the blank line, and neither reports. Both rules' fixes only insert the blank line, and the formatter keeps it, so nothing oscillates. The output itself is decided (decisions 13 and 15). What is missing is the statement: a MUST NOT of SHARED-DIAG-010 now contradicts RH5020-001 and RH8303-001, and only the *Why* of FMT-BLANK-026 mentions it, for RH5020 alone. It holds for every gap FMT-BLANK-026 refuses.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The gap holds skipped text (`GapSeparationPoints.HoldsSkippedText`), formatter | top-level trivia behind the token in front and in front of the next one | the same call in the member, header, switch, and comment code | yes; the formatter receives no file with an empty token that holds text, because such a file has a syntax error | holds |
| The same, rules and fixes | the same two tokens | SHARED-HEADER-006: the whole gap | no, where an empty token lies between | finding 2 |
| A syntax error in the element or the gap (`HasSyntaxError`) | all errors of the element, or of the head's keyword, name, and `;`; those of the next token | SHARED-HEADER-006 | yes for the element and the head; not for an empty token between | finding 2 |
| Which gaps withhold the comment's blank line (`StartsMemberHeaderElementOrSwitchSection`) | the elements that start at the token | FMT-BLANK-026 | no between two using directives; yes for members, first top-level statement, enum members, file attribute lists, extern alias directives, switch sections | finding 3 |
| Whether the gap starts a line (constructor) | trailing trivia of the token in front, or the trivia before the start index | the callers' code before the repair | same result | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Skipped text in these gaps | `GapSeparationPoints.HoldsSkippedText`; `TargetAttributePlacementCodeFixProviderBase.HoldsSkippedText` asks about the gap around a moved list | one owner |
| Where the blank lines go | `GapSeparationPoints`, unchanged | one owner |
| Which gaps FMT-BLANK-026 is about | the member, header, and switch rewriters by their visits; `StartsMemberHeaderElementOrSwitchSection` for the comment, which has no visit of its own | justified; differs in finding 3 |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `SkippedTextBlankLineTests`, all but the next row | no blank line and no line break in such a gap; the neighbors get theirs | any other text | exact output, LF and CRLF, second pass | adequate |
| `SpecExampleCommentBelowSkippedTextBetweenUsingDirectivesGetsTheBlankLine` | the gap between two using directives is laid out as before | a missing blank line | the same | too narrow: finding 3 |
| `SyntaxErrorBehindTheElementInFrontOfAnotherOneSilencesTheRule`, `SkippedText…SilencesTheRule`, `SkippedUsingKeyword…`, `SkippedTextBehindTheHead…` | no report over skipped text or an error in the gap | a report | LF and CRLF, both documentation modes | adequate for the members of finding 1; no row for finding 2 |
| `SyntaxErrorOfTheNextElementPlacedBehindTheElementChangesNothing`, `SyntaxErrorElsewhereChangesNothing`, `SyntaxErrorOfANeighborChangesNothing` | report and fix stay | silence, another text, a second iteration | the same, exact fix | no row in which the next element starts with an empty token that holds text: finding 2 |
| `TextOfADirectiveOrACommentIsNotSkippedText`, `SkippedTextSilencesTheRuleForItsOwnGapOnly` | the other side of the check | silence, another text | the same | adequate |
| `RH3202….VerifyFixLeavesGapWithSkippedTextInFrontOfSwitchSectionAsWritten` | the fix writes what the formatter writes | any other text | exact, LF and CRLF | adequate |

**Visible output is decided:** every expected value the repair adds follows from an unchanged requirement, from answer 15 with decision 14, or from leaving a rare class as written (decisions 13, 15, 17, 18). No undecided output.

## Failure classes dismissed

Traced or run, and they hold:

- FC-004, FC-005, FC-019, FC-020, FC-021, matrix *Trivia in a gap* — no comment, directive, or token is lost in any file of the sweep.
- FC-008, FC-009, FC-030 — the fix provider is unchanged; no action without a change.
- FC-010, FC-011, FC-012 — stable second pass in every file; the two passes of decision 13 are gone.
- FC-014 — the construct keeps its formatter phase.
- FC-015, FC-016 — see *Policy ownership*; all four rules and all gaps share the check, apart from findings 2 and 3.
- FC-026, matrix *Picking the last element* — unchanged. FC-027 — both namespace forms and nesting covered.
- FC-031 — the changed summaries describe the code; finding 2 falsifies the sentence that the token behind the gap "holds the gap's trivia", which its repair has to correct if it does not refuse as suggested.
- FC-032 — the assemblies used are of this commit. FC-033, FC-034, FC-035 — inputs as reported; values from the specs.
- FC-044 — both checks read what the parser gives. FC-046 — one pass over the trivia; the errors of a head are read from three parts, no longer from the whole namespace.

Cannot reach the change: FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045 (no token, name, literal, or type is rewritten); FC-028 (no node-level entry point formats these header gaps; the switch gap reads the same two tokens in either); FC-037 (no text-only proof); FC-038 to FC-043 (no shape declared).

## Architecture findings

Finding 2 repeats the class of finding 1: whether the gap behind the element holds skipped text or an error, decided by the analyzer base and `HeaderElementGapUtilities` from the two outer tokens. The components do not hold two copies of the decision; the span they read is narrower than the gap. The suggested refusal by the cause stands in the one method that the rules and the fixes share, and it covers every text an empty token holds.

## Hints
_None._

## Follow-up candidates
_None._ The finds outside the run that the comparison with `main` showed are recorded in `00-lead.md`.
