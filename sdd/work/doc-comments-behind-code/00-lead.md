# Lead file — doc-comments-behind-code

| | |
|---|---|
| Issues | thoenissen/Reihitsu#962, thoenissen/Reihitsu#1533, thoenissen/Reihitsu#2111 (all `agent-filed`; every comment on them is agent text) |
| Slug | `doc-comments-behind-code` |
| Branch | `claude/epic-volta-1381z4` |
| Pull request | thoenissen/Reihitsu#2452 (draft) |
| Lane | Behavior change |
| Roles | spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; the issue manager before publishing when a candidate is marked `issue`. None skipped |

## Lane per issue

- #962: names an output question (keep today's output or leave the comment where it was written) in positions FMT-DOC-001 leaves undecided.
- #1533: requests changed behavior for delimited documentation comments and names output questions.
- #2111: labelled `bug`, proposed as bug-fix, but no requirement decides the shape and the text leaves the output to the maintainer: an output question, so claimed as behavior change.

The issues share one mechanism: which documentation comment written behind code the documentation-comment phase moves.

## Intake check (`scripts/format.sh`, `main` at dedcf313)

No goal holds yet; each input below was one fixture file.

| Issue | Input | Result on `main` |
|---|---|---|
| #962 | `///` behind a statement, next statement below | moved, blank line in front |
| #962 | `/** */` behind a statement, code behind it | moved with the code, blank line in front |
| #962 | `/** */` before an argument, parameter, type parameter, base-list entry, `else`, `catch`, accessor, the `=` of a property initializer, the declaration behind an attribute list | moved with the code behind it, blank line in front |
| #962 | `///` behind a using directive | moved in front of the next using directive, then sorted with it |
| #962 | `M(/** one */delegate { })` | moved onto the next line, no blank line in front |
| #962 | comment between a binary operator and its right operand; comment behind a field's type | refused as unsupported syntax, file unchanged (the issue's examples predate this) |
| #1533 | `/** */` ending the line of a type's, enum's, or block's `{` | unchanged; the `///` form behind a type's `{` is moved |
| #1533 | `class D { /** d */ void M() { } }` | the comment goes onto the next line with `void M()` behind it |
| #1533 | `/* c */ /** d */` and `/** a */ /** b */` | unchanged; `/* c */ /// d` is split onto two lines |
| #1533 | behind a switch label | not checked; the issue's comments state that FMT-BREAK-033 to FMT-BREAK-035 decide it already |
| #2111 | `/** */` or `///` between two query clauses | moved with the clause behind it, blank line in front |

## Related, not in the run

- thoenissen/Reihitsu#1077 (open): a `/** */` comment that documents nothing is handled like a `/* */` comment. Overlaps in positions; it is context, not an issue of this run.
- Deferred register: `rh5404-delimited-doc-comment-behind-member`, `rh3004-doc-comment-behind-opening-brace`, `rh5403-doc-comment-between-header-and-brace`.

## Maintainer answers

_None yet._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None yet._

## State

Spec author handed over `shape question` (01-spec-author.md). First output-question batch, questions 1 to 7 of that handover with its labels, is posted to the maintainer; all role work waits for the answers. 3A would replace a recorded answer in `sdd/changes/2026-11/switch-section-line-start.md`, so it needs an explicit answer.

Next: record the answers, then the spec author writes the full draft (fresh agent: the first one is large).
