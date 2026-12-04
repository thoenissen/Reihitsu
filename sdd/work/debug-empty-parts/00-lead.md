# Lead note — slug debug-empty-parts

Branch: claude/modest-newton-jggshh · PR: #2086 (draft claim)

## Issues
- #2028 (agent-filed): RH2006/RH2007 report a message built only from empty parts (`"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""`) like `""`.

## Lane
behavior-change. Visible diagnostics change and SHARED-DEBUG-003's coverage sentence becomes a requirement; change doc, spec, rule pages, tests, production all expected. Runs all roles; none skipped.

## Maintainer answers
- The triage comment on #2028 carries the agent footer, so it is not a maintainer answer.
- Maintainer (chat): do not implement. Option B: keep today's behavior, only settle the spec. Questions 1-6 are moot. The forms `"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""` stay unreported; the spec states this deliberately instead of leaving it open. No production code, no tests, no rule page changes were asked for.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates
(none yet)

## Next step
Maintainer chose B (spec only). Re-claim the lane from the diff via lane-check (likely docs or tests), spawn a fresh spec author to drop the option-A drafts, then spec checker, validator, issue manager only if follow-ups.
