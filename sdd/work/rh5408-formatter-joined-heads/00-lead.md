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
| 3 | 02 | A comment or directive at a line break inside the type or behind a modifier | Follows answer 3A: reported, no fix offered | 1A counts line breaks from the first modifier to the name, and 3A reports one that holds a comment | Answered pattern (3A); list in the PR | cd77d5c |
| 4 | 02 | A block comment that itself spans the line break in the head | Follows answer 3A: reported, no fix offered | It is a comment at that line break | Answered pattern (3A); list in the PR | cd77d5c |
| 5 | 02 | A line break in front of a wrapped initializer value, or of the `;` behind it | Follows answer 5A: RH5408 reports it, the fix joins it | Only line breaks inside the value do not count | Answered pattern (5A); list in the PR | cd77d5c |
| 6 | 02 | `M((int A,⏎int B) p, int q)` | Follows the tuple rule: the parameter list ends on one line | The tuple is joined, so nothing keeps the list wrapped (FMT-BREAK-063) | Answered pattern (tuple rule); list in the PR | cd77d5c |
| 7 | 03 | Effects of the tuple join that the change doc omits (base list behind a primary constructor, attributed accessor list) | The spec author adds both to the change doc; list them in the PR | A reviewer should see them | They follow unchanged requirements (FMT-BREAK-087, FMT-BREAK-024) | |
| 8 | 03 | FMT-BREAK-015, FMT-BREAK-054, FMT-BREAK-056 still describe gaps FMT-BREAK-100 now joins | The spec author corrects them | One statement per rule | No output differs | |
| 9 | 03 | `= 1⏎+ 2 /* note */;` behind a wrapped accessor list is now reported without a fix | Follows answer 5A; the spec author adds the example to RH5408-005 | Only the wrapped value kept it silent | Answered pattern (5A); list in the PR | |
| 10 | 03 | Cleanup `squad/deferred/joined-accessor-list-condition-three-copies.md` | Taken in as an adjacent fix; the entry is deleted | The run rewrites the RH5408 copy | The copies agree, so no output changes | |

## Open output questions (batch 2, asked in the chat, before the test implementer)

Numbered in the chat as follows, with the option labels of the handovers:

1. 03, question 1: line breaks inside a function-pointer type or between an array type's brackets. In the chat, B states that a line break in a type argument list of or around such a type is not reported either (`delegate*<int,⏎void> F`), because the refusal by node kind of 03, *Architecture findings*, gives that.
2. 03, question 2: a comment inside the initializer's value, RH5408.
3. 02, question 1, with the neighbour 03 adds: a tuple type of three or more elements that a comment keeps wrapped.

Told with them: the tuple rule makes four method heads of `tests/Reihitsu.Analyzer.Test/Naming/RH4115LocalVariableCasingAnalyzerTests.cs` 236 to 282 columns long.

The architecture finding of 03 (SHARED-JOIN-003 makes three analyzers decide what the formatter joins) is decided with the answer to 1: with A, a plain line check; with B, the refusal by node kind. No per-gap model in either case.

## Follow-up candidates

- The formatter keeps the line break in `int[⏎]` (its tuple-type half is now in the run) (01, thoenissen/Reihitsu#2120). No damage; no corpus hit in `src/`, Scruffy not searched. `register`: passes no condition of the filter.

## Progress

- Done: claim, intake check.
- The first session was started without the repository attached and was stopped at the maintainer's request. Its spec author was stopped before it wrote anything, so there is no 01 handover. A new session takes over this branch and draft PR; its lead spawns the roles by their `subagent_type`.
- Done: spec author, `shape question` (01). `scripts/prepare.sh` ran; SDK 11.0.101.
- Done: spec author, full draft (02), cd77d5c; change doc `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`, Draft.
- Done: skeptic (03), `output question`.
- Waiting: the maintainer's answers to batch 2.
- Next: spec author amendment (fresh) with the answers and decisions 7 to 9, then the test implementer.
