Role: spec author
Commit: 66de5a1
Verdict: text written

Repairs auditor finding #14 (`15-auditor.md`), lead decision 16: a text cleanup of one sentence, no further audit.

## Change

`AGENTS.md:3` described the previous state: "anything that holds regardless of which agent runs belongs here." It now reads "…belongs here or in one of the files that *Reads tied to conditions* names." This names the files the run moved the rules into, so a new agent-independent rule is not pushed back into the always-loaded file. The wording follows the auditor's suggestion, with "that" added. Nothing else changed.

- `AGENTS.md` size: 11,002 characters (it was 10,967 bytes before the edit). The target in #2005 is at or below about 12k.
- `scripts/lane-check.sh tooling --head worktree`: `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.
- No C# file is changed, so no text-only proof applies.
- No requirement ID, `Uses` row, or code owner changed, so the architecture tests were not rerun.

## Changed requirements
_None._

## Examples for the tests
_None._

## Examples checked
_None._ The change has no examples.

## Output questions
_None._

## Internal choices
- Kept the auditor's wording with "that" added, and pointed to the section rather than listing the files. Listing the files would repeat the index and go stale the next time a file moves.

## Follow-up candidates
_None._
