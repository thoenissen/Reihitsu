# Lead — extension-block-member-order

## Run

- Issue: thoenissen/Reihitsu#1845 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer, agent-filed. Milestone 1.7.0.
- Slug: `extension-block-member-order`
- Branch: `claude/zen-hawking-4sclmi` (session-designated). Draft PR: thoenissen/Reihitsu#2070.
- Base at claim: `2cd52bd` (origin/main).
- Lane: **behavior change** — the issue requests new behavior: the member-order rules RH7102, RH7103, RH7104, RH7105, RH7106, RH7109, RH7110 would order and report the members of a C# 14 extension block, which they do not today. Whether they should is an output question the issue itself carries.
- Roles: spec author → skeptic → (output questions) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Maintainer clarifications

- The only issue comment (triage, 2026-11-17) carries the agent footer, so it is agent text, not a maintainer clarification. It says the issue was planned for an extension-blocks run together with #1636, #1785, #1446; this run covers only #1845, as the prompt names.

## Maintainer answers

- Batch 1 (shape, questions 1–3 of 01-spec-author.md): **1A, 2A, 3A**. RH7103 reports and fixes static-before-instance inside an extension block as in a class, a member without modifier counting as private; RH7110 reports accessibility order inside an extension block as in a class (no fix); members are compared only within the same extension block — not across blocks, not with the containing type's own members.
- Batch 2 (question 4 = 03-skeptic.md output question 1, regions inside an extension block): **A**. Each top-level region inside a block is checked on its own, as in a class; a region in the class wrapping the whole block does not split the block's members.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Keep RH7102, RH7104, RH7105, RH7106, RH7109 in scope? | Drop them; the run covers RH7103 and RH7110 only | RH7102/RH7109 need fields (CS9282 in a block), RH7104 needs `partial` (CS0267); RH7105/RH7106 already report and fix block members on `main` (run by the spec author, 01-spec-author.md) | No compiling input changes output for these five rules; the issue is agent-filed | — |
| 2 | skeptic | Define an extension block's top-level regions by restating the rule in SHARED-ORDER-004, or by reference to SHARED-TYPEREGION-006? | By reference to SHARED-TYPEREGION-006, block in place of the type, without widening TYPEREGION-006 for the region rules (03-skeptic.md, internal choice 1) | One rule stated once (findings.md); the restatement decided rare shapes the type definition leaves open | Spec wording only; same outputs for the cases shown | bbc94f2 |
| 3 | skeptic | State that a region between a block's members belongs to the block, not the containing type? | Yes, one sentence in SHARED-ORDER-004 (03-skeptic.md, internal choice 2) | Closes a spec gap; matches what Core already does | Code already behaves so; nothing changes | bbc94f2 |
| 4 | skeptic | Stale doc comment of `RegionDirectiveUtilities.GetOwningTypeDeclaration` (FC-031)? | Adjacent fix, comment-only, routed to the cleaner, proven with verify-text-only | Small, in a component the run depends on; no behavior change | Comment only | b2bb0a6 |
| 5 | implementer | Test `StaticMethodInTheSameRegionOfTheExtensionBlockIsReportedAndFixed` expects a fix across a `#region` line in the crossed span | The test is wrong; routed to the test implementer to re-derive it against SHARED-ORDER-003/004 | SHARED-ORDER-003/004 (unchanged in this respect) withhold the fix when the crossed span holds a region directive whose partner lies outside; the class form gets no fix on `main` (06-implementer.md) | An unchanged requirement decides the output, and the maintainer's answers say "as in a class" | 08c8d50 |

## Follow-up candidates

1. RH7103-002 treats operators as always static, but C# 14 instance compound-assignment/increment operators (`void operator +=`) are instance members; in a class, `public static C operator +` after `public void operator +=(int)` is not reported today. Carries an output question (skeptic recommends B: report). Source: 03-skeptic.md, follow-up 1.
2. SHARED-TYPEREGION-006 leaves undefined the regions of a type whose nested extension block holds a region, for the region rules (spec gap only). Source: 03-skeptic.md, follow-up 2.

## State

- Last step finished: spec author handover 01 (shape question).
- Batch 1 answered (1A, 2A, 3A).
- Spec author full draft done: 02-spec-author.md (commit 7168c25). Lane check confirmed behavior-change.
- Open output question for batch 2: region scope inside an extension block (change doc entry 5, 02-spec-author.md *Decision for you*) — not covered by batch 1 answers, so it is a new question.
- Skeptic done: 03-skeptic.md, verdict proceed. Open fact for the test implementer: whether the RH7103 fix is offered for a block member (first example of RH7103-010 settles it).
- Batch 2 asked: region scope inside a block (03-skeptic.md question 1, A recommended).
- Batch 2 answered: A.
- Spec author amendment done: 04-spec-author.md (bbc94f2), change doc Accepted. Decisions 2, 3 carried out (commit bbc94f2).
- Test implementer done: 05-test-implementer.md (fa4af7a tests, f7ef602 handover). 23 failing as expected, 14 passing; architecture tests green.
- Implementer done: 06-implementer.md (e8703c1 production, 93210b3 handover). Verdict test disputed (decision 5).
- Test correction done: 07-test-implementer.md (08c8d50). 38/38 extension-block tests pass.
- Cleaner done: 08-cleaner.md (b2bb0a6), 0 warnings, text-only proof PASS for the comment.
- Spec checker done: 09-spec-checker.md (f45e0b0), consistent, no findings. Branch not behind origin/main; Release build green.
- Auditor done: 10-auditor.md (2f46ea0). **Audited SHA: 13812b0.** Verdict pass, text cleanup: one comment finding (union missing from `GetOwningTypeDeclaration` summary).
- Cleaner comment repair done: 11-cleaner.md (d4b01d3); verify-text-only --base 13812b0 PASS, so no second audit.
- Validator done: 12-validator.md (c76ea08), pass on 89f7caf: build 0 warnings; default set green; line-count rows 18/18.
- Lane check on head: confirmed behavior-change.
- Next step: issue manager (13) with follow-up candidates 1 and 2, then note, delete sdd/work, trigger commit, PR body.
