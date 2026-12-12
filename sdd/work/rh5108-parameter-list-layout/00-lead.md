# Lead — rh5108-parameter-list-layout

- Issue: thoenissen/Reihitsu#2265 — `agent-filed` (goals are proposals). Labels: enhancement, analyzer, agent-filed. Milestone comment (triage, agent text): 1.8.0, own run.
- Branch: `claude/affectionate-maxwell-3jhac1` (session-designated). Draft PR: #2296.
- Slug: `rh5108-parameter-list-layout`
- Lane: **behavior-change** — the issue requests changed code-fix output (the RH5108 fix, and possibly RH5105/RH5106, lay out the whole parameter list as the formatter does) with spec rewrites and a change doc.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.
- Maintainer clarifications: none. The issue's output question (A: lay out the whole list; B: keep moving only the first parameter) is unanswered; the triage comment is agent text.

## Intake check (main 851157a)

`scripts/apply-fix.sh` on `main`, fixtures in /tmp:

- RH5108, input `void M(\n        int a,\n        int b)`: fix gives `void M(int a,\n        int b)` — `int b` keeps its old indentation.
- RH5105, input `void M\n        (int a,\n        int b)`: fix gives `void M(int a,\n        int b)` — same divergence.
- RH5106, input `void M(int a,\n        int b\n        )`: fix gives `void M(int a,\n        int b)` — same divergence.
- `scripts/format.sh` on all three inputs gives `void M(int a,\n           int b)` (continuation aligned under the first parameter).

Result: the goal does not hold yet; the run goes on. RH5105 and RH5106 show the same divergence on this shape.

## Maintainer answers

Batch 1 (shape questions from 01-spec-author.md), answered "as recommended":

- Q1 (RH5108, rest of the list): **A** — the fix lays out the whole parameter list as the formatter and the RH5107/RH5109 fixes do; shared-line lists like `N(\n int a, int b,\n int c)` are split one per line aligned under the first parameter.
- Q2 (RH5105, RH5106): **A** — both fixes lay out the whole parameter list too (RH5106 including lambdas, anonymous methods, primary constructors it reports).
- Q3 (comment elsewhere in the list): the maintainer asked why 1 and 3 should differ, since the comment only trails. Lead offered a new option **C**, confirmed: a `//` or `/* */` comment at the end of a parameter's line (end-of-line trailing comment) gets the whole-list layout as in 1A, the comment stays in place (`void M(int a, // first` / `int b)` aligned under `int a`, as asked with the formatter's output). A comment on its own line between parameters, a comment between two parameters on the same line (`int a, /* x */ int b`), or a directive keeps today's single-gap output: only the first parameter (RH5108) / the parenthesis (RH5105/RH5106) moves.

Batch 2, answered "as recommended, also for follow ups questions":

- Q1 (re-ask of batch-1 Q3, list holding a comment): **A** — no fix offered (RH5105, RH5106, RH5108) when the parameter list holds any comment, directive, or disabled text; replaces 3C. Once the comment leaves the list, the fix lays out the list as in 1A.
- Q2 (escalation 10, declare comment/directive in a parameter list unsupported): **B** — not declared.
- Q3 (rule pages, How to fix it): **A** — the new second sentences of change doc section 7.
- Q4 (only if 3C kept): moot under Q1 A; the maintainer said "as recommended" for it too (A), which has no effect.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec | Accept the change doc | Accepted (Status set by spec author 04) | Skeptic ran, its amendment written, maintainer answers carried out | Visible changes are the ones the maintainer answered | ce0ccc9 |
| 2 | spec | RH5108-005: withhold the RH5108 fix in a document with a syntax error | Accept (skeptic recommends) | SHARED-FIX-011; one condition for the fix | Rare class (document does not compile); withholding a fix for a rare class is not in question | 6281365 |
| 3 | spec | RH5105 edits the gap before `(` itself, then formats | Accept (skeptic recommends) | FMT-PIPE-017: the rule's own correction, not a prediction | Internal mechanism; output answered in 2A | 6281365 |
| 4 | spec | Spec author also updated SHARED-WS-003 example, token-gap-fixes non-goal, RH5115/RH5116 `Why` (stale once RH5105 leaves SHARED-WS-003) | Accept | Keeps specs true; spec wording only | Spec text, no output change | ce0ccc9 |
| 5 | impl | RH5107/RH5109 fixes switched to the new shared parameter-part helpers in `ConstructPartsCodeFixUtilities` | Keep (adjacent cleanup) | One owner for the parameter-list guard (FC-015); ~10 lines each, same component, tests pass unchanged | No behavior change; RH5107/RH5109 tests unchanged | b1460a8 |
| 6 | impl | Delete `CollapseTokenGapCodeFixProviderBase` and its code-owner entries in specs | Keep | No users left | Internal type and spec header | b1460a8 |
| 7 | audit 09 | Finding #1 (architecture: RH5105's text join and the layout-only mode both decide a part's column move; a first parameter on the `(` line that spans lines gets torn) | Refuse the class by its cause: withhold the RH5105 fix when a parameter that starts on the `(` line spans lines; record in RH5105's spec; tests for right shift, left shift, one-parameter list, raw-string member, and the boundary that holds. Routed spec author → test implementer → implementer; not a repair round | Rare class (an RH5105 violation with a multi-line first parameter); `findings.md` *Refuse the class first*; a cheap syntactic check. No declarable shape (valid syntax the formatter handles), so no escalation 10 | Withholding a fix for a rare class is not in question (`maintainer.md`) | 6cd4ced, 886b566, 1da5784 |
| 8 | audit 09 | Finding #2: Fix All of RH5105/RH5106/RH5108 over many lists in one document now grows quadratically (DocumentOrderFixAllProvider), same as RH5107/RH5109 | Accept parity with RH5107/RH5109; follow-up on the provider's per-fix whole-document cost | New mechanism, shared with existing fixes; only extreme documents (1600+ reported lists) are slow | Cost, not output | — |
| 9 | audit 09 | Hint: unreachable fallback branch in RH5105 `ApplyCodeFixAsync` | Keep the branch: it is the nullable check of `GetSyntaxRootAsync`/`Parent` that other providers make; removing it needs `!` (unused in `src`) or a throw needing its own requirement | Implementer 12 tried a tree-edit alternative, it failed | Dead code only | 1da5784 |
| 10 | audit 15 | Hint: pre-existing on main, the RH5105 join moves only the first line of multi-line code behind `)` on the `(` line (`int E⏎ (int a) => a +⏎ 1;`) | Drop, not a follow-up | Only serves a rare input class (an RH5105 violation whose joined line carries multi-line code); no output damage, columns only; `lead.md` *Follow-ups* | Unchanged by the run | — |

