# Run token-alone-joins — lead record

- Issues (prompt order): thoenissen/Reihitsu#2103, thoenissen/Reihitsu#2104, thoenissen/Reihitsu#2108 — all three carry `agent-filed`; their goals are proposals.
- Branch: `claude/kind-planck-3e4mgj` (designated by the session). Draft PR: thoenissen/Reihitsu#2382.
- Slug: `token-alone-joins`.
- Lane: behavior change, for every issue. Each asks for a changed formatter output (a join of a line break that leaves a token alone on its line), a visible output that needs a change doc. Shared mechanism: the line-break phase's joins (`sdd/specs/formatter/line-breaks.md`). One change doc may cover all three (shared cause).
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing when candidates are marked `issue`. None skipped.

## Issues

- #2103 — `yield⏎return 1;` and `yield⏎break;`: should the two keywords be joined?
- #2104 — a range operator `..` on its own line outside an index/list (`var r = 1⏎..⏎2;`): joined on both sides, a continuation line starting with `..`, or kept.
- #2108 — the `;` of a member or directive on its own line (`using System⏎;`, `abstract void M()⏎;`, `record R(int X)⏎;`): joined onto its declaration's line. Done-when includes a comment or directive in front of the `;`.

## Intake check (scripts/format.sh on main a3b5b25, fixtures in /tmp/intake)

- #2103: goal does not hold — both second keywords stay on their own line.
- #2104: goal does not hold — `..` stays on its own line.
- #2108: goal does not hold — all three `;` stay on their own line.

## Clarifications on the issues

