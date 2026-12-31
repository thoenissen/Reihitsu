# Run header-blank-lines

- Issue: thoenissen/Reihitsu#2543 (`agent-filed`; its goals are proposals)
- Branch: `claude/issue-2543-header-blank-lines`; draft PR: 2562
- Lane: behavior-change — requested new formatter output and new analyzer rules
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; none skipped
- Prerequisites named in the issue's comment (2541, 2542, 2362) are closed and merged into the base `27e63c0`.

## Intake check

`scripts/format.sh` on the issue's inputs at `27e63c0`: the goal does not hold yet. No blank line is written behind a file attribute list or behind an extern alias directive; one is written behind the last using directive. Every "Before" output of the issue is confirmed. No rule reports the gaps.

## State

- Last step finished: the maintainer answered question 21 (escalation 10) with A
- Next step: the change of answer 21 and decisions 30 and 31, which refuses a class and is no fourth repair round: spec author (`42-spec-author.md`, running), test implementer (`43-test-implementer.md`), implementer (`44-implementer.md`), cleaner (`45-cleaner.md`) and spec checker (`46-spec-checker.md`), auditor on the change (`47-auditor.md`) and validator (`48-validator.md`), issue manager (`49-issue-manager.md`), publish. One FMT-UNSUP number is asked from the coordinator (draft: FMT-UNSUP-027), with a 15-minute timer; without an answer, escalation 11
- Audited SHA: `0fd408024f1a2891b4b732c0060c68444405ebb3` (fourth audit, with a finding)
- Open worklist: answer 21, which answers finding 6, and decisions 30 and 31

## Maintainer answers

Output questions 1 to 9 of `01-spec-author.md`, asked in one batch. The maintainer answered all of them "as recommended", so option A holds for each; the inputs and outputs are in that handover.

1. File attribute lists stay together; an author's blank line between two of them is kept.
2. The blank line behind the last file attribute list is written whatever follows it.
3. Extern alias directives are a block of their own, followed by a blank line, in a namespace too.
4. The RH5501 and RH5503 fixes stay unchanged.
5. Four new rules, RH5050 to RH5053, with the spans and messages of the table; each a warning, enabled by default, with a code fix and Fix All. This also answers escalation 5 (new rules).
6. The new rules report next to RH5020, RH8303, and RH5031.
7. A gap with a preprocessor directive is reported wherever the formatter writes a blank line, and the fix writes what the formatter writes.
8. Code on the element's line is not reported by the new rules.
9. A conditional group in the new gaps stays with the block above it.

Output questions 10 to 13 (`02-spec-author.md`; 11 with inputs 4 and 5 of `03-skeptic.md`), 14 to 17 (`03-skeptic.md`), 18, and escalation 9 (as question 19), asked in one batch. The maintainer answered all of them "as recommended", so option A holds for each.

10. A comment directly below the element is reported also when a blank line stands below the comment.
11. The new rule asks only for the blank line behind the element: inputs 3 and 4 are reported, inputs 1, 2, and 5 are not, and the fix writes only the blank line above the region directive.
12. Code behind a comment that spans several lines is reported, without a fix.
13. An incomplete element (a missing `;` or `]`, an `extern` without `alias`) is not reported.
14. A region directive below a conditional group or a restoring directive that stays with the element is reported by the new rule too, and the fix gives the formatter's output.
15. An element with a syntax error in it, or between it and the next element, is not reported; an error elsewhere in the file changes nothing, and the fix is offered.
16. Documentation of the next declaration on the element's line with a blank line below it is reported by RH8303 only.
17. The blank line is added to the *Violation* and *Correction* blocks of the pages of RH5502, RH5504, RH6011, and RH6012; the list is complete, and the pages of RH5501 and RH5503 stay.
18. The code-fix titles are those of the change doc's section 8.
19. Escalation 9: the decision where the blank lines of a header gap go moves from `BlankLineEditor` into one shared type in `Reihitsu.Core`, used by the formatter, the four rules, and their fixes. Formatter output stays the same apart from the new blank lines.

