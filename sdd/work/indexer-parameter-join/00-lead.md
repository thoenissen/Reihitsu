# Lead — indexer-parameter-join

- Issues (prompt order): thoenissen/Reihitsu#1889 (`agent-filed`), thoenissen/Reihitsu#2123 (`agent-filed`). Goals of both are proposals.
- Branch: `claude/festive-heisenberg-lpjc7h` (session-designated). Draft PR: thoenissen/Reihitsu#2139.
- Slug: `indexer-parameter-join`
- Lane: **behavior change**.
  - #1889: asks for new formatter behavior (join the wrapped parameter list of an expression-bodied indexer onto one line); changes requirements FMT-BREAK-011/012 and the SHARED-DIAG-010 exception — a requested change of behavior, not a deviation from a spec.
  - #2123: asks for the same join for every indexer (accessor-list indexers too), with the open question whether methods follow — new behavior, behavior change.
  - Shared mechanism: the formatter's line-break decision for an indexer's bracketed parameter list (`sdd/specs/formatter/line-breaks.md`).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Maintainer clarifications: the triage comments on both issues carry the agent footer, so they are agent text; they record a triage decision (milestone 1.7.0, both issues in one run, after #2127/#2128 — both closed — and before #956). No clarification of the intended output.
- Both issues ask an output question (whether and how far the join goes); it goes to the maintainer as a batch before the test implementer, with the answers kept consistent between the two issues.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author), answered "as recommended": **1A** — every indexer (expression body or accessor list) joins a wrapped parameter list onto one line; methods and all other parameter lists stay wrapped; a list holding a comment, directive, or disabled text stays as written. **2A** — a list with a parameter that spans lines stays one parameter per line.
- Batch 2 (after 03-skeptic, 04-spec-author), answered "as recommended": **3A** — a parameter counts as spanning lines only if it still does after the formatter's own joins (one pass); **4A** — RH5417 and RH5110 fix results join the indexer list like the formatter; **5A** (escalation 10) — do not declare a comment/directive/disabled text inside a wrapped indexer parameter list unsupported; the formatter leaves such a list as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | GitHub MCP server not connected; how roles read issues | Roles read issues read-only with `gh api` | Only working route in this session | Internal tooling | — |
| 2 | 01 spec author | Continue or spawn fresh for the full draft | Fresh (context growth ~54k, cache cold) | Lead table, section 4 | Internal | — |
| 3 | 02 spec author | Whole-list guard (any comment/directive/disabled text between `[` and `]`) vs per-gap guard | Whole-list guard | Same check RH5419-004 and FMT-BREAK-014 use; a refused list keeps main's output | Refused lists keep main's output | 582a2e0 |
| 4 | 02 spec author | Change `sdd/formatter-architecture.md`? | No | Its line-break row already covers list decisions | Internal doc | 582a2e0 |
| 5 | 02 spec author | One change doc for both issues | Yes | Shared cause | Internal | 582a2e0 |
| 6 | 03 skeptic | FMT-BREAK-058 judges a spanning parameter after only FMT-BREAK-015/016 joins, forcing a two-pass result (FMT-PIPE-004) | Correct it: judge the parameter as the phase leaves it (one pass), in spec and change doc | Only stable result under FMT-PIPE-004 and answer 1A; matches FMT-BREAK-014's code | The two-pass draft converges to the same joined output; one pass is the only stable reading | (amendment) |
| 7 | 03 skeptic | Four statements overstate agreement between RH5419's fix and the formatter (fix joins lists with a spanning parameter) | (a) correct the statements; (b) withholding RH5419's own join for that class becomes a follow-up candidate | Narrow fix; no visible change | Wording of spec/change doc only | (amendment) |
| 8 | 03 skeptic | Architecture finding: RH5419 fix and LineBreakPhase both decide the indexer-list join with different boundaries | Fix narrowly (decision 7), file the structural alignment as follow-up | An analyzer/formatter disagreement is governed by P11/SHARED-DIAG-010; RH5419 fix output unchanged | No output changes | — |
| 9 | 03 skeptic | FMT-BREAK-058 omits extension-block and partial indexers | Add them to the requirement's statement and examples | Both compile and reach the phase | Covered by answer 1A (every indexer) | (amendment) |
| 10 | 03 skeptic | #1889 goal "SHARED-DIAG-010 exception goes away" | Adjusted to "narrows" (agent-filed goal) | Comment-holding lists stay split under 1A | RH5419 reporting unchanged | — |
| 11 | 06 test implementer | Follow-up: `/** */` inside an indexer parameter list is placed differently per documentation mode | Dropped, not filed | A comment inside a parameter list is a rare input class (RH5035 reports it); policy drops candidates that only serve a rare class | The list stays split in every mode; tests pin today's output | — |
| 12 | 07 implementer | Architecture finding: `LineBreakListRewriter` runs the later in-phase rewriters (`AttributeTargetFormattingRewriter`, `ChainLineBreakRewriter`) over a parameter to judge it as the phase leaves it | Fix narrowly (keep it); file the structural change (decide list joins after the in-phase chain/attribute joins, one owner) as a follow-up together with the FMT-BREAK-014 two-pass defect of the same cause | It calls the real rewriters — reads the computed result, copies no rule (FC-044 allows reading it); extends an existing attribute check; restructuring the phase order is outside the run's issues | Output is the one-pass result answer 3A chose | c7bf289 |
| 13 | 11 spec author | RH5404's fix result now joins the indexer list (added to change doc); ask the maintainer? | Not asked: covered | Unchanged RH5404-003 demands the fix format through the formatter, and answer 4A chose that a fix's result matches the formatter; built code already produces it | Demanded by an unchanged requirement and covered by 4A's principle | 10abfff |

