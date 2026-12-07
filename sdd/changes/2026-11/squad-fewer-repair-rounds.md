# The squad enumerates classes with shared matrices, asks shape questions before the full spec draft, and checks every spec example

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | none — process change |
| Depends on | [The squad refuses by cause, checks its own text, and drops the strict documentation proof](squad-refuses-by-cause-and-checks-its-text.md) |

## What

Three rules that aim to spawn fewer roles a second time in a run (thoenissen/Reihitsu#2008).

- **Matrices for every change.** `squad/failure-classes.md` gains *Matrices for every change*: six matrices, each built from existing failure classes. Each names the change it applies to, the components involved, and its axes:
  - *Both sides of a removed token*: the four trivia sides of a token a fix or phase removes or replaces, every trivia member, on the token's line and on a line of its own;
  - *Trivia in a gap*: none, a `/* */` comment, a `/** */` comment, a directive (an `#if` group, which also holds disabled text, and a `#pragma`), on one line or a line of its own, and an end-of-line `//` comment on a line the change joins;
  - *Parents of the handled node*: every node kind that can hold the node a rule or fix handles, taken from the dispatch code and the Roslyn type hierarchy rather than from the issue, nested or not, on one line or several;
  - *Documentation-comment ownership*: `///` and `/** */`, at every position among attribute lists and modifiers, parsed or not, where a cell holds when the comment documents the same member afterwards or the change is refused;
  - *Tokens that touch once elastic trivia is removed*: word pairs, a word next to a numeric literal, and operators that combine into another token, built by the fix on one side or on both;
  - *Picking the last element*: one, two, and three or more elements, and the picked element written twice; every fixture except the one- and two-element boundary cells has at least three elements.

  When a matrix's condition holds, the skeptic lists every cell under `Breaking inputs` (question 5), the test implementer covers every cell no existing test pins, also cells the skeptic did not list, and the auditor checks every cell. The catalog states no trigger of its own for a class that comes back in the same run: `squad/findings.md`, *Refuse the class first* and *A repeated class*, decides it.
- **Shape questions before the full spec draft.** The spec author gains *Before the full draft*. It first looks for the questions that decide the spec's shape: does the requirement cover a sibling construct or token kind, and is the behavior a principle or one case? When such a question is an output question, the spec author hands over only that question, with the new verdict `shape question`. The lead asks it at once as the run's first batch, together with its neighbours (`squad/lead.md`, section 5, and the verdict table; `squad/maintainer.md`, batching and escalation 1 "at the batching points"). The spec author then writes the full draft once, on the answer. A shape question that changes no visible output is an internal choice the spec author recommends and drafts on. The skeptic writes such a question first under `Output questions`, marked `shape`. The lead asks a question marked this way with its neighbours in the next batch.
- **Every spec example is checked before handover.** Step 8 of the spec author's job says how. The spec author writes each input, and each output an example shows, as its own fixture file outside the repository. For an analyzer or code-fix example it runs `scripts/apply-fix.sh`, whose status must not be `parse-error`; for a built change, the diagnostics and the diff must match the example. For a formatter example it runs `scripts/format.sh` twice on a copy and compares the result. An example of a change not built yet must at least parse. When it was not compiled, the new handover section `Examples checked` names it *parsed only*, and the test implementer's test then compiles it.

## Why

The run notes from 2026-11-03 to 2026-11-28 show where repeat spawns came from. After the role tool allow-lists, spawns after the first of the same role were still about 21 % of run cost (measured in thoenissen/Reihitsu#1982), the largest share not caused by startup context. The notes name three recurring causes:

- **Partial enumeration (about 20 notes).** Each audit found the next member of an axis that the skeptic had enumerated only in part: the other side of a removed token, the next trivia kind, the next parent of a node, another position of a documentation comment, two built tokens that merge, a fixture too short to tell the middle element from the last. Each find cost a repair round with the test implementer, the implementer, the cleaner, the spec checker, and the auditor. Writing these axes down once, with their condition, lets the skeptic and the test implementer cover them in the first pass.
- **A full draft discarded by its answer (about 12 notes).** The question whether a requirement covers a sibling construct, or states a principle, reached the maintainer only after a full spec draft. The answer then rewrote the draft, and often the tests derived from it. Asking that question alone, in the first batch, means the spec is written once.
- **Examples that did not hold (about 6 notes).** Spec examples did not compile, or did not show the output they claimed. The test implementer or the auditor found them, which cost an amendment by the spec author. The earlier change this one depends on asked the spec author to run examples through the scripts. This change says how, per example, and what those scripts do not check.

The effect is measured by the share of repeat spawns per run in the usage notes.

## Visible output changes

None — no output an end user sees changes.

## Decisions

### Refuse-at-repeat keeps its one home in `findings.md`

The issue asked the catalog to hold a rule that a rare class coming back in the same run is refused at that repeat. `squad/findings.md`, *Architecture findings*, already states when a class is refused: at the first finding for a rare input class, and at a repeat of an earlier audit finding's class. A second statement in the catalog with its own trigger soon contradicted it, because it implied that a rare class may get a guard until it repeats. The catalog now only points to `findings.md`.

### Examples of unbuilt changes are checked to parse, not to compile

No repository script compiles a fixture input. `scripts/apply-fix.sh` checks that an input parses and that a fix result compiles. The step names the scripts that exist and marks an example that was only parsed. A script that compiles a fixture and prints its errors is new tooling outside this change, and is a follow-up. If that script is built, the *parsed only* marking can go.

### Only the spec author hands over before its draft

In the behavior-change lane the skeptic runs after the spec author, and this change keeps the roles' order and lanes. So the skeptic cannot raise a shape question before the full draft. It marks such a question `shape`, and the lead asks it with its neighbours in the next batch.

### Boundary cells of the picked-element matrix keep their size

"At least three elements" applies to every fixture except the one- and two-element cells. Those two cells are the boundaries the matrix exists to test, so the rule leaves them out.

## Alternatives considered

- **Change the roles' order so the skeptic runs before the spec author.** Rejected: the issue rules out changing the order or the lanes. The spec author's early handover covers the costly case.
- **Leave the matrices to the auditor.** Rejected: it keeps finding the cells one audit at a time, which is the cost this change removes.
- **A mandatory compile step for every example now.** Rejected for this change: it needs a new script, which is tracked as a follow-up.
- **Restate the refuse-at-repeat trigger in the catalog.** Rejected: two statements of one rule drift apart, and these two already disagreed.
