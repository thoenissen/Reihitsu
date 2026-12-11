# Lead — elastic-trivia-code-fixes

- Issue: thoenissen/Reihitsu#2194 — "Code fixes: nodes built with SyntaxFactory carry elastic trivia that a second formatter re-lays". Labels `analyzer`, `maintenance`, `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/hopeful-ramanujan-pqcec9` (session-designated). Draft PR: #2247.
- Slug: `elastic-trivia-code-fixes`.
- Lane: **bug fix**. Reason: the issue reports an observed-versus-expected difference (a fix's cleanup re-lays trivia outside the changed node: outdented directives, re-indented comment lines, emptied whitespace-only lines, `\n` in a CRLF document), confirmed for RH2001 and suspected for other fixes that build tokens with `SyntaxFactory`. A candidate shown unaffected ends as a test only, which the bug-fix claim covers.
- Roles: skeptic (premise and reachability, candidate enumeration) → test implementer (reproductions per candidate, LF and CRLF) → implementer → cleaner → spec checker → auditor → validator. Spec author: skipped unless a clarification is needed (bug-fix lane).
- Intake check: no single scripted input — the issue names a class of candidate fixes without a concrete input per fix, so no script runs its input at intake. The skeptic keeps the premise check and the test implementer reproduces per candidate.
- Maintainer clarifications: none. The only comment is an agent triage note (milestone 1.8.0, own run).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step finished: claim, lane claimed.
- Next step: skeptic → `01-skeptic.md`.
