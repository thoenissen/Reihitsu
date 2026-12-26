# An XML element split over two `///` comments is laid out only by the second pass when a phase removes what stands between them

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, every phase that removes a blank line or a token between two `///` comments (FMT-PIPE-004, FMT-PIPE-021) |

## Input

```csharp
enum E
{ /// <summary>x

    /// y</summary>
    A
}
```

The same holds in front of the first member of a type or a namespace, for a `;` between the two comments (`class C { } /// <summary>x`, `;`, `/// y</summary>`, `class D { }`). At the end of a file and above the first using directive, the two comments document nothing, so the blank line between them stays and the element is not laid out in any run.

## Output today

```csharp
enum E
{
    /// <summary>x
    /// y</summary>
    A
}
```

A second run writes the element on four lines, `/// <summary>` to `/// </summary>`. Both outputs hold the same text, and no code is damaged. FMT-PIPE-021 names the reason: the two comments stay two comments in the tree, although the parser reads the output as one. Without an element that spans both comments, the output is stable. Produced with `scripts/format.sh`; the same on `main` before the last sighting. No corpus hit in `src/`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | directive-final-line-break | #2456 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
| 2026-12-25 | undocumenting-comment-own-line: the cases at the end of a file and above the first using directive no longer occur | #2486 |
| 2026-12-26 | using-comment-own-line: two `///` comments with a blank line between them, moved by the using reorder below `{ /// h`; the blank line goes only in the second run | #2498 |
