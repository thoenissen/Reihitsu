Role: implementer
Commit: efad235
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `squad/roles/spec-author.md` | *Job* step 6 widened from "a boundary" to every requirement, refusal (withheld fix, construct left as written), and declared unsupported shape, stated by its cause from the first draft — the compiler's result, the token that owns the trivia, the node kind that holds it, the token after the formatter's joins — never as the list of shapes found so far; a list only as explanation; links `findings.md`, *Refuse by the cause, not by the cells*. | #2343, first goal |
| `squad/roles/skeptic.md` | New question 12 *Is a boundary stated as a list?*: with a spec diff or change doc, check each requirement, refusal, and declared shape for a shape list, name the shared cause and the members the list leaves out; a missed member whose visible output differs is an output question, otherwise an internal choice; answered before tests are written. Appended as 12 so no existing question number cited elsewhere (1, 5, 7, 8, 9, 11) shifts; its results go into the existing `Output questions` / `Internal choices` handover sections, so the handover template is unchanged. | #2343, second goal |

## Policy owners
`rg -n "by its cause|Refuse by the cause" squad sdd` — the rule for refusals in code has one owner, `squad/findings.md`, *Refuse by the cause, not by the cells*; `squad/lead.md` row on repeated audit findings points to it. The spec-author step links that owner instead of restating it; the skeptic question points to the spec-author step.

## Production diff size
None: `git diff --shortstat origin/main...HEAD -- src` is empty. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project architecture` — Passed: 302, Failed: 0 (checks the Markdown links, including the new `../findings.md#architecture-findings` anchor).
- `scripts/lane-check.sh tooling --head worktree` — `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

## Disputed tests or scope
None. The issue's "Expected effect" and "Risk" sections are measures for a later process review, not text for the role files; nothing was written for them.

## Architecture findings
_None._

## Follow-up candidates
_None._

## Repair
Auditor finding 1 (`03-auditor.md`, wording, low): in step 6 of `squad/roles/spec-author.md`, "by its cause" could be read as part of "declares unsupported". I re-derived the fix instead of taking the suggestion as given: the first sentence now names the rule before the list ("state each of these by its cause: every requirement, every refusal — … — and every shape the change doc declares unsupported."), and a separate sentence gives the terms the cause is named in. "Never state it" became "Never state one", because the sentence before it now names three objects. The meaning is unchanged, and no other file changed.
