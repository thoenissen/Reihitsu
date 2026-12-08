# Lead — layout-fix-part-writeback

- Issue: thoenissen/Reihitsu#1774 — `agent-filed` (goals, "Done when", target behavior, and the prescribed shared write-back step are proposals). Milestone 1.8.0.
- Slug: `layout-fix-part-writeback`
- Branch: `claude/dazzling-curie-b6hxr9` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2169
- Lane: behavior-change — requested changed code-fix results (the parts inside a reported construct keep their own code) for RH5101, RH5102, RH5303–RH5308, RH5403, RH5404, RH5417; production paths plus a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check (main f487f27d)

Ran `scripts/apply-fix.sh` on RH5101 and RH5403 fixtures (LF and CRLF). The goal does not hold yet: RH5101 turns the argument `1+2` into `1 + 2` and re-formats a lambda block argument (`int  y = x;` → `int y = x;`, blank line inserted between its two statements); RH5403 on `if (a > 0) { int  y = a; a++; }` writes `int y = a;` and inserts a blank line before `a++;`. The run goes on.

## Clarifications

- The only issue comment is agent text (footer): it folds in the remainder of the closed thoenissen/Reihitsu#1605 — a layout-only mode for the node-level entry point — as the same partial write-back design this issue decides, together with the remainders of thoenissen/Reihitsu#1140 and thoenissen/Reihitsu#1684. No maintainer clarification exists.
- The issue text itself states that a shared write-back step is likely a new type of more than about 100 production lines, i.e. escalation 9 before it is built, and carries an open design question (A/B/C) about multi-line parts, which is an output question.

## Maintainer answers

- Batch 1, Q1 (shape question, multi-line part in RH5101/RH5102/RH5303–RH5308/RH5404 fixes): **A** — the part keeps its code, and its later lines move by as many columns as its first line. Consequences recorded with the question: a raw string moves with its first line; a line inside a verbatim string, multi-line comment, or disabled text keeps its column; a later line that cannot move far enough left withholds the fix (rare class).
- Batch 2 (answer: "as recommended"):
  - Q1 **M** — a multi-line part whose shifted later lines would start left of the indentation of the line the construct starts on is laid out as on `main` (its code formatted); every other part keeps its code as 1A. Covers RH5102 trailing lambda `d.GetOrAdd(key, k =>⏎{…});`, RH5404-005 member on the brace line, RH5303 element on the brace line.
  - Q2 **B** — a line break inside a part that formatting would join is joined, as on `main` (RH5101, RH5102, RH5303, RH5305, RH5308; complete list): `var r = a ? s⏎.Length : 2;` → `var r = a ? s.Length : 2;`, `M(x⏎+= 1, y, y);` → `M(x += 1, y, y);`, `F(⏎out⏎var v, 1);` → `F(out var v, 1);`, RH5303/RH5305 element `s⏎.Length` → `s.Length`.
  - Q3 **A** (escalation 9 re-confirmed) — build the step as a layout-only mode of the formatter's node-level entry point: the phases lay out the construct's delimiters around the parts as kept, then each part's code is written back; likely a new type > ~100 lines in `Reihitsu.Formatter`.
