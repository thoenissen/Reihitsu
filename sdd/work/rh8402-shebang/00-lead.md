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
| 1 | Skeptic | `#!` line, then `/* Copyright (c) Old Corp. */ code;` on one line: fix offered today, withheld afterwards | Covered by the maintainer's answer (batch 1, A): the line behind `#!` is treated as the first line of any other file, where SHARED-FIX-017 withholds the fix. Listed in the change doc (change 6) and in the PR's `Review notes` | The answer's reason gives exactly this output | Answered pattern | spec author's amendment |
| 2 | Skeptic | Who owns the position the header starts at, which the analyzer and the fix both need | One shared owner, no second copy | One decision stated once (`findings.md`) | Structure only | implementer |
| 3 | Spec author, skeptic | The file's first two characters decide, not the parse options; the first line break behind `#!` is compared; the rule page stays | As recommended | An exception belongs in the spec; the comparison otherwise reports the fix's own result | No compiling file differs; convergence only | f278cb5 |
| 4 | Spec author | Accept the change doc | Accepted after the skeptic and the amendment | Every listed change is answered | Answered | spec author's amendment |

## Follow-up candidates

- `01-spec-author.md`, `06-spec-checker.md`: the CLI skips a file that starts with `#!` as one with syntax errors, because it parses without the `FileBasedProgram` feature. No damage to user code, no corpus hit, not asked for: `register`, as a sighting in `file-based-app-directive-skipped-as-syntax-error.md`.

## State

Every role up to the auditor done; audit passed at 049a34455a3658c017de180f81ea5302a08884d1. Next: validator (08), then publish (`lead.md`, section 8). No issue manager: no candidate marked `issue`.
