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
        if (a > 0) /** c */
        {
            a++;
        }
    }
}
```

Observed with `scripts/apply-fix.sh RH5403 <fixture-dir>`, under LF and CRLF; `scripts/format.sh` gives the same. The comment stays on the header's line, without a blank line. The formatter also inserts no blank line above `/** a */ {` on a line of its own below an `if`, `while`, or `switch` header any more.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
| 2026-12-25 | section-block-comment: whole-document formatting inserts the same blank line above a one-line `/** a */ {` on a line of its own below an `if`, `while`, or `switch` header; `TokenLocator.TryGetPreviousToken` returns a token inside the comment, so the line break in front of the comment is missed | #2491 |
| 2026-12-25 | undocumenting-comment-own-line: neither the entry's input nor the sighting above gets a blank line any more | #2486 |
