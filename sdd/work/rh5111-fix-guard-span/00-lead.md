# Run rh5111-fix-guard-span

- Issue: thoenissen/Reihitsu#2050 — `agent-filed` (goals are proposals). No issue comments.
- Slug: `rh5111-fix-guard-span`
- Branch: `claude/lucid-tesla-40t732` (session-designated); draft PR thoenissen/Reihitsu#2081
- Lane: behavior-change — the issue asks to change whether the RH5111 code fix is offered (a visible code-fix result), which needs a change doc and production code.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Maintainer clarifications: none.

## Maintainer answers

Q1 (shape question from 01-spec-author.md, A/B/C on the RH5111 fix guard): the maintainer chose **B** — withhold the RH5111 fix only for a comment, directive, or excluded code in the two gaps around the `=`, for every construct kind RH5111 reports; elsewhere the fix is offered wherever the formatter formats the construct. Covers neighbours 1a–1f as shown under B in 01-spec-author.md.

Batch 2 (before the test implementer), answered 2026-12-04 with "2A, 3A":
- Q2: conditional-access assignment with a comment line in the target (03-skeptic.md §1, fixture 21) — the newly offered fix also inserts a blank line above the comment. **Answer A**: the fix is offered and gives the format.sh layout (blank line above `// c`, `.C` under the `?`); same for the end-of-line comment and `#pragma` variants.
- Q3 (escalation 10): declare a comment/directive in front of an assignment operator or a declaration's `=` unsupported (03-skeptic.md, *Output questions* 1). **Answer A**: do not declare; the shape stays supported.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author for the full draft, or spawn fresh? | Fresh agent | Its context grew ~83k tokens and its cache is cold (>5 min), above the ~50k cold threshold | Process only | — |
| 2 | skeptic | Architecture finding: gap behind `=` owned by both RH5111-005's guard and FMT-UNSUP-020 | Fix's own guard covers only the gap in front of `=`; RH5111-005 states the gap behind by reference to FMT-UNSUP-020 / SHARED-FIX-010; `Uses` gains FMT-UNSUP-020. Routed to spec author | Removes a second statement of a rule (FC-042); change stays in RH5111 | Withheld outputs identical either way (precheck refuses the behind gap for all five kinds) | 0d0cf94 |
| 3 | skeptic | RH5111-005's list of "anywhere else" positions reads as complete but misses attribute/type positions | Make the principle "outside the two gaps" explicit; list only as examples | Spec wording | Same output under both readings | — |
| 4 | skeptic | Follow-up `/** */` inside an expression placed on its own line (Parse mode) | Drop | Rare input class (a documentation comment inside an expression) | Not taken into the run | — |
| 5 | skeptic | Merge the indexer-target `#if` follow-up with the skeptic's wider framing | One formatter follow-up: where a directive keeps a wrapped list from joining, active elements and the closing delimiter align but excluded lines stay | Same mechanism | Follow-up only | — |
| 6 | implementer | Two FixGuard tests (`for` / `using` statement with a `#pragma` in front of the declarator) expect the declarator moved to column 12; the fix keeps its column | The tests are wrong: unchanged RH5111-004 and SHARED-FIX-006 keep the declarator's first-token column. Repair by placing the declarator at column 12 in the input, like the sibling local-declaration and second-declarator tests, so the tests isolate the guard. Routed to a fresh test implementer | Unchanged requirements decide it; follows the siblings' convention | The asserted output follows from unchanged requirements | c1ed29f |
| 7 | auditor | Hint: `/** */` inside an expression differs between DocumentationMode Parse and None; reconsider decision 4? | Decision 4 stands: drop | Rare input class (documentation comment inside an expression); pre-existing formatter behavior, no comment lost, each mode idempotent | Not taken into the run | — |
| 8 | auditor | Repair round 1 worklist | Finding #1 (FC-015, PR-introduced: guard copies `WouldJoinAcrossUnjoinableTrivia` and uses Roslyn `GetPreviousToken`) → fresh implementer; cosmetic hint (three overlong XML summary lines in the conditional-access tests) → cleaner | Same requirement, PR-introduced | Parity holds for every supported input; no output changes | — |

## Follow-up candidates

- Formatter: where a directive keeps the formatter from joining a wrapped list (indexer target, invocation target, value argument list), the active elements and the closing delimiter are aligned but excluded lines stay in their columns; the RH5111 fix reaches it under B. Named in `02-spec-author.md` and `03-skeptic.md`, *Follow-up candidates* (decision 5).

## State

- Audited SHA: 6b9acac (audit 10 at 3f618f4: findings, 1 medium)
- Repair round: 1 of 3
- Last step: auditor 10 — finding #1 (FC-015).
- Next step: fresh implementer (11) repairs finding #1; cleaner (12, incl. overlong XML summaries); spec checker (13); auditor on the repair (14); validator.