## Follow-up candidates

- RH5101 and RH5102 fixes keep private copies of the argument-list parts and guard; move them to shared helpers in `ConstructPartsCodeFixUtilities` for one owner (no behavior change). — 06-implementer.md
- `DocumentOrderFixAllProvider` Fix All costs grow quadratically with the number of reported constructs in one document (RH5105–RH5109 measured: 1600 lists ~12–14 s, 3200 lists ~56–67 s, Debug); per-fix whole-document checks and formatter run. — 09-auditor.md

## State

- Last step: spec author 01 handed over `shape question` (3 output questions: 1 RH5108 rest of list, 2 RH5105/RH5106 extension, 3 comment elsewhere in the list). Lead verified Q1 boundary outputs with format.sh/apply-fix.sh.
- Batch 1 answered: 1A, 2A, 3C.
- Spec author 02: spec written (6281365). Change doc `sdd/changes/2026-12/parameter-list-fixes-lay-out-list.md` (Draft). Open output questions for batch 2: (a) comment at end of a line inside a parameter, rec. B; (b) multi-line `/* */` ending a line, rec. B; (c) new *How to fix it* texts, rec. adopt; (d) comment trailing `(` for RH5105/RH5106 (`void Q( // all`), written on layout side — lead asks it as a question (the answer named a parameter's line).
- Skeptic 03 (0837008): output question. Answer 3C rested on a wrong premise from batch-1 Q3 ("common code"); lead verified RH5035 reports a trailing comment in a parameter list (`scripts/apply-fix.sh --diagnostics-only RH5035`). 1A/2A stand. Escalation 10 raised (declare comment/directive in parameter list unsupported, rec. not declare).
- Batch 2 asked: Q1 re-ask 3 (A withhold for any comment/directive, rec.; C as answered); Q2 escalation 10 (rec. B not declare); Q3 How-to-fix texts (rec. adopt); Q4 only if C stays: 4a comment inside a parameter, 4b multi-line /* */, 4c comment trailing `(` (rec. A layout for all three, skeptic's recommendation over spec author's B).
- Batch 2 answered: 1A, 2B, 3A (4 moot).
- Spec author 04 (ce0ccc9): spec written, change doc Accepted. Rule-page text is change doc section 6 now. Notes for next roles: `CollapseTokenGapCodeFixProviderBase` loses all users (code owner in whitespace-removal-fixes.md); SHARED-FIX-010 may have no reachable cell.
- Test implementer 05 (8da1cf5, handover 64ab0b8): tests written, 133 of 279 focused fail as expected (layout + withholding). SHARED-FIX-010 has no reachable cell (comment/directive withholds first). Changed existing RH5105 test now expects alignment (answer 2A).
- Implementer 06 (b1460a8, handover 5eb07ce): tests pass (analyzer 16122/16122, architecture 295/295).
- Cleaner 07 (064b5eb): clean, 0 warnings.
- Spec checker 08 (5e9ce7d): consistent, no findings.
- Merged origin/main (8a963c3, process docs only, no conflict); build green.
- Auditor 09 (716178c), audited SHA f8d11ad097e878bc1ef6d46ef520db8266259079, base 8a963c3: findings #1 (architecture, refuse class, decision 7) and #2 (decision 8, follow-up).
- Spec author 10 (6cd4ced): RH5105-005 added (withhold when a parameter starting on the `(` line spans lines, first or later; examples N, O, P, Q withheld, R kept).
- Test implementer 11 (886b566): RH5105-005 tests, 10 fail as intended, kept side passes.
- Implementer 12 (1da5784, handover 45eef7a): RH5105-005 implemented; analyzer 16136/16136, architecture 295/295.
- Cleaner 13 (b0bab28): clean.
- Spec checker 14 (07c9c06): consistent.
- Auditor 15 (943d81d): pass, no findings. **Audited SHA: 35b75158a62b4033f104ac62b7651d7739b149c7.**
- Issue manager 17 (40cf1fd): created #2305 (RH5101/RH5102 shared helpers), #2306 (Fix All quadratic cost).
- Next: validator (16) running, then publish (section 8).
