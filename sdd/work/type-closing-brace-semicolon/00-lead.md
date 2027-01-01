# Lead — type-closing-brace-semicolon

- Issue: thoenissen/Reihitsu#2064, `agent-filed` (its goals are proposals).
- Branch: `claude/issue-2064-type-closing-brace-semicolon`, created from `origin/main` at 92b97ee.
- Intake check: none. The issue asks for a new rule, so no repository script runs its input through the surface it names.
- Lane: behavior-change, because the issue asks for a new rule.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped. Issue manager when there are candidates.
- Maintainer clarifications: none. The one comment on the issue carries the agent footer and only concerns the milestone.
- Started by another session through `/squad`; `@parent` may be the coordinator that assigns rule IDs.

## Maintainer answers

Batch 1 (`01-spec-author.md`, questions 1 to 5): every question answered as recommended.

1. 1A — a new Clarity rule (provisional `RH3108`), warning, on by default, with the proposed title, message, and fix title, for the complete list of declarations in the question. This answers escalation 5.
2. 2A — the semicolon of an empty type is reported beside the RH5412-family diagnostic; the new fix removes only the semicolon.
3. 3A — a semicolon the formatter keeps for another build is not reported.
4. 4A — a comment or directive between brace and semicolon: reported, no code fix offered.
5. 5A — the fix leaves a following declaration on its line; this departs from the issue's goal that the fix equals whole-document formatting.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | F1: another build can read an extension block and its semicolon as the tail of `new extension(C) { };` | Adjacent fix in this run: keep the semicolon of an extension block with a conditional directive in front of its first token, as one cheap condition in the helper that owns FMT-STRUCT-031's boundary, with the requirement and its reason corrected | The new rule refers to that boundary and would otherwise ship a fix that breaks another build | Leaving a construct as written for a rare input class is no output question (`sdd/policy.md`); no corpus file holds it. Declaring it unsupported deletes no special case, so it is no option | pending |
| 2 | Skeptic | `}; }` with the enclosing brace on the same line | Gives `} }` | Follows answer 5A | Answered pattern: what shared the brace's line stays there; SHARED-FIX-007 agrees | 419a845 |
| 3 | Skeptic | RH3108-002 speaks only of empty declarations | Requirement stays; one added test for `class C { int _x; };`, which RH5404 reports too | RH3108-001 decides it | Same output | pending |
| 4 | Skeptic | The issue's goal that the fix result equals whole-document formatting | Dropped; the PR says so | Answers 2A, 4A, 5A | Answered by the maintainer | pending |

## Follow-up candidates

None yet.

## Next step

Batch 2 (`03-skeptic.md`, output question 1) is asked in the chat. On the answer: spec author (`04-spec-author.md`) for the answer and decision 1, then the rule number from the coordinator, then the test implementer.
