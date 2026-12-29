# Lead — header-line-sharing

- Issues, in the prompt's order: thoenissen/Reihitsu#2252 (`agent-filed`), thoenissen/Reihitsu#2251 (`agent-filed`)
- Branch: `claude/exciting-noether-8umq23` (designated by the session); draft PR: #2539
- Lane: behavior-change. Both issues request new diagnostics of existing rules (RH5114; RH5501 and RH5503).
- Batch: both issues are the analyzer counterpart of FMT-BREAK-064 and share its mechanism (a header element sharing the line of the token in front of it).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.

## Intake check

Run on `main` at `d5716cb` with `scripts/apply-fix.sh` and `scripts/format.sh`, LF and CRLF, on the issues' inputs.

- #2252: the diagnostic goal does not hold: RH5114 reports nothing behind an extern alias directive (in the file and in a block namespace) or behind a file-scoped namespace head, and nothing is reported for `extern alias X;extern alias Y;`. The issue's "Today's output" for the formatter is outdated: the formatter now splits all of these (FMT-BREAK-064, `sdd/changes/2026-12/header-element-line-starts.md`).
- #2251: the diagnostic goal does not hold: RH5501 and RH5503 report nothing for a list behind a using directive or an extern alias directive on the same line. The formatter statement is outdated in the same way: the list already starts its own line.

## Maintainer's clarifications

None. The issue comments are agent text (triage only).

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Last step: intake check. Next: spec author.
