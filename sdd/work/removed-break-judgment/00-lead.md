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

- Batch 1, Q2 (escalation 10: declare a lambda attribute list inside an index unsupported): **2A — not declared.**
- Batch 1, Q1 (index vs argument list for the line break behind a lambda's attribute list): **answered `1A + D later`** — option A of 02-skeptic.md: in an index (element access, conditional element access, implicit element access), the line break the phase writes behind a lambda's attribute list, and the splits it causes in a nested call, never count, so the index is joined; argument lists keep counting it (unchanged). Option D (expression-bodied lambdas keep their attribute list on their line) becomes its own follow-up issue. Earlier note: The maintainer is unsure and wonders whether a single-line lambda should keep its attribute list on its line at all (today FMT-BREAK-027 puts a lambda's untargeted / `return:` / `method:` list on its own line, and RH5513 reports a lambda attribute list sharing its line with the next token). Lead posted the option (D) with today's outputs and its cost (FMT-BREAK-027 + RH5513/RH5527/RH5528 behavior change) and asked again.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Lane of #2146 (proposes docs) in a run with #2149 (bug-fix) | Bug-fix for both | #2146 also asks to decide the code side, which is #2149's goal; maintainer batched them; spec part is a clarification | Output is meant to stay unchanged | claim |
| 2 | Claim | Change doc required? | No | Spec restates existing behavior (clarification); code refactor keeps output | No requirement changes behavior | — |
| 3 | Spec author | New owner requirement or extend FMT-BREAK-039 | New FMT-BREAK-063, others point to it | 039 is the rule for one join only | Spec wording; examples match today's output | e5f6d5b |
| 4 | Spec author | State 063 as a principle ("every join") with joins as explanation | Accept; skeptic to attack the claim | A list misses members (findings.md, refuse by the cause) | Spec wording; sweep found no output difference | e5f6d5b |
| 5 | Skeptic | Architecture finding: one decision (element spans lines after the phase) at three call sites in `LineBreakListRewriter`, two prediction sets, two combining rules | Change the structure in this run, inside `LineBreakListRewriter` (escalation 9 if > ~100 production lines or a new type) | It is #2149's own goal; narrow fix would keep a second statement of the rule | Output decided by unchanged requirements and the pending answer | — |
| 6 | Skeptic | D1: angle-bracket lists (type parameters) not idempotent, e.g. `class C<[A(int⏎.MaxValue)] T,⏎U>` | Fix in the run | FMT-BREAK-014 + FMT-PIPE-004 decide the joined first-pass output | Unchanged requirements demand it | — |
| 7 | Skeptic | Adjust #2149 goals (agent-filed) | "Every list kind counts the same line breaks, with at most the difference the answer leaves"; "output unchanged except where an unchanged requirement or an answered output question demands otherwise" | Issue text predates #2147/#2167; D1 must change | Goal wording only; D1 decided by requirements, D2 by the answer | — |
| 8 | Skeptic | Spec author's follow-up candidate (lambda-attribute break in index vs argument list) | Pulled into the run as shape output question 1 | It is #2149's remaining difference between list kinds; D2 is the same decision | Asked to the maintainer | — |
| 9 | Spec author 03 | Index holding a collection expression with an attributed lambda (`m[(Func<int, int>[])[null, [A] (int x) => x],⏎1]`) — ask or decide? | Decided, reading (a): the collection's line breaks count (FMT-BREAK-022), the index stays wrapped | Answer 1A names the splits of a nested call; FMT-BREAK-022 and FMT-BREAK-014 as written decide the collection; no second reading gives another output | Unchanged requirements decide it | 23ff653 |
| 10 | Spec author 03 | Collection expression whose later element is an attributed lambda is not idempotent on `main` (`Func<int, int>[] g = [null, [A] (int x) => x];`, also in an argument list and in an index) — safety rail | Tentative adjacent fix: test implementer reproduces the cells (expected output decided by FMT-BREAK-022 + FMT-PIPE-004: one element per line on the first pass); implementer fixes it when it lies in a component the run changes and stays small; otherwise it becomes a `bug` follow-up named first under Review notes. The index cell (decision 9) must not ship non-idempotent if the run changes its output | Safety rail must not be kept in an output the run changes; pre-existing outside the run's component otherwise | Output decided by unchanged requirements | — |
| 11 | Test implementer 04 | `LongExpressionCostTests.IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter` fails on `main` (ratio 14, limit 4) | In the run: the implementer meets it within the one-owner judgment of decision 5; if it cannot without growth beyond that structure, the lead narrows it to a follow-up and the test leaves the run with it | It sits on the judgment the run restructures and answer 1A changes; argument lists already pass | Cost only, no output | — |
| 12 | Implementer 05 | Decision 10 outcome: collection-expression cells still non-idempotent; cause in `LineBreakInitializerRewriter` (runs before the attribute formatter and the list rewriter, would have to predict both) | Not an adjacent fix: `bug` follow-up (safety rail, named first under Review notes); the three tests in `CollectionExpressionAttributedLambdaTests.cs` leave the run with it, removed by the test implementer, their inputs and expected outputs carried in the follow-up | Outside the run's component, structural cause; the run does not change these outputs (index cell first pass identical to `main`) | Output unchanged from `main` | — |
| 13 | Implementer 05 | Decision 11 outcome | Cost test passes with the one judgment; stays in the run | — | Cost only | f4cafb9 |

## Follow-up candidates

- `bug` (safety rail: idempotency, FMT-PIPE-004): a collection expression whose later element is a lambda with an attribute list needs a second pass — `Func<int, int>[] g = [null, [A] (int x) => x];`, the same as an argument, and inside an index (`m[(Func<int, int>[])[null, [A] (int x) => x],⏎1]`, which stays wrapped by decision 9). FMT-BREAK-022 + FMT-PIPE-004 demand one element per line on the first pass. Structural cause: `LineBreakInitializerRewriter` decides FMT-BREAK-022 before `AttributeTargetFormattingRewriter` and `LineBreakListRewriter` write their line breaks. Exists on `main`. Tests and expected outputs: `06-test-implementer.md` (removed CollectionExpressionAttributedLambdaTests). Source: 03-spec-author.md, 05-implementer.md.

- Whole-document formatting grows roughly with the square of the input size for wrapped index, type-parameter, nested type-argument and nested argument lists (scratch probe at 8× input: 19×, 57×, 22×, 219×). Outside this run's judgment. Source: 04-test-implementer.md.

- Option D from batch 1 (maintainer: "D later"): a lambda with an expression body keeps its attribute list (no target, `return:`, `method:`) on the lambda's line, e.g. `Func<int, int> f = [A] (int x) => x;` and `P([A] (int x) => x, 1);` stay on one line (today `[A]⏎(int x) => x`). Needs FMT-BREAK-027, RH5513, RH5527, RH5528 (analyzers, code fixes, rule pages) to change together; open question inside: whether block-bodied lambdas (`[A] (int x) => { … }`) keep the list on their line too. If accepted, it deletes FMT-BREAK-014's exception for the line break behind a lambda's attribute list. Source: maintainer answer, batch 1.

- (Moved into the run as output question 1, decision 8.) A line break the phase writes behind a lambda's attribute list counts in an argument list (`N([A] (int x) => x, 1);` → one argument per line) but not in an index list (`_ = m[[A] (int x) => x,⏎1];` → `m[[A]⏎(int x) => x, 1]`). Output question carried in the follow-up; this run keeps the difference. Source: 01-spec-author.md.

## State

- Last step: skeptic (02) — #2149 output question (shape), D1 decided, architecture finding decided; #2146 proceed.
- Batch 1 answered: 1A + D later, 2A. 'Before' outputs verified with scripts/format.sh (idempotent).
- Last step: spec author 03 — answer 1A and D1 written into FMT-BREAK-014 (23ff653); lane check confirmed.
- Last step: test implementer 04 — #2149 reproduced (D1 4 tests, 1A 5 tests, collection 3 tests failing; one cost check failing), #2146 FMT-BREAK-063 tests pass (b5ebdf2, 266fbeb).
- Last step: implementer 05 (f4cafb9) — one judgment `SpansLinesAfterThisPass`, D1, 1A, cost cell green; collection cells left (decision 12).
- Last step: test implementer 06 (6012c28) removed CollectionExpressionAttributedLambdaTests.cs; inputs/outputs for the follow-up are in 06-test-implementer.md. Formatter 9175 green.
- Last step: cleaner 07 (15e64e0) clean, Release 0 warnings.
- Next: spec checker (08).
