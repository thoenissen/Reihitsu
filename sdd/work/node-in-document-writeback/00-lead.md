# Lead — node-in-document-writeback

- Issue: thoenissen/Reihitsu#1521 — `agent-filed` (goals are proposals), labels `enhancement`, `formatter`; milestone 1.8.0; no comments.
- Branch: `claude/adoring-turing-azn35h` (session-designated). Draft PR: thoenissen/Reihitsu#2224.
- Slug: `node-in-document-writeback`.
- Lane: **behavior-change** — the issue requests changed formatter behavior of a node-level entry point (`FormatNodeInDocumentAsync`) and names a change doc as required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Intake check: none. The issue's input is a direct call of `FormatNodeInDocumentAsync` / the context entry point; no repository script (`format.sh`, `apply-fix.sh`) runs that input. The skeptic keeps the premise check, including reachability (`sdd/policy.md`, *Supported inputs*) — the issue itself says it has not been checked whether a code fix passes such a target.
- Maintainer clarifications: none.

## Maintainer answers

- Q1 (RH5403 fix, statement not starting its line): the maintainer picked no option and stated a rule instead: braces belong under the `if`, and for `else if` under the `else`; so `main` is wrong only for `else if`. Asked whether a formatter change makes sense. Asked back with concrete outputs; the maintainer answered **1A, 2A**:
  - 1A (rule confirmed): for the RH5403 fix's statement that does not start its line, only `else if` changes — its braces and body go under the `else` (braces in column 8 in the example; body one level deeper), exactly as whole-document formatting already places them. `a++; if (a > 0) { a--; }`, `while (b) if (a) { … }`, and `L: if (a) { … }` keep `main`'s output: braces under the `if` keyword (columns 13, 18, 11), body one level deeper than the braces.
  - 2A: whole-document formatting should also put the braces under `if` for `while (b) if (a) { … }` (today column 12) and `L: if (a) { … }` (today column 8); this is a follow-up issue, not this run. This run changes only `else if`.
  - Consequence: options A/B/C of the original question 1 are all superseded; the issue's member-body example (`void M() { … }` as target) and the "line break in front of the target" (option B) are not requested.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author for the full draft? | Fresh agent | Its context growth is 130k with a cold cache (last response >5 min ago), above the ~50k cold threshold | Process only | — |
| 2 | spec author | Rewording FMT-PIPE-017 vs a new requirement for the `else if` target | New requirement FMT-PIPE-036; FMT-PIPE-017 names the exception | Keeps the general first-token rule intact and the exception testable on its own | Spec structure only; the output is answer 1A | 37ded60 |
| 3 | spec author | How the `else` column reaches the phases | New input fact *Else column* in FMT-PIPE-024 for `FormatNodeInDocumentAsync`; reusing the first-token column rejected (it would break lines aligned to an anchor on the condition line) | Smallest statement that gives exactly answer 1A | Internal mechanism | 37ded60 |
| 4 | spec author | Change FMT-BREAK-002? | Leave unchanged | Its conflict with FMT-PIPE-018 concerns only a member-body target that no caller passes (`sdd/policy.md`, *Supported inputs*) | No caller reaches it | 37ded60 |
| 5 | spec author | Answered-pattern cases of answer 1A (braces under the `else`) | (a) `else if … else` chain: the trailing `else` and its block go under the first `else`; (b) an `else` behind other code on its line: braces go under that `else` (column 19 in the example); (c) `else /* c */ if (y) { … }`: braces under the `else`; (d) a condition line aligned to an anchor keeps its alignment | Each follows from "braces under the `else`" with exactly one output | Covered by answer 1A as an answered pattern (`maintainer.md`) | 37ded60 |
| 6 | spec author | Context entry point (FMT-PIPE-018) for the `else if` target | Left undecided by FMT-PIPE-036's coverage sentence | No caller reaches it | No caller reaches it | 37ded60 |

## Follow-up candidates

- Whole-document formatting: braces of an `if` that does not start its line — `while (b) if (a) { … }` (braces today in column 12) and `L: if (a) { … }` (today column 8) — should stand under the `if` keyword, as the RH5403 fix writes them. Carries the maintainer's answer 2A of this run (decided, not an open question). Source: 00-lead (Maintainer answers).

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit fb6daff). Output question 1 (RH5403 fix, statement that does not start its line; options A/B/C) asked as the run's first batch.
- 02-spec-author: spec written (37ded60). Change doc `sdd/changes/2026-12/else-if-target-under-else.md` (Draft). Lane check confirmed behavior-change.
- Open output question for the batch before the test implementer: `else // c` + `if (y) { … }` on its own line below the `else` (A: unchanged, braces under `if`, recommended; B: braces under `else`). Wording in 02-spec-author.md (Output questions).
- Next: skeptic (03); then the output-question batch; then accept change doc.
