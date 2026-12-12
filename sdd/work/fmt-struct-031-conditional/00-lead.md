# Lead — fmt-struct-031-conditional

- Issue: thoenissen/Reihitsu#2239 — `agent-filed` (goals are proposals), labels `bug`, `formatter`.
- Branch: `claude/upbeat-meitner-p5mjag` (session-designated). Draft PR: thoenissen/Reihitsu#2262.
- Slug: `fmt-struct-031-conditional`.
- Lane: **bug-fix**. Reason: the issue reports an observed-versus-expected difference — the formatter's output no longer compiles in the build that defines the conditional symbol — against unchanged requirements (FMT-STRUCT-031 with FMT-STRUCT-017 and FMT-PIPE-003). The spec author runs only to state the condition in FMT-STRUCT-031 (a clarification); no change doc expected.
- Roles: spec author (clarification) → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Maintainer clarifications: the only comment is an agent triage comment (milestone 1.8.0, own run); no maintainer clarification.

## Intake check

`scripts/format.sh` on `main` (c20d397), fixtures in `/tmp/intake`: the first input of the issue, h01, and h04 reproduce the issue's "Today's output" exactly. The goal does not hold yet; the run goes on.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Last step: claim, lane, intake.
- Next: spawn spec author (clarification of FMT-STRUCT-031).
