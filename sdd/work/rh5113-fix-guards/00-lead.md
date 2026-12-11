# Lead — RH5113 fix guards

- Issue: thoenissen/Reihitsu#1777 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer. Milestone 1.8.0. No comments, so no maintainer clarifications.
- Slug: `rh5113-fix-guards`
- Branch: `claude/focused-thompson-bmf3ws` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2222
- Lane: behavior-change — the issue asks to change a visible output (whether the RH5113 code fix is offered) that `sdd/specs/analyzer/RH5113.md` (RH5113-004) currently decides; a changed requirement needs a change doc.
- Roles: spec author → skeptic → (output-question batch) → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5113` on `main` (962b685) over two fixtures (LF and CRLF):

- `int /* c */ _a` + newline + `;` inside a class: `no-fix-offered`.
- the same declaration without the comment in a file whose method `M(` is unclosed: `parse-error` (the runner does not run fixtures with a syntax error, so this case is only checkable by a test).

The goal does not hold yet; the run goes on.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step finished: spec author (01-spec-author.md, commit cd59e8c): change doc written, Status Draft; two output questions (1: refused shapes; 2: syntax-error file, with a cheap skipped-token gap guard departing from the issue's "delete both guards"). Lane check confirmed behavior-change.
- Next: skeptic, then the output-question batch.
