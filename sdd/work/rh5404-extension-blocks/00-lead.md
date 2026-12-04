# Run: rh5404-extension-blocks

- Issues: thoenissen/Reihitsu#1446 (agent-filed), thoenissen/Reihitsu#1959 (agent-filed)
- Branch: claude/awesome-cannon-8anobg (designated by the session); draft PR #2087
- Lane: behavior-change (both issues change RH5404 reporting and formatter extension-block braces; they share the RH5404 analyzer, spec, and rule page)
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only if follow-up candidates exist
- Maintainer clarifications: #1959's maintainer-account comment records option A (RH5404 reports a type with members and a semicolon behind its braces; fix lays the body out; the early return is narrowed to "no brace body"). A later comment says the formatter now removes a semicolon behind a type's closing brace, so the fix output reads `}` not `};`. These comments carry the agent footer, so they are proposals, not binding clarifications; the output question for #1959 is asked again if nothing in the specs already decides it.

## Maintainer answers

- Q1 (RH5404 braces on different lines): A — report when a member shares a line with either brace; applies to enums and extension blocks; M (two members between own-line braces) and N (opening brace on header line) stay unreported.
- Q2 (semicolon behind closing brace): A — report like the same type without `;`, every kind incl. extension blocks and empty bodies; fix writes formatter output without `;`; withheld when a comment/directive/disabled text stands between `}` and `;`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | #1446 formatter goal (extension-block braces, blank lines between members) | Drop it: braces already covered on main; the blank-line goal contradicts what the formatter writes for types | Issue is agent-filed; PR states the departure | Formatter output for extension blocks is unchanged by the drop | 51d96b7 |

## Follow-up candidates

(none yet)

## Open worklist / next step

Spec author handed over `shape question` (01-spec-author.md). Answers recorded (1A, 2A). Continue spec author for the full draft, then skeptic.
