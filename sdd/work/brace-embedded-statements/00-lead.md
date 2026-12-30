# Run: brace-embedded-statements

- Issue: thoenissen/Reihitsu#2412 (`agent-filed`: goals are proposals; its one comment carries the agent footer and is agent text too).
- Slug: `brace-embedded-statements`; branch `claude/compassionate-faraday-9z3ovu`; draft PR 2546.
- Lane: `behavior-change` — the formatter's output for a common shape changes, and the issue names three output questions.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.
- Intake check: the goal does not hold on `main` (`b670827`): `scripts/format.sh` on the issue's input gives the unbraced line-break layout of FMT-BREAK-073 and FMT-BREAK-074, as the issue states.

## Maintainer clarifications

The accepted change doc `sdd/changes/2026-12/embedded-statement-lines.md`, *Braces for loop and resource bodies are a separate change*, records that the maintainer left to this change whether the bodies are braced, what happens to a `using`, `lock`, or `fixed` nested directly in one of the same kind, and the scope of RH5405; the layout of #2250 has to hold regardless for bodies that cannot be braced.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Last step: claim, intake check. Next: spec author (shape questions).
