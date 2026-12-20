Role: spec author
Commit: 5ba23f4
Verdict: text written

Follow-up carrying out the maintainer's answers recorded under `Maintainer answers` in `00-lead.md` (Confirmation 1 and Confirmation 2). Lane: docs. `scripts/lane-check.sh docs --head worktree` printed `LANE CHECK: confirmed — claimed docs, diff needs docs`. The diff touches no C# file, so no text-only proof is needed.

Prompt: the prompt carried only the change the maintainer's recorded answers ask for; no suspected cause or hoped-for verdict beyond them.

## Changes

- Removed the sentence "The code fix does this for you." on the 30 pages where commit 11b85ca appended it, and appended nothing in its place: RH2001, RH3005, RH4002, RH4003, RH4004, RH4005, RH4006, RH4010, RH4011, RH4101, RH4102, RH4103, RH4104, RH4105, RH4106, RH4107, RH4108, RH4109, RH4110, RH4111, RH4112, RH4113, RH4114, RH4115, RH4117, RH4120, RH4121, RH4128, RH5103, RH5401. The deletion of the withheld-fix sentences from 11b85ca stays. The pages were picked by comparing each page's count of the sentence before 11b85ca with its count now, so pages that held the sentence before the run keep it. RH4001, RH4012, RH5417 ("The code fix applies this change automatically."), RH7301, and RH8202 had nothing appended and are unchanged.
- `documentation/rules/general-notes.md`, *A diagnostic without a code fix*: the paragraph is now exactly the text of Confirmation 2.

## Changed requirements

_None._

## Examples for the tests

_None._

## Examples checked

_None run._ No example changed; page footers and `### Violation` / `### Correction` sections are untouched.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None new._ The candidate from `01-spec-author.md` (rule pages that state exceptions to what is reported) stands as the lead recorded it.
