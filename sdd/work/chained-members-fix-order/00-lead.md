# Lead — chained-members-fix-order

- Issue: thoenissen/Reihitsu#2192 — SHARED-FIX-007: single fixes of chained members give the same result in any order. Labels `bug`, `analyzer`, `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/kind-keller-jieiil` (session-designated). Draft PR: #2245.
- Slug: `chained-members-fix-order`.
- Lane: **behavior-change**.
  - Reason: the issue's required output is an open question whose readings (B, C) change what a single fix writes for chained members; the condition *The line begins with a member* is specified today as read on the document the fix is applied to (SHARED-FIX-007), so today's order-dependent result follows the spec as written. Changing it is a changed requirement with a visible output, so it needs a change doc.
  - Roles run: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Intake check: none. The case needs the single fixes applied in a non-document order; `scripts/apply-fix.sh` applies them in its own order and cannot select one, so no repository script runs the issue's input. The skeptic keeps the premise check, and the test implementer's reproduction confirms it.
- Maintainer clarifications on the issue: none. The one comment is an agent triage note (milestone 1.8.0; issues #1773 and #1443 touch the same owner and run after this one).

## Maintainer answers

- Q1 (shape question, 01-spec-author.md): a member that starts behind the end of the member in front of it — answer **B** ("as recommended"): the fix on a chained member already gives it its own lines in the column of the line where the chain's first member starts and moves the next member to the next line; the line where the chain starts decides (a chain starting on a one-line type header stays as today). Every order of single fixes then gives the Fix All result. The RH5412–RH5418 withholding at the same boundary is to be shown concretely in the next batch.
- Batch 2 Q1 (02-spec-author.md Q1, empty types RH5412–RH5416, RH5418 behind the closing brace of the type in front): answer **A** ("as recommended") — both fixes offered, including the case SHARED-EMPTY-011 withholds today; a chain starting on a one-line namespace header stays withheld.
- Batch 2 Q2 (02-spec-author.md Q2 plus 03-skeptic.md's other side, comment tail): answer **A** ("as recommended") — a member behind the tail of a multi-line comment begun on the previous member's line is no chain, output unchanged; where the token behind the tail belongs to the member in front, the chain is followed and the next member separated.
- The maintainer was shown the answered-pattern cases of decision 3 and did not object.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author with the answer, or spawn fresh? | Fresh agent | Context growth 77.8k with a cold cache, above the 50k mark (lead.md section 4) | Process only | — |
| 2 | skeptic | Architecture finding: `BlankLineCodeFixUtilities` and `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.RemoveSemicolonBehindClosingBrace` (line 168 guard, line 188 column) both decide which line gives a separated member's column (03-skeptic.md, input E1) | Change the structure in this run: one helper returns the chain's line and serves the guard, the separation, and the SHARED-EMPTY-006 column | A narrow fix would keep a second statement of the rule (findings.md, change the structure); within the components the run changes; small, no new type expected | Same outputs as the spec drafts for answer 1B; it only removes the duplicate decision | 4629c68 |
| 3 | skeptic | Cases W2 (statement of a sibling's body), W3 (verbatim string's closing line), W6–W8, list kinds, and 02-spec-author.md block 3 (3a–3d) | Answered pattern of answer 1B (the line where the chain starts decides; exactly one output each); spec author adds W2/W3 to the change doc's *Visible output changes*; PR lists them under Review notes | Answer 1B's reason gives one output for each | Decided by answer 1B | — |
| 4 | skeptic | Internal choices 1–3 of 03-skeptic.md (SHARED-EMPTY-011 refers to SHARED-FIX-007; RH5110-006 `Why:` stale phrases; SHARED-FIX-002 `Why:` narrowed) and 4 (spec's "token that reaches into the line" wording) | Take all four as recommended | Avoid two statements of one rule; correct Whys | Spec wording only | — |
| 5 | skeptic | Issue goals (agent-filed): one test per caller; caller list | One order test per path (expression-body base, get-only base, empty-type base, one direct caller) plus O3; caller list corrected (drop RH3208, RH5505+; add RH2001, RH5404) | Every caller reaches the decision through one helper | Test layout and issue text only | — |
| 6 | auditor | Finding #1 (PR-introduced) | Repair round 1: restore main's output (test implementer adds the cell, implementer repairs code and param doc); no change doc entry since the output returns to main's | Same requirement, PR-introduced | Output returns to main's | cdb87d3 |
| 7 | auditor | Hint: SHARED-GETONLY-008 wording | Spec author rewords it in round 1 | Cheap, same run's text | Spec text only | — |
| 8 | auditor (round 1) | Hint: same phrase in RH3202.md:59 and empty-type-declarations.md:685 | Spec author rewords both after the passing audit; proven text-only | Consistency with decision 7 | Spec text only | — |

## Follow-up candidates

(none yet)

## State

- Last step finished: spec author handed over `shape question` (01-spec-author.md, question 1, options A–D, recommends B).
- Maintainer answered Q1: B.
- Spec author full draft done (02-spec-author.md, d3bdcb6): change doc Draft; open output questions 1 (empty types, RH5412–RH5416/RH5418) and 2 (comment tail); item 3 lists further visible changes following answer 1B.
- Skeptic done (03-skeptic.md, proceed). Batch 2 asked: Q1 empty types (02 Q1), Q2 comment tail (02 Q2 + skeptic's other side). O3 (RH5113 chained semicolons) open for the test implementer.
- Batch 2 answered: Q1 A, Q2 A.
- Spec author amendment done (04-spec-author.md, ea89da8): change doc Accepted, no open questions.
- Test implementer done (05-test-implementer.md, 3004ef9): 86 cases failing as intended; O3 asserted inside the claim (RH5113 orders bca/cba and RH5408 QP fail today).
- Implementer done (06-implementer.md; production 4629c68): tests pass; decision 2 carried out (`TryGetMemberColumn`).
- Cleaner done (07-cleaner.md, a2b430e): clean.
- Spec checker done (08-spec-checker.md, b102d84): consistent, no findings.
- Merged origin/main (3f39893, formatter header elements; no overlap). Release build green.
- Auditor (09-auditor.md, bb9142c) audited 3b64728 (base 3f39893): finding #1 medium PR-introduced — RH5412 empty-type fix, chain line not beginning with a member, whitespace then EOF behind the semicolon: `null` column leaves trailing whitespace line; main's output to be restored. Hint: SHARED-GETONLY-008 wording.
- Repair round 1: test implementer done (10, 53f4c82: EOF cell, 4 cases fail at head, pass on main); spec author done (11: SHARED-GETONLY-008 and RH5417-003 reworded, 110d4d4, 8204678). Implementer done (12, cdb87d3). Cleaner done (13, clean). Spec checker done (14, consistent). Merged origin/main 5d87933 (no overlap). Auditor round 1 (15, 641e41f): **pass** at audited SHA **185a0061e428eee17ccf59a6274a2f98bf5fe9a5**; hint: "where the line where" in RH3202.md:59 and empty-type-declarations.md:685. Next: spec author rewords those two (text only, proven by verify-text-only), then validator, then publish.
