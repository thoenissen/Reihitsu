# Lead — fix-scope-p9

- Issue: thoenissen/Reihitsu#1140 — "Line-break and alignment fixes change only the code their diagnostic is about (P9)". Labels: enhancement, analyzer, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/peaceful-ritchie-3efy9y` (session-designated). Draft PR: thoenissen/Reihitsu#2316.
- Base at claim: `035a71b` (origin/main).
- Lane: **behavior-change** (widened from bug-fix, decision 1). Originally claimed: **bug-fix** — reason: the issue reports observed outputs that differ from SHARED-FIX-006 (a fix changes only the code its diagnostic is about) and the rules' own fix requirements; the triage comment on the issue also names the bug-fix lane without a change doc, with rule requirements aligned to SHARED-FIX-006 as a clarification.
- Roles: spec author (only for a clarification: rule requirements that restate a wider scope than SHARED-FIX-006), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Issue manager before publishing if candidates are marked `issue`.

## Issue summary (agent text; no maintainer clarification beyond the issue body's P9 principle)

Principle P9 (maintainer decision, recorded in the issue body): a code fix changes only the code its diagnostic is about; the layout of code around it stays. Earlier runs (#1760, #2169) fixed RH5204, RH5206, RH5303–RH5308, RH5111, RH5113, the RH5112/RH5201 chain fallback, the target's leading trivia, and the interior of reported constructs (#1774). Comments of the issue name as still open: RH5110; the headers of RH5403/RH5404 (and RH5417 signature), including a lambda/anonymous method in the header; RH5412/RH5417 region blank-line cases; unmeasured instances of RH5401, RH5408, RH5412–RH5416 "where the fix still formats a whole member". The issue's output questions 1 and 2 are overtaken by #1760.

## Intake check (main @ 035a71b, `scripts/apply-fix.sh`, fixtures in /tmp/intake)

- RH5110 `class C<T> where T : class { int  x  =  1; }` → member reformatted to `int x = 1;` — **goal does not hold**.
- RH5110 `interface I<T> where T : class` / `{` / `}` → becomes `… where T : class;` (braces removed) — **does not hold**.
- RH5110 `public  sealed  class B<T> where T : class` → modifiers respaced — **does not hold**.
- RH5110 nested `public class Inner<T> where T : class { }` → becomes `where T : class;` — **does not hold**.
- RH5403 `if (Q(() => { return  1; })) { a++; }` → lambda block spread over lines and `return 1;` respaced — **does not hold**.
- RH5101 `M(` / `1+2,` / `3)` → `M(1+2,` / `3)` — holds.
- RH5417 `#region getters` above `int P { get { return _x; } }` → no blank line inserted — holds.
- RH5412 `[Obsolete]⏎#region legacy⏎#endregion⏎class A⏎{⏎}` → no fix offered — the comment's instance no longer reproduces as stated.
- Not measured by the lead: RH5404 header, RH5417 signature with a lambda, RH5401, RH5408, RH5412–RH5416 whole-member instances — left to the skeptic's premise check.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic (01) | Skeptic: the remaining instances are specified behavior (RH5110-003/-005, RH5403-003, RH5404-003, RH5417-003); end the run with `Refs`, or widen? | Widen the lane from bug fix to **behavior change**, with a change doc narrowing RH5110, the RH5403 header (incl. `else if` header and a lambda/anonymous method in it), the RH5404 header, and the RH5417 signature to SHARED-FIX-006 / P9. Not escalation 4: the accepted change docs `fix-layout-scope.md` and `layout-fix-parts-keep-their-code.md` did not decide the wide scope as intended, they left the narrowing out for scope and assigned it to #1140, so the issue's goal does not contradict them | The issue's purpose is the maintainer's principle P9; the change docs deferred exactly this work to this issue | Visible outputs change; they follow the maintainer's answered pattern P9 (row 3) | — |
| 2 | Skeptic (01) | Scope of the run | In: RH5110, RH5403 header, RH5404 header, RH5417 signature. Dropped goals: RH5401/RH5408 (the target is the reported property; RH5401-003/RH5408-005 stand), RH5412–RH5416 (the 2026-11-07 instances do not reproduce; header respacing goes to follow-up candidates), the stale "rule specs state the narrowed scope" wording (the change doc states it instead), body output questions 1 and 2 (already A on `main`) | Skeptic's measurements; agent-filed goals | Dropped goals keep today's specified output | — |
| 3 | Skeptic (01) | Skeptic output questions 1–3 (RH5110 code around the clause; RH5110 code behind the clause on its line; RH5403 lambda in the header) | Option **A** for each: only the clause / the reported block changes, the rest keeps its code. Decided as the maintainer's answered pattern P9 (issue body: "a code fix changes only the code its diagnostic is about; the layout of code around it stays", maintainer 2026-10-19), whose reason gives exactly one output for each; they are also rare shapes (no corpus hit, no damage). Listed in the PR's Review notes | P9 answered pattern | Decided by an answered pattern | — |
| 4 | Spec author (02) | OQ1 (rare shape): RH5110 on a generic method whose body holds a shape the formatter refuses outside the clauses (e.g. `int /* c */ x = 1;`, FMT-UNSUP-004) — today withheld | **A**: offer the fix and change only the clause; spec author adds the sentence and example to RH5110-003 | Recommended by the spec author; follows P9 and SHARED-FIX-010 (the fix no longer formats the body); rare shape (no corpus hit, no damage) | Rare shape, lead's (maintainer.md) — listed in PR Review notes | — |
| 5 | Spec author (02) | Visible change 11: a multi-line header with a tab in front of one of its lines withholds the RH5403/RH5404/RH5417 fixes (SHARED-FIX-013 applied to the new header parts) | Accept | Rare input class: RH5601 reports the tab; withholding for a rare class is not in question (policy, Code-fix coverage) | Withholding for a rare class | — |
| 6 | Spec author (02) | Dead-code check of `EmptyTypeDeclarationSemicolonAnalysisUtilities` after RH5110-005 retires | Cleaner checks it in this run (internal, no filter) | Run's own change may orphan it | Internal | — |
| 7 | Skeptic (03) | RH5110 with `{` on the last clause's line (layout-only mode would move the gap in front of the body part) | **B**: withhold the RH5110 fix for this input; expression-body and `;` cells stay as specified | Skeptic recommendation; no entry point keeps that gap and new machinery for a rare class is refused (policy) | Rare shape (brace on the declaration line is reported by the brace rules; no corpus hit, no damage) — withholding for a rare class | — |
| 8 | Skeptic (03) | RH5110 with the body on a later line after a blank line or in another column | **B**: the gap in front of the body is laid out as the formatter lays it out (= `main` for these inputs) | Skeptic recommendation; matches the layout-only mode | Rare shape (other rules report the blank line / misindentation); listed in PR Review notes | — |
| 9 | Skeptic (03) | Header code the formatter rewrites, not only respaces (merged attribute lists, unbraced `else` body, trailing comma in a header initializer) | **A**: kept, as the new requirements already state; change doc lists these outputs. The "class T" defect (structural transforms rewriting tokens inside token-run parts) is the run's own mechanism and is fixed by the implementer | Requirements (incl. FMT-PIPE-035) already demand the code is kept | Decided by unchanged requirements + P9 | — |
| 10 | Skeptic (03) | RH5403-003 `catch (…)` example: no caller reaches it | Drop the example | `StatementBlockParentPolicy` never reports try/catch/finally or switch-section blocks | Internal (spec example) | — |
| 11 | Skeptic (03) | Change-doc wording "the formatter does not change" | Reword to "the formatter's requirements do not change" | Accurate: the formatter's code changes (class T) | Internal | — |
| 12 | Skeptic (03) | RH5417 lambda body in an RH5403 header: no fix offered; on `main` the RH5403 fix cleared it as a side effect | Accept; one line in PR Review notes | Supported end state (policy, Code-fix coverage) | Follows from P9 and decision 3 | — |
| 13 | Lead | Output-question stop before the test implementer | No stop: every visible output change of the change doc follows the P9 answered pattern (decisions 1, 3), a rare-shape decision (4, 7, 8), a rare-class withholding (5, 7), or an unchanged requirement (9) | maintainer.md, resolved output questions | — | — |
| 14 | Spec author (04) | FMT-PIPE-036 anchored-line sentence may lose its only caller (RH5403 header is now a part) | Spec checker verifies whether another caller still reaches it; FMT-SPACE-029 and FMT-PIPE-036 coverage that moves out of RH5403 tests goes to formatter tests (test implementer) | Coverage-first; keep requirements covered | Internal | — |
| 15 | Test impl. (05) | Change doc's *Tests* lines miss three RH5110 tests whose expectation changes | Route to the spec author together with the next spec-side worklist (spec checker findings), not a separate pass | Record correction, small | Outputs already decided by RH5110-003 | — |
| 16 | Test impl. (05) | Values left unpinned until built (RH5110 `=>` on a later line, comment above RH5403 else part, RH5404 multi-line record parameter list, comment in front of removed RH5404 brace; doc-comment ownership for RH5417/RH5110 headers) | Implementer measures them on the built change and reports; test implementer pins them in a follow-up pass before the cleaner | Values depend on the implementation | Each follows RH5110/5403/5404/5417-003 as written | — |
| 17 | Implementer (06) | RH5110 blocked (a): layout-only mode joins inside parts, RH5110-003 keeps the header's and body's line breaks | **Option A**: amend FMT-PIPE-035 with a "parts keep every line break" variant used by RH5110 (~30–40 lines, no new type → below escalation 9); the change doc's "the formatter's requirements do not change" is corrected to name the amendment | The alternative (B) would make RH5110 join wrapped parameter lists elsewhere in the type, which `main` keeps — a regression on code people commonly write and against P9. FMT-PIPE-035 is a node-level entry point used only by code fixes: its wording is internal | The fix's visible output is the one RH5110-003 already states | — |
| 18 | Implementer (06) | RH5110 blocked (b): decision 4 (offer the fix when the kept code holds a refused shape) needs more than a cheap check (precheck refuses the whole target; trivia-duplication risk) | **Revert decision 4**: the fix stays withheld for a refused shape anywhere in the declaration, as on `main`; the 4 tests go back to `main`'s values | policy: rare inputs never justify machinery; withholding for a rare class is not in question | Rare class withholding = `main`'s output | — |
| 19 | Implementer (06) | Two disputed tests: a comment line above `else` (RH5403) / `set` (RH5417) expected at column 8, built fix keeps it with its part (column 12, blank line above) | Built output is right: the `else`/accessor is now a part and SHARED-FIX-013 / FMT-PIPE-037 (unchanged) keep the lines above a part with it; the test implementer rewrites both expectations | Unchanged requirements decide it | Decided by unchanged requirements; rare shape | — |
| 20 | Spec author (07) | Decision 17 written as its own requirement FMT-PIPE-038 (not inside FMT-PIPE-035); change doc section 12 removed and renumbered; case 3 keeps the part's code under the variant | Accept all three | One requirement per decision (sdd/README.md); no source cites the section numbers; follows from the variant | Internal (spec structure) | 73a57c7 |
| 21 | Spec checker (11) | Finding 2: FMT-PIPE-036's anchored-line sentence no longer reached by a code fix | Leave the text as written (deliberately) | Still true of the entry point, covered by `ElseIfTargetWithAWrappedConditionKeepsTheAnchoredLineUnderItsAnchor`; dropping or annotating it buys nothing a reader needs | Internal (spec text) | — |
| 22 | Spec checker (11) | Finding 1: stale doc comment citing retired RH5110-005 (`EmptyTypeDeclarationSemicolonAnalysisUtilities.cs:253`) | Route to the cleaner as a comment-only repair, proved with `verify-text-only.sh`; no spec-checker re-run for a proven comment-only change, the auditor audits the whole tree next | Section 7: comment findings to the cleaner | Internal | — |
| 23 | Auditor (13), repair round 1 | F1 (high, PR-introduced): RH5110 skips the tab withholding the other layout-only callers use | Refuse the class with the existing `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart`; RH5110-003 and change doc state it; tests | Rare class (RH5601 reports the tab); existing cheap check | Withholding for a rare class | — |
| 24 | Auditor (13), round 1 | F2 (medium): RH5110 part that moves, spans lines, with a later line left of the target's line falls back (= `main`'s output, expression body becomes a block) | Keep the fallback; RH5110-003 and change doc section 2 name it; tests pin both sides of the boundary | Rare shape; FMT-PIPE-035/038 fallback already decided; `main`'s output | Rare shape, `main`'s output — listed in PR Review notes | — |
| 25 | Auditor (13), round 1 | F3 (medium): RH5417 lays out a property initializer behind the accessor list, while RH5417-003 says every non-brace token is a part | Bring the code to RH5417-003: the code behind the accessor list is a part (token-run part, as the header); test | Same requirement; P9 | Decided by RH5417-003 as written | — |
| 26 | Auditor (13), round 1 | F4 (low): `KeepsLineBreaksIn` guard in `LineBreakListRewriter.IsMultiLineAfterChainLayout` and test `ParameterListDecidesItsShapeOnAPartThatKeepsItsLineBreak` reach only a direct call | Delete guard and test; spec author removes any FMT-PIPE-038 statement only that input reaches | policy, Supported inputs | No caller reaches it | — |
| 27 | Auditor (19), repair round 2 | F5 (medium, PR-introduced): the RH5417 initializer part now meets RH5417's SHARED-FIX-013 tab withholding — (a) tab in front of a moving line of a multi-line initializer, (b) tab in front of a comment line above the initializer: fix withheld, undocumented and untested | Accept as a rare-class withholding (like decision 5); spec author names it in the change doc (What "New withholding", sections 11/15) and shows the multi-line initializer fallback (19 hint); test implementer pins (a) withheld and the one-line initializer still offered | Rare class (RH5601 reports the tab); follows RH5417-003 + SHARED-FIX-013 | Withholding for a rare class | — |

