Role: spec author
Commit: a6e84ae
Verdict: spec written

My prompt named the change to make: carry decisions 15, 17, and 18 into the change doc and the specs. It carried no suspected cause and no hoped-for verdict. I worked from `00-lead.md`, `04-spec-author.md`, `05-test-implementer.md`, `06-implementer.md`, the specs, and my own measurements. The change doc stays `Status: Accepted`.

## Changed requirements

- **FMT-PIPE-038 — The layout-only mode can keep every line break inside a part — added** (decision 17).
  - When the caller asks for it, every line break inside a part stays in its gap, with that gap's blank lines.
  - Nothing inside a part is joined. A move across two or more tokens (FMT-PIPE-035 case 3) does not send the part to the other mode either.
  - The rest of FMT-PIPE-035 holds as written: the shape around the parts, the shift, and the fallback for a line left of the target's line. FMT-PIPE-037 stays a separate request.
  - Only RH5110 asks for it. The SHARED-FIX-013 fixes do not.
  - It has one example: the class declaration as target, as the RH5110 fix passes it. The example keeps a wrap behind the base list's `:` and an indexer's wrapped parameter list. Without the request, FMT-BREAK-042 and FMT-BREAK-058 join both.
  - `pipeline.md` *Uses* gained RH5110-003 and FMT-BREAK-042. The ledger gained FMT-PIPE-038.
