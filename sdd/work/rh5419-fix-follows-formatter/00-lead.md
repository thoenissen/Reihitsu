# Lead — rh5419-fix-follows-formatter

- Issue: thoenissen/Reihitsu#2141 — RH5419: the code fix joins an indexer parameter list only where the formatter does. Labels: enhancement, analyzer, `agent-filed` (goals are proposals).
- Branch: `claude/optimistic-galileo-jiyjew` (designated by the session). Draft PR: thoenissen/Reihitsu#2198.
- Slug: `rh5419-fix-follows-formatter`.
- Lane: **behavior-change**. Reason: the issue asks to change what the RH5419 code fix offers (withhold it for a parameter list the formatter keeps split) — a change of shipped behavior that needs a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped. Issue manager before publishing if follow-up candidates exist.

## Intake check

Ran `scripts/apply-fix.sh RH5419` on the issue's input (fixture in `/tmp/intake2141`): the fix is offered and joins the whole list including the parameter that spans lines — `int this[int a, int b = 1 + 2] => a;`. `scripts/format.sh` on the same input keeps the list one parameter per line (`int b = 1` / `+ 2`). The goal does not hold yet; the run goes on.

## Maintainer clarifications

- Issue comment (triage 2026-12-07, carries the agent footer, so agent text recording a triage outcome): milestone 1.8.0, own run, direction "code-fix layout follows the formatter". Treated as a proposal for option A; the visible output change is still asked as an output question before the test implementer.

## Maintainer answers

- Batch 1, Q2 (block comment inside a wrapped list the formatter puts on one line): **A** — the fix is offered and gives the formatter's output (c6, d1, d3, d5, d8, e1, e3, e4).
- Batch 1, Q1 (parameter that spans lines): not an option pick. The maintainer asked whether the formatter should be aligned instead, since a single line fits. Asked back (rule confirmation) with options A (withhold the fix, formatter unchanged) and C (formatter joins the whole indexer list onto one line, inner wraps of a parameter included; reverses Q2 of sdd/changes/2026-12/indexer-parameter-list-join.md). Answer: **A** — formatter unchanged; the fix is withheld for a list with a parameter the formatter keeps spanning lines (binary wrap, tuple type, attribute list over several lines, conditional wrap).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Change RH5419-003/004 in place or retire and re-ID | Change in place | Same requirements, narrowed fix boundary; no ID churn | Internal: requirement IDs | a4d691c |
| 2 | spec author | Keep a separate comment/directive/disabled-text guard or fold it into "a list the formatter keeps (FMT-BREAK-058)" | Fold it in | One boundary, owned by the formatter; every input it covered keeps its outcome | Internal: spec wording; outputs for those inputs unchanged | a4d691c |
| 3 | spec author | Re-offer the issue's option "move the formatter's boundary" | Not offered | The maintainer already decided the formatter boundary in sdd/changes/2026-12/indexer-parameter-list-join.md | Nothing changes for the formatter | a4d691c |
| 4 | skeptic | Architecture finding: two owners of the indexer parameter-list join (fix and FMT-BREAK-058) | Change the structure in this run: the fix's own join goes, the formatter is the one owner. This is the issue itself; small, within the fix | Narrow fix would keep the second statement of the rule | Visible changes asked as output questions 1 and 2 | — |
| 5 | skeptic | Escalation 10 (declare a shape unsupported) | Not asked | Spanning parameter is produced by the formatter itself (FMT-UNSUP-005 forbids); the comment class deletes nothing | — | — |
| 6 | skeptic | Issue goal "move the formatter's boundary" and stale Motivation text | Dropped | Decided against in sdd/changes/2026-12/indexer-parameter-list-join.md | No output change | — |
| 7 | answers | Continue the spec author or spawn fresh for routing the answers | Fresh | Original agent's cache is cold and its context large (>50k growth) | Internal | — |
| 8 | test implementer | `/** c */` inside a wrapped list where the formatter keeps the comment in place and puts the list on one line (`int this[long a /** c */, long b⏎] => 1;` → `int this[long a /** c */, long b] => 1;`) — the batch-1 neighbour list said `/** */` stays withheld, which holds only where the formatter relocates the comment | Offered, as answered pattern of Q2 (A) | Q2's reason (comment stays between the same tokens, fix result equals formatter output) gives exactly one output; the relocated `/** */` case stays withheld | Covered by answered pattern Q2 A; listed in PR Review notes as Before/After so the maintainer can overrule | 25bd1eb |
| 9 | auditor | Pre-existing possibly unused `using Microsoft.CodeAnalysis.CSharp;` in the RH5419 provider | Leave | Pre-existing, not a defect, would void the text-only proof after audit | Internal | — |

## Follow-up candidates

- `reihitsu-format` inserts a blank line in front of a `/** */` comment written on its own line inside an indexer parameter list (`int this[int a⏎/** c */] => a;`); unchecked whether FMT-DOC-001 specifies it — 08-auditor.md.

## Worklist / next step

- Done: spec author (01), change doc written, one output question (fix withheld for a parameter spanning lines). Lane check confirmed.
- Done: skeptic (02, c934f79): output question (shape) on the comment class c6,d1,d3,d5,d8,e1,e3,e4.
- Batch 1 answered: 1A, 2A.
- Done: spec author (03, 799ee9b): answers recorded, change doc Accepted.
- Done: test implementer (04, 25bd1eb): 7 tests fail as expected (x2 EOL).
- FC-031 note: XML summaries of ApplyCodeFixAsync, JoinParameterList, HoldsCommentDirectiveOrDisabledTextInWrappedParameterList, FormatsOnOneLineKeepingBlankLines and an inline comment in RegisterCodeFixesCoreAsync describe the old join/guard.
- PR Review notes must carry: answered-pattern decision #8 as Before/After.
- Done: implementer (05, 2225ac9 + 3b98cd7): fix formats through the formatter only; RH5419 141/141, analyzer 14600/14600.
- Done: cleaner (06, c74926a): clean, Release 0 warnings, RH5419 141/141.
- Done: spec checker (07, 4b498b4): consistent, no findings.
- Audited SHA: 06696bf8301775bb4d8d111bd0930544c11bd8e9 (base main 7257263). Auditor (08, 9d9538e): pass, text cleanup — FMT-BREAK-058 `Why:` wording (finding #1).
- Done: spec author (09, b641981): finding #1 fixed; TEXT-ONLY PROOF PASS against 06696bf, no second audit.
- Done: issue manager (11): extended thoenissen/Reihitsu#1148 with the candidate.
- Next: validator (10, running), note, publish.
