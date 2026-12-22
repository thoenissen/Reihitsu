# Lead: declaration-spread-spacing

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2357 (`agent-filed`), thoenissen/Reihitsu#2358 (`agent-filed`) |
| Branch / PR | `claude/exciting-brahmagupta-seufr1` / #2425 |
| Lane | behavior-change |
| Lane reason | #2357: new formatter output for declarations, types, attributes. #2358: new formatter output behind `..`. Both change `HorizontalSpacingPhase` and `horizontal-spacing.md` |
| Roles | all roles of the lane; none skipped |

## Intake check (`scripts/format.sh` on main 277d685)

- #2357: goal does not hold; every gap in front of `(`/`[` of the issue's input is kept.
- #2358: goal does not hold; `[.. items, ..arr]` and `[1, ..var rest]` are kept.

## Maintainer answers

The maintainer answered these in the 1.9.0 question round of 2026-12-20. The decision log on the `coordinator` branch (`sdd/work/coordinator/state.md`) records both, and so do the comments on the issues. They count as maintainer answers.

1. #2357, answer 1A: no space in front of the `(` or `[` of a declaration, a type, or an attribute. Complete list:
   - every array rank specifier in a type or an array creation (`int[]`, `int[][]`, `(int, int)[]`, `new int[3]`, `stackalloc int[3]`);
   - an indexer declaration's `[`;
   - an attribute's argument list;
   - the parameter list of a method, constructor, destructor, local function, operator, conversion operator, delegate, record or class primary constructor, extension block, and anonymous method (`delegate(int x)`).

   Unchanged: `stackalloc [] { 1, 2 }` keeps its space, `new (int, int)[2]` keeps the space behind `new`, `operator +` keeps the space between keyword and symbol.
2. #2358, answer 2A: one space behind the `..` of a spread element in a collection expression and of a slice pattern with a pattern behind it: `[.. items, .. arr]`, `[1, .. var rest]`, `[1, .. [2, ..]]`. The list is complete. Unchanged: a slice pattern with nothing behind it (`[.., var last]`, the inner `..]`), a range operator, which stays tight (`arr[..1]`), and the spread of a range (`[.. ..5]`).

Batch 1 (blocks in `01-spec-author.md`), answered in the chat "as recommended": 1A, 2A, 3A.

3. Q1 (#2357), A: a struct's primary constructor and a union's list of case types are tight too: `struct S(int a)`, `union U(int, string);`. The list of additions is complete.
4. Q2 (#2357), A: the `[` of a fixed-size buffer and of a function pointer's calling convention are tight: `_b[4]`, `unmanaged[Cdecl]`. The list of additions is complete.
5. Q3 (#2358), A: the spread of a range with a left operand gets one space like every other spread: `[.. 1..n]`, `[.. ^3..^1]`; the range itself stays tight.

Batch 2, answered in the chat "as recommended":

6. Q4 (#2357), A: an interface's parameter list is tight too: `interface I(int a)`. It is the only addition.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Do the issue comments, which carry the agent footer, count as the maintainer's answers? | Yes; not asked again | The coordinator's decision log records both answers | The maintainer decided both outputs | this file |
| 2 | Spec | Comment in front of an attribute's argument list, `[Obsolete /* c */ ("x")]` | `[Obsolete /* c */("x")]` | FMT-SPACE-013, unchanged, applies a rule's decision behind the last comment | An unchanged requirement gives exactly this output | spec draft |
| 3 | Skeptic | (superseded by the maintainer's answer 6) `interface I (int a)`, which parses but does not compile | Tight, as an answered pattern of answer 3 (Q1): the list is written like a class's and a record's. FMT-SPACE-043 states the bullet by its cause, the parameter list of a type declaration; the change doc's `Decisions` records the case | The answer's reason gives one output; a joined line break is already tight | Covered by an answered pattern; named in the PR's review notes | amendment |
| 4 | Skeptic | Is there a second list of the bracket owners next to `JoinedGapUtilities`? | No: one owner of which list a bracket opens | FC-015 | Internal structure | implementation |
| 5 | Skeptic | `delegate (…)` in `documentation/cognitive-complexity.md` | Left as written | Not formatter output, outside the issues | Text of a page that is no visible surface | none |
| 6 | Skeptic | "a slice pattern in a list pattern" in FMT-SPACE-044 | Drop "in a list pattern" | Answer 2 covers every slice pattern with a pattern behind it | Wording only | amendment |
| 7 | Skeptic | FMT-SPACE-040 assigns a spread's gap twice | Wording corrected, so FMT-SPACE-044 alone decides it | One owner per gap | Output unchanged | amendment |
| 8 | Skeptic | Change docs | Accepted once the amendment is written | Every visible change is answered or decided by an unchanged requirement | Answers 1 to 5 | amendment |
| 9 | Repair 1 | Does the header repair need a cleaner? | No; the spec recheck runs in parallel with the audit | Two Markdown header lines, no C# or build file | No output changes | repair |
| 10 | Audit | Is a second audit needed after answer 6? | No, when `scripts/verify-text-only.sh` proves the change against the audited d599b88 | The answer confirms the audited output; only text changes | The maintainer answered it | change-doc correction |

## Follow-up candidates

- `01-spec-author.md`: positional pattern `o is R (1)` keeps its space. No damage, no corpus hit: `register`, a sighting in `squad/deferred/positional-pattern-parenthesis-gap.md`.
- `02-skeptic.md`: RH6006 and RH6007 do not report whitespace in front of a declaration's or type's `(` or `[`. No damage, no corpus hit in `src/`: `register`.
- `02-skeptic.md`: no rule reports a tight `..` of a spread or slice, and the RH3002 fix leaves one (`[..(xs)]` becomes `[..xs]`). No damage, no corpus hit in `src/`: `register`.

## State

Last step: spec author, shape question. Batch 1 answered. Full draft written, skeptic: proceed on both. Amendment written, change docs accepted. Tests written. Implemented. Clean. Spec checker: two findings (missing IDs in the change docs' headers), repair round 1. origin/main merged. Headers repaired. Spec recheck: consistent. Audit of d599b88: #2358 pass, #2357 one finding, the undecided output Q4. Q4 answered A. Recorded; text-only proof against d599b88 passes. Validator: one failure, `CliTokenAloneGapEndToEndTests.CommentsNextToTheNewGapsAreNotReported` (repair round 2). Tests repaired (2695f5c); the production code was right. Next: cleaner, then spec checker, auditor on the repair, and validator in parallel, publish.
