# Thousands of separate comments in front of one token are formatted in quadratic time

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, the trivia list of one token across the phases (FC-046) |

## Input

One using directive, or one statement, with N pairs of a `/// m` line and a `// n` line in front of it.

## Output today

The output is right. 2,000 pairs in front of a using directive take 7.1 s, and 4,000 pairs in a method body 23 s, measured once each. Before a documentation comment that documents nothing was laid out as an ordinary one, the same inputs took 2.4 s and 7 s, and grew quadratically too. No code is damaged; no corpus file is near that size.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | doc-comments-behind-code | #2452 |
| 2026-12-25 | pragma-blank-line-placement (pairs of a `#pragma warning restore` and a `#pragma warning disable` line between two members: 4,000 pairs take 17.0 s, and 8,000 pairs 79.2 s, before this run; the blank-line phase is linear, other phases are quadratic) | #2495 |
| 2026-12-26 | comment-line-ends (a member behind `//` lines only: 10,000 lines take 13.0 s, and 20,000 lines 54.8 s, on `main`) | #2496 |
| 2026-12-27 | rh8401-documents-nothing (the RH8401 code fix, `HasEarlierDocumentationComment`: registering the fixes of 4,000 pairs of a `/// a` and a `// b` line in front of one token takes 2.3 to 3.8 s, 0.27 s before this run; a whole Fix All of 2,000 pairs takes 18.3 s, 16.1 s before) | #2509 |
| 2026-12-29 | rh5204-line-starts (RH5204, `TokenGapAnalysis.StartsLineAtLeadingTriviaIndex`: a comment line directly behind a `///` comment or a directive still reads the whole gap; 16,000 alternating `///` and `//` lines take 32 s at the end of a file, and 60 s above a type on `main`; a run of `//` lines alone is linear) | #2534 |
