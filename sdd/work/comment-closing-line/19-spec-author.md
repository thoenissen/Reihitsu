Role: spec author
Commit: 30ae314
Verdict: spec written

Repair round 1, findings 1 and 2 of 18. Wording only: no normative sentence, example, or output changes. My session carried background messages of the user to the coordinator; I took nothing from them. The prompt held no intended fix, suspected cause, or hoped-for verdict.

## Changed requirements

- RH3208-003, RH5403-003 — clarified, `Why:` only (finding 2). Whole-document formatting keeps a label or a statement behind a one-line comment where the comment starts the line or stands behind the colon of a label of the same statement. Where the comment stands behind another statement that is not empty, or behind a `case` label, the label or the statement gets a line of its own.
- Change doc, `Affected requirements` (finding 1) — RH3004-011 and RH5110-006 moved from "clarified" to "changed", each with its own reason.

## Does another `Why:` repeat the sentence

No. Searched all of `sdd/` outside `work/` for the sentence's phrases, and the analyzer and shared specs for sentences that name whole-document formatting and a comment, or (analyzer specs) a comment with a label or statement kept on or moved from its line. In the specs, only RH3208-003 and RH5403-003 hold it. `sdd/changes/2026-12/embedded-statement-lines.md` holds a similar sentence; it is on `main`, and change docs are history, so it stays.

Limit: a sentence that uses none of these phrases is not found.

## Examples for the tests

_None._ No example changed.

## Examples checked

No example block changed. The new sentence was checked with `scripts/format.sh`:

- Kept on the line: `/* a */ L: if`, `/* a */ if`, `L: /* a */ if`, `A: /* a */ B: if`, `; /* a */ c++;`.
- Own line: `c++; /* a */ L: if`, `c++; /* a */ L: int F() => 1;`, `case 1: /* a */ L: if`, `case 1: /* b */ c++;`, and `if`, `foreach`, a declaration, and `return` behind a statement and a comment.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

_None._
