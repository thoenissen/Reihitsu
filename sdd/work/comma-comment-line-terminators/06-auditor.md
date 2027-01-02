Role: auditor
Commit: ecfab77bf60a8354deaa1e566c45061c9a375d82
Verdict: pass

## Scope
Full audit of `ecfab77bf60a8354deaa1e566c45061c9a375d82` against `origin/main` `fdd86243abf86c78b1e3f1776296c65087eb90f2`, which is the merge base and the SHA `git ls-remote` gives. The diff holds what the handovers describe: one production line in `PrecheckPhase.VisitGapTrivia`, three test files, and this run's folder. The prompt carried no intended fix or hoped-for verdict; the issue and the earlier handovers name a cause and a fix, and the code was checked against FMT-UNSUP-009 instead.

`⏎` stands for the terminator under test, one of LF, CRLF, CR, U+2028, U+2029, U+0085.

Run on fixtures outside the repository:

- **`scripts/format.sh --force`, twice, 44 inputs x 6 terminators.**
  - Refused: 36 inputs, unchanged, with the same reason under all six terminators. They are 11 argument-list gaps (`// c⏎`, `/// c⏎`, `/* */` behind and in front of `⏎`, `⏎` inside `/* */`, `#pragma`, `#if true`, `#if X` with disabled text, `#nullable`, `#line`, `#region`) and 25 further lists, nestings, and declarators, among them commas inside an interpolation, a raw-string interpolation, a nested lambda, and a function pointer type.
  - The reason is FMT-UNSUP-009's, and FMT-UNSUP-004's for the two inputs with a comma between declarators.
  - Formatted: 8 inputs, with the same layout under all six terminators and no change in the second pass. They are `M(a /* c */, b);⏎`, `M(a⏎, b);`, `M(a⏎⏎, b);`, `M(a, // c⏎b);`, `⏎` inside a verbatim and inside a raw literal in front of `/* c */,`, the escapes `\u2028 \n` as comment text, and U+000B and U+000C in a comment.
  - The first verbatim-literal fixture was malformed and was skipped for syntax errors. The corrected `M(@"x⏎y"   /* c */, b);` was run on its own, twice, under all six terminators; the result above is that run's.
- **Closure, 13 inputs x 5 terminators (without CRLF)**, with comments and directives next to commas that are not the shape: the output is the same for every terminator apart from the terminator itself, and the second pass changes nothing. No phase writes the shape.
- **`scripts/apply-fix.sh RH3202`**: the expression body with `#pragma`, `#if true`, `// c⏎`, or `⏎/* c */` in front of the comma gives `no-fix-offered` for LF, U+2028, U+2029, and U+0085, and the `#pragma` body also for CR; `N(a, b)` is fixed.
- **`scripts/apply-fix.sh` for RH5125, RH5130, RH3004, RH5129, RH5110, RH7101**, 16 inputs x 5 terminators: every input gives the same status for every terminator; RH5125 and RH5130 report and offer no fix, the other four report nothing on these inputs.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

Checks without a finding:

