# Lead — rh7101-fix-type-shapes

- Issue: thoenissen/Reihitsu#1835 — RH7101 code fix withheld by an unsupported shape elsewhere in the type. Label `agent-filed`: goals are proposals.
- Branch: `claude/busy-cori-un42v1` (session-designated). Draft PR: #2324.
- Slug: `rh7101-fix-type-shapes`.
- Base at claim: `42be21379268ba5f995a65504f63407942e1c3a2`.

## Intake check

`scripts/apply-fix.sh RH7101` on the issue's example (fields `_a, _b` plus `return x + /* c */ 1;` in a method of the same type), on `main` at the claim base: `no-fix-offered` under LF and CRLF. The goal does not hold yet; the run goes on.

## Lane

Behavior change. The issue requests changed behavior of an existing code fix (whether the fix is offered is a visible output), and it changes the specs of RH7101 and SHARED-FIX-010, so a change doc is required.

Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. No role skipped.

## Maintainer clarifications

- None on record. The issue body's statement that the maintainer wants the change is agent text (issue is `agent-filed`). It reverses the maintainer's recorded answer A to question 8 of `sdd/changes/2026-11/binary-operator-comment-unsupported.md` (type-wide withholding), so the change is asked as output question 1.
- The issue's only comment is agent text (triage, carries the agent footer): it places the issue after a partial write-back design (thoenissen/Reihitsu#1774, closed). Not a maintainer clarification.

## Maintainer answers

- Batch 1, Q1 (RH7101 fix with a refused shape elsewhere in the type; change doc items 1-7): **A** — make the change; the fix is offered when the refused shape stands in a member on lines of its own or in a nested type; still withheld for a shape in the declaration, a member on its line, or the type's own tokens. Reverses the earlier answer A to question 8 of `binary-operator-comment-unsupported.md`.
- Batch 1, Q2 (escalation 10: declare a combined field sharing a line with another member unsupported): **B** — do not declare.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Mechanism stated at the formatter contract (FMT-PIPE-039, reduced input for a split field target) instead of left open | Accept | Left open, FMT-UNSUP-002/-007 and SHARED-FIX-010 contradict the RH7101 change | Internal: which component carries the decision | 0b646f2a |
| 2 | spec author | Rare shape: refused shape in a member on the declaration's own line (`private int _p = 1 + /* c */ 2; private int _x, _y;`) | Fix withheld (recommended option) | Rare shape, no corpus hit, no damage; listed in PR Review notes | Rare shape: the lead's (maintainer.md) | 0b646f2a |
| 3 | spec author | Rare shape: refused comment in the type header (`class /* c */ C`) | Fix withheld (recommended option) | Rare shape, no corpus hit, no damage; listed in PR Review notes | Rare shape: the lead's (maintainer.md) | 0b646f2a |
| 4 | implementer | CS0419 ambiguous cref warnings in tests/Reihitsu.Formatter.Test after the new overload | Route to the cleaner (warning-free Release build) | Mechanical doc-reference fix, cleaner's job | Internal: doc comments in tests | (cleaner) |
| 5 | implementer | Target-and-context query does not check syntax errors; may disagree with the entry point on a tree with a syntax error and a refused shape | Drop; no spec change | No caller reaches it: SHARED-FIX-011 withholds every fix on a tree with a syntax error, and the RH7101 fix is the only caller of the new form (sdd/policy.md, Supported inputs) | No caller reaches the case | - |
| 6 | auditor (repair round 1) | Finding 1: SHARED-FIX-010 context bullet and the `FindUnsupportedSyntax(SyntaxNode)` summary say every context fix asks target and context together; RH5111, RH3208, fluent chains ask the context alone | Option (b): reword the bullet and the summary (context fixes ask the context; target and context together only when the field split splits the target). Spec author: spec; cleaner: the source doc comment | Text-only, keeps the run's production scope to RH7101; the three callers' answers are identical either way | Their outputs are unchanged under both options | (repair) |
| 7 | auditor (repair round 1) | Finding 2: ReihitsuFormatter.SplitField.cs duplicate summary, unused usings, FindCorrespondingNode placement, long remark line | Route to the cleaner | Form only | No compiled behavior change visible | (repair) |
| 8 | auditor 12 (repair round 2) | Architecture finding: which query form a context fix asks is restated in six places (SHARED-FIX-010 owner; FMT-UNSUP-007; ReihitsuFormatter.cs doc comments ~232, 458-460, 473; PrecheckPhase.cs 16-18); line 473 drifted (#3) | Structural fix in this run, by cause: SHARED-FIX-010 stays the one statement; the source doc comments and FMT-UNSUP-007 cite it instead of restating which form a fix asks. Spec author: FMT-UNSUP-007 cites, SHARED-FIX-010 bullet "and, where" -> "or, where" (auditor hint). Cleaner: the doc comments, plus the rest of finding #2 (four unused usings in ReihitsuFormatter.SplitField.cs, rewrap line 144 remark) | Restating a rule is the drift's cause; a narrow fix of line 473 would leave five copies | Comments and spec text only; no compiled behavior | (repair) |
| 9 | cleaner 14 | verify-text-only FAILs on SplitField.cs because removed using directives are tokens | Accept; the round goes through spec checker and auditor anyway (no text-only shortcut taken) | Release build clean without them (auditor and cleaner) | No compiled behavior change | 0b9c2842 |

## Follow-up candidates

- Withhold the RH7101 fix for a combined field sharing a line with another member (02-skeptic): no damage, no corpus hit -> `register` (fails the follow-up filter: no damage, no corpus hit; Q2 answered B).

## State

- Last step: spec author handover 01 (change doc written, 0b646f2a), lane check confirmed, pushed.
- Skeptic 02 (c93f02cd): proceed; output questions Q1, Q2.
- Maintainer answered batch 1: 1A, 2B.
- Spec author 03 (bc296deb): answers recorded, change doc Accepted (lead accepts it).
- Test implementer 04 (73736058): tests written; 92 analyzer + 5 formatter tests fail as expected; formatter test project needs FindUnsupportedSyntax(target, context).
- Implementer 05 (3adf2c3d): tests pass (analyzer 16771, formatter 10298, architecture 302, CLI 509).
- Cleaner 06 (d23544ae): clean; Release 0 warnings; ReihitsuFormatter made partial (RH2111) with ReihitsuFormatter.SplitField.cs; CS0419 crefs fixed in 24 test files.
- Spec checker 07 (2d9111c3): consistent, no findings.
- Before auditor: main not moved; no open output questions; build green.
- Auditor 08 (108f9342), audited SHA 13c34be6daffbc95d1e8b102d0b493fb383cc0cd: findings (1 medium spec/doc, 1 low form). Repair round 1.
- Repair round 1: spec author 09 (c0fbb9de), cleaner 10 (fa2571cd) done.
- Spec checker 11 (11f0ff93): consistent. Auditor 12 (c49ca25d), audited 11f0ff93: findings #2 (rest), #3 + architecture finding (row 8).
- Repair round 2: spec author 13, cleaner 14, spec checker 15 (0b2b8577) consistent. Auditor 16 (bf75d333): PASS with comment findings only (#2 member 4 rewrap, #4 dropped word). AUDITED SHA: 0b2b857798d37ea33ddd2434d30eda0aaf49cc77.
- Cleaner 17 (4ba6a08b): remark fixed; TEXT-ONLY PROOF: PASS vs 0b2b8577 (no second audit needed). Only change after the audited SHA is that comment.
- Next: validator 18.
