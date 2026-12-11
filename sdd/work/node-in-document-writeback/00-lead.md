# Lead — node-in-document-writeback

- Issue: thoenissen/Reihitsu#1521 — `agent-filed` (goals are proposals), labels `enhancement`, `formatter`; milestone 1.8.0; no comments.
- Branch: `claude/adoring-turing-azn35h` (session-designated). Draft PR: thoenissen/Reihitsu#2224.
- Slug: `node-in-document-writeback`.
- Lane: **behavior-change** — the issue requests changed formatter behavior of a node-level entry point (`FormatNodeInDocumentAsync`) and names a change doc as required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Intake check: none. The issue's input is a direct call of `FormatNodeInDocumentAsync` / the context entry point; no repository script (`format.sh`, `apply-fix.sh`) runs that input. The skeptic keeps the premise check, including reachability (`sdd/policy.md`, *Supported inputs*) — the issue itself says it has not been checked whether a code fix passes such a target.
- Maintainer clarifications: none.

## Maintainer answers

- Q1 (RH5403 fix, statement not starting its line): the maintainer picked no option and stated a rule instead: braces belong under the `if`, and for `else if` under the `else`; so `main` is wrong only for `else if`. Asked whether a formatter change makes sense. Not yet confirmed: asked back with concrete outputs (confirmation of the rule, and whether whole-document formatting of `while (b) if (a)` / `L: if (a)` should follow it).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit fb6daff). Output question 1 (RH5403 fix, statement that does not start its line; options A/B/C) asked as the run's first batch.
- Next: wait for the maintainer's answer, then continue the spec author for the full draft; then skeptic (reachability of the issue's member-body example is open).