## Follow-up candidates

- thoenissen/Reihitsu#1650: its "Before" and premise become stale with this change (02-spec-author) — extend/comment.
- thoenissen/Reihitsu#2059: gains cases, its question unchanged (02-spec-author) — extend.
- RH5419's fix joins an indexer list holding a parameter that spans lines, which the formatter keeps split under 2A: align the fix (withhold for that class / remove own join) — architecture finding, two owners of the join decision (03-skeptic).
- FMT-BREAK-014's wording on when an element spans lines does not match the code (code joins in one pass); spec wording only (03-skeptic).
- FMT-BREAK-014 two-pass defect (breaks FMT-PIPE-004): `m[1,⏎int⏎.MaxValue]` → `m[1,⏎int.MaxValue]` in pass 1, joined only in pass 2; index lists (likely angle-bracket lists) judge a spanning element without the chain join. Structural cause shared with decision 12: list-join decisions predict later in-phase rewriters; one owner/order would fix both (07-implementer). Merge with the 03-skeptic FMT-BREAK-014 wording candidate.

## Worklist / next step

- Claim pushed (f17ca95), prepare.sh green.
- 01-spec-author: shape question (Q1 which declarations join; Q2 a parameter that spans lines). Asked as the run's first batch; answered 1A, 2A.
- 02-spec-author: change doc written (`sdd/changes/2026-12/indexer-parameter-list-join.md`), FMT-BREAK-058 added; lane check confirmed. Visible changes beyond 1A: RH5417 and RH5110 fix results change (they format the whole indexer).
- 03-skeptic: proceed; corrections 1 (one-pass spanning judgment), 2 (RH5419 overstatements), extension/partial indexers. Escalation 10 named (declare comment/directive/disabled text inside a wrapped indexer parameter list unsupported; skeptic recommends not).
- 04-spec-author: amendment written (8925f4a). Batch 2 asked and answered (3A, 4A, 5A): RH5417 + RH5110 fix result changes, escalation 10. Next: spec author records answers in change doc Decisions + Status: Accepted (05), then test implementer (06).
- 05-spec-author: answers recorded, change doc Accepted (5153e56).
- 06-test-implementer: tests written (78ba1d2); 25 formatter + 7 analyzer tests fail on the missing join; architecture green.
- 07-implementer: tests pass (c7bf289 production, ab6ae14 handover); one file, ~58 lines net growth.
- 08-cleaner: clean (df4c07f).
- (spec checker done)
- 09-spec-checker: consistent (a324235). Merged origin/main (6e1f798, self-hosting tooling only, no overlap); build.sh green.
- 10-auditor: **pass, text cleanup** — audited SHA **4c1894c** (base 6e1f798). Findings 1–3 (spec/change doc text) → spec author (11); finding 4 + FormatNode test summary hint → cleaner (12). Prove with `scripts/verify-text-only.sh --base 4c1894c --head worktree`; passing proof needs no re-audit.
- FMT-BREAK-014 two-pass candidate: auditor refines — only element-access index lists can be affected (angle-bracket lists hold only types).
- 11-spec-author: findings 1–3 fixed (10abfff). Next: cleaner (12) for finding 4 + test summary hint, then verify-text-only vs 4c1894c.
- 12-cleaner: comment fixes (7cd9161); text-only proof vs 4c1894c PASS — no re-audit. Next: validator (13).
- 13-validator: pass (d27c821, tree 1be185c).
- Next: issue manager (14) with the follow-up candidates, then note + delete sdd/work, trigger commit, PR.
