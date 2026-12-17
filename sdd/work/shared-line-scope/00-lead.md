# Lead — shared-line-scope

- Issues: thoenissen/Reihitsu#1773, thoenissen/Reihitsu#1443 (both `agent-filed`: their goals are proposals)
- Slug: `shared-line-scope`
- Branch: `claude/blissful-lovelace-jw6cbr` (session-designated); draft PR thoenissen/Reihitsu#2317
- Base: `origin/main` e9b2395
- Lane: behavior-change

## Issues and intake check

### thoenissen/Reihitsu#1773 — SHARED-FIX-007 shared line for gap-only fixes

Asks which reading of SHARED-FIX-007 (*Shared line*) holds for a fix that only changes a gap or token inside a member (RH6023, RH6024, RH5111 field declarator/enum member, RH5113, ...): keep the shared line (A, issue's recommendation) or separate the changed member (B). Done when: the answer is written into SHARED-FIX-007 naming which fixes it applies to, and each affected fix has a test for a member sharing its line, LF and CRLF. Carries an output question.

Intake (`scripts/apply-fix.sh`, main e9b2395):
- RH6024 on `int _a = 1+2; int _b;` → `int _a = 1 + 2; int _b;` (shared line kept), LF and CRLF.
- RH5111 on `private int _a; private int _b =⏎        1;` → `private int _a; private int _b = 1;` (shared line kept).
Result: the requirement text does not decide it yet (goal does not hold); the run goes on.

### thoenissen/Reihitsu#1443 — RH5417 fix moves the type's `}` off the edited line

Asks that when the RH5417 fix edits a line the containing type's closing brace shares, that brace goes to its own line at the type's column; SHARED-FIX-007's shared-line bullet extended to a closing brace (change doc); RH5417 spec states the case.

Intake (`scripts/apply-fix.sh RH5417`, main e9b2395): `    void M() { } }` → `    void M()⏎    {⏎    } }`, LF and CRLF. Goal does not hold; the run goes on.

## Lane

behavior-change for both: each asks for changed behavior of SHARED-FIX-007 (*Shared line*) with a change doc. Shared mechanism: the shared-line condition of SHARED-FIX-007, which decides what a fix does with code sharing the edited member's line. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if candidates are marked `issue`. None skipped.

## Maintainer clarifications

None (no comments on either issue).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author (01) | Shape question 1 (01-spec-author.md): which fixes the shared-line rule of SHARED-FIX-007 applies to | Option **A**: only fixes that lay out the whole member separate (the complete list of `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` callers in 01); spacing fixes (RH6023, RH6024), renames/token rewrites (RH4106), and RH5111 on a field declarator or an enum member, and every other fix not on the list, keep the shared line | Role's recommendation; follows the recorded round-9 item 10 decision (thoenissen/Reihitsu#1363 Q2, tracked in thoenissen/Reihitsu#1394) and SHARED-FIX-006 | Rare shape: no corpus hit (src/, Scruffy), no damage (01); A also changes no output on main | — |
| 2 | spec author (01) | thoenissen/Reihitsu#1443: closing brace of the list that holds the changed member, sharing the edited line | The brace goes to its own line exactly where a member behind it would, under every SHARED-FIX-007 (*Shared line*) condition, only for the fixes decision 1 puts under the rule; applies to the `}` of a type, a namespace, or an extension block; not where the chain starts on a line that does not begin with a member; comment in the gap as *A comment in the gap* | Recorded round-9 item 11 decision (thoenissen/Reihitsu#1363 Q3, option a, recorded on thoenissen/Reihitsu#1393); spec author's reading of its pattern | Rare shape: no corpus hit, no damage (01); also the pattern of item 11 | — |
| 3 | spec author (01) | Rare shapes: several `}` in a row behind the member; `} int _x; }` behind a nested type; the brace's column | As recommended in 01: each `}` to its own line as formatting the document gives; move only the nested type's own `}` case as 01 recommends; column = whitespace at the start of the line where the list's opening brace stands | Role's recommendation | Rare shapes: no corpus hit, no damage | — |
| 4 | spec author (01) | One change doc or two | One change doc for both issues (shared cause); #1773's part is a clarification, the change doc lists #1443's visible change | Shared cause (several-issues.md) | Internal | — |
| 5 | skeptic (03) | *A fix that lays out the member* does not decide RH5105/RH5106/RH5107/RH5109/RH7105 by its cause | Make the list of fixes that separate normative and complete in SHARED-FIX-007; keep the cause in the `Why` only | Skeptic recommendation; a cause that misclassifies fixes would contradict row 1 and main | No output changes (main already keeps the line for those fixes) | — |
| 6 | skeptic (03) | Q1: column of the moved closing brace (revisits row 3's column part) | Option **A**: the whitespace at the start of the line where the brace's owner (type, extension block, namespace) starts | Matches RH5404's fix and `format.sh` for a wrapped K&R header; no RH5204 report; what thoroughly matches the issue ("at the type's column") | Rare shape: no corpus hit, no damage (03) | — |
| 7 | skeptic (03) | Q2: brace on a line the fix does not edit (RH5110 `where` case inside a namespace) | Keep the draft (brace moves as a member on that line would); show the case in the change doc and PR `Review notes` | Skeptic recommendation; consistent with today's member separation on the same line | Rare shape: no corpus hit, no damage (03) | — |
| 8 | skeptic (03) | Multi-line-comment gap; change doc examples | State that the brace stays across a gap whose only line break is inside a multi-line comment (today's output); add RH5113 and RH5110 examples to the change doc; correct column wording in `Why` and change doc | Skeptic recommendations | Today's output / rare shapes | — |
| 9 | skeptic (03) | #1773 Done-when: a test per affected fix | One test per mechanism on the keep side, not one per fix, under LF and CRLF | Coverage-first; same mechanism per group | Internal (tests) | — |
| 10 | implementer (06) | Existing test `VerifyContainingClosingBraceThatStaysBehindABlockCommentOnItsLineKeepsTheFix` (SHARED-EMPTY-006/-009, RH5412): `    } /* note */; }` → `    class A; /* note */ }` conflicts with SHARED-FIX-007 (*The closing brace of the list*), which moves the namespace `}` | SHARED-FIX-007 wins: the empty-type fixes (RH5412–RH5416, RH5418) separate the containing brace that still shares the line after the conversion, as for every listed fix; SHARED-EMPTY-006 (*Behind the semicolon*) and the `Why` of SHARED-EMPTY-009 are amended to defer to SHARED-FIX-007; SHARED-EMPTY-009's withholding (brace put at the start of a line by the removal) stays unchanged; the change doc lists the case; the test's expected output is updated to `    class A; /* note */⏎}`. No guard | One rule for every listed fix; a guard would add a special case (sdd/policy.md, *Special cases do not grow the source*); SHARED-EMPTY-009's reason ("the fix would have to lay out the containing declaration") no longer holds once SHARED-FIX-007 states the brace's column | Rare shape (a brace on the line of a converted empty type behind a comment; no corpus hit) — lead decides; list in PR Review notes | — |
| 11 | auditor (14) | Finding #1 + architecture finding: brace column copies the whitespace of the owner's start line, wrong where that line does not begin with a member (sibling's wrapped initializer/body statement, verbatim string tail, comment tail, one-line header of the enclosing type/namespace) | Refuse the class by its cause (findings.md, *Refuse the class first*): a closing brace — and the braces outward from it — moves only where the line on which its owner (type, extension block, namespace) starts begins with a member of the list that holds the owner, by the condition *The line begins with a member* applied to the owner (the owner itself or a member in front of it in the same list starts the line); otherwise the brace stays where it stands, as on main. Spec sentence, its `Why`, and the change doc amended; tests for one failing cell per cause kind and the holding neighbours. Not a repair round. Column/chain duplication (`TryGetMemberColumn` vs brace whitespace) not restructured | Rare class in code-fix code; refusing is the cheap check the member rule already has; no damage, all results compile | Rare shape; refusal keeps main's output for the refused class | — |
| 12 | spec author (15) | Reading of row 11: `    } class D` and an indented comment tail; order of the outward check | The owner's start line is checked as it stands: a line beginning with a sibling's `}` or a comment tail does not begin with a member, so the brace stays (auditor had listed `} class D` as holding); outward, each brace is checked against its own owner's line and the first refused brace ends the move, inner moved braces keep their lines | Refuse by the cause with the existing cheap check; following the chain back would be the second column rule row 11 excludes | Rare shape; refused cells keep main's output | 72bb318 |
| 13 | auditor (20) | Finding #2 (repeats #1's class → architecture finding): the row-11/12 refusal reads the owner's line as it stands, so the brace's outcome depends on the order of single fixes on a chain (RH5417 `void K(⏎ int a) { } class D … } }`, also RH3202, RH5113); Finding #3: stale XML summary of `FormatMemberOnLinesOfItsOwnAsync` | Auditor's option 1, replacing rows 11–12's gate and column: each closing brace is decided by the existing chain rule applied to its owner (`TryGetMemberColumn` — SHARED-FIX-007 *The line begins with a member*, following the chain back): it moves only where the owner's chain starts on a line that begins with a member, and takes that line's whitespace; otherwise it stays, and the braces outward from it stay with it. The owner-line whitespace rule is deleted (one column rule). Brace after a sibling's `}`, continuation, verbatim/body-statement lines now move (in the member column); a one-line enclosing header, a comment tail, and code in front of a namespace stay. Tests from 16 whose expected values change are updated; add a two-diagnostics-of-one-rule order test on the chain shape. Fix finding #3's summary. Not a repair round | Refusing the class by its cause with the existing cheap check gives one result in every order (SHARED-FIX-002 `Why`) and removes the second column rule (architecture finding of 14); the chain rule already decides members the same way | Rare shapes (no corpus hit, no damage); partly reverses row 12 | — |

## Follow-up candidates

- 03-skeptic: this run states round-9 item 10 (SHARED-FIX-007 applies only to fixes that lay out the member), tracked in thoenissen/Reihitsu#1394; extend #1394 with a note that item 10 is delivered and only item 12 remains. PR links `Refs #1394`. Marked `issue` (extend existing; the maintainer asked for #1394's items).

## Worklist / next step

- Spec author 01: shape question; decided as rows 1-3 (no maintainer stop: all rare shapes).
- Spec author 02: draft written (d534681). Skeptic 03 (b7f3ef7): rows 5-9.
- Spec author 04: amendments done (fff3094). Lead accepts the change doc `sdd/changes/2026-12/shared-line-scope.md`; every visible output change it lists is a rare shape decided under rows 1-3, 6-8, so no output-question stop before tests. Status: Accepted to be set by the spec author in a status-only pass before the spec checker.
- Test implementer 05: tests written (e1ff76d); #1443 tests fail on 0d7d76c (62 cases), keep side passes.
- Implementer 06 (5e04e7f): change in BlankLineCodeFixUtilities.cs; 89/89 handed tests pass; one existing RH5412 test disputed → row 10.
- Spec author 07 (b0bb685): SHARED-EMPTY-006/-009 amended, change doc Accepted. Test implementer 08 (9f0f029): row-10 test updated; re-search found nothing else; full analyzer 16581/16581.
- Cleaner 09 (e78e9a3): clean; Release 0 warnings; focused RH5417|RH5412 421/421 (result reported in hand-back, missing from the file).
- Spec checker 10 (dbe62c5): one finding (check 8): SHARED-EMPTY-006 example lacks a tagged test → repair round 1 (same requirement), owner test implementer.
- Repair round 1 done: 11 tag (4a92499), 12 cleaner clean (3f0266b), 13 spec checker consistent (2ec0336). main not moved; Release build green.
- Auditor 14 (c6f0aa9) on ede52ff: #1773 pass; #1443 finding #1 → row 11 (architecture refusal, no repair round used).
- Spec author 15 (72bb318), test implementer 16 (b5fb2c4): 12 refusal tests fail on head (24 cases), 2 moving pass.
- Implementer 17 (92f82694): refusal done; analyzer 16609/16609.
- Cleaner 18 clean (d5e8cabb); spec checker 19 consistent (f4cfcf20).
- Auditor 20 (634294a4): #1773 pass; #1443 finding #2 (order dependence, repeats #1) + #3 (comment) → row 13.
- Spec author 21 (3beeb85b), test implementer 22 (c6a7bd20): 16 cases fail on head.
- Implementer 23 (6d52f34f): row 13 + finding #3 done; analyzer 16615/16615.
- Cleaner 24 clean (06512f89); spec checker 25 consistent (d71b1521).
- Auditor 26 (00570d7c) on 834d38b2: pass both. Audited SHA: 834d38b2 (tree after 00570d7c identical except sdd/work).
- Validator 27 (cf933169) on bd53e539: pass (analyzer 16615, formatter 9603, core 1007, cli 495+1 skipped, arch 302, tooling 365, playground 175; line-count 18/18).
- Next: issue manager 28 (extend #1394), note, delete sdd/work, trigger, PR. PR Review notes: rare-shape rows 1-3, 6-8, 10, 13 as Before/After.

