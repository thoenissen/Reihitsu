# A code-fix guard re-parses incrementally: the cost grows quadratically with the `#pragma` directives of the document

| | |
|---|---|
| Kind | rare shape |
| Component | `RewriteParseUtilities.ParsesAsWritten` (`Reihitsu.Core`), used by the guards of several code fixes, RH3201 among them |

## Input

A document with thousands of `#pragma` lines and a reported construct whose fix asks `ParsesAsWritten`, here with one directive pair repeated:

```csharp
class C
{
#pragma warning disable CS0169
    int _a;
#pragma warning restore CS0169
    // ... repeated ...
}
```

## Output today

The fix results are right; only the time grows. `ParsesAsWritten` parses with `SyntaxTree.WithChangedText`. A probe outside the repository compared that incremental parse with a parse of the whole text:

| `#pragma` lines | Incremental | Whole text |
|---|---|---|
| 500 | 1.9 ms | 1.4 ms |
| 4,000 | 108 ms | 12 ms |

Without directives, the incremental parse grew linearly. `OfferingTheFixGrowsLinearlyWithTheCommentsAboveDirectives`, an RH3201 cost test that reaches the method with 4,000 directives, passes its bound of 20. No file of the corpus is known to hold hundreds of directives; none was searched for.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-25 | directive-below-empty-comment | #2501 |