Each issue has a comment (maintainer's account, agent footer) recording a "maintainer decision, 1.9.0 question round": #2103 → join (option A); #2104 → join both sides, tight (`1..2`; question 6 row f makes the range operator tight everywhere); #2108 → join each `;` (option A). By `sdd/policy.md`, *Issue intake*, a comment with the agent footer is agent text, not a maintainer clarification, so these are recorded proposals; each issue's main question is asked again in the first output batch (precedent: run async-arrow-join, where the maintainer confirmed such a recorded answer). A third comment on each records the triage decision to run the three together.

## Maintainer answers

First batch (questions 1–8 of `01-spec-author.md`, asked in chat 2026-12-21), the maintainer answered every question with A, as recommended:

- 1A — `yield⏎return 1;` / `yield⏎break;` are joined to `yield return 1;` / `yield break;` (a blank line between them too).
- 2A — `goto⏎case`, `goto⏎default`, `extern⏎alias`, `global⏎using`, `using⏎static`, `using⏎X =` are all joined (complete list).
- 3A — a comment or directive between those keywords is declared unsupported in this work (refused on any line), with the reason naming the pairs.
- 4A — a range's `..` outside a list is joined tight on both sides in every wrapped position (`1..2`, `..2`, `1..`, `(1..2)`).
- 5A — the `..` of a spread element and of a slice pattern joins what follows (`..xs`, `..var rest`); the list's own layout is unchanged.
- 6A — a comment or directive next to a range's `..` is declared unsupported in this work, on any line (also `1 /* c */ ..2`).
- 7A — every row a–h is joined: using directives, extern alias, file-scoped namespace, method without a body, constructor/finalizer/operator/conversion without a body, type declared with `;`, the `;` behind a kept expression body (RH5401 and RH5419 then offer their fix there), extern local function.
- 8A — a comment in front of such a `;` is declared unsupported (also on one line, also for a delegate); a directive or conditional group in front of it stays supported, the join stops there and the `;` keeps its line below it.

Second batch (asked in chat 2026-12-21), answered 9A, 10A, 11A, 12B, 13A, 14A, 15A, all as recommended:

- 9A — the gap behind a directive's or `goto`'s head keyword is joined (`extern alias Foo;`, `using System.Text;`, `using static System.Math;`, `using unsafe P = int*;`, `goto case 2;`, `goto L;`; complete list); a comment or directive there is declared unsupported in this work.
- 10A — refusal reasons: directive keyword pairs → `a comment or directive between the keywords of extern alias, global using, using static, or using unsafe, or in front of the name of a using alias`; spread/slice → `a comment or directive behind the .. of a spread element or a slice pattern`; bodyless local function → `a comment in front of the ; of a statement`.
- 11A — a comment in front of a property initializer's `;` or a bodyless accessor's `;` is declared unsupported (reason: `a comment in front of the ; of a declaration or a directive`).
- 12B — a slice's wrapped property or parenthesized pattern joins the `..` (`.. {`, `.. (`); behind `is`/`not` the brace keeps its own line.
- 13A — an attributed accessor's `;` joined in a list written on one line: the list stays on one line (`int S { [Obsolete] get; set; }`).
- 14A — RH5113 rule page sentence shortened to "An expression-bodied property is not covered. Its semicolon terminates the expression body rather than the declaration."
- 15A — a comment in front of a kept expression body's `;` (property, indexer, accessor) is refused; RH3209, RH3210, and RH5401 no longer offer their fix on such code.

Third batch (asked in chat 2026-12-21), answered 16A, 17A, as recommended:

- 16A — reasons: `a comment or directive in front of the name of an extern alias or a using directive` (extern alias, using, global using, using static name); `a comment or directive in front of the label or the value of a goto statement` (`goto L`, `goto case 2`). A comment in front of a using alias's name keeps 10A's reason.
- 17A — a slice's wrapped parenthesized pattern joins tight: `..(`; the `{` case stays `.. {` (today's spacing).

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author | One change doc or three | One change doc for the three issues | They share one cause: a line break that leaves a token alone on its line, joined by the line-break phase (`several-issues.md`, *Change docs*) | Change-doc structure is internal | — |
| 2 | spec author | Is `else⏎if` a neighbour of question 1 | No | The `if` is a statement of its own, not a keyword of the `else` | Leaves today's output unchanged; no output of the run changes it | — |
| 3 | skeptic | Architecture finding (03-skeptic.md, #2108): which declaration `;` is a joined gap is decided in three places (`DeclarationSemicolonLineBreakRewriter`'s own visits, `AccessorListLayout.CollapseAccessorTokensToSingleLine`, `JoinedGapUtilities.GetSemicolonGap`) | Change the structure in this run: one owner of "which `;` ending a declaration or directive is a joined gap", stated once where the precheck's joined gaps are stated (`JoinedGapUtilities`), read by the line-break joins and the precheck; the spec author states the ownership in `sdd/formatter-architecture.md` and makes FMT-BREAK-009/FMT-BREAK-024 claim the one-line accessor `;` once. If it needs more than about 100 production lines or a new type, the implementer reports it (escalation 9) | The narrow fix would add the run's new declarations to a second list beside the precheck's, i.e. another statement of the rule (`findings.md`, *Architecture findings*); the drift already shows in the draft | Ownership and structure are internal; the outputs are fixed by answers 7A/8A and questions pending | — |
| 4 | skeptic | `using⏎unsafe` (missing from question 2's list) | Joined, following answer 2A's pattern | 2A's reason — each pair is one keyword of its statement or directive — gives exactly one output | Answered pattern (listed in the PR's review notes) | — |
| 5 | skeptic | `xs[i++⏎..j]`, `i!⏎..j` (a range behind a postfix operator inside an element access) | Joined, following answer 4A's pattern; the pinned test `ListElementInteriorJoinTests.RangeWrappedBehindAPostfixOperatorKeepsItsLineBreak` is updated | 4A joins a range's `..` in every wrapped position; its reason (a range reads as one operand) gives one output | Answered pattern (listed in the PR) | — |
| 6 | spec author | A bodyless accessor's `;` on its own line in an accessor list over several lines (question 7 claimed it already joined; it is not) | Joined, following answer 7A's pattern | 7A's reason — a `;` alone on a line reads as an empty statement wherever it ends a declaration — gives one output | Answered pattern (listed in the PR) | — |
| 7 | skeptic | A comment next to a range's `..` inside an element access (`xs[1 /* c */ ..2]`) | Refused, following answer 6A's pattern | 6A refuses a comment or directive next to a range's `..` on any line; an element access holds a range like any other place | Answered pattern (listed in the PR) | — |
| 8 | skeptic | Issue "Done when" names `line-breaks.md`; the requirements live in `line-breaks-joins.md` | Adjusted: the requirements go where the spec keeps the joins | Stale path in an `agent-filed` goal | File placement of a requirement is internal | — |
| 9 | skeptic | Question 5's *Why* claimed tight `..xs` is today's output also for input with a space | No new question: a join writes the minimal separator and FMT-SPACE-002 keeps an existing space; `..xs` for tight input is unchanged behavior. Name thoenissen/Reihitsu#2358 (open, proposes `.. xs`) in the PR | Spacing is decided by an unchanged requirement | An unchanged requirement decides it | — |
| 10 | test implementer | RH5408's fix is withheld on a property whose initializer `;` has a comment in front (`= new Dictionary<int, string>() /* note */;`); the change doc does not list it | Covered by answer 11A (code fixes that format the property holding such a comment are no longer offered); the spec author adds it to the change doc and RH5408-005 | 11A's statement names exactly this outcome | Answered pattern of 11A | — |
| 11 | test implementer | Spec findings: FMT-SPACE-014's example is a now-refused shape; FMT-STRUCT-015 keeps a dead clause for a comment before the getter's `;`; RH5408 missing from the change doc | Routed to a spec author (07) in parallel with the implementer (08); after 07, the test implementer updates `HorizontalSpacingRequirementTests.CommentOfTheRightTokenKeepsItsPlace` to the new example | Spec gaps belong to the spec author; they change no output the answers decided | The example's new input is a supported shape whose output an unchanged requirement decides | — |
| 12 | test implementer | `union` declared with `;` left out of the test matrix (needs C# 15 parse options the shared wrappers do not set) | Accepted | The join is decided by the declaration's `;` alike for every type kind; the other type kinds cover the class | Coverage choice is internal | — |
| 13 | implementer | 19 existing tests (08-implementer.md, *Needs your routing*) assert shapes the answers now refuse or join, among them `[..⏎..n]` → `.. ..n` and comments between two range operators | Each is decided by an answer or an unchanged requirement (3A/9A/10A/16A for directive comments, 4A/6A and the existing two-range-operator spacing for ranges, 8A/11A/15A and decision 10 for declaration `;` comments); routed to a fresh test implementer (09) with the FMT-SPACE-014 test, which updates each to what the spec states, or reports the ones the spec does not decide | Tests follow the spec; no answer is extended beyond its statement | Every changed output follows a recorded answer or an unchanged requirement; any test the spec does not decide comes back as a question | — |
| 14 | implementer | `sdd/formatter-architecture.md` precheck row still says `AccessorListLayout` joins the accessor's `;` through `GetGap`; `horizontal-spacing.md` mentions FMT-UNSUP-009 without a `Uses` row (architecture test fails) | Routed to a spec author (10) in parallel with 09 | Spec text | Spec text is internal | — |
| 15 | test implementer | Spec findings of 09: FMT-SPACE-033's example and conditions still treat `goto case` as an unjoined, comment-supported gap (now joined by 9A, refused by 16A); SHARED-USING-009's second example implies the wrong refusal reason | Spec author (11) fixes both, in parallel with the cleaner (12, Release warnings S3358 and RH2009 in `JoinedGapUtilities.cs`); then a test implementer updates `CaseKeywordSpacingTests.SpecExampleCommentInTheGapKeepsItsPlaceAndALineBreakIsKept` to the new example | Spec gaps follow answers 9A/16A; the warnings are the cleaner's | Outputs follow answers 9A and 16A | — |
| 16 | auditor | Audit 1 finding #1 (high, PR-introduced; architecture finding): a slice whose pattern is an `and`/`or` pattern with a multi-line property pattern as left operand — `LineBreakInitializerRewriter` puts the `{` on its own line and `ContinuationJoinRewriter` joins it back without reading the same predicate (FMT-PIPE-027 broken) | Change the structure in this run: one predicate decides whether a slice's pattern's opening delimiter keeps the `..` line, by the first token of the slice's pattern reached through `and`/`or` left operands (not through `not`), and both rewriters read it; the spec author states that reach in FMT-BREAK-022/FMT-BREAK-072. Output `.. {` for these cells follows answer 12B's pattern (the slice's pattern is one element with its `..`). Repair round 1 | Two rewriters deciding one brace is the architecture finding's class; the narrow fix would keep two deciders; the shape is ordinary pattern code, not a rare class | Answered pattern of 12B (listed in the PR) | — |
| 17 | auditor | Audit 1 finding #2 (medium): the join of the `;` behind a kept method expression body (FMT-BREAK-009) has no test | Repair round 1: test implementer adds tests (FMT-STRUCT-025 async unknown-task-type method, other kept bodies, a directive in front of the `;`) | Same requirement, untested | Tests only | — |
| 18 | auditor | Audit 1 findings #3, #4 (low, comments in `JoinedGapUtilities`) | Repair round 1: cleaner | Comment-only | Comment-only | — |
| 19 | implementer | `StartsSlicePattern` ignores `RootConstruct`: a formatting root that is itself a pattern inside a slice | Dropped | No caller of the repository formats a pattern node inside a slice (code fixes format members, statements, and expressions; the CLI formats documents) (`sdd/policy.md`, *Supported inputs*) | No caller reaches it | — |

## Follow-up candidates

- `case⏎1:` and `default⏎:` stay split today (02-spec-author.md). Outside the run's issues, damages no code, no corpus hit → `register` (passes no condition of the follow-up filter).
- A keyword split from its `(` or operand: `if⏎(`, `while⏎(`, `typeof⏎(`, `default⏎(`, `ref⏎x` (03-skeptic.md). No damage, no corpus hit → `register`.
- `else⏎if` keeps `if` at the `else`'s column (03-skeptic.md). No damage, no corpus hit → `register`.
- RH5113's scope against the newly joined member `;`s (03-skeptic.md). No damage, no corpus hit → `register`.
- The column-16 brace behind a slice's `..` (03-skeptic.md) — dropped: answer 12B removes the shape.

## State

- Last step: spec author 01 handed over `shape question` (questions 1–8; 3, 6, 8 hold escalation-10 options).
- First batch answered (all A). Spec author 02: change doc `sdd/changes/2026-12/token-alone-joins.md` (Draft) and spec diff, commit 2316ee0. Lane check confirmed behavior-change.
- Open for the batch before the test implementer: questions 9 (join behind a directive's / goto's head keyword), 10 (three CLI reason texts), 11 (comment in front of a property initializer's or bodyless accessor's `;`) from 02-spec-author.md; and the three cases 02 treated as covered by an answer (`using⏎unsafe` by 2A; `xs[i++⏎..j]`, `i!⏎..j` by 4A; a bodyless accessor's `;` in a multi-line accessor list by 7A) — the lead decides whether each follows an answered pattern.
- Skeptic 03 done (commit 993c20f): #2103 proceed, #2104/#2108 output questions; architecture finding decided (decision 3).
- Second batch asked in chat: questions 9, 10, 11 (02-spec-author.md), 12 = skeptic's 1 (slice brace), 13 = skeptic's 2 (attributed accessor), 14 = skeptic's 3 (RH5113 page), 15 = comment in front of a kept expression body's `;` (8A header covers it, but it reverses FMT-UNSUP-017's recorded exemption and withholds the RH3209/RH3210 fix, so asked to confirm).
- Second batch answered (all as recommended).
- Spec author 04 (commit ea8e9a6): amendment written, change doc `Status: Accepted` (the lead accepts it). Lane check confirmed.
- Third batch asked in chat: 16 (reason texts of the gaps 9A declared, 04-spec-author.md) and 17 (12B showed `.. (` for a slice's wrapped parenthesized pattern; the spec's real output is `..(`, tight by FMT-SPACE-002 — the shown answer differs, so asked).
- Spec author 06 recorded 16A/17A (334c041). Test implementer 05 (81703b0): tests written, failing as expected; lane check confirmed.
- Spec author 07 done (9e9cdc6): FMT-SPACE-014 example, FMT-STRUCT-015, SHARED-GETONLY-003, RH5408-005, change doc. Implementer 08 running.
- Implementer 08 (e3f62e1, 5782a03): production code in, decision 3 carried out (~110 added / 61 removed lines, no new type); verdict test disputed (decision 13).
- Spec author 10 (cfbde23) and test implementer 09 (9845890) done; one test left failing on purpose (decision 15).
- Spec author 11 (25830b3) and cleaner 12 (2901432, Release build clean) done.
- Test implementer 13 (286a7a9): test passes; architecture 331/331.
- Spec checker 14 (82ab893): consistent. Merged origin/main (9d2887a) cleanly; Release build green.
- Auditor 15 (388453a, audited cffd441, main 9d2887a): findings #1 high, #2 medium, #3/#4 low.
- Repair round 1 done; auditor 21 (069f851) passes. AUDITED SHA: 83da0e3 (origin/main 9d2887a merged).
- Next: validator 22 on the final tree; then lane check, issue manager (no candidates marked issue so far), note, deferred register, delete sdd/work, trigger commit, PR.
- Repair round 1 plan (of max 3): spec author 16 → test implementer 17 → implementer 18 → cleaner 19 → spec checker 20 → auditor 21 (repair only) → validator.
- Was: test implementer (05), and in parallel a spec author follow-up (06) recording 16A/17A in the change doc's Decisions.
- Was: spec author amendment (answers + decision 3 + decisions 4–8 recorded in the change doc), then accept the change doc, then test implementer.
