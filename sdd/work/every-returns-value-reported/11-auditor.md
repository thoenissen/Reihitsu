Role: auditor
Commit: 69684ff1e8751c1e170c2667e330aac443d16a85
Verdict: pass, text cleanup

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of `origin/main...HEAD`: head `69684ff1`, base `487bdf74`. `git ls-remote origin refs/heads/main` gives the base SHA, which is merged; the tree was clean. After `8ef1fbd`, the commit `07-cleaner.md` built and tested, only the change doc and `sdd/work/` changed, so its build and test results still hold. The build and the test suite were not run again. `scripts/lane-check.sh behavior-change`: confirmed.

Executed: `scripts/apply-fix.sh` for RH8107 and RH8202, with `--max-iterations 40` and (RH8107) `--diagnostics-only`, on one fixture of seven documented members under LF and CRLF: two elements alone in a one-line `/** */`; three in a summary with text around them; an element closed by `</remarks>` between two closed ones; three empty ones with tabs between; a multi-line element holding another, next to one that holds a `<code>` sample and is followed by text; the same element in front of and behind the summary; elements in `<list>`, `<c>`, `<code>`, and `<example>`; a closed one inside an unclosed one with a `<summary>` behind. 22 diagnostics per line ending, no sample reported, no sample or other text removed; the fixes ended with only the two elements without an end tag of their own left (`no-fix-offered`), with no parse error, invalid result, or line-ending drift. Both rules gave the same result, tag name apart.

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, summary of the new overload `VerifyFixAllInOneIterationWithEndOfLine(string, string, string, int)` | FC-031 | – | PR-introduced | The summary says the overload "verifies the same as" the one without `singleFixCount`. That one checks the line ending of every intermediate result (its summary says so, through `VerifyEachCodeFixWithEndOfLine`) and asserts that the source marks several diagnostics. The new one does neither: it compares only the final text. | State in the summary that the raw text is compared only after the last single fix, and that the line endings of the results in between are not checked. |

Why finding 1 is text only: it is confined to an XML comment of a test helper and reaches no compiled behavior, diagnostic, or rule metadata. No guarantee of the run is left untested by the gap: the final text is compared exactly under LF and CRLF, and `VerifyCodeFixRemovesOnlyItsOwnOfSeveralElements` and `VerifySpecificationExampleSingleFixKeepsOtherElements` compare the exact text after one fix with other elements left, under both line endings.

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which elements are reported (`GetDocumentingTags`) | Every element below the first documentation comment, not descending into a `code` or `example` element | The former `IsInsideSample`, which walked all ancestors up to the comment | Same set: an element has a sample ancestor exactly when the walk meets that ancestor first. A sample element itself is still visited, which matters to neither rule | ok |
| Whether a sample starts (`IsSample`) | An `XmlElementSyntax` by local tag name, any case | The name test of the former `IsInsideSample` | Identical test and set of names | ok |
| Whether the fix is offered (`CanRewriteElement`, unchanged) | The element at the diagnostic's span | `HasOwnEndTag`, per element | Decided on each marked element; an unclosed outer one does not withhold the inner one's fix. No two reported elements share a span | ok |
| What one fix removes (`GetElementRemovalSpan`, unchanged) | The marked element and its own lines | `MapSpan` of `DocumentOrderFixAllProvider`, which maps the later spans | A removal never reaches into the element behind it, so a neighbor on the line is mapped; an inner element is lost only with its outer one, and the next pass finds nothing left of it | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which elements document the member, and what a sample is | `DirectDocumentationSyntaxChecker.GetDocumentingTags` / `IsSample`; callers RH8107 and RH8202 only. `GetTagsIncludingNested` is another question (does a comment hold a parameter element, samples included) and keeps its callers in `DocumentationAnalysisUtilities` | one owner |
| Which text a removal takes | `DocumentationCommentCodeFixUtilities.GetElementRemovalSpan` | one owner |
| Order and repetition in Fix All | `DocumentOrderFixAllProvider` | one owner |
| `void` return type | `IsVoidReturnType` next to `TryGetNonVoidReturnType` | known cleanup, `squad/deferred/void-return-type-check-copies.md`; not touched by the run |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| 8107 `VerifyEveryOneOfSeveralReturnsElementsIsReported`; 8202 `VerifyEachValueElementOnMethodIsReportedOutsideSamples` | One diagnostic per element, on the element | A missing, extra, or shifted diagnostic | Markup spans, exact set | adequate |
| Both `VerifySpecificationExampleReportsNestedElementsNextToTopLevelOnes` | Nested and inner elements reported, sample kept | A diagnostic in the sample, or none on a nested element; sample text removed | Markup, exact text, one Fix All iteration, LF and CRLF | adequate |
| Both `VerifyCodeFixRemovesOnlyItsOwnOfSeveralElements`; both `VerifySpecificationExampleSingleFixKeepsOtherElements`; 8202 `VerifySpecificationExampleSingleFixRemovesOnlyItsOwnElement` | A fix removes its own element only | Another element removed, or a line kept or taken | `TryApplyCodeFixAtAsync`, exact raw text, LF and CRLF | adequate |
| Both `VerifyFixAllRemovesSeveralElementsOfOneComment`; both `VerifySpecificationExampleFixAllRemovesElementsSharingALineOrNested`; the five rewritten 8202 Fix All tests | One application equals the single fixes one after another | A second iteration, an empty line left, or a different text | Exact iteration counts and raw text, LF and CRLF (the five rewritten ones under one ending each, the shapes pinned under both elsewhere) | adequate |
| Both `VerifySpecificationExampleFixesOnlyTheClosedElementInsideAnUnclosedOne`; both `VerifyCodeFixForClosedElementInsideTwoUnclosedOnes`; 8107 `VerifyCodeFixForEmptyElementBehindElementsWithoutEndTagsOfTheirOwn` | The fix is withheld per element | A fix for an unclosed element, which would change the text and the iteration count | Markup in the fixed state, iteration counts, `GetCodeFixActionsAsync` | adequate |
| 8107 `VerifyCodeFixOfOuterElementRemovesInnerOneWithoutFix`; 8107 `VerifySampleTagInUpperCaseIsKeptNextToReportedElements` | An outer fix takes the inner element with it; a sample tag is matched in any case | A leftover, or removed sample text | Exact text, one iteration | adequate |
| `DocumentationElementRemovalRulesAnalysisCostTests` (4) | Analysis is linear in count and in depth | A ratio above 20 at eight times the size | `AnalysisCostVerifier`, parsing not measured; `04-test-implementer.md` records ratios of 41 and 87 with an ancestor walk | adequate |

