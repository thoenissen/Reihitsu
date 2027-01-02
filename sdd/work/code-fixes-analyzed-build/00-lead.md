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

**Confirmation, second round** — asked in the chat, open:

- Question 1, scope of a fix: A the smallest piece of code that holds the change (member, type, using block, file), with the gaps directly in front of and behind it; B always the whole type.
- Question 2, fixes that change a name, accessibility, or kind: A any conditional directive where the name can be used (the type for a private member, every file that can refer to it otherwise); B only where excluded code holds the name as a word, as today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Retire or reword SHARED-FIX-009 and SHARED-FIX-012 | Left to the spec author's recommendation: retire, moving what remains into SHARED-FIX-003 | One statement of the rule | Skeptic: where the text stands changes no output | with the spec draft |
| 2 | spec author | Does another project of the solution count as another build | No, as today | The unchanged compile-error condition of SHARED-FIX-003 demands it | Today's output stays; the multi-framework case is asked as row 44 | with the spec draft |

## Follow-up candidates

None yet.

## State

- Last step finished: the skeptic's table check (02-skeptic.md), head f8d4f45a. Batch 1 is asked in the chat; the run waits for the maintainer.
- Batch 1, question 1 (which build judges a fix): A analyzed build only, with the skeptic's wording; B also lets code move across a directive; C as today. The rows are those of 01-spec-author.md with the corrections of 02-skeptic.md. Row numbers in the chat: 1 to 32 as in 01; 19a = M5a, 19b = M5b; 33 = M1, 34 = M2, 35 = M3, 36 = M4, 37 = M6, 38 = M7, 39 = M8, 40 = M9, 41 = M10, 42 = M11, 43 = M12, 44 = M13. M1 to M13 and F1 to F6 are the skeptic's.
- Batch 1, question 2 (whole-document formatting): A stays as today; B follows too, its outputs asked in a run of their own.
- Next: the confirmation of the maintainer's own rule; then the spec author's full draft (fresh agent: the first one is large).
