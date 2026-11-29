# Run analyzer-report-scope — lead state

- Issues (prompt order): thoenissen/Reihitsu#973, #1298, #1300, #1350, #1452 — all labeled `agent-filed` (goals are proposals).
- Slug: `analyzer-report-scope`
- Branch: `claude/great-dijkstra-kyh28y` (session-designated)
- Draft PR: thoenissen/Reihitsu#2020
- Lane: **behavior change** (whole run)
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Lane per issue

- #973 (RH1003, numeric sub-additions count as one part, so `x + y + "a"` and `"a" + (x + y)` are no longer reported): removes diagnostics; triage found RH1003-001 ("flattening nested additions") describes today's behavior, so it changes a spec requirement → behavior change with change doc.
- #1298 (RH2006/RH2007, `string.Empty` and all-empty conditionals are "no text"): new diagnostics → behavior change.
- #1300 (RH2002, `async void` explicit interface implementations reported): new diagnostics → behavior change.
- #1350 (RH8501, `UnconditionalSuppressMessage` and a `"<Pending>"` justification reported): new diagnostics → behavior change.
- #1452 (RH2109, Razor `@functions` reported like `@code`): new diagnostics → behavior change.

## Clarifications (summarized; all are agent comments, so proposals, not maintainer clarifications)

- #973: a triage comment reclassified the issue from bug to extension, because RH1003-001 matches today's behavior.
- #1298: a coordinator note says that `const string E = ""` is already reported on `main` (constant value is used); only `string.Empty` and the all-empty conditional remain open. To be verified.
- #1300: a coordinator note says that RH2002 has no code fix (spec says "Code fix: None"), so the fix-withholding clause does not apply; analyzer-only. To be verified.

## Maintainer answers

1. Escalation 8 (batch shares no mechanism; six rules): maintainer chose **A** — keep all five issues in one run with one PR.

