# Lead — decl-type-name-join

- Issues: thoenissen/Reihitsu#1829 (agent-filed), thoenissen/Reihitsu#2102 (agent-filed). Goals of both are proposals.
- Slug: `decl-type-name-join`
- Branch: `claude/squad-1829-2102-6geemp` (designated by the session); draft PR #2116.
- Lane: **behavior-change** for both. Both ask an output question on the same formatter gap — the line break between a declaration's type (or modifiers) and its name — which no spec decides today; a join is a new line-break requirement in `sdd/specs/formatter/line-breaks.md` with a change doc. #1829 covers fields, properties, events, methods, the modifier gap; #2102 adds locals and `foreach` iteration variables. Shared mechanism: the line-break phase.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Clarifications (summarized)

- Triage comments on both issues (agent footer, so agent text, not maintainer clarification): the two issues form one run on the line-breaks chain after #955/#1639 (both closed) and before #1830; the continuation column was decided by #953 (closed).
- A coordinator comment on #1829 states that keeping the break is today's output, with a continuation indent; the run verifies this.
- The issues recommend opposite options (#1829: keep, #2102: join). The output question goes to the maintainer.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): **1A, 2A, 3A** — join a declaration's type and its name on every declaration kind (first declarator only); also join the other head gaps (`delegate`, `event`, `implicit`/`explicit`, around `operator`); a comment in the gap keeps the break as written, nothing declared unsupported.
- Standing instruction from the maintainer: every further question that arises in this run is answered with the recommended option without asking; report to the maintainer only the result once the PR is ready. (Safety-rail defects are still never shipped; the recommendation there is always the safe option.)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 6 | implementer 06 | Stale test rows asserting a kept break for `foreach (var⏎y in a)` (ContinuationJoinTests line 721) and `from int⏎v` (QueryClauseKeywordJoinTests line 161) | Test implementer updates them to FMT-BREAK-056 | Rows contradict the new requirement | Output decided by answer 1A | 6d82069 |
| 7 | implementer 06 | FMT-BREAK-056 spec example (and its test) expects a blank line before the local function after the query statement; no blank-line requirement inserts it | Spec author fixes the example; test implementer mirrors | Unchanged blank-line requirements decide it | Unchanged requirements decide the output | 07ffb3b (spec) |
| 8 | implementer 06 | RH3202/RH3205 tests and change-doc examples expect the expression-body fixes to join and space the signature, but unchanged SHARED-BODY-003 says the fix leaves the rest of the member as written | Follow SHARED-BODY-003: spec author reworks the change doc (drop/replace the RH3202/RH3205 examples, narrow the "every fix joins its head" principle to fixes that format the head; check RH3206, RH3208–RH3210 claims); test implementer reworks the tests to the as-written signature | An unchanged requirement decides it (lead.md section 4) | Unchanged SHARED-BODY-003 decides the output | 07ffb3b (change doc) |
| 9 | implementer 06 | Follow-up candidate: FMT-BREAK-041 join inside a property/positional/list pattern runs after the pattern layout (`s is { Length: not⏎0 }`) | Drop, not filed | Rare input class, output stable, no safety rail | Nothing changes in this run | — |
| 5 | test implementer 05 | Follow-up candidate: an own-line comment between a declaration's type and its name (or behind `delegate`) gets a blank line before it (pre-existing) | Drop, not filed | Rare input class (a comment inside a declaration head); token order and comment kept, so no safety rail; policy drops candidates that only serve a rare class | Nothing changes in this run | — |
| 4 | skeptic 03 | Change doc's code-fix list names only RH3202/RH7101/RH5419/RH5401, but every fix formatting through the formatter can change (RH2001, RH3205, RH3206, RH3208–RH3210, RH5110, RH5113, RH5417, …) | Amend the change doc: state the principle and mark the list as examples (or list all) | Accuracy of the change doc | Each follows from its fix's existing format-as-the-formatter requirement plus answer 1A; no new output decision | f7e7590 |
| 1 | spec author 02 | Include typed range variables (`from int⏎y`) and `var` patterns in the join | Include | Follows the 1A principle (every place C# writes a type in front of the name it declares) | Visible, but covered by the maintainer's 1A answer and standing instruction to take recommendations | af65095 |
| 2 | spec author 02 | Extend FMT-SPACE-021 so a member's type and its name/`this`/`operator` get one space (`int?Get()` → `int? Get()`, also on one-line code) | Accept (recommended) | Without it the join writes `int?Get()` | Visible; taken under the maintainer's standing instruction to accept recommended options | af65095 |
| 3 | spec author 02 | RH5419-004: offer the indexer fix when the only break outside the parameter list is the type/`this` gap | Accept | Follows from FMT-BREAK-056 | Visible code-fix change; follows from answer 1A | af65095 |

## Follow-up candidates

1. Formatter: join the remaining declaration-head gaps — a type declaration's keyword and its name (`class⏎C`, `namespace⏎N`, `record class⏎R`, …; 02-spec-author.md, candidate 1, recommends join), plus the `using` keyword of a using declaration (`using⏎var w = …`) and the gap inside a `ref` type (`ref⏎int q = ref …`, also `ref` return types) (11-auditor.md). Structural cause: head keywords are enumerated one by one across FMT-BREAK-041 and FMT-BREAK-057.
2. Formatter: join a designation behind a recursive or list pattern (`o is { }⏎r`) — 02-spec-author.md, 2.
3. Formatter: `operator checked+` gets no space before the operator token; recommend `checked +` — 02-spec-author.md, 3.
5. Analyzer (P11, rule's own gap, predates the run): RH5408 does not report `public int⏎P { … }` (RH5408-002), RH5401/RH5419 do not report `int⏎P => 1;` / `int⏎this[int i] => i;`; output question, recommends report — 03-skeptic.md.
4. Not a new issue: note on #1830 that this run joins `public int⏎P { get; set; }`, leaving #1830 only the comment-in-gap case — 02-spec-author.md, 4.

## Next step

Spec author handed over `shape question` (01). First batch answered 1A 2A 3A. Spec author full draft done (02, af65095), lane check confirmed. Skeptic done (03, a225cc6): proceed, no questions. Spec author amendment done (04, f7e7590): change doc Accepted, fix list = principle + measured examples (accepted). Test implementer done (05, 4453737): 44 formatter + 20 analyzer tests fail as expected. Implementer done (06, 046efd9 prod, 072de49 handover): test disputed, 7 cases — decisions 6–8. Spec author 07 done (07ffb3b). Next: test implementer 08 done (6d82069, d3bb4f8): formatter/analyzer/architecture 0 failures. Cleaner 09 clean. Spec checker 10 consistent (bb6d025). Main merged (up to date), build green. Auditor 11 (d94874f, audited SHA 5a63513491815c48d85f3d36c9670524eef36d06): one medium test-only finding (own-line comment tests assert only the second line break). Repair round 1: test implementer 12 done (32ceae4). Cleaner 13 clean (bd53a85). Next: spec checker (14), auditor on repair (15), validator. Earlier: first batch of output questions (Q1 join type/name; Q2 other head gaps, only if Q1=A; Q3 comment in gap, keep vs declare unsupported = escalation 10, only if Q1=A) asked in chat; waiting for the maintainer. Then continue/spawn the spec author for the full draft with the answers quoted.
