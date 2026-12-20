Role: implementer
Commit: 78ac648
Verdict: tests pass

The tooling lane has no tests for these Markdown process files; "tests pass" means the change is complete and the lane check confirms it. The prompt carried no intended fix or suspected cause.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/maintainer.md` | *Rare shapes are the lead's* replaced by *Ask unless an example decides it* (the one statement of the rule): the lead asks every output question that is not resolved and never resolves one on its own judgment — a missing corpus hit, a rare shape, or a role's recommendation decides nothing; unless a recorded maintainer answer decides that very case, it always asks about a kept output that contradicts an unchanged requirement's main statement, a case an issue names as an output question, and a decision that covers a whole class. The *resolved* paragraph now lists only example-based routes (an unchanged requirement's example or a statement that gives exactly one output, a recorded maintainer answer, an answered pattern) and drops the rare-shape route. The rare-shape exemption is removed from the *in question* paragraph and from the *Decisions taken* list | #2346 goal 1 |
| `squad/lead.md` | Section 5: no more "take out every rare-shape question and decide it"; take out only resolved questions, ask every other one, pointing to the rule. Section 8, step 6: rare-shape decisions dropped from `Review notes`. Section 3: an issue that names an output question or asks to remove something a user sees is claimed as behavior change at the start; if the run then ends without a change doc, the lead narrows the claim to the lane the lane check names and records it | #2346 goals 1, 2 |
| `sdd/policy.md` | *Special cases do not grow the source*: declaring is the recommended option for a rare shape whose support needs special cases, also for a single construct, and for any shape that forces guards into several phases or keeps coming back; the question is still asked every time. The old "for a single construct, withholding or leaving as written is usually enough" is removed. *Follow-up filter*: the facts are stated for candidates only, no longer for output questions | #2346 goals 3, 1 |
| `squad/README.md`, `squad/roles/spec-author.md`, `squad/roles/skeptic.md`, `AGENTS.md` | Pointers updated: an output question within the run no longer carries the follow-up filter's facts (they only fed the rare-shape decision), and `AGENTS.md` no longer sends a writer of an output question to *Follow-up filter*. An out-of-run question still carries them, as a follow-up candidate | #2346 goal 1 (filter decides only issue vs. register) |

Interpretation for the lead to check: the maintainer's rule says "an unchanged requirement's example". I kept the existing "A bug fix that brings the code back to an unchanged requirement puts nothing in question" by reading "demands" as "an example of the requirement shows it, or its statement gives exactly that one output for the case". If that is read as too wide, the narrower form is "an example of the requirement shows it" alone, which would turn bug fixes where no example covers the exact input into output questions.

Goal 2 caveat (evidence): a `behavior-change` claim fails the lane check without a change doc (`scripts/README.md`, the lane check, rule after the table). An issue that names an output question can end with the answer "keep today's output", leaving no change doc. That is why the new sentence in `squad/lead.md` section 3 includes the narrowing; the precedent is `lanes.md` ("a bug that does not reproduce ends in the bug-fix lane").

## Policy owners
`rg -n -i "rare shape|rare-shape|Rare shapes|corpus|no corpus hit|recommend|follow-up filter" squad sdd .claude AGENTS.md CLAUDE.md` excluding `squad/notes/`, `squad/deferred/`, `sdd/work/`, `sdd/changes/`, `sdd/specs/`. Places that stated or pointed to the rare-shape rule: `squad/maintainer.md` (lines of *in question*, the rule, *resolved*, *Decisions taken*), `squad/lead.md` (section 5, section 8 step 6), `sdd/policy.md` (*Follow-up filter*). All are changed. Places that pointed to the filter's facts for output questions: `squad/README.md`, `squad/roles/spec-author.md`, `squad/roles/skeptic.md`, `AGENTS.md`; all changed. The escalation-10 recommendation has one statement, `sdd/policy.md`; `squad/roles/skeptic.md` step 7, `squad/roles/auditor.md` check 11, `squad/findings.md`, and `squad/lead.md` point to it and needed no change. The lane-claim rule stays only in `squad/lead.md` section 3; `squad/lanes.md` and `squad/several-issues.md` point there. After the change, `rg -i "rare shapes|rare-shape|about a rare shape|decides itself for a rare"` finds nothing in the process files.

## Production diff size
_N/A — no file under `src` changed._

## Deleted special cases
_N/A._

## Tests run
`scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. No build or test ran: the diff changes only Markdown process files; no C# or build file changed, so the cleaner can be skipped.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
