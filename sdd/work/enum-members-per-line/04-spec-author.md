Role: spec author
Commit: 21389f9
Verdict: change doc written

I recorded the maintainer's answers to batch 1 (1A to 6A, from `00-lead.md`, *Maintainer answers*) in `sdd/changes/2026-12/enum-members-per-line.md`:
- `Status: Accepted`.
- Under *Decisions*, *One member per line, always* no longer says the layout awaits confirmation. It now states that the maintainer confirmed option A and that no blank line is added.
- A new decision, *The maintainer's answers*, lists the six answers. It also records the maintainer's note that a case one of these answers' reasons covers is decided the same way.

No spec text changed. Every answer confirms the reading the specs already state (FMT-BREAK-065, FMT-BREAK-038, RH5404-003, and the RH5404 rule page).

## Changed requirements

_None._ Only the change doc changed.

## Examples for the tests

Unchanged from `01-spec-author.md` and `03-spec-author.md`: FMT-BREAK-065, FMT-BREAK-038 (enum example), and RH5404-003 (enum results, including the attribute-list example).

## Examples checked

_None new._ No example changed.

## Output questions

_None._

## Internal choices

_None._

## Follow-up candidates

These are unchanged and still open: `01-spec-author.md` follow-ups 1 and 2, `02-skeptic.md` follow-up 3, and `03-spec-author.md` follow-up 1. The last one is the RH5404 fix's blank line in front of a delimited documentation comment, which differs between enums and types. Answer 5A does not settle it: that answer covers attribute lists and member line starts, not blank lines.
