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

**Confirmation of that rule** — asked in the chat, open: A no fix in a file with a conditional directive, and for a fix that changes a declaration's name, accessibility, or kind also none when a file that can refer to it has one; B the check covers only the member, type, or using block the fix changes and the gaps around it. Diagnostics: a conditional directive is never a reason not to report (RH3108-003, RH5601-005, RH5602-005, the RH7207 guard, and the exemption of region names around an excluded branch go; RH7310 stays).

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