- Batch 3 (answer: "as recommended"): 04 Q2 **A** — a line break inside a part that formatting would join is joined in RH5304, RH5403, RH5404, RH5417 too, rest of the part kept (`int _x⏎= 1+2;` → `int _x = 1+2;`, `s⏎.Length` → `s.Length`, `a = s⏎.Length+1;` → `a = s.Length+1;`). With batch-2 Q2 B this covers all nine rules that reach the case; RH5306/RH5307 never report it.
- Batch 4 (answer: "as recommended"): **A** — RH5101 `return Outer(⏎Inner(⏎"a",⏎"b"),⏎"c");` → `return Outer(Inner("a",⏎                           "b"),⏎                     "c");`: after the join inside the part, `"b"` stays aligned under `"a"` (as `main`), not moved by the part's shift. The answer is the output. The "Why" line of the question stated the rule as "a part whose line breaks are joined is laid out as on `main`"; that wording would also reformat `1+2` in batch 3's `int _x⏎= 1+2;`, which the maintainer answered as kept, so it is NOT adopted as a rule. The spec states the output in a way consistent with batch 3: the join is made, a later line of the part that was aligned to a token behind the joined break is aligned by the formatter, the code inside the part stays.
- Batch 5 (answer: "as recommended"): 07 Q1 **A** — a later line of a part that hangs from a token a join moved (at an offset, or not exactly in its column) follows that token and keeps its offset to it; batch 4 is the offset-0 case. Examples: `"b"⏎    +"x"` → `+"x"` four columns right of the realigned `"b"`; a lambda block stays under its realigned `() =>`; `"b"` one column off `"a"` stays one column off; RH5404 `string _x⏎= "a"⏎    +"b"` → `string _x = "a"⏎                  +"b";` (offset 2 to `"a"` kept). Applies to RH5101, RH5102, RH5303–RH5305, RH5308, RH5403, RH5404, RH5417.
- Batch 1, Q2 (escalation 9, the shared write-back step in the code-fix layer, likely a new type > ~100 lines): **A** — build it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author 01 | Nested constructs of the same rule (inner block / type body / argument list inside the reported one): ask, or follow the answered pattern? | Answered pattern of `fix-layout-scope.md` *Decisions* ("statements of a reported block and members of a reported type body keep their own shape"): after one outer fix the inner construct keeps its code and stays reported; Fix All corrects both in one application (SHARED-FIX-002 unchanged) | The answer's reason gives one output for the inner construct | Covered by a recorded maintainer answer; listed in the PR as a pattern-decided case | (spec draft) |
| 2 | spec author 01 | Escalation 10 for multi-line verbatim strings / comments / disabled text inside a part | Not raised: no shape to declare | Declaring it would refuse common files and delete no special case; the line keeps its column as on `main` | Nothing changes for those inputs | — |
| 3 | skeptic 03 | Defect 3: Fix All over nested constructs for BatchFixer rules | No new test; existing `GetFixAllScenario` of RH5101/RH5102/RH5403/RH5404 pin SHARED-FIX-002; their stale comments are updated by the test implementer | coverage-first | No output changes | — |
| 4 | skeptic 03 | RH5404-004 nested type with `;` behind it | Follows decision 1 (nested type is a part, kept as written); with a comment between `}` and `;` the inner fix stays withheld (rare class, RH5404-004). Spec author updates RH5404-004 text/example; change doc lists it; the three RH5404 tests are updated | Answered pattern + rare-class withholding | Pattern of a recorded answer; rare class withheld | (spec) |
| 5 | skeptic 03 | RH5308 nested condition `b==c` | Answered pattern: kept as written; spec says "the condition of each conditional in the construct" | "Interior of an element stays as written" gives one output | Pattern of a recorded answer | (spec) |
| 6 | skeptic 03 | SHARED-FIX-013 wording: placement of a part behind another part on its line | The gap in front of the part is the formatter's; the column follows the kept code in front of it (matches RH5307 `m[1+2, 2]` and RH5304 relative columns) | Matches existing example; the other reading is re-reported | Keeps examples' outputs; RH5304 output is the only non-re-reported one | (spec) |
| 7 | skeptic 03 | SHARED-FIX-013 blank-line clause | "Stay as written" covers only gaps without a delimiter (statements, members); gaps with `,` `?` `:` as `main` | Gives `main`'s measured output | Same as `main` | (spec) |
| 8 | skeptic 03 | RH5403-003/RH5417-003 wording includes header statements | Narrow to statements of the construct's own bodies; header stays as `main` (#1140); add RH5417 non-goal | Change doc already says so | Same as `main` | (spec) |
| 9 | skeptic 03 | Tab in front of a line of a multi-line part | Keep withholding (rare class). The per-line shift decision has one owner: extend `SyntaxIndentationUtilities.TryShiftMovedLines` (or its successor) with a mode, never a second copy (FC-015) | One owner; rare class | Rare-class withholding | (impl) |
| 10 | skeptic 03 | Issue goal: placement `src/Reihitsu.Analyzer.CodeFixes/Core/` | Dropped as a prescription; placement follows the architecture decision | Defects 1/2 are formatter-phase decisions | Internal | — |
| 11 | skeptic 03 | Issue goal: header and RH5110 narrowing | Dropped from run; stays on #1140 | Scope | No change vs `main` | — |
| 12 | spec author 04 | 04 Q1: nested argument list that is also reported, inside an argument (`M(⏎P(⏎1, 2), 3)`) | Answered pattern of batch-2 Q2 B: the line break lies inside a part and formatting would join it, so it is joined → `M(P(1, 2), 3);` (as `main`); narrows decision 1 for joins | Q2 B's reason (a line break formatting would remove is not intended layout) gives one output | Pattern of a recorded answer; equals `main` | 972a62fc |
| 13 | spec author 09 | Answer M's left-of-construct measure: count lines placed by the batch-5 rule? | Count them | M's reason (no line left of its own statement) gives one output; leaving them out lets an offset line land left of the statement | Pattern of a recorded answer | 9e67d588 |
| 14 | spec author 09 | Raw string starting on a line the batch-5 rule places | Moves with that line | Answer 1A: a raw string moves with its first line | Pattern of a recorded answer | 9e67d588 |
| 15 | implementer 08 | Disputed (a): 12 results assert the outer fix's output but verify a single fix where the expectation needs the nested one to stay reported | Test implementer switches them to the verifier that matches the assertion (e.g. `VerifyEachCodeFixWithEndOfLine`); expected outputs stay | The asserted outputs are decided (decision 1, 4); only the harness call is wrong | Outputs unchanged | (tests) |
| 16 | implementer 08 | Disputed (b): CRLF variants of inputs without a line break expect CRLF output | Test implementer corrects them per FMT-PIPE-007/SHARED-FIX-008 (detected ending LF) | Unchanged requirements decide it | Unchanged requirement | (tests) |
| 17 | implementer 08 | Disputed (c): RH5404 `public void Foo() { }` expanded; RH5417 blank line inserted | Test implementer updates to RH5404-003 (member keeps its code) and RH5417-003 (no blank line inserted) | Maintainer answers recorded in `fix-layout-scope.md` decide them | Covered by recorded answers | (tests) |
| 18 | implementer 08 | Architecture finding: `KeptPartLayout` approximates the token a later line hangs from (nearest earlier line at/left of its column) instead of reading the indentation phase's anchor; a line written left of its anchor gets col 24 where FMT-PIPE-035 gives 26 | Change the structure in this run: the indentation phase records the anchor token of each line in `LayoutModel`, `KeptPartLayout` reads it — no approximation | The approximation is a prediction of the indentation phase (FC-044); the change stays in the component the run changes and inside the structure escalation 9 (batch 2 Q3 A) confirmed | Brings the code to the unchanged FMT-PIPE-035 | (impl) |
| 19 | implementer 08 | FMT-PIPE-035 says parts are nodes; the overload takes `TextSpan`s (RH5303 head is a token range) | Spec author words parts as spans of whole tokens | Internal API; no assembly is a public library | Internal | (spec) |
| 20 | implementer 08 | CS0419 ambiguous cref in ~25 formatter test files after the new overload | Cleaner resolves | Warning cleanup | Internal | (cleaner) |
| 21 | implementer 08 | RH5101/RH5102/RH5403/RH5404 Fix All moved from `BatchFixer` to `DocumentOrderFixAllProvider` | Accept | Needed so nested reported constructs are fixed in one Fix All (SHARED-FIX-002) once the outer fix no longer formats the inner | Fix All result is the decided one | 60529760 |

