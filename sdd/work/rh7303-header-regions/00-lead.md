# Lead — thoenissen/Reihitsu#1265, change after publishing

- Issue: thoenissen/Reihitsu#1265. PR: thoenissen/Reihitsu#2462. Branch: `claude/issue-1265-region-executable-places`; push only to it.
- Slug: `rh7303-header-regions`. Record of the first run: `squad/notes/2026-12-24-rh7303-executable-places.md`; its handovers are in git at `25c67d0`, under `sdd/work/rh7303-executable-places/`.
- Lane: `behavior-change`.
- Cause: the merge of `origin/main` (e810b12) in 4985452. thoenissen/Reihitsu#2464 decides that a region that opens in the header of a type and ends in its body is a region of the type for some rules; this branch counted it for none. SHARED-TYPEREGION-006 holds both statements since the merge, and three tests of #2464 fail: `RegionInTheHeaderIsARegionOfTheTypeAndOneInFrontOfTheTypeIsNot` (RH7402), `OverrideRegionInTheHeaderIsARegionOfTheType` (RH7405), `RegionInTheHeaderOfANestedTypeIsJudgedByTheNestedType` (RH7308).

## Maintainer answers

Batch 4. The question's text, as asked:

> RH7308, RH7311, RH7401–RH7412 · A region that starts in a type's header and ends in its body. Input:
>
> ```csharp
> abstract class Event
> {
>     public abstract string Name { get; }
> }
>
> class A : Event
> #region Event
> {
>     public override string Name => "";
>
>     public string Path => "";
>
>     #endregion
> }
> ```
>
> After, A (recommended): the region still counts for these rules, as #2464 decided. RH7402 doesn't report `Name`, and RH7406 reports `Path`, both as on `main`. RH7303 now reports `#region Event`, without a fix.
>
> The same under A and B: RH7305, RH7305A, RH7309, RH7102, RH7103, RH7109 and RH7110 don't count this region. Together with the rules in the heading, that list is complete. A region that starts in the header and ends behind the type counts for no rule, and RH7303 reports both directives with a fix. RH7302, RH7306 and RH7307 keep checking the region's name as #2464 decided.

- **Batch 4, A** — the maintainer answered "A as in 2464".

## Decisions taken

| # | Stage | Question | Decision | Why |
|---|---|---|---|---|
| 1 | Start | No skeptic in this round | Skipped | The answer fixes the output, and both sides of the boundary were already built and audited; the auditor reads the whole repair |

## Repair rounds

None yet.
