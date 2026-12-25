Role: spec author
Commit: 35d7f64
Verdict: spec written

Decision 13 is carried out. The change doc stays `Accepted`. The prompt carried no suspected cause and no hoped-for verdict. Production code is unchanged since `main`, so "today" below means both.

## Changed requirements

In each, the fix is withheld for a comment that documents nothing in the modes `Parse` and `Diagnose`, and offered in `None` as for a `//` or `/* */` comment in the same place:

- RH3102-004 — comment behind the token in front of the `;` (changed)
- RH3103-005 — `/** */` inside the angle brackets, `///` or `/** */` in front of the name (changed)
- RH3103-004 — in `None`, the fix keeps a `/** */` comment inside the angle brackets as it keeps a `/* */` one (changed)
- RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004 — comment on the line of the token in front of `(` (changed)
- RH7004-007 — comment behind the declaration or the last moved statement (changed); RH7004-004 — its reference to it (clarified)
- SHARED-ORDER-009 — comment behind the moved declaration or accessor; in `None` it travels with it (changed)
- SHARED-COMMENT-013 — the line a comment belongs to is the same in every mode; only the token that holds it differs (clarified)

Withheld in every mode, because the ordinary comment is withheld too:

- RH3102: `; /// done`, `; /** done */`, and a comment on a line of its own above the `;`
- RH3103: a `///` comment inside the reported name, a `/** */` comment on a line of its own inside it, and every comment behind `>` on its line
- RH5101, RH5102, RH5107, RH5108, RH5109: every comment inside the list, and one on a line of its own in front of `(`

SHARED-COMMENT-001 is unchanged and agrees: whether a comment documents a declaration, and so every report, is the same in every mode; only the offer of these fixes differs. SHARED-DOC-004 already says that in `None` a comment behind code stays with that code.

Change doc: the last bullet of *What*, entry 14, *Fixes that stay withheld*, and one rejected alternative.

## Examples for the tests

RH3102-004 (the case behind the token in front is now an example of its own), RH3103-005 (with the output in `None`), RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004, RH7004-007, SHARED-ORDER-009. For `None`, the expected output is that of the `//` or `/* */` form, with the delimiters kept.

## Examples checked

`scripts/apply-fix.sh` cannot set the mode `None`, so I did not run that mode. I ran each example with its comment written as `//` or `/* */`, under LF and CRLF; the results below are the outputs the specs state for `None`.

- RH3102-004: `O(); // behind the call` above `;` is fixed; `; // done`, `; /* done */`, and `// above` get no fix. The new example as written gets no fix.
- RH3103-005: `/* a */` and `/* b */` give the output shown; `// c` inside the brackets gets no fix. The example as written gets no fix.
- RH5101-004, RH5102-004, RH5107-004, RH5108-004, RH5109-004: `/* note */` and `// note` in front of `(` are both fixed, and the comment stays in place.
- RH7004-007: all three methods are fixed; a comment behind the declaration stays on the header's line, one behind the last statement moves with it.
- SHARED-ORDER-009: RH7102, RH7103, RH7107, and RH7108 are fixed, and the comment moves with its declaration or accessor. I did not run RH7109.
- `scripts/compile-fixture.sh`: all 27 fixtures compile, the changed and new blocks of RH3102 and RH3103 among them.
- `scripts/test.sh --project architecture`: 368 passed, run with the test implementer's uncommitted tests in the tree. Afterwards I changed one sentence of the change doc.

## Output questions

_None._

## Internal choices

- **RH3103, comment on a line of its own in front of the name, in `None`.** The spec says only "as a `//` or `/* */` comment in the same place". Today such an ordinary comment gets no fix, which no requirement states; it is follow-up candidate 2 of `00-lead.md`, which therefore covers a parameter below a comment line as well as a field. Alternative: state the withheld fix now, which would decide that candidate.

## Follow-up candidates

- **The RH3102 fix joins two lines when an ordinary comment stands in front of the `;` on its line.** Input: `O(); /* a */ ;` with `O();` on the next line. Output today: `O(); /* a */         O();` on one line; with the closing brace on the next line, the brace is joined instead. Without the comment, the next statement keeps its line. In `None`, `/** a */` behaves the same. A (recommended): keep the line break, so the result is `O(); /* a */` above `O();`. B: unchanged. RH3102-003 does not decide it. Damages user code: no; the comment stays and the result compiles. Corpus: not searched. `squad/deferred/empty-statement-loses-space-behind-other-token.md` is about the formatter, not this fix.
