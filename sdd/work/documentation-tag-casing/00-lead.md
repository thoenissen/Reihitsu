# Run documentation-tag-casing

- Issues: thoenissen/Reihitsu#1356 (`agent-filed`: goals are proposals)
- Branch: `claude/sweet-pascal-f7rzxn`
- Intake check: none; the rule does not exist yet, so no repository script runs its input.
- Lane: behavior change — a new analyzer rule with a code fix. Runs every role; skips none.
- Related, open, not part of the run: thoenissen/Reihitsu#1091, thoenissen/Reihitsu#1355.
- Maintainer clarifications: none beyond the issue text (no comments).
- Audited SHA: a33a12495f700b7f2f58a20a689c69e861dd3274 (pass, text cleanup)
- Last step: skeptic done; output question batch 1 answered; change doc accepted (03-spec-author.md).
- Now: audit passed (11); text cleanup with the spec author (12), proven with verify-text-only, then validator, publish. Before that: 01 to 08 done; repair round 1 (two documentation findings of 08) with the spec author (09), then spec checker, auditor (full), validator. The text below is history:
- Next: one spec-author follow-up with the answers, decisions 2 and 3, and the boundary of RH8205-004 stated by its cause (02-skeptic.md, *Internal choices*); then the test implementer.
- Batch 1 (A recommended unless noted): 1 tags that do not belong together; 2 unescaped type named like the unclosed tag around it; 3 inside `<code>`/`<c>`; 4 known tags (B recommended: with `a`, `b`, `br`, `i`, `u`); 5 one diagnostic per element; 6 namespaced tags not reported; 7 severity and texts. Outputs: 01-spec-author.md and 02-skeptic.md, *Output questions*.

## Maintainer answers

| # | Question | Answer |
|---|---|---|
| | Batch 1: the maintainer chose every recommended option (1A, 2A, 3A, 4B, 5A, 6A, 7A) | |
| 1 | Tags that do not belong together (no end tag, or an end tag of another name) | A: not reported; tags that differ only in casing are reported and fixed |
| 2 | Unescaped type named like the unclosed tag around it, `<summary>Repository for IList<Summary></summary>` | A: not reported, also `<remarks><Para>One <Para>Two</Para></remarks>`; reported and fixed when the outer tag has its own end tag |
| 3 | Inside `<code>` and `<c>` | A: not reported, also behind a `<C>` that is never closed; the outer tag itself is reported |
| 4 | Known tags, complete list | B: the 24 documentation tags and `a`, `b`, `br`, `i`, `u` |
| 5 | Location | A: one diagnostic per element, on the start tag's name, or on the end tag's name when only that is wrong |
| 6 | Tags with a prefix or in a default XML namespace | A: not reported; a declared but unused prefix changes nothing |
| 7 | Severity and texts | A: warning, on by default; title and message "XML documentation tags must be written in lower case"; code fix "Write documentation tag in lower case" |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Rule number | RH8205 | Next to the rules about which tags are used; never used before | The issue leaves the number to the run; shown in batch question 7 | 14d2dcd |
| 2 | Skeptic | Does SHARED-FIX-003 allow changing the end tag when the span is on the start tag | RH8205-006 states that the diagnostic reports both wrong tags and is located on one | Removes a literal contradiction with the shared requirement | Location and fix result stay as answered in batch question 5 | b331ff2 |
| 3 | Skeptic | Reason for leaving out the HTML tags | Remove or correct it, by the answer to batch question 4 | Quick info does distinguish the casing of these tags | Reasoning text only | b331ff2 |
| 4 | Spec author | Empty element in an unclosed element of the same name: `<remarks>One <see cref="C"> and <See cref="C"/></remarks>` | `See` is reported, fix writes `see`; follows answer 2, list in the PR's Review notes | The answer's reason is a type written without escaping; `<See .../>` is no type and claims no end tag | Answered pattern (answer 2) | b331ff2 |
| 5 | Implementer | `FixIsOneActionWithItsTitle` quotes the code-fix title as a literal | The test reads the resource instead, as the architecture test demands | Test form only | The title is unchanged (answer 7) | e91c629 |
| 6 | Spec checker | `<x:code xmlns:x="u"><Para>t</Para></x:code>` | `Para` is reported, fix writes `para`; follows answer 6, list in the PR's Review notes | The answer's reason: a tag in a namespace is no documentation tag, so `x:code` is not `<code>` | Answered pattern (answer 6) | 5366d34 |
| 7 | Spec checker | Cleaner in repair round 1 | Skipped when the repair touches only Markdown | Nothing to format or build | Process only | - |
| 8 | Spec author | Add a fix assertion for an empty element in an unclosed element of the same name | No | The report is pinned there, and the fix of empty elements is pinned elsewhere; the fix does not read the surrounding elements | Output is specified and shown by script | - |
| 9 | Auditor | `<remarks xmlns:x="u"><x:para>One <Para>x</Para></remarks>`: an unclosed prefixed element around a tag of the same local name | `Para` is reported, fix writes `para`; follows answers 2 and 6, list in the PR's Review notes | `x:para` is another name and no documentation tag, so it does not compete for `</Para>` | Answered pattern (answers 2 and 6) | text cleanup (12) |

## Follow-up candidates

| Candidate | From | Mark |
|---|---|---|
| RH8205's `OnSyntaxTree` repeats the loop of RH8309's | 11-auditor.md | register (cleanup) |
| `FixedDiagnosticProvider` in the RH8205 and RH5107 code-fix cost tests | 11-auditor.md | register (cleanup) |
