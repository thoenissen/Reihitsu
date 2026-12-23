Role: spec author
Commit: 51be775 (the branch before this draft; the examples were run on it with this draft's resource texts)
Verdict: spec written

The change doc is `sdd/changes/2026-12/rh8306-indexers-partial-parts.md` (`Status: Draft`); it covers both issues. Every visible output change it lists is one the maintainer answered in the first batch (1A, 2A, 3A).

## thoenissen/Reihitsu#1349

### Changed requirements

- RH8306-001 — The summary of a property or indexer is checked (was: The summary of a property is checked) — changed: covers indexers
- RH8306-002 — A summary that ends like a sentence is reported — changed: covers indexers; the `?` exception reads the type of the property or indexer
- RH8306-003 — A summary that starts with a narrating verb is reported — changed: covers indexers
- RH8306-004 — The diagnostic covers the summary — changed: covers indexers

No requirement ID is new, so the ledger is unchanged. The non-goals of RH8024 and RH8025 now point to RH8306 for the wording of an indexer summary, as those of RH8022 and RH8023 do for a property summary.

Texts changed to `Property or indexer summary must use a noun phrase instead of a sentence`: the values `RH8306Title` and `RH8306MessageFormat` in `AnalyzerResources.resx`, the rule page's title, the package README row, and the spec's title. The rule page's sentences about properties now name indexers. The documentation comment of `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer` still quotes the old title; it is code, so it is not changed here.

### Examples for the tests

RH8306-001 (indexer example), RH8306-002 and RH8306-003 (the indexers at the end of each example); the change doc's section on the summary of an indexer, which also holds `Gets the value at the index.`.

### Examples checked

Commands, on fixtures outside the repository, LF and CRLF alike: `scripts/compile-fixture.sh <dir>` and `scripts/apply-fix.sh --diagnostics-only RH8306 <dir>`. Indexers are not built yet, so each example was also run as a twin in which every indexer is a property of the same type; that shows today's verdict on the same summaries, not the verdict on an indexer.

- RH8306-001, first example (unchanged): compiles; the reports match.
- RH8306-001, indexer example: compiles; today nothing is reported; the twin's reports match the marks.
- RH8306-002 and RH8306-003: compile; the marks on properties match today; the twin matches all marks.
- Change doc, summary of an indexer: compiles; nothing is reported today, as "before" states; the twin matches "after". The "after" block leaves out `interface I`, which the input shows; it was compiled with it.
- Change doc, title and message: compiles; reported with the new message, now that the resource is changed.

### Output questions

_None._

### Internal choices

- The four requirements are widened to "a property or indexer"; the alternative, a separate set for indexers, would repeat the same reason.
- The issue lists `Gets the value at the index.` on an indexer as valid; answer 1A reports it. The pull request has to state this difference.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1710

### Changed requirements

- RH8306-001 — changed: each part of a partial property or indexer is judged on its own; coverage now includes several `<summary>` elements on one part
- RH8306-004 — changed: one diagnostic per reported `<summary>`, also on a part of a partial property or indexer
- SHARED-DIAG-004 — A partial declaration is one declaration — changed: the second paragraph names the wording of the summary, as RH8306 judges it; the sentence that excepted RH8306 is gone; an RH8306 example is added
- SHARED-DIAG-012 — Where the one diagnostic of a partial member stands — changed: "its documentation comment" and the RH8306 example are gone, because no rule judges a documentation comment for a member as a whole any more

RH8306 lists SHARED-DIAG-004 under `Uses` instead of SHARED-DIAG-012.

### Examples for the tests

RH8306-001 (partial example), RH8306-004 (`P`), SHARED-DIAG-004 (RH8306 example); the change doc's section on a partial property or indexer. That a part in generated code gets no diagnostic is SHARED-DIAG-001.

Existing tests in `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzerTests` that state the replaced behavior: `VerifyPartialPropertyWithTwoSentenceSummariesIsReportedOnceOnTheDefiningPart` and `VerifyPartialPropertyWithImplementingPartFirstIsReportedOnceOnTheDefiningPart` expect one diagnostic. These two and four more partial-property tests carry the tag SHARED-DIAG-012, which RH8306 no longer uses.

### Examples checked

Same commands; in the twin, each part of a partial property or indexer is a property of its own.

- RH8306-001, partial example: compiles; today the first part of `Size` and the implementing part of `Depth` are reported; the twin matches the marks.
- RH8306-004: compiles; the first block matches today; for `P`, today only `Gets the width.` is reported; the twin matches the marks.
- SHARED-DIAG-004, RH8306 example: compiles; today `P` is reported on its defining part only and `Q` on its implementing part; the twin matches the marks.
- Change doc, partial property or indexer: input, before, and after compile; "before" matches today, the twin matches "after".

### Output questions

_None._

### Internal choices

- The judgment part by part stays in SHARED-DIAG-004, and RH8306-001 refers to it, as RH8201-001 does; the alternative was a requirement RH8306-005 that restates it.
- The rule page does not mention partial members: that is a corner case, so the page is left alone on that point.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project architecture`: 367 passed, 0 failed, after the spec edits.
- `src/` declares no indexer, so the rule's own repository gains no indexer report there.
