# An accessor, a brace, or a pattern combinator behind a multi-line comment's `*/` stays on the comment's closing line

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase: `BracePlacer`, `TokenGapNormalizer.PlaceTokenOnOwnLine`, `BinaryOperatorLineBreakRewriter`; FMT-BREAK-002, FMT-BREAK-017, FMT-BREAK-025, SHARED-COMMENT-012 |

## Input

```csharp
class C
{
    int _p;

    int P
    {
        get => _p; /* one
        two */ set => _p = value;
    }

    void M() /* one
    two */ {
        P = 1;
    }

    bool N(object o)
    {
        return o is 1 /* one
            two */ or 2 or 3;
    }
}
```

## Output today

`scripts/format.sh <file>` leaves the file unchanged and reports `unsupported syntax: code behind the closing line of a comment that spans several lines` (FMT-UNSUP-026), at (7,20) for the input above. The formatter places none of these tokens any more, so the question which of them get a line of their own does not come up.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | token-gap-summary | #2424 |
| 2026-12-22 | switch-doc-mode: the `{` of a block that forms a switch section's body, `case 5: /* a⏎b */ { A(); }`, stays behind the `*/` | #2435 |
| 2026-12-25 | section-block-comment: the `{` of a block that forms a switch section's body now starts the line below such a comment (FMT-BREAK-103), which settles the sighting of 2026-12-22; a later block statement's `{` and the `}` of a section's block still stay behind the `*/` | #2491 |
| 2026-12-27 | comment-closing-line: the maintainer declared the shape unsupported, which settles the entry; it can be dropped | #2506 |
