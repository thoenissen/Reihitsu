# Run: rh5404-extension-blocks

- Issues: thoenissen/Reihitsu#1446 (agent-filed), thoenissen/Reihitsu#1959 (agent-filed)
- Branch: claude/awesome-cannon-8anobg (designated by the session); draft PR #2087
- Lane: behavior-change (both issues change RH5404 reporting and formatter extension-block braces; they share the RH5404 analyzer, spec, and rule page)
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager only if follow-up candidates exist
- Maintainer clarifications: #1959's maintainer-account comment records option A (RH5404 reports a type with members and a semicolon behind its braces; fix lays the body out; the early return is narrowed to "no brace body"). A later comment says the formatter now removes a semicolon behind a type's closing brace, so the fix output reads `}` not `};`. These comments carry the agent footer, so they are proposals, not binding clarifications; the output question for #1959 is asked again if nothing in the specs already decides it.

## Maintainer answers

- Q1 (RH5404 braces on different lines): A — report when a member shares a line with either brace; applies to enums and extension blocks; M (two members between own-line braces) and N (opening brace on header line) stay unreported.
- Q2 (semicolon behind closing brace): A — report like the same type without `;`, every kind incl. extension blocks and empty bodies; fix writes formatter output without `;`; withheld when a comment/directive/disabled text stands between `}` and `;`.
- Q3 (fix reformats whole multi-line type): A — report and fix formats the whole type.
- Q4 (escalation 10: declare comment between `}` and `;` unsupported): A — not declared; RH5404 reports and offers no fix.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | #1446 formatter goal (extension-block braces, blank lines between members) | Drop it: braces already covered on main; the blank-line goal contradicts what the formatter writes for types | Issue is agent-filed; PR states the departure | Formatter output for extension blocks is unchanged by the drop | 51d96b7 |
| 2 | Skeptic | Architecture finding: RH5404 reads `SemicolonToken` for "has brace body" while other analyzers read `OpenBraceToken` | Fix narrowly: RH5404 uses the same `OpenBraceToken` check, no new helper | Narrow fix, within the run's component; no new type | Same output as maintainer answer 2A | fbe47d2 |
| 3 | Implementer | CRLF row of a single-line-input test cannot pass | Test implementer gives the input a line break (namespace line) so the row is real | Asserted output is internal; fix has no line ending to preserve in a one-line document | Line ending of a one-line document is not a visible surface | 2df4685 |

## Repair round 1 (audit 10-auditor.md, audited SHA 6aeca3a)
1. Medium: closing-side comment boundary untested -> test implementer.
2. Low: stale param doc in RH5404 code fix provider line 33 -> cleaner.
3. Low: change doc §8 misstates old rule page -> spec author.
Hint for PR review notes: title/message "single line" now also show on multi-line declarations.

## Follow-up candidates

- Add RH5404-005 multi-line shape to existing issue #1774 (fix scope) — handover 03-skeptic.md
- M and N (new-rule candidates) are not filed (maintainer decided them non-goals; no rule requested) — dropped per decision

## Open worklist / next step

Spec author handed over `shape question` (01-spec-author.md). Implementer + test fix done; next cleaner. Batch 2 answered (A, A). Skeptic done (03-skeptic.md). Was asked batch 2: Q1 whole-type reformat by fix, Q2 escalation 10 (declare comment between `}` and `;` unsupported). After answers: continue spec author with corrections (change doc §6 `H` before-state; rule page says declaration, not member) + answers; then accept change doc, test implementer.
