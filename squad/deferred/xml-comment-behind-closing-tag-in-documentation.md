# Text behind an XML comment that follows a closing tag in a documentation comment is not reported

| | |
|---|---|
| Kind | rare shape |
| Component | RH8308 analyzer |

## Input

```csharp
/// <summary>C</summary>
internal class C
{
    /// <summary>E</summary><!-- c --> text
    internal void M()
    {
    }
}
```

The maintainer decided the intended output earlier (#912, item 17, option a): an XML comment renders nothing, so it does not end the "after a closing tag" position, and ` text` is reported as it is without the XML comment. `/// <summary>E</summary><!-- c -->` with nothing behind it stays unreported.

## Output today

Not reported (`no-diagnostic`, LF and CRLF). Without the XML comment (`/// <summary>E</summary> text`), RH8308 reports ` text`:

```text
Input.cs(4,30)-(4,34): RH8308: No content should appear after closing XML tags
```

`/// <summary>E</summary><!-- c -->` alone is not reported, as intended.

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH8308 <fixture-dir>`, one fixture per input.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-10-21 | issue #1351 | — |
