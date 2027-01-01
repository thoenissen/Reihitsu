Role: auditor
Commit: ea48b701512a57685cfb67268ef24e0298f54bbf
Verdict: findings

No high finding. One medium (a duplicated predicate) and two low ones (a gap in the text of RH5310-005, a test name); the diagnostics, the fix, and the formatter held on every input I ran.

## Scope

Full audit of `git diff origin/main...ea48b70`. `origin/main` is 695fa7a1f23bb83d9b99f5f00d57dfff44dda38f, confirmed with `git ls-remote`, and is merged. During the audit HEAD moved to f203046, which adds only `20-spec-checker.md`.

`00-lead.md` states that any special handling of broken code left in the rule is a finding. I used it as a fact to check and found none in the analyzer, `ArrayInitializerUtilities`, the code fix, the spec, or the tests. No input carried an intended fix or a hoped-for verdict.

Run, with fixtures in a temporary directory outside the repository, now deleted:

- `apply-fix.sh RH5310` on 260 generated arrays (rank 1 to 3; creation, declaration, argument, `return`, tuple, `foreach`, `for` header, jagged; random line breaks; every second one with comments and `#pragma`), LF and CRLF: 416 fixed, 52 no fix offered, 52 no diagnostic; none failed to converge or gave a result that does not compile. Every array without a fix holds a comment or a directive.
- `format.sh` twice on the same 260 files: the second run changes nothing; RH5310 still reports only in the 8 files the formatter refuses as unsupported.
- The same with U+0085, U+2028, and U+2029 in strings, interpolated and raw strings, comments, and disabled text, under 23 surroundings: same result; RH5310 still reports only arrays with a comment that spans lines (FMT-UNSUP-026, no fix).
- Hand-written arrays under about 35 parents and with about 30 placements of a comment, directive, tab, or blank line; rows nested 400 deep.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer/Core/ArrayInitializerUtilities.cs`, `IsRow`; `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ObjectInitializerContributor.cs`, private `IsRow` | FC-015 | – | PR-introduced | The diff adds a second named copy of "what is a row of a multi-dimensional array", with the same name and the same body as the formatter's. The fix lays the rows out through that formatter, so the two have to agree, and nothing keeps them together. `06-implementer.md` names the formatter's copy but gives no reason for a second one. No input shows them disagreeing today. | One `IsRow` in `Reihitsu.Core`, which both projects reference, used by both. Keeping both is the lead's call (`findings.md`, *Cleanups are not follow-up issues*). |
| 2 | low (text only) | `sdd/specs/analyzer/RH5310.md`, RH5310-005 | – (spec text) | – | same requirement | "The line breaks between the other elements stay" has no exception for a tuple in which the array cannot stand on one line; the text names only the `for` header for that case. The fix and the formatter write `1,⏎2` as `1, 2` in `(1, new[] {⏎#pragma warning disable CS0618⏎1,⏎2 })`, and `ArrayInATupleOrAForHeaderWithALineBreakThatStaysIsLaidOut` (`d`) pins it. FMT-BREAK-100 decides the output, so no output is in question. RH5305's spec states the case. | Say that in a tuple, an initializer that cannot stand on one line keeps only the line breaks that have to stay (FMT-BREAK-100). |
| 3 | low (naming) | `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzerTests.OpeningBraceIsReportedForEveryLineBreakInsideTheBraces` | FC-031 | – | PR-introduced | The name says the opening brace is reported; for `a` the test expects the closing one. Its summary is right. | Name it after both braces, as the summary does. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Initializer spans several lines: `ArrayInitializerUtilities.SpansSeveralLines` | Line of `{` against line of `}`, as written | `ArrayInitializerBraceLineBreakRewriter.IsMultiLineArrayInitializer`: text between the braces, after the joins | Same five terminators since this change. They differ only where a join removes the last line break (RH5310-003, answer 4A); the fix then writes one line | holds |
| Opening brace, first element: `IsOpenBraceMisplaced` | Start of line of the brace, except behind a declaration's `=`, and of the first element | `PlaceCreationBrace`, `PlaceMultiLineRows`, `EnsureFirstContentOnNewLine` | Agree without comments. A brace behind a comment that leads its line is moved and not reported (SHARED-COMMENT-011, P11) | holds |
| Closing brace, element behind a row: `IsCloseBraceMisplaced` | Start of line of the brace and of the element behind a row | `MoveTokenBelowItsLine` on the brace and on the element behind a multi-line row | Agree; an array creation behind a creation is left alone by both | holds |
| Syntax error: `SyntaxTreeErrorVerdictCache` | The whole tree, errors only | The same cache in RH5105, RH5106, RH5115, RH5116, RH5118, RH7101; the formatter and the fix refuse the same file | Same verdict | holds |
| Fix offered: `FindUnsupportedSyntax`, `StandsBehindMisplacedComment`, and the shared checks of the base class | The construct; the gap in front of its first token | The node passed to `FormatAroundPartsAsync` is the same construct (FC-043) | Same node; identical to RH5305 | holds |
| `CommentPositionUtilities.StartsLine`, extracted from `StartsLineInColumn` | Unchanged | RH5207, RH5305, RH5306, RH5309 through `StartsLineInColumn` | Same two conditions in the same order | holds |
| Line break in the array rewriter: `LineEndingUtilities.ContainsLineTerminator` in place of `HoldsLineBreak` | Same span, three more characters | `ListElementInteriorJoinRewriter`, which already used the shared helper | Now agree; the brace in an argument is not joined when a string holds U+2028 | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a row is | `ArrayInitializerUtilities.IsRow`, `ObjectInitializerContributor.IsRow` | finding 1 |
| Spans several lines | `ArrayInitializerUtilities.SpansSeveralLines` (as written), `IsMultiLineArrayInitializer` (after the joins) | two questions, both specified; parity run |
| What ends a line | `LineEndingUtilities`; the rewriter's private copy is gone; `PrecheckPhase.VisitGapTrivia` is already a candidate in `00-lead.md` | ok |
| Starts its line, comments included | `CommentPositionUtilities.StartsLine` | one owner |
| File with a syntax error | `SyntaxTreeErrorVerdictCache` | one owner on the analyzer path |
| Parts of the head of a creation | `ConstructPartsCodeFixUtilities.GetTokenRunPart` | reused |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `…AnalyzerTests` | Exactly the marked braces are reported | One report more or less, or on another token | `Verify` with markup, LF and CRLF; the terminator and syntax-error tests run once, where line endings do not matter | adequate; name: finding 3 |
| `UnrelatedSyntaxErrorSuppressesTheWholeFile`, `SameArrayIsReportedInAFileWithAnUnknownType` | Both sides of SHARED-JOIN-002 | A report beside a syntax error outside the array; none beside CS0246 | `Verify` | adequate; the first failed before the change (`15-test-implementer.md`) |
| `…CodeFixTests`, `…CommentAndDirectiveTests`, offered | Exact text, number of single fixes, one Fix All, nothing reported afterwards | Another text or another number | `VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF | adequate |
| `…CommentAndDirectiveTests`, withheld | Reported and no action offered | An action for any marked brace | `VerifyNoCodeFixIsOffered`, LF and CRLF | adequate |
| `…FormatterTests`; the additions to `ArrayInitializerBraceLineTests` | Formatter output is exact and not reported; the terminators count inside a token | Another text, or a report on the output | `VerifyFormatter`, `AssertRuleResult` | adequate; idempotency of the same shapes also run here |
| `WrappedListAnalysisCostTests` additions, `…CodeFixCostTests` | Analysis and one application are linear in elements, rows, and nested creations | Ratio above the bound | `AnalysisCostVerifier`, `LinearCostVerifier` | adequate for what they state; Fix All is not covered (*Follow-up candidates*). Deep rows are left out because C# allows 32 dimensions (`05`); 400 levels ran here without a problem |

Visible output: every expected value of these tests, the rule page, and the texts is decided by answers 1A to 7A, 9A, and 14, or by an unchanged requirement (FMT-BLANK-011 for the blank line above a comment between the creation and its brace, FMT-BREAK-100 for the tuple, FMT-PIPE-043 for disabled text, FMT-BREAK-046 for the terminators). The violation on the rule page becomes its correction through the fix. The code follows the maintainer's answers and not the two goals of the `agent-filed` issue that differ: the issue withholds the fix next to any comment or directive (5A), and its compliant example has other columns. `Closes` fits; the pull request states both.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-013 — traced and run, see *Guard scope*.
- FC-004, FC-005, FC-019, FC-020, FC-021 — every gap next to a brace, a row, and the last comma run with `/* */`, `/** */`, `//`, `///`, `#pragma`, `#nullable`, active and inactive `#if`, and `#region`: kept in place or withheld.
- FC-006, FC-022, FC-023 — the fix writes no token and removes only the last comma; the results compile; verbatim, interpolated, and raw strings keep their value.
- FC-007, FC-009, FC-010, FC-011, FC-012 — no case without progress or convergence; the second formatting pass is empty.
- FC-008, FC-026 — two arrays on one line, nested arrays, and two equal elements run through single fixes; Fix All traced and pinned by tests.
- FC-014 — `LineBreakPhase` owns the layout.
- FC-016, FC-027 — parents and nesting run, `fixed`, queries, labels, attributes, and interpolations included.
- FC-018, FC-036, FC-045 — no rename, no type is read.
- FC-024, FC-025, FC-029 — no member is rewritten; no key and value.
- FC-028, FC-030, FC-043 — the fix passes the construct it checked; code around it is unchanged in every diff.
- FC-031 — changed summaries and comments describe the code, apart from finding 3.
- FC-032, FC-033, FC-034, FC-035 — the test results postdate the last compiled change (`17-cleaner.md`); expected values come from the spec examples; both line endings run.
- FC-037 — no text-only claim.
- FC-038 to FC-042 — no shape is declared; no guard serves only a declared shape.
- FC-044 — no guard models a computed result.
- FC-046 — the analyzer compares neighbours without a search; Fix All grows quadratically through a shared, pre-existing mechanism, see *Follow-up candidates*.
- FC-017, FC-015 — see the tables.

Checks 11 and 12: no special case for a rare input class; no escalation 10 option found.

## Architecture findings

_None._ The two `IsRow` copies of finding 1 cause no defect.

## Hints

- With `#pragma warning disable` or another way to silence RH5310 around an array, nothing is reported there, as for every rule. Not a defect; it only matters when a fixture is written with such a line.

## Follow-up candidates

- `register` (sighting, not an issue) — one Fix All on one array with many reported rows grows quadratically with their number. It is a further sighting of `squad/deferred/fix-all-uncached-construct-guard-cost.md`: `DocumentOrderFixAllProvider` registers the fix once per diagnostic, and with a comment on a line of code in the file, every registration applies the whole fix once (SHARED-FIX-017). RH5310 reports two braces per row written `{ 1,⏎2 }`. One Fix All in document scope, Release, one run each, output clean:

  | Rows | Diagnostics | Without a comment | With one `// c` behind the array's `{` |
  |---|---|---|---|
  | 100 | 200 | 0.2 s | 3.8 s |
  | 200 | 400 | 0.5 s | 13 s |
  | 400 | 800 | 1.2 s | 59 s |
  | 800 | 1,600 | 4.5 s | 249 s |

  RH5303 takes the same with a comment (400 diagnostics: 15 s), so the cause is not this diff. The cell with a comment is new to the entry. It damages no code; no corpus hit: the skeptic counted 0 reported arrays in `src/` and `thoenissen/Scruffy`. Single fixes stay linear (0.3 s for 800 rows).