Expected outputs (check 10): every changed expected value is decided by answers 1A to 4A with the unchanged SHARED-DOC-017 and SHARED-FIX-002, and changes 1 to 6 of the change doc list them. The two rule pages are unchanged and state no count.

## Failure classes dismissed

- FC-001, FC-002: traced under *Guard scope*. FC-003: one, two, and three elements, and both sides of a shared line, are pinned.
- FC-004, FC-005, FC-019, FC-020, FC-021: an edit stays inside one documentation comment, which holds no directive, disabled text, or other comment. The removal span is unchanged.
- FC-006, FC-018, FC-022 to FC-025, FC-036, FC-045: no code, literal, identifier, member kind, name, or type is rewritten or newly read.
- FC-007, FC-009: each fix removes its marked element, so its diagnostic goes; run on the fixture above.
- FC-008: `BatchFixer` is replaced; overlapping and stale spans traced through `ApplyPassAsync` and `MapSpan`, and pinned with one iteration.
- FC-010 to FC-014, FC-028, FC-029, FC-030: no formatter phase judges these elements and neither fix formats.
- FC-015: *Policy ownership*. FC-016: both rules and both surfaces change together; no caller of the old helper is left. RH8106 and RH8204 already report each element.
- FC-017, FC-034: *Assertion adequacy*; the shapes of the issue and of the specs are used.
- FC-026: identical adjacent elements (`<returns/><returns/>`, `<returns>B</returns><returns>B</returns>`) hold as single fixes; in Fix All the change is the exact removal span, so a twin is not mistaken for it.
- FC-027: nesting to three levels, multi-line and one-line, and `/** */` hold.
- FC-031: production comments describe the new code; finding 1 is the one mismatch, in a test helper.
- FC-032: no compiled change after the cleaner's run. FC-033: the markup tests also compare raw text. FC-035: `04-test-implementer.md` states that no expected value came from the probe; the values follow from the spec examples and the removal rule.
- FC-037: the change is not claimed as text only.
- FC-038 to FC-043: no unsupported shape or precheck is touched. FC-044: no guard models a computed result.
- FC-046: the analyzers walk each comment once, without an ancestor walk or recursion of their own. For Fix All see *Hints*.
- Matrices: *Picking the last element* and *Parents of the handled node* hold by the shapes above; the others do not apply, for the reasons `02-skeptic.md` states.

## Architecture findings

_None._

## Hints

- Fix All of both rules now runs its fixes one after another, so on a document with thousands of reported elements it has the cost that `squad/deferred/fix-all-cost-many-constructs-per-document.md` records for `DocumentOrderFixAllProvider` (400 fixes about 3 s, 3,200 about 37 s, measured there for RH5108). By reading, nothing in these two fixes adds a further factor; not measured. The provider is what SHARED-FIX-002 needs here, so this is no finding.
- 8107 `VerifySpecificationExampleReportsNestedElementsNextToTopLevelOnes` uses a superset of the RH8107-003 example, with `First` for `Nothing` and an added `<returns/>`. Nothing is left uncovered.
- Pre-existing, by reading: for `Text <returns>A</returns>more`, the fix also takes the space in front of the element and gives `Textmore`, as the unchanged first paragraph of SHARED-DOC-018 states. No structural cause.

## Follow-up candidates

_None._
