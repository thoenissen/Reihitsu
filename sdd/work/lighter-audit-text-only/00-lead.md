# Run: lighter-audit-text-only — maintainer change after publishing

- Issue: thoenissen/Reihitsu#2344. PR: thoenissen/Reihitsu#2352. Lane: tooling. Head: 51d250f.
- The first part of the run is recorded in `squad/notes/2026-12-20-lighter-audit-text-only.md`.

## Maintainer answers

- Asked whether to update the `CLAUDE.md` sentence "one thin wrapper per role", which is no longer true now that the auditor has two wrappers (`auditor` and `auditor-light`): yes, update it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 12 | After publishing | How to check the one-line Markdown edit | Text-only proof against 51d250f, no audit, no validator | A Markdown-only change after a passing audit (lead §7) | Process file only | – |

## Worklist

- Implementer: update `CLAUDE.md`, *The squad*, so its wrapper sentence matches `.claude/agents/README.md`.
