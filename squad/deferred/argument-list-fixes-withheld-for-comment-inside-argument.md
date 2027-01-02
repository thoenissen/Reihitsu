# RH5101 and RH5102 offer no fix for a list whose argument holds a comment

| | |
|---|---|
| Kind | rare shape |
| Component | RH5101 and RH5102 code fixes; `ConstructPartsCodeFixUtilities.MayLayOutArgumentList` |

## Input

```csharp
f(1, x =>
     {
         // note
         Run(x);
     });
f(
  1,
  x =>
  {
      // note
      Run(x);
  });
```

## Output today

RH5102 reports the first call and RH5101 the second; no fix is offered for either (`scripts/apply-fix.sh RH5102 <fixture-dir>` and `scripts/apply-fix.sh RH5101 <fixture-dir>`: `no-fix-offered` under LF and CRLF). RH5101-004 and RH5102-004 ask for that. The RH5118 fix, which lays out the same list, is offered for a comment inside an argument (RH5118-004).

## Question

**RH5101 · First argument should be on same line, and RH5102 · Arguments should either all be on one line or each on its own line — a comment inside an argument**

After, A (recommended): the fix is offered, and both calls become
```csharp
f(1,
  x =>
  {
      // note
      Run(x);
  });
```

After, B: no fix is offered, as today.

Why A: a lambda with a comment in its body is common code, and the comment moves with its argument, as for RH5118.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-30 | issues #2145, #2144 | #2545 |
