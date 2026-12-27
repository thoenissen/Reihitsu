Role: auditor
Commit: ee3a3c3e7b1ddc557083379a6776b8a185da2fb6
Verdict: pass

## Scope
Full audit of head `ee3a3c3` against `origin/main` `d8b2b03` (`git ls-remote` returns the same SHA; it is merged into the head). The diff is what the handovers describe: one production method, nine test files, and this run's work files. `scripts/lane-check.sh bug-fix`: `LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix`. The tests come from `4c529d3`, the production code from `912c601`; no test changed after the implementation.

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Constructed inputs, in a temporary directory: 14 fixtures (`#region` text `// X`, `//X`, `/// X`, `//` alone, tabs, trailing spaces, non-ASCII text and a written `\u0041`, each with a matching, a stale, a bare, or a `//`-less `#endregion`; nested regions; `#if` / `#elif` branches; a type with a base-type region).

- `scripts/format.sh <dir> --force`: every pair gets the output of FMT-REGION-002, -007, and -008; the second run formats 0 of 14 files.
- `scripts/apply-fix.sh RH7301`, LF and CRLF: 18 fixed, 10 no-diagnostic, 0 not-converged, 0 invalid-result.
- `scripts/apply-fix.sh RH7306`, LF and CRLF: 8 fixed, 2 no-fix-offered (the partner is the word alone, RH7306-004), 18 no-diagnostic, 0 not-converged.
- `--diagnostics-only` for RH7302, RH7307, RH7308, RH7309, RH7311, RH3201, RH8401, and RH5601: as the specs state; see *Hints* for RH7309 and RH3201.

Issue goals: description kept in compiled and uncompiled branches, read by the rules, and the issue's input pinned (`DescriptionStartingWithSlashesIsKeptAndRepeated`): all addressed.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no finding._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which trivia is the text of a `#region` (`GetRegionDescription`) | trailing trivia of the `region` keyword, then leading trivia of the end-of-directive token; first comment or message | `GetEndRegionText`: the same two lists, joined and trimmed | Same span. They differ only for a character the compiler reads as whitespace and `string.Trim` does not (U+FEFF, U+001A), as before the change (lead decision 3) | holds |
| Which trivia of a region line holds layout and text | — | `TabReplacementPhase.ReplaceLayoutTabs` and `CleanupPhase.TrimEnd` handle both the comment and the message kind | Agree with the two kinds now read | holds |
| Which trivia `RegionNamingRewriter.BuildRegionTrivia` replaces | clears the keyword's trailing trivia, sets the end token's leading trivia | the two lists the description is read from | Same span, so the text is neither lost nor doubled | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Text behind `region` | `RegionDirectiveUtilities.GetRegionDescription`; read by `RegionNamingRewriter`, `RegionDescriptionAnalyzerBase` (RH7306, RH7307), `MembersShouldBeGroupedByRegionsAnalyzerBase`, `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase`, RH7301, RH7302, RH7306, RH7308, RH7309, RH7311, and the fixes of RH7301, RH7302, RH7306, RH7309 | one owner |
| Text behind `endregion` | `RegionDirectiveUtilities.GetEndRegionText` | one owner; separate from the row above by lead decision 3, with a named difference |
| Message the RH7302 fix rewrites | `TryCapitalizeRegionName` looks for the message trivia only | reached only when the description starts with a lower-case letter, so never with a comment trivia; holds |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The nine tests of `RegionDescriptionCommentMarkerTests` | exact output for each form of the text | any other character, a second pass or a single phase that changes the output | `AssertRuleResult`: exact text, LF and CRLF, two passes, phase stability | adequate |
| RH7301 `PairThatAgrees…IsNotReported` | no false report | a diagnostic | `Verify` without expected diagnostics | adequate |
| RH7301 `PairThatDisagrees…IsReportedAndFixed` | reported and fixed, inactive branch included | a missing location, another fix text, a second iteration | `Verify` with fix, batch base | adequate |
| RH7306 `TrailingWord…IsReportedAndRemoved`, `NoCodeFix…WhenThePartnerIsTheWordAlone` | both directives judged; fix keeps the slashes, or is withheld | one location missing, or an action offered | `Verify` with fix; `VerifyNoCodeFixIsOffered` | adequate |
| RH7308 `LabelBehindSlashesIsRecognized` | label recognized, message names the description | missing diagnostic or another argument; the method in the same region is the member that must stay silent | `Verify` with message | adequate |
| RH7311 `RepeatedDescription…IsReported` | equal descriptions reported, `Fields` against `// Fields` not | a report on the middle region | markup | adequate |
| RH7302, RH7307 characterization tests | results stay | a diagnostic | `Verify` | adequate |
| `VerifyFormatterRepeatsDescriptionStartingWithSlashes` | formatter output is clean under RH7301 | a diagnostic on the output | `VerifyFormatter` | adequate |
| Core `GetRegionDescriptionReturns…` (7 rows), `…LeavesOutAByteOrderMark…` | both sides of the boundary: `//` first and later in the text, block comment, whitespace only, U+FEFF | another string | direct call, exact | adequate |

