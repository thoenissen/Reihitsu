# Lead — blank-line-after-directives

- Issue: thoenissen/Reihitsu#1447 — `agent-filed` (goals are proposals).
- Slug: `blank-line-after-directives`
- Branch: `claude/great-turing-5xpt4z` (session-designated); draft PR thoenissen/Reihitsu#2165.
- Lane: **behavior change** — the issue asks for changed code-fix output (where the RH5002/RH5008 and other SHARED-STMT-004 fixes put the blank line when directives stand in the gap) and a new requirement in `sdd/specs/shared/statement-blank-lines.md`; a visible output change needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

Ran on `main` (f487f27) with `scripts/apply-fix.sh RH5002` over the issue's example and the variant from the issue comment (empty `#if X`/`#endif` group, then `// note`, then `if`), LF and CRLF: the fix inserts the blank line above `#if` in all four arms. The goal does not hold yet; the run goes on. No accepted change doc decides the directive placement for SHARED-STMT-004 (searched `sdd/changes` for the requirement and the placement).

## Clarifications (summarized)

- The only issue comment is agent text (Claude Code footer), not a maintainer clarification: it reports that the placement is owned by `BlankLineCodeFixUtilities.InsertBlankLineBefore(root, token, behindLeadingDirectives)`; statement base rules (RH5001–RH5019, RH5021, RH5029) pass `false` (blank line above the directive), RH3208 and RH5030 pass `true` (after the last directive, SHARED-AFTERBRACE-001). It proposes one placement for every caller and notes that this changes visible output for the base rules, so it needs the maintainer's answer.

## Maintainer answers

Batch 1 (before the test implementer), answered "as recommended" = 1A, 2A, 3A, 4A, 5B:
1. RH5002, behind a conditional group following the previous statement (incl. empty `#if X`/`#endif`): **A** — blank line behind `#endif`, above the comment.
2. RH5002, behind an `#endif` that closes the branch the previous statement stands in: **A** — blank line behind `#endif`, not inside the `#else` branch.
3. RH5002, inside the branch an `#if` opens: **A** — blank line directly behind `#if !NEVER`.
4. RH5008, behind a conditional group: **A** — same as 1.
5. RH5002, gap whose first own-line trivia is a comment and that holds a directive later (`a++;` / `// first` / `#if NEVER … #endif` / `// second` / `if`): **B** — unchanged from `main`, blank line above `// first`. Reason given: matches whole-document formatting, clears RH5020 on `// first`, one blank line whichever fix runs first. A trailing comment on the previous statement's line does not count as such a comment (both readings agreed there: blank line behind the directive).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | New requirement or a bullet in SHARED-STMT-004 | New requirement SHARED-STMT-006; SHARED-STMT-004 points to it; SHARED-AFTERBRACE-001 unchanged; no rule page change | Own reason; rule pages show no directive | Spec structure only; the outputs are asked as output questions | 1b7722f |
| 2 | spec author 03 | Change doc accepted? Case renumbering; `a++; // t` + directive variant added to case 1 | Accepted (6dd6842). Old case 4 dropped (answered B, no change), RH5008 is now case 4. The trailing-comment variant was shown to the maintainer in question 5 as the other side of the boundary with the behind-directive output and answered with it | Skeptic ran, its corrections written, answers carried in | Variant's output was shown in batch 1 | 6dd6842 |
| 3 | spec author 03 | Keep or drop the `behindLeadingDirectives` flag | Implementer's choice: kept; base passes `IsFollowedByDirective(firstToken.LeadingTrivia)` | Internal structure; outputs fixed by spec | No output depends on it | 75c3bec |
| 4 | auditor | Pre-existing wrong summary of `BlankLineCodeFixUtilities.TryInsertBlankLineBefore` (says every comment stays below the blank line; a comment between two directives stays above it) | Adjacent comment fix, routed to the cleaner, proven with verify-text-only against the audited SHA | File already changed by the run, comment only | Comment text only | 915c7be |

## Follow-up candidates

- RH5011 with a trailing comment on the `break` line and a directive directly below it: the fix puts the blank line directly in front of `#if X`; the formatter changes nothing (FMT-BLANK-006). Carries an open output question (A: not reported; B: blank line behind `#endif`). Source: `01-spec-author.md`.
- (Case 4 answered B, so this holds) RH5030 on `}` / `// first` / `#pragma …` / `// second` / `if` keeps the blank line behind the directive while the formatter and RH5002 put it above `// first`. Source: `02-skeptic.md`.

## State

- Last step: skeptic 02 (846742c): verdict output question on case 4 (A draft vs B unchanged, B recommended); cases 1-3, 5 fine. Draft claims to correct whatever the answer: SHARED-STMT-006 Why (fix = formatter) and the change doc's rejection reasoning (FMT-BLANK-016 in both shapes) are false for case 4.
- Batch 1 answered. Spec author 03 done (6dd6842): SHARED-STMT-006 limited to gaps a directive opens; change doc Accepted. Note: change-doc case numbers now differ from the batch-1 question numbers (RH5008 = change-doc case 4).
- Test implementer 04 done (224bf54): 23 methods, 39 of 44 cases red before the fix (blank-line placement only), 5 comment-opened cases green and must stay.
- Implementer 05 done (75c3bec, cba2712): 2 files, +10/-3; focused 115/115, analyzer 14011/14011, architecture 282/282.
- Cleaner 06 done (58e5a4f): clean, Release 0 warnings.
- Spec checker 07 done (ebb5404): consistent, no findings.
- Auditor 08 (f4c0943): pass, no findings, one comment-only hint. **Audited SHA: 7db82014ab662fbd39f0659afc164bb7532adb15** (base f487f27).
- Cleaner 09 (915c7be): comment fixed; TEXT-ONLY PROOF: PASS vs 7db8201 (xml-doc impact 1 file). No re-audit needed. Diff vs audited SHA beyond sdd/work and notes = only that comment.
- Validator 10 (cf5dc86): pass, full default set green, line-count rows 18/18.
- Next: issue manager (11) with both follow-up candidates, then publish.
