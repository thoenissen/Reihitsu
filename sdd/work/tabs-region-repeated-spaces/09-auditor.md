Role: auditor
Commit: 0ead4c4ad3b4a3481fa81f6ca69ae056e2439d0a
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `0ead4c4a` against `origin/main` `09564af0`. The checkout, `origin/main`, and `git ls-remote` agree with the prompt; the merge base is `09564af0`, so `main` is merged. The diff is what the handovers describe. `scripts/lane-check.sh behavior-change`: confirmed.

Every goal of thoenissen/Reihitsu#1444 is addressed: RH5601-001/-002, RH6004-002, RH6005-001/-002/-004, RH6021-001/-004, RH7302-001/-002, with the formatter part of answer 6 (FMT-TAB-001, FMT-DOC-003) and the texts of answers 7 and 8.

"Run" below means `scripts/apply-fix.sh`, with and without `--diagnostics-only`, or `scripts/format.sh --force` twice, over fixtures outside the repository. No test was re-run; no finding turned on one.

- **RH5601, 29 files**: later `///` lines with a tab inside well-formed and malformed `cref` and `name` values, broken and unclosed tags, end tags, CDATA, an XML comment, a processing instruction, entities, unquoted attributes, next to a `////` line, behind a blank line, with a form feed or a no-break space around the tab, and in an interpolation hole. The number of reports equals the number of tabs in front of a `///` in every file, under LF and CRLF; the one tab inside a `/** */` comment is not reported. The formatter leaves no tab in front of a `///`, loses no text, and is idempotent on all of them.
- **RH5601 fix**: 11 tabs, 6 of them in front of `///` lines, converge under LF and CRLF, and the tabs in the text stay.
- **RH8304, 8 files**: the new line holds one space per copied tab behind a `/* */` end, a verbatim string, and a raw string; a tab behind a `///` is not copied.
- **RH6005**: conversions to a qualified name, a tuple, and an array, `>>>`, and a gap of U+001A are reported and fixed. `operator` in a `cref`, in front of `//`, `///`, and a `/* */` that spans lines, and in disabled text are not.
- **RH6021**: each side next to a comment, a line break, and a directive, three classes on one line, and an enum, as RH6021-001/-002/-004 state; a comment on the line withholds the fix.
- **RH6004**: `# region` and `# endregion` in a taken and in a skipped branch, inside a raw string, and at the end of the file are not reported; `# if`, `# elif`, `# endif`, `# define`, and `# nullable` are, and the fix converges.
- **RH7302**: gaps of one and several spaces, a no-break space behind the `#`, `ǆ`, no description, `#region// values`, `# region e // f`, and an excluded branch behave as the spec states; the fix keeps every gap.
- **Formatter**: 7 further files, such as tabs in an attribute value that breaks at its first space, comments behind using directives, chains, and parameters, CRLF, and 300 nested elements: idempotent, and no RH5601, RH6004, RH6005, or RH6021 report on the output. 4000 nested elements in a comment behind code take the same time with tabs as with spaces.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no confirmed finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A tab is code (`GetCodeSpans`) | Every trivia that is no comment or disabled text, and each exterior marker of a `///` comment: whitespace and `///` | `TabReplacementPhase.HasMarkerTab`/`ReplaceMarkerTab`; the RH5601 fix and `ReihitsuCodeFixProviderBase` read `GetReportedTabs` | Both read `DocumentationCommentUtilities.GetExteriorMarkers`; the marker ends at the `///`, so no tab of the text is in the span | holds |
| Gap behind `operator` (`IsSpacedBehind`) | The run of compiler whitespace behind the token, then a line break, then a touching comment | RH6005 fix: `GetWhitespaceRunBehind`; formatter FMT-SPACE-012 | The fix replaces exactly the judged run | holds |
| Gap on each side of a colon (`DetermineLineBreakTolerantSpacing`) | The same run on each side, decided apart | RH6021 fix: the two runs; formatter FMT-SPACE-009 | Same runs and same predicate; the fix joins both runs only when both sides are wrong | holds |
| Region exemption of RH6004 (`IsExempt`) | The kind of the directive's keyword, or an inactive directive; the line of its `#` | The formatter's region indentation, FMT-INDENT-010 | Both decide by the directive, not by its text. The two differ from the old text check only for a misspelled keyword, which does not compile (decision 5) | holds |
| Region name of RH7302 | The trimmed message trivia behind the keyword | RH7302 fix: the first message trivia | Same trivia; its first character that is not whitespace is the one that is replaced | holds |
| Copied tab of RH8304 | The spaces and tabs at the start of the affected line | RH5601 on the new line | Every tab in front of the new `///` would be reported, and every one becomes a space | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tab RH5601 reports | `FormattingTextAnalysisUtilities.GetReportedTabs`; read by the analyzer, its fix, and `ReihitsuCodeFixProviderBase` | one owner |
| The markers of a `///` comment | `DocumentationCommentUtilities.GetExteriorMarkers`; the copy in `SyntaxIndentationUtilities` now reads it. `GetContinuationExteriorMarkers` keeps a narrower enumeration for another decision, registered as decision 8 in `00-lead.md` | no new copy |
| Exactly one space next to a token | `AdjacentTokenSpacingUtilities`. `IsOperatorGapViolation` serves the operator rules and treats other whitespace as no violation, as before | one owner for the two rules |
| The description of a region | `RegionDirectiveUtilities.GetRegionDescription`; the fixed offset in the RH7302 analyzer is gone | one owner |
| A copied tab becomes a space (SHARED-FIX-016) | `BlankLineCodeFixUtilities.CopyLineIndentation` for a line of code; `MoveContentToNextDocumentationLineAsync` for a `///` line | The difference is RH8304-004's: only spaces and tabs are copied, behind a byte order mark, up to other text. Runs show the same width per tab |

