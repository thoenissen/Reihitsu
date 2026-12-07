# Lead — thoenissen/Reihitsu#956

- Issue: thoenissen/Reihitsu#956 — one switch-expression arm per line, and argument lists laid out like parameter lists. Label `agent-filed`: goals are proposals. Milestone 1.7.0.
- Slug: `switch-arms-argument-lists`
- Branch: `claude/squad-956-jd9so1` (designated by the session). Draft PR: #2143.
- Lane: behavior change — the issue requests changed formatter output (new requirements replacing non-goals of `sdd/specs/formatter/line-breaks.md`).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if there are follow-up candidates. None skipped.

## Context from the issue and its comments (summarized; all comments carry the agent footer, so they are context, not maintainer clarifications)

- The issue cites decisions Q4 and Q6 recorded on thoenissen/Reihitsu#918 (an agent-written comment recording them as decisions): one switch-expression arm per line; argument lists laid out like parameter lists (leading comma moves up, a `)` on its own line follows the last argument); formatter only.
- The leading-comma half of part 2 is already done (thoenissen/Reihitsu#1635, FMT-BREAK-012/FMT-BREAK-038). The analyzer rule for commas was split to thoenissen/Reihitsu#1739; this issue stays formatter-only.
- Remaining per the issue's own status section and a later inventory comment: (a) a closing `)` of a multi-line argument list on its own line — either it follows the last argument, or the shape is kept and RH5102 stops reporting it (SHARED-DIAG-010); attribute argument lists named as further instances; (b) one switch-expression arm per line, including a comma that starts a line between arms, and an arm behind a multi-line arm value (anonymous method / block lambda) staying on the closing brace's line. Both are described there as open output choices.
- Triage note: this issue runs alone.

## Maintainer answers

First batch (questions 1–4 of 01-spec-author.md), answered "as recommended": 1A, 2A, 3A, 4A.

1. `)` of an argument list on its own line: A — it joins the last argument (or `(` in an empty list), for calls, object creations, and constructor initializers, also behind a multi-line last argument such as a block lambda; a `//` comment in front of `)` keeps it on its own line.
2. Attribute argument lists: A — they join too.
3. Switch-expression arms: A — every arm starts its own line, commas (including a trailing comma) stay behind their arm, also after a multi-line arm value (nested switch, anonymous method, block lambda).
4. A comma that starts a line between arms: A — it moves behind the previous arm, and the next arm starts its own line.

Second batch (03-skeptic.md, questions 5 and 6), answered "as recommended": 5A, 6A.

5. An argument that spans lines only because a nested argument list's `)` was on its own line: A — the `)` join counts like the `(` join; `Foo(Bar(1⏎), 2)` → `Foo(Bar(1), 2)`, `Foo($"{Bar(1⏎)}", 2)` → `Foo($"{Bar(1)}", 2)`; a collection expression in between still counts it (stays one element per line).
6. RH5206 rule page: A — the last sentence of the passage becomes "The code fix lays the switch expression out as the formatter does, which also puts each arm on a line of its own."

Third batch (04-spec-author.md, question 7), answered "as recommended": 7A — the RH5206 page keeps "The code fix applies this layout automatically, and it also puts each arm on a line of its own." (no formatter mention; convention unchanged).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Does "argument list" in question 1 cover every parenthesized argument list (calls, object creations, constructor initializers, primary-constructor base arguments, collection-expression `with(…)`)? | Yes, one requirement for the node kind | One syntax kind, already treated alike by FMT-BREAK-012; listing kinds one by one would miss the next | The maintainer's answer to question 1 decides the output; the scope is the same node kind the existing comma requirement covers | — |
| 2 | spec author | Treat the agent-written decision record on #918 (Q4, Q6) as maintainer answers? | No; ask questions 1 and 3 too | `sdd/policy.md` *Issue intake*: an agent-footer comment is agent text | Asking decides it | — |
| 3 | spec author | Write the comma placement between switch arms as a new requirement, or extend FMT-BREAK-038? | Extend FMT-BREAK-038 | Same decision as the other comma lists | Answer 4A decides the output | 50b1d52 |
| 4 | spec author | Specify whether a collection expression or conditional holding a nested `)`-wrapped argument counts as wrapped? | ~~Leave unspecified~~ Reversed at the skeptic (row 5) | — | — | — |
| 5 | skeptic | Reverse row 4? | Yes: FMT-BREAK-022 (collection: counts) and FMT-BREAK-018 (conditional: does not count) already decide these; tests lock them | Unchanged requirements decide the output | Unchanged requirements decide it | — |
| 6 | skeptic | Spec amendments: FMT-BREAK-059 in FMT-BREAK-040's one-sentence form; FMT-BREAK-014 names FMT-BREAK-059 joins; RH5101-003 + Uses name FMT-BREAK-059 and appear under the change doc's affected requirements | Take all | Covers every nesting depth; keeps FMT-BREAK-014 idempotent | Wording follows answered/unchanged outputs | — |
| 7 | skeptic | Architecture finding: the removed-line-break rule is stated in ~9 requirements | Fix narrowly (row 6) and file a follow-up to state it once | Structural rewrite of the spec is outside the issue | Spec text only | — |
| 8 | skeptic | Issue goals: leading-comma half and the RH5102 status note are stale; two PRs proposed | Drop the stale parts; one PR | Already done / not true on main | Nothing changes | — |
| 10 | spec author (04) | FMT-BREAK-022 also names FMT-BREAK-059; FMT-BREAK-012 keeps its explicit mention; FMT-BREAK-046 not named | Accept | Wording only, no behavior change | Spec text | 2bc9e7f |
| 11 | lead | Answer 6A's sentence mentions the formatter, which rule-page conventions forbid (RuleDocumentationConventionTests) | Keep the convention-compliant wording for now; ask output question 7 (04-spec-author.md) in the batch before the auditor | Not blocking tests | Asked as Q7 | 2bc9e7f |
| 9 | skeptic | Pre-existing `/** */` blank-line case in initializers/switch | Drop, no follow-up | Rare input class (`sdd/policy.md`, Code-fix coverage) | Not changed | — |

## Follow-up candidates

- New-rule candidate: closing `)` of an argument list on the line of its last argument (argument-list counterpart of RH5106; RH5106 title mentions "argument" but covers parameters) — 03-skeptic.md.
- New-rule candidate: each switch-expression arm starts its own line — 03-skeptic.md.
- Architecture: state once how a line break removed by a line-break-phase join counts for the surrounding construct (FMT-BREAK-012/014/018/022/039/040/041/047/058) — 03-skeptic.md.

## Audited SHA

bf96b88368cbe1a4d99058716ca8bbec283f9100 (auditor 10: pass, text cleanup; base origin/main 2647cdf)

## Open worklist / next step

- Done: spec author 01 (shape questions; answered 1A–4A), 02 (full draft, 50b1d52), skeptic 03 (answered 5A, 6A), spec author 04 (amendments, change doc Accepted, 2bc9e7f), test implementer 05 (28bfa4e, 02474d8; 47 formatter + 8 analyzer tests fail as intended).
- Open output question 7 (04-spec-author.md): RH5206 page wording vs. rule-page convention — ask in the batch before the auditor.
- Implementer 06 done (99ff0c3 production, c000892 handover): all tests pass in Debug.
- Cleaner 07 clean (f7499c4).
- Spec checker 08 consistent, no findings (fbdcc45).
- Output question 7 answered 7A; page already holds that wording. Change doc's Decisions records the conflict; the spec author records 7A there only if the auditor finds it missing.
- Spec author 09 recorded 7A in the change doc (c6dac68).
- Auditor 10 (a0ab181): pass, two comment findings (RH5206 analyzer comment l.95-96; summaries in LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine and LineBreakPhase).
- Cleaner 11 fixed the comments (993cd9b); TEXT-ONLY PROOF: PASS against bf96b88, no second audit.
- Validator 12 pass (c142f59).
- Next: issue manager (13) with the three follow-up candidates, then note, delete sdd/work, trigger, PR.
