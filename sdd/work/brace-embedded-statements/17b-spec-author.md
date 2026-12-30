Role: spec author
Commit: a98364d
Verdict: spec written

Repair round 1, decision 11.

## Changed requirements

- FMT-PIPE-024 — Node-level input facts are plain values — changed: the fact "Followed by disabled text of a later group" (`IsRootFollowedByDisabledTextOfLaterGroup`) has a table row, a bullet in the list of decisions that says why the followed-by-disabled-text fact does not serve, and its reason in the paragraph on what follows the root's last token. `Uses` of `formatter/pipeline.md` gains FMT-STRUCT-003.

The change doc names FMT-PIPE-024 under *Affected requirements*. Its visible output changes stay as answered: the fact only carries FMT-STRUCT-003 to the node-level entry points.

No other place lists the facts. `sdd/formatter-architecture.md` names single facts only (the target's column, the depth anchor) and no disabled-text fact, so it is unchanged. FMT-STRUCT-018 and FMT-PIPE-023 refer to FMT-PIPE-024 without a list.

## Examples for the tests

FMT-STRUCT-003 and FMT-PIPE-024: the two RH5403 shapes of decision 11. No example block was added.

## Examples checked

No code block changed. No command was run on fixtures, as a test implementer builds in the same tree; `scripts/test.sh --project architecture` is left to the spec checker.

## Output questions

_None._

## Internal choices

- The group still open at the root's end (decision 12) is not written into FMT-PIPE-024: the bullet decides only a body whose last token is the root's last token. Alternative: a sentence that such a group counts as disabled text behind the body.
- FMT-STRUCT-003 itself is unchanged; FMT-PIPE-024 states how the node-level entry points read it. Alternative: a paragraph like *Outside the formatted node* of FMT-STRUCT-018.

## Follow-up candidates

_None._
