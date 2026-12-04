# Lead note — slug debug-empty-parts

Branch: claude/modest-newton-jggshh · PR: #2086 (draft claim)

## Issues
- #2028 (agent-filed): RH2006/RH2007 report a message built only from empty parts (`"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""`) like `""`.

## Lane
behavior-change. Visible diagnostics change and SHARED-DEBUG-003's coverage sentence becomes a requirement; change doc, spec, rule pages, tests, production all expected. Runs all roles; none skipped.

## Maintainer answers
- None yet. The triage comment on #2028 carries the agent footer, so it is agent text, a proposal, not a maintainer answer (sdd/policy.md, Issue intake). Option A is therefore an output question like the rest.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates
(none yet)

## Next step
Spec author (01) and skeptic (02) done. Output questions 1-6 asked in chat; waiting for the maintainer. Then route answers to spec author (change doc Decisions, cite the real answer), then test implementer.
