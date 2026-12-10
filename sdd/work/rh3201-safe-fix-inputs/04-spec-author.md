Role: spec author
Commit: 00cb6a4
Verdict: spec written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. It asked me to amend the spec diff and the change doc as decisions 4, 5, and 6 in `00-lead.md` state, and per decision 7 to set the change doc to `Status: Accepted`. I worked from `00-lead.md`, `01-spec-author.md`, `02-spec-author.md`, `03-skeptic.md`, the spec diff, and `RH3201CommentsMustContainTextCodeFixProvider.ApplyCodeFixAsync`. No rule page changes; the normal case of each rule is unchanged.

## Changed requirements

- RH3201-005 — The fix removes the comment — clarified (decision 4): another comment in front of the reported comment on its line counts as code. Fixing only the second comment of `/**/ /**/ x++;` leaves `/**/ x++;`.
- RH3201-007 — A comment directly in front of a token keeps the whitespace before it — clarified (decision 4): the same sentence. Fixing only the second comment of `/**/ /**/x++;` leaves `/**/ x++;` (today's output, reading A of the skeptic's question).
- RH3201-008 — A comment at the start of a line keeps the line's indentation — changed (decision 6). The last sentence now says that the requirement does not apply when only spaces and tabs follow the comment, and that a single-line comment is then removed with its whole line (RH3201-005). The multi-line case is no longer attributed to RH3201-005. The `Why` cites SHARED-FIX-006.
- RH3201 spec header: `Uses` is now `SHARED-FIX-003, SHARED-FIX-006` (decision 6).
- RH3001-007, RH3005-008, RH3101-005, RH3105-005 — clarified (decision 5). Each safe-side paragraph now names its concrete forms as the arguments of an argument list (for example `M(Max > G, B > 7)` becomes `M(G < Max, B > 7)`). The token-class generalizations are gone ("a token that does not end a type argument list", "a token a type argument list cannot hold"). Each paragraph says that whether code reads as a type argument list depends on the code around it, so the forms are examples of the requirement's general sentence and not a rule of their own. The code blocks are unchanged.
- Change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md`:
  - `Status: Accepted` (decision 7).
  - `Why` names SHARED-FIX-006 and describes RH3201-008 as RH3201's refinement of it (decision 6).
  - *Unchanged neighbours* adds the single fix of the second comment.
  - *Decisions* adds "A comment in front of the reported comment counts as code" (decision 4).
  - *Alternatives considered* adds reading B, rejected.

A form feed in the indentation stays undecided and unstated, as decision 6 says. RH3201-008 still says "spaces and tabs".

## Examples for the tests

- RH3201-005 and RH3201-007: the new inline single-fix statements, for `        /**/ /**/ x++;` and `        /**/ /**/x++;` with only the second comment fixed. The skeptic's cells 12, 13, and 15 cover their Fix All side.
- RH3201-008, RH3201-005, RH3201-007: the code blocks from `02-spec-author.md`, unchanged.
- RH3001-007, RH3005-008, RH3101-005, RH3105-005: the forms the paragraphs now name. Each is also in that requirement's unchanged code block, except RH3001's `M(G > A, B > !x switch { … })`, which `NegationAfterGreaterThanWithoutALessThanInFrontIsFixed` already pins. A correction to `02-spec-author.md`: `FixAllRemovesQualifiersThatTogetherStillReadAsComparisons` already pins one safe side each for RH3101-005 and RH3105-005 (`C2 > D`), as the skeptic found.

## Examples checked

- RH3001-007, RH3005-008, RH3101-005, RH3105-005: I extracted each safe-side input and output block into `/tmp/sa4/<rule>/{in,out}` and ran `scripts/compile-fixture.sh` (all compile). On the inputs, `scripts/apply-fix.sh <rule>` gave `fixed` under LF and CRLF, and the diff is the example's output line for line, which is also each pair the prose names. On the outputs it gave `no-diagnostic`.
- RH3201-005 and RH3201-007 inline single fixes: `scripts/compile-fixture.sh /tmp/sa4/rh3201` showed that `/**/ /**/ x++;`, `/**/ /**/x++;`, and the result `/**/ x++;` (8-column indentation, in a method) all compile. `apply-fix.sh` cannot fix one diagnostic of two, so I derived each single-fix result from `ApplyCodeFixAsync`. The prefix holds non-whitespace, so the `else` branch runs. For `/**/ /**/ x++;`, whitespace follows the second comment, so the removal starts behind the first comment, at the space, and ` /**/` goes. For `/**/ /**/x++;`, `IsFollowedDirectlyByCode` holds, so the removal is reset to the comment alone. Both leave `/**/ x++;`. The fixpoint `apply-fix.sh` reaches today is ` x++;` in column 1 and `x++;` in column 0, under LF and CRLF. That is the change doc's *Before*, because RH3201-008 is not built yet.
- `scripts/test.sh --project architecture`: 281 passed, 1 failed. The failure is `EveryRequirementOfAnEnforcedSpecIsCovered`, and it reports only `RH3201-008: no test covers it`. That is expected until the test implementer adds the test. The new `Uses` entry passes.

## Output questions

_None._ Decision 4 settles the skeptic's question 1 as A.

## Internal choices

- RH3201-008's last sentence names only the single-line case (RH3201-005). I did not attribute the multi-line comment alone on its lines to SHARED-FIX-007, because that requirement does not state it in words; only a test tagged with it pins it. Alternative: drop the sentence.
- Decision 4 is written once in each of RH3201-005 and RH3201-007, with an inline single-fix example and no code block. Both diagnostics of a line would have to be marked, so a code block could only show the result after both fixes. Alternative: a code block of the final result, which RH3201-008's spec already implies.

## Follow-up candidates

_None._
