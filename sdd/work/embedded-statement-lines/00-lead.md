# Lead — embedded-statement-lines

- Issues (prompt order): thoenissen/Reihitsu#2250, thoenissen/Reihitsu#2232 — both `agent-filed`; milestone 1.9.0.
- Branch: `claude/relaxed-maxwell-rhxmva` (session-designated). Draft PR: thoenissen/Reihitsu#2383.
- Slug: `embedded-statement-lines`.
- Lane: **behavior-change** (both). Reason: both request new formatter output (line breaks / brace columns) and #2232 changes RH5204's result; each names output questions; a change doc is required.
- Batch: shared mechanism — the line placement and indentation of an embedded statement next to its owner's header (#2232's `while (b) if (a)` shape is the `if` case of #2250's rule); the maintainer asked for them to run together.
- Roles: spec author → skeptic → test implementer → implementer → cleaner → spec checker → auditor → validator; issue manager before publishing if candidates are marked `issue`. None skipped.
- Timing-log prefix: `SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/embedded-statement-lines/timing.log`

## Intake check (main a3b5b25, `scripts/format.sh`)

Input (inside a method): `while (x)x = false;`, `do x = false; while (x);`, `for (;;) x = false;`, `foreach (var c in "") x = false;`, `lock (this) x = false;`, `using (...) x = false;`, `using (...) using (...) { }`, `while (b) if (a) { ... }`, `L: if (a) { ... }`.

Observed: every embedded statement stays on its owner's line (`while (x)x = false;` keeps the empty gap); `using (...) using (...)` stays on one line with the braces one level deeper; `while (b) if (a)` stays on one line, braces at 12; `L: if (a)` braces at 8 (under `L`, not under `if`). → **The goal does not hold yet** for either issue; the run goes on.

## Maintainer clarifications (summarized, from the issue comments)

