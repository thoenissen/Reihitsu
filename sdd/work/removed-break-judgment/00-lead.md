# Lead — removed-break-judgment

- Issues: thoenissen/Reihitsu#2149 (agent-filed), thoenissen/Reihitsu#2146 (agent-filed). Goals of both are proposals.
- Branch: `claude/lucid-mayer-593msp` (session-designated). Draft PR: thoenissen/Reihitsu#2226.
- Slug: `removed-break-judgment`.
- Lane: **bug-fix** (production refactor with unchanged output, plus a spec clarification; no change doc).
  - #2149 proposes bug-fix: one owner in `LineBreakListRewriter` for "does a list element span lines after the phase", and one spec statement of the counted joins.
  - #2146 proposes docs, but its goal also asks to decide whether the code derives the judgment from one place, which is #2149's code goal; the maintainer's triage (2026-12-07) batched both as one run. Its spec goal is a clarification of existing behavior. Claimed as bug-fix with #2149.
- Roles: spec author (clarification: one requirement for how a removed line break counts, others point to it, enumerations completed) → skeptic → test implementer (pin current output of the list kinds whose judgment moves; coverage first) → implementer → cleaner → spec checker → auditor → validator. None skipped.
- Intake check: text goal does not hold on `main` (the spec still repeats the enumeration in FMT-BREAK-012, 014, 018, 022, 039, 040, 041, 046, 047, 053, 056, 058, 059, 061, 062); code goal does not hold (`HasElementSplitSignal`, `CanSafelyCollapseBracketedArguments`, `IsMultiLineAfterAttributeFormatting`, `IsMultiLineAfterLaterJoins` in `LineBreakListRewriter.cs`). Run goes on.
- Clarifications (summarized): triage on 2026-12-07 put both issues in milestone 1.8.0 as one run, after #2148. #2148 (parameter list wrapped only by a parameter's attribute list returns to one line) was decided and shipped in PR #2167: that output is decided; a shared judgment keeps today's output there. Formatter output is to stay unchanged except where an answered output question says otherwise.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane of #2146 (proposes docs) in a run with #2149 (bug-fix) | Bug-fix for both | #2146 also asks to decide the code side, which is #2149's goal; maintainer batched them; spec part is a clarification | Output is meant to stay unchanged | claim |
| 2 | Claim | Change doc required? | No | Spec restates existing behavior (clarification); code refactor keeps output | No requirement changes behavior | — |
| 3 | Spec author | New owner requirement or extend FMT-BREAK-039 | New FMT-BREAK-063, others point to it | 039 is the rule for one join only | Spec wording; examples match today's output | e5f6d5b |
| 4 | Spec author | State 063 as a principle ("every join") with joins as explanation | Accept; skeptic to attack the claim | A list misses members (findings.md, refuse by the cause) | Spec wording; sweep found no output difference | e5f6d5b |

## Follow-up candidates

- A line break the phase writes behind a lambda's attribute list counts in an argument list (`N([A] (int x) => x, 1);` → one argument per line) but not in an index list (`_ = m[[A] (int x) => x,⏎1];` → `m[[A]⏎(int x) => x, 1]`). Output question carried in the follow-up; this run keeps the difference. Source: 01-spec-author.md.

## State

- Last step: spec author (01) — spec written, FMT-BREAK-063 added; lane check confirmed bug-fix.
- Next: skeptic (02).
