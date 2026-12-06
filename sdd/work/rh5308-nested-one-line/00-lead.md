# Run rh5308-nested-one-line — lead state

- Issue: thoenissen/Reihitsu#2129 — `agent-filed` (goals are proposals)
- Slug: `rh5308-nested-one-line`
- Branch: `claude/relaxed-ride-knu5g8` (session-designated)
- Draft PR: thoenissen/Reihitsu#2133
- Lane: **tests**. The issue's `Lane: docs` line is a proposal; its "Done when" requires the covering test to carry the RH5308-001 tag (a test path changes — either a new test or a tag on an existing one), so the run is claimed as tests from the start (`squad/lead.md`, section 3).
- Roles run: spec author (writes the spec change), skeptic (spec against the code), test implementer, cleaner, spec checker, validator. Skipped by the lane: implementer, auditor.
- Maintainer clarifications: the only issue comment is agent text (triage note: milestone 1.7.0, a run of its own, parallel to the formatter work); no maintainer clarification of the behavior.
- Tooling note: the session has no GitHub MCP server; the lead reads and writes GitHub through `gh api` (REST), the only access the session offers.

## Maintainer answers

- Q1 (asked after the skeptic, before the test implementer): does RH5308 report a one-line outermost conditional with a nested conditional (`var w = a ? 1 : b ? 2 : 3;`, `var v = a ? b ? 1 : 2 : 3;`)? A (recommended) not reported, as today; B reported, fix spreads it like the formatter (would become a follow-up behavior change). Answer: **A** — not reported, as today; the spec states it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane: issue proposes docs | tests | "Done when" needs a tagged covering test | Lane choice is internal | claim |
| 2 | Skeptic | RH5308-001 sentence on nested one-line conditionals inside a multi-line one says "nested in a branch" | Tighten to a conditional that is itself the `true` or `false` branch (also RH5308-001 second sentence / RH5308-002 where they say the same) | Code and existing tests treat a conditional inside parentheses, an argument, or a lambda within a branch as its own outermost conditional | Spec wording matches today's behavior; no output changes | 21dc9c3 |
| 3 | Skeptic | New RH5308-001 `Why:` cites P11 for the rule's silence | Keep P11 only for the formatter side | P11 justifies the formatter doing more, not the rule's silence | Spec wording only | 21dc9c3 |
| 4 | Skeptic | FMT-BREAK-018 `Why:` restates RH5308's reporting and drifted once | Adjacent docs fix: point it at RH5308-001 instead of restating | One rule stated in one place (findings.md) ; small, text only, same spec pair | Spec wording only | 21dc9c3 |
| 5 | Skeptic | Issue goal "a conditional on one line" also covers a one-line conditional that is a branch of a multi-line one, which is reported today | Narrow to an outermost conditional on one line | Literal goal contradicts today's output and FMT-BREAK-018 | Narrowing keeps today's output | 21dc9c3 |
| 6 | Skeptic | Covering test | Update `VerifyOperatorThatDoesNotStartItsLineIsReported` (tagged RH5308-001) to the new example rather than adding a test; test implementer decides further tests per its matrix | coverage-first | Tests only | e5bb29f |

## Follow-up candidates

(none yet)

## Worklist / next step

- Done: claim, prepare; spec author (050683e, spec written, no change doc, no output questions, no follow-ups; lane check: claimed tests, diff needs docs). Pushed.
- Done: skeptic (8392fae): one output question, wording fix. Pushed.
- Done: Q1 answered A.
- Done: spec author follow-up (21dc9c3): answer A and decisions 2-4 carried out; FMT-BREAK-018 `Why:` points at RH5308-001; no output questions, no follow-ups.
- Done: test implementer (e5bb29f): tagged covering test updated, 6 analyzer tests + 1 formatter parity test, all green; no follow-ups.
- Done: cleaner (4b1dbb1): clean, no changes, build 0 warnings.
- Next: spec checker and validator in parallel (neither changes the tree); then publish.
