Role: auditor
Commit: 7907435c4c2019784eee634dae60be5bc2108605
Verdict: pass, text cleanup

One low finding, confined to an XML documentation comment of a test helper. `→` marks a tab.

## Scope

Full audit. Head 7907435c4c2019784eee634dae60be5bc2108605 against base 907bc7bf38e61c91d130b6c42b51dc51b6a23b4a, which is `origin/main` locally and by `git ls-remote`, and the merge base, so `main` is merged. `scripts/lane-check.sh behavior-change`: confirmed. The diff outside `sdd/` is one documentation page, three production files, and eleven test files, as the handovers describe.

Fixtures run outside the repository, through the repository scripts:

- 56 files (every kind of directive, active and in a branch not compiled; in a type, in a method, at the end of the file; bare directives, several tabs, mixed spaces and tabs, quotes, slashes, `/* */`): 251 layout tabs marked by hand from RH5601-001 and RH5601-002. RH5601 reported 206 of them and no other tab. The 45 missing ones are all in the three active fixtures that hold `#line hidden`; a build of `main` leaves out the same lines there (also stated in `05-test-implementer.md`).
- The RH5601 fix: 112 of 112 runs `fixed`, LF and CRLF.
- The formatter: the 56 files and their copies with four spaces for each layout tab give the same output; a second pass changes nothing; CRLF gives the LF output; no RH5601 or RH5602 is left. Against `main`, only the text of region directives differs.
- The other fixes, now offered next to a tab in a directive's text: 39 rule IDs over four files with such tabs in every kind of text, each against the same file with spaces for those tabs, LF and CRLF. The results are the same apart from the tab, for all 38 IDs that ran (RH7502 gave no run). 21 combinations of rule and file reported a diagnostic; the rest reported none.
- The `csharp` blocks of the change doc: the RH5601 fix gives each *after* of sections 1, 3, and 4.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Formatter.Test/Helpers/ObservedPipeline.cs:128-135`, summary and `<returns>` of `FindTabsInCodeAndDirectiveWhitespace` | FC-031 | – | PR-introduced | The summary still says that tabs "in a directive's free text are not reported", and `<returns>` "One description per whitespace trivia that holds a tab". Since the diff changed `AddDirectiveWhitespaceTabs`, the method also returns one description per `#region` or `#endregion` that holds a tab anywhere, its text included. Only the private method's summary was updated. | State that a `#region` or `#endregion` with a tab anywhere is described as a whole, that the text of any other directive is not, and adjust `<returns>` |

Finding 1 is text cleanup: it is an XML documentation comment in a test project and reaches no compiled behavior, diagnostic, or rule metadata. No other changed or neighbouring comment in `src/` or `tests/` was found to state the old behavior.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which tab on a directive's line is layout (`SyntaxTriviaUtilities.GetDirectiveLayoutTrivia`) | leading and trailing trivia of every token of the directive; whitespace trivia only, all trivia for `region`/`endregion` | none; RH5601 (`GetCodeTrivia`), its fix, `HoldsReportedTab`, and `TabReplacementPhase` read the same method | one span by construction | ok |
| The directive is a region (keyword kind of `DirectiveNameToken`) | also an `#endregion` that no `#region` opens (`BadDirectiveTrivia`) | `SyntaxTriviaUtilities.IsRegionDirective`, which leaves that one out | the difference is stated in the summary; such a line does not compile, and RH5601 reports it as before | ok |
| Which kinds the phase rewrites (`ReplaceLayoutTabs`) | whitespace, message, `//` comment; any other kind unchanged | the kinds `GetDirectiveLayoutTrivia` returns with a tab for a directive that compiles | the same: `#region // a→b`, `/* x→y */`, a quote, and a bare word are all replaced in the first phase (`scripts/trace.sh`) | ok |
| Which trivia of a token is code (`GetCodeTrivia`) | comment and disabled text first, then a directive, else the trivia | `TabReplacementPhase.ContainsWhitespaceTab` for trivia outside directives, unchanged | agrees | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which tab on a directive's line is layout | `src/Reihitsu.Core/SyntaxTriviaUtilities.cs`, `GetDirectiveLayoutTrivia`; callers `FormattingTextAnalysisUtilities.GetCodeTrivia` and `TabReplacementPhase.GetLayoutTriviaWithTab`. Every other `'\t'` in `src/` judges the start or end of a line or a gap in code | one owner |
| Which tab withholds a fix | `ReihitsuCodeFixProviderBase.HoldsReportedTab`, through `GetReportedTabs` | one owner |
| The same rule in the test helper `ObservedPipeline.AddDirectiveWhitespaceTabs` | a second statement in the tests | an independent expectation, wanted |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `RH5601UseTabsCorrectlyDirectiveTests` (8) | reported tabs, and the fix's text, per directive | a missing or extra diagnostic, a changed text | exact markup; Fix All in one iteration, LF and CRLF; every documentation mode | adequate. `SkipSuppressionCheck` leaves out only a check that puts a `#pragma` above `#!` |
| The two row tables of `RH5601UseTabsCorrectlyFormatterTests` (35 rows) | the phase replaces exactly the reported tabs | either side differs from the marks | exact markup and exact phase output, LF and CRLF; the marks come from the spec | adequate |
| The four `VerifyFormatter…` tests of that class | output, and no diagnostic behind it | output differs or RH5601 stays | exact output | adequate |
| `RH5103…TabTests`, offered and withheld rows | SHARED-FIX-015, both sides per directive kind | fix offered or withheld wrongly, tab changed | exact fixed text; `VerifyNoCodeFixIsOffered` | adequate |
| `RH5602…` (2 new) | a tab at the end of a text is fixable, one RH5601 reports is not | fix missing, or offered | exact fixed text, LF and CRLF | adequate |
| `ReportedTabCheckCostTests` (4 new) | linear in the number of directives and in the tabs of one | ratio above the limit, wrong count | ratio over a growth of eight | adequate |
| `TabReplacementTests` (4), `TabReplacementPhaseTests` (2), `TabReplacementPhaseWholeFileTests` (2), `ReihitsuFormatterNodeRegionTests` (1) | FMT-TAB-002 by phase, pipeline, and node level | any other text | exact output, LF and CRLF, second pass | adequate |
| `PhaseColumnOwnershipTests.NoPhaseAfterTheFirstSeesATabInTheTextOfARegion` | FMT-PIPE-019 | a tab in the input or output of a later phase | the helper of finding 1; its code is right | adequate |

