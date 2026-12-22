# Run: type-orderby-joins

- Issues: thoenissen/Reihitsu#2105, thoenissen/Reihitsu#2106 (both `agent-filed`); thoenissen/Reihitsu#2097 left the run at the intake check
- Branch: `claude/dazzling-einstein-ousb57`; pull request thoenissen/Reihitsu#2402 (draft); base `6890905`
- Lane: behavior-change. Each issue asks for new formatter output (a join) and names an output question; all share the line-break phase's join mechanism.
- Roles: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates marked `issue`. Skipped: none.

## Intake check (`scripts/format.sh` on `main`, each issue's own input)

- thoenissen/Reihitsu#2097: **already holds**. Output is `global using System;` and `using static System.Math;`. Decided by FMT-BREAK-070, pinned by `HeadKeywordJoinTests.SpecExampleDirectiveHeadKeywordsAndNamesJoin`. Closed without a run.
- thoenissen/Reihitsu#2105: does not hold. `-y` stays on its own line, four columns right of `orderby`.
- thoenissen/Reihitsu#2106: does not hold. All four wraps stay (`int⏎? n`, `int⏎* p`, `List⏎<int> l`, `new List⏎<int>()`).

## Clarifications

Each issue has a comment recording "answer A" from the 1.9.0 question round. The comments carry the agent footer, so by `sdd/policy.md`, *Issue intake*, they are proposals; the maintainer confirmed them in this run.

An earlier recorded answer (`sdd/changes/2026-12/unowned-gap-joins.md`, *Decisions*, 11A) keeps `orderby n⏎, -n` as written and joins the comma behind `descending`.

## Maintainer answers

1. thoenissen/Reihitsu#2097 is closed without a run. The maintainer asked the lead to close it, which was done; it is no issue of this run any more.
2. thoenissen/Reihitsu#2105: option A. An ordering behind a comma on the next line is joined, `orderby y, -y`, as any other short list.
3. thoenissen/Reihitsu#2106: option A. A nullable `?`, a pointer `*`, and a type argument list are joined onto the token in front of them; it is one type, so the break tells the reader nothing. The list of the three gaps is complete.

Second batch (the questions of `01-spec-author.md`, each answered with the recommended option A):

4. Question 1, A: a comma that starts the next line, alone or with its ordering, is joined like the break behind it; this replaces the earlier answer 11A for `orderby n⏎, -n`.
5. Question 2, A: when an ordering itself spans several lines, the clause gets one ordering per line, under the first one, as an argument list. A break the formatter removes anyway does not count.
6. Question 3, A: a comment or directive that keeps a line break behind a comma gives the same layout, one ordering per line under the first one. A comment on one line (`orderby y, /* c */ -y`) changes nothing.
7. Question 4, A: joined whatever the line's length.
8. Question 5, A: the type arguments of a generic method call are joined too.
9. Question 6, A (escalation 10): a comment or directive in front of a nullable type's `?`, a pointer type's `*`, or a type argument list's `<` is declared unsupported, in this run, with the three reason texts of the question, complete.

Third batch:

10. Question 7 (finding 1 of `13-auditor.md`), A: a fix that keeps the parts of its construct joins an `orderby` clause whose orderings each stand on one line as the fix leaves them, also when the formatter would split one of them later (a one-line lambda or anonymous method block, a nested conditional, a switch expression, an initializer, a `with`), as it does for an index list. The maintainer was told that a blank line behind the comma is lost. An ordering written over several lines keeps the break.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | `orderby y⏎, /* c */ -y` | Joined, `orderby y, /* c */ -y` | Answers 4 and 6 | answered pattern; list under the PR's Review notes | 4b6f0ca |
| 2 | Spec author | An ordering with a multi-line literal, a multi-line comment, or a nested conditional | One ordering per line | Answer 5: the ordering spans several lines | answered pattern; list in the PR | 4b6f0ca |
| 3 | Spec author | `y, /* d */ z` in a clause wrapped for another reason | Break behind the comment, `y, /* d */⏎z` | Answers 5 and 6, "as an argument list" | answered pattern; list in the PR | 4b6f0ca |
| 4 | Spec author | Internal choices of `01` and `02` (one change doc, two join requirements, own column requirement, FMT-UNSUP-024 keeps its reason) | Accepted as recommended | Each has its own reason and boundary; question 6 showed the present reasons as kept | spec ownership only | 4b6f0ca |

