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
| 2 | spec author (shape question) | New FMT-UNSUP requirement or a row of FMT-UNSUP-017's table? | Row of FMT-UNSUP-017, as the spec author leans, unless the full draft shows a reason against it. | FMT-UNSUP-017 is the table of gaps the line-break phase joins; FMT-BREAK-056 is such a join. | Spec structure is internal. | (spec diff) |

## Follow-up candidates
- A bare line break between a member's name and its type parameter list is not joined (`T N⏎<T>(T a)`) — core formatter work (03-skeptic.md).
- Off-position `/** */` comments produce blank lines (`int P3 /** d3 */ { get; set; }` → `int P3⏎⏎/** d3 */ {…}`) — open question for the documentation-comment phase (03-skeptic.md).

- Declare a comment between a member's name and its `(` unsupported in a change of its own — pending batch 2 question 3 (02-spec-author.md).

## Audited SHA

(none yet)

## Worklist / next step

- Spec author handed over `shape question` (01-spec-author.md, commit 5f9acaa).
- Batch 1 answered (1A, 2A, 3B, 4B).
- Decision 3: spec author agent was large (context growth ~97k, cache cold) → fresh spec author for the full draft.
- Spec author full draft done (02-spec-author.md, 18cab49): change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md` (Draft); 3 output questions + 4 reason texts for batch 2.
- Skeptic done (03-skeptic.md, 5584d82): verdict output question; 3 spec defects (decisions 4, 5); 2 follow-up candidates.
- Batch 2 asked 2026-12-12: maintainer Q1 = 02 Q1; Q2 = 02 Q2; Q3 = 03 Q1 (explicit interface name); Q4 = 02 Q3 (escalation 10, name-to-`(`); Q5 = the four reason texts + `#region` reason change. Answers pending.
- After answers: fresh spec author with answers + skeptic defects 1–3 + stale `JoinedGap`/`JoinedGapUtilities` comments are code → implementer later; set Status Accepted; then test implementer.
- Earlier: skeptic (fresh) on 02; then batch 2 (spec author's questions + reason texts + skeptic's); then spec author status/amendment; then test implementer.
- Earlier: then continue the spec author (agent af00d9779b9b53a92 if warm, else fresh) with the quoted answers for the full draft, then the skeptic.
