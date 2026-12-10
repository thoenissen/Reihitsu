# Lead — thoenissen/Reihitsu#1606

- Slug: `rh3201-safe-fix-inputs`
- Branch: `claude/sharp-ptolemy-gjlfgy` (session-designated)
- Draft PR: thoenissen/Reihitsu#2199
- Base at claim: `1cff47b916ac26b2b22b072d46e87634cba61e63`

## Issue

thoenissen/Reihitsu#1606 — labeled `agent-filed`: its goals are proposals. Milestone 1.8.0. No issue comments. It was filed from the review of thoenissen/Reihitsu#1599 (closed). The issue asks for three clarifications:

1. The generic-name requirements of RH3001 (RH3001-007), RH3005 (RH3005-008), RH3101 (RH3101-005), and RH3105 (RH3105-005). The issue calls them the "-004 requirements", which is wrong: the -004 requirements are the basic rewrites. The issue asks for the safe inputs the fixes rewrite today, such as a second `<` or `>` that cannot form a generic reading, to be stated.
2. RH3201-005 does not decide an empty comment at the start of a line followed directly by code, or an empty comment with code directly on both sides where the tokens would not merge. The issue calls this an output question.
3. RH3201-007 does not decide `return /**//**/a;`.

Done when: the requirements are in the specs, each has a covering test, and item 2 is decided.

## Intake check (on `main` at 1cff47b)

- Item 1 (text goal): each generic-name requirement already ends with "Where the code the fix writes parses with the same operators and operands as the code it replaces, this requirement does not withhold the fix." The spec states the safe side in general terms but shows no example of it. Whether tests pin such inputs is unchecked. The run goes on.
- Item 2 (`scripts/apply-fix.sh RH3201`): reproduces. `/**/+x;` and `/**/x++;` at the start of an indented line become `+x;` and `x++;` in column 0 (LF and CRLF). `return 1 /**/+a;` becomes `return 1 +a;`. No spec requirement decides it, so this is an output question.
- Item 3 (`scripts/apply-fix.sh RH3201`): `return /**//**/a;` becomes `return a;`. The behavior exists but no requirement states it. The run goes on.

## Lane

**behavior-change** (widened from tests after answer 1A, decision 1). Originally claimed as tests: The issue writes down existing behavior: spec clarifications and their covering tests. Item 2 is an output question. If the maintainer picks an output other than today's, production changes and the lane widens: to bug-fix when the new requirement only clarifies, to behavior-change with a change doc when intended behavior changes. That is decided after the answer.

Roles: spec author → skeptic → test implementer → cleaner → spec checker → validator. Implementer and auditor are skipped in the tests lane; they are added if the lane widens.

## Maintainer answers

- Output question 1 (an empty comment with only indentation in front of it and code behind it, `/**/x++;`, `/* */ x++;`, and the multi-line `/*` … `*/x++;`): the maintainer answered **1A**. The code keeps the indentation of the line the comment started on, and a space between the comment and the code is removed with the comment. The neighbouring shapes shown in the question keep today's output: `/**/x++;` in column 0 stays in column 0, `return 1/**/+a;` becomes `return 1+a;`, and `return 1 /**/+a;` becomes `return 1 +a;`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | After answer 1A | Lane after 1A | Widen tests → behavior-change, with a change doc for the new RH3201 requirement. The implementer and auditor are added | No requirement demanded keeping the indentation, so a requirement with new behavior is added (sdd/README.md, *When a change doc is required*) | The visible output is decided by answer 1A; the lane is internal | — |
| 3 | Spec author 02 | Three shapes not shown in question 1: `/**/ // note`, `/**/ /**/x++;`, and `/**//**/x++;` at an indented line start (today they land in column 1 or column 0) | They follow the answered pattern of 1A: the code or comment keeps the line's indentation (`// note`, `x++;` at the original indentation) | The reason of 1A ("the comment is removed and nothing else on the line moves") gives exactly one output for each shape | Decided by the answered pattern of 1A; to be listed in the PR's Review notes | 226e3a0 |
| 2 | Spec author 01 | `return 1/**/+a;` → `return 1+a;` | Write it as a clarification of today's behavior | No other reading of RH3201-005 gives another output | Today's output is unchanged | — |

## Follow-up candidates

(none yet)

## Worklist / next step

- Spec author (01, at 3185cfc): `shape question`. Output question 1 covers an empty comment with only indentation in front of it and code behind it (options A, B, and C). It was asked as the first batch.
- Maintainer answered 1A. Lane widened to behavior-change (decision 1).
- Spec author (02, at 226e3a0): change doc written (`sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`), plus new requirement RH3201-008 and clarifications of RH3201-005, RH3201-007, RH3001-007, RH3005-008, RH3101-005, and RH3105-005. No follow-up candidates.
- Next: the skeptic (fresh). Then accept the change doc; the spec author sets Accepted in a later follow-up.
