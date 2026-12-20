# Run: async-arrow-join

- Issue: thoenissen/Reihitsu#2098 — `agent-filed` (goals are proposals). Labels: enhancement, formatter. Milestone 1.9.0.
- Branch: `claude/inspiring-mendel-5lwvta` (session-designated). Draft PR: #2376.
- Slug: `async-arrow-join`.
- Lane: behavior change — the issue requests changed formatter output (a wrap on either side of the `=>` of an async expression body that FMT-STRUCT-025 keeps, for a return type that is an alias or custom task type) and names an output question.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager only if candidates are marked `issue`.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (fbb4eb8): every wrap at the `=>` stays as written (only the missing final newline was added). The goal does not hold yet; the run goes on.

## Clarifications

The issue's only comment, under the maintainer's account, records "answer A (join)" from a 1.9.0 question round, but carries the agent footer, so by `sdd/policy.md`, *Issue intake*, it is agent text, not a maintainer clarification. The output question is therefore still asked in this run (before the test implementer); the comment is mentioned to the maintainer.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Audited SHA

(none yet)

## Next step

Waiting for the maintainer on the shape-question batch (01-spec-author.md, questions 1 and 2); then continue or re-spawn the spec author with the answers for the full draft.
