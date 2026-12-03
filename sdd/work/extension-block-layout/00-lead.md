# Lead — extension-block-layout

- Issues (prompt order): thoenissen/Reihitsu#1785 (`agent-filed`), thoenissen/Reihitsu#1636 (`agent-filed`). Goals of both are proposals.
- Slug: `extension-block-layout`
- Branch: `claude/sharp-ptolemy-emr8ah` (session-designated); draft PR thoenissen/Reihitsu#2067
- Base at claim: `2cd52bd` (origin/main)
- Lane: **behavior-change**
  - #1785: asks that an extension block's braces and members start their own lines (FMT-BREAK-002) — a requested change of visible formatter output; needs a change doc.
  - #1636: asks that an extension block's `where` clause starts its own line (FMT-BREAK-023) and that RH5110 reports and fixes it — requested change of formatter and analyzer output; needs a change doc.
  - Shared mechanism: which declaration kinds the formatter's line-break rewriters (and RH5110) treat as type-like owners of braces and constraint clauses; extension blocks are missing. Both issues are each other's companion (#1636's comment, #1785's body).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Maintainer clarifications

None. All comments on both issues carry the agent footer and are proposals. Summary of the agent comment on #1785: an observed `main` output where the extension block's braces stay where written while its members are laid out; the comment states that the type-kind lists differ across at least six places matching their own specs, and that a single derived kind set is not achievable because of typed `Visit<X>Declaration` overrides and type patterns.

## Maintainer answers

- Batch 1 (before test implementer), questions = change doc visible output changes 1–6: maintainer chose **A for all** — 1A braces of an extension block start their own lines; 2A each `where` of an extension block starts its own line, one level deeper; 3A an empty extension block keeps braces, on two lines (no semicolon form); 4A RH5110 reports and fixes extension-block constraint clauses; 5A RH5404 fix is offered for extension blocks (rule-page exception removed); 6A RH5404 fix on an enclosing type lays out the extension blocks inside it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub access for roles | No `mcp__github__*` tools exist in this session; roles read issues with `gh api` REST (read-only) | Session environment offers only `gh api` | Tooling only | – |
| 2 | Spec author | #1785 goal "the kind set has one owner" | Dropped | Internal structure; the issue's own agent comment states a single set is not achievable; PR states the difference | Structure is internal | 33f0232 |
| 3 | Spec author | One change doc for both issues | Accepted | One cause (extension block missing from the type-like owner lists) | Change-doc layout is internal | 33f0232 |
| 4 | Spec author | Agent-footer comments on #1373/#1221 citing #912 answers | Not treated as maintainer answers; changes 1, 5, 6 are asked as output questions | `sdd/policy.md`, *Issue intake* | – | – |
| 5 | Spec author | Extension block named per requirement rather than declared a "type" globally | Accepted | Narrower spec wording | Spec wording is internal | 33f0232 |
| 6 | Spec author | thoenissen/Reihitsu#1446 (formatter half met) | Not added to the run; mentioned under the PR's Review notes as partly addressed | Prompt did not name it | – | – |
| 7 | Skeptic | Architecture finding: separate lists of type-layout kinds drifted (IsBracedTypeDeclaration, GetConstraintClauseAdapter, RH5110 registrations) | Fix narrowly within the run's components; no structural follow-up | #1788 already chose the remedy (`TypeDeclarationKindsTests` pins the kind set); RH5110 must keep an explicit list until #1844 is answered | Structure is internal; no output differs between narrow and structural | – |
| 8 | Skeptic | #1636 goal "derive the owner set once" | Dropped, like row 2 | Same reasons as row 7 | Structure is internal | – |
| 9 | Test implementer | RH5404 on `extension(...) { ... };` (block followed by `;`) is not reported, while RH5404-001 says MUST and RH5404-004 omits the extension block | Adjacent fix: RH5404-004 names the extension block (spec follows today's code), plus one not-reported test | Rare input, spec-only alignment with existing behavior, a few lines, same spec the run changes | The analyzer's output is unchanged; spec now states it | – |
| 10 | Implementer | CRLF row of `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` expects CRLF from a source with no line break | Test is wrong; route to test implementer | Unchanged FMT-PIPE-007 decides the line ending (falls back to `Environment.NewLine`) | An unchanged requirement decides the output | – |
| 11 | Auditor 13 | Finding 1 (RH5110 column vs FMT-INDENT-017 when a comment stands in front of the declaration's first token on its line; no-progress fix) | Repair round 2: refuse the class by its cause for every owner RH5110 registers (RH5110 does not report a constraint clause whose declaration has a comment in front of its first token on that line), not for the extension block alone; spec author states it in RH5110 spec, tests both sides, implementer builds it | Rare input class (comment in front of a declaration's first token); refusal by cause avoids a second policy (FC-015); the defect is a convergence break the run would introduce for extension blocks. Escalation 10 not raised: declaring the shape would delete no special case | Not reporting for a rare input class puts nothing in question (`maintainer.md`); PR names the class under Review notes | – |
| 12 | Auditor 19 | Finding 2 repeats finding 1's class (RH5110 anchors the `where` column at the first token, the formatter at the line start) — architecture finding | Refuse the whole class by its cause, not the cells: RH5110 does not report when the declaration's first token does not start its line and what stands in front of it on that line is something the formatter keeps there (comment in its leading trivia, the tail of a multi-line comment owned by the previous token, a label). A token the formatter breaks away (SHARED-FIX-007, `private int _a; public void M<T>()`) stays reported. Routed like a repair (spec author → test implementer → implementer → cleaner → spec checker → auditor); does not use up a repair round. No escalation 10: declaring a shape would delete no special case | `findings.md`, *A repeated class is an architecture signal*; the class is rare (labels on generic local functions, multi-line comments ending on a declaration's line) | Not reporting for a rare input class puts nothing in question; PR names the class under Review notes | – |
| 13 | Auditor 19 | Finding 3 (stale remark in `MemberLineStartRewriter.EnsureMembersStartOnSeparateLines`) | Routed to the cleaner in the same round | Comment only, PR-introduced | Comment only | – |
| 14 | Auditor 19 | `MemberLineStartRewriter` leaves a member behind a multi-line comment's `*/` on that line (SHARED-COMMENT-012, FMT-BREAK-007), structural cause: own gap test instead of the shared line-start check | Follow-up candidate, naming the structural cause | Pre-existing on main, unrelated to the run's mechanism | – | – |
| 15 | Spec author 20 | Restate RH5110-006 in place vs retire and add a new ID | Restate in place | The ID came in with this run and never shipped | Spec ID handling is internal | bab79e8 |
| 16 | Test implementer 21 | RH5110 fix leaves `private int _a; /* c */ internal void Method<T>() where T : class` (and the extension-block variant) on the shared line, against SHARED-FIX-007 | Widen the refusal by its cause instead of repairing the layout: RH5110-006 refuses whenever comment text (whichever token owns it) or the declaration's own label is what stands directly in front of the first token on its line; a first token directly behind another token (`int _a; void P<U>()`, `{ class`, `case 1: void F`) stays reported and fixed. Routed spec author 22 → test implementer 23 → implementer 24 → cleaner → spec checker → auditor | Rare input class (comment between two declarations on one line); `lead.md`: a finding on a rare input class widens the refusal, never more reasoning | Not reporting for a rare input class puts nothing in question | – |
| 17 | Spec author 22 | RH5110 fix keeps a declaration behind `{` or a `case` label on its line (no comment) and lays out from its first token; document formatting then moves it (no cycle: neither result is reported) | Dropped, not a follow-up; reported side keeps today's fix | Rare input class: a member on its type's brace line already violates other Reihitsu layout rules (RH5404, brace placement), and `case 1: void F<T>()` is a rare shape; the fix converges | Nothing visible changes from main for method/case; extension block follows the same path | – |
| 18 | Implementer 24 | `VerifyFormattedClassBehindTheLastLineOfAMultiLineCommentIsNotReported` expects an empty class kept braced | Test is wrong; route to test implementer 25 to keep the test's purpose with an input FMT-STRUCT-017 does not rewrite | Unchanged FMT-STRUCT-017 decides the output | An unchanged requirement decides the output | – |
| 19 | Auditor 28 | Finding 4: RH5110-006 claims SHARED-FIX-007 for every token in front other than the own label; the fix keeps the declaration on its line behind a statement, a using directive, a file-scoped namespace header, `{`, `case`/`default` | Repair round 3 (text): spec author restates the bullet so SHARED-FIX-007 is claimed only where the token in front ends a member, and records the in-place fix result for the other tokens as a decision. Decision 17 extends to the whole class: kept as today, dropped as a follow-up | Rare input class (a declaration sharing its line with a non-member token violates other layout rules); fix converges, no loop; method/statement cells unchanged from main | Nothing visible changes; spec now states existing behavior | – |
| 20 | Auditor 28 | Finding 5: `TryGetCommentDecision` summary does not name the `EndsLine` exclusion | Repair round 3: cleaner fixes the summary, text-only proof | Comment only | Comment only | – |
| 21 | Spec author 29 | SHARED-FIX-007 claim also needs "the line begins with a member of the same list" | Accepted; no new tests (no example added; the decision records existing behavior) | Without it the claim is false again (`class O { private int _a; void M<T>()`, top-level `var x = 1; int F<T>()`) | Spec wording of existing behavior | b234529 |
| 22 | Auditor 32 | Finding 6 repeats 4: RH5110-006 restates the shared-line split rule (owned by `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`, stated in RH3202-002 / RH5417-003) as token lists, which drift — architecture finding | Remove the restatement: RH5110-006 states only RH5110's own condition and, for the fix result on the reported side, references the requirement(s) that already state the split, with no token lists; change doc's Decisions paragraph and the *Why* follow. Routed spec author 33 → spec checker 34 → auditor 35; text only; not a repair round | One statement of a rule (`findings.md`, *Architecture findings*); a reference cannot drift | Spec text only; no compiled change | – |
| 23 | Spec author 33 | Keep the RH5110-specific sentence that applies the cited rule to any member list and counts a top-level statement as a member of the file's list | Kept | It names a list, not token kinds, and without it the citation leaves the top-level cells unstated | Spec text | d10c3eb |
| 24 | Auditor 35 | Hint: change doc's list of tokens in front ("end of another member or statement, an opening brace, or a `case` label") could be read as complete | Not changed | A hint, not a finding; the general claim it illustrates is correct and the spec (the normative text) cites the rule; keeps the audited tree final | Change-doc text is internal | – |
| 25 | Auditor 35 | Shared-line helper leaves a sibling member behind a comment on the changed member's last line (pre-existing on main, RH5110 and RH3202) | Follow-up candidate naming the structural cause, merged with the `MemberLineStartRewriter` candidate (same decision: whether a member shares/starts its line across a comment, owned in several places) | Structural cause unrelated to the run's mechanism (`findings.md`) | – | – |

## Follow-up candidates

- `MemberLineStartRewriter` decides whether a member starts its line with its own gap test instead of the shared SHARED-COMMENT-012 check (`SyntaxTokenPositionUtilities.StartsLine`), so `int _a; /* x` ⏎ `y */ int _b;` keeps `int _b;` behind `*/` against SHARED-COMMENT-012 / FMT-BREAK-007. Source: `19-auditor.md`.
- Same structural decision, second symptom: `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (`SharesLineWithSiblingMember`, whitespace gap only) leaves a sibling member behind a comment on the fixed member's last line (`... } /* c */ private int _b;` after RH5110; `internal int M() => 1; /* c */ private int _b;` after RH3202), against SHARED-FIX-007 *Shared line* and RH3202-002 / RH5417-003 as written; `SharesLineWithSiblingMemberAcrossComment` (SHARED-GETONLY-008) and RH7101-004 decide the comment gap differently. Results converge; inputs rare. Source: `35-auditor.md`. File together with the item above as one issue about the several owners of the shares-a-line-across-a-comment decision.

## State

- Audited SHA: 9ad64c9 (pass; handover commit 31d2dee); earlier dae4061 (finding 6); 2114feb (findings 4, 5); earlier 4efbb10, 3975633 (findings)
- Last step finished: spec author (01, change doc Draft, 7 visible output changes; empty-block shape A/B open)
- Last: skeptic (02, proceed, no new question)
- Batch 1 answered (all A)
- Last: spec author 03 (answers recorded, Status: Accepted, 1fc4f02)
- Last: test implementer 04 (tests be784d4, 62 new failing as intended)
- Last: spec author 05 (RH5404-004 names extension block, 5c4b468)
- Last: test implementer 06 (RH5404-004 test, ea51bbd)
- Last: implementer 07 (df8f0cd production; all pass but disputed CRLF row)
- Last: test implementer 08 (CRLF row fixed, df18571)
- Last: cleaner 09 (clean, 503ecfa)
- Last: spec checker 10 (one finding: change doc omits RH5404-004 clarification)
- Repair round 1: spec author 11 (change doc names RH5404-004); cleaner skipped (change doc only, no C# or build file); then spec checker 12
- Spec author 11 done (225f0ce)
- Spec checker 12: consistent (07b518d). main not ahead; Release build green
- Auditor 13 (a9c1e40): #1785 pass; #1636 one finding
- Repair round 2: spec author 14 → test implementer 15 → implementer 16 → cleaner 17 → spec checker 18 → auditor 19 (repair only)
- Spec author 14 done (03fa4df, RH5110-006 new)
- Test implementer 15 done (ed8c772, 18 failing as intended)
- Implementer 16 done (fcfea97, all pass)
- Cleaner 17 clean (e9f3023)
- Spec checker 18 consistent (acb6916); main not ahead; Release build green
- Auditor 19 (c114f0d): #1 closed; #2 repeats class → architecture finding (decision 12); #3 comment → cleaner
- Architecture round (not counted): spec author 20 → test implementer 21 → implementer 22 → cleaner 23 (+ finding 3) → spec checker 24 → auditor 25
- Spec author 20 done (bab79e8, RH5110-006 by cause: (a) nothing but comment text in front on its line, (b) labeled statement)
- Test implementer 21 done (2041e9c; 30 fail as intended, 4 expose decision 16)
- Widening (decision 16): spec author 22 → test implementer 23 → implementer 24 → cleaner 25 (+ auditor finding 3) → spec checker 26 → auditor 27
- Spec author 22 done (2180e68)
- Test implementer 23 done (0ce1e62; 51 fail as intended)
- Implementer 24 done (1da9d86; all pass but one disputed test)
- Test implementer 25 done (f4d4294, 189/189)
- Cleaner 26 clean (63eae45; finding 3 repaired, text-only proof PASS)
- Spec checker 27 consistent (dd7bf32); Release build green
- Auditor 28 (0589720): #1785 pass; #1636 findings 4 (spec, medium) and 5 (comment, low); 1–3 closed
- Repair round 3: spec author 29 → cleaner 30 → spec checker 31 → auditor 32 (repair only)
- Spec author 29 done (b234529)
- Cleaner 30 clean (eae042a)
- Spec checker 31 consistent (975fe2c); text-only proof vs 2114feb PASS
- Auditor 32 (d176143): 1–5 closed; #6 repeats #4 → architecture finding (decision 22)
- Spec author 33 done (d10c3eb)
- Spec checker 34 consistent (e7c3ee0)
- Auditor 35 (31d2dee): both issues pass; findings 1–6 closed
- Issue manager 37 (4f5cab1): created thoenissen/Reihitsu#2074; extended thoenissen/Reihitsu#1775 (comment) — duplicate search split the merged candidate
- Next step: validator 36 result, then note, publish
