Role: spec author
Commit: ccf1bad
Verdict: spec written

Answer 3-1A is carried out; the change doc stays `Accepted`. `04-spec-author.md` stays valid except its *Output questions*, which is answered. No intended fix or hoped-for verdict was in the prompt.

## Changed requirements

- CLI-029 — An `.editorconfig` that cannot be read stops the run before any file is read — changed: an unreadable `.editorconfig` does not count as holding `root = true`, so each unreadable one above it gets its own line too; one new example

Change doc: one row in *Visible output changes* 5, one decision (batch 3, answer 3-1A), one rejected alternative.

## Examples for the tests

- CLI-029, the example with `/work/.editorconfig` and `/work/src/.editorconfig` both unreadable, in both forms: the nearer file with and without `root = true`. All other examples as listed in `04-spec-author.md`.

## Examples checked

- CLI-029, new example — not run: the behavior is not built. The line order (`/work/.editorconfig` before `/work/src/.editorconfig`) was checked with an ordinal sort. It shows no new C#.
- `scripts/test.sh --project architecture` — 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered` with 5 findings, requirements that no test covers yet. This amendment adds no requirement ID.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
