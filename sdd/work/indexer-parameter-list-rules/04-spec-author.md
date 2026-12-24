Role: spec author
Commit: 22e0d10
Verdict: change doc written

Amendment for S1 and S2. The change doc is `Accepted`, on the lead's instruction.

- S1: the five rule pages and entry 4 of the change doc now say that the fix puts an indexer's list on one line, or each parameter on its own line when a parameter still spans several lines.
- S2: new entry 5 of the change doc shows the RH5105 fix withheld by RH5105-005. It has number 5 so that the earlier entries keep their numbers.

## Changed requirements

_None._

## Examples for the tests

As in `02-spec-author.md`. One correction to candidate input 11: `this⏎[byte a, byte b = byte⏎.MaxValue]` is reported by RH5105 without a fix **and** by RH5109 with one. The RH5109 fix gives `this⏎[byte a, byte b = byte.MaxValue]`, on which RH5105 then offers its fix. A test of candidate 11 that runs RH5105 alone sees only the first half.

## Examples checked

Change doc, entry 5 (the change is not built, so diagnostics and fixes were run on the method twin):

- Input and the shown RH5109 result as indexers: `scripts/compile-fixture.sh` — compile.
- Today: `scripts/apply-fix.sh --diagnostics-only` for RH5105 to RH5109 on the indexers — no diagnostic.
- Twin, diagnostics: RH5105 on both lists, RH5109 on the second, none of RH5106, RH5107, RH5108.
- Twin, fixes: RH5105 `no-fix-offered`; RH5109 gives the shown result; RH5105 then `fixed` on that result.
- `scripts/format.sh --force` on the indexers puts the second list on one line.
- `scripts/test.sh --project architecture`: 366 passed, 1 failed, the expected `EveryRequirementOfAnEnforcedSpecIsCovered`.
- `scripts/test.sh --project analyzer`, filter `RuleDocumentation`: 7 passed.

After these runs, one sentence of entry 5 was reworded; no example changed.

## Output questions

_None._ Entry 5 follows from answer 1A, "as for a method".

## Internal choices

- Entry 5 also shows RH5109 on the second list, which S2 does not mention; without it the entry would state that no fix is offered at all. Alternative: show only the first list.

## Follow-up candidates

_None._
