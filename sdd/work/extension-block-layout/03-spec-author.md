Role: spec author
Commit: ca9dca4
Verdict: change doc written

Follow-up round: records the maintainer's answer "1A 2A 3A 4A 5A 6A" to visible output changes 1–6 of `sdd/changes/2026-12/extension-block-layout.md`. Only the change doc changed; the specs and the RH5404 rule page were already written on A.

## Changed requirements

_None._ No spec text changed. Change doc `sdd/changes/2026-12/extension-block-layout.md`:

- `Status: Accepted`.
- `Decisions`: a lead paragraph recording the answer per change, and a new decision *An empty extension block keeps its braces (maintainer, change 3, answer A)*, which takes over the former "Why A" reasoning.
- Change 3: the "after, B" block and the A/B labels removed; one "after" output remains. Change 5: the sentence "under B it is `extension(long value);`" replaced by the braced result.
- `Alternatives considered`: option B of change 3 added as rejected by the maintainer's answer; option B of the issues now "rejected by the maintainer's answer to changes 1 and 5" instead of "not recommended".

Skeptic correction (02-skeptic.md, *Output questions*): my 01 handover said option B would put the extension block into FMT-STRUCT-017 "with a version gate". That was wrong: `extension(long value);` compiles at C# 14 and at the default version, so it needs no gate beyond the one the block already has. No spec or change-doc text repeated the claim. The rejected alternative in the change doc now says the semicolon form would have needed no version gate of its own. I left the 01 handover as it was written, since it is the record of that round.

## Examples for the tests

Unchanged from 01: FMT-BREAK-002, FMT-BREAK-007, FMT-BREAK-023, RH5110-001, RH5110-003, RH5404-003.

## Examples checked

No example was added or changed. The surviving "after" of change 3 and the empty-block result of change 5 are the A outputs that 01 already checked.

## Output questions

_None._

## Internal choices

- I did not edit 01-spec-author.md for the skeptic's correction. The correction is recorded here and in the change doc's rejected alternative. The alternative was to rewrite the older handover.

## Follow-up candidates

_None._
