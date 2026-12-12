# Lead — kept-part-leading-comments

- Issue: thoenissen/Reihitsu#2181 — "RH5404: Comments in front of a kept part keep their layout". Labels: enhancement, analyzer, formatter, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/determined-planck-f2dywb` (session-designated). Draft PR: #2277. Claim commit pushed.
- Slug: `kept-part-leading-comments`.
- Lane: **behavior-change** — the issue asks for changed output of the layout code fixes (comment lines in front of a kept part). Related accepted change doc: `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` (thoenissen/Reihitsu#2169).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

`scripts/apply-fix.sh RH5404` on `main` (dc12bb4), fixtures in `/tmp/intake2181`:
- `class K { /// <summary>x</summary> int _a; }` (members on own lines, `}` behind the last member): the fix spreads the one-line doc comment over three lines (`/// <summary>`, `/// x`, `/// </summary>`); two-member variant: both comments spread. LF and CRLF alike.
- Result: the goal does not hold yet — the run goes on.

## Maintainer's clarifications

- Triage comment (agent footer, so agent text, not a maintainer clarification): milestone 1.8.0; #1140 runs after this one since both touch the RH5403/RH5404 code-fix providers.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## State

- Audited SHA: —
- Last step: claim, intake check.
- Next: spec author (01).
