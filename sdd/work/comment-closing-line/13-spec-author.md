Role: spec author
Commit: e4e7eab
Verdict: spec written

Decision 12 is carried out; no intended behavior changes. My session carried background messages of the user to the coordinator; I took nothing from them.

## Changed requirements

- FMT-STRUCT-012 — Comments decide whether an accessor block can go — clarified: the sentence about a documentation comment behind the removed brace and its example (`First`, `Second`) are removed. The rest of the requirement, "when both carry a comment, the block MUST be kept" included, is as before b97d1b9.
- FMT-UNSUP-005 — unchanged. It says only where the line break stands and what counts as line-break trivia; nothing in it states that such a block converts.

Change doc: section 7 keeps the documentation-comment case as a visible output change and states that only the line break is decided, that the conversion itself remains an open question also for comments on one line, and why. The *Decisions* text limits answer 2 to the line break for that case.

## Examples for the tests

_None new._ The removed spec example no longer backs a test; its `Second` input survives in shape as the example of section 7. The tests that pin the conversion are characterization (decision 12).

## Examples checked

- One-line comments, `scripts/format.sh` at HEAD: `set { _v = value; /* a */⏎} /** d */` converts to `=>`, and with `/* d */` the block is kept, as section 7 says. That `main` does the same is taken from 11, not run again.
- The example of section 7 is unchanged and was checked in 10.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed, with the spec edit in place. Afterwards only one phrase of section 7 changed, no ID.

## Output questions

_None._

## Internal choices

- FMT-UNSUP-005 stays word for word. Alternative: drop its mention of a documentation comment's line break; rejected, because it is part of the general rule on where the line break stands.

## Follow-up candidates

_None new._ The contradiction is already in `00-lead.md`.
