# Lead — unsup-type-name-trivia

- Issue: thoenissen/Reihitsu#2122 — "FMT-UNSUP: a comment between a declaration's type and its name is an unsupported shape". Labels: enhancement, formatter, cli, **agent-filed** (goals are proposals). Milestone 1.8.0.
- Branch: `claude/fervent-planck-7urr8j` (session-designated). Draft PR: #2278.
- Slug: `unsup-type-name-trivia`.
- Lane: **behavior change** — the issue requests a new FMT-UNSUP declaration: the precheck refuses and reports a new shape, which is a visible output change (formatter, CLI, code fixes withheld) and needs a change doc. Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if follow-up candidates exist. None skipped.

## Intake check

Input of the issue (comment between `int` and `Q`, accessor list over several lines, initializer on the next line) run through `scripts/format.sh` on `main` (dc12bb4): the file is formatted (`public int // c⏎    Q { get; set; } = 5;`), not refused. The goal does not hold yet; the run goes on.

## Maintainer's relevant clarifications (summarized)

- In the run of PR #2121 (change doc `sdd/changes/2026-12/accessor-list-wrapped-declaration.md`, section "The RH5111 fix result keeps the one-line list; the comment's position is declared unsupported separately"), the maintainer answered that a comment between a declaration's type and its name (`public int // c⏎Q`) is not supported at that position, and chose to declare that shape unsupported in a separate change. This issue is that change: escalation 10 for the core shape is answered (declare it). That answer names a comment; whether a directive or disabled text at the same position is covered, and the neighbours the issue lists (a comment inside the type, a comment between `this` and `[`), are not decided by it.
- Triage comment on #2122 (agent footer, therefore agent text): milestone 1.8.0, own run.

## Maintainer answers

Batch 1 (shape questions, asked 2026-12-12). Maintainer numbering → handover 01 numbering: 1→1, 2→3, 3→4, 4→5 (handover question 2 decided by pattern, decision 1). Answers (maintainer, 2026-12-12, summarized from German): **1A, 2A, 3B, 4B** — declare all of them unsupported in this change.
  - 1A: a directive or disabled text between a declaration's type and its name is refused too (with comments).
  - 2A: every declaration kind of the complete list (property, indexer, event with accessors, method, local function, delegate, operator, variable declaration, `foreach` variable, `catch` variable, `out`/deconstruction declaration, type or `var` pattern with a name, typed `from`/`join` variable). Reason given: these comments keep the source from being formatted properly; they are places for comments that are not wanted.
  - 3B: a comment inside a declaration's type (`List<int // c⏎>`, `(int, // c⏎int)`) and a comment between an indexer's `this` and its `[` are declared unsupported in this change.
  - 4B: a comment (directive, disabled text) behind a declaration-head keyword (`delegate`, `event`, `implicit`, `explicit`, `operator`, `checked`; the FMT-BREAK-057 gap) is declared unsupported in this change.
  - Maintainer's stated reason for all: these are all places for comments that are not wanted / not supported positions.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | spec author (shape question) | Handover 01 question 2: a comment between the type and the name on one line (`public int /* c */ P { get; set; }`) — refuse or keep? | Refuse; not asked. | Answered pattern: the maintainer's answer recorded in `accessor-list-wrapped-declaration.md` says a comment between a declaration's type and its name is not supported *at that position*, with no line condition; the reason gives one output for the same position on one line. Listed in the PR's Review notes as a pattern-decided case. | Decided by the recorded maintainer answer (answered pattern). | (spec diff) |
