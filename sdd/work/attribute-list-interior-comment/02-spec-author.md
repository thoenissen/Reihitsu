Role: spec author
Commit: 0af9b59
Verdict: spec written

The prompt carried the maintainer's answers (1A, 2A) and the fallback to C. It carried no intended fix or hoped-for verdict beyond those answers, and I worked from `00-lead.md`, `01-spec-author.md`, and the specs.

**Cost of A (the fallback question).** A needs no more than a cheap syntactic check. In fact it needs less than today: today a guard skips such a list. To find out, I applied the change to a copy of the repository outside the branch (`git archive` into `/tmp`). I removed the `InteriorContainsCommentOrDirective(attributeList)` skip in two places, the line-break phase's placement (`AttributeTargetFormattingRewriter.TryApplyPlacementToList`) and the placement fix base (`TargetAttributePlacementCodeFixProviderBase.TryGetFixableAttributeList`), and changed nothing else. That alone gave every *after* output below. The output was stable on a second pass, the placement rules reported nothing on it, and every placement fix converged under LF and CRLF. No code on the branch was touched. Escalation 9 is not triggered, and there is nothing to switch to C for.

Files written:
- `sdd/changes/2026-12/attribute-list-interior-comment.md` (Status: Draft)
- `sdd/specs/formatter/line-breaks-attributes-accessors.md`
- `sdd/specs/shared/attribute-targets.md`
- `sdd/specs/analyzer/RH5401.md`, `RH5501.md`, `RH5503.md`, `RH5505.md`, `RH5507.md`, `RH5509.md`, `RH5511.md`, `RH5513.md`, `RH5515.md`, `RH5517.md`, `RH5519.md`, `RH5521.md`, `RH5523.md`, `RH5525.md`, `RH5527.md`, `RH5530.md`
- `sdd/specs/requirement-ids.txt`

Rule pages are unchanged. What these rules report, and how to fix it, stays the same in the normal case. The change only offers a fix in a corner case that `general-notes.md` already covers, so by role step 4 the pages stay as they are.

## Changed requirements

- FMT-BREAK-069 — A comment or directive between an attribute list's brackets does not change its placement — added
- FMT-BREAK-027 — Attribute lists of declarations start their own line — changed (the "leaves … unspecified" sentence now points to FMT-BREAK-069)
- SHARED-ATTR-029 — A comment or directive inside the list does not withhold the placement fix — added
- SHARED-ATTR-011 — The fix is withheld for a list with a comment or directive inside — retired
- RH5505-004, RH5507-004, RH5509-004, RH5511-004, RH5513-005, RH5515-004, RH5517-004, RH5519-004, RH5521-004, RH5525-004, RH5527-004, RH5530-005 — The fix is withheld for missing braces and off-column braces — changed (SHARED-ATTR-011 dropped; the example now points to SHARED-ATTR-012 and SHARED-ATTR-021)
- RH5501-004, RH5503-004 — retired (the only remaining reasons need an enclosing brace, and a file-level list never has one in code that parses)
- RH5523-004 — retired (it named only SHARED-ATTR-011)
- RH5501-003, RH5503-003, RH5505-003, RH5507-003, RH5509-003, RH5511-003, RH5513-004, RH5515-003, RH5517-003, RH5519-003, RH5521-003, RH5523-003, RH5525-003, RH5527-003, RH5530-004 — the fix — changed (example added: a comment between the brackets, fixed)
- RH5401-003 — changed (example `U` now shows the list on its own line; FMT-BREAK-069 added to `Uses`)

`Uses` rows updated: the 15 placement specs (SHARED-ATTR-011 out, SHARED-ATTR-029 in; RH5501 and RH5503 also drop SHARED-ATTR-012 and SHARED-ATTR-021), `attribute-targets.md` (+FMT-BREAK-069), `line-breaks-attributes-accessors.md` (+SHARED-ATTR-029), and RH5401 (+FMT-BREAK-069). No code owners changed.

## Examples for the tests

- FMT-BREAK-069: both examples (formatter, whole document).
- SHARED-ATTR-029: the RH5513 and RH5523 examples.
- The added "comment between the list's brackets" example of each placement rule's fix requirement, listed above.
- RH5401-003: example `U`.
- Coverage the test implementer has to add. The architecture run shows that retiring SHARED-ATTR-011 leaves 20 tags on retired IDs, which have to be retagged. Once the comment tests are retagged, the withheld requirements RH5507-004, RH5509-004, RH5515-004, RH5519-004, RH5521-004, RH5525-004, and RH5527-004 have no covering test left. Each needs a missing-brace or off-column test. A model is RH5505's `NoFixIsOfferedWhenTheEnclosingNamespaceIsMissingItsClosingBrace`, or RH5511's `VerifyNoCodeFixWhenEnclosingTypeIsMissingClosingBrace`. RH5505-004, RH5511-004, RH5513-005, RH5517-004, and RH5530-005 already have such tests.
- Existing tests whose asserted output this change flips:
  - every `VerifyDiagnosticWithoutCodeFixWhenCommentsArePresent` in the 15 `RH55xx…PlacementRulesAnalyzerTests`;
  - `RH5505…VerifyDiagnosticWithoutCodeFixWhenDirectiveIsInsideAttributeList`;
  - `RH5513…` at line 792, tagged SHARED-ATTR-011;
  - `RH5401…VerifyFixKeepsAnAttributeListWithACommentBetweenItsBracketsOnThePropertysLine` (around line 877), and the RH5401 test that holds example `U` (around line 1007).
