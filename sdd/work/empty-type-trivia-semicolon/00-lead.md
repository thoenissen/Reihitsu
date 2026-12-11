# Lead — run empty-type-trivia-semicolon

- Issue: thoenissen/Reihitsu#2066 — "SHARED-EMPTY: empty-type code fixes follow the formatter when trivia lies between the brace and the semicolon". Labels: enhancement, analyzer, `agent-filed` (goals, "Done when", and the proposed solution are proposals). Milestone 1.8.0.
- Branch: `claude/modest-brown-d60ldu` (designated by the session). Draft PR: thoenissen/Reihitsu#2225.
- Slug: `empty-type-trivia-semicolon`.
- Lane: **behavior-change**. Reason: the issue requests changed code-fix behavior (a fix offered where SHARED-EMPTY-005 withholds it today); that changes a code-fix result, a visible output, and an existing spec requirement, so a change doc is required. The issue's `Lane:` line proposes the same.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when there are follow-up candidates. None skipped.

## Maintainer clarifications

- Triage comment (2026-12-01) carries the agent footer, so it is agent text, not a maintainer clarification under `sdd/policy.md`, *Issue intake*. It records that the maintainer decided milestone 1.8.0 and that the run comes after #1961 (same RH5412–RH5418 code-fix files). #1961 is closed.

## Intake check (on `main` 962b685)

Fixtures in `/tmp/intake2066` (outside the repository), LF input:

- `a.cs`: `class A⏎{⏎} // note⏎;⏎`
- `b.cs`: `class B⏎{⏎}⏎// c⏎;⏎`

`scripts/apply-fix.sh RH5412 /tmp/intake2066`: RH5412 reported, `no-fix-offered` for both fixtures under LF and CRLF (4 arms).

`scripts/format.sh` on copies: `a.cs` → `class A; // note` (the output file had no final line break); `b.cs` → `class B;⏎⏎// c`.

Result: the goal does not hold yet — the run goes on.

