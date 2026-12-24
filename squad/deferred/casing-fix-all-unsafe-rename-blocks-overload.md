# A casing Fix All leaves a method unrenamed when the rename of an overload with the same new name is unsafe

| | |
|---|---|
| Kind | rare shape |
| Component | Casing code fixes, Fix All (`CasingCodeFixProviderBase{T}.CandidatesConflictAsync`, SHARED-CASING-010) |

## Input

```csharp
class C
{
    void total(int a) { }

    void _total(string a) { }

#if X
    void N() { _total(""); }
#endif
}
```

## Output today

RH4103 (Method names should be in PascalCase) reports both methods. The single fix is offered for `total` and gives `Total`; none is offered for `_total`, whose name stands in the disabled text. Fix All changes nothing, although renaming `total` is safe and the two new names do not conflict: the check takes the second rename, which is unsafe on its own, for a conflict of the two.

Observed on the branch of PR #2454: the single fix with `scripts/apply-fix.sh RH4103 <fixture-dir>` under LF and CRLF, Fix All with a temporary test on `RH4103MethodNameCasingAnalyzerTests`. Read in the code and not run: `main` decides it the same way, and a repair would also require that the second rename succeeds alone, which costs one more trial rename per conflict.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issue #2291 | #2454 |
