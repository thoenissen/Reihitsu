# Run rh8402-shebang

- Issue: thoenissen/Reihitsu#2515 — `agent-filed` (goals are proposals). Branch `claude/cool-goodall-fmvbye`.
- Intake check: none. No repository script runs the input (`scripts/apply-fix.sh` answers `parse-error` for a file-based program); the skeptic keeps the premise check.
- Lane: behavior-change. The issue names an output question (header behind `#!`, or no fix) and changes what RH8402-003/-005 demand.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. None skipped.
- Maintainer clarifications: none. The one issue comment carries the agent footer; it places the issue before #2516, which changes the same fix and is not part of this run.

## Maintainer answers

- Batch 1 (`01-spec-author.md`, question 1): option A, with every neighbouring case as shown there. The header stands on the line behind a `#!` line that starts the file; the analyzer accepts it there and the fix writes it there; the line behind `#!` is treated as the first line of any other file is today. `#!` is the only line the header moves behind; a file that starts with `#:` is unchanged.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next: spec author's full draft (continued agent), then the skeptic.
