# Lead state — switch-section-directive-reach

- Issue: thoenissen/Reihitsu#2554 (`agent-filed`: goals are proposals), milestone 1.12.0
- Branch: `claude/happy-hopper-7falnc` (designated); PR thoenissen/Reihitsu#2556 (draft)
- Lane: `behavior-change` — a bug that damages other builds, but FMT-SWITCH-010 states today's behavior as intended (a directive nested in a statement does not block the section), so the requirement changes and a change doc is needed.
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Skipped: none.

## Intake check

The goal does not hold yet. `scripts/format.sh` on `main` (1facd33) over both inputs of the issue and an `else` variant of shape 2 braces section 1 in each:

- Shape 1: `{` is written in front of `if (b)`, `}` behind `N(1);` inside the `#if !X` group; with `X` the `}` is missing.
- Shape 2: `}` is written in front of `#if X`, so the `finally` is cut off from its `try` with `X`.
- `else` variant (`while (true) if (b) return 1;` followed by `#if X else return 2; #endif` in front of the next label): `}` is written in front of `#if X`, so the `else` is cut off. The inner `if` body is braced as well, by a different phase.

## Maintainer's clarifications

- The issue comment (carries the agent footer, so not a clarification of the goals) places the issue in 1.12.0 as a run of its own.
- Standing rule of the maintainer for the formatter's braces, also summarized in the issue: what cannot be formatted safely is not formatted; adding braces is a service, not an obligation. The maintainer does not want many rare `#if` shapes asked one by one.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

None yet.

## State

Next: spec author.