| 3 | spec author (after batch 1) | Continue or fresh spec author? | Fresh. | usage.sh: context growth 96.7k with a cold cache, above the ~50k cold threshold. | Process choice. | – |
| 4 | skeptic | Skeptic spec defects 2 (FMT-UNSUP-024 meeting list misses function-pointer parameter modifier) and 3 (FMT-UNSUP-017 precedence paragraph names only field/event field/local) | Route to spec author: name the missing meetings or state the lists are examples. | General precedence sentences already decide the outputs. | Output decided by unchanged general precedence rule. | (amendment) |
| 5 | skeptic | Skeptic spec defect 1: FMT-UNSUP-024 vs FMT-UNSUP-023 for `#region` | Unchanged FMT-UNSUP-023 ("listed after every other") decides: the new place's reason wins; FMT-UNSUP-024's precedence sentence excepts FMT-UNSUP-023. The resulting message change for already-refused files is listed in the change doc and asked with the message texts in batch 2 (Q5). | Unchanged requirement decides the precedence. | Message text asked in batch 2. | (amendment) |
| 6 | after batch 2 | Re-run the skeptic after the amendment? | Yes, a fresh skeptic on the amendment only. | Answers 2B, 3B, 4B add declared places (name-to-`(` covers many owners) the skeptic has not challenged; lead.md accepts the change doc only once the skeptic has run and any amendment it caused is written. | Process choice. | – |
| 7 | spec author amendment (04) | 4B owners not shown (finalizer, conversion operator, class/struct/interface primary constructors, union, extension block, anonymous method) | Declared (answered pattern). | Answer 4B's reason: such code should not exist and rules report it — the place "in front of the ( of a parameter list" is the same for every owner; one output. List in PR Review notes. | Answered pattern of 4B. | 9bb4eb8 |
| 8 | spec author amendment (04) | 2B: every parameter list's parameter types; a lambda's parameters and return type wherever the lambda stands; 3B explicit interface name takes FMT-UNSUP-024's reason | Accepted as drafted (answered pattern; reason text covered by 5A). | Answer 2B's reason: those places cannot be formatted sensibly — same place in every parameter list. | Answered patterns of 2B/3B/5A. | 9bb4eb8 |
| 9 | spec author amendment (04) | **Withdrawn after 05-skeptic** (its premise was measured false: the line break behind a lambda's attribute list is written with or without the comment; RH5033 reports four identical layouts). Asked as batch 3 instead. Open question: a comment between a lambda's attribute list and its `(` (`[A] /* c */ (int x) => x`) | Declared (option B), not asked. | Answer 4B covers a comment in front of the `(` of a parameter list with the reason that rules report it; RH5035 reports this one; one output. List in PR Review notes. | Answered pattern of 4B. | 9bb4eb8 |
| 10 | implementer | New `JoinedGapUtilities.GetDeclaredType` (public member of an internal static class) shared by the join and FMT-UNSUP-024 | Accept. | One owner for which declaration owns which type (FC-015) instead of a copy; component already changed by the run; no new type. | Internal API. | d2a03c7 |
| 11 | repair round 1 | Run the cleaner after a change-doc-only repair? | No. | The repair changes only Markdown; nothing to format or build. | Process choice. | – |
| 12 | section 6 merge | Run the cleaner after the merge? | No. | Conflicts were Markdown only (resolved by spec author 13); C# merged cleanly; Release build green, 0 warnings. | Process choice. | d2ae17b |
| 13 | auditor 14 | Pre-existing hint: `ListElementInteriorJoinRewriter` remarks and `IsOwnedGap` comment omit FMT-BREAK-057 from ContinuationJoinRewriter's joins | Adjacent fix: cleaner corrects the comments (text-only, proven). | Comment in a file the run changes; a few words. | Comment only. | (cleaner 16) |
| 2 | spec author (shape question) | New FMT-UNSUP requirement or a row of FMT-UNSUP-017's table? | Row of FMT-UNSUP-017, as the spec author leans, unless the full draft shows a reason against it. | FMT-UNSUP-017 is the table of gaps the line-break phase joins; FMT-BREAK-056 is such a join. | Spec structure is internal. | (spec diff) |

## Follow-up candidates
- The precheck (`FindUnsupportedSyntax`) is already quadratic in lambda nesting on `main` (400 nested lambdas × 100 statements ≈ 12.6 s) (07-test-implementer.md).
- A bare line break between a member's name and its type parameter list is not joined (`T N⏎<T>(T a)`) — core formatter work (03-skeptic.md).
- Off-position `/** */` comments produce blank lines (`int P3 /** d3 */ { get; set; }` → `int P3⏎⏎/** d3 */ {…}`) — open question for the documentation-comment phase (03-skeptic.md).

- ~~Declare a comment between a member's name and its `(`~~ — dropped: maintainer answered Q4B, declared in this run.

## Audited SHA

930cb25 (auditor 14, pass with a documentation finding).

## Worklist / next step

- Spec author handed over `shape question` (01-spec-author.md, commit 5f9acaa).
- Batch 1 answered (1A, 2A, 3B, 4B).
- Decision 3: spec author agent was large (context growth ~97k, cache cold) → fresh spec author for the full draft.
- Spec author full draft done (02-spec-author.md, 18cab49): change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md` (Draft); 3 output questions + 4 reason texts for batch 2.
- Skeptic done (03-skeptic.md, 5584d82): verdict output question; 3 spec defects (decisions 4, 5); 2 follow-up candidates.
- Batch 2 asked 2026-12-12: maintainer Q1 = 02 Q1; Q2 = 02 Q2; Q3 = 03 Q1 (explicit interface name); Q4 = 02 Q3 (escalation 10, name-to-`(`); Q5 = the four reason texts + `#region` reason change. Answers pending → **answered 2026-12-12: 1A, 2B, 3B, 4B, 5A** (summarized from German; the maintainer wrote "Nummer 8" for the texts question, read as question 5 since it was followed by "the texts fit as they are; I rely on you completely").
  - Q1A: directives and disabled text inside a declaration's type and between an indexer's `this` and `[` are refused too.
  - Q2B: parameter types, lambda return types, and conversion-operator types count as "inside a declaration's type" too. Reason: those places cannot be formatted sensibly. Types inside expressions (`new`, cast, `typeof`) were stated as formatted either way.
  - Q3B: a comment inside a member's explicit interface name is declared too.
  - Q4B: a comment (directive, disabled text) between a member's name and its `(` — in front of the `(` of a parameter list — is declared in this change. Reason: such code should not exist; rules report it.
  - Q5A: the reason texts as proposed, including Q4B's `a comment or directive in front of the ( of a parameter list`, and the `#region` reason change.
- Spec author amendment done (04-spec-author.md, 9bb4eb8), Status still Draft; open question decided by pattern (decision 9).
- Skeptic 2 done (05-skeptic.md, a5e59c7): output question (lambda attribute-list gap, A/B/C) + 4 wording defects for the spec author; extra flipping tests listed for the test implementer.
- Batch 3 asked 2026-12-12: Q1 = 05 Q1. **Answered: A ("as recommended")** — a comment behind a lambda's attribute list is not declared; formatted as today, all four layouts alike.
- Spec author 06 done (2a7a6b2): batch-3 A carried out, defects repaired, change doc Accepted (lead accepts).
- Test implementer done (07, ceb5bdc): tests written; failures as expected.
- Open worklist for the spec author (with the spec checker's findings): change doc section 8 says RH5109 newly loses its fix for a comment inside a parameter's type; on main RH5109 already withholds it (07 *For the lead*).
- Implementer done (08, d2a03c7 + 4f5752d): all suites pass in Debug.
- Cleaner done (09, aadf1e3): clean.
- Spec checker done (10, 31e3701): 1 finding (RH5109 sentence, change doc section 8) → repair round 1 (spec author 11). Cleaner skipped for the repair: Markdown only (decision 11).
- Spec author 11 done (29f6458): section 8 corrected (RH5107 and RH5109 already withhold).
- Spec checker 12 (09eb729): consistent.
- Merged origin/main (851157a) as d2ae17b; conflicts resolved by spec author 13 (9364164). Release build green.
- Auditor 14 (b3e5440): pass, one doc finding (formatter-architecture.md PrecheckPhase row).
- Spec author 15 (202393f) and cleaner 16 (e13f1ea) done; text-only proof vs 930cb25 PASS — no second audit.
- Validator 17 (5dab16a): PASS on 2508950.
- Next: publish (issue manager 18 for 3 follow-up candidates, note, delete sdd/work, trigger)., with the RH5109 item routed to the spec author together with the spec checker's findings.
- Earlier: fresh spec author: batch-3 answer + 05 wording defects 1–4 + Status Accepted; then test implementer.
- Earlier: fresh skeptic on the amendment (05); then status-only spec author follow-up (Accepted); then test implementer.
- Earlier: fresh spec author (amendment with batch 2 answers + skeptic defects 1–3, Status Accepted), then fresh skeptic? No — the skeptic already ran; the amendment widens the declared places, so a fresh skeptic re-runs on the amendment (decision 6). Then test implementer.
- Earlier plan: fresh spec author with answers + skeptic defects 1–3 + stale `JoinedGap`/`JoinedGapUtilities` comments are code → implementer later; set Status Accepted; then test implementer.
- Earlier: skeptic (fresh) on 02; then batch 2 (spec author's questions + reason texts + skeptic's); then spec author status/amendment; then test implementer.
- Earlier: then continue the spec author (agent af00d9779b9b53a92 if warm, else fresh) with the quoted answers for the full draft, then the skeptic.
