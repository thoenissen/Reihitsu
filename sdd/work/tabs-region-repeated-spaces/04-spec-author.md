Role: spec author
Commit: 5f4d067
Verdict: spec written

Change doc: `sdd/changes/2026-12/doc-comment-line-tabs-and-repeated-spaces.md` (`Status: Accepted`; every visible change it lists has an answer). This handover covers the whole run and replaces 02. The prompt carried no intended fix or suspected cause.

## Changed requirements

- RH5601-001 — Every tab in the code is reported — changed: a tab in front of every line of a `///` comment, wherever it stands, whatever it documents, in every documentation mode
- RH5601-002 — Tabs in literals, comments, and disabled text are not reported — changed: where a comment's text starts on a later line
- RH5601-004 — The fix replaces the tab with four spaces — example only
- RH6004-001 — An indented directive is reported — clarified: a gap behind `#`
- RH6004-002 — Regions, inactive directives, and directive-like text are not reported — changed
- RH6005-001, RH6005-002, RH6005-004 — changed, all three retitled; the gap is judged as "not exactly one space character", the kinds named are examples
- RH6021-001 — changed, retitled, the same cause; RH6021-004 — changed; RH6021-002 — example only
- RH7302-001, RH7302-002 — changed; RH7302-004, RH7302-005 — clarified: the gap behind `#` stays
- FMT-TAB-001 — Tabs in whitespace become four spaces each — changed: the whitespace in front of the `///` of every line is whitespace of the code
- FMT-TAB-003 — Tabs in literals, comments, and disabled text are kept — changed: only a comment's text, which starts behind the `///`
- FMT-DOC-003 — A comment that documents nothing stays as it was written — changed: a tab in front of a later `///` becomes four spaces
- FMT-PIPE-019 — changed: no phase behind the preparation phase receives such a tab
- FMT-PIPE-037 — changed: such a tab withholds the caller's fix, so it is no place where a tab stands above a part
- SHARED-DIAG-003 — changed: the whitespace in front of a `///` is code
- SHARED-FIX-015, SHARED-FIX-016 — changed: such a tab withholds the fixes, and a copy of it becomes a space
- SHARED-FIX-013, SHARED-FIX-007 — changed: they no longer name such a tab as one that withholds nothing
- RH8304-004 — changed: names SHARED-FIX-016 for a copied tab
- SHARED-REGDESC-001 — clarified: a gap behind `#` is no part of the description; SHARED-GAP-001 — wording

No ID is new or retired. `sdd/formatter-architecture.md`, row `PreparationPhase/TabReplacement`, follows FMT-TAB-001.

RH6005's title and message are now `Operator keyword must be followed by exactly one space`: `RH6005Title` and `RH6005MessageFormat` in `AnalyzerResources.resx`, the headings of the rule page and the spec, and the package README row. *How to fix it* on the rule page is answer 7. The code-fix title `Fix operator keyword spacing` fits every report and stays. One place is left, in code, which this role does not touch: the documentation comment of `RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer` (line 13) repeats the old title. The summary of `TabReplacementPhase` also states what FMT-TAB-001 no longer says. Both are the implementer's.

## Examples for the tests

`→` marks a tab. Every example of:

- RH5601-001, second example: also under `DocumentationMode.None` and `Diagnose`, with the same result; it holds the comment behind code that documents nothing in front of a detached declaration and behind a statement
- RH5601-002; RH5601-004 (with the later line behind `int z;`)
- RH6004-001, RH6004-002
- RH6005-001 (also the two gaps the prose names, one form feed and one no-break space), RH6005-002, RH6005-004
- RH6021-001 (also a form feed and then a space, and a no-break space and then a space, in front of the colon), RH6021-002, RH6021-004
- RH7302-001, RH7302-002, RH7302-004, RH7302-005
- FMT-TAB-001: second and third example, at the output of the first phase and of the whole pipeline. The first phase writes four spaces per tab, so in the third example it writes eight spaces and the indentation phase then gives column 4
- FMT-DOC-003: the example with `→/// two` behind `int _a;`
- FMT-TAB-003: a tab in front of a later line of a `/** */` or `/* */` comment behind code is kept
- FMT-PIPE-019: no phase behind the first receives a tab in front of a `///`
- SHARED-DIAG-003, SHARED-REGDESC-001
- SHARED-FIX-013 (RH5404, a tab in a `/* */` comment), SHARED-FIX-015 (RH8304), SHARED-FIX-016 (RH8304)