- **1, specs:** every row of the skeptic's tables holds. The issue's inputs (argument list, array initializer, parameter list, enum; U+2028 and U+0085) are refused.
- **7, quality:** the helper reads each trivia's text once, as before, so the cost stays linear.
- **8, comments:** the summaries of `VisitGapTrivia`, `FindTriviaInGap`, and `FindTriviaInFrontOfComma` describe the new code, and so do the summaries of the test class and of `AssertLocationIsShape`. No `TODO` and no tracker number.
- **9, scope:** no edit outside the run; `scripts/lane-check.sh bug-fix` confirms the lane.
- **10, visible output:** every new expected value is decided by an unchanged requirement: the refusal, its reason, and its location by FMT-UNSUP-009 (FMT-UNSUP-004 for a declarator comma), the withheld fix by SHARED-FIX-010.
- **11, special cases:** none added; the change removes a comparison.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The comma stands on a later line than the token in front of it (`VisitGapTrivia`, called only by `FindTriviaInGap`) | Trailing trivia of the last token with text, trivia of the tokens without text between, leading trivia of the comma; the full text of each trivia | Roslyn's line table and the formatter's phases, through `LineEndingUtilities.IsLineTerminator` | The same five characters. The span is unchanged; a terminator in the element's literal or behind the comma stays outside | holds |
| RH3202, RH5125, and RH5130 withhold the fix | The node the fix hands to `ReihitsuFormatter.FindUnsupportedSyntax` | The precheck of the formatter | Same answer under every terminator run | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which characters end a line | `LineEndingUtilities.IsLineTerminator` / `ContainsLineTerminator`. No own comparison is left in `src/Reihitsu.Formatter` | The diff removes a second owner |
| Same, private copies outside the diff | `RH3201CommentsMustContainTextCodeFixProvider.cs:116`, `AttributeListCodeFixUtilities.cs:53`, `RH5603FileMustNotEndWithANewlineAnalyzer.cs:47`, `RH2109RazorCodeBlocksShouldNotBeUsedAnalyzer.cs:118`, `CommentPositionUtilities.cs:48`, `FormattingTextAnalysisUtilities.cs:330` | Pre-existing, not reached by the change, all listed in `00-lead.md` |
| Lines of a diff or trace | `Cli/Diff/LineSplitter.cs`, `Cli/DiffGenerator.cs`, `Cli/Diagnostics/PipelineTraceCommand.cs`, `Reihitsu.Tooling`, `Reihitsu.Playground` | Other decisions: lines of displayed text and of fixtures |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `EveryLineTerminatorInFrontOfTheCommaCounts` | The issue's shape is refused for each terminator | Output differs, or no refusal, or another reason or location | `AssertUnsupportedFor`: unchanged text, reason, and span, under LF and CRLF | adequate; the terminator under test is the only one in the gap, and the three rare rows failed before the change |
| `RareLineTerminatorAnywhereInTheGapIsUnsupported` | It counts at every place in the gap and for other lists | Same, and FMT-UNSUP-018, -023, or -026's reason | `AssertUnsupportedFor` | adequate; the 16 gap inputs hold no LF or CR in the gap, and 45 of 48 rows failed before the change |
| `RareLineTerminatorOutsideTheShapeIsSupported` | No over-refusal next to the gap | A refusal, or an unstable second pass | `AssertSupported` | adequate for the boundary |
| `NoFixIsOfferedForADirectiveInFrontOfACommaBehindAnyLineTerminator` | RH3202 withholds the fix | An action is offered | `VerifyNoCodeFixIsOffered` | adequate; see the hint |
| `FormatterTestsBase.AssertLocationIsShape` (changed helper) | The span is the shape, apart from the line break that ends a `///` comment | Another start, or other text | – | adequate; it trims the rare terminators as it trims `\r` and `\n`, and no other precheck test changed its result |

## Failure classes dismissed
Checked against the change, and holding:

- FC-001, FC-002, FC-003: guard scope, and the boundary inputs above.
- FC-004, FC-005, FC-019, FC-020, FC-021: every cell of *Trivia in a gap* was run, with comments and directives.
- FC-010, FC-033, FC-034: two passes; the terminator is the only one in the gap; the issue's own shape is a test row.
- FC-015, FC-016: policy ownership.
- FC-017, FC-035: assertion adequacy; the expected values come from the spec and were written before the change.
- FC-022, FC-027: literals with a terminator, and commas in interpolations, raw strings, and lambdas.
- FC-031: comments, check 8.
- FC-032: build, precheck, and RH3202 results in `04-cleaner.md` were gathered after the production change.
- FC-038, FC-039, FC-043: the closure inputs, the nested inputs, and the code-fix runs. The walk over all tokens is unchanged.
- FC-041, FC-028: the check still reads only trivia inside the node it receives.

Cannot reach the change:

- FC-006, FC-007, FC-008, FC-009, FC-018, FC-023, FC-024, FC-025, FC-026, FC-029, FC-030, FC-036: no rewrite, rename, or code-fix logic changes; a fix is only withheld more often.
- FC-011, FC-012: the precheck writes nothing and runs once.
- FC-013, FC-014, FC-045: no rule is added or changed, and no type is read.
- FC-040: retired.
- FC-042: no guard is added.
- FC-044: the check reads characters in the text and models no other component.
- FC-046: one linear read per trivia, as before.
- FC-037: no text-only claim is made.

Matrices: *Trivia in a gap* applies and was run in full. The others do not: no token is removed, and no node handling, documentation ownership, elastic trivia, element picking, type reading, column, move, or tab width changes.

## Architecture findings
_None._ The private copy `01-skeptic.md` reports is gone.

## Hints
- `NoFixIsOfferedForADirectiveInFrontOfACommaBehindAnyLineTerminator` says "whichever line terminator of C#" and has no row for a lone `\r`. The behavior holds (run above), it was never broken, and `EveryLineTerminatorInFrontOfTheCommaCounts` pins `\r` at the one predicate both tests reach, so no guarantee is open.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
