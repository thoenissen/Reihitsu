# The line-break phase leaves all end-of-line whitespace to the cleanup phase

| | |
|---|---|
| Status | Accepted |
| Date | 2026-11 |
| Affected requirements | FMT-BREAK-029 (changed: its reach covers every line break the gap holds after the phase) |
| Depends on | [Every phase returns a tree its text parses back to](../2026-10/phase-tree-round-trip.md) |

## What

The line-break phase removes no whitespace that stands directly in front of a line break (FMT-BREAK-029). Until this change, FMT-BREAK-029 reached only a line break the phase writes into the leading trivia of a token it moves while it leaves the trailing trivia of the token in front of it in place; where the phase rewrote that trailing trivia as it placed the token behind it — the gap in front of a `}` behind `M();`, the brace of an object initializer behind its type —, it was allowed to remove the whitespace with the rewrite, and it did. Now the requirement covers every line break the gap holds after the phase: written into the moved token's leading trivia, written while the trailing trivia of the token in front is rewritten, or kept. The cleanup phase removes that whitespace (FMT-CLEAN-001), as it already did for every line break the old reach covered.

A gap the phase joins holds no line break afterwards; its whitespace stays FMT-BREAK-031's, unchanged.

## Why

The accepted change this one depends on made the cleanup phase the one owner of the whitespace in front of a line break the line-break phase inserts, but left the phase's shared gap normalizer and its initializer rewriter removing that whitespace where they rewrite the trailing trivia of the token in front; the maintainer deferred extending the requirement to them, because the final output does not change (thoenissen/Reihitsu#1517). Two components therefore still own one decision, and the phase's removal reaches only tokens inside the node it rewrites, so the phase's output depends on where a node starts.

## Visible output changes

None — no output an end user sees changes. Only the line-break phase's own output changes: it keeps whitespace in front of a line break that the cleanup phase removes later in the same pipeline. The formatter's final output, every code-fix result, and every diagnostic stay as they are. Example (FMT-BREAK-029), formatted the same before and after:

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();   }

        var c = new C { X = 1 };
    }
}
```

```csharp
class C
{
    int X;

    void M()
    {
        if (true)
        {
            M();
        }

        var c = new C
                {
                    X = 1
                };
    }
}
```

## Decisions

### The condition is the line break the gap holds after the phase

The requirement is keyed on the gap's state after the phase, not on how the phase wrote it: whitespace in front of a line break the gap holds is the cleanup phase's, whichever trivia list holds the line break and whether the phase wrote it or kept it. A joined gap holds no line break, so FMT-BREAK-031 alone decides it, as before.

## Alternatives considered

- **Keep the narrow reach and state it** — rejected: it leaves two owners of one decision, which is what the issue asks to remove, and keeps the phase's output dependent on where a node starts.
- **Make the line-break phase the owner instead and drop the removal from the cleanup phase** — rejected: the line-break phase reaches only the gaps it rewrites inside the node it formats, while whitespace at the end of a line arises in gaps it never touches.
