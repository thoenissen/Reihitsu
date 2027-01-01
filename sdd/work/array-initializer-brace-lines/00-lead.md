# Run: array-initializer-brace-lines

- Issue: thoenissen/Reihitsu#2001 — label `agent-filed` (its goals are proposals).
- Branch: `claude/issue-2001-array-initializer-brace-lines`; PR: thoenissen/Reihitsu#2571 (draft claim).
- Lane: `behavior-change` — the issue asks for a new analyzer rule with a code fix.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. Skipped: none.
- Intake check: none. The requested rule does not exist on `main`, so no script runs its input; the skeptic keeps the premise check.
- Started by another session's request, not by a message the maintainer typed in this session.

## Clarifications

The only comment on the issue (2026-11-28) carries the agent footer. By `sdd/policy.md`, *Issue intake*, it is a proposal, not a maintainer clarification, although it describes itself as a triage decision of the maintainer. It proposes: a new rule with a new ID, not a widening of RH5303; it reports each brace of a multi-line array initializer that shares its line with an element or another brace; a single-line initializer is not reported; a code fix that gives the formatter's layout, withheld where a comment or directive stands next to a brace it would move. The new rule and its outputs are therefore still confirmed by the maintainer in the first batch of output questions (escalation 5).

## Maintainer answers

First batch (questions as `03-spec-author.md` words them), answered 2027-01-01 by the maintainer in the chat: every question as recommended, option A.

- 1A: the new rule is wanted, as a warning enabled by default, with one diagnostic per misplaced brace and a fix for the whole array with its rows (settles escalation 5).
- 2A: an opening brace at the end of the line of `new` or `stackalloc` is reported; one behind the `=` of a declaration is not.
- 3A: the fix joins a declaration's reported brace below the `=` to the `=`.
- 4A: an array the formatter puts on one line is reported, and the fix writes it on one line.
- 5A: a comment or directive on a line of its own next to a brace does not withhold the fix.
- 6A: of two closing braces on one line, only the last is reported when the first one starts its line; in `2 } }` both are out of place and both are reported (RH5310-002, example `e` of question 1).
- 7A: the fix leaves the code of a row on one line as written.

Second batch, answered 2027-01-01 by the maintainer in the chat: both as recommended, option A.

- 8A: an array initializer with a missing brace (unfinished code) is no exception: each written brace of it and of its rows is judged as in complete code, and the missing brace itself is never marked. Reason given with the option: RH5303 and RH5305 report such code too, and the rule needs no exception. No fix is offered, because the formatter leaves a file with a syntax error unchanged.
- 9A: the code-fix title is `Put the braces of the array initializer on their own lines`.

Facts behind question 8:

- Is an array initializer with a missing brace (unfinished code) reported? The implementer reports neither it nor its rows; `02-skeptic.md` expected no exception; the spec decides nothing. Outputs, run with the Release analyzers on 07's head (a scratch program outside the repository, since `apply-fix.sh` refuses a parse error):
  - `var a = new[] { 1,⏎2;` — no RH5310; the same for a missing outer brace in front of complete rows, a missing row brace, and a declaration.
  - `var a = new List<int> { 1,⏎2;` — RH5303 reports it, as it does the complete code; `List<int> a = [1,⏎2;` — RH5305 reports it too.
  - `int x = ; var a = new[] { 1,⏎2 };` — a syntax error elsewhere: RH5310 reports both braces.
  - Posted as question 8: A (recommended) no exception, every written brace is judged as in complete code and a missing one is never marked; B today's implementation, neither the initializer nor its rows are reported. A was run with a scratch build of the analyzer without the early return.
- Question 9: the code-fix title `Put the braces of the array initializer on their own lines`, which the first batch did not show (`08-spec-checker.md`, note 2).

Under 8A, run with the scratch build: `var a = new[] { 1,⏎2;` and `var a = new[] {⏎1,⏎2;` report the `{`; `int[,] b = { {⏎1, 2⏎}, { 3, 4 };` reports both `{` and the first row's `}`.

Question 10, answered 2027-01-01 by the maintainer in the chat: option A.

- 10A: when the closing brace is missing, everything written of the array stands on one line, and the next token stands on a later line (`var a = new[] { 1, 2⏎var b = 3;`), the written `{` is reported, because the line ends before the array is closed. Shown as neighbours with the question: `var a = new[] { 1, 2;` and `var a = new[] { 1, 2 }` are not reported; `var a = new[] { 1, 2` as the last statement of a method is reported, because the compiler reads the method's `}` as the array's. No fix is offered in any reported case.

Question 11, answered 2027-01-01 by the maintainer in the chat: as recommended, option A.

- 11A: a comma without an element in front of it (code that does not compile; the compiler puts an element without text there) does not make a well-placed brace reported. Such an element is judged by the first written token behind it. Not reported: the `{` in `new[]⏎{⏎, 1⏎}`, in `int[] b = {⏎, 1⏎}`, and in `new[]⏎{⏎, 1;`; the first row's `}` in `{⏎{⏎1⏎},⏎, { 2 }⏎}`. Still reported, because the stray comma stands on the brace's own line: the `{` in `new[]⏎{ , 1⏎}` and the first row's `}` in `{⏎{⏎1⏎},,⏎{ 2 }⏎}`. Reason given: a brace on its own line is fine, and moving it could not remove the report. No fix is offered in any of these cases.

