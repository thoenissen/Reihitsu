# RH5403: a `/** */` comment between a statement's header and its `{`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5403 code fix (RH5403-003); the gap in front of the block is laid out by the formatter's phases |

## Input

```csharp
public class C
{
    public void M(int a)
    {
        if (a > 0) /** c */ { a++; }
    }
}
```

## Output today

```csharp
public class C
{
    public void M(int a)
    {
        if (a > 0)

        /** c */ {
            a++;
        }
    }
}
```

Observed with `scripts/apply-fix.sh RH5403 <fixture-dir>` on the branch of PR #2316 at `4703daf`, under LF and CRLF; the same output as `main` at `035a71b`. The fix converges and keeps the comment; the brace stays behind it and a blank line is inserted above it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
| 2026-12-25 | section-block-comment: whole-document formatting inserts the same blank line above a one-line `/** a */ {` on a line of its own below an `if`, `while`, or `switch` header; `TokenLocator.TryGetPreviousToken` returns a token inside the comment, so the line break in front of the comment is missed | #2491 |
