# Lead state — comment-closing-line

- Issue: thoenissen/Reihitsu#1572, `agent-filed` (goals are proposals). Draft PR #2506, branch `claude/lucid-euler-o3jqi5`.
- Lane: `behavior-change`. Reason: the issue asks to replace a MUST of SHARED-COMMENT-012, and names constructs whose output would have to change as output questions. Every role runs; none is skipped. If the run ends without a change doc, the lane is changed to the one the lane check names.
- Related, not part of the run: #1864 and #2074 (both `Backlog`, both `agent-filed`) propose the opposite direction: break the line in front of the token. Every comment on #1572, #1864, and #2074 carries the agent footer, so what they report as the maintainer's decision is a proposal, not a recorded answer.
- Deferred register entries on the same principle: `line-start-token-behind-multi-line-comment-tail.md`, `rh5302-rh5308-operator-behind-multiline-comment-tail.md`, `rh5203-argument-behind-multiline-comment-tail-in-alignment-column.md`, `chain-first-link-behind-multiline-comment-tail.md`.

## Intake check

`scripts/format.sh` on `main` at f1eb98c, token directly behind the `*/` of a comment that starts behind the previous element and ends on the token's line:

- Stays behind `*/`: using directive, type member (field), member behind its attribute list, accessor.
- Gets a line of its own: parameter, argument, enum member, collection element.

The goal does not hold yet: SHARED-COMMENT-012 says every such token is broken onto its own line. The issue's statement that the formatter keeps the code in general does not hold either; the constructs differ.

## Maintainer clarifications

None in the chat beyond the issue number.

## Maintainer answers

1. **Question 1 (escalation 10): declare the shape unsupported, in this work (1A).** Questions 2 to 4 of the batch do not apply. What the question showed, and the answer therefore covers:
   - The shape: code on the closing line of a delimited comment (`/* */` or `/** */`) that spans several lines, behind its `*/`, wherever the comment starts and in every position, `/* license⏎*/ using System;` included.
   - Not the shape, formatted as today: code on the line below the `*/`; code behind a comment that starts and ends on one line.
   - The whole file is left unchanged. The CLI reports `error: C.cs(3,13): unsupported syntax: code behind the closing line of a comment that spans several lines. The file was left unchanged.` with exit code 2, for a comment that starts in line 3, column 13. The wording was shown as proposed; the location is the comment's start.
   - Every code fix that lays out its result with the formatter is no longer offered when the code it formats holds the shape. Diagnostics stay as they are.
   - Special cases named as deleted, exact list to be confirmed by the change: the separate placement rules for statements, switch sections, labels, a section's opening brace, and chain links behind such a comment.

2. **Batch 2, all four answered with the recommended option A: a line break is written behind the comment.** Inputs and outputs as in the output questions of 02 (its 1 and 2) and 03 (its 1 and 2):
   - an accessor block or get-only accessor list that becomes `=>`, with such a comment and code behind the removed brace: that code starts the next line;
   - a using directive with such a comment that becomes the last one while code shares the old last directive's line: that code starts the next line; the RH7201 to RH7207 fixes do the same (complete list), RH7203's fix is now offered there;
   - the last using directive with such a comment moves up in a file without a final line break: the next directive starts its own line; the same fixes do the same;
   - an unbraced `if` or `else` body whose such comment ends a file without a final line break: the created `}` starts its own line.
   The stated reason: the layout the formatter gives a `//` comment in the same place, or the same file with a final line break.

