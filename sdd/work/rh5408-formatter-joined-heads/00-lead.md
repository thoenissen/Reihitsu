# Lead — rh5408-formatter-joined-heads

- Branch: `claude/issues-2120-2124-rh5408-formatter-joined-heads`; draft PR: thoenissen/Reihitsu#2465
- Lane: `behavior-change`, for both issues: each names an output question about what a diagnostic reports (RH5408, RH5401, RH5419).
- Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when a follow-up candidate is marked `issue`. Roles skipped: none.

## Issues

| Issue | `agent-filed` | Intake check on `main` (dedcf31) |
|---|---|---|
| thoenissen/Reihitsu#2120 | yes | The goal does not hold yet. `scripts/apply-fix.sh` reports `no-diagnostic` for RH5408, RH5401, and RH5419 on the issue's input, under LF and CRLF. `scripts/format.sh` writes `public int P { get; set; }`, `int R => 1;`, and `int this[int i] => i;`. |
| thoenissen/Reihitsu#2124 | yes | The goal does not hold yet: RH5408 reports `no-diagnostic` on the issue's input. The premise has changed: `scripts/format.sh` refuses that input and leaves the file unchanged (`unsupported syntax: a comment or directive between a declaration's type and its name`), so the output the issue quotes no longer occurs. The issue itself names this case under `Blocked by`. |

## Clarifications

Both issues carry only agent-footer comments, which are proposals. They place the two issues in one run under milestone 1.10.0. The maintainer's prompt names both issues for one run, which confirms the batch.

## Maintainer answers

- Batch 1, questions 1 to 5 of 01: the maintainer approved the recommended options, so 1A, 2A, 3A, 4A, 5A.
- With them the maintainer stated a rule of their own: tuples are generally not wrapped. Confirmed as option A of a question of its own: the formatter puts every wrapped tuple type on one line, wherever it stands and however long the line becomes, as it already does with tuple values. Inputs and outputs shown with the answer (`⏎` is a line break):
  - `public (int X,⏎int Y) A⏎{⏎get;⏎set;⏎}` becomes `public (int X, int Y) A { get; set; }`; `(int X,⏎int Y) M((int A,⏎int B) p)` becomes `(int X, int Y) M((int A, int B) p)`; the local `(int L,⏎int K) t = p;` becomes `(int L, int K) t = p;`; `new List<(int A,⏎int B)>()` becomes `new List<(int A, int B)>()`.
  - `new List<(int A, // c⏎int B)>()` keeps its wrap, because the comment needs it.
  - `(int X, // c⏎int Y) A { get; set; }` stays refused as unsupported syntax.
- The confirmation changes answers of batch 1. Question 1: `(int X,⏎int Y) A { get; set; }` is reported by RH5408, fix `(int X, int Y) A { get; set; }`; `(int X,⏎int Y) B => (1, 2);` is reported by RH5401, fix `(int X, int Y) B => (1, 2);`. Question 4: the example is reported as a whole declaration, fix `public (int X, int Y) A { get; set; }`, and its neighbour `B` is reported too.
- The maintainer accepted that the formatter change is made in this run and its pull request.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | 01 | How the changed requirements are stated | By their cause, "a line break the formatter joins", not as a list of gaps | A list misses members | The outputs are those the maintainer answered | |
| 2 | 01 | One change doc or two | One for both issues and the tuple-type join | They share the cause, and the rules build on the join | Change-doc structure | |

## Follow-up candidates

- The formatter keeps the line breaks in `int[⏎]` and beside the parentheses of a tuple type (01, thoenissen/Reihitsu#2120). No damage; no corpus hit in `src/`, Scruffy not searched. `register`: passes no condition of the filter.

## Progress

- Done: claim, intake check.
- The first session was started without the repository attached and was stopped at the maintainer's request. Its spec author was stopped before it wrote anything, so there is no 01 handover. A new session takes over this branch and draft PR; its lead spawns the roles by their `subagent_type`.
- Done: spec author, `shape question` (01). `scripts/prepare.sh` ran; SDK 11.0.101.
- Next: spec author, full draft (02), then the skeptic.
