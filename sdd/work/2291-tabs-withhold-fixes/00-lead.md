# 00 — Lead

| | |
|---|---|
| Issues | thoenissen/Reihitsu#2291 (`agent-filed`) |
| Slug | `2291-tabs-withhold-fixes` |
| Branch | `claude/awesome-edison-57fb91` |
| Pull request | thoenissen/Reihitsu#2454 (draft claim) |
| Lane | `behavior-change` — the issue requests changed code-fix behavior, with a change doc |
| Roles | all: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue` |

## Issue status

The issue is `agent-filed`, and it and its comments carry the agent footer, so the decision it attributes to the maintainer is a proposal until the maintainer confirms the outputs. thoenissen/Reihitsu#2241 (closed as not planned) was closed in favor of this issue; thoenissen/Reihitsu#2290 (the same idea for comments) is a later run of its own and is not part of this one.

## Intake check

Run with `scripts/apply-fix.sh` on `dedcf31`, LF and CRLF alike:

| Input | Rule | Result on `main` |
|---|---|---|
| Tab indents the line the fix changes | RH5103 | fixed |
| Tab indents the next statement | RH5103 | fixed |
| Tab indents an unrelated member | RH5103 | fixed |
| Tab only inside a verbatim string elsewhere | RH5103 | fixed |
| Tab only inside a comment elsewhere | RH5103 | fixed |
| Tab between two tokens of an unrelated member | RH5102 | fixed |
| Tab in front of the second line of a verbatim string argument of the reported call | RH5102 | no fix offered |

The goal does not hold yet: outcomes 1 and 2 of the issue (no fix) and part of outcome 3 (fix offered) differ from `main`.

## Maintainer answers

First batch, the questions of `01-spec-author.md`, answered "1a 2a 3a 4a":

1. **1A** — while a file holds a tab that RH5601 reports, no code fix is offered in it, except RH5601's own; the exception list is complete.
2. **2A** — a tab counts wherever RH5601 would report it if it were on, also where RH5601 is turned off.
3. **3A** — a fix is offered for a tab in front of a later line of a verbatim or a raw string, for every fix that withholds itself for such a tab today, with the outputs the question shows.
4. **4A** — only a tab in the file that holds the diagnostic withholds the fix, not one in another file the fix changes; for every fix that changes more than one file.

Second batch, numbered as asked in the chat, answered "as recommended":

1. **1A** — a tab in front of a later line of a `///` comment: the fix is offered, for every fix that withholds itself for it today (`03-skeptic.md`, question 1).
2. **2A** — RH5202's outer fix for a nested tab-indented raw string stays as today, an exception to answer 3A of the first batch (`02-spec-author.md`, question 2).
3. **3A** — RH5110 and the other fixes that lay out a construct around kept code write the indentation of a tab-indented raw string there as spaces, one per tab; the value stays (`02-spec-author.md`, question 3, with `03-skeptic.md`, question 3).
4. **4B** — a fix that copies the start of a line that begins inside a comment or a string writes each copied tab as one space, for every such fix (`03-skeptic.md`, question 2).
5. **5B** — the general notes get the corrected text (`03-skeptic.md`, question 4, option B).
6. **6A** — the separate-line attribute rules count a tab in front of the enclosing brace as one column: `→*/ {` at depth four none, three spaces and a tab offered (*State* of commit "Record the skeptic's results"; run on `main`: one tab offered, three spaces and a tab none, four spaces offered, one space none).

Third batch, answered "as recommended":

