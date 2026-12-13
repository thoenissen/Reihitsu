Role: spec author
Commit: 788c7e1
Verdict: change doc written

My prompt named the change to make (decisions 4 and 7–11, plus the missing outputs from 03 gap 2). It carried no suspected cause or hoped-for verdict. I worked from `00-lead.md`, `02-spec-author.md`, `03-skeptic.md`, the specs, and my own measurements.

The change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md` is now `Status: Accepted`, as the lead asked.

## Changed requirements

- **RH5110-003 — changed** (decisions 4, 7, 8, 9).
  - *Behind the last clause.* The code there keeps its code. The gap in front of it is laid out as the formatter lays it out (FMT-PIPE-035):
    - an expression body or `;` on the clause's line stays behind the clause;
    - a body on a later line starts where the formatter puts it (blank line removed, `{` in the declaration's column, the same as `main`) and moves as one piece with its `{`.
  - *New bullet: an opening brace on the last clause's line, also behind a comment.* The fix is withheld, with examples on both sides of that condition (decision 7).
  - *Withholding.* The fix is withheld only for a refused shape in a clause, in the gap in front of a `where`, or in the gap behind the last clause (FMT-UNSUP-009, FMT-UNSUP-013). A refused shape in kept code (FMT-UNSUP-004, -010, -017) no longer withholds it (decision 4).
  - *In front of the first clause.* The list now also says the fix does not split an attribute list.
  - *Why.* Rewritten.
  - *Examples.* The old "code behind the clause on its line" example is split into an expression-body example and a withheld `{` example. Three examples are new: a decision 8 example, a decision 4 example, and an FMT-UNSUP-013 "other side" example.
  - *Uses.* Added FMT-PIPE-035, FMT-UNSUP-004, -010, -013, -017.
- **RH5403-003 — changed** (decisions 9, 10).
  - The list of a statement's own blocks drops `catch`/`finally`, and the examples drop `catch (Exception e)`.
  - New sentence: an embedded statement that is not a block belongs to the part that holds it and gets no braces, and a trailing comma in a header initializer stays.
  - New example: unbraced `else a--;`, `if (a > 1) a++; else {…}`, `else if (a < 0) a--;`, and `new[] { 1, 2, }`.
  - *Uses.* Added FMT-STRUCT-001.
- **RH5404-003 — changed** (decision 9): the fix does not split an attribute list that holds several attributes. One example added. *Uses*: added FMT-STRUCT-028.
- **RH5417-003 — changed** (decision 9): the signature keeps its tokens and lines (attribute list, a wrapped parameter list). One example added. *Uses*: added FMT-STRUCT-028.
- **Change doc.**
  - *Wording* (decision 11): "the formatter does not change" now reads "the formatter's requirements do not change". A sentence says the transforms must leave token-run parts alone in layout-only mode (class T).
  - *What.* Rewritten for RH5110 (decisions 4, 7, 8). New bullet: a header keeps its tokens (decision 9).
  - *What stays.* Gained the RH5110 later-line gap (same as `main`) and the RH5403/RH5417 joins that still happen.
  - *Sections 2 and 3.* Section 2 is now the expression body only. Section 3 is now the withheld `{`, including the old `C` of section 2.
  - *Sections 12–15 added:* RH5110 refused shape in kept code is now offered; RH5403 unbraced bodies and trailing comma; attribute lists for RH5404, RH5417, and RH5110; RH5417 wrapped parameter list.
  - *Tests.* Every section has a *Tests* line.
  - *Decisions.* Rewritten for decisions 4 and 7–10.
  - *Alternatives.* The RH5110 alternative is updated.
- No new IDs. `requirement-ids.txt` and `specs/README.md` are unchanged. Rule pages are unchanged: the normal-case report and fix do not change for the user.

## Existing tests whose expectation changes

I listed every test whose expectation changes from a Roslyn token and gap comparison of each test's input against its expected output. I ran it over all four rules' code-fix test classes: AnalyzerTests, LinesAbove*, AnotherBuild, and CodeFixCost. Each flagged test was then classified by hand. The same list is in the change doc, by section.

- **RH5110, now withheld** (section 3): `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass`, `VerifyFixOfNestedClassRemovesItsSemicolon`, `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment`.
- **RH5110, body or semicolon kept** (section 4): `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass`, `VerifySpecificationExampleOfCommentBehindTheSemicolonIsFixed`, `VerifyCommentBehindTheSemicolonOfAnExtensionBlockDoesNotWithholdTheFix`, `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed`, `VerifyFixPutsEachMemberOfANestedEnumOnItsOwnLine`, `FixSplitsACombinedFieldBehindARegionOfTheConstrainedType`.
- **RH5110, from no fix to fix** (section 5, RH5110-005 retired): `VerifyNoFixIsOfferedForClassesWithACommentInFrontOfTheirSemicolon`, `VerifySpecificationExampleOfOwnLineCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `…LineCommentBehindTheBraceIsReportedWithoutCodeFix`, `…BlockCommentInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `…DirectiveInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix`, `VerifyBlockCommentInFrontOfTheSemicolonOfAnExtensionBlockIsReportedWithoutCodeFix`.
- **RH5110, from no fix to fix** (section 12, decision 4): `VerifyNoFixIsOfferedForACommentBetweenTheReturnTypeAndTheName`, `NoFixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses`, `NoFixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside`.
- **RH5110, retag only**: the four `VerifyFixIsOfferedFor…WithoutBraces…` tests, `AnotherBuildTests.VerifySpecificationExampleOfKeptSemicolonOfANestedClassIsFixed`, and the two `Reihitsu.Core.Test` `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests`. The Core tests test the utility, so they are retagged to whatever the utility still serves, or removed with it (decision 6).
- **RH5403**:
  - `VerifyFixWritesTheSpaceInFrontOfTheInOfAForEachBehindADeconstruction` now keeps `(var (c, d)in ps)`. It is tagged FMT-SPACE-029; that coverage moves to a formatter test.
  - `FixOfAnElseIfWithAWrappedConditionKeepsTheAnchoredLineAndPutsTheBracesUnderTheElse`: `2))` stays in column 16, not 19. It pins FMT-PIPE-036's anchored line, so that coverage moves to a formatter-level test.
- **RH5404**: `FixOfSingleLineUnionSplitsItsAttributeListAsTheFormatterDoes`.
- **RH5417**: `VerifyFixJoinsAWrappedInitializerColonAndAWrappedWhere` (the `:` line break is kept, and the `where` join stays) and `VerifyFixKeepsTheInitializerBelowAColonWithACommentBehindIt` (`C(string s) : // c` is kept as written).
- **Corrections to 02.** `VerifyFixJoinsTheNewGapsOfTheStatementsHeader` (RH5403) changes nothing: all its header gaps are joins, which still happen. `VerifyFixJoinsTheInitializerBehindAColonOnItsOwnLine` (RH5417) keeps its expectation (a join). Both are derived from FMT-PIPE-035's join rule, not measured.

## Examples for the tests

- RH5110-003: the new examples on the expression body, the withheld `{`, decision 8, decision 4, and FMT-UNSUP-013.
- RH5403-003: the unbraced and trailing-comma example.
- RH5404-003: the attribute-list example.
- RH5417-003: the attribute-list and wrapped-parameter example.
- Change doc sections 12–15 are input/before/after triples.

## Examples checked

- **New spec examples** (8 fixtures under `/tmp/p9x`), each run through `scripts/compile-fixture.sh` and `scripts/apply-fix.sh --diagnostics-only <rule>`. Inputs and outputs all compile. Every input reports exactly the marked spans, and no output is reported again by its rule.
  - RH5403's output: RH5405 reports the three unbraced bodies, as the text says.
  - RH5110 decision 8 example: `apply-fix.sh RH5110` on `main` gives exactly the spec's output.
  - The withheld `{` example and the FMT-UNSUP-013 example: `no-fix-offered` on `main`.
- **Change doc.** All 41 C# blocks compile (`compile-fixture.sh`).
  - "Before" of sections 12–15 measured on 035a71b with `apply-fix.sh`, under LF and CRLF: RH5403 unbraced/comma, RH5404/RH5417/RH5110 attribute split, RH5417 parameter realign, and RH5110 section 12 `no-fix-offered`. They match the blocks.
  - Diagnostics-only on every "after" block, for the four rules:
    - only reports the doc names: RH5404 on enum `H` (section 4, note added), RH5417 on the lambda (section 6), RH5110 on `A` (section 8);
    - plus RH5417 on `public void Dispose() { }` in section 8, which `main` also leaves.
- **Not run.** The "after" outputs are not produced by any code; the change is not built.
- **Formatter probe.** `format.sh` on `int P⏎ => 1;` joins the arrow (FMT-BREAK-026), and on `delegate … where T : class⏎ ;` joins the `;` (FMT-BREAK-009). A method's `=>` on a later line is turned into a block by formatting, so the output of decision 8 for "expression body on a later line behind the last clause" is whatever the layout-only mode gives that gap. It is not measured and not shown as an example. The test implementer should measure it once built; a refusal (FMT-UNSUP-013) still withholds.
- `scripts/test.sh --project architecture`: 301 passed, 1 failed. The failure is the known 17 retired RH5110-005 tags, which belong to the test implementer. The new `Uses` entries pass.

## Output questions

_None._

## Internal choices

- **RH5403-003 drops `catch`/`finally` from the list of own blocks** (decision 10 named only the example). SHARED-BLOCK-001 excludes them, so the clause described a case no caller reaches. The alternative was to keep the clause and drop only the example.
- **Decision 9 is stated explicitly in RH5403-003, RH5404-003, and RH5417-003, with examples**, instead of being left implied by "a part keeps its code", so the test implementer has seeds. The alternative was change-doc listing only.
- **RH5110 withholding is scoped by what the fix lays out** (clauses, the gap in front of `where`, the gap behind the last clause), not "inside a clause" only. As a result, `VerifyNoFixIsOfferedForACommentInFrontOfTheArrow` keeps its expectation, consistent with decision 8 making that gap the formatter's. The alternative, "inside a clause only", would offer a fix whose gap layout the formatter refuses.
- **FMT-PIPE-036's anchored-line example is left unchanged in `pipeline.md`.** It states what `FormatNodeInDocumentAsync` does in its default mode, which stays true. Only the RH5403 test that pinned it changes.

## Follow-up candidates

_None_ beyond those in `00-lead.md`. One thing for the lead: after this change, the RH5403 fix no longer reaches FMT-PIPE-036's "a line aligned to an anchor follows the anchor" for the `if` of an `else if`, because the header is a part. Whether another caller still reaches that sentence (`sdd/policy.md`, *Supported inputs*) is worth a look by the spec checker. I did not check the other callers of `FormatNodeInDocumentAsync`.
