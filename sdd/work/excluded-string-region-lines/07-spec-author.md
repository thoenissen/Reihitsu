Role: spec author
Commit: 8824c72
Verdict: spec written

Closes the spec gap of handover 06 (decision 9). No visible output changes, so the change doc stays `Accepted` and gets no new output section.

## Changed requirements

- FMT-PIPE-024 — Node-level input facts are plain values — changed: new table row *String opening in disabled text* (`FormatNode` none, both node-in-document entry points the document). The new fact also made other sentences of the requirement untrue or incomplete, which are updated: the list of decisions that read the facts, "No fact describes the code in front of the root beyond …", "What follows the root's last token … apart from …" with its "one exception", and `Why:`.
- FMT-PIPE-044 — clarified: its *Every entry point* condition names the fact.
- Change doc `sdd/changes/2026-12/excluded-string-directive-lines.md`: FMT-PIPE-024 added to *Affected requirements*, one sentence added to the decision about the whole-document search.

Other places searched, none changed: the specs, change docs, and `sdd/formatter-architecture.md` for references to FMT-PIPE-024 and for the fact names. No other place repeats the full list. FMT-PIPE-039 ("the fields written back are the same whatever the members left out hold") stays true: read from the specs, not run, a directive inside the split target is refused, and the target's leading trivia is written back as it stands.

## Examples for the tests

None new. FMT-PIPE-044's last two examples (RH5404) already cover the fact.

## Examples checked

No example was added or changed, so none was run. **The architecture tests were not run**, nor any build or other test, because the cleaner worked in the same tree. The spec checker runs `scripts/test.sh --project architecture`: this change adds references to FMT-PIPE-024 in the change doc and in FMT-PIPE-044. The row and the list of phases were compared by reading with `FormattingContext`, `ReihitsuFormatter`, and the callers of `KeepsInactiveDirectives` at 8824c72.

## Output questions

_None._

## Internal choices

- `FormatNode` has `none` in the row, and the decision list says that the root alone decides for it; the alternative, `the node`, would call something a fact that the phase reads from its own root.
- The region phase is not in the decision list, because the node-level entry points skip it (FMT-PIPE-028).

## Follow-up candidates

_None._
