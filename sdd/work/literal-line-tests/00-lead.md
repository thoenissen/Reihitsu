# Lead — literal-line-tests

- Issue: thoenissen/Reihitsu#1330 — `agent-filed` (goals are proposals). Milestone: Backlog.
- Slug: `literal-line-tests`. Branch: `claude/funny-thompson-yu3jd8` (session-designated). Draft PR: thoenissen/Reihitsu#2396.
- Lane: **tests** — the issue asks for tests of existing behavior of `FormattingTextAnalysisUtilities.GetNonFormattableLineIndices` (Reihitsu.Core), no production change.

## Clarifications on the issue (summarized)

- An agent-written inventory comment (2026-11-16, agent footer, so a proposal, not a maintainer clarification) states that `FormattingTextAnalysisUtilitiesTests.GetStringLineIndicesReturnsLinesForAllSupportedStringVariants` already covers multi-line interpolated raw strings and single-line `u8` literals; it names as remaining a multi-line UTF-8 raw literal, and `///` / whitespace-only content lines through `GetNonFormattableLineIndices`, and calls the rest low value.
- A coordinator comment (2026-12-08) records the maintainer's decision to park the issue in the Backlog milestone; it decides no behavior.

## Intake check (on `origin/main` 9d2887a)

Fixture with a method body holding: a multi-line interpolated raw literal (`$"""`, and `$$"""`), a single-line `"..."u8`, and a multi-line UTF-8 raw literal (`"""..."""u8`), each with content lines that start with `///` (no space / two spaces) and whitespace-only or blank content lines.
- `scripts/apply-fix.sh` RH8301, RH5023, RH8302, RH8303: `no-diagnostic` under LF and CRLF for all four rules.
- Positive control (a `///<summary>` doc line and two blank lines outside any literal): RH8301 and RH5023 report and fix (`2 fixed`).
- Result: the requested behavior already holds; per the inventory comment it is not fully pinned by tests → tests lane (coverage-first decides what remains).

## Roles

- Spec author: skipped — the run adds no spec (lane table: only when the run adds one). Reopen if the skeptic or test implementer finds a spec requirement must state the behavior.
- Skeptic: runs (spec against the code; coverage-first check of the inputs).
- Test implementer: runs.
- Implementer: skipped (tests lane).
- Cleaner: runs.
- Spec checker: runs.
- Auditor: skipped (tests lane).
- Validator: runs.

## Maintainer answers

None yet.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Narrow the issue's goals (agent-filed)? | Take the skeptic's narrowing: one focused Core test of `GetNonFormattableLineIndices` for the two untested shapes (multi-line verbatim UTF-8 `@"..."u8` and multi-line raw UTF-8 `"""..."""u8`), LF and CRLF, literal expected line-index sets; drop the helper-level `///`/whitespace-content goal and the rule-level test | The helper selects lines by node kind, never by content; rule-level content skipping is already pinned by RH5023/RH8301/RH8302/RH6004 tests (coverage first) | Tests only; no output changes | — |
| 2 | Skeptic | Refuse option (close with `Refs`) vs. narrow test | Narrow test, keep `Closes #1330` | One small test closes the last real coverage gap at no production cost | Tests only | — |

## Follow-up candidates

None yet.

## State

- Last step: spec checker (04, consistent, 639741a).
- Next: validator (no auditor in tests lane).