Both issue comments are maintainer decisions from the 1.9.0 question round 2 (they carry the agent footer, but they record the maintainer's answers; treated as the maintainer's answers to the issues' output questions):

- #2250 (a) answer A: an unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do` that shares its owner's line starts its own line, one level deeper than its owner; the `while` of a `do` with an unbraced body starts its own line too (`do` / `    x = false;` / `while (x);`). (b): a nested `using`/`lock`/`fixed` is indented like any embedded statement, not stacked. (c) is moot since (a) is A. `if`/`else` bodies stay as today (braced anyway); an `else if` stays on its `else` line.
- #2232 point 2: the embedded `if` of a `while` header moves onto its own line, one level deeper, braces under it (covered by #2250's answer A). Point 1 (question 2, answer A): `L: if (a)` puts the braces under the `if` keyword and the body one level deeper; RH5204 does not report these columns.

## Maintainer answers

Batch 1 (questions 1-4 as drafted in 01-spec-author.md, plus 4 = confirm the issue comments):
- Q1 (statements other than `if` behind a label): not answered; the maintainer wonders whether a label should stand on its own line, and notes that labels now also name loops (labeled `break`/`continue`, which compiles under C# 15 on the repo's SDK). Re-asked as Q5.
- Q2 (RH5204, braces of a statement that does not start its line): **A** — RH5204 accepts both columns, the depth column and the column under the statement's first token.
- Q3 (empty statement as loop body): **A** — `while (a) ;` becomes `while (a)` / `    ;` one level deeper.
- Q4: #2250's recorded answer (embedded statement on its own line, one level deeper; nested `using`/`lock`/`fixed` indented) "sounds good", but the maintainer asked to see examples — re-asked as Q6 with examples. #2232's recorded label answer (braces under `if`) is withdrawn: the maintainer leans to braces under `L:`, once the label-line question (Q5) is decided.

Batch 2:
- Q5 (statement behind a label): **C** — the label stays on the statement's line; braces, and the `while` of a `do`, stand under the label; the body is one level deeper than the label; an unbraced embedded statement moves one level deeper than the label (`W: while (a)` / `    a = false;`); `end: ;` stays. The RH5403 fix writes the same layout (braces under the label, not under the `if`). This replaces #2232 point 1 (braces under `if`); #2232's purpose is then met by point 2 and the agreement of fix and formatter. A was rejected as losing the label's connection to its statement.
- Q6 (examples of #2250's rule, incl. nested `using`/`fixed` indented, `do`/`while` split, comment behind `)` stays, `while (a)` / `    ;`): **yes** — confirms #2250's recorded answer as shown.
- New ask: the maintainer wants to check whether the formatter could add braces to all these bodies (`while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do`). Asked as Q7 (this run vs. own issue).
- Q7: **C** — this run delivers 5C and 6; braces for `while`/`for`/`foreach`/`using`/`lock`/`fixed`/`do` bodies become their own issue, where the nested-`using` neighbour and RH5405's scope are decided. The maintainer notes that the layout of 6 must work regardless, since there will be bodies that cannot be braced.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake / spec author | Do the issue comments count as maintainer clarifications despite the agent footer? | Revised after 01-spec-author: no — `sdd/policy.md`, *Issue intake*, makes a footered comment agent text. The spec author drafts on them, and the first batch asks the maintainer to confirm them (question 4) | Policy text is explicit | The confirmation is itself asked | — |

## Follow-up candidates

- F1 — Formatter braces the unbraced bodies of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, `do` (like FMT-STRUCT-001 for `if`/`else`); open there: a `using`/`lock`/`fixed` directly nested in one of the same kind (brace or keep indented), RH5405's scope, refusals for comments/directives. Source: maintainer's Q7 answer (00-lead). Filter: the maintainer asked for it → `issue`.

## Audited SHA

(none yet)

## Worklist / next step

- 01-spec-author: `shape question` (c8597b1). First batch asked: questions 1 (label statements other than `if`), 2 (RH5204 columns), 3 (empty embedded statement), 4 (confirm the recorded decisions). Answered 2A, 3A; Batch 2 answered 5C, 6 yes; Q7 answered C (F1 follow-up).
- 02-spec-author: `spec written` (f98b44f); change doc `sdd/changes/2026-12/embedded-statement-lines.md` (Draft); new FMT-BREAK-070/071, FMT-PIPE-041, RH5204-007; output question Q8 (RH5204 mixed columns). Lane check after it: confirmed behavior-change.
- Next: skeptic; then the batch before the test implementer (change doc's visible output changes not yet decided + Q8 + skeptic's questions).
- Next: route the answers to the spec author (continue a9e1737be51c28fc2 if small/warm, else fresh) for the full draft.

## Appendix — questions 5 and 6 as asked (the answers are under *Maintainer answers*)

Q1–Q4 are in `01-spec-author.md` (Q1 unanswered, superseded by Q5; Q4 superseded by Q6).

**Q5 · Formatter · a statement behind a label** — input:

```csharp
class C
{
    void M(bool a)
    {
    outer: for (int i = 0; i < 3; i++) { for (int j = 0; j < 3; j++) { if (j == 1) continue outer; } }
    L: if (a) { a = false; }
    W: while (a) a = false;
    end: ;
    }
}
```

Before (`main`): `outer: for (…)` with braces at the label column (8); `L: if (a)` braces at 8; `W: while (a) a = false;` on one line; `end: ;` as written.

Chosen option C: "the label stays on the statement's line. Braces, and the `while` of a `do`, stand under the label, and the body is one level deeper than the label. Braced statements look as they do today. An unbraced body moves one level deeper than the label":

```csharp
        outer: for (int i = 0; i < 3; i++)
        {
            ...
        }

        L: if (a)
        {
            a = false;
        }

        W: while (a)
            a = false;
        end: ;
```

Also stated with the question: "The RH5403 fix (braces for `if`) writes whichever layout you pick." Rejected: A (label on its own line, statement below at the same column), B (A, but `end: ;` stays).

**Q6 · #2250's rule, confirmed with "yes"** — the rule: an unbraced embedded statement of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, or `do` that shares its owner's line starts its own line, one level deeper; the `while` of a `do` with an unbraced body starts its own line too; nested `using`, `lock`, `fixed` are indented, not stacked; an `if`/`else` body the formatter leaves unbraced is not affected. Examples shown (input → output): `while (x)x = false;` → `while (x)` / `    x = false;`; same for `for (;;)`, `foreach`, `lock`; `do x = false; while (x);` → `do` / `    x = false;` / `while (x);`; `using (s) using (t) { }` → `using (s)` / `    using (t)` / `    {` / `    }`; same for `fixed`; `while (b) if (x) { } else if (y) { M(); }` → `while (b)` / `    if (x)` / `    {` / `    }` / `    else if (y)` / `    {` / `        M();` / `    }`; `while (a) while (b) x = false;` → three lines, each one level deeper; `while (a) ;` → `while (a)` / `    ;`; `foreach (var c in s) /* c */ x = false;` → `foreach (var c in s) /* c */` / `    x = false;`. Unchanged: braced `while`, braced `do … while`, `if`/`else if` with braces.