20. (`04-spec-author.md`) Documentation of the next declaration on the element's line, with a blank line lower in the gap: A, the new rule does not report it.

After answer 20 the maintainer reviewed all points again with examples, answers 1 to 20 and the cases of decisions 6 to 8, and confirmed all of them without a correction.

21. Escalation 10, asked after the fourth audit: text the parser skips although the compiler reports no error is declared unsupported in the formatter, in this run (A, as recommended). The formatter returns such a file unchanged; the CLI reports it as other unsupported syntax, with the reason `text the parser skips` and exit code 2; every code fix whose formatted node holds such text is no longer offered there; the fixes of RH7201 to RH7207 are not offered for a using block that holds it. RH5050 to RH5053 stay silent next to such text. Files with a syntax error are skipped as before, and text the parser skips inside a documentation comment is not meant.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Internal choices of `01-spec-author.md`: one requirement per gap, FMT-BLANK-026 extended, one shared spec for the new rules | Accepted as proposed | Each gap has its own reason; shared behavior is stated once | Spec wording and ownership only | `784a31c` |
| 2 | Spec author | Continue the first spec author or spawn a fresh one for the full draft | Fresh | Context growth 120 thousand tokens with a cold cache | Process only | – |
| 3 | Skeptic | Internal choices of `03-skeptic.md`: state the exemption by the gap as written, state the region clause by its cause (with 14A), insert the line breaks in the fix without calling the formatter | Accepted as proposed; routed to the spec author with the answers of the second batch | Each boundary is then stated by its cause, and a file with a syntax error elsewhere still gets the fix | Spec wording and implementation route; the outputs are questions 14 and 15 | with the amendment |
| 4 | Skeptic | Architecture finding: the placement owner is out of the rules' reach | Change the structure in this run, as the maintainer's answer 19 confirms | The class is common code, and a private copy would drift | Existing formatter output does not change | with the implementation |
| 5 | Spec author | Accept the change doc | Accepted once the amendment is written; its status is set with it | The skeptic has run, and every visible output change is answered (1 to 18) | Every listed change is answered | with the amendment |
| 6 | Spec author | RH5053, region directive below a conditional group behind the head of a file-scoped namespace | Not reported for the region's own blank line | Follows answers 11 and 14: behind the head the group does not stay with the element, so the blank line is the region's | Covered by answers 11 and 14; listed in the PR | `2720f78` |
| 7 | Spec author | Region directive below a restoring directive or a group, with a blank line higher in the gap | Reported | Follows answers 7 and 14: a blank line elsewhere in the gap does not stand in | Covered by answers 7 and 14; listed in the PR | `2720f78` |
| 8 | Spec author | A comment that spans lines and starts on its own line below the element, with code behind its `*/` | Reported, fix offered | Follows answer 12, whose reason is that the rule does what RH5030 does; RH5030 offers its fix here (`03-skeptic.md`, run) | Covered by answer 12; listed in the PR | `2720f78` |
| 9 | Implementer | Scope growth: the shared type `GapSeparationPoints` also serves the gaps between members and in front of switch sections | Accepted | They use the same decision; two owners would be a copy | The output of those gaps is unchanged (`07-implementer.md`, comparison and tests) | `19fa77eb` |
| 10 | Implementer | Code owner of `GapSeparationPoints` | `sdd/specs/formatter/blank-lines.md` | It implements FMT-BLANK-026, and a type has one owning spec | Spec ownership only | `19fa77eb` |
| 11 | Repair 1 | Text the parser skips without any error of the compiler, such as `using System;` / `#pragma foo` / `)` / `class C;` (only the warning CS1633; `scripts/compile-fixture.sh`: compiles) | The element is reported (the fix: decision 12) | Answer 15 silences the rule because the compiler already reports an error; here it reports none. The first sentence of SHARED-HEADER-006 says the same, its second is imprecise | Covered by answer 15; listed in the PR | with the repair |
| 12 | Repair 1 | The fix where the gap holds text the parser skips and the compiler reports no error there (`11-test-implementer.md`: the placement differs from FMT-BLANK-026, and `) class C;` is split) | The fix is withheld whenever the gap holds skipped text; the diagnostic stays. This replaces "the fix is offered" for the shape. The formatter's output for it stays as on `main` | A rare input class: refused by a cheap check on its cause (`sdd/policy.md`, *Code-fix coverage*), no placement logic for skipped text | Withholding a fix for a rare class puts no output in question; named in the PR | with the repair |
| 13 | Repair 1 | The formatter needs two passes for `[assembly: System.CLSCompliant(true)]` / `#pragma foo` / `) class C;` and for the same gap behind an extern alias directive; `main` leaves both unchanged, so the run causes it. Behind a using directive, behind a namespace head, and between two members, `main` needs two passes too (run on both) | The class is refused by its cause: where a gap holds text the parser skips, the blank lines of FMT-BLANK-021 and FMT-BLANK-023 to -028 are not inserted, and the gap stays as written; RH5050 to RH5053 do not report there. Replaces decisions 11 and 12 | A safety rail (idempotency) the run would break; one cheap check in the shared owner answers it for the formatter, the rules, and the fixes. The gaps `main` already fills are an adjacent fix by the same check | Leaving a rare input class as written puts nothing in question; answer 7 reports where the formatter writes a blank line, so where it writes none, nothing is reported; named in the PR | with the repair |
| 14 | Repair 1 | `using System;` / `where` / `async` / `: x` / `class C;`: the compiler places its error directly behind the `;`, and the error is about a type name missing at the start of the next element | Reported, as implemented | SHARED-HEADER-006: an error inside the next element changes nothing; the element the error is about decides, not its position | Decided by answer 15 (an error elsewhere changes nothing) | `b5d7c01d` |
| 15 | Repair 1 | FMT-BLANK-011 in a gap that holds skipped text, above or below that text | Not inserted there either: decision 13 covers the comment's blank line in the gaps it names. The blank lines of a region directive (FMT-BLANK-013) stay | The gap is left as written by one check on its cause; a separate placement for a comment would be reasoning about the rare class | Leaving a rare input class as written; named in the PR with decision 13. The code met it for some inputs only (`18-spec-author.md`); the implementer adds the check | with the repair |
| 16 | Repair 1 | Findings 1 and 2 of `17-spec-checker.md` | SHARED-HEADER-006 states decision 14; the change doc and the *Why* name exactly the blank lines the refusal is about | The texts are wider than the code and the decisions | Spec wording only | with the repair |
| 17 | Repair 1 | FMT-BLANK-011 between two using directives whose gap holds skipped text and a comment | Not among the gaps of decision 15; the using phase owns the gap and it stays as on `main`. FMT-BLANK-011 is worded to match FMT-BLANK-026 | Decision 13 names the gaps, and none lies between two using directives | The output stays as on `main` | with the repair |
| 18 | Repair 1 | The gaps between two file attribute lists and between two extern alias directives, as gaps of decision 15 | Confirmed: a comment there gets no blank line next to skipped text, as the code does | One check covers every gap it reads; only the using phase owns a gap of its own | Leaving a rare input class as written; named in the PR with decision 13 | `43bfc5a0` |
| 19 | Repair 1 | Validator next to the auditor instead of after it | At the same time, on the same code; it runs again if the audit leads to a compiled change | The auditor runs no repository tests, so the two are independent | Process only | – |
| 20 | Audit 2 | Finding 2, architecture finding (repeats the class of finding 1): skipped text or an error held by an empty token between the element and the next element is not seen | Refused by its cause: the gap ends at the first token of the next element that has text, and skipped text anywhere in that gap, also on a token without text, silences the rule (`26-spec-author.md`). A token without text alone does not, so decision 14 holds. One cheap check in the owner the four rules and their fixes share; no list of shapes | The second finding of the class; the cause is that the gap was read from its two outer tokens alone | SHARED-HEADER-006 already asks for silence; files that do not compile | with the repair |
| 21 | Audit 2 | Finding 3: between two using directives the refusal of decision 15 leaves out a blank line `main` writes | The gap stays as on `main` in every shape (decision 17); the check of decision 15 does not apply to it | An unchanged output that the run must not change | Back to the output of `main` | with the repair |
| 22 | Audit 2 | Finding 4: RH5020 and RH8303 report a comment that FMT-BLANK-026 leaves without a blank line, against SHARED-DIAG-010 | SHARED-DIAG-010 names it as an exception, in the form of its other exceptions, by its cause: skipped text in the gap | The two rules do not change, and a change to them for a rare class would be more code | The reports of RH5020 and RH8303 on such code stay as on `main`; named in the PR | with the repair |
| 23 | Repair 2 | The test without a requirement tag that pins `main`'s output between two using directives where only skipped text stands on the line above the comment, which FMT-BLANK-011 contradicts | Kept, untagged | Decision 21 keeps this gap as on `main` in every shape, and the test shows a change to it; the contradiction itself is the registered candidate of `21-spec-author.md` | The output stays as on `main` | `d51e76ce` |
| 24 | Repair 2 | Finding of `30-spec-checker.md`: the exception in SHARED-DIAG-010 is wider than the refusal of FMT-BLANK-026 | The exception names the gaps in which FMT-BLANK-026 withholds the blank line above a comment, by reference; the auditor checks the wording instead of another spec check | One statement of the gaps; a text-only change in one sentence | Spec wording only | with the repair |
| 25 | Audit 3 | Finding 5: an unordered using block with a preprocessor directive that the parser keeps with skipped text in trailing trivia is reordered, and the formatter then needs two passes | The block is not reordered and the fixes of RH7201 to RH7207 are withheld for it, as SHARED-USING-009 asks for every other block with a directive among its directives; the guard reads the trailing trivia too | A safety rail (idempotency) the run breaks; the guard's premise that a directive stands in leading trivia alone is wrong, and on `main` a using directive also moves across such a directive, out of an `#if` group | Leaving a rare input class as written, and withholding a fix for it; named in the PR | with the repair |
| 26 | Audit 3 | The gap between two using directives that holds skipped text, once the using phase no longer lays such a block out | Left as written, like every other gap of decisions 13 and 15, the comment's blank line included. Replaces decisions 17, 21, and 23; the exception and the code for it are removed | One refusal by its cause, without an exception that another phase's behavior would have to decide | Leaving a rare input class as written; named in the PR | with the repair |
| 27 | Repair 3 | A directive with skipped text behind the last using directive of a block | Makes the block unsafe too (`35-spec-author.md`) | It stands in that directive's trailing trivia and would move with it; no exception to the check | Leaving a rare input class as written; named in the PR with decision 25 | `dfaf9c0d` |
| 28 | Validation | The failing case of `Reihitsu.Tooling.Test` | Not the run's: neither `scripts/`, `src/Reihitsu.Tooling`, nor the test differs from `main`, and the case passes on a second run; a follow-up | An intermittent failure that exists on `main` | No visible surface of the run | – |
| 29 | Audit 4 | Finding 6, architecture finding: the refusal of decisions 13 and 15 lists the elements behind the gap, and the end of the file is missing from the list | Refused by its cause unless the maintainer chooses 21A: skipped text in a gap alone decides, in every gap, and the list goes | The second finding of the class; narrowing back to `main` would bring back finding 5 | Leaving a rare input class as written; named in the PR | after the answer |
| 30 | Audit 4 | The fixes of RH7201 to RH7207 can write code that does not compile where a using block holds skipped text without a directive next to it (`40-auditor.md`, candidate 1), also on `main` | Adjacent fix in this run: skipped text in the block withholds them, instead of a directive in trailing trivia | The same guard this run changes, a few lines, with a test | Withholding a fix for a rare class; named in the PR | after the answer |
| 31 | Answer 21 | What of the run's earlier handling of skipped text stays | Every special case for it that the formatter runs goes, unless a node-level input that holds only part of the shape still needs it (FMT-UNSUP-003): the refusals of decisions 13, 15, and 26 in the blank-line phase, and the exception of decision 22 in SHARED-DIAG-010, since a refused shape is not one the formatter keeps. What stays: the silence of RH5050 to RH5053 (SHARED-HEADER-006) and the guard of the using fixes and of RH7207's layout check (decisions 25, 27, and 30) | `sdd/policy.md`, *Special cases do not grow the source*: a declaration deletes every special case it makes unnecessary | Decided by answer 21 | with the change |