## Follow-up candidates

- RH5403/RH5417: lambdas/anonymous methods in the header of a reported statement are formatted with the header (`if (Q(() => { return  1; })) { a++; }`) — add as a case to thoenissen/Reihitsu#1140 — 03-skeptic.
- SHARED-FIX-010: fixes stay withheld when an unsupported shape lies inside a part although the part is now kept; narrowing that guard is a change of its own — 03-skeptic.
- A part's own leading comments are still laid out by the formatter (e.g. `/// <summary>x</summary>` above a member in a body RH5404 reports spreads over three lines); keeping them is an output question for a change of its own — 02-spec-author.

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit 5e4ff052). Batch 1 asked: Q1 multi-line part (A/B/C) + Q2 escalation 9 (shared write-back step).
- 02-spec-author: verdict `change doc written` (3af67046). Change doc `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md`; new SHARED-FIX-013.
- Open output question for batch 2 (before test implementer): 02 Q1 — line break inside an argument that formatting would join (RH5102/RH5101), A keep break → one argument per line, B join as `main`. Not recorded as answered pattern: the answer's reason does not decide the list's re-layout.
- 03-skeptic: verdict `output question` (05e070c4). Architecture finding: one-line/wrapped decision (FMT-BREAK-012/013/018, LineBreakPhase) and anchored columns behind a kept part (FMT-INDENT-023, IndentationPhase) must be read from a formatter run that sees the parts as kept; a code-fix-layer step on formatted parts predicts those phases (FC-044). Decision: change the structure (refusal not viable — common code); it moves the step into the formatter's node-level entry point, which goes beyond answer 2A's "step in the code-fix layer" → re-asked as escalation 9 in batch 2.
- Batch 2 asked: Q1 (trailing multi-line part left of its statement: A vs M), Q2 (line break inside a part that formatting would join: RH5101/5102/5303/5305/5308, keep vs join), Q3 (escalation 9 re-confirm: formatter layout-only mode).
- 04-spec-author: verdict `spec written` (972a62fc), change doc still Draft. New FMT-PIPE-035 (layout-only mode); SHARED-FIX-013 rewritten.
- Batch 3 asked: 04 Q2 — Q2 B's list was declared complete but RH5304, RH5403, RH5404, RH5417 reach the join case too (A join / B keep). Not decided as a pattern because the maintainer was told the list was complete.
- 05-spec-author: change doc Accepted (e724e9b1); no spec change. Lead accepts the change doc.
- 06-test-implementer: verdict `tests written` (52741c5f tests, 5ffbccda handover); 131 focused failures on main as expected; architecture 282/282.
- For the spec checker: stale FMT-INDENT-034 sentence (`indentation.md` ~3551, RH5308 `x + 3) > 0` column 12 → now 8); skeptic's item 3 was wrong about RH5305 having no nested case (its Fix All scenario is one, re-expected).
- Batch 4 asked at once (blocks a test): RH5101 `GetFixAllScenario` — join inside a part whose later line was aligned to a token behind the joined break: `"b"` aligned under `"a"` (col 27, as `main`) vs moved with the part's shift (col 25).
- Batch 4 answered A; the test already expects it (no test change).
- 07-spec-author: spec written (46ddd395); FMT-PIPE-035 new bullet (line aligned with a joined token). Chain links read as covered (internal choice).
- Batch 5 asked (before implementer, so it builds one rule): 07 Q1 — a later line hanging from a token a join moved, at an offset / not exactly in its column (A follow token keep offset; B part's shift; C formatter's column, code kept).
- Batch 5 answered A. 09-spec-author: spec written (9e67d588); new examples FMT-PIPE-035 (lambda under `"a"`), RH5101-003 (operator line `+"x"`, `"b"` one column off), RH5404-003 (`string _x = "a"⏎+"b"`) need covering tests.
- 08-implementer: `test disputed` (60529760 code, 55f9f913 handover); 20 analyzer failures, all disputed; other projects green. Production +1506/-63.
- 10-test-implementer: tests written (510f9f59, 8645341d). Disputed 20 pass; 09 examples pass; red: left-of-anchor case (RH5101 LF/CRLF + formatter layout-only test), col 24 vs 26.
- 11-spec-author: decision 19 done (23a4d50c). 12-implementer: decision 18 done, tests pass (863e2728); anchor recorded in `TokenLayout.Anchor` by all 17 contributors, no new type. Architecture: `UsesListsExactlyTheReferencedRequirements` fails — pipeline.md references RH5303-005 without `Uses` (from 23a4d50c) → spec author 11 continued (small correction).
- Spec author 11 fixed the Uses row (0c810e4f); architecture Debug 282/282.
- 13-cleaner: clean (dfbeab6d); Release build 0 warnings.
- 14-spec-checker: findings 1 (ff04e5ce) — stale FMT-INDENT-034 last paragraph (`indentation.md` ~3551: RH5308 `x + 3) > 0` col 12 → 8). Repair round 1 (same requirement): spec author 15 fixed it (206f4866). 16-spec-checker: consistent (668a71a7).
- Merged origin/main 69c6a114 before the audit (clean; it touched `BlankLineCodeFixUtilities.cs` and `SyntaxIndentationUtilities.cs`, which the run uses). `scripts/build.sh` green, 0 warnings.
- Next: auditor (17).
- (done) test implementer (10): decisions 15–17, tests for 09's examples, and a test for a later line written left of its anchor (`"b"` one column left of `"a"`, FMT-PIPE-035 gives 26). Then spec author (11) for decision 19. Then implementer (12) for decision 18 and any failing tests. + Open-in-this-run replacement; then test implementer.
- (older) Batch 2 answered. Next: fresh spec author (04) with worklist = answers + decisions 4–8 + skeptic's change-doc gaps; then test implementer.