## Follow-up candidates

- RH5412–RH5416/RH5418 respace modifiers in the header, which the spec does not state (01-skeptic). Rare, no corpus hit, no damage → `register`.
- RH5403 with a `/** */` comment between the header and `{`: fix gives `if (a > 0)`, blank line, `/** c */ {` — same as `main`, not touched by the run (05-test-implementer). Rare, no damage, no corpus hit → `register`.
- RH5303 provider computes its `new`-head part privately; `GetTokenRunPart` gives the same span (13-auditor). Cleanup → `register`.
- RH5110 fix (like whole-document formatting) puts a blank line in front of a tab-indented comment line between the last clause and `{` (15-test-implementer). Rare, no damage, no corpus hit → `register`.
- RH5301, RH5302, RH5205, RH3004 format the inside of their targets without parts, not measured (01-skeptic). No corpus hit named, no damage → `register`.

## Worklist / next step

- Done: skeptic 01 (verdict: do not make the change as a bug fix; widened, decision 1).
- Done: spec author 02 (change doc `sdd/changes/2026-12/layout-fix-headers-keep-their-code.md`, Draft, commit a05d476). Open for spec author: add decision 4 to RH5110-003; set Status Accepted after skeptic.
- Known build risk (02): RH5110 under decision 3 cannot use the declaration as the FMT-PIPE-035 layout-only target; watch for escalation 9.
- Known: architecture test fails on 17 tests tagged with retired RH5110-005 — test implementer retags.
- Done: skeptic 03 (proceed narrower, commit a0b12bf); decisions 7–13.
- Done: spec author 04 (commit 2b727a6), change doc Accepted. No output questions open (decision 13).
- Done: test implementer 05 (commit 0b84f51): 131 analyzer tests fail as intended on main's src.
- Done: implementer 06 (f09e99b, fdcbbcd): RH5403/5404/5417 built; RH5110 blocked → decisions 17–19.
- Done: spec author 07 (73a57c7): FMT-PIPE-038 added (architecture coverage test fails until a test covers it).
- Done: test implementer 08 (3a470e4, 862b83d). Formatter test project does not compile until `keepsLineBreaksInParts` exists (implementer adds it).
- Done: implementer 09 (28beaf5, 4e3374f): all tests pass (Debug); +69/-15, no new type; added a guard in `LineBreakListRewriter.IsMultiLineAfterChainLayout` (existing prediction of a later join) — auditor to judge.
- Done: cleaner 10 (645cb36): clean, Release 0 warnings; decision 6 — nothing dead.
- Done: spec checker 11 (d93dbce): 2 small findings → decisions 21, 22.
- Done: cleaner 12 (2a9db95): comment fixed, text-only proof PASS.
- Done: auditor 13 (c11f148) on audited head 372f745: findings F1–F4 → repair round 1 (decisions 23–26).
- PR Review notes to include: decision 12 and the RH5417 constructor-initializer lambda on one line now stays reported without a fix (13 hint).
- Done: spec author 14 (eeebd57): fallback bullet also covers a header line written left of the declaration line (accepted, part of decision 24).
- Done: test implementer 15 (486bd32, d24f599): 4 tests fail until built.
- Done: implementer 16 (a50951e, 1883a38): all tests pass.
- Done: cleaner 17 (7c26ccc): clean.
- Done: spec checker 18 (a57feff): consistent.
- Done: auditor 19 (c31dd52) on 822bd3b: F1–F4 closed; new F5 → repair round 2 (decision 27).
- Done: spec author 20 (65c01f9). Decision: test implementer writes all five tests 20 names (incl. the three optional ones: they pin visible change-doc outputs).
- Done: test implementer 21 (0bbd451, f951df7): 5 tests pass; format.sh changed nothing.
- Decision 28: cleaner 22 skipped this round — test-only diff already formatted by format.sh, Release build 0 warnings (lead ran build.sh).
- Done: spec checker 23 (4be92e9): consistent.
- Done: auditor 24 (e0d4c11): PASS. **Audited SHA: 7e67e1183431c954ed97c4d4f0d399930da39417.** Hints (test-name article, RH5110 fallback column boundary untested — same predicate pinned by RH5102/RH5107, measurement-note wording) left as is (decision 29: non-blocking, no repair round for wording).
- Next: validator 25 → publish.
