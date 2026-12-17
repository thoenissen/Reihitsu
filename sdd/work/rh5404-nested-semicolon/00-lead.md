# Run rh5404-nested-semicolon — lead

- Issue: thoenissen/Reihitsu#2274 — `agent-filed` (goals are proposals). Labels: bug, analyzer, agent-filed.
- Branch: `claude/admiring-volta-lwrr3k` (session-designated). Draft PR: thoenissen/Reihitsu#2322.
- Base at claim: `origin/main` 4b65ffc.
- Maintainer clarifications: none. The only comment is a triage comment carrying the agent footer (milestone 1.8.0; own run after #2181), which is agent text, not a clarification.

## Intake check

Ran `scripts/apply-fix.sh RH5404 <dir> --max-iterations 1` on `main` (4b65ffc), LF and CRLF:

- The issue's input (`class H { class I⏎    {⏎        int _x;⏎    }⏎    ;⏎}`): the fix lays out `H` and removes `I`'s semicolon. Matches the issue's "Before". The spec text RH5404-003 ("a member's body stays as written, a nested type declaration included, with a semicolon behind its closing brace") says otherwise. The goal (spec and fix agree) does not hold yet: the run goes on.
- Variant, semicolon directly behind `I`'s multi-line closing brace (`    };`): removed, the same.
- Variant with a field before `I`: removed, the same.
- Existing test `VerifyFixKeepsTheSemicolonBehindANestedClassWithMembers` (RH5404 analyzer tests) pins that the outer fix keeps the semicolon of a nested type whose own body is on one line (`class I { int _x; };`), which is itself reported.

Corpus: no semicolon behind a nested type's closing brace in this repository's `src/` or in `thoenissen/Scruffy` (heuristic scan). Rare shape; no user code is damaged (a semicolon that declares nothing; whole-document formatting removes it, FMT-STRUCT-031).

## Lane

`behavior-change`. Reason: the issue asks spec and fix to agree. The lead decided (Decisions taken, row 1) that the code's output stays and RH5404-003 (and any statement repeating it, such as RH5404-004's sentence about a nested type) changes to state it — a changed requirement, so a change doc is required (`sdd/README.md`, *When a change doc is required*), with a test that covers the chosen output. A change doc without production paths is the behavior-change lane.

Roles: spec author → skeptic → test implementer → (implementer only if a new test fails) → cleaner → spec checker → auditor → validator.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | RH5404 fix on a nested type, with its braces on their own lines, followed by a semicolon: keep the semicolon (A, as RH5404-003's text says) or remove it (B, as the code does) | B: the code stays; the spec states what it does — the semicolon is removed when the fix lays the nested type out because it cannot keep its lines (FMT-PIPE-035), and kept when the nested type keeps its lines (boundary found by the spec author, 01-spec-author.md) | The issue recommends B; the fix then gives the result whole-document formatting gives (FMT-STRUCT-031); with A a stray `;` line remains that RH5404 no longer reports | Rare shape (no corpus hit, no damage to user code): an output question of a rare shape is the lead's (`squad/maintainer.md`); the PR lists it under Review notes with input and output | — |
| 2 | Intake | Change doc or clarification | Change doc | RH5404-003's text is changed, not only added to | Internal | — |
| 2a | Spec author | Drop the change doc as a clarification (spec author's alternative) | Keep the change doc | It records which of two readings of RH5404-003 was chosen | Internal | d1d20dc |
| 3 | Intake | Implementer | Skipped unless a new test fails | Decision 1 keeps the code | Internal | — |

## Follow-up candidates

None yet.

## Worklist / next step

- Done: spec author (d1d20dc), verdict change doc written, no output questions, no follow-ups.
- Next: skeptic on the spec diff.