Visible output is decided for every changed expected value: region text by 1A of batch 1; the text of other directives and the end of such a text by 2A; the offered fixes and the general notes by 3A; `#:` and `#!` by 1A of batch 2; the region line of a string by 2A of batch 2; `#warning→a`, `#pragma→foo`, and `#pragma foo a→// b` by the reason of 2A, recorded as decision 4 and in the change doc.

## Failure classes dismissed

Traced or run, and held: FC-001, FC-002, FC-003, FC-005, FC-010, FC-013, FC-015, FC-016, FC-020, FC-022, FC-028, FC-030, FC-046. For FC-046, a condition of 4000 operands with a tab each and one of 400 nested parentheses were analyzed and formatted in seconds; `DescendantTokens` does not recurse. *Cost on the analyzer path* is the one matrix whose condition holds.

- FC-004, FC-019, FC-021: no token, line, or gap is joined, moved, or removed; a tab is replaced where it stands.
- FC-006, FC-023, FC-024, FC-025, FC-026, FC-027, FC-029, FC-036, FC-045: no code token is rewritten and no name, type, or node kind is read.
- FC-007, FC-008, FC-009, FC-018: the RH5601 fix is unchanged; it converges, and Fix All and the single fix ask the same method as the analyzer.
- FC-011, FC-012: the phase runs once and leaves no tab a later phase could write back; the second pass is a no-op.
- FC-014: no new rule.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*; the inputs are the reported shapes, and the expected values come from the specs.
- FC-032: `11-cleaner.md` built and tested behind the last compiled change.
- FC-037: no text-only claim is made.
- FC-038, FC-039, FC-041, FC-042, FC-043: no unsupported shape is declared or checked. FC-040 is retired.
- FC-044: the check reads what the compiler parsed and models no other build.
- *Tab width across formatter phases*: a tab in a directive stands in front of no token whose column is measured.

Check 11: no code serves only a rare input class; the change adds one method and no type.

## Architecture findings

_None._ The change removes the second owner of the decision.

## Hints

- The region phase deletes the description of a `#region` whose text starts with `//` (follow-up candidate below). It is on `main` with and without a tab, and this change neither causes nor widens it: the preparation phase replaces the tab in such a text as FMT-TAB-002 states, and the region phase then drops the whole text as before.

## Follow-up candidates

**The formatter deletes the name of a `#region` that starts with `//`.** Caller: the CLI and whole-document formatting. Damages user code: yes, text the user wrote is dropped. Corpus: no hit under `src/`; a code search of `thoenissen/Scruffy` found none. An issue search (open and closed) found no issue for it. Measured with `scripts/format.sh`, the same on 907bc7b and on the audited head, in a compiled and in an uncompiled branch:

```csharp
class C
{
    #region // Fields of the type

    private int _a;

    #endregion // Fields of the type
}
```

becomes

```csharp
class C
{
    #region

    private int _a;

    #endregion // Fields of the type
}
```

A bug against unchanged requirements, not an output question: SHARED-REGDESC-001 says that a `//` in front of a `#region` description is part of the description, and FMT-REGION-007 and FMT-REGION-008 keep the description. Specified output: the `#region` line unchanged; what its `#endregion` repeats follows FMT-REGION-002. `RegionDirectiveUtilities.GetRegionDescription` looks only for a message trivia, while the compiler gives such a text as a comment trivia, so the description reads as empty and `RegionNamingRewriter.BuildRegionTrivia` writes the bare keyword. The rules that read the description share the method: RH7301 reports the pair above and offers no fix. No structural cause.

The candidate of `03-skeptic.md` (region lines that are text of a string in another build) stands unchanged.

## Prompt

The prompt carried no intended fix, suspected cause, or hoped-for verdict. It relayed a wish for shorter waits, which left out no check.