3. **Standing answer for the rest of the run (chat, 2026-12-26, translated from German):** "I am not fully reachable during the time needed, so you should make any decisions that come up yourself." Asked for the time until the pull request is ready.
   - An output question or escalation that comes up is decided by the lead instead of stopping the run, within answers 1 and 2: the outcome closest to them, else `main`'s output.
   - Each such decision is recorded below as taken on this answer, and the pull request shows its input, old output, and new output, so the maintainer can overturn it.
   - It covers decisions of this run only. Merging, and anything outside the run's branch, issues, and pull request, is not covered.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Shape questions | Is declaring the shape unsupported an option the batch has to name? | Yes; asked as question 1 of the batch, the spec author's questions 1 to 3 follow as 2 to 4 and apply only when it is answered no | `sdd/policy.md`, *Special cases do not grow the source*: rare shape (no corpus hit), exceptions in several requirements, repeated in #1864, #2074, and four register entries | It is asked, not decided | – |
| 2 | Skeptic | Issue goals "code stays on the closing line as a principle" and "one test per construct" | Dropped | Answer 1A replaces them; no construct decides anything for the shape any more | Answer 1A decides the output | – |
| 3 | Skeptic | Where to state that a phase writes a line break behind such a comment | Once, at FMT-UNSUP-005, by its cause; the transform and using requirements point there | Clauses per requirement missed two members | The outputs are asked in batch 2; the placement is wording | – |
| 4 | Skeptic (architecture finding) | Two counts of "a line break stands between two tokens" in the formatter | Fixed in this run inside the formatter: the counting form goes where the change doc already removes it, and the four writing sites use the other form | The counting form causes two of the four defects | Outputs are asked in batch 2 | – |
| 5 | Implementer | `TargetWriteBackUtilities.StartsLineInLayout` and `GetTokenBehind` seem always `true` now, but FMT-PIPE-029 describes the read | Settle in this run: a spec author proves or refutes it; if proven, the clause and the code go | `sdd/policy.md`: the change that declares a shape deletes every special case it makes unnecessary | Outputs stay the same by the proof; a counterexample keeps the code | – |
| 6 | Implementer | Two new public methods in `SyntaxTriviaUtilities` (Core) | Accepted | One owner for a rule three components read; no assembly is a public API | Internal structure | e1d71dc |
| 7 | Spec author (07) | Result of decision 5 | The read and its code stay; the counterexample of 07 becomes an example of FMT-PIPE-029 | An input still depends on it | Output as on `main` | d8d34f0 |
| 8 | Spec author (07) | e1d71dc moved a continuation line of the RH7101 fix two columns left for the input of 07 | Repaired before the audit: spec example, regression test, then the behavior of `main` restored (not an audit repair round) | FMT-PIPE-017 demands `main`'s output | An unchanged requirement decides it | – |
| 9 | Implementer (09) | e1d71dc moved a documentation comment behind a removed accessor `}` to its own line | Repaired in 749cf58 before the audit; a fresh test implementer adds the missing test (11) | FMT-UNSUP-005 asks for no line break there; `main`'s output | An unchanged output, `main`'s | 749cf58 |
| 10 | Implementer (09) | Change doc section 9 names only a comment that ends the file; `using System; /* a⏎b */ /** d */⏎class C { }` changes in the same way | Listed in section 9 by a spec author (10) and tested (11); shown in the pull request | Answer 2 as a pattern: a last using directive with such a comment moves up, and the next directive starts its own line; its reason, the layout behind a `//` comment, holds here | Decided by answer 2 | – |
| 11 | Spec author (10) | Same gap in sections 7 and 8: a documentation comment and code on the removed brace's line start the next line together; `using System; /** d */ class C` keeps its formatter output, and the RH7203 fix goes from withheld to offered | Accepted, listed in the change doc, tested (11); shown in the pull request | Answer 2 as a pattern, on standing answer 3 | Decided by answer 2 | b97d1b9 |
| 12 | Test implementer (11) | Two comments around the last accessor's `}`, the second a documentation comment: FMT-STRUCT-012 with FMT-DOC-014 asks for the block to be kept; `main` and HEAD convert it, with one-line comments too. b97d1b9 made the conversion a spec example | Outputs stay: `main`'s, plus the line break of answer 2 where code follows. The sentence and example leave FMT-STRUCT-012 (13), so no spec sanctions the conversion; the tests stay as characterization (14); the contradiction is a follow-up candidate; the pull request names it | Behavior that looks wrong is neither specified as it stands nor silently fixed (`AGENTS.md`); it exists on `main` outside the run's shape | Standing answer 3: closest to answers 1 and 2, else `main`'s output | – |
| 13 | Spec checker (16) | Findings 1 to 3 (stale `Why:` texts) and 4 (requirements without a newly tagged test) | 1 to 3: repair round 1, spec author (17), whole class searched. 4: no change | 4: already tagged tests hold the changed examples, the checker sees nothing to add | Explanations only, no output | – |
| 14 | Spec author (17), spec checker (18) | RH3004-011 now says no fix is offered for the shape; two low wording findings of 18 | RH3004-011 stands; both findings go to a fresh spec author (19) within round 1; the full audit that follows covers them, so no third spec check runs | Answer 1 (fixes that format the shape are withheld); two sentences and one list entry | Decided by answer 1; the rest is wording | e51b516 |
| 15 | Auditor (20) | Finding 1: the RH7101 fix is no longer offered because the copy of the field split leaves out a member that held the only line break behind a `*/` | Repair round 2: the copy keeps a line break there, the fix is offered as on `main` for every member of the class; not withheld | RH7101-008 and FMT-PIPE-039 demand it | An unchanged requirement and `main`'s output decide it | – |
| 16 | Before the second audit | Validator before the audit's verdict? | Yes, at the same time on the same commit, in a worktree of its own; a finding that changes the tree means a new validator run | Saves the wait; both only read, and the result holds for the audited SHA | Order of two checks | – |
| 17 | Auditor (26): pass with a text cleanup | The validator run on 59316f3 was still going when finding 2 came in | Stopped (its Release build and the full formatter project had passed: 14824); two documentation comments corrected (28, 0e83d60, proven text-only, so no new audit); one full validator run on the final text (29) | `roles/validator.md` asks for a run after a change under `src/`; one run instead of two | Comments only | 0e83d60 |