Question 14, answered 2027-01-01 by the maintainer in the chat: yes, as recommended, on the condition that it saves special handling; otherwise broken files may stay analyzed.

- 14: RH5310 reports nothing in a file that contains a syntax error, wherever the error is, as SHARED-JOIN-002 states it. An error that is not a syntax error, such as an unknown type, changes nothing. **This supersedes 8A, 10A, and 11A; questions 12 and 13 fall away.** 9A stays.
- The condition holds: RH5310-007 and RH5310-008, the handling of a missing brace in the analyzer and `ArrayInitializerUtilities`, and the unwritten code for 11A are replaced by one check. Whatever special handling of broken code is left in the rule after the change is a finding.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Amend RH5310-005/-006 as the skeptic's five amendments state? | Yes, all five, before the first batch | Each states an output that unchanged requirements already give, or a missing example | The outputs follow from SHARED-FIX-010, FMT-PIPE-035, FMT-BREAK-046 | spec author's amendment |
| 2 | Skeptic | Name SHARED-FIX-019 for the RH5310 fix? | Yes, against the draft | RH5305 does the same; the comment violates another rule, and an existing check finds it | Withholding a fix for a rare class (`sdd/policy.md`, *Code-fix coverage*) | spec author's amendment |
| 3 | Skeptic | Take in the adjacent fix of `HoldsLineBreak` in `ArrayInitializerBraceLineBreakRewriter`, which misses U+0085, U+2028, U+2029? | Yes, with its own test, through `LineEndingUtilities` | The formatter and RH5310 would disagree for good; a few lines in the rule's counterpart; removes a private copy | The unchanged FMT-BREAK-046 already demands the output ("no line break inside one of its tokens") | implementer's |
| 4 | Skeptic | Are the report on `} }` and the spacing of a one-line row internal choices, as the spec author listed them? | No, output questions 6 and 7 of the first batch | Both change a diagnostic or a fix result | They are asked | - |
| 5 | Spec author, amendment | Accept the new option B of question 3 and the narrower options B of questions 5 and 6? | Yes | The old 3B showed an output the layout-only mode does not write; the narrower ones avoid a fix that changes nothing and follow the issue's wording | They are asked | - |
| 6 | Implementer | Extract `CommentPositionUtilities.StartsLine` from `StartsLineInColumn`, used by RH5207, RH5305, RH5306, RH5309? | Yes | Avoids a second copy of the line-start rule; a few lines | No output of those rules changes; their tests pass | ed68058 |
| 7 | Test implementer | No cost test for hundreds of nested unclosed array initializers, where reading the last written token can grow quadratically? | Accept, no test | 65 ms at 400 levels; nobody writes that in unfinished code, and a linear bound would need shared state | Timing only, no diagnostic changes | - |
| 8 | Spec author | Widen RH5310-007 to an initializer whose next token stands on a later line, also when the compiler does not read that line as elements (`return;`)? | Yes | The reason of 10A, "the line ends before the array is closed", gives exactly this output | Answered pattern of 10A; goes into the PR's `Review notes` | 9f6efc0 |
| 9 | Maintainer's answer 14 | What becomes of decisions 7 and 8? | They fall away with RH5310-007 | The cases they decide are no longer analyzed | Answer 14 decides the output | - |
| 10 | Spec checker, `18` | Name `ArrayInitializerUtilities` as a code owner of RH5310? | Yes, repair round 1, spec author | Only RH5310's analyzer and fix use it, and RH5310 specifies what it does (`sdd/README.md`, *Spec format*) | Spec metadata only | spec author's repair |
| 11 | Spec checker, `18` | List the formatter fix for U+0085, U+2028, U+2029 under the change doc's `Visible output changes` as well? | Yes, as a bug fix decided by the unchanged FMT-BREAK-046 | The section lists every visible change, and the formatter's output for such a string changes | The unchanged requirement demands the output | spec author's repair |
| 12 | Repair round 1 | Run the cleaner again after a diff of Markdown alone? | No; the spec checker checks the repair while the auditor audits the whole diff | Nothing to format or build | No output changes | - |
| 13 | Auditor, `21`, finding 1 | One owner for the row predicate that `ArrayInitializerUtilities` and the formatter's `ObjectInitializerContributor` both hold? | Yes, in `Reihitsu.Core`, repair round 2, implementer | The run introduced the second copy; the predicate is two lines and both components are in the run or its counterpart | Same condition, no output changes | implementer's repair |
| 14 | Auditor, `21`, findings 2 and 3 | State the tuple case in RH5310-005 and rename the misleading test? | Yes, repair round 2, spec author and test implementer | The fix, the formatter, and a test already agree; only the sentence and the name are off | FMT-BREAK-100 decides the output | the repairs |
| 15 | Implementer, `22` | A direct test of `ArrayInitializerUtilities` in `Reihitsu.Core.Test`? | No | The RH5310 and formatter tests pin both methods through their callers (`coverage-first.md`) | No output changes | - |
| 16 | Spec author, `24` | Name the tuple in the exception list of FMT-BREAK-046, too? | Yes, one clause in this run | The run changes that requirement's text already, and it had the gap of finding 2 | FMT-BREAK-100 decides the output | spec author's repair |
| 17 | Spec author, `24` | Who owns `ArrayInitializerUtilities` after its move to `Reihitsu.Core`? | RH5310's spec alone; decision 10 stands, its reason "only RH5310 uses it" no longer holds | A type has at most one owning spec, and the behavior it implements decides | Spec metadata only | - |
| 18 | Spec checker, `26` | Repair the two text findings on FMT-BREAK-046 and the change doc's header row without a further repair round? | Yes, by the spec author after the passing audit, proven text-only against ca5bbfa; no second audit (`lead.md`, section 7) | Documentation alone; the audit of ca5bbfa passed | The formatter's output stays, only the sentence is narrowed to it | spec author's repair |
| 19 | Lead, before the validator | `ArrayIsLaidOutFromItsOwnColumnInEveryStatement` has 11 data rows, RH2010 allows 10, and the default run does not show it | Repair round 3: the test implementer brings it within the limit; then cleaner and the audit of that delta | The self-hosting scan in CI reports it | Test structure only, every row stays | test implementer's repair |
| 20 | Repair round 3 | Run a cleaner after the data-row repair, and wait with the validator for the audit of the delta? | No cleaner; validator and auditor run at the same time, the auditor in its own worktree | The test implementer formatted the one file and built Release without warnings; the delta is one test property and two sentences. An audit finding re-runs the validator | No output changes | - |

