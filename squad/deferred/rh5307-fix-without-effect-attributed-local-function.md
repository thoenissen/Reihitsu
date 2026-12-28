# The RH5307 fix changes nothing for an index list whose one-line element holds an attributed local function

| | |
|---|---|
| Kind | rare shape |
| Component | RH5307 code fix, through `LineBreakListRewriter.SpansLinesAfterThisPass` |

## Input

```csharp
return this[xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }),
            1];
```

## Output today

RH5307 is reported and its fix is offered, but the fix changes nothing. The analyzer reads the element as written, on one line; the formatter counts the line break it would write behind the attribute list. Observed with `scripts/apply-fix.sh RH5307` (`no-progress`, LF and CRLF).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
| 2026-12-28 | excluded-string-region-lines | #2528 |
