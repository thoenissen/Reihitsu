# Lead — initializer-layout-owners

- Issues: thoenissen/Reihitsu#2023 (`agent-filed`), thoenissen/Reihitsu#2025 (`agent-filed`) — both goals are proposals.
- Slug: `initializer-layout-owners`
- Branch: `claude/dazzling-knuth-27moin` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2045
- Lane: **behavior-change** (claimed bug-fix; widened, decision 9)

## Lane and reason

- #2023: two line-break rewriters (`LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`) both remove the line break between an assignment's `=` and an assigned collection initializer's `{`. The issue expects no visible change; it changes production code to give the decision one owner, plus a spec sentence naming the owner. Production paths without a change doc: bug fix.
- #2025: FMT-BREAK-022's core sequence is implemented four times in `LineBreakInitializerRewriter`; the issue asks to share the helper with the property pattern clause, parenthesized pattern, and complex element initializer, with no output change. Production paths without a change doc: bug fix.
- Shared mechanism: both are about single ownership of layout decisions inside `LineBreakInitializerRewriter` (formatter line-break phase). One run, one lane.

## Roles

Spec author (for the owner-naming clarification of #2023 and any FMT-BREAK-022 wording), skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.

## Maintainer's clarifications

None: neither issue has comments.

## Maintainer answers

1. Output question 1 (skeptic 02, shape: brace of an empty `Items = { }` and of a member-setting `Inner = { X = 1 }` initializer assigned to a member): the maintainer chose **B** — both are laid out like `Items = { 1 }`: the opening brace joins the `=` line (`Items = {` / `Inner = {`), elements and closing brace as for the joined collection initializer. Cases the answer does not name are new questions.
2. Batch 2 (answers as given: "1a 2b 3a 4a"):
   - 1 → A: a dictionary initializer `Headers = { ["a"] = "b" }` and an initializer assigned to an index `[0] = { X = 1 }` inside an object initializer are laid out like `Headers = { { "a", "b" } }`: brace joins the `=` line.
   - 2 → B: RH5111 reports an empty initializer, one that sets members, and (with 1A) a dictionary initializer and an index-target initializer whose `{` stands below the `=`; the fix joins the brace to the `=`. The rule page's Exceptions paragraph (`documentation/rules/RH5111.md`) is removed.
   - 3 → A: a brace the author wrote below the `=` is joined too.
   - 4 → A: RH5301, RH5111, RH5303, RH5304 fixes write the new layout.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 2 | Spec author | Which requirement owns the `=`/`{` gap of an assigned collection initializer (#2023) | FMT-BREAK-016 (assignment), FMT-BREAK-021 defers | FMT-BREAK-016 owns every other gap behind an assignment operator; FMT-UNSUP-020 covers that gap | Spec wording only; outputs unchanged | 89aabad |
| 3 | Skeptic | #2023: which rewriter owns both halves of the `=`/`{` join (operator's trailing end-of-line and brace's leading end-of-lines/whitespace) | `LineBreakAssignmentRewriter` owns both; `LineBreakInitializerRewriter` keeps only the fact-driven FMT-BREAK-021 placement; the dead FC-042 guard (`ContainsUnjoinableTrivia` on that gap) is removed; the FC-031 summaries/comments are rewritten | Skeptic 02, internal choice 1(a): matches FMT-BREAK-016's other gaps; the initializer rewriter has no `=` to edit at an initializer root | Same output (skeptic experiments A/B) | – |
| 4 | Skeptic | #2023 goal "a test pins `{` on the line below `=`" | Already pinned (coverage-first); goal changed to the unpinned cells: brace behind a blank line (spec example), plus the one-element, index-target, `new()`, nested, complex-element cells the skeptic lists | `squad/coverage-first.md` | Tests only | – |
| 5 | Skeptic | #2025: complex element initializer's `EnsureBraceOnOwnLine` step | Drop it (second owner of FMT-BREAK-021's decision); the construct becomes a plain helper call | Skeptic internal choice 1(a); experiment C: all formatter and RH53 tests and fixtures unchanged | Same output | – |
| 6 | Skeptic | #2025: parenthesized pattern | Share only the delimiter steps through a smaller helper the list helper also calls | Skeptic internal choice 2(b): no parameter that serves one caller | Same output | – |
| 7 | Skeptic | #2025: where the property clause's brace step runs relative to the helper | Implementer's choice; the empty multi-line clause (`o is P {⏎}`, `case P {⏎}:`) gets a test that pins today's output | Skeptic internal choice 3 | Same output, pinned by a test | – |
| 8 | Skeptic | Architecture findings (#2023 two owners of the join; #2025 two owners of the complex element brace) | Change the structure in this run | They are the issues' own purpose, within the components the run changes, no new type, well under 100 lines | Same output | – |
| 9 | Output questions | Lane after answer B (a visible output change) | Widen bug-fix → behavior-change; spec author writes a change doc with the visible output changes (answer B as decided, any further neighbours as new output questions), then a fresh skeptic against spec diff and change doc, then the remaining output questions | `lanes.md`: production with a change doc is behavior-change | – (lane) | – |
| 10 | Output questions | Continue or spawn the spec author for answer B | Spawn fresh | Its cache is cold and the follow-up is a new area (change doc, wider spec diff), not a small correction | – | – |
| 11 | Skeptic 04 | Internal choices 1–4 of 04 | Take all four: keep the assigned-collection-initializer root fact and FMT-PIPE-024 row; remove the dead "brace starts its line → member column" branch in `ObjectInitializerContributor`; leave the non-compiling `new L { 1, X = { 2 } }` out of the spec; add the dictionary initializer to FMT-BREAK-016's list if batch question 1 is answered A | Skeptic 04 recommendations; no output difference | Same output | – |
| 12 | Output batch | Spec author 03's question 2 (brace written below `=`) | Asked as a boundary check of answer B (question 3 of the batch) | The maintainer's input for B was written on one line; a case the answer does not name is a new question | – | – |
| 13 | Output batch 2 | Accept the change doc | Accepted; spec author sets `Status: Accepted` with its next follow-up | Skeptic 04 ran; answers recorded | – | – |
| 14 | Audit 1 | Finding #1 / architecture finding: the closing brace of an assigned initializer is placed by a private `PrependEndOfLine` step instead of the shared owner every other initializer uses; a `/** */` before `}` leaves its line (PR-introduced for the newly joined shapes; on `main` already for `Items = { 1 /** d */ }`) | Change the structure in this run (repair round 1): the closing brace goes through the shared owner; the collection-initializer member that fails on `main` is fixed by the same change (same code path, adjacent fix). Test implementer adds the LF/CRLF tests for the class first, then implementer; also hint 2 (summary of `IsAssignedInitializer`) to the implementer | The narrow fix would keep a second owner; no new type, no growth; the run's own purpose | Restores FMT-BREAK-001/003/021 (unchanged requirements) | – |
| 15 | Audit 1 | Hints 1 and 3 | Follow-up candidates (below) | Outside the run's mechanism; hint 1 would be an output question | – | – |
| 1 | Start | GitHub access: the session has no GitHub MCP server; only `gh api` (REST) is available | Read and write issues/PR through `gh api` | The environment provides no other path | Tooling only | – |

## Follow-up candidates

- RH5111's fix withholds itself when a comment stands anywhere inside a nested object initializer assignment; its guard looks at the whole assignment, wider than the `=`/`{` join it protects (narrowing it is an output question) — 10-auditor.md hint 1
- Uncertain, also on `main`: a comment that starts the line of an initializer's `}` keeps the brace behind it; a `/** d */` that starts the `}` line also gets a blank line above it (assigned and non-assigned initializers alike) — 10-auditor.md hint 3, 15-auditor.md hint

- (extended by 04-skeptic.md: also the misaligned dictionary initializer) No rule reports a misaligned empty or member-setting initializer assigned inside an object initializer (today and after the change) — 03-spec-author.md

## Audited SHA

(none yet)

## Open worklist / next step

- Done: spec author (01, 89aabad): #2023 spec written (FMT-BREAK-016 names itself the owner of the `=`/`{` gap, FMT-BREAK-021 defers; new example); #2025 no spec change. Lane check: confirmed. Pushed.
- Done: skeptic (02, 1de5019): both proceed; #2023 premise corrected (join split in two halves); one output question (shape) on empty/object initializer assigned to a member.
- Output question 1 answered: B. Lane widened to behavior-change.
- Done: spec author 03 (5cd6bd9): change doc `sdd/changes/2026-11/assigned-initializer-brace-joins.md` (Draft), FMT-BREAK-016/021, FMT-INDENT-023, RH5304 wording. Output questions raised: RH5111 reporting (open), brace written below `=` and index target (boundary checks). Lane check behavior-change: confirmed. Pushed.
- Done: skeptic 04 (72c6b9b): #2023 one new output question (dictionary initializer / index target); #2025 proceed. Pushed.
- Output batch 2 answered: 1A 2B 3A 4A.
- Done: spec author 05 (5dc74b1): answers carried out; change doc Accepted; RH5111-002/004, rule page Exceptions removed; no output questions.
- Done: test implementer 06 (tests ea3f814, handover 65df833): formatter 12/7774 and analyzer 14/12893 fail as expected; #2025 cells pass today.
- Done: implementer 07 (7b580b3, handover 005d284): all tests pass; src +101/-128, no new type.
- Done: cleaner 08: clean (0 formatted, 0 warnings).
- Done: spec checker 09 (2c9656a): consistent. main not ahead; build green.
- Audited SHA (audit 1): 010742e1d5e34cc0cdbcf814771965455e978483 — verdict findings (#1, high, PR-introduced; #2025 none).
- Repair round 1: test implementer 11 done (d597c41; 6 formatter tests + 1 RH5301 test fail as the finding says). Implementer 12 done (04c77e2; all tests pass). Cleaner 13 clean (0edf051). Spec checker 14 consistent (8f4fa6e). Auditor 15: pass (233bee2).
- Audited SHA (final): 3f5f084285850445a55ce5ede69a2346e7d64742
- Validator 16: pass (0b746d4).
- Next: issue manager 17 running; then, issue manager, note, delete sdd/work, trigger, PR, cleaner 13, spec checker 14, auditor 15 (repair only), validator.
- (old) spec author 05 was (change doc Decisions + spec/rule page/RH5111 spec per answers, Status Accepted), then test implementer.
