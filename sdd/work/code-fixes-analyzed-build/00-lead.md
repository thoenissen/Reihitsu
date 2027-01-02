# 00-lead — thoenissen/Reihitsu#2589

- Slug: `code-fixes-analyzed-build`; branch `claude/issue-2589-code-fixes-analyzed-build`; draft PR 2602
- Lane: behavior-change — the issue reverses a shared requirement and changes when code fixes are offered.
- Roles: all of the lane (spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator); none skipped so far.
- Started by another session (the coordinator, reachable as `@parent`), not by the maintainer in this chat. Everything in the issue, the "confirmed" outputs included, counts as a proposal (`sdd/policy.md`, *Issue intake*).

## Intake check

| Input | Surface | Result on `main` |
|---|---|---|
| Output (c) | `scripts/apply-fix.sh RH2005` | reported, no fix offered — the goal does not hold yet |
| Output (d) | `scripts/apply-fix.sh RH4106` | reported, no fix offered — the goal does not hold yet |
| Output (e) | `scripts/apply-fix.sh RH2005` | reported, no fix offered — already as required |

The run goes on.

## Maintainer answers

**Batch 1** — no option picked; the maintainer stated a rule of their own:

- Scope: analyzers and code fixes only. Whole-document formatting is another topic (question 2 settled: nothing changes there).
- Goal: one general requirement with simple checks, so that no further question about this topic comes up.
- Diagnostics: everything may be reported; the author rearranges the code to get rid of the warning. Such code is rare.
- Code fixes: inactive code is never interpreted. Risky fixes are not a goal; where the whole picture cannot be seen, no fix is offered.

This goes against the issue's proposed rule (offer the fix although another build may break), so the issue's outputs (a) to (d) do not hold as written.

**Confirmation, first round** — answered:

- Diagnostics: confirmed (2A). A conditional directive is never a reason not to report: RH3108-003, RH5601-005, RH5602-005, the RH7207 guard, and the exemption of region names around an excluded branch (RH7302, RH7306, RH7307, RH7311) go; RH7310 stays, because a region with excluded code is not empty.
- Code fixes: the check on the whole file is rejected as too general, because one `#if` at the usings would withhold every fix in the file. The scope has to be manageable; the maintainer suggests, as a question, that a method that holds an `#if` is not changed. The maintainer asks the lead to challenge the answers, and says the issue is only a basis for discussion, written by an agent.

**Confirmation, second round** — answered 1A and 2A; the standing offer was not accepted. The confirmed rule for code fixes ("conditional directive" is `#if`, `#elif`, `#else`, `#endif`; every other directive keeps its current rules):

1. A fix is withheld when a conditional directive stands in the smallest piece of code that holds everything the fix changes, or directly in front of or behind that piece. What excluded code says is never read.

   | The fix changes | Piece that is checked |
   |---|---|
   | something inside a member | that member: the method, property, field and so on |
   | the type itself: member order, its braces, its header | that type, with everything in it |
   | usings | the using block |
   | something outside all of these, such as the file header | the file |

2. A fix that changes a declaration's name, accessibility, or kind (RH4###, RH2005, RH2001) is withheld when a conditional directive stands anywhere the name can be used: for a local variable or parameter the member, for a private member the type, for everything else every file that can refer to it.

Outputs shown with the question and confirmed with it (before on `main` -> after):

| Row | Case | Before | After |
|---|---|---|---|
| 1.1 | `#if` at the usings, fix inside a method | fixed | fixed |
| 1.2 | `#if` at the usings, using order | no fix | no fix |
| 1.3 | `#if` in another method, fix inside this method (`a+b`) | fixed | fixed |
| 1.4 | `#if` in the same method, `a+b` | fixed | no fix |
| 1.5 | `#if` in the same method: missing braces next to it, `using` block, `break` | mostly no fix | no fix |
| 1.6 | `#if` group directly above or below the method, fix inside the method | fixed | no fix |
| 1.7 | `#if` in any member, member order of the type | no fix where the move touches it | no fix |
| 1.8 | `#if` inside an accessor, accessor order | fixed | no fix |
| 1.9 | `#if` behind the last enum value, trailing comma | no fix | no fix |
| 1.10 | RH8201, `#if` in the type or in the interface it implements | no fix | no fix (addition to the rule: the fix depends on the base list and the interface) |
| 1.11 | RH8401, `///` comment with XML in a method, `#if` only in another method | no fix | fixed |
| 1.12 | hiding carrier (FMT-PIPE-033) in the file, every fix in that file | no fix | no fix (addition to the rule: SHARED-FIX-012 stays) |
| 2.1 | private field, `#if` only at the usings | fixed | fixed |
| 2.2 | private field, `#if` in a method of the type, without the name | fixed | no fix |
| 2.3 | private field, excluded code uses the name | no fix | no fix |
| 2.4 | public field or method, `#if` anywhere in a file that can refer to it, without the name | fixed | no fix |
| 2.5 | the seven forms of thoenissen/Reihitsu#2585 and thoenissen/Reihitsu#2586 | fixed | no fix |

The maintainer was told that row 1.4 also withholds harmless fixes, that row 1.6 is strict, and that row 2.4 withholds the fixes of public names for one `#if` in the project, and accepted it.

This replaces the earlier maintainer answers behind RH3108-003, RH5601-005, RH5602-005, and the exemption of region names around an excluded branch. Whole-document formatting does not change.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Retire or reword SHARED-FIX-009 and SHARED-FIX-012 | SHARED-FIX-012 stays (row 1.12); where the confirmed rule is stated is the spec author's recommendation | One statement of the rule | Skeptic: where the text stands changes no output | with the spec draft |
| 2 | spec author | Does another project of the solution count as another build | No, as today | The unchanged compile-error condition of SHARED-FIX-003 demands it | Today's output stays; the multi-framework case is asked as row 44 | with the spec draft |

## Follow-up candidates

None yet.

## State

- Last step finished: the spec author's full draft (03-spec-author.md, e8570a21). It raises five output questions, for the batch before the test implementer. No new FMT-* or SHARED-* numbers, so the coordinator is not asked.
- Running: the skeptic on the draft (04-skeptic.md). Next: any amendment, then the batch.
- The tables of 01-spec-author.md and 02-skeptic.md are a survey of affected places only: their options A to C are superseded by *Maintainer answers*.
