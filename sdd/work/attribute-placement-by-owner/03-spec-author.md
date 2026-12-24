Role: spec author
Commit: 5d6fc90
Verdict: spec written

Amendment for decisions 6, 7, and 8. The change doc is `Accepted`. No visible output changes against the draft of 01-spec-author.md, and no new requirement ID.

## Changed requirements

- SHARED-ATTR-006 — Accessor lists of an inline auto-property stay on its line — clarified: "property, indexer, or event"; the `Why:` gives the reason for an event without accessor bodies (decision 6)
- SHARED-ATTR-014 — Accessor lists of an inline auto-property are not split — clarified: every list SHARED-ATTR-006 does not exempt, no enumeration; example of a one-line event added (decision 7)
- RH5530-001 — Accessor attribute lists are on their own line — clarified: the last sentence states the cause, no enumeration (decision 7)
- RH5531-001 — Accessor lists outside an inline auto-property hold one attribute — clarified: `Why:` only (decision 7)
- FMT-BREAK-027 — Attribute lists of declarations start their own line — clarified: `Why:` only (decision 8)
- Change doc: Status, the affected requirements (SHARED-ATTR-006 added; the entries of SHARED-ATTR-014 and RH5530-001), and "property, indexer, or event" in *Accessors on one line*.

## Examples for the tests

As in 01-spec-author.md, plus:

- SHARED-ATTR-014: the event `E` of its example (RH5528).
- SHARED-ATTR-006: `event Action E { [return: A] add; remove; }` is not reported, and by RH5530-001, RH5531-001, and RH5531-002 the same holds for `[A] add;` under RH5530 and `[A, B] add;` under RH5531, while `[A] [B] add;` is reported by RH5531. The input does not compile (CS0073).

## Examples checked

- SHARED-ATTR-014, whole example: `scripts/compile-fixture.sh` — compiles; `scripts/apply-fix.sh --diagnostics-only RH5528`, LF and CRLF — reports exactly the marked lists of `R`, `S`, `T`, and `E`.
- SHARED-ATTR-006, one-line events without accessor bodies with `[return: A]`, `[A]`, and `[return: A, B]`: parsed only (CS0073 on every accessor); RH5527, RH5528, RH5530, and RH5531 report nothing, LF and CRLF; `scripts/format.sh` keeps all three on their line.
- The other blocks are unchanged since 01-spec-author.md.
- `scripts/test.sh --project architecture`: 368 passed.

## Output questions

_None._

## Internal choices

- The event without accessor bodies stands in the `Why:` of SHARED-ATTR-006 instead of its example block, because it does not compile and the block does.
- The `Why:` texts of SHARED-ATTR-014 and RH5530-001 still name a body and a comment, as explanation of the cause; the alternative is a pointer alone.

## Follow-up candidates

_None._
