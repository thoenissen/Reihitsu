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
| 1 | spec author 02 | Include typed range variables (`from int⏎y`) and `var` patterns in the join | Include | Follows the 1A principle (every place C# writes a type in front of the name it declares) | Visible, but covered by the maintainer's 1A answer and standing instruction to take recommendations | af65095 |
| 2 | spec author 02 | Extend FMT-SPACE-021 so a member's type and its name/`this`/`operator` get one space (`int?Get()` → `int? Get()`, also on one-line code) | Accept (recommended) | Without it the join writes `int?Get()` | Visible; taken under the maintainer's standing instruction to accept recommended options | af65095 |
| 3 | spec author 02 | RH5419-004: offer the indexer fix when the only break outside the parameter list is the type/`this` gap | Accept | Follows from FMT-BREAK-056 | Visible code-fix change; follows from answer 1A | af65095 |

## Follow-up candidates

1. Formatter: join a type declaration's keyword and its name (`class⏎C`, `namespace⏎N`, `record class⏎R`, …) — 02-spec-author.md, Follow-up candidates 1 (output question, recommends join).
2. Formatter: join a designation behind a recursive or list pattern (`o is { }⏎r`) — 02-spec-author.md, 2.
3. Formatter: `operator checked+` gets no space before the operator token; recommend `checked +` — 02-spec-author.md, 3.
4. Not a new issue: note on #1830 that this run joins `public int⏎P { get; set; }`, leaving #1830 only the comment-in-gap case — 02-spec-author.md, 4.

## Next step

Spec author handed over `shape question` (01). First batch answered 1A 2A 3A. Spec author full draft done (02, af65095), lane check confirmed. Next: skeptic (03). Earlier: first batch of output questions (Q1 join type/name; Q2 other head gaps, only if Q1=A; Q3 comment in gap, keep vs declare unsupported = escalation 10, only if Q1=A) asked in chat; waiting for the maintainer. Then continue/spawn the spec author for the full draft with the answers quoted.
