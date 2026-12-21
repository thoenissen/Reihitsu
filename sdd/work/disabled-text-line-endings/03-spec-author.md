Role: spec author
Commit: 06d0bf39abbeee5378b2d10aca4807a3c6865bf5
Verdict: spec written

## Changed requirements

- SHARED-FIX-008 — A fix keeps the document's line ending — clarified. Two sentences changed against 01-spec-author.md; today's behavior is unchanged:
  - decision 5, last sentence of the first paragraph: the line break that ends a directive's line counts in the detection wherever it stands in the document, and gets the detected line ending only where it lies in the code the fix changes;
  - decision 4, `Why:`: the claim that the fix does not read disabled text is gone; the reason is now that a fix does not work out what another build compiles (SHARED-FIX-009), so it cannot tell whether a line break there lies inside a string literal.

## Examples for the tests

As listed in 01-spec-author.md; no example changed. The reworded sentence adds one condition: a foreign line break behind a directive outside the code the fix changes stays (the skeptic observed it for RH4106 with `#if NEVER` and `#endif`, 02-skeptic.md, Internal choices 2).

## Examples checked

- No example changed, so none was run again.
- Detection: read in `LineEndingUtilities`, not run: `DetectEndOfLine` counts every end-of-line trivia of the node it is given, those inside directive trivia included, and no disabled text.
- `scripts/test.sh --project architecture`: 331 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The `Why:` gives the reason through SHARED-FIX-009 and does not list which fixes read names in excluded branches. Alternative: name the RH4106 case there; SHARED-FIX-003 and SHARED-FIX-009 already state it.

## Follow-up candidates

_None._