## Follow-up candidates

- `register` (sighting, 01-spec-author.md): RH5110, RH5206, RH5301, RH5303, RH5305 offer a fix without effect behind such a `*/`; entry `rh5302-rh5308-operator-behind-multiline-comment-tail.md`. Settled instead when the shape is declared unsupported.
- `register` (open question, 11-test-implementer.md, findings 1 and 2; also on `main`): `set { v = value; /* a */⏎} /** d */` as the last accessor converts to `=>`, while `/* d */`, or the same comments behind an accessor that is not the last one, keep the block; with `// a`, `/** d */` moves to its own line. FMT-STRUCT-012, FMT-DOC-003, FMT-DOC-014. Rare input, compiles, loses no comment.

## State

Batches 1 and 2 answered (1A; all A), standing answer 3 for the rest. Two repair rounds done (17-19; 21-25). Audited SHA: 59316f3 (26: pass, text cleanup), then 0e83d60 (text-only, 28). Now: validator (29) on the head; then publish (lead.md section 8). No candidate is marked `issue`, so no issue manager.

Register work, inputs run on 59316f3 (keep every entry, since only the maintainer drops one):
- `line-start-token-behind-multi-line-comment-tail`, `rh5302-rh5308-…`, `chain-first-link-…`: the formatter refuses the input; RH5302, RH5308, RH5201 still report and offer no fix. `rh5203-…`: still no diagnostic; the formatter refuses. `rh5110-declaration-…`: unchanged. `switch-expression-arm-placement-cost`: `EnsureTokenStartsLine` is gone, the cost stays.
- New entry, accessor conversion next to a documentation comment, last accessor: `/* a */⏎} /** d */` gives `set => _v = value; /* a */ /** d */`; `// a⏎} /** d */` gives `set => _v = value; // a`, an empty line, `/** d */`; `/* a */⏎} /* d */` keeps the block; the same with `/** d */` on a `get` that is not last keeps the block.