| 5 | Skeptic | `orderby y, /** c */ -y` against FMT-BREAK-073's "a comment on one line changes nothing" | One sentence in FMT-BREAK-073 for a documentation comment, and a test: the clause is wrapped | The documentation-comment phase already moves the comment to its own line, so the kept break wraps the clause | phase order (unchanged requirement) and answer 6 give this one output (answered pattern; list in the PR) | 26783c3 |
| 6 | Skeptic | FMT-BREAK-074 excludes documentation comments only for the type argument list | State the exclusion for the whole requirement | A `cref` can hold all three | wording; today's output is kept | 26783c3 |
| 7 | Lead | Accept the change doc | Accepted with the amendment | Skeptic: proceed for both issues | every listed change is answered | 26783c3 |
| 8 | Implementer | `orderby ( // c⏎y), -y`: column of `y` | The test is wrong; `y` stays four columns right of the line that starts with `orderby` | FMT-INDENT-034 measures from the start of the construct's line | unchanged requirement decides it | 007929e |
| 9 | Implementer | RH3202's fix and a wrapped return type | The test and the change doc are wrong; the fix keeps `int⏎? N()` as written | SHARED-BODY-003: everything in front of `=>` stays as written | unchanged requirement; the maintainer was never shown the wrong output | 007929e, 00b8846 |
| 10 | Implementer | RH5403's fix and a wrapped `orderby` in the header | The test is wrong; `-y` keeps its written column | RH5403-003, SHARED-FIX-013: the header keeps its code apart from joined breaks | unchanged requirement | 007929e, 00b8846 |
| 11 | Implementer | RH5419 test applies one fix to three diagnostics | The test uses the wrong helper | the specified example holds | test only | 007929e |
| 12 | Implementer | `LineBreakTriviaUtilities.JoinGaps`, a shared helper, rewrites in one walk | Accepted in scope | the cost bound needs it; same result, three lines | internal | c821fe7 |
| 13 | Repair 1 | Order of the spec checker's second read and the audit | Both run at once on the same commit | the repair is three sentences of text; both roles only read | process only | - |
| 14 | Audit 2 | Architecture finding, #4 of `19-auditor.md`: a one-line ordering or index that holds a line break the attribute-list rewriter would write | Refuse the class by its cause: the clause or the list keeps its line break as written, as the code does today. FMT-PIPE-035 and the change doc state it, one test pins it; no code change | a rare class (`sdd/policy.md`, *Code-fix coverage*): an attributed local function inside a one-line lambda inside a part; joining it needs a prediction of another rewriter | withholding a join for a rare class opens no output question; name it under the PR's Review notes | e2120fb, 097389a |
| 15 | Audit 2 | The structure behind #4: `SpansLinesAfterThisPass` predicts the attribute rewriter's break, `KeptParts` takes it back in a part | Not changed in this run; a cleanup for the deferred register | older than the run; refusing the class is enough | internal | note commit |
| 16 | Audit 3 | Architecture finding #6 of `24-auditor.md`: before C# 11, `LineBreakListRewriter.SpansLinesAfterThisPass` counts an attribute-list line break that a `$"..."` interpolation never gets | The judgment does not count it, for every list that asks it (`orderby` clause, argument list, index list), by a cheap check on the interpolation. No spec exception, no new type | one owner of the judgment; the unchanged FMT-BREAK-044 with FMT-BREAK-013, FMT-BREAK-014, FMT-BREAK-063 and FMT-BREAK-073 already demands these outputs; a check for the clause alone would leave the same defect in the two lists | unchanged requirements demand the output; the list part is an adjacent fix, named in the PR | ab73924 |
| 17 | Final round | A further cleaner run after two added code-fix tests (`30`) | Skipped; the test implementer formats its files and runs the Release build | two tests in existing classes, no production change; the validator builds again | process only | - |

## Follow-up candidates

- Function pointer head line breaks kept (`01-spec-author.md`): `register` (no damage, no corpus hit).
- Line break in front of a type parameter list on types and delegates (`01-spec-author.md`): `register`, a sighting in `line-break-before-type-parameter-list.md`.
- RH3103's fix writes `typeof(int /* b */?)`, which the formatter refuses after this change (`03-skeptic.md`): `register`. No damage; no hit in `src/`, `thoenissen/Scruffy` not searched.

- Formatting nested assignments in arguments, `F(a =⏎F(a =⏎…))`, takes about twice as long per level, on `main` too (`13-auditor.md`): `register`. No damage, no corpus file named.
- Correct the *Component* row of `squad/deferred/line-break-phase-batch-replacetokens-cost.md`: `JoinGaps` is fixed by this run (lead, with the note).
- Cleanup (decision 15): `register`.
- Before C# 11, a block the formatter writes inside a `$"..."` interpolation gets no space behind its `{` (`bool F() {return true; }`), on `main` too (`24-auditor.md`): `register`. No damage, no corpus file named.
- Element initializer split around a one-line `$"..."` before C# 11 (`32-auditor.md`, 1): `register`.
- RH5307's fix that changes nothing for an index list with an attributed local function (`32-auditor.md`, 2): `register`. No damage, no corpus hit.

## State

Audited: b868647, 0ab0ddb (both repaired), b7f261e (one finding, repaired), **44d49cb: pass** (`32-auditor.md`).

Open worklist, the final round after the third (decision 16): test implementer (`25`), implementer (`26`), cleaner (`27`), spec checker (`28`), audit of the repair (`29`), validator (`30`), publish. If the audit still blocks: escalation 7.

Last step: spec checker consistent (`31`), audit passed (`32`). Running: validator (`33`). Next: note, register entries, delete `sdd/work/type-orderby-joins/`, trigger commit, PR text, ready, watch CI. No candidate is marked `issue`, so no issue manager.
