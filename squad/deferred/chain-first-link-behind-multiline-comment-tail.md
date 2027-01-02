# RH5201 judges a chain's first link behind an own-line `*/` by the comment's closing line, and its fix makes no progress

| | |
|---|---|
| Kind | rare shape |
| Component | RH5201 analyzer (`RH5201MethodChainsShouldBeAlignedAnalyzer`, the first link's line-start column) and code fix; SHARED-COMMENT-012 |

## Input

The `*/` line does not start in the root's column:

```csharp
class C
{
    C Next => this;

    C Self()
    {
        return this;
    }

    void M(C c)
    {
        var a = c
                /* x
                    */ .Next.Self();
    }
}
```

## Output today

RH5201 reports `.Next` (14,24) and `.Self` (14,29), and offers no fix (`no-fix-offered`, LF and CRLF). Whole-document formatting leaves the file unchanged and reports `unsupported syntax: code behind the closing line of a comment that spans several lines` (FMT-UNSUP-026). What remains is the report: the analyzer exempts a link behind a comment's closing line only from the second link on (`linkIndex > 0` beside `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail`), so the first link is judged by the column of the `*/` line. Issue #1914 lists further members with the same report.

Observed with `scripts/apply-fix.sh --diagnostics-only RH5201 <fixture-dir>`, `scripts/apply-fix.sh RH5201 <fixture-dir>`, and `scripts/format.sh --dry-run`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-21 | issue #1914 | #1907 |
| 2026-12-27 | comment-closing-line: the fix without progress is gone, the report stays | #2506 |
