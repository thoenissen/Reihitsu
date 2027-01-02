# What reaches the maintainer

The maintainer decides what an end user sees; the lead decides everything else. The visible surfaces are:

- the formatter's output;
- analyzer diagnostics — whether a diagnostic is reported, its location, message, and severity;
- code-fix results — whether a fix is offered or withheld, and what it writes;
- rule pages under `documentation/rules/`;
- CLI behavior — options, exit codes, and messages;
- the Playground page — everything it shows and how it responds: its text, controls, and layout, the formatted output, the highlighting, the error marks, and the messages.

This list is the one statement of the visible surfaces; other files point here.

Everything else is internal: spec wording, requirement IDs and spec ownership, which input facts or which component carries a decision, structure, tests, tooling, scope, lanes, change-doc text, and the text of follow-up issues. No assembly of this repository is used as a library, so its API is internal too, and a component only has to work for the inputs the repository's own callers pass (`sdd/policy.md`, [*Supported inputs*](../sdd/policy.md#supported-inputs)): an output no such caller reaches is never in question.

A visible output is **in question** when its change is not decided yet: no unchanged spec requirement demands it, and no maintainer answer covers it. A bug fix that brings the code back to an unchanged requirement puts nothing in question, and neither does withholding a fix, or leaving a construct as written, for a rare input class (`sdd/policy.md`, *Code-fix coverage*); the PR names the class under `Review notes`. In question are:

