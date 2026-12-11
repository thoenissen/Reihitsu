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

## Follow-up candidates

- Whole-document formatting: braces of an `if` that does not start its line — `while (b) if (a) { … }` (braces today in column 12) and `L: if (a) { … }` (today column 8) — should stand under the `if` keyword, as the RH5403 fix writes them. Carries the maintainer's answer 2A of this run (decided, not an open question). Source: 00-lead (Maintainer answers).

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit fb6daff). Output question 1 (RH5403 fix, statement that does not start its line; options A/B/C) asked as the run's first batch.
- Answer 1A, 2A received. Next: fresh spec author (02) for the full draft; then skeptic.
