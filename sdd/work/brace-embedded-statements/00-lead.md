# Run: brace-embedded-statements

- Issue: thoenissen/Reihitsu#2412 (`agent-filed`: goals are proposals; its one comment carries the agent footer and is agent text too).
- Slug: `brace-embedded-statements`; branch `claude/compassionate-faraday-9z3ovu`; draft PR 2546.
- Lane: `behavior-change` — the formatter's output for a common shape changes, and the issue names three output questions.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.
- Intake check: the goal does not hold on `main` (`b670827`): `scripts/format.sh` on the issue's input gives the unbraced line-break layout of FMT-BREAK-073 and FMT-BREAK-074, as the issue states.

## Maintainer clarifications

The accepted change doc `sdd/changes/2026-12/embedded-statement-lines.md`, *Braces for loop and resource bodies are a separate change*, records that the maintainer left to this change whether the bodies are braced, what happens to a `using`, `lock`, or `fixed` nested directly in one of the same kind, and the scope of RH5405; the layout of #2250 has to hold regardless for bodies that cannot be braced.

## Maintainer answers

Batch 1 (questions and options in `01-spec-author.md`); the maintainer answered all four "as recommended":

- **1A** — every unbraced body of the seven statements gets braces, whatever statement it is, a nested `using`, `lock`, or `fixed` of the same kind included.
- **2A** — an empty statement as the body gets braces like any other body; the `;` stays inside.
- **3A** — the same as for `if` and `else` today: comments never keep a body unbraced; a body stays unbraced, with today's layout, in exactly two cases: a directive between the header and the body, or an `#if` group that starts inside the body and ends behind it. 3C (escalation 10: declaring a directive between a header and its unbraced body unsupported) is declined.
- **4A** — RH5405 and RH5406 do not change; only the formatter braces these bodies.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

- Last step: batch 1 answered. Next: a fresh spec author (the first one is large and its cache is cold) writes the full draft, `02-spec-author.md`; then the skeptic, `03-skeptic.md`.
