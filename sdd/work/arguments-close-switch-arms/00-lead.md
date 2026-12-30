# Lead state — thoenissen/Reihitsu#2145, thoenissen/Reihitsu#2144

- Slug: `arguments-close-switch-arms`; branch: `claude/serene-tesla-vyh3g2`; PR: thoenissen/Reihitsu#2545 (draft claim)
- Base at claim: b6708279c4e2b8610fb8ce0b88c3afe1c52ae301
- Lane: behavior-change. Reason: both issues ask for a new analyzer rule with a code fix, that is new diagnostics.
- Roles: all roles of the lane run, none is skipped.

## Issues

| Issue | `agent-filed` | Intake check |
|---|---|---|
| thoenissen/Reihitsu#2145 — new rule: each switch-expression arm starts its own line | yes | Not runnable: the rule does not exist, so no script reports its input. Goal does not hold: no RH5### rule names the construct, and RH5206 has it as a non-goal |
| thoenissen/Reihitsu#2144 — new rule: closing parenthesis of an argument list on the line of its last argument | yes | Not runnable: the rule does not exist. Goal does not hold: RH5106 covers parameter lists and has the argument list as a non-goal |

Both follow from thoenissen/Reihitsu#2143, which gave the formatter the layout, and principle P11 in `sdd/README.md`.

## Maintainer clarifications

- An issue comment of 2026-12-07 on both issues (it carries the agent footer, so it is agent text) reports the triage: one run for both issues, as counterpart rules of formatter layout. The prompt names both, which confirms the batch.
- The RH5106 title question in thoenissen/Reihitsu#2144 is named by the issue as an open question for the maintainer.

## Maintainer answers

Batch 1 (questions 1 to 9 of 01-spec-author.md): the maintainer answered "as recommended", that is option A for all nine.

1. 1A — RH5117 reports only an arm that starts on the line on which another arm ends; not one behind the opening brace, nor one behind a comma that starts the line. A comment between two arms on one line changes nothing.
2. 2A — a one-line switch expression is reported by RH5206 as today and by RH5117 as well.
3. 3A — one diagnostic per arm that shares the line, on the whole arm.
4. 4A — the RH5117 fix lays out the whole switch expression; the code inside each arm stays as written.
5. 5A — RH5118 covers attribute argument lists too, next to the complete list the question names.
6. 6A — RH5118 reports an empty list and a last argument over several lines too; a parenthesis a comment holds on its line is not reported.
7. 7A — the RH5118 fix lays out the argument list; the code of each argument stays as written.
8. 8A — RH5106 title and message become `Closing parenthesis or bracket must be on line of last parameter`, also in the rule page heading and the package's rule table.
9. 9A — texts of column A for both rules; severity warning, enabled by default.

Batch 2 (questions 10 to 12 of 03-skeptic.md): the maintainer answered "as recommended".

10. 10A — for the RH5118 fix, a comment or directive inside an argument does not matter; one between the arguments withholds the fix. An argument whose own code the formatter refuses gets no fix. RH5101 and RH5102 keep their behavior.
11. 11A — an arm or argument that would land left of its statement when moved as one piece is formatted; one that has room keeps its code. Applies to RH5117 and RH5118, and qualifies 4A and 7A.
12. 12B — a comment or directive in front of the closing parenthesis of an argument list is not declared unsupported (escalation 10).

Question 13 (auditor finding 1): 13A — RH5118 reports nothing in a file with a syntax error, as RH5106; reporting without a fix is rejected. The code, the spec, and the test already do this.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Amendment B: add an example with a directive between arms to RH5117-004 | Accepted | Every other gap has an example | Unchanged requirements give the output | e228878 |
| 2 | Skeptic | Amendment C: RH5118-004 says a comment inside an argument never withholds the fix, which is false where a shared requirement withholds it | Accepted: state that it does not withhold the fix under this requirement, reference SHARED-FIX-010 and SHARED-FIX-017, add an example, drop the half on a comment behind the parenthesis | The formatter refuses such an argument | SHARED-FIX-010 and SHARED-FIX-017 are unchanged and decide it | e228878 |
| 3 | Skeptic | Architecture finding: RH5118 would hold a third copy of the argument-list parts | Change the structure in this run: one owner in `ConstructPartsCodeFixUtilities`, used by RH5101, RH5102, and RH5118; delete or reduce the deferred entry `argument-list-parts-and-guard-copies.md` | The narrow fix would add a copy; the change is small and in the counterpart's component | RH5101 and RH5102 keep their output; two characterization tests pin it | 44db592 (parts and guard) |
| 4 | Skeptic | The compliant example of thoenissen/Reihitsu#2145 has the braces in the column of `return` | Follow FMT-BREAK-008; the PR names the difference | RH5206 reports the issue's layout | Unchanged requirements decide it | |
| 5 | Skeptic | RH5117 reports in a file with a syntax error, RH5118 does not | Withdrawn for RH5118: it is an output question (auditor finding 1), asked as question 13. RH5117 reports, which SHARED-FIX-011 decides. Originally: keep as drafted | Each follows its neighbours, RH5206 and RH5114, and RH5106 | Such a file does not compile; no fix is offered; the neighbours' requirements set the behavior | |
| 6 | Skeptic | Fix All of RH5117 is quadratic in the number of arms | Accept; add a sighting to `fix-all-uncached-construct-guard-cost.md` | 0.4 s for the largest corpus case, same as RH5303 | No output changes | |
| 7 | Publish | `origin/main` moved to fe574bc after the audit; it overlaps in `sdd/specs/README.md` and `requirement-ids.txt` only | Merge, run the cleaner, rely on CI; no second audit or validator run | Both sides add independent entries, and git merged them without a conflict | No output changes | merge commit |

## Follow-up candidates

- RH5101 and RH5102 withhold their fix for a comment inside an argument (03-skeptic.md, thoenissen/Reihitsu#2144); no damage, no corpus hit — `register`, unless the answer to question 10 asks for more.
- Fix All cost of RH5117 (03-skeptic.md) — `register`, sighting in `fix-all-uncached-construct-guard-cost.md`.

## State

- Last step: validator passed on cabfa44f (13); register updated; `origin/main` fe574bc merged. Next: cleaner (14), then the run's note, deletion of this folder, trigger commit, pull request text, ready, CI watch. No candidate is marked `issue`, so the issue manager does not run.
- Audited SHA: 9927e6c2ad0de64c188a8e58f50dd2611c819b05; proven text-only up to the merge.