- a visible output change that a change doc lists (`sdd/README.md`, *Change docs*);
- a case within the run's issues whose real output looks wrong and that no spec decides (`sdd/README.md`, *Open questions*);
- two readings of a spec that give different output for the same input;
- a test whose asserted visible output turns out to be wrong;
- a dropped or changed goal of an issue that would change visible output;
- declaring a shape unsupported, also for a rare shape: the formatter then refuses and reports every file that holds it (`sdd/policy.md`, *Special cases do not grow the source*); it is asked as escalation 10 ([below](#escalations)).

Each of these is an **output question**, asked in the form `Output questions` in [`sdd/asking-the-maintainer.md`](../sdd/asking-the-maintainer.md#output-questions) describes. Output questions are batched: a shape question the spec author hands over before its full draft (`roles/spec-author.md`, *Before the full draft*) is asked as the run's first batch, together with its neighbours, as soon as the skeptic has checked its table ([`roles/skeptic.md`](roles/skeptic.md#when-you-run), *When you run*; in a lane without a skeptic, at once); after that, the lead asks every open one in one message at two points of the run — **before the test implementer starts**, after the spec author, the skeptic, and any amendment the skeptic caused, because tests lock outputs in; and **before the auditor**, for the questions found later. In a lane without a test implementer or an auditor — docs and wording — the one batch is asked after the spec author, before the spec checker; in the wording lane, the new texts are an output question unless a maintainer answer already covers them. A question that blocks writing a test is asked at once. Every batch asks its whole question, in the form [*A batch asks the whole question at once*](../sdd/asking-the-maintainer.md#a-batch-asks-the-whole-question-at-once) gives, and ends with the [standing offer](#the-standing-offer). For a new rule, the wording of its texts — what the title, the message, and the code-fix title say — is asked in the run's first batch, whichever of these that is. A case outside the run's issues is not asked: it becomes a follow-up candidate that carries the question in the same form, and the [follow-up filter](../sdd/policy.md#follow-up-filter) in `sdd/policy.md` decides whether it becomes an `agent-filed` issue or an entry of the [deferred register](deferred/README.md) — except declaring a shape unsupported, which is escalation 10 for any shape.

A maintainer answer of the run also covers a case it does not name — the case follows the **answered pattern** — when the reason the answer states gives exactly one output for that case. A case the reason leaves open between two outputs, a case no answer's reason reaches, and a case of an answer whose rule is not yet confirmed ([`sdd/asking-the-maintainer.md`](../sdd/asking-the-maintainer.md#output-questions), *A new rule is confirmed*) stay in question. The lead decides a covered case as the answer gives and records it where the answer it follows is recorded ([below](#escalations)), never only in the PR ([`lead.md`](lead.md), section 5).

**Ask unless an example decides it.** An output question is **resolved** only when an example clearly decides its output: an unchanged requirement demands the output — an example of the requirement shows it, or its statement gives exactly that one output for the case; a recorded maintainer answer — in a change doc's `Decisions` section or under `Maintainer answers` in `00-lead.md` — decides it; the case follows an answered pattern and is recorded as the paragraph on answered patterns states; the maintainer accepted the [standing offer](#the-standing-offer) and it covers the question; or the question is the title form, the message form, or the severity of a new rule, and the **sister rule** the change doc names decides it. A sister rule is an existing rule of the same category that reports the same kind of concern; the new rule takes the sentence pattern of its title and message and its severity, and the PR lists the three with the sister rule's ID. Where no rule fits, or several fit and differ, the forms and the severity are asked in the first batch, with the wording. The lead asks every other output question and never resolves one by its own judgment: that no corpus file holds the shape, that the shape is rare, or that the raising role recommends an option decides nothing. This holds in particular for the wording of a new rule's texts, a case whose kept output contradicts the main statement of an unchanged requirement, a case an issue of the run names as an output question, and an output question whose decision covers a whole class of inputs rather than one input; withholding a fix, or leaving a construct as written, for a rare input class is not an output question and stays as `sdd/policy.md`, *Code-fix coverage*, decides it. This paragraph is the one statement of when an output question is resolved and of the rule to ask every other one; the roles that check it and the files that apply it point here.

The auditor checks that nothing visible slipped through (*Visible output is decided*, [`roles/auditor.md`](roles/auditor.md)): every changed expected value in a test of a visible surface is decided in one of the ways the paragraph above names.

## The standing offer

Every batch of output questions ends with this offer, unless the maintainer has already accepted it in this run:

> Answer `Rest: as recommended` to have me take my recommendation for every question this message leaves unanswered and for the later questions of this run; I list those in the pull request. I still ask about damage to user code, an issue that should not be implemented, a new rule, a narrowing that changes one of your answers, and declaring a shape unsupported.

- **What it covers.** Once the maintainer answers `Rest: as recommended`, or the same in other words, the lead takes its recommendation for every question of that message the answer does not name, and, for the rest of the run, for every later output question and every later escalation except 2, 3, 5, 7, and 10, which are still asked. An answer that says only "as recommended" answers the questions of its message and accepts no offer.
- **What it does not replace.** An unclear answer is still asked back, and a rule the maintainer states is still confirmed ([`sdd/asking-the-maintainer.md`](../sdd/asking-the-maintainer.md#output-questions), *A new rule is confirmed*): both are about the maintainer's own words, for which the lead has no recommendation.
- **How it is recorded.** The acceptance goes under `Maintainer answers` in `00-lead.md`. Each later question it decides is recorded like an answer, where it takes effect ([below](#escalations)), and as a row under `Decisions taken` that names the standing offer; the PR lists it ([`lead.md`](lead.md), section 8).

This section is the one statement of the offer; other files point here.

## Escalations

The lead stops and asks the maintainer only when the following holds and an accepted [standing offer](#the-standing-offer) does not cover it; escalations 1 and 10 wait for a batching point, as they state:

1. an output question is open ([above](#what-reaches-the-maintainer)) — at the batching points, or at once when it blocks writing a test;
2. a safety rail is hit — the run's change, or an output the run changes, drops, relocates, or alters user code (comments, directives, disabled text, literals, executable meaning), produces code that does not compile, or breaks idempotency or a fix's convergence, and the run cannot repair it within its scope; the lead never ships, defers, or accepts such a defect on its own;
3. the skeptic says an issue should not be implemented at all, and the lead cannot drop its goals without putting a visible output in question;
4. a bug does not reproduce, or the report carries no scenario concrete enough to test; or the intake check finds that an issue's requested behavior already holds and existing tests pin it, that its text goal already holds on `main`, or that its goal contradicts an accepted change doc, and the lead asks whether to close the issue ([`lead.md`](lead.md), section 3);
5. the run would need a new rule — a new diagnostic is visible output;
6. a warning can only be resolved by a suppression or a ruleset change;
7. the narrowing after the third repair round would change an output the maintainer answered, or the run still blocks after it ([`repairs.md`](repairs.md));
8. before the claim: an issue reference in the prompt is unclear, an existing claim exists, the prompt names more than eight issues, or its issues do not share a lane;
9. a structural change — a new type, a shared owner, or a restructured component that an architecture finding or a special case calls for ([`findings.md`](findings.md#architecture-findings)) — would add more than about 100 production lines or a new type, or refusing a class would withhold a fix or leave a construct unformatted for code people commonly write (`sdd/policy.md`, *Code-fix coverage*). Good design is required: a structure the work needs in order to be right is built, and this escalation confirms it before it is built, it does not avoid it. What the escalation rules out is size that only a rare input class needs (`sdd/policy.md`, *Special cases do not grow the source*). The code that implements an issue's own fix, a new type among it, is not a structural change in this sense and is not escalated. The item has the scope that `sdd/policy.md`, *Special cases do not grow the source*, states; code outside that scope is not escalated under it, also when only a rare input class needs it, and is reviewed as that section states. This item is the one statement of the rule; other files point here. The options always include refusing the class instead: withholding the fix, leaving the construct as written, or declaring the shape unsupported, which is shown in the form of an output question (`sdd/policy.md`, *Special cases do not grow the source*);
10. declaring a shape unsupported is an option (`sdd/policy.md`, *Special cases do not grow the source*) — whoever names it, and whether or not the run's issues are about the shape. It is asked with the next batch of output questions, not at once, and the run refuses the class locally and keeps working until then; one raised at or after the auditor is asked before publishing, before the issue manager runs. Like every batched question, the run waits at that point for the answer, and at once when writing a test needs it;
11. the run needs a number and the coordinator cannot be reached, or its numbers have a gap that no open run closes ([`lead.md`](lead.md#numbers-from-the-coordinator), *Numbers from the coordinator*). Name the numbers and what the run knows of other open runs. The options are, for a missing number, the next free one on `main`, waiting for the coordinator, or a number the maintainer names; for a gap, waiting for a run that fills it, or renumbering, with what has to be repeated.

The maintainer's answer to an output question is recorded where it takes effect — the change doc's `Decisions` section or the spec — and in the run's note. The answer to any other escalation is recorded in the run's note; the PR carries only the part that shapes the change.

## Decisions taken

Every other question the lead decides itself, on the recommendation of the role that raised it or its own, and never stops for it: whether a change doc is required and whether to accept it; spec wording and requirement scope; a test or a requirement that is wrong where nothing visible is in question; scope growth and adjacent fixes ([`findings.md`](findings.md#scope)); architecture findings and repeated classes ([`findings.md`](findings.md#architecture-findings)), escalation 10 excepted; a failure that also exists on `main`; widening the lane; merging `main` after an audit; the goals of an issue where nothing visible is in question; a case an answered pattern covers ([above](#what-reaches-the-maintainer)); a question an accepted [standing offer](#the-standing-offer) covers; and every follow-up issue.

Each decision is a row of the `Decisions taken` table in `00-lead.md`, which the run's note summarizes; the PR does not carry it:

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

`Commit` names the commit that carries the decision out, so the maintainer can revert one row while reviewing. A row the maintainer overrules in review is carried out like a repair.
