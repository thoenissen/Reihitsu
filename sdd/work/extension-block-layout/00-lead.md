# Lead — extension-block-layout

- Issues (prompt order): thoenissen/Reihitsu#1785 (`agent-filed`), thoenissen/Reihitsu#1636 (`agent-filed`). Goals of both are proposals.
- Slug: `extension-block-layout`
- Branch: `claude/sharp-ptolemy-emr8ah` (session-designated); draft PR thoenissen/Reihitsu#2067
- Base at claim: `2cd52bd` (origin/main)
- Lane: **behavior-change**
  - #1785: asks that an extension block's braces and members start their own lines (FMT-BREAK-002) — a requested change of visible formatter output; needs a change doc.
  - #1636: asks that an extension block's `where` clause starts its own line (FMT-BREAK-023) and that RH5110 reports and fixes it — requested change of formatter and analyzer output; needs a change doc.
  - Shared mechanism: which declaration kinds the formatter's line-break rewriters (and RH5110) treat as type-like owners of braces and constraint clauses; extension blocks are missing. Both issues are each other's companion (#1636's comment, #1785's body).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Maintainer clarifications

None. All comments on both issues carry the agent footer and are proposals. Summary of the agent comment on #1785: an observed `main` output where the extension block's braces stay where written while its members are laid out; the comment states that the type-kind lists differ across at least six places matching their own specs, and that a single derived kind set is not achievable because of typed `Visit<X>Declaration` overrides and type patterns.

## Maintainer answers

- Batch 1 (before test implementer), questions = change doc visible output changes 1–6: maintainer chose **A for all** — 1A braces of an extension block start their own lines; 2A each `where` of an extension block starts its own line, one level deeper; 3A an empty extension block keeps braces, on two lines (no semicolon form); 4A RH5110 reports and fixes extension-block constraint clauses; 5A RH5404 fix is offered for extension blocks (rule-page exception removed); 6A RH5404 fix on an enclosing type lays out the extension blocks inside it.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub access for roles | No `mcp__github__*` tools exist in this session; roles read issues with `gh api` REST (read-only) | Session environment offers only `gh api` | Tooling only | – |
| 2 | Spec author | #1785 goal "the kind set has one owner" | Dropped | Internal structure; the issue's own agent comment states a single set is not achievable; PR states the difference | Structure is internal | 33f0232 |
| 3 | Spec author | One change doc for both issues | Accepted | One cause (extension block missing from the type-like owner lists) | Change-doc layout is internal | 33f0232 |
| 4 | Spec author | Agent-footer comments on #1373/#1221 citing #912 answers | Not treated as maintainer answers; changes 1, 5, 6 are asked as output questions | `sdd/policy.md`, *Issue intake* | – | – |
| 5 | Spec author | Extension block named per requirement rather than declared a "type" globally | Accepted | Narrower spec wording | Spec wording is internal | 33f0232 |
| 6 | Spec author | thoenissen/Reihitsu#1446 (formatter half met) | Not added to the run; mentioned under the PR's Review notes as partly addressed | Prompt did not name it | – | – |
| 7 | Skeptic | Architecture finding: separate lists of type-layout kinds drifted (IsBracedTypeDeclaration, GetConstraintClauseAdapter, RH5110 registrations) | Fix narrowly within the run's components; no structural follow-up | #1788 already chose the remedy (`TypeDeclarationKindsTests` pins the kind set); RH5110 must keep an explicit list until #1844 is answered | Structure is internal; no output differs between narrow and structural | – |
| 8 | Skeptic | #1636 goal "derive the owner set once" | Dropped, like row 2 | Same reasons as row 7 | Structure is internal | – |
| 9 | Test implementer | RH5404 on `extension(...) { ... };` (block followed by `;`) is not reported, while RH5404-001 says MUST and RH5404-004 omits the extension block | Adjacent fix: RH5404-004 names the extension block (spec follows today's code), plus one not-reported test | Rare input, spec-only alignment with existing behavior, a few lines, same spec the run changes | The analyzer's output is unchanged; spec now states it | – |
| 10 | Implementer | CRLF row of `VerifyFixOfATypeLaysOutTheExtensionBlockInsideIt` expects CRLF from a source with no line break | Test is wrong; route to test implementer | Unchanged FMT-PIPE-007 decides the line ending (falls back to `Environment.NewLine`) | An unchanged requirement decides the output | – |
| 11 | Auditor 13 | Finding 1 (RH5110 column vs FMT-INDENT-017 when a comment stands in front of the declaration's first token on its line; no-progress fix) | Repair round 2: refuse the class by its cause for every owner RH5110 registers (RH5110 does not report a constraint clause whose declaration has a comment in front of its first token on that line), not for the extension block alone; spec author states it in RH5110 spec, tests both sides, implementer builds it | Rare input class (comment in front of a declaration's first token); refusal by cause avoids a second policy (FC-015); the defect is a convergence break the run would introduce for extension blocks. Escalation 10 not raised: declaring the shape would delete no special case | Not reporting for a rare input class puts nothing in question (`maintainer.md`); PR names the class under Review notes | – |

## Follow-up candidates

(none yet)

## State

- Audited SHA: 3975633 (findings)
- Last step finished: spec author (01, change doc Draft, 7 visible output changes; empty-block shape A/B open)
- Last: skeptic (02, proceed, no new question)
- Batch 1 answered (all A)
- Last: spec author 03 (answers recorded, Status: Accepted, 1fc4f02)
- Last: test implementer 04 (tests be784d4, 62 new failing as intended)
- Last: spec author 05 (RH5404-004 names extension block, 5c4b468)
- Last: test implementer 06 (RH5404-004 test, ea51bbd)
- Last: implementer 07 (df8f0cd production; all pass but disputed CRLF row)
- Last: test implementer 08 (CRLF row fixed, df18571)
- Last: cleaner 09 (clean, 503ecfa)
- Last: spec checker 10 (one finding: change doc omits RH5404-004 clarification)
- Repair round 1: spec author 11 (change doc names RH5404-004); cleaner skipped (change doc only, no C# or build file); then spec checker 12
- Spec author 11 done (225f0ce)
- Spec checker 12: consistent (07b518d). main not ahead; Release build green
- Auditor 13 (a9c1e40): #1785 pass; #1636 one finding
- Repair round 2: spec author 14 → test implementer 15 → implementer 16 → cleaner 17 → spec checker 18 → auditor 19 (repair only)
- Spec author 14 done (03fa4df, RH5110-006 new)
- Test implementer 15 done (ed8c772, 18 failing as intended)
- Implementer 16 done (fcfea97, all pass)
- Cleaner 17 clean (e9f3023)
- Spec checker 18 consistent (acb6916); main not ahead; Release build green
- Next step: auditor 19 (repair only)
