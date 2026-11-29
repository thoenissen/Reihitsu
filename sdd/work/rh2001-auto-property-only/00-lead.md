# Lead — rh2001-auto-property-only

- Issue: thoenissen/Reihitsu#1299 — `agent-filed` (goals are proposals; its *Decision* section records maintainer answers from an earlier round, see below)
- Slug: `rh2001-auto-property-only`
- Branch: `claude/intelligent-heisenberg-oxde5c` (session-designated); draft PR #2035
- Lane: **behavior change** — the issue narrows which properties RH2001 reports (field-keyword properties only when an auto-property can replace them without losing logic; attributed properties exempt). That changes diagnostics and needs a change doc. Bug part (attributed properties reported against the rule page) is covered by the wider lane.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Maintainer clarifications (from the issue's Decision section, summarized)

- Earlier output round (issue #1251, Q4, option A, maintainer 2026-10-20): RH2001 should report a property that uses the `field` keyword only when the property can be replaced by an auto-property without losing any logic.
- Same round, Q5, option A: properties decorated with attributes are exempt, as the RH2001 rule page already states.
- Issue lists instances: `int P { get => field; set => field = value * 2; }` not reported; `int Other { get => field; }` and `int Plain => field;` reported only when an auto-property replaces them without losing logic; `[field: NonSerialized] private int Cache { get; set; }` not reported; `int Q { [ExcludeFromCodeCoverage] get; set; }` not reported.

## Maintainer answers

(none yet in this run)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step finished: claim, prepare.sh (SDK 11.0.100 installed)
- Next: spawn spec author
