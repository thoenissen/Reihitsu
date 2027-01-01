# Fix All of RH5405 to RH5407 in a document with mixed line endings corrects a body that the single fixes, one by one, would leave

| | |
|---|---|
| Kind | rare shape |
| Component | `StatementBracesCodeFixProviderBase` (RH5405, RH5406, RH5407), `LineEndingUtilities.DetectEndOfLine` (SHARED-FIX-002, SHARED-BRACE-003) |

## Input

A document with both line endings, in which the blank lines below the header of one unbraced `if` make up the majority of one of them, followed by another unbraced `if` whose lines end in that line ending:

```csharp
if (a)
// seven blank lines here, which decide the majority


    x++;

if (b)
    x--;
```

## Output today

Seen with a harness that ran the Release code fixes, not with `scripts/apply-fix.sh`, which writes a fixture in one line ending:

- **Fixes one after another:** the fix for the first `if` removes the blank lines below its header (SHARED-BRACE-002). The other line ending is then the majority, and the fix for the next body is withheld, because the code it moves holds another line ending than the document (SHARED-BRACE-003).
- **Fix All:** the line ending is decided once, on the starting document, so both bodies are wrapped.

The result is correct code. `main` decided the line ending the same way before. RH5604 reports the mixed line endings. No C# file of `src/` has them; `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | switch-label-own-line | #2572 |