`03-skeptic.md`, *Breaking inputs*, holds the further inputs. Where it leaves an outcome to question 1, answer A applies.

Formatter inputs run for a later line behind code that documents nothing, each `→` expected as four spaces with the line's other whitespace kept: behind a statement, a member, a parameter's comma, a chain link, a method's `{` (a space, a tab, a space, and a tab give ten columns), a `/* */` comment, the last `}` of the file, the last member, inside an attribute value, and in a hole of a verbatim interpolated string. A comment in front of a using directive that sorting moves, one in front of a statement, and one behind code that documents the next member give today's output already.

Existing tests that pin what changes; the list may be incomplete:

- `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests`, lines 832 and 870
- `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests`, line 1141
- `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests`, line 1195
- `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`, lines 1610, 1647, 1682, 1947; the summary at line 1541 says a later line is not reported
- `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests`, the data row at line 392
- `TabReplacementPhaseTests.TabInFrontOfDocumentationCommentContinuationLineIsKept` (line 161): the first phase now replaces the tab
- `PhaseColumnOwnershipTests.TabInFrontOfDocumentationContinuationLineIsReplacedByTheIndentationPhase` (line 201): the same; its final output stays

No test quotes the old title of RH6005.

## Examples checked

- Rerun here: every `csharp` block of RH5601, RH6005, RH6021, FMT-TAB-001, FMT-DOC-003, and section 9 of the change doc, 49 files.
  - `scripts/compile-fixture.sh`: all 49 compile.
  - `scripts/apply-fix.sh --diagnostics-only` for RH5601, RH6005, and RH6021: today's diagnostics are the marked ones without those this change adds. Spec only: RH5601-001 second example (every tab but the first), RH5601-004 (the three in front of later `///` lines), RH6005-001 (four keywords), RH6005-004 (two, and the one of the tab example), RH6021-001 second example (all four), RH6021-004 (`I`, `J`, `K`, and `F` of the tab example).
  - `scripts/format.sh --force`, twice, idempotent. FMT-TAB-001's second example, FMT-DOC-003's tab example, and both inputs of section 9 stay unchanged today, tab included, as the change doc's *before* says; their outputs are stable. FMT-TAB-001's third example gives its output today.
- 15 further formatter fixtures (listed above), each with the tab and with four spaces in its place: today's outputs of the two differ only in that whitespace, so replacing the tab before the layout changes nothing else.
- RH6004, RH7302, SHARED-FIX-013, SHARED-FIX-015, SHARED-FIX-016, SHARED-DIAG-003, SHARED-REGDESC-001: their examples did not change here. The earlier spec author's run holds: all compile apart from the second file of the unchanged RH4109 example of SHARED-FIX-015 (CS0246 for `A`, declared in its first file). Today only: the reports of `# region` and `#→endregion` in RH6004-002, the last three regions of RH7302-002, and the results of RH7302-004 and RH7302-005. The RH8304 example of SHARED-FIX-016 gives a tab today where the spec gives a space.
- Not run, because it is not built: every report and fix result this change adds. The form feed and the no-break space rest on the skeptic's runs.
- `scripts/test.sh --project architecture`: 368 passed, with the changed resource texts.

## Output questions

_None._

## Internal choices

- The tab in front of a later `///` line is replaced with the other tabs, before any layout (FMT-TAB-001), instead of only where the comment documents nothing. One rule covers every line and FMT-PIPE-019 loses an exception. Alternative: replace it only behind code, and leave the rest to the indentation phase.
- The change doc names a gap of other whitespace, such as a no-break space, for RH6005 and RH6021 (decision 2 in `00-lead.md`), and lists no code fix whose result the formatter change alters: every fix that formats is withheld while the tab stands.
- *Why is this a problem?* on RH6005's page names only the missing space and stays: no answer covers it, and it is not wrong.
- The existing requirements are changed in place, without new IDs. Alternative: new and retired ones.

## Follow-up candidates

- Already recorded in `00-lead.md`: `startIndex cannot be larger than length of string` for a two-line `///` comment behind code in a raw-string hole. No user code is damaged; no corpus hit. No other.