2. Output-question batch before the test implementer (all recommended options chosen): 1A RH1003 numeric addition counts as one part (`x + y + "a"`, `"a" + (x + y)`, `'a' + 'b' + name` not reported; `"Hello " + (1 + 2) + name`, `x + y + "a" + name` stay reported); 2A RH1003 chains converted to `object` (`object o = "a" + name + "b"`, `string.Format("{0}", "a" + name + "b")`) are reported; 3A RH2006/RH2007 `string.Empty` and conditionals with no text on any branch (incl. a `throw` branch) reported, one branch with text or a non-constant branch not; rule pages as drafted; 4A a `switch` expression with no text on any arm reported like the conditional; 5A RH2002 reports `async void` explicit interface implementations (incl. `static abstract`); 6A RH8501 reports `UnconditionalSuppressMessage` like `SuppressMessage`; 7A RH8501 placeholder = exact `<Pending>` plus the 13 Roslyn translations (list complete), no case/whitespace folding; 8A RH2109 reports `@functions` like `@code`, span = the ten characters `@functions`; 9A RH2109 title/message become "Razor @code and @functions blocks should not be used." (+ message suffix unchanged), rule page heading and README row with it.
3. Output question 10 (auditor finding 08 #1, asked at once): maintainer answered "b" — option **B**: a chain with a `dynamic` operand whose result is used as `string` keeps `main`'s output: `string s = "a" + d + "b"`, `string t = "a" + name + "b" + d` (whole chain), `return "Hello " + d + "!"` (method returns string) are all reported as whole chains. Unchanged: `dynamic x = "a" + d + "b"` and `object o = "a" + d + "b"` unreported; `dynamic x = "a" + name + "b"` reported (2A); `object o = "a" + name + "b"` reported (2A).
4. Output question 11: maintainer answered "a" — option **A**: `string w = d + (x + y);` (d `dynamic`, x/y `int`) is not reported (the `int` addition is one part, two parts total); `string z = d + (x + y) + "a";` stays reported. Matches 09-spec-author's spec as written.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | skeptic | #973 goal "the open-question non-goal is removed" | Drop the goal | No such non-goal exists on `main` (02-skeptic) | Spec text only | pending |
| 2 | skeptic | #1300 goal "fix withheld when the interface dictates void" | Drop the goal | RH2002 has no code fix (spec, 02-skeptic) | No fix exists, nothing offered before or after | pending |
| 3 | skeptic | SHARED-DEBUG-003: a `switch` whose arms are all `throw` | Spec sentence: stays unreported | Closes a two-reading gap; matches `main` | Unreported before and after | e76c587 |
| 4 | skeptic | F1: user-defined `+` returning `string` still flattened by RH1003 | Drop, no follow-up | Rare input class (user-defined string operator), `sdd/policy.md` Code-fix coverage / Follow-ups | Unchanged output | — |
| 5 | skeptic | F3: SHARED-DIAG-005 transparency exists as two differing copies (RH1001, EqualityComparerArgumentUtilities); #1298 would add a third | Narrow fix in this run; unification is a follow-up | Unifying the differing copies would change RH1001/RH1002 output and lies outside the run's components | The run's own output is decided by its spec; RH1001/RH1002 unchanged | pending |
| 7 | spec author 03 | Decision 3 widened to a conditional with two `throw` branches | Accept | Same no-value reasoning, compiles | Unreported before and after | e76c587 |
| 8 | spec author 09 | RH1003 `string u = "a" + name + "b" + d + "c"` reported twice on `main`, once after | Accept | Unchanged RH1003-003 requires one diagnostic per chain | Brings output back to an unchanged requirement | 69c7454 |
| 9 | spec author 09 | Cast `(string)("a" + d + "b")` | Stays unreported, as on `main` | Answer 3B named implicit uses; keeping `main` | Unchanged output | 69c7454 |
| 10 | auditor 14 | Hints: O(n²) lookup order in `IsPartOfChain`; no own test for unparenthesized `x + y + d` | Not taken | Not findings; same order as existing walk; RH1003-005 decides it with an existing parenthesized test | No output change | — |
| 6 | skeptic | RH8501-004 `Why`: mention the trimming analyzer's fix as a second source of `<Pending>`, and the Roslyn version the translation list was read from | Take it (spec author) | Keeps the list's provenance auditable | Spec wording only | e76c587 |

## Follow-up candidates

- F3 (02-skeptic): unify the SHARED-DIAG-005 transparency (parentheses, `!`, conditionals) used by RH1001, RH1002 (`EqualityComparerArgumentUtilities`) and now RH2006/RH2007 into one shared helper; the copies differ today.

- `"" + string.Empty`, `$"{string.Empty}"`, `null ?? ""` carry no text on any path but are not reported by RH2006/RH2007 (01-spec-author).

## Worklist / next step

- Done: claim (draft PR #2020), prepare.sh green; spec author 01 (commit 39c9262): five Draft change docs, spec diff; lane check confirmed.
- Open output questions from 01 (ask in the batch before the test implementer): Q1 RH2006/7 switch expression all-empty arms; Q2 RH8501 placeholder texts (A `<Pending>` + 13 Roslyn translations / B only `<Pending>` / C case-insensitive and trimmed); Q3 RH2109 title/message to "Razor @code and @functions blocks should not be used." (already written; B reverts).
- Also to the implementer later: RH2109 analyzer class doc comment quotes the old title.
- Done: skeptic 02 (commit 74dc7b8): all proceed; new output question S1 (RH1003 chain converted to `object`).
- Done: output-question batch answered (answer 2).
- Next (was): ask the output-question batch (base changes of all five change docs, since their sources are agent relay comments only; Q1 switch, Q2 placeholders, Q3 RH2109 title, S1). Then route answers + decisions 1–3, 6 to the spec author, then test implementer.
- Done: spec author 03 (e76c587), all change docs Accepted.
- Done: test implementer 04 (aa670a8, 47a0d8d): 41 new/changed tests red on unchanged code.
- Done: implementer 05 (a44fa24, 7d5376a): all tests green, +238/-46 production, no new type.
- Done: cleaner 06 (5b47b9b): clean, Release 0 warnings.
- Done: spec checker 07 (a12fc0a): consistent, no findings. main not ahead; build green.
- Done: auditor 08 (791e627) on audited head 7d61cac: #973 one high finding (undecided output: `dynamic`-typed chains converted to `string` no longer reported / span moves, since IsStringExpression now reads Type only); others pass.
- Done: output question 10 answered B (answer 3).
- Spec author 09 done (69c7454, af1c439). Test implementer 10 done (a441750): 4 red. Implementer 11 done (d4bcaae): all green, +118/-36 in RH1003 analyzer. Next: cleaner 12, spec checker 13, auditor 14 (repair only), validator. Output question 11 answered A (answer 4); spec already matches. Next: test implementer 10.
- Repair round 1 (in progress): spec author 09 → test implementer 10 → implementer 11 → cleaner → spec checker → auditor (repair only) → validator.
- Was: Then repair round 1: route answer to spec author (change doc + RH1003-001 coverage), test implementer (test for 'own type not string, converted to string' side, FC-003), implementer if B. Then cleaner, spec checker, auditor (repair only), validator.
- Note: user-defined type with implicit conversion to string as chain head — rare (decision 4 class); no follow-up.
- Was: fresh spec author follow-up (03): record answers in change docs' Decisions, amend RH1003 spec for 2A, decisions 3 and 6, set Status Accepted. Then test implementer.
- Audit 14 (repair, audited head bdec9aa): pass; finding #2 doc-only (stale 'only string flattened' wording in RH1003 change doc l.1, 11, 12, 239 and RH1003.md l.148) → spec author 15, prove with verify-text-only --base bdec9aa. Then validator, then publish.
- Spec author 15 (96b51a9): doc finding fixed; TEXT-ONLY PROOF PASS vs bdec9aa → no second audit. Reference SHA for the publish diff check: 96b51a9 (audited bdec9aa + proven text-only). Next: validator 16.
- Validator 16 (578bb3f): pass on 786375a.
- Next: issue manager 17 with F2, F3; then note, delete sdd/work, trigger, PR.
