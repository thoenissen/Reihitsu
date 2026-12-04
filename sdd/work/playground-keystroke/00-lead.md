# Lead note: playground-keystroke

- Issues: thoenissen/Reihitsu#1950 (`agent-filed`; goals are proposals)
- Slug: playground-keystroke
- Branch: claude/squad-1950-6io2s9; PR: #2089 (draft)
- Lane: bug-fix (issue names it; the change is page event handling and render scope in `src/Reihitsu.Playground`, with no visible output change claimed). Roles: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. Spec author only for a clarification.
- Maintainer clarifications: none (the only comment says the run goes after #976, which is closed).

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Issue goal 2 (keep output pane out of typing renders) | Dropped | Measured share of the output pane per key is 0-6 ms, within noise; the cost is in .NET highlighting and render-tree diff | Output of the page is unchanged either way | (this commit) |
| 2 | Skeptic | "Done when" (max under 100 ms at 1000 lines) | Replaced by: output unchanged for the same inputs, plus a recorded before/after browser measurement of a key-repeat burst for coalescing | Target is already met before any change (46-76 ms max) | Same output | (this commit) |
| 3 | Skeptic | `PlaygroundHighlighter` incremental highlighting | Out of scope | Neither remaining change touches it | Same output | (this commit) |
| 4 | Skeptic | PLAY-011 "on every change" | Read as following the latest text; differs only in transient frames while a backlog drains | Coalescing is the goal; transient frames are not output a user can rely on | Only intermediate frames of a drained backlog differ; final page state is the same | (this commit) |
| 5 | Implementer | `ShouldRender` override | Accepted | Needed so coalesced events do not rebuild the whole copy and one key does not render twice; part of coalescing, not goal 2 | Same output; tests pin final page state | 6103886 |
| 6 | Implementer | Gain only for backlogs (burst catch-up about halves; none at key-repeat speed at 1000 lines here) | Keep coalescing | Copy updates 20 to 2 per burst; no single-key regression | Same output | 160e4ec |

## Follow-up candidates

1. Single-key cost stays linear (GetChange scan, span-list copy, RenderChangedLines rebuild, one element per line, whole value both ways); profile first (01-skeptic.md).
3. Single-key time may be mostly browser layout/paint of the line-per-element copy (03-implementer.md); profile.
2. Format blocks the page for 2.5-2.8 s at 1000 lines (01-skeptic.md).

## Open worklist / next step

Audit 1 (06-auditor.md, head 03037cf): one medium finding, missing test for burst, Format, one more input event (repair round 1, same requirement). Worklist: (a) test implementer adds characterization test, no production change; (b) implementer fixes the `_isInputHighlightingDeferred` summary comment (hint 2, 'first event highlights at once') and optionally states the new-instance guarantee in `Highlight` returns doc (hint 1) - comment-only. Then cleaner, spec checker, auditor on the repair only, validator.
