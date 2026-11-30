# Lead — modorder-declaration-kinds

- Issue: thoenissen/Reihitsu#1338 — `agent-filed` (goals are proposals). Milestone 1.7.0. No comments.
- Slug: `modorder-declaration-kinds`
- Branch: `claude/brave-hamilton-8aq2eb` (session-designated). Draft PR: #2034.
- Lane: **behavior change**. Reason: the issue asks RH7105 and RH7106 to report modifier lists of declaration kinds they do not report today (enum, destructor, local function, accessor) — new diagnostics on existing rules, with code fixes, and a widened SHARED-MODORDER-001; a change doc is required.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when follow-up candidates exist. None skipped.
- Maintainer clarifications: none (no comments on the issue).

## Maintainer answers

- Q1 (RH7105/RH7106 on enum, destructor, local function, accessors; 02-skeptic.md, Output questions): **A** — all five reported and fixed as shown; lambda not reported; a property and its accessor are reported separately (`static public int Q { readonly private get ...}` gets two RH7105 reports); rule pages get the sentence naming the checked declarations.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Spec author's internal choices (every accessor kind, qualifier inside SHARED-MODORDER-001, examples under RH7105-004/RH7106-004, parameter and anonymous-function non-goals, rule-page sentence) | Taken as proposed, pending the skeptic | Consistent with the issue and P11; no new requirement IDs | Spec structure only; visible changes are the change doc's list, asked as output questions | 8360462 |
| 2 | Skeptic | Change doc `Why` rests on P11 / an agent-text decision | Rewrite it on SHARED-MODORDER-001's own reason and the rule pages' "declaration modifiers"; record the maintainer's answer under `Decisions` | P11 does not apply (formatter keeps modifier order); the #1325 round-8 comment is agent text | Change-doc text only | — |
| 3 | Skeptic | Extend the "judged apart" example with a property and its own accessor both misordered | Yes | Lets a test pin the stated case directly | Spec example; the output it shows is part of question 1 | — |
| 4 | Skeptic | Architecture finding: the set of checked declarations is stated in RH7105 `Initialize`, RH7106 `Initialize`, and `OrderingDeclarationUtilities.TryGetMemberDeclaration` (shared with RH2004/RH7107), already drifted | Change the structure in this run: one statement of the declarations the two modifier-ordering rules check, used by both analyzers and by their fix's target lookup; the RH2004/RH7107 lookup keeps its behavior. Escalation 9 if it exceeds ~100 production lines or needs a new type | A narrow fix would widen three copies again (a second statement of the rule); within the components the run changes; not a rare class | Internal structure; RH2004/RH7107 outputs stay | — |
| 5 | Skeptic | Issue's `Decision` section (P11) as premise | Dropped as premise; the change stands on its merits and on the maintainer's answer to question 1 | Agent-filed goal; formatter does not reorder modifiers | Nothing by itself; the outputs are question 1 | — |
| 6 | Spec author (03) | The lead's question 1 showed `static public int Q { readonly private get ... }` in a struct, which does not compile (CS8657) | No re-ask: answer A's meaning (property and accessor judged and reported separately) holds; spec/change doc use the compiling `internal protected int R { get; protected private set; }` (RH7106 on both). No test uses the static/readonly shape. Tell the maintainer in the next message | The non-compiling shape cannot occur; every other output in A is unchanged | Covered by answer A ("reported separately") | 082fd0c |
| 7 | Implementer (05) | Core public API widened (`CheckedDeclarationKinds`, `IsCheckedDeclaration`, `TryGetCheckedDeclaration`; modifier helpers take `SyntaxNode`) | Accept | Carries out decision 4; ~29 net production lines, no new type, below escalation 9 | No assembly is a library; API is internal | 85b8504 |
| 8 | Implementer (05) | `OrderingDeclarationUtilities.TryGetMemberDeclaration` has no production caller left; only a Core test calls it; differs from before only for extension blocks (no modifiers, no rule reaches them) | Keep it, pointed at the shared list | Removing it costs a test change and another implementer pass for no behavior gain; the extension-block difference is unreachable | No caller reaches it | 85b8504 |
| 9 | Implementer (05) | add/remove accessor kinds in the checked list | Accept | SHARED-MODORDER-001 says "every accessor declaration"; modifiers there are CS1609, so compiling code is unaffected | No compiling input changes | 85b8504 |
| 10 | Auditor (08) | Hint: `TryGetMemberDeclaration` doc summary wrong for a local function in top-level statements | Fix the comment (cleaner), prove text-only against cecac95, no second audit | Inaccurate doc comment the run wrote | Comment only | — |

## Follow-up candidates

- Modifier order on lambdas / anonymous methods (`async static () => ...`): a different construct, would need a new rule; formatter does not reorder them either. Source: 01-spec-author.md (it recommends filing nothing; kept as a candidate since neither unreachable nor rare).

## State

- Audited SHA: cecac95 (base 2857c20), auditor passed (0b31e36)
- Repair rounds: 0
- Last step: skeptic done (13dc6ca), verdict output question. Output question 1 (skeptic's, 02-skeptic.md) asked to the maintainer.
- Q1 answered A.
- Spec author amendment done (082fd0c), change doc Accepted.
- Test implementer done (6d782dd): 61 failing, 4 passing (pins). Note: it reports RH2004/RH7107 use their own private lookup copies (contrast 02-skeptic); decision 4 stands for the two modifier-ordering rules and their fix.
- Implementer done (85b8504): all tests green (analyzer 12825, core 935, architecture 281).
- Cleaner done (69d8252): clean, no changes.
- Spec checker done (d6eac3c): consistent, no findings.
- Merged origin/main (7bc73b5, clean; one test file auto-merged), Release build green, RH7105/RH7106 tests 179/179.
- Auditor passed, no findings. Hint: `TryGetMemberDeclaration` summary wrongly says a local function in top-level statements resolves to a holding member — routed to the cleaner as a comment fix (decision 10), proved with verify-text-only.
- Comment fix 314e16c, TEXT-ONLY PROOF: PASS vs cecac95.
- Validator PASS on 21fe989 (02993a1).
- Next: issue manager (11) for the lambda candidate, then note, delete sdd/work, trigger commit, PR.
