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

Batch 2 (asked in the chat; built from `01-spec-author.md` and `02-skeptic.md`, same numbers and labels): the maintainer chose every recommended option.

| # | Question | Answer |
|---|---|---|
| 1 | RH5130: a comment or a directive in front of the comma, `#if` with `allows ref struct` included | 1A: reported in all cases, without a code fix |
| 2 | RH5129: all constraints on one line below a comment or a directive | 2A: not reported |
| 3 | A file with a syntax error | 3A: none of the three rules reports |
| 4 | Texts and severity | 4A: the texts of the draft; warnings, enabled by default |
| 5 | Column of a comment line above a constraint | 5A: aligned with the constraint below it |
| 6 | Column of an indented directive above a constraint (corrects what question 5 said about directives) | 6A: goes to column 0 |

With the second answer the maintainer asked whether a standard can be derived from these questions, because the same ones keep coming back. That is a process request, outside this run's diff.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Basis of the draft's readings (`Internal choices` of `01-spec-author.md`) | Keep all outputs; correct the recorded basis: blank line above a comment behind the colon from RH5110-003; a constraint without room from SHARED-FIX-013 and FMT-PIPE-035; the directive reading also from SHARED-DIAG-008 and SHARED-FIX-009 | `02-skeptic.md`, *Internal choices* | Unchanged requirements or answers decide each output | open |
| 2 | Skeptic | RH5129-005 and RH5129-002 state boundaries as lists that read as complete | State the cause; mark the bullets as examples (RH5129-002 only if question 2 is answered A) | `02-skeptic.md`, *Internal choices* | Wording only | open |
| 3 | Skeptic | Where the shared layout is stated | RH5129-004 and RH5129-005, referred to by the other two | One statement cannot drift | Spec ownership | 1a5af3a |
| 4 | Test implementer | The unchanged formatter takes quadratic time on a clause whose commas all start a line; take it into the run? | No; deferred register. The RH5130 cost test keeps its one-comma shape | Exists on `main`, damages no code, no corpus hit, noticeable only from thousands of constraints | Timing only; no output changes | 2903888 |
| 5 | Implementer | RH5127's private check moves into the shared helper `SeparatedListLineUtilities`; the three fixes share a base class that RH5129 owns | Accepted as scope of the run | A second copy of the check would be an architecture finding; behavior is unchanged and RH5127's tests and cost tests pass | Refactoring that keeps every output | d3012d1 |
| 6 | Auditor | The RH5127 rule page has the same imprecise sentence about its fix as the RH5129 page; take it in? | Yes, as an adjacent fix, with the wording that fits the fix (the RH5102 wording was too loose) | One sentence, same cause, cheaper here than as a run of its own | The page is corrected to what the fix already writes and RH5127's spec states | 161705f |

## Follow-up candidates

- `01-spec-author.md`: a wrapped type parameter list is reported by no rule (no damage, no corpus hit) -> `register`.
- `01-spec-author.md`: the column of a wrapped constraint is reported by no rule (no damage, no corpus hit) -> `register`, next to `wrapped-attribute-argument-column-unreported.md`.

- `04-test-implementer.md`: quadratic formatter time on a constraint clause whose commas all start a line (FC-046, no damage, no corpus hit) -> `register`.
- Process, not an issue (maintainer's decision): goes into the run's note under `squad/notes/` as a suggestion for the process, in full, and the maintainer decides on it in `/process-review`. A standard for new layout rules, so that recurring output questions count as resolved. Proposed in the chat: (1) one rule per mistake; (2) silent in a file with a syntax error; (3) a comment or directive that blocks the move: reported without a fix, otherwise the fix is offered while that line stays unchanged; (4) a comment line above a moved element is aligned with it; (5) an element behind the last line of a multi-line neighbour shares its line; (6) a list on one line that only a comment holds below its opening token is not reported; (7) texts follow the closest existing rule, warning, enabled; (8) the code inside the elements stays as written (earlier answers differ: kept for RH5126, RH5127, and this run, formatted for RH5301 and the pattern-combinator rule). Evidence: the notes under `squad/notes/`. A case the standard decides is listed in the pull request instead of being asked; a departure from it is still asked.

## State

- Done: claim, intake check, shape questions (`01-spec-author.md`).
- Batch 1 answered.
- Full draft written (1a5af3a): provisional RH5128 (first constraint), RH5129 (shared lines), RH5130 (comma).
- Skeptic done (47260fb, verdict output question).
- Batch 2 answered.
- Numbers from the coordinator: RH5128, RH5129, and RH5130 are final; no open run holds a lower one, so no merge to wait for. Report an unused one back.
- Draft amended (e32991d, `03-spec-author.md`), change doc Accepted, lane check confirmed.
- Question 6 answered (6A). No output question is open.
- 6A carried out (5f6c681).
- Tests written (2903888, `04-test-implementer.md`).
- Implemented (d3012d1, `05-implementer.md`), focused tests green.
- Cleaner: clean (4a0af2f).
- Spec checker: consistent, no findings (09ae12b).
- `main` merged at c5c7e88 (RH6028 from #2590, Roslyn 5.12 from #2591, deleted notes from #2599) without a conflict; Release build without warnings; architecture project and the focused tests of RH5110, RH5127 to RH5130, and RH6028 green; lane check confirmed. No output question is open.
- Auditor: `pass, text cleanup`; audited SHA b7d55bbc01af6c808df2c7d429c27e9f9e91c1f1 (`08-auditor.md`).
- Text findings fixed (161705f, `09-spec-author.md`); text-only proof against the audited SHA.
- Running: the validator (`10-validator.md`).
- Next: publishing (section 8): lane check, note (with the standard), register entries, delete `sdd/work/constraints-one-per-line/`, trigger commit, pull request text, ready for review. No issue manager.
- Must go into the run's note when it is written: the proposed standard for recurring output questions, all eight points with the evidence and the conflict in point 8 (*Follow-up candidates*). The notes that hold the evidence left `main` with #2599, so the note states the evidence itself: asked in five earlier runs, always answered "not reported": a file with a syntax error (notes of 2026-12-30 to 2027-01-02).
