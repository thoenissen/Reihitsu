# Lead: constraints-one-per-line

- Run: thoenissen/Reihitsu#1637 (`agent-filed`: its goals are proposals), milestone 1.12.0. Started by the coordinator session (`@parent`).
- Branch: `claude/issue-1637-constraints-one-per-line`; pull request #2592 (draft, claim).
- Lane: behavior change (a new rule with a code fix). Roles: all of the lane; none skipped.
- Intake check: the issue asks for a diagnostic that does not exist, so no script runs its input against the rule and the skeptic keeps the premise check. Observed on `main` at bbc7731 with `scripts/format.sh`: the issue's input becomes the issue's desired output, and a comma that starts a line moves to the end of the line in front of it. The only rule page that deals with constraint clauses is RH5110 (the position of `where`).
- Context: an issue comment (agent text) says this run is separate from thoenissen/Reihitsu#1638 (spacing of the clause's colon, open as pull request #2590) and starts after thoenissen/Reihitsu#1159, which is merged (#2587: RH5126, RH5127). thoenissen/Reihitsu#1631 is closed, so FMT-BREAK-037 and FMT-INDENT-032 exist.
- Next free rule ID on `main`: RH5128 (provisional; the numbers come from the coordinator before the test implementer starts).

## Maintainer answers

Batch 1 (questions and labels of `01-spec-author.md`): the maintainer chose every recommended option.

| # | Question | Answer |
|---|---|---|
| 1 | One rule or one per mistake | 1A: a rule each for constraints that share a line (`lines`) and for a comma that starts a line (`comma`) |
| 2 | First constraint below the colon | 2A: reported, by a rule of its own (`first`) |
| 3 | Constraint behind the last line of a constraint that spans lines | 3A: reported |
| 4 | Line break behind `where` or in front of the colon | 4A: not reported |
| 5 | Code inside a constraint when the fix runs | 5A: stays as written; a line break inside a constraint that the formatter removes is removed |
| 6 | Comment or directive between the constraints | 6A: the fix is offered where the line of the comment or directive stays unchanged; withheld where the fix would split it |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Basis of the draft's readings (`Internal choices` of `01-spec-author.md`) | Keep all outputs; correct the recorded basis: blank line above a comment behind the colon from RH5110-003; a constraint without room from SHARED-FIX-013 and FMT-PIPE-035; the directive reading also from SHARED-DIAG-008 and SHARED-FIX-009 | `02-skeptic.md`, *Internal choices* | Unchanged requirements or answers decide each output | open |
| 2 | Skeptic | RH5129-005 and RH5129-002 state boundaries as lists that read as complete | State the cause; mark the bullets as examples (RH5129-002 only if question 2 is answered A) | `02-skeptic.md`, *Internal choices* | Wording only | open |
| 3 | Skeptic | Where the shared layout is stated | RH5129-004 and RH5129-005, referred to by the other two | One statement cannot drift | Spec ownership | 1a5af3a |

## Follow-up candidates

- `01-spec-author.md`: a wrapped type parameter list is reported by no rule (no damage, no corpus hit) -> `register`.
- `01-spec-author.md`: the column of a wrapped constraint is reported by no rule (no damage, no corpus hit) -> `register`, next to `wrapped-attribute-argument-column-unreported.md`.

## State

- Done: claim, intake check, shape questions (`01-spec-author.md`).
- Batch 1 answered.
- Full draft written (1a5af3a): provisional RH5128 (first constraint), RH5129 (shared lines), RH5130 (comma).
- Skeptic done (47260fb, verdict output question).
- Waiting: batch 2, asked in the chat as questions 1 to 5: comma behind a comment or directive (A/B/C); constraints on one line below a comment; syntax error; texts and severity; column of a comment line above a constraint. Recommended: A in each. No role runs until the maintainer answers.
- Next: record the answers, get three RH51xx numbers from the coordinator, a fresh spec author amends (answers, decisions 1 and 2, numbers), then the test implementer. The spec author's first agent is retired.