## Follow-up candidates

The two passes over skipped text that `12-spec-author.md` names are repaired by decision 13. From `13-spec-author.md`, about text the parser skips without a compiler error, no user code damaged, no corpus file named:

- FMT-BLANK-011 in front of a statement (`18-spec-author.md`) or an enum member (`23-spec-checker.md`) whose gap holds skipped text depends on what else the gap holds. Mark: `register`.
- FMT-BLANK-013 writes no blank lines around a region directive above skipped text, and RH5031 reports it (`18-spec-author.md`). Mark: `register`.
- A `///` comment moved off the line of skipped text leaves a trailing blank that a second pass removes (`15-implementer.md`, `33-auditor.md`). Mark: `register`.
- Two or more blank lines above skipped text are not reduced to one (`20-implementer.md`). Mark: `register`.
- RH5020 reports a comment above skipped text, or on its line, although a comment or a directive stands directly in front of it, against RH5020-003 (`33-auditor.md`). Mark: `register`.
- The entries about the using phase over skipped text (`13-spec-author.md`, `15-implementer.md`, `21-spec-author.md`, `27-test-implementer.md`, `33-auditor.md`) are answered by decisions 25 and 26; the auditor or the lead runs their inputs again before the register is written, and one that still shows two passes is registered.
- A conditional directive with skipped text in front of a using block, behind another header element, does not keep the block from being reordered, as on `main` (`35-spec-author.md`; the input is there). Mark: `register`.
- An empty type loses its braces above a disabled `;` when text the parser skips stands below it, also on `main` (`37-implementer.md`, with the input). Mark: `issue`: it damages user code, since the output does not compile in the build that enables the `;`. A safety-rail defect that exists on `main` alone: a `bug`, named first under the PR's `Review notes`.
- `ScriptConcurrentBuildTests.ScriptsStartedAtOnceSucceed` fails now and then for `lane-check.sh` (`41-validator.md`): line 125 pipes the changed paths with `printf` into the checker under `set -o pipefail`; when the reading process ends without having read them, `printf` can fail with `Broken pipe`, and the script exits with 2 although the checker succeeded. The files are the same on `main`. Mark: `issue` (tooling, not filtered).

Answer 21 decides the formatter's part of every entry above about skipped text; what still holds once the change is built, such as RH5020 above skipped text, is run again before the register is written.

## Notes for the PR

- Decision 13 also changes gaps `main` already fills (behind the using block, behind a file-scoped namespace head, between two members, in front of a switch section) and the code fixes that format them, such as RH3202: name it with an input, *Before*, and *After*.
- Decisions 6 to 8 are confirmed by the maintainer and need no listing as open to overruling.
- The example of decision 13 in the PR includes a comment (`18-spec-author.md`); RH5020 can report a comment the formatter leaves as written there.
