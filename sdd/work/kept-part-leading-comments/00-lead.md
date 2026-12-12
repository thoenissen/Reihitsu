# Lead — kept-part-leading-comments

- Issue: thoenissen/Reihitsu#2181 — "RH5404: Comments in front of a kept part keep their layout". Labels: enhancement, analyzer, formatter, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/determined-planck-f2dywb` (session-designated). Draft PR: #2277. Claim commit pushed.
- Slug: `kept-part-leading-comments`.
- Lane: **behavior-change** — the issue asks for changed output of the layout code fixes (comment lines in front of a kept part). Related accepted change doc: `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (thoenissen/Reihitsu#2169).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5404` on `main` (dc12bb4), fixtures in `/tmp/intake2181`:
- `class K { /// <summary>x</summary> int _a; }` (members on own lines, `}` behind the last member): the fix spreads the one-line doc comment over three lines (`/// <summary>`, `/// x`, `/// </summary>`); two-member variant: both comments spread. LF and CRLF alike.
- Result: the goal does not hold yet — the run goes on.

## Maintainer's clarifications

- Triage comment (agent footer, so agent text, not a maintainer clarification): milestone 1.8.0; #1140 runs after this one since both touch the RH5403/RH5404 code-fix providers.

## Maintainer answers

- Shape batch (questions 1 and 2 of `01-spec-author.md`): **1A, 2A** ("as recommended"). 1A: comment lines above a part stay as written like the part's own code, move with the part by its shift, a column-0 line stays in column 0; neighbours (comment before closing brace, `///` written behind code, trailing comment, blank lines) stay as today. 2A: directive lines above a member stay as written as inside a member; `#region` moves with the member, other directives keep their column; `#endregion` before `}` as today.
- Batch 2 (questions 1 and 2 of `02-spec-author.md`): **1A, 2A** ("as recommended"). 1A: RH5303/RH5304 lay out the comment lines above an element as today. 2A: a line above a part that would land left of the construct's line is laid out as today; the part keeps its code (no fallback). Rows 3 and 5 (answered-pattern cases) were shown as information; not overruled.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author for the full draft? | Fresh agent | context growth 101k, cache cold (>5 min), above the 50k threshold | process only | — |
| 2 | skeptic | Skeptic amendment 1: RH5107/RH5109 missing from the rule list | Route to spec author: name them next to RH5101/RH5102 as not reaching the case (RH5107-004, RH5109-004) | factual completeness | they withhold the fix, output unchanged | — |
| 3 | skeptic | Skeptic amendment 2: `/* d */ int _b;` with a comment above, undecided in FMT-PIPE-037 | Decide by answered pattern 1A: the lines above move by the shift of the part's first line; route to spec author; list in PR Review notes | 1A's reason (lines above move with the part as one piece) gives exactly one output | covered by answer 1A | — |
| 4 | skeptic | Skeptic amendments 3, 4: FMT-PIPE-037 *Why* and *Columns* wording | Route to spec author | spec wording | wording only | — |
| 5 | skeptic | Skeptic amendment 5 / rows 1–2: correctly indented comment or `#region` above a misindented member ends off by the member's shift; RH5204/RH7304 then report it | Covered by answered patterns 1A/2A; spec author adds it to the change doc's Visible output changes; shown to the maintainer as information with the batch; listed in PR Review notes | 1A/2A reason gives one output | covered by answers 1A, 2A | — |
| 6 | skeptic | Spec author continue or fresh for amendments | Fresh | prior agent 183k tokens | process | — |
| 7 | test implementer | Direct node-level API test for FMT-PIPE-037? | None; FMT-PIPE-037 covered through the fixes (RH5404 tests tagged); how a caller asks is the implementer's internal choice | avoids forcing a public signature; coverage via real callers | internal API | 1589d43 |
| 8 | implementer | Production size 682+/193- in 20 files with a new type `KeptLinesAbove` — escalation 9? | No escalation: it is the code implementing the issue's own fix (maintainer.md esc. 9 exempts it); ~160 lines are moves | issue's own fix | — | fbc3782 |
| 9 | implementer | Rules whose fix never reaches the case (RH5101, RH5102, RH5107, RH5109, RH5306–RH5308) pass `true` | Accept, as the spec states | follows SHARED-FIX-013 as written; one argument each | their fixes are withheld/unreached, output unchanged | fbc3782 |
| 10 | implementer | Blank lines between kept lines above if a phase changed the count of text lines | No action, no follow-up | no phase does this; no caller reaches it | unreachable | — |
| 11 | audit 1 | Finding #1 (high) + architecture finding: a parsed multi-line `///` comment above a part whose markers are not all in one column — later lines are aligned by the indentation rewriter, not by FMT-PIPE-037 | Refuse the class first (rare input): cheap check "the `///` lines of one documentation comment above a part do not all start in one column" → that part's lines above are laid out by the phases as today, the part keeps its code (same outcome as the answered land-left case, batch 2 Q2). Spec author states it in FMT-PIPE-037; test implementer covers cells (a)–(d) parsed and not parsed; implementer builds the check | rare class; refuse by cause, no modelling of the rewriter's column | output equals `main` for that class (refusal for a rare class; batch 2 Q2 pattern) | — |
| 12 | audit 1 | Escalation 10 for that shape? | Not an option: declaring it would delete no special case (`sdd/policy.md`: a shape that deletes nothing is not declared) | policy | — | — |
| 13 | audit 1 | Auditor follow-up candidate: misaligned multi-line `///` inside a part (FMT-PIPE-035, pre-existing) | Dropped, not a follow-up | serves only a rare input class (misaligned doc-comment markers) | pre-existing, unchanged | — |
| 14 | audit 1 | Findings #2 (FC-015 private EndsWithLineBreak copy) and #3 (ToValues/Matches copies) | Route to implementer: reuse Core `SyntaxTriviaUtilities` and the existing `KeptParts` helpers | PR-introduced duplication | internal | — |
| 15 | audit 1 | Hint: cleanup strips trailing whitespace behind a comment line above a part | Spec author states in FMT-PIPE-037 that trailing whitespace is not kept text, as for the part's own lines (if that is how the part's own lines behave; otherwise report) | matches today's output | output equals today | — |
| 16 | repair 1 tests | Test implementer found a further failing member of the row-11 class: `/* a */ /// …` multi-line comment with markers all in one column, parsed mode, later markers left at col 18 instead of 12 (same two-owner cause) | Refuse by the cause, not the cells: a `///` comment spanning several lines above a part stays with the part only when every `///` marker is the first text on its line and all markers start in one column; otherwise that part's lines above are laid out by the phases (as on `main`). Spec author widens the FMT-PIPE-037 condition; test implementer changes the `/* a */` same-column test's expectation to `main`'s output; implementer builds one check | `findings.md` refuse by cause; the two components agree only under that precondition | refusal for a rare class, output equals `main` | — |
| 17 | repair 1 impl | Tab guard still withholds the fix for a tab before a moving line above a part whose markers do not line up | Accept | rare class (tab plus misaligned markers); withholding is the safe refusal | withholding for a rare class | 943a1be |
| 18 | repair 1 impl | Move `IsDocumentationLine` from the analyzer to Core (public) to avoid a third copy | Accept | removes duplication; no assembly is a public API | internal | 943a1be |
| 19 | before audit 2 | `origin/main` moved 4 commits (851157a) | Merge (no rebase); conflicts resolved by owners: spec author 17, test implementer 18, implementer 19 (commits the merge) | lead.md section 6 | merge keeps both sides | f2741da |
| 20 | merge | main's new RH3005 fix calls the kept-parts utilities; implementer passed `keepsLinesAboveParts: true` | First decided: `false` plus an exception. Revised on `20-spec-author.md`: keep `true` — RH3005's output equals `main` for every reachable input except a tab before a comment line above the construct's first token, where the head's tab guard newly withholds the fix; RH5308 has the same PR-introduced regression. Spec author clarified SHARED-FIX-013/RH3005-009 (4397d5e); test implementer pins both examples; implementer repairs the guard by its cause (the construct's first-token leading trivia holds no line above a part) | refuse/repair by cause, not one rule; no special case | output equals `main` | 4397d5e |
| 21 | merge repair impl | Architecture finding (22-implementer): the rule which lines above a part stay with it (first-token exclusion, MarkersLineUp) is stated twice, in `KeptParts.Mark` and the code-fix tab guard; the regression came from the copies drifting | Change the structure in this run: one shared predicate both use (findings.md: the narrow fix itself added a copy; within the components the run changes). Continue the implementer (warm, 48k). If the guard then stops withholding for the row-17 class and a test asserts withholding, report rather than change it | one statement of the rule | guard then agrees with the formatter; refused class gives `main`'s output | 3dc2731 |
| 22 | row 21 impl | Row-17 class (tab before a line above a part whose `///` markers do not line up) now gets the fix; lines laid out by the phases | Accept: follows SHARED-FIX-013 (tab clause only where lines stay) and FMT-PIPE-037; row 17 superseded. Test implementer pins it (expected value checked against `main`); no new spec example needed | spec already decides it | output equals `main`'s layout for that class | — |

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step: spec author 01 — verdict shape question (two output questions: 1 comment lines above a part, text and column, A/B/C; 2 directive lines above a member, A/B).
- Shape answers recorded (1A, 2A).
- Spec author 02: spec written (29dee76); change doc `sdd/changes/2026-12/kept-part-leading-comments.md` Draft; FMT-PIPE-037 added; two new output questions in 02 (RH5303/RH5304 comment above element; line landing left of construct's line) written into specs as A, to be asked before test implementer.
- Skeptic 03: proceed (f6ba49a); 5 amendments; no new output questions; agrees with A on both 02 questions. Existing test `FixInsertsNoBlankLineInFrontOfADocumentationCommentBetweenTwoMembers` (RH5404 tests) must be updated.
- Spec author 04: amendments written (3125ac0); change doc still Draft; VOC entries 9–11 added.
- Batch 2 answered 1A, 2A. Lead accepts the change doc.
- Change doc Accepted (7d3dc39), status note in 04.
- Test implementer 05: tests written (1589d43, handover c25f379); 81 failing before production change; new classes RH5404…LinesAboveMembersTests, RH5403…LinesAboveStatementsTests, RH5404…CodeFixCostTests (FC-046 ratio bound 20).
- Implementer 06: tests pass (fbc3782, handover 894d7e2); all projects green in Debug.
- Cleaner 07: clean, no changes (6da8766); Release build 0 warnings.
- Spec checker 08: consistent, no findings (3bdc691).
- Before auditor: main not ahead; no open output questions; build.sh green.
- Audit 1 at c8c9d3ac (base dc12bb47): findings (c34e4e1) — #1 high, #2 medium, #3 low.
- Repair round 1 of 3: spec author (10) → test implementer (11) → implementer (12) → cleaner → spec checker → auditor (repair only) → validator.
- Spec author 10: spec written (638c9a1).
- Test implementer 11: tests written (7947388, handover 9333c55); 24 rows fail on head; extra failing member → row 16.
- Spec author 12: spec written (8f968c6), condition widened by cause.
- Test implementer 13: tests written (a249e80, handover 5d377ba); 34 rows fail on head.
- Implementer 14: tests pass (943a1be, handover c568f5c); all projects green Debug.
- Cleaner 15: clean (dc439e3).
- Spec checker 16: consistent (344c841).
- Merge committed f2741da (spec author 17, test implementer 18, implementer 19); all projects green Debug.
- Spec author 20: spec written (4397d5e) — RH3005 keeps `true`; tab-guard regression for RH3005 and RH5308 found (PR-introduced).
- Test implementer 21: tests written (9c93455); 16 rows fail on head (withheld); expected values pass on main 851157a.
- Implementer 22: tests pass (f419610); architecture finding → row 21.
- Implementer 23: one predicate `LinesAboveStayWithPart` (3dc2731); all green.
- Test implementer 24: row 22 pinned (409614a, handover 44ea581).
- Cleaner 25: clean (5f54f46).
- Spec checker 26: consistent (d401518). main not ahead; build.sh green.
- Auditor 27: pass, text cleanup (0db0ba0). **Audited SHA: ff22f36b135101840b0384a60fc353fdc9eefdf1.** Finding #4 (low, comment only, RH3005 provider ~line 342).
- Cleaner 28: comment fixed (89a811c); lead re-ran verify-text-only vs ff22f36: PASS. Post-audit diff = this comment + sdd/work only.
- Next: validator (29), then publish (section 8).
