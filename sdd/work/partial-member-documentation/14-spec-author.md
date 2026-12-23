Role: spec author
Commit: 12a7a8a1 (the change doc is in the commit that adds this file)
Verdict: change doc written

Repair round 1, answer of batch 2 (RH8203, option A). Text only; no output shown in the change doc changed.

## Changed requirements

_None._ Changed in the change doc:

- `Decisions`: the RH8203 sentences left the separator decision and are now a decision of their own, stated as the maintainer's answer ("question 3, option A"; the change doc numbers the questions through). The separator decision keeps the pattern of questions 1 and 2, for the rules that require an element only.
- `Decisions`: "both answers" now reads "the answers to questions 1 and 2" in two places, since there are three answers.
- `Alternatives considered`: the rejected RH8203 alternative is now option B as asked, every report stays, instead of only the report in front of a separator.

## Examples for the tests

Unchanged: the three RH8203 sections of the change doc.

## Examples checked

None run: no example changed. `12-spec-author.md` holds the checks.

Comparison with the answer: no difference found. The answer names two new reports (`Three`, `Four`) and three that go (`One`, `Two`, `Five`). The change doc shows both kinds: new on `Run` and `Stop` of its third RH8203 section; gone in front of a separator, included and written directly, and on malformed XML (`Close`). The comparison is by the kind and direction of the reports only: `00-lead.md` does not record the input of `One` to `Five`, so I could not match them member by member. The lead, who holds the question, can.

## Output questions

_None._

## Internal choices

- A decision of its own for RH8203; alternative: name the answer inside the separator decision, which would mix an answer with a pattern of other answers.

## Follow-up candidates

_None._
