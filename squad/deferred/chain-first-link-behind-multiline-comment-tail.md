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

RH5201 reports `.Next` (14,24) and `.Self` (14,29). The fix, like whole-document formatting, gives

```csharp
        var a = c
                /* x
                    */ .Next
                .Self();
```

and `.Next` stays reported: `no-progress (2 iteration(s))`, LF and CRLF. The analyzer exempts a link behind a comment's closing line only from the second link on (`linkIndex > 0` beside `SyntaxTokenPositionUtilities.IsBehindMultiLineCommentTail`), so the first link is judged by the column of the `*/` line, which the formatter never moves. Issue #1914 lists further members with the same result: a chain without a call (`*/ .Next;`), a first link that is itself the first call, and a misaligned `/* x` line. RH5048 reports the comment on the same input (13,17)-(14,23).

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh --diagnostics-only RH5201|RH5048 <fixture-dir>`, `scripts/apply-fix.sh RH5201 <fixture-dir>`, and `scripts/format.sh --dry-run Input.cs`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-21 | issue #1914 | #1907 |
