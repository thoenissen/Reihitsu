Role: spec checker
Commit: 2b8accc
Verdict: findings

No intended fix, cause, or hoped-for verdict was in my prompt. (The launch context held a two-word maintainer reply to the lead; I did not use it.)

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6 | SHARED-REGGROUP-007 ("the analyzed build compiles") with -008; 03-spec-author.md, *Internal choices*, last item | A visible output was decided as an internal choice and written into the spec, with no maintainer answer or unchanged requirement behind it: a region inside a type that is excluded as a whole, named after that type's own written base type, stays reported by RH7302 (same main-statement path for RH7306, RH7307). Recorded answer 3 reads "in a branch the build does not compile, a region named after any base type or interface of the type" is left out; "the type" can be read as the excluded type written there (not reported) or as the compiled type around it, or none (reported). The reason given with that answer (no name free of diagnostics in a project built both ways) holds for this input too. Not in the change doc's *Visible output changes* or *Decisions*, and not in a batch. It is a case within the run, so it goes to the lead's batch before the auditor. Test `RegionInAnExcludedTypeBelongsToTheCompiledTypeAroundIt` pins the "reported" reading, so it follows the answer (test implementer). | spec author (question), then lead |
| 2 | 2 | SHARED-REGGROUP-008, `Why:` ("The base types and interfaces of the type are known in every build"); change doc, *In a branch the build does not compile ...* ("needs no knowledge of the other build") | False for a type declaration that is itself excluded, and for a base list in an excluded branch: the analyzed build knows neither, and RH7302 reports the region (run below). The sentence claims more than the requirement delivers. | spec author |

Inputs for 1 (line 11) and 2 (line 27), `scripts/apply-fix.sh --diagnostics-only RH7302` on the branch, `FEATURE` undefined, LF and CRLF: RH7302 reports both `#region myBase`.

```csharp
class myBase
{
    public virtual void M()
    {
    }
}

#if FEATURE
class D : myBase
{
    #region myBase

    public override void M()
    {
    }

    #endregion // myBase
}
#endif

class E
#if FEATURE
    : myBase
#endif
{
#if FEATURE
    #region myBase

    public override void M()
    {
    }

    #endregion // myBase
#endif
}
```

## Checked
1. Change doc: ok. Required, present, `Accepted`, has `Visible output changes` and `Decisions`; changes 1-7 each have a recorded answer.
2. Specs match the diff: finding 2. Otherwise ok: compared the `src/` diff with FMT-REGION-002/-008, SHARED-REGGROUP-007/-008, RH7302-006, RH7306-005, RH7307-003, RH7308-004, RH7311-001/-004; no spec still states the capitalization outside the retired FMT-REGION-001.
3. IDs: ok. Eight new IDs, next free numbers, sorted in the ledger; FMT-REGION-001 retired in place.
4. Code owners: ok. `PrescribedRegionNameUtilities` is in the header and the index; architecture tests pass.
5. User documentation: ok. Rule pages unchanged by recorded answer (RH7302) and change doc; README row of RH7302 matches the removed formatter validation test.
6. Open questions: finding 1. The six questions of the two batches and the follow-up candidates are routed.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367".
8. Tags: ok. Compared the `[Requirement]` tags of every test method between `origin/main` and HEAD with the test handover. Note, not counted as a finding: FMT-REGION-003, FMT-REGION-005, and FMT-INDENT-010 are not on an added or newly tagged test; they are on existing tagged tests whose expected values the diff changes, so there is nothing to tag.
9. Left behind: ok. Only `sdd/work/region-name-casing/`.

Also run: `scripts/lane-check.sh behavior-change`: confirmed.
