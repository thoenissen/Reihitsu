Role: spec author
Commit: a7a1ded
Verdict: spec written

## Changed requirements
- RH3201-010 — A comment that keeps a directive valid withholds the fix — clarified (decision 9, finding 1 of 12-spec-checker.md). No output changes. In the second paragraph:
  - A comment that follows a directive on the directive's own line is part of the directive and does not stand between the two tokens; "behind it" is now "on a line after it". This is the structured-trivia check in `KeepsTheTokensApart`.
  - Which comments at the end of the file have a token after them. The check against the code showed that the old wording was wrong here too: in `} /**/ /** x */ #if NEVER`, with `}` the last token of the file, the fix for `/**/` is offered. This is the check for a missing neighbour token in `KeepsTheTokensApart`.
- The sentence in front of the last group of examples says "on a line after the directive" instead of "behind the directive".

The first and third paragraphs and the `Why:` agree with `KeepsDirectiveValid` and `KeepsTheTokensApart` as they stand.

## Examples for the tests
_None._ No example was added or changed.

## Examples checked
The wording was checked on fixtures outside the repository. Each compiles (`scripts/compile-fixture.sh`); `scripts/apply-fix.sh RH3201` gives the same status under LF and CRLF.
- `//` on the line of `#if NEVER`, of `#endif`, and of a `#pragma` in front of the group: `fixed`.
- Empty comment in front of the directive, and on a line after `#endif`: `no-fix-offered`.
- `} /**/ /** x */ #if NEVER`, `}` the last token of the file: `fixed`, for `/**/`. `} /** x */ #if NEVER` with a `//` on the line after `#endif`, in front of the end of the file: `no-fix-offered`.
- `scripts/test.sh --project architecture`: 368 passed, before a last rewording of the example in the end-of-file sentence, which touches no requirement ID.

## Output questions
_None._

## Internal choices
- The end-of-file case goes beyond the text of finding 1. It is in the same paragraph, and leaving it would keep a statement the code contradicts. The alternative is to leave it out as a rare input.

## Follow-up candidates
_None._
