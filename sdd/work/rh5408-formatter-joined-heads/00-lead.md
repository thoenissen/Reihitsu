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
- Batch 2: the maintainer approved the recommended options, so 1A, 2A, 3A. The inputs, outputs, and neighbours are those of the handovers named here; the four test method heads of 236 to 282 columns were shown with the batch and drew no objection.
  - 1A (03, question 1): the formatter joins the line breaks inside a function-pointer type and between an array type's brackets, wherever the type stands; brackets that hold a size (`new int[⏎3]`) stay as written. RH5408, RH5401, and RH5419 report them in a head, without a fix when a comment stands there (`int[ // c⏎] H { get; set; }`).
  - 2A (03, question 2): RH5408 reports an auto-property whose initializer's value holds a comment or a directive, and the fix leaves the value's trivia where it is. A comment between the accessors or in front of the value keeps the rule silent.
  - 3A (02, question 1): a tuple type that a comment keeps on several lines gets one element per line, as a tuple value does; with a comment in a nested tuple type (`new List<((int A, // c⏎int B) X, int Y)>()`) the outer elements get their own lines too.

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
| 11 | 03 | Architecture finding: SHARED-JOIN-003 makes three analyzers decide what the formatter joins | Remove the shared decision: with 1A no line break in a head is kept, so SHARED-JOIN-003 becomes a check whether neighbouring tokens of the head stand on different lines; no per-gap model | The analyzer cannot decide by the formatter's cause | Follows 1A | |
| 12 | 03 | `squad/deferred/function-pointer-type-head-line-breaks.md` and the `int[⏎]` candidate | Both are carried out by 1A; the register entry is deleted in this run | Nothing is left of them | Follows 1A | |
| 13 | 04 | Question 1 of 04: a function-pointer type inside an expression with a comment in its calling conventions or its parameter list | Option C: the list that holds the comment stays as written; the type's other gaps are joined | A comment there is a rare input, so the construct is left as written after a cheap check (`sdd/policy.md`, *Special cases do not grow the source*); for the parameter list, the unchanged FMT-BREAK-014 demands it | Leaving a construct as written for a rare input class is no output question (`squad/maintainer.md`); name it in the PR | |
| 14 | 04 | A function-pointer or array type as an indexer's parameter type | Follows answer 1A: joined, RH5419 offers its fix | 1A holds wherever the type stands | Answered pattern (1A); list in the PR | 5d44025 |
| 15 | 04 | `new int[3][⏎]` | Follows answer 1A: joined | The second brackets hold no size | Answered pattern (1A); list in the PR | 5d44025 |
| 16 | 04 | `typeof(int[ // c⏎])` | Follows answer 1A: the comment's line break stays, the other gaps are joined | The comment needs its line break | Answered pattern (1A); list in the PR | 5d44025 |
| 17 | 04 | `= true ? // c⏎1 : 2` behind a wrapped accessor list | Follows answer 2A: reported, no fix offered | The formatter refuses the comment there | Answered pattern (2A); list in the PR | 5d44025 |
| 18 | 04 | Who writes the sentence decision 13 needs | Continue the author of 04 although its context is large | One sentence, warm cache; a departure from the continue-or-fresh table | Process | |
| 19 | 06 | Two new shared members in `Reihitsu.Core` (`IsHeadWrapped`, `IsJoinedAccessorList`), and `CanJoinSignatureOntoAccessorList` kept without its one-line condition | Accepted | The members carry out decisions 10 and 11; the helper has one clear job and its tests | Internal structure | bb691a1 |
| 20 | 08 | Finding 1 of 08: which answer the new rule-page texts of RH5401, RH5408, and RH5419 follow | Answers 1A and 5A of batch 1, which stated them: under 1A the pages of RH5401 and RH5419 say that line breaks in front of the name count, under 5A the page of RH5408 says that line breaks inside the initializer's value do not count; 2A of batch 1 covers the gap between `this` and `[` on the RH5419 page. The spec author records it in the change doc | The effect on the pages was part of the options the maintainer chose | Answered (1A, 2A, 5A of batch 1) | |
| 21 | 08 | Finding 3 of 08: the table in 05 omits tags that the tests carry | No repair | The tags are in the tests; `sdd/work/` is deleted before publishing | Internal record | |
| 22 | 09 | The RH5408 page also says that the modifiers, the type, and the name belong on the line | Follows answer 1A | 1A reports these line breaks for RH5408 too, so the page describes what the rule reports | Answered pattern (1A); list in the PR | a391bfd |
| 23 | 10 | Order of the spec checker on the repair and the auditor | They run at the same time on one commit | The repair changes only change-doc records; neither role changes the tree | Process | |
| 24 | 13 | The failing tooling test uses a wrapped tuple type as a wrap the formatter keeps | Same requirement (FMT-BREAK-100); the test implementer owns it | The tuple rule removes the behavior the test's input relies on | The output is the one the maintainer answered | |
| 25 | 14 | `src/Reihitsu.Cli/README.MD` does not say that tuple types are joined too | The spec author corrects it in repair round 2 | User documentation of the changed behavior | It follows the tuple rule the maintainer confirmed | |
| 26 | 15 | The CLI README does not name the joins of function-pointer types and array brackets | Accepted | The paragraph names no comparable join, and nothing in it became wrong | User documentation only | 57b1d445 |
| 27 | 18 | Architecture finding: five summaries restate which requirements refuse a comment in the gaps of FMT-BREAK-102 | Remove the copies: the summary of `PrecheckPhase.GetJoinedGapReason` is the one statement; the summaries of `JoinedGap`, `JoinedGapUtilities`, and `ContinuationJoinRewriter` point to it and name no condition of their own | The finding repeats finding 1; correcting the copies would leave them free to drift again | Comments only | |
| 28 | 18 | The validator run on 3b5466eb | Stopped; repeated on the final tree | A changed C# file needs a new run anyway | Process | |