No other code fix writes a `///` line from copied whitespace: RH8303 uses the owner, RH8305, RH8307, and RH8309 are withheld behind other text, and RH8201 copies none.

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| RH5601 `SpecExampleATabInFrontOfEveryLine…`, `ATabInFrontOfALaterDocumentationLineIsReportedWhereverTheCommentStands` | Every such tab is reported, in every documentation mode | A missing or extra report in one mode | `VerifyInEveryDocumentationMode`, exact spans | adequate |
| RH5601 `SpecExampleTabsInLiterals…`, `ATabInFrontOfTextThatLooksLike…` | A tab in text is not reported | Any report | the same | adequate |
| RH5601 `SpecExampleTheFixWritesFourSpaces…` | Four spaces per tab, one by one and with Fix All, LF and CRLF | Different text | exact text in every mode | adequate |
| RH6005 and RH6021 gap, declaration-kind, spec-example, Fix All, and tab tests | Exactly the gaps that are not one space, each side alone; the fix writes one space | A wrong report, or a result that differs in one character | `Verify`, `VerifyCodeFixWithEndOfLine`, `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyNoCodeFixIsOffered` | adequate; both sides of the boundary are pinned |
| RH6004 region and other-directive tests | Region directives are exempt whatever the gap; the others are not | A report on a region, or none on another directive | exact spans and text, LF and CRLF | adequate |
| RH7302 gap tests | The name behind the keyword decides; the fix changes one letter in each directive | A report on a correct name, or a changed gap | exact spans and text | adequate |
| RH8304, RH8305, RH8307, RH7109, RH5404, RH5103 tab tests | Such a tab withholds the fix; a copied tab becomes a space | An offered fix, or a tab in the copy | `VerifyNoCodeFixIsOffered`, exact text | adequate |
| Formatter parity tests of RH5601, RH6005, RH6021 | Formatted code raises no report | A diagnostic behind the formatter | `VerifyFormatter` | adequate |
| `TabReplacementTests`, `TabReplacementPhaseTests`, `TabReplacementPhaseWholeFileTests`, `PhaseColumnOwnershipTests` | Four spaces in the first phase, the text's tabs kept, no later phase sees such a tab | A differing first-phase or final text, or a tab `ObservedPipeline` finds, which enumerates the markers on its own | exact text under both line endings; `AssertRuleResult` for the second pass | adequate |
| `ReportedTabCheckCostTests` | Linear cost in the lines of one `///` comment | Superlinear growth between two sizes | `LinearCostVerifier`, `AnalysisCostVerifier` | adequate |

Visible output (check 10): every changed expected value is decided by answers 1 to 8 in `00-lead.md`; the two outputs that no answer names, RH8304's space for a copied tab and a gap of other whitespace, by SHARED-FIX-016 and answers 2A and 3A (decisions 1 and 2). The rule page and README texts are answers 7 and 8.

## Failure classes dismissed

Traced or run, and held: FC-001, FC-002, FC-003, FC-007, FC-008, FC-010, FC-013, FC-015, FC-016, FC-017, FC-019, FC-020, FC-021, FC-022, FC-026, FC-028, FC-031, FC-046, and the matrices *Trivia in a gap*, *Parents of the handled node*, *Cost on the analyzer path*, and *Tab width across formatter phases*. An argument wrapped below `base(` or a parameter wrapped below an operator's `(` keeps its column when the gap in front shrinks; RH6005-004 and RH6021-004 specify it, as for a missing space on `main`.

- FC-004, FC-005 — the fixes replace whitespace runs on one line only; a comment, a directive, or a line break ends the run.
- FC-006, FC-023, FC-024, FC-025, FC-029, FC-045 — no token, type, or member shape is rewritten or read.
- FC-009 — each fix is offered for a gap, letter, or tab that it changes.
- FC-011, FC-012 — no loop is added; the first phase alone writes the spaces, and the indentation phase keeps or sets the column once.
- FC-014 — no new rule.
- FC-018, FC-036 — nothing is renamed.
- FC-027 — the multi-line and the one-line forms are in the runs above.
- FC-030 — no changed fix formats a node.
- FC-032 — the cleaner's build and tests ran on the audited compiled tree.
- FC-033, FC-034, FC-035 — the fixtures are the issue's shapes with real tabs under both line endings; expected values come from the specs, written before the implementation.
- FC-037 — the diff changes behavior and claims no text-only proof.
- FC-038 to FC-043 — no shape is declared or changed; FC-040 is retired.
- FC-044 — no guard models a computed result.

Special cases (check 11): none added. Structure (check 12): decision 4 is carried out.

## Architecture findings

_None._

## Hints

_None._

## Follow-up candidates

_None_ beyond the three in `00-lead.md`.
