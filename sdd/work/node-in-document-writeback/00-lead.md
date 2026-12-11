# Lead — node-in-document-writeback

- Issue: thoenissen/Reihitsu#1521 — `agent-filed` (goals are proposals), labels `enhancement`, `formatter`; milestone 1.8.0; no comments.
- Branch: `claude/adoring-turing-azn35h` (session-designated). Draft PR: thoenissen/Reihitsu#2224.
- Slug: `node-in-document-writeback`.
- Lane: **behavior-change** — the issue requests changed formatter behavior of a node-level entry point (`FormatNodeInDocumentAsync`) and names a change doc as required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Intake check: none. The issue's input is a direct call of `FormatNodeInDocumentAsync` / the context entry point; no repository script (`format.sh`, `apply-fix.sh`) runs that input. The skeptic keeps the premise check, including reachability (`sdd/policy.md`, *Supported inputs*) — the issue itself says it has not been checked whether a code fix passes such a target.
- Maintainer clarifications: none.

## Maintainer answers

- Q1 (RH5403 fix, statement not starting its line): the maintainer picked no option and stated a rule instead: braces belong under the `if`, and for `else if` under the `else`; so `main` is wrong only for `else if`. Asked whether a formatter change makes sense. Asked back with concrete outputs; the maintainer answered **1A, 2A**:
  - 1A (rule confirmed): for the RH5403 fix's statement that does not start its line, only `else if` changes — its braces and body go under the `else` (braces in column 8 in the example; body one level deeper), exactly as whole-document formatting already places them. `a++; if (a > 0) { a--; }`, `while (b) if (a) { … }`, and `L: if (a) { … }` keep `main`'s output: braces under the `if` keyword (columns 13, 18, 11), body one level deeper than the braces.
  - 2A: whole-document formatting should also put the braces under `if` for `while (b) if (a) { … }` (today column 12) and `L: if (a) { … }` (today column 8); this is a follow-up issue, not this run. This run changes only `else if`.
  - Consequence: options A/B/C of the original question 1 are all superseded; the issue's member-body example (`void M() { … }` as target) and the "line break in front of the target" (option B) are not requested.

- Batch 2 (asked after the skeptic), answered **1a 2b**:
  - Q1 (`else // c` ⏎ `if (y) { M(y, x); }`, the `if` on its own line below its `else`): **A** — unchanged from `main`; braces under the `if`.
  - Q2 (`} else if (y) { M(y, x); }`, and the neighbour `if (x) { } else if (y) { M(y, x); }` on one line): **B** — braces and body at the column where the `else`'s line starts (column 8 in both examples), as whole-document formatting places them; not under the `else` keyword (A), not `main` (C).
  - Together with 1A: for the `if` of an `else if` that shares its line with its `else`, the braces go to the start column of that line (the `else` column when the `else` starts its line).

- Batch 3 (`while (b) if (x) { } else if (y) { … }`): the maintainer picked no option and showed a target layout instead: `while (b)` alone, `if (x)` on its own line one level deeper (column 12), its `{ }` on two lines under it, `else if (y)` under the `if`, braces of the `else if` in column 12, body column 16 — remarking this is right "if no braces are added" (i.e. the `while` body stays unbraced). Today whole-document formatting gives the same except `while (b) if (x)` stays on one line. Asked back: Q1 the fix's output for this run (A col 8 / B col 12, now recommended); Q2 whether whole-document formatting should break the embedded `if` of `while (b) if …` onto its own line, superseding the 2A follow-up's 'braces under `if`' for that shape.