Visible output is decided for every added expected value: SHARED-REGDESC-001 with FMT-REGION-002, -006, -007, -008, FMT-TAB-002, RH7301-001/-002/-004, RH7302-002, RH7306-001/-003/-004, RH7307-002, RH7308-001/-002, and RH7311-001 each give exactly that output. No existing expected value and no rule page changed.

## Failure classes dismissed
Checked and holding: FC-001, FC-002, FC-003, FC-015, FC-016 (tables above); FC-007, FC-008, FC-009 (apply-fix runs; see *Hints* for FC-007); FC-010, FC-012 (second run, phase stability); FC-013 (output clean under RH7301; RH3201 is a content rule); FC-017, FC-033, FC-034, FC-035 (the reproduction is the issue's input and the expected values come from the specs); FC-031 (summary, returns text, and inline comment describe the new code).

- FC-004, FC-005, FC-019 to FC-021 — no gap between code tokens is joined and no directive moves; the text of the region line itself is kept.
- FC-006, FC-018, FC-022 to FC-027, FC-029, FC-036, FC-045 — no code token, literal, name, member, or type is read or rewritten.
- FC-011 — no loop added. FC-028, FC-030 — the node-level entry points skip region lines, and the region fixes format nothing.
- FC-014 — no new rule. FC-038 to FC-043 — no unsupported shape declared or touched. FC-044 — the method reads the compiler's trivia and models nothing.
- FC-032 — no result gathered before `912c601` is used. FC-037 — no text-only claim.
- FC-046 — one pass over the few trivia of one directive.
- Matrices for every change — none applies: no token removed, no gap joined, no node type handled, no element picked by position, no walk added.

## Architecture findings
None new. The two readers in `RegionDirectiveUtilities` are decided (lead decision 3), and they agree on every input of the issue's class.

## Hints
- RH7309's message changes too: it names the region's description, so `#region // Custom` behind a base-type region now reads `The region '// Custom' does not follow …` where it named an empty description before (the old text is read from the code). Whether and where it reports is unchanged. `00-lead.md` and `01-skeptic.md` do not list RH7309 among the changed diagnostics; the pull request's list should.
- FC-007: the RH7306 fix of `#region // Implementation` / `#endregion // // Implementation` writes `#region //` / `#endregion // //`, and RH3201 reports that `#region //`; its fix then leaves `#region` / `#endregion // //`, which RH7301 reports without a fix. Not a finding: RH7306-003 demands this result, RH7306-004 withholds only for the word alone, `sdd/specs/shared/code-fixes.md` lists diagnostics of other rules left behind as a non-goal, and the chain ends (no undo, SHARED-FIX-004). It is the same RH3201 behavior the register candidate of `01-skeptic.md` names; the candidate can mention this path.
- The `Why` of SHARED-REGDESC-001 calls the text behind a region directive "a preprocessing message, not a comment"; for text that starts with `//` the compiler gives a comment. The requirement itself is right and the sentence is older than the run.

## Follow-up candidates
_None._ beyond the two in `00-lead.md`.