## Follow-up candidates

- The brackets of `new[⏎] { … }` and `stackalloc[⏎] { … }` keep their line break (04, thoenissen/Reihitsu#2120), with the options and recommendation of 04. No damage; no corpus hit in `src/`, Scruffy not searched. `register`.

## Progress

- Done: claim, intake check.
- The first session was started without the repository attached and was stopped at the maintainer's request. Its spec author was stopped before it wrote anything, so there is no 01 handover. A new session takes over this branch and draft PR; its lead spawns the roles by their `subagent_type`.
- Done: spec author, `shape question` (01). `scripts/prepare.sh` ran; SDK 11.0.101.
- Done: spec author, full draft (02), cd77d5c; change doc `sdd/changes/2026-12/tuple-types-and-wrapped-heads.md`, Draft.
- Done: skeptic (03), `output question`.
- Done: batch 2 answered.
- Done: spec author amendment (04), 5d44025; change doc Accepted.
- Done: `origin/main` (2ad336e) merged, daac6a0; decision 13 in the specs, 5c05175.
- Done: test implementer (05), 4b5b0c1, `tests written`.
- Done: implementer (06), bb691a1, `tests pass`; +167/-61 under `src/`, no new type.
- Done: cleaner (07), e339d11, `clean`; Release build without warnings.
- Done: spec checker (08), 0731786, three findings, all about records; no mismatch between spec and code.
- Repair round 1 (records only): findings 1 and 2 to the spec author (09).
- Done: repair (09), a391bfd.
- Done: spec checker on the repair (10), 52df30f, `consistent`.
- Done: auditor (11), full audit of fca97f2, `pass, text cleanup`: one comment finding.
- Done: cleaner (12), a69f72a, the comment finding; `TEXT-ONLY PROOF: PASS` against fca97f2, so no second audit.
- Done: validator (13) on f0d5556, `fail`: six cases of `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncAcceptsAnAuthoredWrapOnlyWhereTheJoinedLineFitsTheLimit` in `Reihitsu.Tooling.Test`; every other project passes.
- Repair round 2 (one test): the test implementer (14), then cleaner, spec checker, auditor on the repair, validator.
- Done: test implementer (14), ad320137; the whole tooling project passes (629), architecture 367.
- Done: spec author (15, README), 57b1d445; cleaner (16), `clean`.
- Done: spec checker (17), `consistent`; auditor on the repair (18), `pass, text cleanup`, audited 3b5466eb: one repeated comment finding (decision 27).
- Done: cleaner (19), 7fd93584; `TEXT-ONLY PROOF: PASS` against 3b5466eb, so no further audit. The audited SHA for publishing is 7fd93584.
- Running: validator (20) on the final tree.
- PR text and register entry are drafted in /tmp/pub (`body.md`, `implicit-creation-bracket-line-break.md`).
- Next: publishing (`lead.md` section 8).
