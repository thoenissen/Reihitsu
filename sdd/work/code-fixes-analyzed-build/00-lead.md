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

**Batch 2** — every question answered as recommended; the standing offer was not accepted. Row numbers and inputs are those of 04-skeptic.md:

1. A change between two declarations (04, question 1): only the gap between them is checked. RH8107 is the exception: its fix depends on the return type, so it is checked against the member it documents (rows 2 and 7: no fix).
2. `#if` at the usings directly above a type without a namespace (04, question 2): no fix for its private names. With a `namespace` line or another `using` directive behind the `#endif`, the fix is offered.
3. `partial` types (04, question 3, option A): the type is all its compiled declarations in every file; for a change of a name or an accessibility (RH7104 included), a conditional directive in any file of the project withholds the fix. Row 8 (`[StructLayout]` only on an excluded declaration) stays fixed, a known and accepted gap.
4. Parameters (04, question 5, option B): a parameter of a method, a primary constructor, or a delegate is checked wherever its member can be called. This replaces "the member" of the confirmed rule. A local variable, a type parameter of a method, and a parameter of a lambda or a local function are checked in the member.
5. Tab in a member with a conditional directive (04, question 7, option A): a tab that the RH5601 fix may not replace because of a conditional directive blocks no other fix; every other tab keeps blocking.
6. `documentation/rules/general-notes.md` (04, question 8, option A): the text shown there.

Shown in the same message as decided from earlier answers, with a request to object, and not objected to: decisions 3, 4, and 5 below.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | Retire or reword SHARED-FIX-009 and SHARED-FIX-012 | SHARED-FIX-012 stays (row 1.12); where the confirmed rule is stated is the spec author's recommendation | One statement of the rule | Skeptic: where the text stands changes no output | with the spec draft |
| 2 | spec author | Does another project of the solution count as another build | No, as today | The unchanged compile-error condition of SHARED-FIX-003 demands it | Today's output stays; the multi-framework case is asked as row 44 | with the spec draft |
| 3 | skeptic | Diagnostics: gap rules that stay silent for every directive in the gap (question 4 of 03, rows 1 to 4, 5a, 6) | Stay silent, as today | Answered pattern of the confirmed diagnostics rule: only another build as the reason goes; this reason is the same for every directive in every build, as unchanged SHARED-DIAG-008 allows | Follows the answer's reason; told to the maintainer with batch 2 | with the amendment |
| 4 | skeptic | Diagnostics: RH3202 to RH3208, an `#if` group that only partly lies in the expression body (row 5b of 04) | Reported, no fix | Same pattern: a `#pragma` pair there is reported, so the `#if` itself is the reason for the silence | Follows the answer's reason; told to the maintainer with batch 2 | with the amendment |
| 5 | skeptic | Fixes that change only the space on the line of an `#if` (RH6004, RH5601, RH5602; question 6 of 04) | No fix offered | Confirmed row 1.4: harmless fixes are not exempted, because that needs a list | Follows the answer's reason; told to the maintainer with batch 2 | with the amendment |
| 6 | spec author | RH5604-007 reported; RH3004-008 no longer withholds | As the spec author drafted | Answered patterns of RH5601-005 / RH5602-005 and of row 1.11 | Follows the answers' reasons; for the PR | e8570a21 |
| 7 | skeptic | Corrections C2 to C5 of 04 (RH5604 follows the smallest piece; a gap is stated by its cause; the reason of SHARED-DIAG-008) | Accepted; written in one amendment together with the answers to batch 2, C1 and C4 with questions 3 and 5 | One follow-up for the spec author instead of two; the questions do not depend on them | C2 and C3 follow the confirmed sentence | with the amendment |
| 8 | spec author | RH2001 in a `partial` type is checked against the whole project, also where the property keeps its name | As drafted | Answered pattern of batch 2, answer 3: a change of name or kind of a `partial` type's member; an excluded declaration can use it | The answer's reason gives one output; for the PR | 1273283b |
| 9 | spec author | Constructor and indexer parameters | Checked wherever the member can be called, like method parameters | Answered pattern of batch 2, answer 4: callers can write the name | The answer's reason gives one output; for the PR | 1273283b |
| 10 | spec author | A tab in a gap or in a type's head whose RH5601 fix a conditional directive withholds | Blocks no other fix | Answered pattern of batch 2, answer 5: the withheld fix is the reason, not the place | The answer's reason gives one output; for the PR | 1273283b |

## Follow-up candidates

None yet.

## State

- Last step finished: the amendment (05-spec-author.md, 1273283b); the change doc is accepted, no output question is open, and no FMT-* or SHARED-* number is needed. Running: the test implementer (06-test-implementer.md). Next: the implementer.
