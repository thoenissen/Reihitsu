Role: spec author
Commit: f8356cb
Verdict: spec written

This is an amendment to the clarification of FMT-BREAK-024 (1570f16), following the lead's decision 5 in `00-lead.md`. The skeptic's `shape` question (`02-skeptic.md`, *Output questions*) is not decided in this run. So the rule "judged on the lines this phase gives it" now applies only to the requirement's first sentence, the auto-accessor sentence. The second sentence, on attributed accessors, is explicitly left undecided for a joined declaration. My prompt named no intended fix or hoped-for verdict beyond this scope change.

## Changed requirements

FMT-BREAK-024 — Simple auto-property accessor lists are on one line — clarified (`sdd/specs/formatter/line-breaks.md`). Compared with 1570f16:

- The judged-on-the-joined-lines sentence now opens with "For the requirement's first sentence, which covers a list of auto accessors none of which carries an attribute, …". It speaks of "such a list" instead of "the accessor list".
- Two new sentences follow it: "This holds for that sentence only. For the requirement's second sentence, on an accessor list with an attribute on an accessor, whether a declaration that the phase joins onto one line counts as on one line is not decided by this requirement." This is the coverage-sentence form of `sdd/README.md` (*Claim only what is verified*), the same form other specs use ("… is not decided by this requirement/sentence"). It states the reach and does not record the open question as a note.
- `Why:` now says "a list of auto accessors without attributes" instead of "the accessor list".
- Kept unchanged: the paragraph on interface and abstract accessors counting as auto accessors, the rest of the `Why:`, and both examples. Neither example has an attributed accessor.

No ID, `Uses` row, or code owner changed. The rule page is unchanged.

## Examples for the tests

FMT-BREAK-024: the interface example (three indexers) and the abstract-class example, unchanged from `01-spec-author.md`. Nothing is pinned for `b01`, `b02`, or `f01` (decision 5). A test that pinned their output would decide the open reading.

## Examples checked

- No example changed. The checks in `01-spec-author.md` still hold: both examples match `scripts/format.sh` output, are stable on a second run, and compile.
- I did not rerun `scripts/test.sh --project architecture`. The edit adds or removes no requirement-ID reference, `Uses` row, or code owner.

## Output questions

_None._ The skeptic's `shape` question is a follow-up per decision 5.

## Internal choices

- **The undecided case is worded as a coverage sentence ("is not decided by this requirement"), not as "not yet decided".**
  - Why: `sdd/README.md` forbids writing an open question into a spec as a note. The repository's specs state reach as "not decided by …".
  - Alternative: "not yet decided", which points at a pending question.
- **The scope is defined by the attribute, not only by "auto accessors".**
  - Why: an attributed `[A] get;` is itself an auto accessor. Saying "auto accessors" alone would let a reader extend the rule to the second sentence.

## Follow-up candidates

_None new._ The attributed-accessor reading (`b01`, `b02`, `f01`, readings A/B) is already listed in `00-lead.md` from `02-skeptic.md`.
