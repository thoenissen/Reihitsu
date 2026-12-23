Role: spec checker
Commit: c1829e9
Verdict: consistent

No intended fix, cause, or hoped-for verdict was in my prompt. (The launch context held a two-word maintainer reply to the lead; I did not use it.)

Second check, after the repair of 07-spec-checker.md. I compared the delta `2b8accc...c1829e9` (change doc, SHARED-REGGROUP-008, one test) in detail; for unchanged paths the results of 07 stand.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

Findings of 07: 1 is resolved (maintainer answer 6, recorded in `00-lead.md`, the change doc's *Decisions*, and SHARED-REGGROUP-008; the nested case is decision 12 and stated by the requirement). 2 is resolved (neither the requirement nor the change doc claims any longer that the base types are known in every build).

Note, not counted: the change doc's *An excluded base list does not count* says a region named after its base type stays reported when `#if` excludes "the whole type declaration". For a type nested in a compiled type that has a base type of that name, it is left out (SHARED-REGGROUP-008, second paragraph; decision 12; the `Nested` half of `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt`). The requirement is exact; the change doc sentence quotes the answer and does not name this case.

## Checked
1. Change doc: ok. Required, `Accepted`, has `Visible output changes` and `Decisions`; the new decision and the *Unchanged* line match maintainer answer 6.
2. Specs match the diff: ok. SHARED-REGGROUP-008's new paragraph matches `PrescribedRegionNameUtilities` (base types come from the symbol of the innermost compiled type around the directive; none without one).
3. IDs: ok. No ID added or removed since 07.
4. Code owners: ok. No spec header changed since 07; architecture tests pass.
5. User documentation: ok. No rule page or README change since 07.
6. Open questions: ok. 08 and 09 raise none; its one item for the lead is decision 12; both batches are answered.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367".
8. Tags: ok. `ExcludedRegionNamedAfterABaseTypeOfAnExcludedBaseListIsReported` is in the table of 09 and tagged SHARED-REGGROUP-008; it covers `E`, and `D` is covered by `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt`.
9. Left behind: ok. Only `sdd/work/region-name-casing/`.

Also run: `scripts/lane-check.sh behavior-change`: confirmed. `scripts/test.sh --project analyzer --filter "FullyQualifiedName~PrescribedNameTests"`: 45 of 45 pass.