Note for the run: the current spec text (SHARED-EMPTY-005; RH5404 spec near line 441; FMT-STRUCT-031 node-level paragraph) states the withholding as a deliberate rare-input decision under `sdd/policy.md`, *Special cases do not grow the source*. The issue argues against that decision; the skeptic checks the premise against the policy.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): **1A** — the empty-type fixes (RH5412–RH5416, RH5418) are offered when a comment, directive, or disabled text lies between `}` and `;`, converting to `class A; // note` and keeping the trivia. **2A** — the fix leaves a comment on its own line in the gap where it stands, behind the converted declaration, and adds no blank line or relocation (`class B;⏎// c`; `class I; // note⏎// tail`; `class M; /** d */⏎class O;`). Neighbours shown and answered with it: `} // note⏎;` → `class A; // note`; `} /* note */;` → `class C; /* note */`; directives `#if X⏎#endif` stay behind `class P;`. (Option 1B was not asked; see Decisions 1.)
- Batch 2 (from 02-spec-author.md Q2 and 03-skeptic.md): **1B** — no fix offered when a documentation comment (`///` or `/** */`) lies between `}` and `;`; the diagnostic stays (this replaces the earlier 2A output for `} /** d */;` and removes the SHARED-FIX-003 exception). **2A** — escalation 10: the shape is not declared unsupported (neither whole gap nor conditional-only). **3A** — code behind the semicolon after a comment/directive ending its line starts at the converted declaration's column: `class B; // note⏎    class E;`; neighbours `} /* note */⏎; class E;` → `class B; /* note */⏎    class E;` and `}⏎#if X⏎#endif⏎; class E;` → `class B;⏎#if X⏎#endif⏎    class E;` (all equal to whole-document formatting).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author shape question | Ask the maintainer option 1B (RH5404 and RH5110 fixes too)? | No: question 1 asks only A vs C for the empty-type fixes; RH5404-004 and RH5110-005 become a follow-up candidate carrying the question | The issue names only the empty-type fixes; a case outside the run's issues is not asked but filed (`maintainer.md`) | RH5404/RH5110 output stays as on `main` in this run | ded9d02 |
| 2 | Spec author full draft | 02-spec-author.md output question 1 (doc comment from the gap ends up in front of the next declaration; SHARED-FIX-003 exception) — ask again? | Not asked: decided by the maintainer's answer 2A, which showed exactly `} /** d */;⏎class O;` → `class M; /** d */⏎class O;` | The answer named this input and output | Answered output | 83e7467 |
| 3 | Spec author full draft | SHARED-EMPTY-007: withhold the fix when the `;` stands in a conditional group the gap opens | Accept as internal | Rare input class (`sdd/policy.md`, *Code-fix coverage*); output equals `main` | Withholding for a rare class; output unchanged from `main` | 83e7467 |
| 4 | Skeptic | Widen SHARED-EMPTY-007 (03-skeptic.md, Internal choices 1) | Accept: withhold when the gap holds disabled text or a conditional directive whose partner is not in the gap; P stays offered; Q moves to the negative example | Refuse by cause, rare class | Withholding for a rare class; output equals `main`; Q was not a maintainer answer | 60d3b7c |
| 5 | Skeptic | Architecture finding: fix and formatter decide the conditional-gap semicolon differently | Fix part refused by cause in this run (row 4); formatter part is a follow-up (pre-existing, run does not depend on it) | `findings.md`, Architecture findings | Formatter unchanged in this run | 60d3b7c |
| 6 | Skeptic | Text removal of the semicolon has one owner (`DeclarationClosingBraceSemicolonRemovalTransform`) | Constraint for the implementer: reuse, no restatement (FC-015) | One statement of a rule | Internal | — |
| 7 | Skeptic | Stale no-fix tests (RH5412, RH5418, formatter test summary) | Update, do not duplicate | `coverage-first.md` | Internal | — |
| 8 | Spec author amendment | 04-spec-author.md reading 1: does answer 3A's column rule apply to a comment behind the semicolon (`} // note⏎; // tail` in a namespace → `    class H; // note⏎    // tail`)? | Yes — answered pattern of 3A (and 2A: no blank line) | 3A's reason (start at the converted declaration's column, as formatting does) gives exactly one column; 2A excludes the blank line | Answered pattern; listed in PR Review notes | 60d3b7c |
| 9 | Spec author amendment | 04-spec-author.md reading 2: SHARED-EMPTY-008 also withholds in documentation mode `None` | Accept | Follows 1B's wording (`///`, `/** */` by text); withholding for a rare class in a rare mode | Withholding a fix for a rare class (`sdd/policy.md`, Code-fix coverage); output equals `main` | 60d3b7c |
| 10 | Spec author amendment | Accept change doc | Accepted (status set by the spec author at the lead's request, 60d3b7c) | Skeptic ran; amendment written; all output questions answered | Internal | 60d3b7c |
| 11 | Test implementer | Spec example S: `#pragma warning disable CS0168` in the gap at the end of the file — does its line break stay? | Yes, kept as written | Answered pattern of 2A (gap trivia stays as written; the directive's end-of-line is part of the directive) | Answered pattern; listed in PR Review notes | 32505c5 |
| 12 | Implementer | 06-implementer.md item 2: `    } // note⏎    ; }` — SHARED-EMPTY-006 *Behind the semicolon* would indent the enclosing scope's `}` to the declaration's column, where formatting puts it one level out | Withhold the fix when the token the removal puts at a line start is a closing brace (rare class); spec author adds it to the withholding requirement as a negative example, test implementer pins it, implementer adds the cheap guard | Rare input class: refuse, never model the enclosing scope's indentation (`sdd/policy.md`, Code-fix coverage); 3A's reason does not reach a closing brace | Withholding for a rare class; output equals `main` | 29151d6, 2eabcfd, f4d6d1d |
| 13 | Implementer | 06-implementer.md item 1: *Code owners* row of `formatter/structural-transforms.md` does not name `EmptyTypeDeclarationSemicolonAnalysisUtilities` | Revised: leave the row unchanged (07-spec-author.md option a) | `EveryTypeIsCodeOwnerOfAtMostOneSpec`: the utility already owns the SHARED-EMPTY spec; the transform still owns FMT-STRUCT-031 and calls the shared code | Internal | 29151d6 |
| 14 | Auditor (round 1) | 12-auditor.md #4: fourteen RH5412 expected values follow answers 2A/1B without a recorded row | Recorded here as answered patterns: the tests 12-auditor.md lists under #4 follow 2A (gap trivia stays as written, no blank line, no relocation) or 1B (documentation comment in the gap: no fix) | Each reason gives exactly one output | Answered patterns; listed in PR Review notes | 27b7de4 |
| 15 | Auditor (round 1) | 12-auditor.md #1: SHARED-EMPTY-009 guard depends on documentation mode (comment between `;` and `}`) | Repair: the guard decides by everything between the `;` and the next token in every mode (cheap check, same requirement); pin the three inputs in all three modes; fix the method summary (FC-031). `; /// x⏎}` stays offered | Same requirement (SHARED-EMPTY-006/-009); mode-independence is FC-040 | Brings code back to the run's requirements | 221254c, ebc6b3e, afcd24e |
| 16 | Auditor (round 1) | 12-auditor.md #2: `#region`/`#endregion` in the gap withholds via the unsupported-syntax check asked about the wrong node | Name the region-in-gap withholding in the SHARED-EMPTY spec as a rare class (output equals `main`), retag the test; no change in the code's output | Rare class; asking about the rebuilt node would offer a fix, a visible change not asked | Withholding for a rare class; output equals `main` | 221254c, ebc6b3e, afcd24e |
| 17 | Auditor (round 1) | 12-auditor.md #3: column rule fails when the declaration's first line does not begin with the declaration (`namespace N { class A⏎…⏎; class E;`) | Refuse by cause: withhold the fix in that class when the removal puts code at a line start (spec author states the cause; test pins it; guard reuses the existing line-begins-with-member check) | Rare class; 3A's reason gives no single output there | Withholding for a rare class; output equals `main` | 221254c, ebc6b3e, afcd24e |
| 18 | Repair round 1, spec author | SHARED-EMPTY-009 cells N, O, P (`; /* x */ }`, `; /** x */ }`, `; /// x⏎}` behind a gap comment): new output question or answered pattern? | Answered pattern of 3A (column of what the removal puts at a line start) and 2A; not added to *Visible output changes* | 3A's reason gives one column; 13-spec-author.md shows outputs | Answered pattern; listed in PR Review notes | 221254c |
| 19 | Repair round 1, implementer | 15-implementer.md scope 1: `LineBeginsWithMember` made a public shared helper | Accept | Reuse of the one owner, as decision 17 asked | Other caller unchanged | afcd24e |
| 20 | Repair round 1, implementer | 15-implementer.md scope 2: SHARED-EMPTY-010 withholds by directive kind, not via the unsupported-syntax check | Keep | SHARED-EMPTY-010 states the cause by directive kind; output equals before | Output unchanged (withheld, as on `main`) | afcd24e |
| 21 | Repair round 1, spec checker | 17-spec-checker.md finding 1 (rule specs miss SHARED-EMPTY-010/-011); also complete the structural-transforms Why list? | Repair both (text only), in round 1 | Same requirement set; completeness of one list | Text only | 8375b5f, 8069e50 |
| 22 | Audit of repair round 1 | 20-auditor.md #6: three expected values follow answered patterns without a row (SHARED-EMPTY-011 positive example; `VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix`; SHARED-EMPTY-010 positive example D) | Recorded here as answered patterns of 2A (gap trivia stays as written) and 3A (column of what follows) | Each reason gives one output | Answered patterns; listed in PR Review notes | 0cb6436 |
| 23 | Audit of repair round 1 | 20-auditor.md #5, repeats the class of #1 (documentation-mode dependence of a documentation comment behind the `;`): architecture finding | Refuse the class by its cause: withhold the fix when a documentation comment (`///` or `/**`, by text as in SHARED-EMPTY-008) stands behind the semicolon on its line and the removal would put it at a line start — in every mode, at end of file or not. This reverses decision 18 for cells O and P (now withheld; N `/* x */` stays offered). Routed: spec author → test implementer → implementer; not a repair round | `findings.md`: a repeated class is refused by cause, not repaired per cell; decision 18 was the lead's pattern reading, not a maintainer answer | Withholding for a rare class; output equals `main` | 3ee2ba7, 1407948 |
| 24 | Architecture refusal, spec author | SHARED-EMPTY-012 (3ee2ba7) conditions on the removal putting the comment at a line start; `} /* note */; /** x */ class E;` stays on an unverified path | Refuse by cause alone: any documentation comment between the `;` and the next token on its line withholds the fix, in every mode; `} /* note */; /// x` now withheld too | Refuse by the cause, not the cells; removes the unverified path | Withholding for a rare class; output equals `main` | 3ee2ba7, 1407948 |
| 25 | Architecture refusal, implementer | 23-implementer.md reading: the -012 check stops at the first line-break trivia, so `; /* a⏎b */ /// x` is withheld | Accept | Same result in every mode; rare; output equals `main` | Withholding for a rare class | 8fd3ec3 |
| 26 | Audit of the refusal | 26-auditor.md #8: three expected values without a row: end-of-file `; // x` → `    class D; // note⏎    // x`; `; //// x` → `    //// x`; `; /**/ class E;` → `    /**/ class E;` | Recorded here as answered patterns of 3A (column of what follows) and decision 8 | Each reason gives one output | Answered patterns; listed in PR Review notes | 55549e2 |
| 27 | Audit of the refusal | 26-auditor.md #7: SHARED-EMPTY-012 and the summary of `HasDocumentationCommentBehindSemicolon` do not state decision 25 (read up to the first line-break trivia) | Text cleanup after a passing audit: spec author states it in SHARED-EMPTY-012 (and the change doc where it lists withheld inputs); cleaner fixes the summary; prove with `scripts/verify-text-only.sh --base ccd5db9 --head worktree` | `lead.md` section 7, comment/doc findings after a pass | Text only | 0b00f61, b74b868 |
| 28 | Text cleanup | 27-spec-author.md suggests pinning new SHARED-EMPTY-012 examples U and V in tests | Not pinned in this run | SHARED-EMPTY-012 is covered; U and V outputs checked with apply-fix (Parse, LF/CRLF); a test after the passing audit would be a compiled change requiring a re-audit for a rare reading | Withholding (U) equals `main`; V follows answered patterns 2A/3A | 0b00f61 |

## Follow-up candidates

- RH5404-004 and RH5110-005 withhold their fixes for trivia between `}` and `;`; whether they follow the formatter there is the same question for rules #2066 does not name (01-spec-author.md, question 1 B, carries inputs/outputs). Note from 26-auditor.md: the public Core predicates `PutsWhatFollowsSemicolonAtLineStart` and `PutsContainingClosingBraceAtLineStart` are correct only together with the SHARED-EMPTY-012 check; a new caller must apply it too.
- Formatter defect outside #2066: an empty type whose `;` stands in `#if X⏎;⏎#else⏎;⏎#endif` is formatted to `class B;⏎#if X⏎;⏎#else⏎#endif`, which does not compile in a build that defines `X` (contradicts FMT-STRUCT-031) — 02-spec-author.md. Extended by 03-skeptic.md (Follow-up candidates, h01–h05, including a type with members, h04): removing the semicolon behind a conditional boundary breaks another build. Safety-rail defect on `main` only: file as `bug`, name first under PR Review notes.

## Worklist / next step

- Done: 01-spec-author.md (shape question).
- Answered: batch 1 (1A, 2A).
- Done: 02-spec-author.md (spec written, 83e7467); change doc Draft.
- Open output questions for batch 2 (before the test implementer): 02-spec-author.md question 2 (code behind the semicolon after a `//` comment: column of `class E`).
- Done: 03-skeptic.md (output question; 51d145e).
- Answered: batch 2 (1B, 2A, 3A). Was: 1 doc comment in the gap (A offered as answered / B withhold, rec. B), 2 escalation 10 (A not declared rec. / B declare whole gap / C conditional only, own change), 3 column of code behind the semicolon (A as formatter / B withhold, rec. A; neighbours d0–d2 checked with format.sh in /tmp/lead2066q).
- Done: 04-spec-author.md (amendment, change doc Accepted, 60d3b7c).
- Done: 05-test-implementer.md (32505c5): 27 fix tests x LF/CRLF red as expected (fix withheld), no-fix tests green; architecture 282/282.
- Done: 06-implementer.md (b3e92b6, 6109c47): handed-over tests green; analyzer 14948, formatter 9152, core 1006, architecture 282 pass.
- Done: 07-spec-author.md (29151d6): SHARED-EMPTY-009.
- Done: 08-test-implementer.md (2eabcfd): SHARED-EMPTY-009 tests, withholding side red as expected.
- Done: 09-implementer.md (f4d6d1d, ed42bf5): all tests green.
- Done: 10-cleaner.md (97fffdd): clean, Release 0 warnings.
- Done: 11-spec-checker.md (454f6d2): consistent, no findings.
- Done: 12-auditor.md (27b7de4): findings #1–#4 on head dd23b8a, base 962b685. Audited SHA (round 0): dd23b8a.
- Repair round 1 (decisions 15–17): spec author 13 (done, 221254c: SHARED-EMPTY-010, -011) → test implementer 14 (done, ebc6b3e/7dfe7b0: 12 red as expected) → implementer 15 (done, afcd24e/f7295f4: all green) → cleaner 16 (done, 32c1245: clean) → spec checker 17 (finding 1, repaired by 18-spec-author) → spec checker 19 (done, bfd8977: consistent) → auditor 20 (done, 0cb6436: #5 architecture, #6 text) → validator.
- Audited SHAs: dd23b8a (round 0), 0923017 (repair round 1).
- Architecture refusal (decisions 23, 24): spec author 21 (done, 3ee2ba7/1407948: SHARED-EMPTY-012, applies only with non-whitespace gap trivia; PR must not list O and P as answered patterns) → test implementer 22 (done, 7228983/1f554cc: 42 red as expected) → implementer 23 (done, 8fd3ec3: all green; process note: the lead's prompt carried a suggested guard shape, which the implementer flagged) → cleaner 24 (done, 45b0aab: clean) → spec checker 25 (done, 6eeaf20: consistent) → auditor 26 (done, 55549e2: pass, text cleanup #7, #8) → text cleanup (spec author 27 done 0b00f61, cleaner 28 done b74b868, text-only proof PASS vs ccd5db9) → validator 29 (done, e1e6044: pass on 8ae2bff).
- Next: publish — issue manager for follow-up candidates, note, delete sdd/work, trigger commit, PR body, ready.
- Audited SHA (final): ccd5db93a16875a88b3cc4c201e6dbbc94b86088.
- Then: cleaner, spec checker, (merge main), build, auditor, validator.