- Batch-3 follow-up answer: the maintainer said that by the rules, `if (x)` should be reported for standing next to `while (b)`, `{ }` for standing next to `if (x)`, and `else if` for standing next to the `if`, so a Fix All should break everything; how the code fix is implemented is open to us, but if it goes through the formatter there must be no special handling for this shape — the output is whatever the general mechanism gives; otherwise `{` always goes under the `else` of an `else if`, or under the `if` for a plain `if`. Lead check on `main` (`scripts/apply-fix.sh` RH5103/RH5402/RH5403/RH5405/RH5406/RH5407/RH5204 on the input): only RH5403 reports, once (the `{ M(b, y, x); }` block); none of the three line breaks the maintainer expects is reported by any rule today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author for the full draft? | Fresh agent | Its context growth is 130k with a cold cache (last response >5 min ago), above the ~50k cold threshold | Process only | — |
| 2 | spec author | Rewording FMT-PIPE-017 vs a new requirement for the `else if` target | New requirement FMT-PIPE-036; FMT-PIPE-017 names the exception | Keeps the general first-token rule intact and the exception testable on its own | Spec structure only; the output is answer 1A | 37ded60 |
| 3 | spec author | How the `else` column reaches the phases | New input fact *Else column* in FMT-PIPE-024 for `FormatNodeInDocumentAsync`; reusing the first-token column rejected (it would break lines aligned to an anchor on the condition line) | Smallest statement that gives exactly answer 1A | Internal mechanism | 37ded60 |
| 4 | spec author | Change FMT-BREAK-002? | Leave unchanged | Its conflict with FMT-PIPE-018 concerns only a member-body target that no caller passes (`sdd/policy.md`, *Supported inputs*) | No caller reaches it | 37ded60 |
| 5 | spec author | Answered-pattern cases of answer 1A (braces under the `else`) | (a) `else if … else` chain: the trailing `else` and its block go under the first `else`; (b) WITHDRAWN — contested by the skeptic (03): answer 1A's two reasons disagree for an `else` behind other code; now output question 2 of batch 2; (c) `else /* c */ if (y) { … }`: braces under the `else`; (d) a condition line aligned to an anchor keeps its alignment | Each follows from "braces under the `else`" with exactly one output | Covered by answer 1A as an answered pattern (`maintainer.md`) | 37ded60 |
| 7 | skeptic | Path 2 (trailing `else { … }` of an `else if` chain) and path 3 (chain of one-line `else if`s) | Follow answer 1A (column 8); list both in the change doc, path 2 also as a spec example | Answer 1A's reason gives exactly one output for each (an `else` starting its line) | Answered pattern of 1A; shown to the maintainer in batch 2's message | (spec amendment) |
| 8 | skeptic | Keep the new *Else column* fact after answer 2B? | Spec author decides on re-derivation; skeptic recommends using the existing *Line-start column* fact | Answer 2B makes the line-start column the value | Internal | (spec amendment) |
| 9 | spec author (04) | Keep an input fact after 2B? | Yes/no fact *Else-if line* instead of *Else column*; value from the existing line-start column | A detached `else if (y)` and `a++; if (y)` look the same to the phases but answer 1A lays them out differently; passing the line-start as first-token column would move anchored condition lines | Internal mechanism | e141ba4 |
| 10 | lead | `while (b) if (x) { } else if (y) { … }` fix output (batch 3) | FMT-PIPE-036 as written: line-start column 8, no extra fact for the loop-header shape | Maintainer: no special handling, the output is what the general mechanism gives; column 12 would need one more fact | Decided by the maintainer's batch-3 reply | e141ba4 |
| 11 | lead | Publish diff check after text-only post-audit fixes | Compare against 7de5f58 (audited SHA plus the text-only fixes proven by verify-text-only) | lead.md §7: a passing text-only proof needs no second audit | Text only | 7de5f58 |
| 6 | spec author | Context entry point (FMT-PIPE-018) for the `else if` target | Left undecided by FMT-PIPE-036's coverage sentence | No caller reaches it | No caller reaches it | 37ded60 |

## Follow-up candidates

