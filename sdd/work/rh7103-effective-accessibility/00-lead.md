# Lead — rh7103-effective-accessibility

- Issue: thoenissen/Reihitsu#968 — RH7103 compares written accessibility modifiers instead of effective accessibility. Label `agent-filed`: goals are proposals.
- Branch: `claude/festive-turing-rpz7wy` (session-designated). Draft PR: thoenissen/Reihitsu#2019.
- Slug: `rh7103-effective-accessibility`.
- Lane: **behavior-change**. Reason: the issue asks for new diagnostics; RH7103-003 currently specifies grouping by written accessibility, so the requested behavior is an extension of the spec, not a return to it (triage comment on #968 reclassified it as an extension). A change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Clarifications (summarized)

- Issue comments are agent text (Claude Code footer), not maintainer clarifications. They add: the same cause (written rather than effective accessibility) exists in RH7102 (a `const` after a field without modifier is not compared with `private const`), in RH7109 for classes (interfaces already treat no modifier as public), and in RH7110, which skips members without an accessibility modifier; RH7104 is not affected. A later triage comment reclassified the issue as an extension, since the spec says "written accessibility".
- The issue body asks to compare `GetEffectiveAccessibilityGroupForReadonlyOrdering` (RH7109) and decide whether the helpers can share one definition, and notes the change raises new diagnostics in existing code (the PR must say so).

## Maintainer answers

1. (Before claim, escalation 8) The prompt named #968 and #1338, which share no mechanism. Maintainer chose **A**: split; run #968 in this session, #1338 later in a run of its own. #1338 is not part of this run.
2. (Batch 1, shape questions from 01-spec-author.md) Maintainer answered **1A, 2A, 3A**: 1A — all four rules (RH7102, RH7103, RH7109, RH7110) group a member without a modifier by the accessibility the language gives it (private in class/struct/record/record struct/union, public in interface); the RH7110 rule page loses its 'ignored' sentence. 2A — RH7103 compares a static constructor with every instance constructor regardless of accessibility; RH7110 never compares a static constructor. 3A — explicit interface implementations take part in neither rule's comparison, as today.

3. (Batch 2) Maintainer answered **1A, 2A, 3B, 4A, 5A**: 1A — a static explicit implementation after an instance explicit implementation stays reported (explicit implementations are compared with each other and with nothing else). 2A — an extension block takes part in no accessibility comparison (like a static constructor); the RH7103 diagnostic on a modifier-less nested static type after an extension block goes away. 3B — a `partial` type declaration without an accessibility modifier takes part in no accessibility comparison (also a single-part one); a non-partial nested type without modifier counts as private. 4A — the fix moves an already-reported member in front of the first instance member of its (new) group, e.g. `static int _b;` before `private int _x;` in `private int _x; int _a; static int _b;`; change doc must list this. 5A — `void I.M() {} static void N() {}` is no longer reported by RH7103.
4. (Batch 2, remarks) The maintainer asked whether a rule requires an access modifier everywhere (yes: RH2004, with the exceptions RH2004-002..004 — no follow-up requested for that), and asked for a follow-up: an extension block should be exclusive — a type that holds extension blocks holds only extension blocks, no other members (lead's reading; stated back to the maintainer).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane | behavior-change | Spec RH7103-003 specifies written accessibility; new diagnostics are an extension | Lane is internal; the visible changes go to output questions | claim |
| 2 | Claim | Scope: only RH7103, or every rule the comment names with the same cause (RH7102, RH7109, RH7110)? | The spec author and skeptic assess all four rules named in the issue and its comment; the visible changes of each are asked as output questions before tests | One cause, named in the issue thread; splitting it would leave the rules inconsistent | Scope is internal; each rule's new diagnostics are asked | — |
| 3 | Spec author 01 | Where the grouping is specified if several rules use it | One shared spec `sdd/specs/shared/ordering-accessibility.md` (`SHARED-ORDACC`), referenced by each rule; destructors/operators get no requirement; helper merge stays an implementation question | One statement of the rule instead of four; no output changes for destructors/operators | Spec structure is internal | — |
| 4 | Spec author 01 | Is the #926 'Q1 decision' comment a maintainer answer? | No: it carries the agent footer, so it is a proposal; asked as output questions instead | sdd/policy.md, Issue intake | Asking, not deciding | — |
| 5 | Skeptic 03 | Architecture: analyzer and code fix of RH7102/RH7103/RH7109 each build the comparison group | Change the structure in this run: one group-key helper in `Reihitsu.Core` used by every analyzer and code fix of the four rules, which also replaces RH7109's `GetEffectiveAccessibilityGroupForReadonlyOrdering` | A narrow fix would add a second statement of the new exceptions in each fix (FC-009); stays within the run's components, well under 100 lines | Internal structure | — |
| 6 | Skeptic 03 | Architecture: default accessibility / explicit-implementation detection is written out in five places outside Core | The run adds the decision once in Core for its own rules; moving NamingAccessibilityClassifier, DocumentationAnalysisUtilities, and RH2004 analyzer/fix onto it is a follow-up | Out of the run's components; they agree today | Internal refactoring | — |
| 7 | Skeptic 03 | Issue goals: 'open-question line removed from non-goals' and 'Squad lane: bug fix' | Dropped (stale; superseded by triage and claimed lane); 'PR says so' widened to all four rules, lost RH7103 diagnostics, moved fix targets | agent-filed goals; nothing visible | Nothing visible changes by dropping them | — |
| 8 | Test implementer 05 | Two untagged Core tests of `GetEffectiveAccessibilityGroupForReadonlyOrdering` (one asserts `None` for a class member without modifier, contradicting SHARED-ORDACC-002) | When the implementer removes or retypes that helper (decision 5), it deletes these two tests together with it and names them in its handover; they test an internal helper, not behavior that remains. The new grouping is pinned by the four rules' analyzer tests | Tests of a removed internal API; no assertion about kept behavior is changed | Internal helper only | — |
| 9 | Spec checker 08 | Repair round 1 (1 finding: code owners of shared/ordering-accessibility.md missing) — cleaner after the repair? | Skip the cleaner for this round: the repair changes only Markdown; spec checker re-runs | No C# or build file changes | Spec text only | — |
| 10 | Spec author 09 | Move the grouping helpers out of `OrderingDeclarationUtilities` into an own type so it can own SHARED-ORDACC? | No: the spec names `OrderingAccessibilityGroup` as code owner; `OrderingDeclarationUtilities` stays owner of SHARED-ORDER (one spec per type) | Spec consistent without code churn | Internal structure | bbc90e1 |
| 11 | Auditor 11 | Text findings #1 (RH7104 also asks for the modifier on partial types; premise of answer 3B corrected) and #2 (rule pages: default-accessibility sentence must exclude static constructors and explicit implementations; name unions) plus hints (change doc 'not built yet'; GetAccessibilityGroup summary) | Route docs/spec/change-doc text to spec author, the code comment to the cleaner; prove with verify-text-only; no re-audit if proof passes. Answer 3B stands (it also rests on 'a public type reported as private'; the shape violates RH7104, so it is rare by policy) — the maintainer is informed, not asked. BOM hint not acted on (not enforced; ~339 files lack it) | Auditor passed; text only | Decided behavior (2A, 3A, 3B) unchanged; pages only describe it | — |

## Follow-up candidates

- Maintainer-requested (batch 2 remark): extension blocks should be exclusive — a type that holds extension blocks holds only extension blocks, no other members. A new rule or a change of an existing one; carry the maintainer's request in the issue.
- Move default-accessibility and explicit-implementation checks in `NamingAccessibilityClassifier`, `DocumentationAnalysisUtilities`, and RH2004 analyzer and code fix onto the Core helper this run adds (internal refactoring) — 03-skeptic.md.

## Worklist / next step

- 01 spec author: shape question (3 output questions). Batch 1 answered 1A, 2A, 3A.
- 02 spec author: spec written (fc66801). Lane check after 02: confirmed behavior-change. Open output question for batch 2 (before test implementer): RH7103 static explicit implementation after an instance explicit implementation (02 handover; corrects the 'as today' premise of 3A). Also list for batch 2: RH7103 loses the diagnostic for a static member without modifier after an explicit implementation; rule pages RH7102/7103/7109 gain a default-accessibility sentence.
- 03 skeptic: output question (e48914f). Premise reproduced. Batch 2 asked: (1) static explicit impl after instance explicit impl [02 Q1]; (2) extension block [03 Q1]; (3) partial nested type without modifier [03 Q2]; plus change-doc visible changes to confirm: moved fix targets (gap, needs change-doc amendment) and lost RH7103 diagnostic.
- Batch 2 answered 1A 2A 3B 4A 5A.
- 04 spec author: spec written (c6457e5), change doc Accepted, no new output question. Two derived visible changes (follow from 3B and 1A; PR must name them): RH7103 no longer reports a modifier-less static nested type after a modifier-less partial nested type; RH7103 newly reports `private static class S` after modifier-less non-partial `class N`. Lane check after 04: confirmed.
- 05 test implementer: tests written (18bb6f7). 77 new/rewritten tests fail on the change's difference; architecture 281/281. Lane check after 05: confirmed.
- 06 implementer: tests pass (7e75c21); +96/-24 production, no new type; deleted the 2 Core tests per decision 8. Lane check after 06: confirmed.
- 07 cleaner: clean (1de7f59), Release build 0 warnings.
- 08 spec checker: findings (285918a): 1 finding, code owners missing in shared/ordering-accessibility.md header and specs README row (PR-introduced, owner spec author). Repair round 1 of 3.
- 09 spec author: repaired (bbc90e1), code owner `OrderingAccessibilityGroup`.
- 10 spec checker: consistent (c1e2f27). main merged: already up to date. Release build green.
- 11 auditor: pass, text cleanup (ad12df6). Audited SHA: d986bfb. Self-hosting rows for the four rules green.
- 12 spec author: text written (34fd40e); verify-text-only PASS vs d986bfb.
- 13 cleaner: comment reworded (8f7bd22); TEXT-ONLY PROOF PASS vs d986bfb (10 files, 1 C# comment-only). No re-audit needed.
- 15 issue manager: created #2026 (extension blocks exclusive) and #2027 (consolidate default-accessibility checks).
- Next: validator (14) pending; then note, delete sdd/work, trigger, publish. [old:] spec author amends change doc/spec per answers + moved-fix-target gap + sets Status Accepted; then test implementer.
