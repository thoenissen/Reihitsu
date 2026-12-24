# Lead — partial-member-documentation

- Issue: thoenissen/Reihitsu#1711 (`agent-filed`: yes, so its goals are proposals; no comments, no maintainer clarifications)
- Branch: `claude/issue-1711-partial-member-documentation`; draft PR: thoenissen/Reihitsu#2458
- Slug: `partial-member-documentation`
- Lane: behavior-change
- Audited SHA: 6778bf267080599b4c48a0586c07aaa2fab0fefb (pass, `25-auditor.md`); the first audit was of f48a93f9; 2 repair rounds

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

Batch 2, in repair round 1: the maintainer chose the recommended option.

| Question | Answer |
|---|---|
| RH8203 on a part whose comments hold content the compiler ignores, more than one `<inheritdoc>`, or malformed XML | A: every part gets the verdict of a declaration in one part with the same comments. The table shown with the question (members `One` to `Five`) belongs to the answer; it names `Three` and `Four` as new reports and `One`, `Two`, and `Five` as reports that go. In the change doc's RH8203 sections, `One` is the first section's `Run`, `Two` the second section's `Run`, and `Three`, `Four`, and `Five` are the third section's `Run`, `Stop`, and `Close`; the outputs agree. |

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
| 15 | Repair round 1, implementer | `PartialMemberDocumentationTests` has 3099 lines of code, RH2111 allows 3000 | Split the class by subject; no test or expected value changes. The test implementer owns it, not the cleaner | A suppression is not allowed, and a split is structure of a test | Tests only | follows |
| 16 | Spec check 2, finding 2 | A defining part whose comment is malformed XML, next to an implementing part with a well-formed comment: RH8101, RH8108, and the other rules of SHARED-DOC-020 | The verdict of a declaration in one part with the same comment, so the rules report what they report there; list it in the change doc, and in the PR as Before and After | Answers 1A and 2A judge a part by its own comment and never by the other part's; the verdict of the same declaration in one part is the only one that does so, and it is unchanged from `main` | Answered pattern of 1A and 2A, for the rules those questions name | follows |
| 17 | Spec check 2, finding 1 | State the batch 2 answer for RH8203 as a requirement, or leave it in the change doc only | As a requirement, with its tests tagged | The change doc records a decision, the spec states the behavior; without it a later change could undo the answer unnoticed | The output is the maintainer's answer | follows |
| 18 | Repair round 2, spec author | A defining part whose elements are written in a form the specs leave open, such as `<param name=" value ">` or `<Param>` | The verdict of a declaration in one part, like decision 16; list it in the PR with it | Same reason as decision 16 | Answered pattern of 1A and 2A | 9379268d |
| 19 | Repair round 2, spec author | RH8203 on the implementing part of a partial constructor, whose table row the batch 2 question did not show | Changes like a part of a method; list it in the PR | The answer says "every part of a partial member gets the verdict of a declaration in one part" | Answer of batch 2 | 9379268d |

## Follow-up candidates

| Candidate | Handover | Mark | Condition |
|---|---|---|---|
| RH8101: `<param>` of a primary-constructor parameter on another part of the partial type, not reported | 01 | register | no damage, no corpus hit |
| `scripts/apply-fix.sh --diagnostics-only` reports diagnostics in generated files (`// <auto-generated/>`, `*.g.cs`), which a build does not report (SHARED-DIAG-001); `[GeneratedCode]` is honored. Seen with RH8203, LF and CRLF | 24 | issue | script; the follow-up filter does not apply |

## Open output questions

None. The answer of batch 2 replaces decisions 12 to 14: RH8203's outputs are the maintainer's, no longer an answered pattern.

## Open worklist

None.

## Next step

Validator (`26`), issue manager (`27`), then `squad/lead.md` section 8 from step 2. Spawn the roles by their `subagent_type`.