- Analyzer gap (maintainer's batch-3 reply): no rule reports, in `while (b) if (x) { } else if (y) { M(b, y, x); }`, (1) the embedded `if (x)` on the `while (b)` line, (2) the block `{ }` on the `if (x)` line, (3) the `else if` on the line of the preceding `if`'s block; the maintainer expects these to be reported so a Fix All breaks everything, giving `while (b)` ⏎ `if (x)` (col 12) ⏎ `{` ⏎ `}` ⏎ `else if (y)` ⏎ `{` … (the layout the maintainer showed). Checked rules on `main`: RH5103, RH5402, RH5405, RH5406, RH5407, RH5204 no-diagnostic; RH5403 reports only the last block. Source: 00-lead (Maintainer answers, batch 3).
- (auditor hint for the 2A candidate) Three places state the brace column of an `else if` body and agree today: SHARED-BRACE-002 (`StatementBracesCodeFixProviderBase.FindLineAnchor`, RH5405/6/7 brace fixes), whole-document indentation, FMT-PIPE-036; the 2A follow-up must check all three.
- The 2A whole-document candidate, amended by the maintainer's batch-3 layout: for `while (b) if (a) …`, whole-document formatting should put the embedded `if` on its own line one level deeper under the `while` (maintainer's layout), rather than keep it on the `while` line with braces under the `if`; the `L: if (a)` part of 2A stands.
- (04-spec-author addition to the 2A/RH5204 candidate) `else while (y) { … }` and `else /* a⏎ b */ if (y) { … }`: this run keeps their braces under their keyword, and RH5204 reports those lines.
- (03-skeptic addition to the 2A candidate) RH5204 reports braces placed under an `if` that does not start its line (`while (b) if (a)`, `L: if (a)`, the fix's kept output for `a++; if`); the 2A follow-up must decide RH5204 for the same shape (SHARED-DIAG-010 / FC-013).
- Whole-document formatting: braces of an `if` that does not start its line — `while (b) if (a) { … }` (braces today in column 12) and `L: if (a) { … }` (today column 8) — should stand under the `if` keyword, as the RH5403 fix writes them. Carries the maintainer's answer 2A of this run (decided, not an open question). Source: 00-lead (Maintainer answers).

## Worklist / next step

- 01-spec-author: verdict `shape question` (commit fb6daff). Output question 1 (RH5403 fix, statement that does not start its line; options A/B/C) asked as the run's first batch.
- 02-spec-author: spec written (37ded60). Change doc `sdd/changes/2026-12/else-if-target-under-else.md` (Draft). Lane check confirmed behavior-change.
- Open output question for the batch before the test implementer: `else // c` + `if (y) { … }` on its own line below the `else` (A: unchanged, braces under `if`, recommended; B: braces under `else`). Wording in 02-spec-author.md (Output questions).
- 03-skeptic: verdict output question (c522d23). Premise real and reached via RH5403 only; member-body example unreachable; no `else if` input fact exists. Two more reached paths under 1A: trailing `else { … }` of an `else if` chain, and a chain of one-line `else if`s (both moved from column 8 to 13 on `main`) — answered pattern of 1A; change doc must list them. Internal recommendations: if Q2 answer is B, drop the *Else column* fact (Line-start column suffices); add `else while` as other-side input; fix the spec author's `else /* a⏎ b */ if` note.
- Batch 2 asked: Q1 `else // c` ⏎ `if (y) {…}` (rec. A unchanged); Q2 `} else if (y) { … }` / `if (x) { } else if (y) { … }` (A under `else` col 10/19; B line start col 8, rec.; C main).
- Batch 2 answered (1A, 2B). Lead accepts the change doc once amended.
- 04-spec-author: spec written (e141ba4), change doc Accepted (`sdd/changes/2026-12/else-if-target-under-else.md`). FMT-PIPE-036 uses the line-start column; new yes/no fact *Else-if line* in FMT-PIPE-024 (spec author kept a fact against the skeptic's recommendation: detached `else if (y)` and `a++; if (y)` are indistinguishable otherwise; accepted as decision 9).
- Batch 3 asked (before the test implementer): `while (b) if (x) { } else if (y) { … }` — A line start column 8 (rec., written), B column 12.
- Batch 3 decided (decision 10): spec unchanged.
- 05-test-implementer: tests written (a20bdc2). 15 new RH5403 tests fail on main (column only), 7 other-side pass; detached-root: 2 updated + 2 new (3 fail). Architecture green.
- 06-implementer: tests pass (0778e2a); 4 production files, +58/-4, no new type. Flaky wall-clock `LongExpressionCostTests.ParenthesizedConditionalChainGrowsLinearly` failed once in a full run, passed on rerun (path unaffected).
- 07-cleaner: clean (639c9a3), Release build 0 warnings.
- 08-spec-checker: consistent, no findings (ba173ab). Branch up to date with origin/main.
- Build green. 09-auditor: pass with comment/documentation findings only (bd323b2). **Audited SHA: 5b7ca0f57c5dedba55b08bbfc1abcd9fb0e3886d**. Findings: (1) stale XML remarks on `FormatNodeInDocumentAsync` (ReihitsuFormatter.cs 171–177) → cleaner; (2) FMT-PIPE-018 second paragraph lacks the FMT-PIPE-036 exception → spec author; (3) change doc lacks the batch-3 decision (column 8 from the general mechanism, column 12 rejected) → spec author. Hint for the 2A follow-up: SHARED-BRACE-002 (`StatementBracesCodeFixProviderBase.FindLineAnchor`), whole-document indentation, and FMT-PIPE-036 all state the `else if` brace column.
- 10-cleaner (4bd84b1) and 11-spec-author (7de5f58): text fixes done. `verify-text-only.sh --base 5b7ca0f --head worktree`: PASS (7 files, 1 C# documentation-only). No second audit. Post-audit reference for the publish diff check: 7de5f58dde786cef6ff71d237eaf0563edef1477 (audited SHA + proven text-only fixes).
- 13-issue-manager: filed thoenissen/Reihitsu#2232 (formatter: 2A + amendments) and thoenissen/Reihitsu#2233 (analyzer gap); no duplicates.
- Next: wait for validator (12); then publish.