1. **A** — RH8304, RH8305, and RH8307 keep a copied tab in front of a new later `///` line, as today, because RH5601 does not report it there; the list of rules is complete (`04-spec-author.md`, question 1). Answer 4B of the second batch covers a copied tab that RH5601 would report.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Architecture finding: RH5601's analyzer and its fix each combine the same two checks, and SHARED-FIX-015 would be a third user | One owner of "a tab RH5601 reports", used by the analyzer, its fix, and the condition for every fix; changed in this run | A third copy would let the statements drift apart | The reported tabs and RH5601's fix stay as they are | _pending_ |
| 2 | Spec author | Architecture finding: the existing whole-document check is asked for each document a fix changes | The tab condition is checked for the diagnostic's own document only, the casing Fix All and RH2001 included | Answer 4A | Answer 4A decides it | _pending_ |
| 3 | Spec author | The deferred entry `tab-refusal-for-kept-parts-stated-twice.md` describes two checks this change deletes | The run deletes the entry with its note, once the code is gone | `findings.md`, *Scope* | Internal | _pending_ |
| 4 | Spec author | The other internal choices of `02-spec-author.md` | Accepted as proposed | They follow the answers or state existing behavior | None changes an output beyond the change doc, which is asked in the next batch | 5d43531 |
| 5 | Skeptic | Finding 1: the layout fixes cut content columns off a raw string in a kept part when the target's line starts in column 0; on `main` with spaces, and newly reachable with tabs | Repaired in this run, before the tab check goes, with tests in both whitespace forms; the unmeasured fixes of the class are measured by the test implementer | The run newly exposes it, and it damages user code (SHARED-FIX-003) | FMT-PIPE-035, unchanged in this point, demands the output | _pending_ |
| 6 | Skeptic | Findings 3 to 5: the comment bullet of SHARED-FIX-015 on directive lines, the tab texts of `using-directives.md`, the dangling "It" of FMT-PIPE-035 | Accepted; the spec author amends them together with the answers of the second batch, in one pass | One amendment instead of two | Answer 1A decides the directive lines; the others are wording | _pending_ |
| 7 | Skeptic | Finding 6: a check per tab is quadratic in the trivia of one token | One walk that stops at the first reported tab, with a cost test | FC-046 | Internal | _pending_ |
| 8 | Skeptic | The issue's goal "deletes the tab handling in about 19 files" | Read as "no fix decides about a tab in the code"; plain skips over whitespace stay | They decide nothing; the deferred register holds their cleanup | No output depends on them | _pending_ |
| 9 | Skeptic | Architecture finding: RH7004's private copy of `GetLeadingWhitespace` | Removed in this run | The run changes both places | Its output is output question 4 of the second batch | _pending_ |
| 10 | Skeptic | A tab in front of a later line of a `/* */` comment, in disabled text, and in `/*→*/ {`, where a fix withholds itself today | Answered pattern of 3A: the fix is offered and the text stays as written; listed in the PR | The reason of 3A, the tab is the author's text, gives one output | Decided by the pattern | 7098e7f |
| 11 | Spec author | Its open output question about RH8304, RH8305, and RH8307 (a copied tab in front of a new later `///` line) was raised after the second batch | Asked in the batch before the auditor; the run goes on with `main`'s output for these fixes, and no test is written for the question's inputs until then | It blocks no test of another case | It stays open for the maintainer | _pending_ |
| 12 | Spec author | The internal choices of `04-spec-author.md` | Accepted | They record behavior the answers or existing requirements decide | None changes an output | 7098e7f |
| 13 | Test implementer | The agent was ended by the session's usage limit mid-stage, with uncommitted work in the tree | Continued instead of spawned fresh, although it is large and its cache is cold | Its uncommitted changes to 68 test files are known only to it | Internal | _none_ |
| 14 | Test implementer | The interrupted work removes 107 test methods, all about tabs | Each removal is accounted for in the handover with the test that covers it, or the test is restored | A test of behavior that stays specified is not dropped silently | Internal | _pending_ |
| 15 | Test implementer | 70 test names are deleted without a successor, of 118 removed | Accepted: 50 asserted a fix the change withholds, 20 are duplicates pinned by a named test and the one-call-site proof | `coverage-first.md`; the accounting is in `05-test-implementer.md` | Every asserted output is decided by answer 1A | bee6131 |
| 16 | Implementer | The casing Fix All now also skips a document with a hiding carrier from the start, so its diagnostic no longer blocks another that wants the same name | Replaced by decision 21 | One condition for every fix, asked of the diagnostic's own document | SHARED-FIX-012 already offers no fix there | 73b8ecd |
| 17 | Implementer | Asking the open output question while the cleaner runs, instead of after it | Asked with the cleaner's spawn | The cleaner changes form only, so no answer affects it, and the maintainer waits less | Internal | _none_ |
| 18 | Cleaner | The spec worklist and the tests of the third answer run at the same time | Two agents in parallel in the shared tree | They write separate paths, `sdd/specs` and `sdd/changes` against `tests/` | Internal | _none_ |
| 19 | Spec author | `BlankLineCodeFixUtilities` is not named as a code owner of SHARED-FIX-016 | Accepted: it owns `shared/statement-blank-lines.md`, and a type owns one spec | `sdd/README.md` | Internal | 5389934 |
| 20 | Merge | `origin/main` (2ad336e) is merged before the spec check instead of after it | Merged; the spec author resolved the `Uses` row of `pipeline.md`, a test implementer the RH5108 tests | The spec check then reads the tree the auditor reads | No expected value changed | the merge commit |
| 21 | Spec checker | Finding 2: the casing Fix All drops a withheld name from its same-new-name group, so it renames the clean counterpart. Replaces decision 16 | The code is brought back to SHARED-CASING-010: a withheld name stays a member of its group, for a reported tab and for a hiding carrier, and is itself not renamed. Routed to the test implementer and the implementer, not to the spec author | The unchanged requirement says to skip every member of the group; accepting the side effect in decision 16 was wrong | The unchanged requirement gives exactly this output | _pending_ |
| 22 | Repair 1 | A group in clean documents, one of whose names is used in a third document with a hiding carrier, now follows SHARED-CASING-010 as well | Accepted, with a test (`16-test-implementer.md`) | The carrier says nothing about a conflict of the two names | The unchanged requirement gives this output | efc4e98 |
| 23 | Repair 1 | Adjacent fix offered: a second rename that is unsafe on its own counts as a conflict and blocks a safe overload, also on `main` | Not taken in; follow-up candidate | Unrelated to tabs, needs more trial renames, read and not run | `main`'s output stays | _none_ |
| 24 | Audit 1 | Finding 1: the RH5110 fix deletes the text between a type's closing brace and its `;` when the body is laid out in full. Withhold the fix for text in that gap, or keep the text? | The text is kept and the fix stays offered, for every member of the class; repair round 2, test first. A repair that needs more than a small change comes back to the lead before it is built | RH5110-003, unchanged in this point, demands the layout that formatting gives, and formatting keeps the text; withholding would also take the fix from declarations whose body keeps its lines, where it is correct today | The unchanged requirement gives this output | _pending_ |
| 25 | Audit 1 | Hint: RH5104 and RH8401 can turn a tab in front of a later `///` line into one RH5601 reports | Left as it is | The fix writes no tab; the output is `main`'s, and RH5601's fix is the way out (`03-skeptic.md`) | No output changes | _none_ |
| 26 | Repair 2 | Replaces the second half of decision 24, after the tests showed the class to be wider (own-line text, `#if` around the `;`, two undecided columns): what becomes of the `;` when the body is laid out and text stands between the brace and it | The construct is left as written: when a code fix formats a declaration, the declaration's own `;` stays where a comment, a directive, or disabled text stands in the gap in front of it, and so does that text. The fix stays offered. Whole-document formatting does not change. The kept `;` is laid out as the requirements for a `;` that stays already say (FMT-STRUCT-031, *Another build*; FMT-INDENT-040) | The class is rare (`sdd/policy.md`, *Special cases do not grow the source*); FMT-STRUCT-031 leaves the node-level result undecided for it; removing the `;` there would need the fix to predict the layout outside its node. Withholding for every such gap would undo what the P9 pattern decided (`layout-fix-headers-keep-their-code.md`) | Leaving a construct as written for a rare class is no output question (`maintainer.md`); named in the PR | _pending_ |