- `UnionDeclarationStructuralTests.UnionAttributeListWithACommentInsideStaysOneList` checks only the structural rule and should be unaffected. I did not run it.

## Examples checked

Fixtures are in `/tmp/f2063/`. "Patched" means the copy described above, at `/tmp/a2063`; "today" means HEAD 0af9b59.

- FMT-BREAK-069, first example (`fmt/Q.cs`): `compile-fixture.sh` compiles. `format.sh` today gives the change doc's *before*, and patched gives the spec's output. A second patched pass changes nothing. `apply-fix.sh --diagnostics-only` for RH5501, RH5505, RH5507, RH5509, RH5511, RH5513, RH5515, RH5521, RH5523, RH5525, RH5527, and RH5530 reports nothing on the patched output.
- FMT-BREAK-069, second example (`e2/In.cs`): compiles. The output matches patched `format.sh`, stable on a second pass. Today's run differs only in `M`, `N`, `O`, and `P`, so `Q` and `R`, the other side of the boundary, are unchanged. RH5513 and RH5523 report nothing on the output. RH5514 reports `[A /* c */, B]`, as the change doc says.
- FMT-BREAK-069 accessor sentence (`fmt/B.cs`, `Q`): patched gives `int Q⏎{⏎get;⏎[A /* c */]⏎set;⏎}`.
- SHARED-ATTR-029, RH5513 example (`sh13/`): `apply-fix.sh RH5513` today reports 3 diagnostics and offers no fix. Patched gives `fixed` under LF and CRLF, and the output matches. The file parses only: the compile errors are CS0246 for `A` and `B`, as in the spec's other examples.
- SHARED-ATTR-029, RH5523 example (`sh23/`): 2 diagnostics. Patched `fixed`, output matches. Parses only (CS0246).
- Each rule's added fix example (`ex/RH55xx/In.cs`, 15 rules): today every one gives `no-fix-offered` under LF and CRLF. Patched, every one gives `fixed` with exactly the spec's output. `compile-fixture.sh`: parsed only, each with only CS0246 for `A`.
- RH5401-003 example (`r5401/In.cs`): patched `apply-fix.sh RH5401` gives exactly the spec's new output, `U` included. `E`, `F`, `J`, `V`, and `Y` are as before.
- Change doc, visible output 4 (`v4/In.cs`, compiles): RH5401, RH5419, RH5408, and RH5412 today give the *before* lines, and patched gives the *after* lines.
- The fixes that format only a body or keep the header (`one/RH3202`, `RH3203`, `RH3208`, `RH5110`, `RH5404`): patched output is identical to today's.
- RH5501 and RH5503 retirement fact: an assembly attribute list inside a closed namespace is a `parse-error` for `apply-fix.sh` (`asm/Asm.cs`). Separately, the formatter already moves a class off a file attribute list's line with a comment inside (`asmf/`), today and patched alike.
- `scripts/test.sh --project architecture`: the spec-structure and consistency checks pass, covering the ledger, `Uses`, owners, and IDs. Two tests fail, as expected until tests are written: 20 test tags name retired IDs (SHARED-ATTR-011, RH5501-004, RH5503-004, RH5523-004), and FMT-BREAK-069 and SHARED-ATTR-029 have no covering test yet.

## Output questions

_None._ Question 1 is the maintainer's answer A. Question 2 is A, the lead's rare-shape decision on that answer. Both are recorded in the change doc's `Decisions`. The other fixes whose output changes are RH5401, RH5419, RH5408, and RH5412–RH5416 and RH5418. They follow the answered pattern, since each formats the declaration "as FMT-BREAK-027 places them". They are listed under visible output 4 for the lead to record next to the answer.

## Internal choices

- Retire SHARED-ATTR-011 and add SHARED-ATTR-029, rather than inverting SHARED-ATTR-011 in place, so that no test tag keeps an ID whose meaning flipped. The alternative was to change SHARED-ATTR-011 to the opposite rule.
- Add FMT-BREAK-069 as a requirement of its own, with its own Why, and have FMT-BREAK-027 point to it. The alternative was to fold it into FMT-BREAK-027 as a qualifier.
- Retire RH5501-004 and RH5503-004 rather than keep them for SHARED-ATTR-012 and SHARED-ATTR-021. A file-level list has no enclosing brace in code that parses, so a covering test could not be written sensibly. The alternative was to keep them with a test built from a broken namespace.
- Retire RH5523-004, since nothing is left in it.
- The withheld requirements' examples become "see SHARED-ATTR-012 and SHARED-ATTR-021" rather than per-rule missing-brace examples. A missing-brace input cannot be run through `apply-fix.sh` (parse error), so per-rule examples could not be checked. The alternative was 12 unchecked examples.
- Rule pages unchanged (role step 4).

## Follow-up candidates

_None new._ The two candidates from `01-spec-author.md` still stand as recorded in `00-lead.md`: the spacing behind `[/* c */`, and an unsplit `[A /* c */, B]` that RH5514 and its siblings report without a fix. Visible output 2 in the change doc shows the second one again, unchanged by this run.
