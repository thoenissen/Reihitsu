# Lead — playground-large-input-latency

- Issues: thoenissen/Reihitsu#2090 (keystroke cost in a 1000-line input), thoenissen/Reihitsu#2091 (Format blocks the page on a 1000-line input). Both `agent-filed`: their goals, "Done when" items, and prescribed approach are proposals.
- Slug: `playground-large-input-latency`
- Branch: `claude/sleepy-ptolemy-ucfmjw` (designated by the session)
- Draft PR: #2213
- Lane: **bug-fix** (both issues). Each asks to make an existing Playground path faster without changing any output; the change is expected in production paths under `src/Reihitsu.Playground/` with no change doc. Both issues propose `Lane: bug-fix`. They share a component (the Playground page and its highlighting/format flow) and the maintainer batched them at triage (2026-12-05), so no split was proposed.
- Roles run: skeptic (premise check), test implementer (reproduction), implementer, cleaner, spec checker, auditor, validator; issue manager before publishing when follow-up candidates exist.
- Roles skipped: spec author — the bug-fix lane runs it only for a clarification; none is open at the start.

## Intake check

- #2090, #2091: no intake check. The goal is a per-key and per-Format latency in a browser running the published Playground; no repository script (`format.sh`, `apply-fix.sh`) runs that input. The skeptic keeps the premise check.

## Maintainer clarifications

- Both issues carry one triage comment under the maintainer's account with the agent footer, so it is agent text by `sdd/policy.md`, *Issue intake*. It records the triage result: milestone 1.8.0 and one run for both issues. No clarification of the goals.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

(none yet)

## Worklist / next step

- Claimed (empty commit pushed, draft PR #2213), `scripts/prepare.sh` green.
- Next: spawn the skeptic for both issues.
