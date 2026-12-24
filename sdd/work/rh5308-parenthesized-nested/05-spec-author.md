Role: spec author
Commit: d966a20 (production code equal to `main` 9d4b0ff)
Verdict: change doc written

Carries out the maintainer's answer on the rule page (`00-lead.md`, *Maintainer answers*). `02-spec-author.md` and `04-spec-author.md` otherwise still stand.

## Changed requirements

_None._ Written:

- `documentation/rules/RH5308.md`: the answered sentence ends *Description*. It replaces both sentences the draft had put there, so against `main` exactly the last sentence changes.
- Change doc: change 7 shows the sentence, *Decisions* has a section for the answer, and the status is `Accepted`, on the lead's instruction.

## Examples for the tests

As in `02-spec-author.md` and `04-spec-author.md`.

## Examples checked

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation"`: 7 of 7 pass.
- `scripts/test.sh --project architecture`: 366 of 367 pass; `EveryRequirementReferenceNamesAnActiveRequirement` still fails, as in `04-spec-author.md`, until the tests that tag RH5308-007 are retagged or updated.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
