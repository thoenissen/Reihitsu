Role: spec author
Commit: fe29fc5
Verdict: spec written

Repair round 2, finding 1 of 20, on decision 15. No intended behavior changes: the text states what `main` (f1eb98c) does. My session carried background messages of the user to the coordinator; I took nothing from them.

## Changed requirements

- FMT-PIPE-039 — clarified. New bullet: leaving out a member never makes the input hold the shape of FMT-UNSUP-026. Its cause is that a member left out stands, in the document, between the comment and the next token with text that is kept. A sentence in the `Why:`, and three examples.
- RH7101-008 — clarified. The fix does not depend on whether the line break behind a comment's `*/` belongs to a member off the declaration's lines. One example; `Uses` gains FMT-UNSUP-026.
- Change doc `sdd/changes/2026-12/code-behind-comment-closing-line.md` — both IDs under `Affected requirements` as clarified; section 5 shows the counterexample as a fix that stays offered.

The requirements did not state the case clearly before: the comment belongs to the type's `{`, and a refused shape "among the type's own tokens" refuses the input.

## Examples for the tests

- FMT-PIPE-039: the last three examples (line break of the member left out; code of the member left out behind the `*/`; the other side, refused).
- RH7101-008: the example of a comment behind the type's `{`.

## Examples checked

All with LF and CRLF. "HEAD" is fe29fc5, before the repair of the code. All inputs compile (`scripts/compile-fixture.sh`).

| Example | `apply-fix.sh RH7101` on `main` | HEAD |
|---|---|---|
| FMT-PIPE-039, RH7101-008, change doc: `{ /* p⏎q */ /** e */⏎private int _a;⏎private int _b, _c;` | fixed, text as in the example | no fix |
| FMT-PIPE-039: `{ /* p⏎q */ private int _a;⏎private int _b, _c;` | fixed, text as in the example | no fix; `format.sh` refuses the document, as the example says |
| FMT-PIPE-039, other side: `{ /* p⏎q */ private int _b, _c;` | no fix | no fix; `format.sh` refuses the document |

The entry point itself was not called; the RH7101 fix calls it with the field as target and the type as context.

Further members, `main` against HEAD:

- Fixed on `main`, no fix on HEAD: `///` instead of `/** e */`; a kept member in front of the target (`int _y; int _b, _c;`); three members on one line, of which the first is left out (`/** e */⏎int _a; int _y; int _b, _c;`).
- Fixed on both: the same comments behind a member left out; `// e` behind the `*/`; the target on the line below the `*/`; `/** p⏎q */ /** e */` behind a kept member.
- No fix on either: the comment behind the target or behind a kept member behind it, with `}` as the next kept token; also with only a line break behind the `*/`. No fix on either where the declaration's line is the comment's closing line, a member left out between them included (`*/ int _a; int _y; int _b, _c;`). I did not determine which condition withholds these on `main`.

`scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._ Decision 15 and `main`'s output decide the case.

## Internal choices

- The bullet covers every kept token, `}` included, not only the target. Alternative: the target only, which would list members instead of the cause.
- RH7101-008 points to FMT-PIPE-039 for the condition instead of restating it.
- No rule page changes: a corner case, and nothing changes against `main`.

## Follow-up candidates

_None._
