Role: auditor
Commit: 86e56a106bc167b3b7515dc8e07b2ce5aafaf837
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta (rounds 2 and 3), `6e6390a` to `86e56a1`. `origin/main` is `09564af` (read again with `git ls-remote`), the merge base. The delta is what handovers 11 to 21 describe: the RH8402 code fix, `CopyrightHeaderTemplateResolver`, `ConfigurationManager`, two test classes, RH0001.md, RH8402.md, the change doc, the work folder. `scripts/lane-check.sh behavior-change`: confirmed.

The repair grew into RH0001 (decision 10) and clarified RH0001-006, RH8402-002, RH8402-005, and RH8402-006. Everything the delta changes was audited in full. The analyzer class of RH8402 is byte-identical to the first audit, whose evidence is reused for it.

Own runs, in a separate worktree of the head, removed again: `scripts/apply-fix.sh RH8402`, 9 configurations, LF and CRLF. Six configurations (header without, with an LF, and with a Unicode final line break; two Unicode line breaks at the end; U+2028 between two lines; a `/* */` header with U+0085 and U+2029 inside) ran against 9 file shapes with each of the six terminators. Every reported file was `fixed` in one iteration; no `not-converged`, `no-progress`, or `invalid-result`. 12 arms were `parse-error`, because my fixture put bare text behind a `*/`. No repository test was re-run.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member the first audit listed as failing now holds: each Unicode terminator behind a continued header, an old header, and two in a row; a configured header that ends in U+2028 in front of code, an old header, a continued header, and a continued header in front of U+2028. The members behind a `/* */` header rest on `FixKeepsTheUnicodeLineTerminatorBehindACommentOnTheLineOfADelimitedHeader`. Lone `\r` is pinned by a test. Both private copies in the code fix are gone |

## Findings

_None._

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Text behind the header starts with a line break (`EnsureHeaderIsSeparatedFromCode`) | One character, five terminators | `ScanLeadingTrivia` (`EndOfLineTrivia`) and `StartsWithHeader` (`SourceText.Lines`) | Same set | holds |
| Header ends with a line break (code fix) | Last character of the header, after its line breaks are written in the detected line ending | `StartsWithHeader` in the analyzer, on the header in the file's first line break | Same helper; both see the header after normalization, so a U+2028 at its end counts in both | holds |
| Line breaks of the configured header (`NormalizeLineEndings`) | Every terminator, `\r\n` as one | `TrimLineEnds`, which runs before it, and `SplitLines` in the analyzer | All three use `GetLineTerminatorLength`; for `\r`, `\n`, and mixtures of them the result equals that of the old code | holds |
| Every line of a `//` header is a comment (`IsSupportedCopyrightHeader`) | The trimmed `copyrightText`, split at every terminator | The header the fix writes | Same line set for `copyrightText` itself; a placeholder's value is not inspected, as on `main` (*Hints*) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| What a line terminator is, for RH8402 and the configured header | `LineEndingUtilities` only; the copies in the code fix, `CopyrightHeaderTemplateResolver`, and `ConfigurationManager` are gone. The remaining `\r`/`\n` pairs in the analyzer projects belong to other rules, untouched here | one owner |
| The terminators in the specs | RH8402-003 lists them; RH0001-006, RH8402-002, -005, and -006 refer to it | one statement |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FixKeepsTheLineTerminatorBehindAContinuedHeader`, `FixKeepsTheUnicodeLineTerminatorBehindAnOldHeader`, `FixKeepsOneBlankLineOfUnicodeLineTerminatorsBehindAContinuedHeader`, `FixKeepsTheUnicodeLineTerminatorBehindACommentOnTheLineOfADelimitedHeader`, `FixInsertsHeaderInFrontOfAUnicodeLineTerminatorAndAComment` | No line break is added in front of an existing one | An extra or replaced terminator | Exact text, fixed state without a diagnostic | adequate; seen failing before the repair (`11`) |
| `FixWritesOneDetectedLineBreakForAHeaderEndingInAUnicodeLineTerminator`, `FixWritesAUnicodeLineTerminatorBetweenHeaderLinesInTheDetectedLineEnding` | Every line break of the written header is the detected one | A kept U+2028, or two line breaks | as above, LF and CRLF | adequate |
| `ConfiguredUnicodeLineTerminatorBetweenHeaderLinesIsComparedAsTheFirstLineBreakOfTheFile` | Not reported in any of three line endings | A comparison with the character as configured | Exact diagnostics. A configuration the rule rejects would also pass; the fix test above uses the same four texts and needs the diagnostic, so that is ruled out | adequate |
| `HeaderRepeatingAConfiguredUnicodeLineTerminatorIsReportedWhenTheFirstLineBreakIsAnotherOne` | Reported, fixed in one step | `main`'s verdict (accepted) | as the fix tests | adequate |
| `HeaderLineWithoutCommentBehindALineTerminatorIsReported`, `HeaderLineWithCommentBehindALineTerminatorIsValid`, `CharacterThatIsNoLineTerminatorDoesNotStartAHeaderLine` | The line set is exactly C#'s, both sides of the boundary | A missing terminator, or U+000B or U+000C taken as one | Exact message and position | adequate |

Every expected value is decided: RH8402-006 (one line break only when text follows on the line), RH8402-002 and RH8402-005 ("every line break of the header"), and RH0001-006 (a comment header, "every line starts with `//`", because a header that is not a comment cannot start a C# file) demanded it before the clarifications. The file of decision 11 follows from RH8402-002 alone. The effects on RH0001, RH8402, and `reihitsu-format` are in the change doc as changes 5 to 7. The other rules that read the configuration (RH4009, RH2008, RH2009, RH2111) do not ask whether it has errors, so change 7 lists every surface.

## Failure classes dismissed

- FC-001, FC-002, FC-003, FC-015, FC-016 — checked, see the tables above.
- FC-004, FC-005, FC-019, FC-020, FC-021 — run: `#pragma`, `#region`, `///`, and a comment without the word behind each terminator are kept; the replaced span is unchanged.
- FC-006 — a `//` header with a non-comment line is refused now; what remains is on `main` too (*Hints*).
- FC-007, FC-008, FC-009 — one iteration everywhere; one diagnostic per file.
- FC-017, FC-033, FC-034, FC-035 — see *Assertion adequacy*.
- FC-031 — the three changed summaries describe the new code; no `TODO`, no tracker number.
- FC-032 — the cleaner's Release build and focused tests are on the same C# as this head; later commits are Markdown.
- FC-037 — no text-only claim.
- FC-046 — linear in the header; the configuration check runs once per load.
- FC-018, FC-022 to FC-030, FC-036, FC-044, FC-045 — no syntax is rewritten, renamed, or bound.
- FC-010 to FC-014 — no formatter phase changes; a content rule (SHARED-DIAG-010).
- FC-038 to FC-043 — no unsupported shape is declared or checked.

## Architecture findings

_None._ The repair removes the copies finding 1 named and adds no structure.

## Hints

- The follow-up on placeholder values in `00-lead.md` is one member of a wider class: RH0001 accepts a header that is not a comment throughout. Also `invalid-result`, run: `"/* a */ b /* c */"` as `copyrightText`, and `"/* {company} */"` with the value `A */ B /* C`. `main` accepts both by the same condition (read, not run there), and RH0001-006 states only the start and the end of a `/* */` header. Structural cause: RH0001 judges the template's characters, not the header the fix writes. Name these inputs in that follow-up, so one issue covers the class.

## Follow-up candidates

- No new one; the hint extends the second candidate of `00-lead.md`. Fact for the filter: the fix result does not compile. No corpus hit.
