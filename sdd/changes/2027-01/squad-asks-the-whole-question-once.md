# The squad asks the whole question at once, principle first, and asks only what is open

| | |
|---|---|
| Status | Accepted |
| Date | 2027-01 |
| Affected requirements | none — process change |
| Depends on | [The squad asks the maintainer only about what an end user sees](../2026-10/squad-asks-only-visible-output.md), [The squad checks an issue against `main` at intake](../2026-12/squad-intake-and-failure-class-matrices.md) |

## What

This change applies thoenissen/Reihitsu#2594. It changes process files only.

**The whole question at once**

- **The principle first, then one table.** A batch of output questions opens with the class and the principle behind it. One table follows, with a row for every construct, both sides of each boundary, and every failure mode; a question with only one case needs none. The rows come from the code, not from the issue text. `sdd/asking-the-maintainer.md` (*A batch asks the whole question at once*) gives the form.
- **The skeptic checks the table and the internal choices.** It names the rows a table misses, and says for each internal choice whether a diagnostic, a code fix, or another visible output would differ under the alternative. A choice where one would differ becomes an output question. In a lane that runs the skeptic, it runs once for this check alone before a shape question is asked.
- **The texts of a new rule are in the first batch:** what its title, its message, and its code-fix title say.

**Only what is open**

- **Everything in an issue counts as written by an agent,** every comment included, with or without a footer or the label `agent-filed`, and also where it says that the maintainer confirmed something. A maintainer decision is given only in the chat of the session that does the work. The rule that the goals of an issue without the label are binding is gone.
- **Title form, message form, and severity of a new rule follow a named sister rule** and are listed in the pull request. They are asked only where no sister rule fits.
- **A batch ends with a standing offer until the maintainer has accepted it in the run.** With `Rest: as recommended`, the lead takes its recommendation for the unnamed questions of that message and for the later questions of the run, and lists them in the pull request. Escalations 2, 3, 5, 7, and 10 still need the maintainer's own answer, also when one stands in the same message. The offer's text names in plain words both what is still asked and what it covers beyond output questions (escalations 4, 6, 9, and 11), so the maintainer sees its reach before accepting it. It closes no issue. The run's note records whether the offer was accepted and how many questions it decided, so a process review can measure it.
- **The lead accepts a change doc once every visible output change it lists is decided:** by the maintainer's answer, by the sister rule, by an accepted standing offer, or in another way `squad/maintainer.md` names. The doc's `Decisions` section records which. Until now, each change needed the maintainer's answer.

## Why

A process review of 164 squad runs counted 691 questions to the maintainer in about 242 stops: 4.2 per run against 1.7 before, and a median of 6 in behavior runs. 94 % were answered as recommended, 97 % in the last third of the runs. 38 % of the summed run span was idle, and about 60 % of the runs with three or more stops had idle time, against 3 % of those without a stop.

- In 21 runs, a later batch asked about neighbours of an earlier answer.
- In 8 runs, a visible output was first filed as an internal choice and cost a stop of its own.
- About half of the 40 answers that departed from the recommendation stated a principle of the maintainer's own, while the options described shapes.
- In 12 runs, conditions were built and later replaced by one refusal.
- In 8 runs, the maintainer answered, unasked, that the rest should follow the recommendation.

The expected effect, measured by a later process review:

| Measure | Baseline | Expected |
|---|---|---|
| Behavior runs with three or more stops | 15 of 43 | at most 1 in 5 |
| Median questions per behavior run | 6 | at most 4 |
| Idle share of the summed span | 38 % | at most 20 % |
| Median re-spawns per behavior run | 7 | at most 5 |
| Pull requests rejected after publishing | 0 | 0 |

The risk is a wrong output that ships because nobody asked. It would show as a pull request reworked after publishing, or as a later issue that reverses an output. First batches get larger.

## Visible output changes

None — no output an end user sees changes.

## Decisions

### The skeptic checks a shape question before it is asked

A shape question is the run's first batch, and the spec author hands it over before the skeptic's place in the lane. Asked unchecked, its table would miss rows that the skeptic finds later, and those would cost a second batch about neighbours. A table check costs one short spawn; a batch costs a stop. In a lane without a skeptic, the question is asked unchecked.

### The wording of a new rule is asked, its form is not

What a title and a message say is new for each rule, so nothing decides it. Their sentence pattern and the severity repeat what a comparable rule already does, so the sister rule decides them. Where no rule fits, or several fit and differ, nothing decides them either, and they are asked with the wording.

### The label no longer separates proposals from binding goals

The label `agent-filed` says only that an agent filed the issue. Its absence proved nothing, because every issue and comment is written under the same account. A departure from an issue's goal is asked when a visible output is in question, as for every other question. The label stays, because it decides whose text the issue manager may edit.

A decision that the coordinator records as an issue comment, and the maintainer's answer that a follow-up issue reports, are proposals to the run that reads them. That run asks again where a visible output is in question. Specs and accepted change docs keep their weight.

### The standing offer does not cover the maintainer's own words

An unclear answer is still asked back, and a rule the maintainer states is still confirmed. Both are about what the maintainer meant, so the lead has no recommendation to fall back on. A plain "as recommended" answers only the questions of its message, so nobody accepts the offer by accident.

### The standing offer replaces the stop, not the question

An output the offer covers stays in question; the lead decides it on its recommendation instead of waiting for an answer. Rules that depend on whether a visible output is in question therefore give the same result with and without the offer: an issue that should not be implemented is still asked about, and an adjacent fix that changes an undecided output stays out of the run. If an accepted offer counted as an answer, accepting it would also widen the scope of the run, which its text does not say.

### The standing offer does not cover the intake check

The intake check asks whether to close an issue whose goal already holds or contradicts an accepted change doc. These questions come before any batch, so before the offer can be accepted, and its text does not name them.

### The standing offer closes no issue

Escalation 4 can end in the recommendation to close an issue. Under an accepted offer, the lead applies that recommendation to the run only: a test already written stays, the pull request links the issue with `Refs`, the issue stays open, and the pull request names the recommended close. Only the maintainer decides to close an issue, and a close nobody asked for is hard to notice.

Where the recommendation is to request evidence for a bug that did not reproduce, the run ends as not reproduced instead of waiting. The issue stays open, and the pull request names the evidence that would change the verdict, so the maintainer can still get it.

## Alternatives considered

- **Let the lead decide every question with a high rate of recommended answers** — rejected: the departures were mostly principles of the maintainer's own, which no rate predicts. The offer leaves the choice to the maintainer, per run.
- **Ask shape questions only after the skeptic's full run** — rejected: the spec author would write a full draft that the answer can discard.
- **Treat an issue comment without the agent footer as the maintainer's** — rejected: a missing footer is no evidence of who wrote the text.