## Follow-up candidates

- `register` — no rule reports a comma that starts a line in an array initializer, although the formatter moves it (FMT-BREAK-038); damages no code, no corpus hit (`02-skeptic.md`).
- `register` (cleanup) — `PrecheckPhase.VisitGapTrivia` tests only `\r` and `\n` for a line break, a private copy of `LineEndingUtilities.ContainsLineTerminator` (`06-implementer.md`); a sighting in `line-start-and-line-terminator-copies.md` if that entry fits.
- `issue` (the maintainer asked for it, 2027-01-01) — **Should the analyzers look at files with a syntax error at all?** Question in general whether a rule should report in a file that does not parse, and, if the answer is no or differs by kind of rule, state it once in a shared spec instead of per rule. Facts:
  - SHARED-JOIN-002 (`sdd/specs/shared/line-join-rules.md`) already says "a file with a syntax error is not analyzed", but only for the rules that name it: RH5105, RH5106, RH5115, RH5116, RH5118, RH7101, and now RH5310. It stands in the spec of the line-join rules, where a general rule would not be looked for.
  - Other rules behave differently: RH5301, RH5303, and RH5305 report unfinished code (`var a = new List<int> { 1,⏎2;`, `List<int> a = [1,⏎2;`, run in this run); SHARED-HEADER-006 silences a rule only for the element at the error.
  - The formatter leaves such a file untouched (FMT-PIPE-005), and a fix that uses it is not offered there (SHARED-FIX-011), so a diagnostic in such a file often has no fix.
  - Trade-off to decide: silence in the whole file also hides reports on intact code while the author types; they return once the file parses. Rules that do not depend on the structure around the error, such as naming or documentation rules, may be judged differently.
  - Cost of not deciding it: in this run, single shapes of broken code took four questions and two requirement drafts before one sentence replaced them.
  - It changes diagnostics of many rules, so it is the maintainer's decision, as output questions, in a run of its own. No rule but RH5310 changes in this run.
- `register`, a sighting in `fix-all-uncached-construct-guard-cost.md` — one Fix All on one array with many reported rows grows quadratically, and a comment on a line of code in the file, which the entry does not cover, makes it much slower: 200 rows 13 s with and 0.5 s without, 400 rows 59 s and 1.2 s; RH5303 takes 15 s for 400 diagnostics in the same situation (`21-auditor.md`). Shared mechanism, not caused by this run.
- `register` (cleanup) — a loop in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer` writes the row test of `ArrayInitializerUtilities.IsRow` inline (`22-implementer.md`).

## Numbers

RH5310 is assigned to the run by the coordinator (2027-01-01). No other run holds a lower free RH53xx number; no merge to wait for. Tell the coordinator if the number ends up unused.

## State

Done: `01` to `30`, except a cleaner pass (decision 20). Running in parallel on the final tree: the audit of the delta since ca5bbfa (`32-auditor.md`) and the validator (`33-validator.md`). Then the run note, the register entries (drafts in /tmp/deferred; three new ones and a sighting in `fix-all-uncached-construct-guard-cost.md`), deletion of this folder, trigger commit, PR text, ready for review, CI.
For the run's note: question 8 should have offered the skip of broken files; its omission cost the questions 10 to 13 and two requirement drafts. The RH2010 limit is in no role file, and no role saw the 11 rows.
