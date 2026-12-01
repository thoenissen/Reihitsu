# Lead — type-semicolon-removal

- Issue: thoenissen/Reihitsu#1960 — `agent-filed` (goals are proposals). Milestone 1.7.0.
- Slug: `type-semicolon-removal`
- Branch: `claude/gracious-cerf-xbupo7` (session-designated). Draft PR: thoenissen/Reihitsu#2056.
- Base at claim: `origin/main` e660290.
- Lane: **behavior change** — the issue asks for a changed formatter output (a semicolon behind a type's closing brace), which needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Issue summary and clarifications

The issue body asks how the formatter lays out a `;` that stands behind a type declaration's closing brace: today the formatter indents it one level when it is on its own line, and with a comment/directive/disabled text between `}` and `;` it also inserts a blank line and indents comment and `;`. Its body offers output questions (1: join `};` vs. own line unindented; 2: comment case keeps type column vs. `main`).

Issue comment 7202306285 (under the maintainer account, **carries the agent footer** — by `sdd/policy.md`, *Issue intake*, it is agent text, a proposal, not a binding maintainer clarification). It states as decided:
1. The semicolon behind a type's closing brace is **removed** (an "option C"), whether on the brace's line (`};`) or on a line of its own; a new structural transform in the spirit of FMT-STRUCT-019/-020 and FMT-STRUCT-017. A comment behind the semicolon on its line stays behind the closing brace. No analyzer rule follows it (P11).
2. A comment, directive, or disabled text between `}` and `;` keeps the semicolon (the cheap guard of FMT-STRUCT-018); comment and semicolon are no longer indented; the blank line in front of the comment stays (FMT-BLANK-011).
It also notes #1959 (RH5404) is related but separate.

Lead's handling: the spec author drafts on the comment's proposal; since the comment is agent text, every visible output change goes to the maintainer in the output-question batch before the test implementer for confirmation.

## Maintainer answers

Batch 1 (questions 1–8, see worklist for numbering), answers summarized:
1. A — remove the `;` behind the closing brace (own line and `};`), incl. empty types kept braced, nested types, RH5110/RH5404 results.
2. A — extension blocks and block-scoped namespaces included.
3. A for this change (no blank line inserted between types); the maintainer says types should really be separated by a blank line — file a follow-up for inserting a blank line between types (lead decided: follow-up, per maintainer's "you decide").
4. Same as 3 (A; blank line between types is the follow-up).
5. B — `} // c⏎;` and `} /* note */;`: remove the `;`, comment stays.
6. Remove the `;`, keep the blank line before the comment.
7. A (brace column) but asks whether the `;` can be removed too.
8. Asks whether the `;` can be removed here too (i.e., no declaration needed).
Reading: maintainer states a new rule — the `;` is always removed, whatever trivia stands between brace and `;`. Per asking-the-maintainer *A new rule is confirmed*, sent a confirmation question with concrete inputs (incl. empty-type cases that change FMT-STRUCT-018).

Batch 2 (confirmation), answers:
9. A — the `;` behind a type's/enum's/extension block's/namespace's closing brace is ALWAYS removed, whatever stands between brace and `;` (comment, directive, disabled text). Confirmed on shown outputs: `}⏎// c⏎;` → `}⏎⏎// c`; `}⏎#if X⏎#endif⏎;` → `}⏎#if X⏎#endif`; `}⏎    /* c */ ;` (in namespace) → `}⏎⏎    /* c */`; and `}⏎#if !X⏎;⏎#endif` → `}⏎#if !X⏎#endif` (the empty group stays; disabled text is never touched; directives keep their lines and order). Maintainer asked whether the directive case is dangerous; lead explained it is semantically safe in every configuration, maintainer then chose 9A.
10. A — an empty type with trivia between `}` and `;` loses the `;` and then is converted like the same code without `;`: `class C⏎{⏎}⏎// c⏎;` → `class C;⏎⏎// c`; `class C⏎{⏎} // c⏎;` → `class C; // c`. The output equals main's output for the same code without the `;`. This changes FMT-STRUCT-018's keep-the-`;` clause.
11. A — `} /** c */;⏎class D` → `}⏎⏎/** c */⏎class D` (the doc comment then documents D; same as main's output without the `;`). No exception for documentation comments.
12. B — an own-line block comment (`/* */`, `/** */`, multi-line) in front of the `;` with code or a comment behind the `;`: output equals the same code without the `;` (`}⏎⏎/* g */⏎class E`), the comment keeps its own line as `//` does. Applies also to an empty type in front and inside a namespace.
Consequences: no kept case remains → the draft's FMT-STRUCT-032 (guard) and FMT-INDENT-039 (column of kept `;`) are dropped; question 8 (declare unsupported) is moot (nothing to declare). Questions 6/7 resolved by 9A.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | One owner for the brace–semicolon gap check (FMT-STRUCT-018/-032) | Moot after answer 9A/10A: no gap guard remains for the `;`. Whether FMT-STRUCT-018's remaining clauses still need it is the spec author's/implementer's to show | — | internal | — |
| 3 | answers | Blank line between types (Q3/Q4) | Not in this run; follow-up issue | maintainer said 'you decide', A now + follow-up | maintainer chose A | — |
| 4 | answers | Spec author follow-up: continue or fresh | Fresh | prior agent ~159k tokens, cache cold | process | — |
| 5 | implementer | D1: CRLF rows of one-line inputs (no line break in input) expect CRLF output | Test is wrong: test implementer gives the input a line break or drops the CRLF row | the asserted line ending is not decided by the input; internal test construction | no output changes; formatter falls back to Environment.NewLine as on main | (test impl.) |
| 6 | implementer | D2: tests with two diagnostics fail the single-fix check of VerifyCodeFixWithEndOfLine | Test is wrong in shape: test implementer restructures (one diagnostic per document for that check, Fix All scenario elsewhere) | harness constraint, outputs unchanged | expected outputs unchanged | (test impl.) |
| 7 | implementer | D3 / architecture finding: node-level format of a target whose own `;` behind its closing brace has a comment, directive or disabled text between brace and `;` loses whole-document blank-line decision (trivia moves into the gap behind the target) | Refuse the class by its cause: every code fix whose formatted target is such a declaration with a comment, directive or disabled text between its own closing brace and its own `;` is withheld (rare input class: the gap holds trivia people seldom write). Replace production growth that only serves this class (the `WriteBackTrailingTrivia` special case and any node-level-only branch) by the refusal. Whole-document formatting unchanged. | findings.md: rare class → refuse first; FC-028 class; avoids modelling BlankLinePhase at node level | withholding a fix for a rare input class puts nothing in question (maintainer.md); PR names the class in Review notes | (impl.) |
| 8 | implementer | Escalation 10 for the same shape | Not asked: whole-document formatting handles the shape without a special case after decision 7, so declaring it deletes nothing (policy: a shape that deletes nothing is not declared); maintainer's answer 8/9 also chose plain removal | — | — | — |
| 9 | spec author 06 | New IDs vs extending; class = every comment/directive/disabled text in the gap; no shared requirement; node-level test for undecided case | Accept all; drop the node-level test `OwnLineCommentBetween...` (no caller reaches it) | refuse by cause; supported inputs | rare class withheld | (test impl.) |
| 10 | implementer 08 | Shared public Core helper `HasMeaningfulTriviaInFrontOfSemicolon` (3 users) | Accept | one owner of the gap check (FC-015) | internal | 8c39fd9 |
| 11 | implementer 08 | Direct FormatNode call on a withheld-class target drops gap trivia | Accept, no guard | no repository caller reaches it (Supported inputs) | unreachable | 8c39fd9 |
| 12 | auditor 11 | Arch: transform decides the final line break owned by cleanup | Change structure in run: transform no longer decides it (cleanup phase owns it); route to spec/test/impl as repair | narrow fix would keep a second owner; within changed component | FMT-CLEAN-005/-007 unchanged requirements decide the output | (repair 1) |
| 13 | auditor 11 | Arch: two owners of 'declaration's own `;` behind its closing brace' | One Core owner used by the transform and the RH5110/RH5404 refusals | FC-015; owners already disagree (#2) | restores RH5110 fix as on main for brace-less decls; RH5110-005 already states the brace condition | (repair 1) |
| 14 | spec author 12 | Line-ending rule by cause; disabled text out of that bullet; refer to FMT-CLEAN-005/-007; no spec change for #2 | Accept | refuse/state by cause; no restatement | outputs follow unchanged FMT-CLEAN and answers 3/4/9 | 0e20de9 |
| 2 | skeptic | PR citing FMT-BREAK-009 | Do not cite it | the change does not apply it | PR text only | — |

## Follow-up candidates

- New rule reporting the `;` behind a type/enum/extension/namespace closing brace — maintainer confirmed removal (answer 1A), so file it. Source: `02-skeptic.md`.
- Formatter: insert a blank line between two adjacent type declarations (maintainer's answer to questions 3/4). Source: maintainer answer, batch 1.
- Empty-type code fixes RH5412–RH5416, RH5418 are still withheld when trivia lies between brace and `;`, while the formatter now converts those types; letting the fix follow (e.g. `class A; // note`) is a visible change. Source: `03-spec-author.md`.
- #1959 expected output `};` becomes `}` — existing issue, no new issue (issue manager may comment/extend). Source: `01-spec-author.md`, `02-skeptic.md`.

## Worklist / next step

- Claim pushed; PR #2056 draft; prepare.sh OK.
- Spec author done (c108330, `01-spec-author.md`): FMT-STRUCT-031/-032 new, FMT-STRUCT-018 changed, FMT-INDENT-039 new; change doc `sdd/changes/2026-12/type-semicolon-removal.md` (Draft). Lane check confirmed behavior-change. Output questions Q1–Q4 in the handover + confirm proposal. No follow-up candidates (RH5404 gap is #1959).
- Skeptic done (e37d7ee, `02-skeptic.md`): premise reproduced, callers CLI/RH5110/RH5404; change doc misses RH5404-on-enum and RH5110-kept-case outputs (route to spec author with the answers); new questions S1–S3; escalation 10 recommended not to declare.
- Output-question batch sent to maintainer (questions 1–8: 1=S1 remove/join/unindent, 2=Q1 ext blocks+namespaces, 3=Q2 blank line between types, 4=Q3 blank line before own-line `;`, 5=Q4 trailing brace comment, 6=S2 blank line above comment, 7=S3 `/* c */ ;`, 8=esc.10 declare unsupported). WAITING for answers.
- Spec author round 2 done (95640f5, `03-spec-author.md`): FMT-STRUCT-031 rewritten, -032/INDENT-039 retired, FMT-STRUCT-018/-017, SHARED-EMPTY-005 adjusted; change doc Accepted. Lane check confirmed. Raised D1 (doc comment `} /** c */;⏎class D` → `}⏎⏎/** c */⏎class D`, documents D; verified main does the same without `;`). D1 asked as question 11 → answered A.
- OPEN: record answer 11 in the change doc's `Decisions` (spec author; bundle with the spec checker's worklist).
- Test implementer done (adbfd4c, `04-test-implementer.md`): formatter 56 fail / analyzer 17 fail as intended, architecture green. Note: DocumentationMode.None gives `} /** c */⏎class D` (pre-existing difference, same as main without `;`).
- Implementer done (97a070f, `05-implementer.md`): verdict test disputed, D1–D3 + architecture finding (node-level target's own `;` trivia moves into the gap behind the target).
- Decisions 5–8 below. Repair worklist (architecture finding, not a repair round): spec author (06) → test implementer (07) → implementer (08).
- Spec author 06 done (bfc23dd): RH5110-005, RH5404-004 (withhold), FMT-STRUCT-031 'Inside the formatted node' condition, answer 11 in change doc. Internal choices accepted (row 9). Test implementer 07 done (61c0700): D1/D2 fixed, RH5110-005/RH5404-004 tests (18 fail: fix still offered), node-level tests for undecided case dropped. Implementer 08 done (8c39fd9): refusal in RH5110/RH5404 via shared Core check; node-level special cases deleted; all projects green. Cleaner 09 clean (7da4681). Spec checker 10 consistent (2808014). Merged origin/main (6c62eb8, no conflicts); build green. Auditor 11 (8ff37a1) on head 5f24d1a, base 6c62eb8: findings #1 high (EOF directive line break, FMT-CLEAN-005/-007), #2 medium (Core predicate lacks closing-brace condition → RH5110 withheld for brace-less decls), #3 medium (FMT-STRUCT-031 'what goes with it' wording; missing tests). Two architecture findings (rows 12, 13).
- Spec author 12 done (0e20de9): FMT-STRUCT-031 line-ending and end-of-file bullets; internal choices accepted (row 14). Test implementer 13 spawned.
- Test implementer 13 done (99d459c): failing tests for #1, #2, #3 + new PR-introduced FMT-PIPE-021 round-trip failure (whitespace behind `;` after `// c` joins the comment). Implementer 14 done (799a1ec, f68a3c9): all green. Cleaner 15 clean (76ce96b). Spec checker 16 consistent (f6e0b36). main up to date; build green. Auditor 17 (6a4167b) on d40b0e2: #1–#3 closed; new #4 high undecided output (own-line `/* g */` before `;` with code behind it joins code onto the comment line). Asked as question 12 → B.
- Spec author 18 done (0f3372a). Test implementer 19 done (fc5e844): 13 failing #4 tests. Implementer 20 done (6c7f351): all green. Cleaner 21 clean (a05807a). Spec checker 22 consistent (6e85592). Merged origin/main 708a104 (only ledger overlap, auto-merged); build green, architecture 282/282. Auditor 23 PASS (fc938a3). AUDITED SHA: 713289a930b6b8431b7e5c7d70043c7715fdddb7. Validator 24 spawned. Issue manager 25 done (39a9f07): created #2064 (new rule), #2065 (blank line between types), #2066 (empty-type fixes follow); commented on #1959.
- REPAIR ROUND 2 worklist (finding #4, same requirement): spec author 18 → test implementer 19 → implementer 20 → cleaner → spec checker → auditor (repair only) → validator.
- REPAIR ROUND 1 worklist: spec author 12 (#1 wording, #3 wording) → test implementer 13 (#1 values, #2 RH5110+Core tests, #3 tests) → implementer 14 (#1, #2 single owner) → cleaner → spec checker → auditor (repair only) → validator.
- (old) Answers complete. Next: fresh spec author (prior agent large/cold) to rewrite spec + change doc on the answers, add skeptic's change-doc gaps (RH5404 on enum; RH5110 kept-case now removal), set Status Accepted. Then test implementer.
