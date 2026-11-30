# Lead — rh2009-initializer-lambdas

- Issue: thoenissen/Reihitsu#1916 — RH2009: lambdas outside every judged member (field, property, event initializer) — `agent-filed` (goals are proposals).
- Slug: `rh2009-initializer-lambdas`
- Branch: `claude/sweet-franklin-0nz7fi` (session-designated); draft PR thoenissen/Reihitsu#2043
- Lane: **behavior change** — the issue requests new reporting behavior of RH2009 (a diagnostic where none is reported today), so a change doc and production change are expected.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications on the issue: none (no comments). The issue carries a drafted output question (report the initializer lambda on its own vs. leave it unreported); it is not yet answered and goes into the batch before the test implementer.

## Maintainer answers

- Shape batch (questions in `01-spec-author.md`): **1A** — a field (incl. `const`), property, or event field initializer is judged like a property's expression body: its lambdas count one nesting level deeper, the existing no-nesting exception applies, the diagnostic stands on the member's name with the existing message; an initializer without a lambda is judged too. **2A** — lambdas in constructor initializers (`: base(…)`, `: this(…)`), primary-constructor base-type arguments, and top-level statements stay unjudged.
- The maintainer additionally asked for a follow-up issue: a visualizer in `Reihitsu.Playground` that shows how the cognitive complexity is counted.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue spec author 01 or spawn fresh for the full draft | Fresh agent | Context growth ~73k with a cold cache, above the 50k threshold | Process choice | – |
| 2 | spec author 02 | Enum member values | Stay unjudged (non-goal) | Cannot hold a lambda; not asked; unjudged today | Unchanged output | 769874b |
| 3 | spec author 02 | Recursion point in an initializer | None, stated in RH2009-007 | Matches today's expression-bodied property scoring | Follows from answer 1A (judged like a property's expression body) | 769874b |
| 4 | spec author 02 | Placement of the rule | New RH2009-007, RH2009-002/-005 point to it | Own reason, separate requirement | Spec structure only | 769874b |
| 5 | spec author 02 | Update `documentation/cognitive-complexity.md` | Yes | Its initializer sentence became wrong | Documentation follows answer 1A | 769874b |
| 6 | spec author 02 | One judgment per variable vs one per declaration (`A = …, B = …`) | Not decided by the lead: two readings give different output, so it goes into the output-question batch before the test implementer; the draft's reading (per variable) stays meanwhile | – | It is in question | – |
| 7 | skeptic 03 | RH2009-002 wording ("MUST NOT judge those RH2008-004 leaves out", "a property with an accessor list is not judged itself") contradicts RH2009-007 | Spec author makes the RH2009-007 exception explicit in RH2009-002; RH0001 wording and the rule title stay | Literal reading forbids the answered behavior | Spec wording only | – |

## Follow-up candidates

- Playground visualizer for RH2009's cognitive-complexity counting (show the increments per structure and nesting level) — requested by the maintainer in the chat answer to the shape batch.

## State

- Last step: skeptic 03 (5539bc0): premise real, go ahead; one output question (row 6, per-variable vs per-declaration); 3 existing tests flip under 1A (`LambdaInFieldInitializerIsNotJudged`, `LambdaOutsideEveryJudgedBodyIsNotJudged`, `LocalFunctionInsideFieldInitializerLambdaIsJudged`) — update, not duplicate.
- Asked the maintainer the pre-test batch: question on row 6.
- Next: on answer, spec author amendment (row 6 answer + row 7 wording + Status: Accepted), then test implementer (04).
