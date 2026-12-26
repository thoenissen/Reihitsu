Role: spec author
Commit: cc0fadb4ded3746b5012173863bd048c4cae3a0a
Verdict: spec written

Repair round 3, finding 3 of `26-auditor.md` (row 19 of `Decisions taken`). Maintainer messages copied into the prompt as background were not used.

## Changed requirements

- SHARED-USING-012 — The code fixes are withheld for a block with another line ending — added. It names the span.
- SHARED-FIX-008 — A fix keeps the document's line ending — changed: a paragraph on the fixes of RH7201 to RH7207.
- RH7201-004 to RH7207-004 — The fix organizes the whole block — changed: one sentence that names SHARED-USING-012.
- FMT-PIPE-030 — The using entry point organizes one scope's using block — changed: the input its callers pass.
- Change doc: section 6, one author decision, and the list of affected requirements.

The span: the full span of the block's directives. Where the last directive's trailing trivia does not end the line, it runs on to the end of the leading trivia of the token behind the block. `LineEndingUtilities.HoldsOtherLineBreak` decides it on that span. The extension is needed because the parser gives `/// s` behind the last directive to the next token, and the fix moves that comment.

## Examples for the tests

SHARED-USING-012, all inputs: withheld by a comment behind the block that decides the line ending, by the header, and by a documentation comment on the last directive's line; offered with one `\r\n` in a comment behind the block, and with the documentation comment on its own line. From its text, in a document of lone `\r`: `using System.Linq; using System; class C` on one line is offered, and with a `\r` between the two directives the fix is withheld. The example of section 6 of the change doc (two groups) and the one of finding 3 (FMT-USING-013) are withheld too.

## Examples checked

`scripts/apply-fix.sh` gives a fixture one line ending, so mixed inputs were run through the real RH7203 and RH7207 analyzers and fix providers with a program outside the repository.

- SHARED-USING-012, all inputs, and the lone `\r` cases: compile without errors; both rules report the marked spans; the offered examples give the shown output; the check on the named span withholds exactly the inputs the requirement names. Today the fix is still offered for them.
- The documentation comment behind the last directive: today's fix writes `using System; /// s` in `\r\n` above the block's other lines, so it would escape a check of the directives' own span.
- Change doc, section 6: compiles; `scripts/apply-fix.sh RH7203` on the same block in an `\n` file writes the "before" block (`main` itself was not run); on the mixed input, today's branch writes `\r\n` for the blank line between the groups.
- `scripts/format.sh` on the first example: the block is reordered, and every line break is `\r\n`.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed: `EveryRequirementOfAnEnforcedSpecIsCovered`, because SHARED-USING-012 has no test yet.

## Output questions

_None._

## Internal choices

- A requirement of its own instead of a sentence in SHARED-USING-009, which is about preprocessor directives and also binds the formatter; the line ending binds only the fixes and has another reason.
- The header above the first directive is in the span, although the fix does not move it: leaving it out would need the split of FMT-USING-009. A foreign line break only there withholds a fix that would have been safe.
- The leading trivia of the token behind the block counts only where the block does not end its line. Counting it always would withhold the fix for the next declaration's comment.
- The rule pages stay as they are: only a fix is withheld, in a corner case.

## Follow-up candidates

_None._
