Role: implementer
Commit: (this commit; no production change)
Verdict: test disputed

My prompt carried no intended fix or suspected cause. It did carry a premise: that RH5404-003 and FMT-PIPE-035 (*Blank lines between parts*) require the gap behind the nested `class I` to stay as written. FMT-PIPE-035 does not cover that gap, and an unchanged test asserts the opposite treatment of the mirror-image gap. So no code change can make both tests pass. I did not commit a production change. Details are below.

## Changes
| File | What changed | Requirement |
|---|---|---|
| — | No production change committed. My attempt is described under *Disputed tests or scope*. | — |

## Policy owners
- Blank lines between parts: `rg -n "KeepBlankLinesBetweenParts" src` found one owner, `KeptParts.KeepBlankLinesBetweenParts`, which `FormattingPipeline.KeepParts` calls behind `BlankLinePhase`.
- Fallback for a part that cannot keep its code: `ReihitsuFormatter.FormatAroundPartsAsync`. It drops the failed part from `partSpans` and runs the pipeline again.

## Production diff size
No change in this round. `git diff --shortstat origin/main...HEAD -- src` is unchanged from round 10.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5404"`, with the attempt below applied: Failed 2 / Passed 432.
  - The nested-type rows now passed.
  - The new failures were `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode` (LF, CRLF).
- Whole projects on the head, Debug, as the lead asked, with no production change:
  - formatter: Passed 10498 / Failed 0
  - analyzer: Passed 16895 / Failed 4. These are `RH5404…NestedTypeSemicolonTests.FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (LF, CRLF) and the two expected RH7310 `CodeFixKeepsASingleBlankLineAndRemovesADoubledOneBetweenMembers` tests.
  - cli: Passed 509 / Failed 0 / Skipped 1

## Disputed tests or scope
**`RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.FixRemovesTheSemicolonOfALaidOutNestedTypeInFrontOfAnotherMember` (LF, CRLF) contradicts the unchanged `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode` (LF, CRLF; tags FMT-PIPE-037, RH5404-003). Neither file was touched by this run.**

Why the blank line appears:
- The nested `class I { … } ;` is a part whose later lines would start left of the target's line. FMT-PIPE-035 (*A part that cannot keep its lines*) then lays it out "as if the caller had not passed it as a part". `ReihitsuFormatter.FormatAroundPartsAsync` does exactly that: it drops the part and runs the pipeline again. That run is also why the structural phase can remove its semicolon at all.
- After the drop, the gap `}` → `int  _y;` lies between a target token and a part. *Blank lines between parts* covers only a gap "between the last token of one part and the first token of the next, with no token of the target between them". So per the letter of FMT-PIPE-035 the gap is the phases'.
- FMT-BLANK-021 (this run) now inserts a blank line between the two members.
- RH5404-003's *Why* agrees with this reading: "A member that FMT-PIPE-035 does not let keep its code is laid out as formatting lays it out, which gives the result formatting the document gives". Formatting the document gives the blank line.
- Against that, RH5404-003's sentence "No blank line is inserted between two members, and the blank lines between them stay as written" supports the test.

What I tried:
- `KeptParts` marked the tokens of every part the caller passed, kept or dropped, with a second annotation. `KeepBlankLinesBetweenParts` then kept the trivia between any two consecutive passed parts, reading each part's first and last tokens as they remain after the structural phase, so the brace stands in for the removed semicolon.
- With that, the nested-type rows pass. `FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode` then fails.
- That test's input: `class E { int _a;⏎ // c⏎ void M() {…} }`. Method `M` is the dropped part, and the test expects the blank line the phases insert between `int _a;` and the `// c` line above `M`. Its summary says: "the lines above a member … which is therefore laid out as if it were no part, are laid out with it, the blank line in front of them included".
- So one test needs the gap in front of a dropped member to be the phases', and the other needs the gap behind a dropped member to stay as written. I see no rule that separates the two without a special case for "behind a dropped part" or "a dropped nested type whose semicolon was removed", and no spec states either.

Resolution options, for the lead:
1. **Change the nested-type test's expectation.** It would expect the blank line between `}` of `I` and `int  _y;`. This follows FMT-PIPE-035 as written and RH5404-003's *Why*, and the output equals formatting the document. Optionally the spec author clarifies RH5404-003's sentence so it covers only members that keep their code.
2. **Keep the gaps around a dropped part as written.** This is my attempt, which adds about 85 production lines in `KeptParts` and `ReihitsuFormatter`. It changes the expected output of `FixLaysOutTheLinesAboveAMemberThatDoesNotKeepItsCode` (the blank line in front of `// c` would no longer be inserted), which is a visible output, and FMT-PIPE-035 (*Blank lines between parts*) and FMT-PIPE-037 (*Blank lines*) would need to say that a dropped part still counts. The patch is saved at `/tmp/rh5404-attempt.diff` for this session only and is not committed.

## Architecture findings
_None._

## Follow-up candidates
_None._
