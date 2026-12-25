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

`scripts/format.sh <file>` leaves `set` and `{` behind `two */`, and breaks the line only in front of `or 3`:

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
            two */ or 2
                 or 3;
    }
}
```

The output compiles and a second run is stable. These constructs ask `TokenGapUtilities.HasLineBreakBetween`, which counts a line break inside the comment's text. An enum member, a switch section, and a parameter of a wrapped list get a line of their own in the same position. Type members behave like the constructs above and are issue #2074; issues #1864 and #1572 cover SHARED-COMMENT-012 for other constructs, with opposite proposals, and name none of the three constructs here.

Observed on `main` at `277d685`. No file of `src/` or `thoenissen/Scruffy` holds the shape.

## Question

After, A (recommended; written from the requirements, not run):

```csharp
        get => _p; /* one
        two */
        set => _p = value;
```

`{` and `or 2` start a line below `two */` in the same way.

After, B: unchanged from today; the constructs become exceptions of SHARED-COMMENT-012.

Why A: it is what the requirements state, and what enum members, switch sections, and wrapped parameters get today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | token-gap-summary | #2424 |
| 2026-12-22 | switch-doc-mode: the `{` of a block that forms a switch section's body, `case 5: /* a⏎b */ { A(); }`, stays behind the `*/` | #2435 |
| 2026-12-25 | section-block-comment: the `{` of a block that forms a switch section's body now starts the line below such a comment (FMT-BREAK-103), which settles the sighting of 2026-12-22; a later block statement's `{` and the `}` of a section's block still stay behind the `*/` | #2491 |
