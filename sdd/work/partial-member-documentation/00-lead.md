# Lead — partial-member-documentation

- Issue: thoenissen/Reihitsu#1711 (`agent-filed`: yes, so its goals are proposals; no comments, no maintainer clarifications)
- Branch: `claude/issue-1711-partial-member-documentation`; draft PR: thoenissen/Reihitsu#2458
- Slug: `partial-member-documentation`
- Lane: behavior-change
- Audited SHA: f48a93f99aa1e5b65ed7348fde31ed0cc7406ce7 (findings; repair round 1 of at most 3 follows)

## Lane reason

The issue proposes the bug-fix lane. RH8101-001, RH8105-001 and RH8108-001 each state that a part of a partial element (RH8105: a partial method) declared in several parts "is not covered", so no rule spec decides the output for the issue's case. A change adds specified behavior and changes diagnostics, which is a visible output in question.

Roles run: spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager only when there are candidates marked `issue`. Roles skipped: none.

## Intake check

Run on `main` (dedcf31) with `scripts/apply-fix.sh --diagnostics-only <rule> <fixtures>`, fixtures outside the repository. LF and CRLF agree everywhere.

Fixture: `public override partial int M<T>(int value)` in a `partial class C : Base`, where `Base.M<T>` is fully documented. "Summary only" is a comment with only `<summary>`; "full" also has `<typeparam>`, `<param>` and `<returns>`; "include" is an `<include>` of a file that does not exist.

| Defining part | Implementing part | RH8101 | RH8105 | RH8108 |
|---|---|---|---|---|
| inheritdoc | summary only | implementing | implementing | implementing |
| summary only | inheritdoc | none | none | none |
| inheritdoc | full | none | none | none |
| full | inheritdoc | none | none | none |
| summary only | full | none | none | none |
| full | summary only | both parts | implementing | both parts |
| include | summary only | both parts | both parts | both parts |
| summary only | include | both parts | both parts | both parts |

RH8032 and RH8033 report nothing on these fixtures. On two `extension<T>(T source)` blocks in two parts of a partial static class: one block alone with summary only is reported; both with summary only are both reported; one full and one summary only, in either order, reports nothing. SHARED-DOC-013 and the specs of both rules state that merged extension declarations are decided on the documentation they share.

Not run: properties, indexers, events, constructors, partial types, an `<include>` whose file exists, an undocumented part.

## Maintainer answers

Batch 1, before the test implementer: the maintainer chose the recommended option for both questions.

| Question | Answer |
|---|---|
| 1 — RH8101, RH8105, RH8108: whose comment a part of a partial member is judged by | A: each part is judged by its own comment. The question stated that a member that inherits nothing then needs its full description on both parts. |
| 2 — RH8020 to RH8025, RH8028, RH8029 (complete list): only one part's comment has a summary | A: each part is judged by its own comment, so a defining part without a summary of its own is reported, and one whose summary comes from an `<include>` is not. |

