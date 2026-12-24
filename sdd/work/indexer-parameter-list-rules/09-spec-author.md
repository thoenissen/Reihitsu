Role: spec author
Commit: 0670550
Verdict: change doc written

Repair round 1: finding 1 of `08-spec-checker.md`, and the merge of `main` (1ff316b). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the finding itself.

- **Finding 1:** *Decisions*, "All five rules check the list", now records that the same answer (1A) decides the fixes' layout: the formatter's, one line for an indexer's list.
- **Merge:** 38de949. The one conflict was the `Uses` row of `sdd/specs/formatter/line-breaks-lists-expressions.md`; it now holds the references of both sides (SHARED-COMMENT-006 from `main`, SHARED-JOIN-004 from this run). Nothing else conflicted.
- **Stale statements:** `main` made none stale. FMT-BREAK-015 and FMT-BREAK-046 now join more line breaks inside a list element; SHARED-JOIN-005 and the five rule specs speak of "every join inside the parameters" and stay right. One sentence was stale through the run's own implementation: *Visible output changes* said that the change is not built yet. It now says that the outputs were measured without and with the change.

## Changed requirements

_None._

## Examples for the tests

_None new._

## Examples checked

On the merged tree, all 31 C# blocks this run added to the change doc, `line-join-rules.md`, and the specs of RH5105 to RH5109, in one fixture directory:

- `scripts/compile-fixture.sh`: 31 compiled, 0 with errors.
- `scripts/apply-fix.sh --diagnostics-only`, RH5105 to RH5109, LF and CRLF: every block with marked spans reports exactly the marked positions, and every block shown as not reported reports nothing. The unmarked inputs of the change doc report what their marked twins show. RH5419 reports the indexers with an expression body and no other.
- `scripts/apply-fix.sh`, the five rules in ID order on the LF files: the results equal the shown ones for entry 1 of the change doc, SHARED-JOIN-005, and RH5105-003 to RH5109-003. In entry 2 the first list becomes the shown code, and the two with a comment get no fix. In entry 5 RH5105 offers no fix, and the RH5109 fix gives the shown code, on which RH5105 is then `fixed`. The last SHARED-JOIN-005 example gets no fix from any rule. The CRLF arms have the same statuses.
- `scripts/format.sh --force`: formats the inputs of the one-line examples to the shown results, and a second run changes nothing. For the last list of the first SHARED-JOIN-005 example it moves the `+` to the next line, which the fix does not; `02-spec-author.md` already records this, and a method's list behaves the same.
- The join `main` added, not in an example: `this[[A(new[]⏎{ 1 })] int a⏎, int b]` becomes `this[[A(new[] { 1 })] int a, int b]` through the RH5107 fix and through the formatter alike.

Tests on the merged tree:

- `scripts/build.sh`: 0 warnings, 0 errors.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed. The sentence about the measured outputs was reworded after this run; it holds no ID.
- `scripts/test.sh --project analyzer`, filter for RH5105 to RH5109, RH5419, `IndexerTests`, `RuleDocumentation`, and `SelfHosting`: 1046 passed, 0 failed. The other tests were not run on the merged tree.

## Output questions

_None._

## Internal choices

- The one-line layout stands in the paragraph of answer 1A, not under a heading of its own. Alternative: a separate decision.

## Follow-up candidates

_None._
