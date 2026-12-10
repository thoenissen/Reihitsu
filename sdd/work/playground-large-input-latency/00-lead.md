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
| 1 | Skeptic | Skeptic verdict "do not make the change" for both `agent-filed` issues | Take it: drop both changes. Both issues are linked with `Refs`, not `Closes`; the skeptic's measurement (01-skeptic.md) is the run's result and goes into the PR body | #2090: page-side size-dependent cost is ~5 ms/key at 1000 lines, below the 16.7 ms frame step, and the title goal is unattainable (the required text area grows with the text). #2091: the formatter holds 80-85% of Format's blocked time; page-side work caps the gain at 15-20% and cannot make the page responsive on the single-threaded interpreted runtime | No change is made; every page output stays as on `main` | (no code commit) |
| 2 | Skeptic | Remaining bug-fix-lane roles (test implementer, implementer, cleaner, spec checker, auditor, validator) | Skip all; the diff holds only the run's note | Nothing to reproduce deterministically (latency), nothing to implement; no spec, test, or compiled file changes, so there is nothing for the spec checker to check or the validator to build. Analogous to *Not reachable* in lead.md section 4, where only the spec checker and validator remain, both without input here | No change | (no code commit) |
| 3 | Skeptic | Lane of a diff holding only `squad/notes/` | Keep the bug-fix claim; a claim may be wider than the diff (lanes.md) | The lane check admits a wider claim | Internal | - |

## Follow-up candidates

1. Playground: AOT build to cut Format time (01-skeptic.md, #2091 Follow-up candidates). Effect unmeasured; needs the `wasm-tools` workload in `deploy-pages.yml`, enlarges download and publish time; maintainer decides.
2. Process: `squad/maintainer.md` visible-surface list omits the Playground page although `sdd/specs/playground/playground.md` specifies its user-visible behavior (01-skeptic.md, #2091 Follow-up candidates).

## Worklist / next step

- Claimed (empty commit pushed, draft PR #2213), `scripts/prepare.sh` green.
- Skeptic done (01-skeptic.md, c8ee09d): do not make the change for both. Decided (rows 1-2).
- Next: issue manager with both follow-up candidates; then note, delete sdd/work, trigger commit, publish with `Refs #2090`, `Refs #2091`.
