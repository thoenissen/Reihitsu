# Lead — attribute-join-list-unwrap

- Issue: thoenissen/Reihitsu#2148 (`agent-filed`; goals are proposals). FMT-BREAK-012: a parameter list whose only line break is inside a parameter's attribute list (`[A]⏎int a`), which the line-break phase joins into the line, stays wrapped today; the issue proposes that the list returns to one line (option A) or keeps today's output (option B). It is itself an open output question and names an open point: the pinned test `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsWrapsALambdaParameterList` (`([A]⏎[B] int x, int y) => x` wraps both lists) — whether that case goes with this one.
- Maintainer clarification (issue comment, triage 2026-12-07, agent footer — so agent text, recorded as context only): milestone 1.8.0, own run, before #2149 and #2146, because its answer decides the one case a single judgment of "element spans lines" would change.
- Slug: `attribute-join-list-unwrap`. Branch: `claude/dreamy-knuth-bztiej` (session-designated). Draft PR: thoenissen/Reihitsu#2167.
- Lane: behavior change — requested changed formatter output. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; none skipped.

## Intake check

Ran the issue's input through `scripts/format.sh` on `main` (f487f27) in `/tmp/intake`: output equals the issue's "Today's output" (`void P([A] int a,⏎int b)`, `M(([A] int a) => a,⏎y);`). Merged-lists case `M(([A]⏎[A] int x, int z) => x, y)` gives `M(([A, A] int x,⏎int z) => x,⏎y);`. The goal does not hold yet; the run goes on.

## Maintainer answers

- Batch 1 (shape questions from 01-spec-author.md): **1A** — a parameter list whose only line break stands behind a parameter's attribute list (joined into the line) returns to one line, for the complete list of parameter-list kinds in the question (method, constructor, operator, local function, delegate, parenthesized lambda, primary constructor of class/struct/record) and every argument list around such a lambda at any depth; neighbours shown (break inside attribute arguments, inside one attribute list, between parameters, comment after `[A]`) keep one parameter per line. **2A** — the same holds when the line break stands between two attribute lists of one parameter (merged or different targets); the pinned test `LineBreakBetweenMergedListsWrapsALambdaParameterList` changes its expected value.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Continue the spec author with the answer, or spawn fresh? | Fresh agent | `scripts/usage.sh`: context growth 90k, last response >5 min old (cold) — above the 50k cold threshold | Process only | — |
| 2 | spec author | Code-fix results of RH5101, RH5110, RH5111 change through the formatter (change doc, Visible output changes) — ask? | Decided by answered pattern 1A: the list returns to one line exactly as whole-document formatting does | Answer 1A's reason (nothing left wraps the list once `[A]` joins the parameter's line) gives exactly one output for these inputs; listed in the PR's Review notes | Covered by answer 1A | 670176a |
| 3 | spec author | FMT-STRUCT-029: keep "MUST keep one line break in the stretch" or relax to MAY | Keep MUST | Smallest spec change; deleting the code is a cleanup outside the issue's purpose | No output depends on it any more (02-spec-author.md) | 670176a |
| 4 | spec author | Line break behind a lambda's own attribute list | Left outside the run | Not a parameter's attribute list; unchanged in every option (01-spec-author.md) | Unchanged output | 670176a |
| 5 | spec author | Collection expression between a list and the lambda | Judged on written lines (FMT-BREAK-022), as FMT-BREAK-061 | Follows precedent | Unchanged output | 670176a |

## Follow-up candidates

(none yet)

## State

- Last step: spec author handed over `shape question` (01-spec-author.md, c49f49a); asked questions 1 and 2 as the run's first batch.
- Answer received: 1A, 2A.
- Spec author wrote change doc + spec (02-spec-author.md, 670176a); lane check confirmed behavior-change.
- Next: skeptic.
