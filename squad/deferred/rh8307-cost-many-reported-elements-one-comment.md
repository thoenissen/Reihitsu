# RH8307 takes quadratic time in the reported top-level elements of one documentation comment

| | |
|---|---|
| Kind | rare shape |
| Component | RH8307 analyzer |

## Input

One documentation comment with N reported elements at its top level:

```csharp
class C
{
    /// <item>a
    /// b</item>
    /// <item>a
    /// b</item>
    int A;
}
```

## Output today

The reports are right. `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer` asks `DocumentationCommentUtilities.IsLeftAsWritten` for every reported element, and that walks the whole comment. `time scripts/apply-fix.sh --diagnostics-only RH8307`, two line endings and a start-up of about 4 s included: 5.9 s for 1,000 elements and 19.4 s for 4,000. The same number of elements spread over as many members takes 4.4 s and 5.2 s. RH8310 asks the question once per comment and stays linear. No code is damaged; no corpus file is known to hold the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | nested-doc-elements | #2523 |
