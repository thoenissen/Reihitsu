# Lead — max-line-length

- Issue: thoenissen/Reihitsu#2227 (`agent-filed`: goals are proposals; visible outputs stay the maintainer's).
- Slug: `max-line-length`. Branch: `claude/happy-hawking-4rbffp` (session-designated). Draft PR: thoenissen/Reihitsu#2308.
- Base at claim: `94398a0`.

## Intake check

Text goals (specs `shared/configured-limits.md`, `analyzer/RH0001.md`, `cli/reihitsu-format.md`) read on `main`: no file names `maximumLineLength`, `--max-line-length`, or a `formatting` section; the CLI spec lists reading `reihitsu.json` as a non-goal. The goal does not hold yet; the run goes on.

## Lane

**Behavior change** — a new configuration setting, a new CLI option, and the CLI reading `reihitsu.json` are requested new behavior across analyzer (RH0001), CLI, formatter options, and code fixes, with a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. No role skipped.

## Maintainer answers

- 1.9.0 question round (2026-12-11, recorded on the `coordinator` branch, `sdd/work/coordinator/state.md` and `inventory/survey-1.9.0.md`), question 2, answer **A**: `reihitsu.json` gets a section `formatting` with the setting `maximumLineLength`, default 150; the CLI reads the nearest `reihitsu.json` above each file and takes `--max-line-length <n>` to override it; the code fixes read the same file the analyzers already read. The issue text restates this answer and adds: RH0001 reports an invalid value as it reports other invalid settings; no analyzer reports an over-long line; this run wraps nothing and formatted output does not change.
- Open per the issue: how the CLI reports an unreadable or invalid `reihitsu.json` where the CLI spec's existing error handling does not decide it — an output question if the spec author finds it undecided.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Spec author done (`61668ffa`, handover 01): change doc `sdd/changes/2026-12/max-line-length.md` Draft; one open output question (CLI on a nearest `reihitsu.json` that cannot give the limit: A silent 150 / B warning on stderr + 150 (rec.) / C error, exit 2). Lane check confirmed behavior-change.
- Next: skeptic (running); then output-question batch before the test implementer.
