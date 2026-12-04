# Lead note — slug debug-empty-parts

Branch: claude/modest-newton-jggshh · PR: #2086 (draft claim)

## Issues
- #2028 (agent-filed): RH2006/RH2007 report a message built only from empty parts (`"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""`) like `""`.

## Lane
behavior-change. Visible diagnostics change and SHARED-DEBUG-003's coverage sentence becomes a requirement; change doc, spec, rule pages, tests, production all expected. Runs all roles; none skipped.

## Maintainer answers
- Issue comment (triage 2026-11-29, maintainer-written): option A is chosen. The three forms are reported like `""` by RH2006 and RH2007. This covers the base output question for the issue. Neighbouring forms not named by it stay open as output questions.

## Decisions taken
| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates
(none yet)

## Next step
Spawn spec-author.