## Follow-up candidates

- RH5110 and the other fixes that keep the code of a part: the later lines of a misaligned `///` comment inside a part follow the first marker, against FMT-PIPE-035 (`02-spec-author.md`) — `register`: no damage to user code, no corpus hit.
- RH7501: the fix copies a comment in front of the block's closing brace as if it were indentation, which duplicates it or gives code that does not compile (`03-skeptic.md`) — `issue`: damages user code.
- Casing Fix All: a rename that is unsafe on its own counts as a conflict and keeps a safe overload with the same new name from being renamed (`15-implementer.md`), against SHARED-CASING-010 — `register`: no damage to user code, no corpus hit named.

## State

Repair round 1 is closed. Audit 1 (`19-auditor.md`, audited 76c629a): one finding, repair round 2 (decisions 24 and 26). Tests written (`20-test-implementer.md`, 591d620); their expected values follow decision 24 and change with decision 26. Order now: spec author (`21-spec-author.md`), test implementer (`22-test-implementer.md`), implementer (`23-implementer.md`), cleaner (`24-cleaner.md`), spec checker (`25-spec-checker.md`), auditor on the repair only (`26-auditor.md`), validator (`27-validator.md`).

Repair round 2 is closed: audit 2 (`26-auditor.md`) passes on da6dff3, no new candidates. Next: validator (`27-validator.md`) and issue manager (`28-issue-manager.md`), then publish.

With the run's note: update `squad/deferred/rh5404-rh5110-trivia-between-type-brace-and-semicolon.md` (its RH5110 output); delete `squad/deferred/tab-refusal-for-kept-parts-stated-twice.md`; update the entry `argument-list-parts-and-guard-copies.md`, which quotes a deleted check.