The neighbour tables shown with the questions belong to the answers: a part without a comment, a partial constructor, a partial type, and a member with `[GeneratedCode]` on either part stay as they are today.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Bug fix, as the issue proposes, or behavior change | Behavior change | The three rule specs leave the case uncovered | The visible outputs go to the maintainer as output questions | this commit |
| 2 | Spawning | The session does not register the agent types under `.claude/agents/`, because the repository was attached after the session started | Spawn `general-purpose` agents with the model and effort of the role's wrapper, the wrapper's instructions, and its tool list stated in the prompt | Same job and tier; only the tool allow-list is not enforced by the harness | Process only | this commit |
| 3 | Spec author | Shape question first, or the full draft at once | Keep the full draft | It exists; an answer other than the draft's rewrites SHARED-DOC-020 and its examples only | The question itself is asked before the test implementer | 99d929e |
| 4 | Spec author | One shared requirement or one paragraph per rule spec | Shared requirement SHARED-DOC-020 | One statement of the rule | Spec structure only | 99d929e |
| 5 | Skeptic | Architecture finding: which documentation a part is judged by is decided privately in RH8203 | One shared owner in the run, which RH8203 uses too | Three or more copies otherwise; analyzer-only code, so escalation 9 does not apply | RH8203's reports stay | follows |
| 6 | Skeptic | Correct the draft (`02-skeptic.md`, Premise 1 to 3, and `Internal choices`) before or after the answers | After, in one follow-up of the spec author with the answers | The answers may rewrite the same requirement; the questions already carry the corrected facts | The questions are asked with the corrections | follows |
| 7 | Skeptic | Ask question 2 (RH8020 and siblings) or keep it in the register | Ask it with question 1 | Marked `shape`, a neighbour with the same mechanism | It is asked | - |
| 8 | Spec amendment | A defining part with only `<remarks>` next to an implementing `<inheritdoc/>`: reported by the summary rules, not named in question 2 | Reported. Follows answer 2A (each part by its own comment); list it in the PR under Review notes as Before and After | The answer's reason gives exactly this one output; `Read` in question 1 shows the same pair | Answered pattern of 2A | ec71830 |
| 9 | Spec amendment | SHARED-DOC-020 names its rules by the cause or as a list; RH8017 and RH8018 get the sentence too | By the cause; clarified for both | The cause covers them | No report of the two rules changes | ec71830 |
| 10 | Spec amendment | Accept the change doc | Accepted | Skeptic ran, its corrections and both answers are in | Every listed change is covered by answers 1A and 2A | ec71830 |
| 11 | Audit 1, finding 1 | What a part of a partial member with an ordinary comment, a directive, or disabled text between two of its documentation comments is judged by | The same documentation the compiler gives a declaration in one part with the same leading trivia. For an implementing part this is `main`'s output, which stays; for a defining part it follows answer 1A or 2A. List it in the PR as Before and After | Repair round 1. A part judged by its own comment gives the result of the same declaration in one part, and that result is unchanged from `main` | Implementing part: no change against `main`. Defining part: answered pattern of 1A and 2A | follows |
| 12 | Audit 1, finding 1 | RH8203 on a part whose `<include>` of `<inheritdoc/>` stands in front of such a separator: `main` reports it, a declaration in one part is not reported | Like the declaration in one part, for both parts; narrows decision 5, whose other RH8203 reports stay. List it in the PR as Before and After | Keeping `main`'s report would need a second expansion only to keep a report on content the compiler ignores | Answered pattern of the recorded answer for RH8203 (`sdd/changes/2026-11/documentation-rules-reported-elements.md`, each part is judged on its own) | follows |
| 13 | Repair round 1, spec author | RH8203 on an `<inheritdoc/>` written directly in a later documentation comment, in front of the separator (`09-spec-author.md`): extend decision 12 to it, or leave it | Leave it as on `main`; follow-up candidate | RH8203 is not one of the issue's rules, neither the run nor the repair changes this output, and extending would rebuild how RH8203 reads later comments | The output does not change; a case outside the issue is not asked (`squad/maintainer.md`) | - |
| 14 | Repair round 1, implementer | Decision 13 again: RH8203 on an `<inheritdoc/>` written directly in a later documentation comment, in front of the separator | Replaces decision 13. RH8203 gives a part the verdict of a declaration in one part here too: not reported, on either part (option A in `09-spec-author.md`). `GetInheritdocOfPart` and its syntax branch go away. List it in the PR as Before and After | The reason of decision 13 turned out false: the repair does change this output, and `11-implementer.md` shows that keeping it needs code of its own, which adds a report `main` does not make on malformed XML. Decision 12 has the same case from an `<include>` | Answered pattern of the recorded answer for RH8203, as in decision 12 | follows |

## Follow-up candidates

| Candidate | Handover | Mark | Condition |
|---|---|---|---|
| RH8101: `<param>` of a primary-constructor parameter on another part of the partial type, not reported | 01 | register | no damage, no corpus hit |

## Open output questions

Asked in the chat, waiting for the answer (`A` or `B`). It replaces decisions 12 and 14, which are provisional until then, because `12-spec-author.md` shows that the change also adds RH8203 reports on inputs without a separator, and RH8203 is not one of the issue's rules:

- RH8203, comments of a part of a partial member that hold content the compiler ignores, more than one `<inheritdoc>`, or malformed XML. A (recommended): every part gets the verdict of a declaration in one part. B: every RH8203 report stays as on `main`.

## Open worklist — repair round 1

- Done: spec author (`09`), test implementer (`10`), implementer (`11`: findings 1 and 2).
- Decision 14: spec author (`12`), test implementer (`13`), implementer (`14`).

## Next step

Wait for the answer to the open output question. The test implementer (`13`) may still finish its stage; push it and start no further role.

- A: record it, extend the tests by the second new RH8203 section of the change doc, implementer (`14`), then cleaner, spec checker, auditor on the repair only, validator.
- B: record it, take the RH8203 sections out of the change doc, turn the RH8203 tests of `10` and `13` to `main`'s output, implementer brings RH8203 back to `main`'s reports, then the same roles.

Spawn the roles by their `subagent_type`.