- **FMT-PIPE-035 — clarified.** At the end of *Joins inside a part*, one sentence now points to FMT-PIPE-038. Nothing else in the requirement changes.
- **RH5110-003 — changed** (decisions 17 and 18).
  - *In front of the first clause* now cites FMT-PIPE-038 for "join a line break inside it".
  - *Behind the last clause*: the code "keeps its code and its lines, also where formatting the document would join a line break inside it (FMT-PIPE-038)".
  - *Withholding* (decision 18, back to `main`): where the formatter refuses the declaration, the fix is withheld wherever the shape stands — in a clause, in a gap the fix lays out, or in the kept code. The sentence names FMT-UNSUP-009, -013, -004, -017, and -010. The decision 4 sentence ("does not withhold the fix") is deleted.
  - *Why*: one sentence now gives the reason for keeping every line (the parts can hold a type's every member). Another replaces the decision 4 reason with the reason for withholding: the formatter refuses the whole target, and showing the narrowing safe is more than a cheap check.
  - *Examples*:
    - New example, "the code in front of the clause and the body keep their lines": `void P<T>([A]⏎ int a, T b)` and `M(⏎ 1, 2);`.
    - The decision 4 example is now a negative example (no code fix is offered).
    - The FMT-UNSUP-013 example lost its "the other side:" intro, because there is no other side now.
  - *Uses*: added FMT-PIPE-038.
- **Change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`.**
  - *Affected requirements*: FMT-PIPE-038 is added. FMT-PIPE-035 now reads "a sentence that points to FMT-PIPE-038". The FMT-STRUCT-018/031 note now reads "their behavior does not change".
  - *What*:
    - The RH5110 bullet says that both pieces of code keep every line break (FMT-PIPE-038).
    - The decision 4 bullet is replaced with "RH5110 stays withheld where the formatter refuses the declaration … as on `main`".
    - The join bullet is limited to RH5403, RH5404, and RH5417 headers, and names RH5110 as the exception.
    - The paragraph that said "The formatter's requirements do not change" now names FMT-PIPE-038 as the one new formatter requirement. It states that whole-document formatting and the CLI are unchanged. It keeps the class-T sentence.
  - *Section 1* (decision 15): a second input/before/after shows the kept line breaks. "Before" was measured on 035a71b. The *Tests* line now names the three tests that 05 found, by their names on `main`: `VerifyFixJoinsTheWrappedParameterListOfAnIndexerOfTheType`, `VerifyFixesOfTwoTypesJoinTheWrappedParameterListsOfTheirIndexers`, and `VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList`. The test implementer renamed them to `…Keeps…`.
  - *Old section 12* (RH5110 offered for a refused shape in kept code) is removed, because it is no longer a visible change. Sections 13–15 are now 12–14, and every in-doc reference was updated (intro, P9 decision list, header-tokens decision, section 8 *Tests*).
  - *Decisions*:
    - "RH5110 is withheld only for a shape … in what it lays out" is replaced with "RH5110 stays withheld for a shape the formatter refuses anywhere in the declaration". It records the first decision, why the build reversed it, and that the output is `main`'s.
    - New decision: "The code around RH5110's clauses keeps every line break" (FMT-PIPE-038).
  - *Alternatives*: two were added. One is that RH5110 joins inside its parts like the other three fixes. The other is that RH5110 is offered for a refused shape in kept code only.

No rule page changes. The normal-case report and fix are unchanged for the user: decision 18 returns to `main`'s withholding, and the kept line breaks are a corner case. `specs/README.md` is unchanged, because there are no new code owners.

### Decision 19 (lines above `else` / `set`)

No spec change is needed. RH5403-003 and RH5417-003 make `else` and the accessor's code into parts, and neither says that the formatter lays out the lines above its parts. So SHARED-FIX-013's default holds: the lines above each part stay with it (FMT-PIPE-037). No spec example shows a comment line above `else` or above an accessor. I checked this with `rg` over `sdd/specs` and the change doc. The test implementer rewrites both expectations as decided.

## Examples for the tests

- **FMT-PIPE-038**: the new example. It needs a formatter test that calls the internal `FormatNodeInDocumentAsync` with the variant flag the implementer adds, and that test must carry the tag. Until it exists, the architecture coverage check fails on FMT-PIPE-038, which is expected. For a FMT-PIPE-038 test that exercises case 3, a seed is `.FirstOrDefault()?.⏎ToString()` inside a part: it keeps its line break.
- **RH5110-003**:
  - The new kept-lines example, which matches 05's `VerifyFixKeepsTheLineBreakBehindAnAttributeListInTheParameterList` plus an argument-list wrap in the body.
  - The refused-shape example, which is now negative. Per decision 18, the four tests 05 flipped (`VerifyFixIsOfferedForACommentBetweenTheReturnTypeAndTheName`, `FixIsOfferedWhenTheConstrainedDeclarationHoldsACommentTheFormatterRefuses`, `FixIsOfferedWhenTheConstrainedTypeHoldsACombinedFieldWithADirectiveInside`, `CodeAroundTheClausesTests.VerifySpecificationExampleOfShapesTheFormatterRefusesInTheKeptCodeIsFixed`) go back to "no code fix is offered".

## Examples checked

Fixtures are in `/tmp/p9s7`.
- **FMT-PIPE-038 example and change doc section 1, second input.**
  - `scripts/compile-fixture.sh /tmp/p9s7`: 5 of 5 compile (both inputs, both outputs, and the refused-shape input).
  - `scripts/apply-fix.sh RH5110` on the inputs, at HEAD a6e84ae and at 035a71b (a worktree, since removed), under LF and CRLF. Both give the same result: the clause on its own line, the base-list wrap joined, the indexer list joined, `[A] int a` joined, and `M(1, 2)` joined. That is the section 1 "before". The expected outputs differ from it only in those joined line breaks, which FMT-PIPE-038 keeps. The clause placement matches.
  - `apply-fix.sh --diagnostics-only RH5110` on the outputs: no diagnostic. On the inputs: exactly the marked span.
  - The "after" outputs are not produced by any code yet, because the variant is not built.
- **RH5110 refused-shape example (now negative).** `apply-fix.sh RH5110` at HEAD gives `no-fix-offered` (LF, CRLF), with 3 diagnostics at the marked spans.
- **`scripts/test.sh --project architecture`**: 301 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, for FMT-PIPE-038 with no covering test, which the test implementer must add. The Uses, ledger, and work-folder-pointer checks pass.
- **Not checked.** I did not re-run every other RH5110 example against the variant. The test implementer's 05 script found exactly three RH5110 tests whose expectations depend on joins inside parts. Every one of them is now covered by section 1.

## Output questions

_None._ Decision 17 realizes the output RH5110-003 already stated, and decision 18 returns to `main`'s output (rare-class withholding).

## Internal choices

- **The variant is a new requirement, FMT-PIPE-038, rather than more text inside FMT-PIPE-035.** FMT-PIPE-035 gets one pointer sentence. Reason: `sdd/README.md` asks for one requirement per decision, each with its own *Why*. The variant has a different reason from FMT-PIPE-035's joins, and FMT-PIPE-037 sets the precedent for a caller's request as its own requirement. Alternative: a bullet inside FMT-PIPE-035, as decision 17's wording put it. The effect is the same, so the lead may still fold it in.
- **Old change-doc section 12 is removed and the later sections renumbered**, rather than kept as a "no change" section. Reason: *Visible output changes* lists changes only, and the reversal is recorded under *Decisions*. Nothing outside the doc and the work folder cites the section numbers (checked with `rg` over `src` and `tests`).
- **FMT-PIPE-038 states that case 3 (a move across two or more tokens) also keeps the part's code in the variant.** This is what skipping the join classification entirely gives, as 06 described the build. Alternative: keep the case 3 fallback in the variant. That would need the classification the variant is meant to skip, and RH5110 has no reason to want it.

## Follow-up candidates

_None._
